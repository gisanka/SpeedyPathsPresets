# SpeedyPaths Preset Switcher

Create multiple SpeedyPaths configurations and switch between them with a hotkey.

This is the **Valheim 1.0.x port** of the companion mod for SpeedyPaths. It reads the SpeedyPaths config entries, creates matching preset sections, and applies the selected preset back to SpeedyPaths while you play.

## Requirements

- Valheim 1.0.x
- BepInExPack Valheim 5.4.2351 or newer compatible 5.4.x build
- Jotunn 2.30.2 or newer compatible 2.30.x build
- A **Valheim 1.0-compatible SpeedyPaths port** using the original plugin GUID `nex.SpeedyPaths`

> The old Thunderstore package `Nextek-SpeedyPaths-1.0.9` is an Early Access build. It is intentionally not listed as an automatic package dependency in this port.

## Features

- Switch between named SpeedyPaths presets with one configurable key.
- Ability to use global values for all speed and stamina modifiers.
- Presets are prefilled with SpeedyPaths' default values.
- On each local-player spawn the first preset is activated.
- Compatible with the Valheim 1.0 `Player.OnSpawned(bool)` signature.

## Installation

### Local / mod-manager profile

1. Install BepInExPack Valheim and Jotunn.
2. Install your Valheim 1.0-compatible SpeedyPaths build.
3. Copy `SpeedyPathsPresets.dll` into `BepInEx/plugins/SpeedyPathsPresets/`.
4. Start Valheim once so the config file is generated.

## Configuration

The config file is created at:

```text
BepInEx/config/maxime.SpeedyPathsPresets.cfg
```

Important options:

- `General > ToggleKey`: Key used to switch to the next preset. Default: `F4`.
- `Presets > PresetNames`: Comma-separated list of presets. Default: `Default,FastTravel`.
- `Presets > GeneratePresetConfigs`: Set to `true` after changing the preset list to generate config entries for the new presets. The option resets itself to `false`.

Each preset gets its own section named `Preset: <Name>`.

The `Default` preset uses `SetAllValuesToSameLevel = false`. Its values are initially copied from SpeedyPaths defaults.

The `FastTravel` preset uses `SetAllValuesToSameLevel = true` with `SpeedModifier_Global = 3` and `StaminaModifier_Global = 0.1` by default.

## Valheim 1.0 notes

Valheim 1.0 introduced an overloaded/changed `Player.OnSpawned` API. This port explicitly patches `Player.OnSpawned(bool)` instead of patching the method name without a signature, preventing Harmony from resolving the wrong overload or throwing an ambiguity error.

The companion still talks to SpeedyPaths through its BepInEx config file and therefore does not depend on SpeedyPaths implementation internals. The SpeedyPaths 1.0 port should keep these config sections for full compatibility:

```text
SpeedModifiers
StaminaModifiers
SpeedModifiers_Biomes
StaminaModifiers_Biomes
```

The original SpeedyPaths 1.0.9 uses those sections and the GUID `nex.SpeedyPaths`.

## Multiplayer note

SpeedyPaths has server-authoritative configuration support. When a remote server enforces its SpeedyPaths values, changing local config entries may not change the effective values returned by SpeedyPaths. This preset switcher is therefore primarily intended for local/single-player use unless the server-side SpeedyPaths configuration is designed to allow the same behavior.

## Build

Configure your paths in `Environment.props`, then run:

```powershell
.\build.bat
```

or:

```powershell
dotnet build SpeedyPathsPresets.sln -c Release
```

The project intentionally remains on `net48`: Jotunn 2.30.2 ships its development package for .NET Framework 4.6.2 and is compatible with `net48`.

## Source

https://github.com/gisanka/SpeedyPathsPresets
