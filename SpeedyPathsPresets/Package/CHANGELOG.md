# Changelog

## 0.2.1

- Fixed the Windows release build by removing the duplicate `Environment.props` import.
- Release packaging no longer depends on a Valheim install, deploy profile, or the legacy `pdb2mdb` tool.
- Improved publish errors and removed stale packaged DLLs before creating the release archive.

## 0.2.0

- Ported the plugin to the Valheim 1.0.x modding stack.
- Updated Jotunn to the 2.30.x Valheim 1.0-compatible line.
- Updated the Thunderstore BepInEx dependency to the current Valheim pack.
- Explicitly targets `Player.OnSpawned(bool)` to avoid Harmony overload ambiguity introduced by Valheim 1.0.
- Applies the automatic default preset only for the local player.
- Removed the Thunderstore dependency on the Early Access `Nextek-SpeedyPaths-1.0.9` package. The Valheim 1.0 SpeedyPaths port is expected to keep the plugin GUID `nex.SpeedyPaths`.
- Removed legacy Unity assembly-copy build steps and stale Early Access assembly coupling.
- Hardened preset parsing against empty and duplicate names.
- Added Harmony cleanup on plugin unload.

## 0.1.0

- Initial Thunderstore-ready release.
- Added configurable preset names.
- Added hotkey switching between presets.
- Added global and detailed SpeedyPaths preset modes.
- Added automatic application of the first preset after player spawn.
