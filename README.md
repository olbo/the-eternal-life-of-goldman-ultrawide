# The Eternal Life of Goldman Demo Ultrawide

Uses your desktop resolution in borderless fullscreen. Gameplay shows more scenery on both sides while keeping the original vertical framing and HUD placement. The display menu offers only the desktop resolution. On 16:9 and narrower displays the plugin does nothing.

## Gameplay comparison

The same spot on the Festival bridge in the Steam demo (build 25939232), captured on Proton 11. Open either image at full size to compare the character and bridge at the same pixel height.

**3840×2160 · Original**

![Original view of Goldman on the Festival bridge](https://raw.githubusercontent.com/olbo/the-eternal-life-of-goldman-ultrawide/trunk/screenshots/3840x2160.jpg)

**5120×2160 · Ultrawide**

![Wider view with more of the trees on the left and bridge on the right](https://raw.githubusercontent.com/olbo/the-eternal-life-of-goldman-ultrawide/trunk/screenshots/5120x2160.jpg)

[View the 3440×1440 capture](https://raw.githubusercontent.com/olbo/the-eternal-life-of-goldman-ultrawide/trunk/screenshots/3440x1440.jpg)

## Install

1. Close the demo and remove any other Goldman ultrawide fix.
2. Extract [BepInEx 6 build 755 for Unity IL2CPP Windows x64](https://builds.bepinex.dev/projects/bepinex_be/755/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.755%2B3fab71a.zip) beside `GoldmanDemo.exe` if needed.
3. Extract `GoldmanDemoUltrawide.zip` there. The DLL goes in `BepInEx/plugins/`.
4. On Proton, set Steam launch options to `WINEDLLOVERRIDES="winhttp=n,b" %command%`.

If the demo starts in a saved 16:9 mode, close it and set both `Width` and `Height` in `BepInEx/config/olbo.goldmandemo.ultrawide.cfg` to your desktop dimensions. Set both to `0` to restore automatic detection.

To uninstall, remove `BepInEx/plugins/GoldmanDemoUltrawide.dll` and the `GoldmanDemoUltrawide` documentation folder.

## Build

Install the .NET 8 SDK and run the demo with BepInEx once to generate interop assemblies. Build the ZIP in `dist/` with

```sh
dotnet msbuild -restore -t:Package -p:Configuration=Release -p:GamePath="/path/to/The Eternal Life of Goldman Demo"
```

Adapted from [p1xel8ted’s Goldman fix](https://github.com/p1xel8ted/UltrawideFixes/tree/c0901dae3512727104d4d2f1ac22b73e55a5f5e8/src/TheEternalLifeOfGoldman/TheEternalLifeOfGoldman) under [GPL-3.0](LICENSE).
