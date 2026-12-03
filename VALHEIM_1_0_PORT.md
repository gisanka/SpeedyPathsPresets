# Valheim 1.0 port notes

This port was made from the Early Access SpeedyPathsPresets 0.1.0 source.

## Compatibility decisions

### Player spawn Harmony patch

Valheim 1.0 uses `Player.OnSpawned(bool)`. The old patch only named `Player.OnSpawned`, which can become ambiguous when Harmony resolves overloaded methods. The port uses:

```csharp
[HarmonyPatch(typeof(Player), nameof(Player.OnSpawned), new Type[] { typeof(bool) })]
```

The postfix also verifies that the spawned player is `Player.m_localPlayer` before applying the default preset.

### Jotunn

Jotunn 2.30.0 was the first 2.30 release updated for Valheim 1.0.7. This project references 2.30.2.

### Target framework

The project remains `net48`. The Jotunn 2.30.2 development/NuGet package targets .NET Framework 4.6.2 and can be referenced by a .NET Framework 4.8 project.

### SpeedyPaths dependency

The BepInEx dependency remains the original GUID:

```text
nex.SpeedyPaths
```

The Thunderstore package dependency on `Nextek-SpeedyPaths-1.0.9` was removed because that package is an Early Access build. Use the separately ported Valheim 1.0 SpeedyPaths assembly instead.

The preset switcher expects the SpeedyPaths port to retain these config sections:

- `SpeedModifiers`
- `StaminaModifiers`
- `SpeedModifiers_Biomes`
- `StaminaModifiers_Biomes`

## Build verification

Build the project on the Windows development machine that has the current Valheim 1.0 assemblies and BepInEx/Jotunn profile installed. A successful compile alone is not enough: launch the game and confirm the Harmony patch applies without an `AmbiguousMatchException`, then verify `F4` switches presets and the first preset is reapplied after spawning.


## 0.2.1 build fix

JotunnLib imports `Environment.props` through `build/Paths.props`; `Directory.Build.props` must not import it a second time. Release packaging is now independent of Valheim/deploy paths and `pdb2mdb`.
