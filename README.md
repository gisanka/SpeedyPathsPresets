# SpeedyPaths Preset Switcher — Valheim 1.0 port

A Valheim companion mod for SpeedyPaths. It lets players define multiple SpeedyPaths configurations and switch between them in game with a configurable hotkey.

This branch/project is ported from the Early Access version to the **Valheim 1.0.x** modding stack.

## Port changes

- Jotunn updated from 2.29.0 to 2.30.2, the 1.0-compatible line.
- `Player.OnSpawned(bool)` is patched explicitly to avoid Harmony overload ambiguity on Valheim 1.0.
- BepInEx package metadata updated to 5.4.2351.
- The old Early Access Thunderstore dependency `Nextek-SpeedyPaths-1.0.9` was removed from `manifest.json` so a mod manager does not reinstall the incompatible EA SpeedyPaths build.
- The runtime hard dependency still uses `nex.SpeedyPaths`, so the separately ported SpeedyPaths 1.0 build should keep that GUID.
- Legacy Unity assembly-copy steps were removed because this plugin has no Unity assets and those steps coupled the project to stale Early Access game assemblies.

The Thunderstore-facing README lives in `SpeedyPathsPresets/README.md`.

## Development setup

1. Install the .NET SDK with .NET Framework targeting support.
2. Install Valheim 1.0.x with BepInExPack Valheim, Jotunn 2.30.x, and your Valheim 1.0-compatible SpeedyPaths port.
3. Configure your local Valheim paths in `Environment.props`:
   - `VALHEIM_INSTALL`
   - `BEPINEX_PATH`
   - `MOD_DEPLOYPATH`
4. Build with:

```powershell
.\build.bat
```

or:

```powershell
dotnet build SpeedyPathsPresets.sln -c Release
```

The project targets `.NET Framework 4.8`. Jotunn 2.30.2's NuGet package targets .NET Framework 4.6.2 and is compatible with `net48`.

## Release output

A Release build creates the Thunderstore-ready zip at:

```text
SpeedyPathsPresets/bin/Release/net48/SpeedyPathsPresets.zip
```
