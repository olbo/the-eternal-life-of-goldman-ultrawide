# The Eternal Life of Goldman Demo Ultrawide

A BepInEx 6 plugin for the Windows x64 Steam demo (app 4315490, build 25939232, Unity 6000.0.73f1 IL2CPP).

On displays wider than 16:9 the plugin uses the desktop resolution in borderless fullscreen, adjusts the BlackBars overlay and window backgrounds, and keeps the intro's paired video textures at 16:9. Gameplay expands horizontally. The HUD stays inside the original central area. The display menu offers one native resolution while the plugin is active. Restart after changing the desktop mode. On 16:9 and narrower displays the plugin skips all hooks.

## Installation

1. Close the game. Remove any other Goldman ultrawide plugin and restore any manual edits first.
2. If needed, extract [BepInEx 6 build 755 for Unity IL2CPP Windows x64](https://builds.bepinex.dev/projects/bepinex_be/755/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.755%2B3fab71a.zip) beside GoldmanDemo.exe. Use the Windows build on Proton too.
3. Extract GoldmanDemoUltrawide.zip there. Check for `BepInEx/plugins/GoldmanDemoUltrawide.dll`. The separate GoldmanDemoUltrawide folder contains documentation, license and source.
4. On Proton set Steam launch options to `WINEDLLOVERRIDES="winhttp=n,b" %command%`.
5. Launch the demo. Allow extra time and network access on first launch for BepInEx to generate interop assemblies. Check `BepInEx/LogOutput.log` for Goldman Demo Ultrawide and scene dimensions.

To uninstall, close the game, remove the plugin DLL and documentation folder, then select your preferred resolution in the game. Keep the Proton override if other mods use BepInEx.

## Build and package

Install the .NET 8 SDK and run the demo with BepInEx once. From this directory run

```sh
dotnet msbuild -restore -t:Package -p:Configuration=Release -p:GamePath="/absolute/path/to/The Eternal Life of Goldman Demo"
```

The plugin archive in dist/ excludes BepInEx and all game assemblies.

## Verification

Tested on Proton 11 with virtual displays. Compare the first Festival bridge before moving at 3840×2160 without the plugin and at 5120×2160 with it. The bridge and character should keep their height, with more scenery visible at both ends. Also checked the pause screen at 5120×2160 and intro playback, skipping and Festival gameplay at 3440×1440. Verified that 3840×2160 skips all hooks and retains the original gameplay framing. Display menu interaction, native Windows, later scenes, boss transitions and the full game remain unverified.

## Credits

Adapted from [p1xel8ted's Goldman fix](https://github.com/p1xel8ted/UltrawideFixes/tree/c0901dae3512727104d4d2f1ac22b73e55a5f5e8/src/TheEternalLifeOfGoldman/TheEternalLifeOfGoldman), copyright 2023–2026 p1xel8ted. Distributed under GPL-3.0 (see LICENSE). This demo adaptation skips standard displays, simplifies resolution handling and omits optional graphics overrides, configuration UI and camera field writes.
