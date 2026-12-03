using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Extensions;
using UnityEngine;

namespace SpeedyPathsPresets
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid, "2.30.0")]
    [BepInDependency(SpeedyPathsGuid, BepInDependency.DependencyFlags.HardDependency)]
    internal class SpeedyPathsPresets : BaseUnityPlugin
    {
        public const string PluginGUID = "maxime.SpeedyPathsPresets";
        public const string PluginName = "SpeedyPaths Preset Switcher";
        public const string PluginVersion = "0.2.1";

        private const string SpeedyPathsGuid = "nex.SpeedyPaths";

        private static readonly string[] SpeedyPathsValueSections =
        {
            "SpeedModifiers",
            "StaminaModifiers",
            "SpeedModifiers_Biomes",
            "StaminaModifiers_Biomes"
        };

        private ConfigFile _speedyPathsConfig;
        private ConfigEntry<KeyboardShortcut> _toggleKey;
        private ConfigEntry<string> _presetNames;
        private ConfigEntry<bool> _generatePresetConfigs;
        private string[] _presets = Array.Empty<string>();
        private int _currentPreset;

        private Harmony _harmony;
        internal static SpeedyPathsPresets Instance;

        private sealed class PresetConfig
        {
            public string Name;
            public ConfigEntry<bool> UseGlobalValues;
            public ConfigEntry<float> SpeedModifierGlobal;
            public ConfigEntry<float> StaminaModifierGlobal;
        }

        private readonly Dictionary<string, PresetConfig> _presetConfigs =
            new(StringComparer.OrdinalIgnoreCase);

        private void Awake()
        {
            Instance = this;

            _harmony = new Harmony(PluginGUID);
            _harmony.PatchAll();

            _toggleKey = Config.BindConfigInOrder(
                "General",
                "ToggleKey",
                new KeyboardShortcut(KeyCode.F4),
                "Key used to switch to the next SpeedyPaths preset.",
                synced: false
            );

            _presetNames = Config.BindConfigInOrder(
                "Presets",
                "PresetNames",
                "Default,FastTravel",
                "Comma-separated list of preset names.",
                synced: false
            );

            _generatePresetConfigs = Config.BindConfigInOrder(
                "Presets",
                "GeneratePresetConfigs",
                false,
                "I changed the preset list, please generate configuration options (button will reset automatically when ingame, please reopen configuration manager window or run game once)",
                synced: false
            );

            _generatePresetConfigs.SettingChanged += (_, _) =>
            {
                if (!_generatePresetConfigs.Value)
                {
                    return;
                }

                CreatePresetConfigs();
                _generatePresetConfigs.Value = false;

                Logger.LogInfo("Preset configuration options regenerated.");
            };

            BaseUnityPlugin speedyPaths = GetSpeedyPathsPlugin();

            if (speedyPaths != null)
            {
                _speedyPathsConfig = speedyPaths.Config;
                Logger.LogInfo($"Found {speedyPaths.Info.Metadata.Name} {speedyPaths.Info.Metadata.Version}");
            }

            CreatePresetConfigs();

            Logger.LogInfo($"{PluginName} {PluginVersion} loaded for Valheim 1.0.x");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();

            if (ReferenceEquals(Instance, this))
            {
                Instance = null;
            }
        }

        private void ApplyPresetByIndex(int presetIndex)
        {
            if (_presets == null || _presets.Length == 0)
            {
                return;
            }

            if (presetIndex < 0 || presetIndex >= _presets.Length)
            {
                Logger.LogWarning($"Invalid preset index: {presetIndex}");
                return;
            }

            string preset = _presets[presetIndex];

            if (!_presetConfigs.TryGetValue(preset, out PresetConfig presetConfig))
            {
                Logger.LogWarning($"No config found for preset: {preset}");
                return;
            }

            if (presetConfig.UseGlobalValues.Value)
            {
                ApplyGlobalPreset(
                    presetConfig.SpeedModifierGlobal.Value,
                    presetConfig.StaminaModifierGlobal.Value
                );
            }
            else
            {
                ApplyDetailedPreset(presetConfig);
            }

            MessageHud.instance?.ShowMessage(
                MessageHud.MessageType.TopLeft,
                $"SpeedyPaths Preset: {preset}"
            );

            Logger.LogInfo($"Applied preset: {preset}");
        }

        private void ApplyGlobalPreset(float speedModifier, float staminaModifier)
        {
            if (!IsSpeedyPathsConfigAvailable())
            {
                return;
            }

            SetAllSpeedyPathsValuesInSection(
                _speedyPathsConfig,
                "SpeedModifiers",
                speedModifier
            );

            SetAllSpeedyPathsValuesInSection(
                _speedyPathsConfig,
                "StaminaModifiers",
                staminaModifier
            );

            SetAllSpeedyPathsValuesInSection(
                _speedyPathsConfig,
                "SpeedModifiers_Biomes",
                speedModifier
            );

            SetAllSpeedyPathsValuesInSection(
                _speedyPathsConfig,
                "StaminaModifiers_Biomes",
                staminaModifier
            );

            Logger.LogInfo(
                $"Applied global preset to SpeedyPaths: Speed={speedModifier}, Stamina={staminaModifier}"
            );
        }

        private void SetAllSpeedyPathsValuesInSection(
            ConfigFile config,
            string section,
            float value
        )
        {
            foreach (ConfigDefinition definition in config.Keys)
            {
                if (!string.Equals(definition.Section, section, StringComparison.Ordinal))
                {
                    continue;
                }

                SetSpeedyPathsValue(
                    config,
                    definition.Section,
                    definition.Key,
                    value
                );
            }
        }

        private void ApplyDetailedPreset(PresetConfig presetConfig)
        {
            if (!IsSpeedyPathsConfigAvailable())
            {
                return;
            }

            // BindConfigInOrder can prefix the visible section name. Use the actual
            // ConfigDefinition section from an already-bound entry instead of rebuilding it.
            string presetSection = presetConfig.UseGlobalValues.Definition.Section;

            foreach (string targetSection in SpeedyPathsValueSections)
            {
                ApplyDetailedPresetSection(
                    presetSection,
                    _speedyPathsConfig,
                    targetSection
                );
            }

            Logger.LogInfo($"Applied detailed preset to SpeedyPaths: {presetConfig.Name}");
        }

        private void ApplyDetailedPresetSection(
            string presetSection,
            ConfigFile speedyPathsConfig,
            string sourceSection
        )
        {
            foreach (ConfigDefinition definition in speedyPathsConfig.Keys)
            {
                if (!string.Equals(definition.Section, sourceSection, StringComparison.Ordinal))
                {
                    continue;
                }

                ConfigDefinition presetDefinition = new(
                    presetSection,
                    definition.Key
                );

                if (!Config.TryGetEntry<float>(presetDefinition, out ConfigEntry<float> presetEntry))
                {
                    Logger.LogWarning(
                        $"Could not find preset config value: [{presetSection}] {definition.Key}"
                    );
                    continue;
                }

                SetSpeedyPathsValue(
                    speedyPathsConfig,
                    definition.Section,
                    definition.Key,
                    presetEntry.Value
                );
            }
        }

        private void SetSpeedyPathsValue(ConfigFile config, string section, string key, float value)
        {
            ConfigDefinition definition = new(section, key);

            if (!config.TryGetEntry<float>(definition, out ConfigEntry<float> entry))
            {
                Logger.LogWarning($"Could not find SpeedyPaths config value: [{section}] {key}");
                return;
            }

            entry.Value = value;
        }

        private void CreatePresetConfigs()
        {
            _presets = _presetNames.Value
                .Split(',')
                .Select(name => name.Trim())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (_presets.Length == 0)
            {
                _currentPreset = 0;
                Logger.LogWarning("No valid SpeedyPaths preset names are configured.");
                return;
            }

            if (_currentPreset >= _presets.Length)
            {
                _currentPreset = 0;
            }

            foreach (string presetName in _presets)
            {
                string section = $"Preset: {presetName}";

                // Only the preconfigured FastTravel preset starts with global values enabled.
                bool useGlobalValuesDefault = presetName.Equals(
                    "FastTravel",
                    StringComparison.OrdinalIgnoreCase
                );
                float speedModifierGlobalDefault = useGlobalValuesDefault ? 3f : 1f;
                float staminaModifierGlobalDefault = useGlobalValuesDefault ? 0.1f : 1f;

                if (!_presetConfigs.TryGetValue(presetName, out PresetConfig presetConfig))
                {
                    presetConfig = new PresetConfig
                    {
                        Name = presetName,

                        UseGlobalValues = Config.BindConfigInOrder(
                            section,
                            "SetAllValuesToSameLevel",
                            useGlobalValuesDefault,
                            "Set all SpeedyPaths speed and stamina values in this preset to the same level. (ignore detailed settings)",
                            synced: false
                        ),

                        SpeedModifierGlobal = Config.BindConfigInOrder(
                            section,
                            "SpeedModifier_Global",
                            speedModifierGlobalDefault,
                            "Global speed modifier for this preset.",
                            synced: false
                        ),

                        StaminaModifierGlobal = Config.BindConfigInOrder(
                            section,
                            "StaminaModifier_Global",
                            staminaModifierGlobalDefault,
                            "Global stamina modifier for this preset.",
                            synced: false
                        )
                    };

                    _presetConfigs[presetName] = presetConfig;
                }

                if (!IsSpeedyPathsConfigAvailable())
                {
                    continue;
                }

                foreach (string sourceSection in SpeedyPathsValueSections)
                {
                    CreatePresetValuesFromSpeedyPaths(
                        _speedyPathsConfig,
                        sourceSection,
                        section
                    );
                }
            }
        }

        private void CreatePresetValuesFromSpeedyPaths(
            ConfigFile speedyPathsConfig,
            string sourceSection,
            string section
        )
        {
            foreach (ConfigDefinition definition in speedyPathsConfig.Keys)
            {
                if (!string.Equals(definition.Section, sourceSection, StringComparison.Ordinal))
                {
                    continue;
                }

                if (!speedyPathsConfig.TryGetEntry<float>(definition, out ConfigEntry<float> sourceEntry))
                {
                    continue;
                }

                // Use SpeedyPaths defaults so newly generated presets start from sensible values.
                Config.BindConfigInOrder(
                    section,
                    definition.Key,
                    (float)sourceEntry.DefaultValue,
                    sourceEntry.Description.Description,
                    synced: false
                );
            }
        }

        private BaseUnityPlugin GetSpeedyPathsPlugin()
        {
            if (!Chainloader.PluginInfos.TryGetValue(SpeedyPathsGuid, out var pluginInfo))
            {
                Logger.LogWarning(
                    $"SpeedyPaths plugin '{SpeedyPathsGuid}' not found. " +
                    "Install the Valheim 1.0-compatible SpeedyPaths port first."
                );
                return null;
            }

            return pluginInfo.Instance;
        }

        private bool IsSpeedyPathsConfigAvailable()
        {
            if (_speedyPathsConfig != null)
            {
                return true;
            }

            Logger.LogWarning("SpeedyPaths config is not available.");
            return false;
        }

        private void Update()
        {
            if (_presets == null || _presets.Length == 0 || _toggleKey == null)
            {
                return;
            }

            if (!_toggleKey.Value.IsDown())
            {
                return;
            }

            _currentPreset = (_currentPreset + 1) % _presets.Length;
            ApplyPresetByIndex(_currentPreset);
        }

        internal void ApplyDefaultPreset(Player player)
        {
            if (player == null || player != Player.m_localPlayer)
            {
                return;
            }

            _currentPreset = 0;
            ApplyPresetByIndex(_currentPreset);
        }
    }

    // Valheim 1.0 added/uses Player.OnSpawned(bool). Target the signature explicitly;
    // targeting only the method name can become ambiguous when Harmony resolves overloads.
    [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned), new Type[] { typeof(bool) })]
    internal static class Player_OnSpawned_Patch
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance)
        {
            SpeedyPathsPresets.Instance?.ApplyDefaultPreset(__instance);
        }
    }
}
