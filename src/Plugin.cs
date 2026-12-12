// Adapted from p1xel8ted's UltrawideFixes, GPL-3.0. Modified 2026-12-12.
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace GoldmanDemoUltrawide;

[BepInPlugin(Id, "Goldman Demo Ultrawide", "0.1.1")]
[BepInProcess("GoldmanDemo.exe")]
[BepInIncompatibility("p1xel8ted.theeternallifeofgoldman.ultrawide")]
public sealed class Plugin : BasePlugin
{
    private const string Id = "olbo.goldmandemo.ultrawide";
    private static int width, height;
    private static float Aspect => (float)width / height;

    public override void Load()
    {
        // In exclusive fullscreen, currentResolution can be the saved game mode.
        var mode = Screen.currentResolution;
        width = Config.Bind("Display", "Width", 0, "Set both dimensions to override automatic detection.").Value;
        height = Config.Bind("Display", "Height", 0, "Use 0 for automatic detection.").Value;
        if (width <= 0 || height <= 0)
        {
            var display = Display.main;
            width = display?.systemWidth ?? 0;
            height = display?.systemHeight ?? 0;
            if (width <= 0 || height <= 0)
            {
                width = mode.width;
                height = mode.height;
            }
        }

        Log.LogInfo($"Game mode {mode.width}x{mode.height}, target {width}x{height}.");
        if (height <= 0 || width * 9 <= height * 16)
        {
            Log.LogInfo($"Leaving {width}x{height} unchanged.");
            return;
        }

        Harmony.CreateAndPatchAll(typeof(Plugin), Id);
        SceneManager.sceneLoaded += (UnityAction<Scene, LoadSceneMode>)OnSceneLoaded;
        ApplyDisplay();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ApplyDisplay();

    private static void ApplyDisplay()
    {
        if (Screen.width != width || Screen.height != height || Screen.fullScreenMode != FullScreenMode.FullScreenWindow)
            Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(Screen), nameof(Screen.SetResolution), typeof(int), typeof(int), typeof(FullScreenMode), typeof(RefreshRate))]
    private static void ForceNativeResolution(ref int __0, ref int __1, ref FullScreenMode __2)
    {
        __0 = width;
        __1 = height;
        __2 = FullScreenMode.FullScreenWindow;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MainMenuOptionsDisplayPanel), nameof(MainMenuOptionsDisplayPanel.InitializeResolutions))]
    private static void ShowNativeResolution(MainMenuOptionsDisplayPanel __instance)
    {
        var panel = __instance;
        panel.resolutions.Clear();
        panel.resolutionTexts.Clear();
        panel.resolutions.Add(new Vector2Int(width, height));
        panel.resolutionTexts.Add($"{width}x{height}");
        panel.Resolution.Initialize(panel.resolutionTexts, 0, panel.Resolution.callback);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(AspectRatioFitter), nameof(AspectRatioFitter.OnEnable))]
    private static void FitBlackBars(AspectRatioFitter __instance)
    {
        if (__instance.name == "BlackBars") Fit(__instance);
    }

    private static void Fit(AspectRatioFitter fitter)
    {
        fitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
        fitter.aspectRatio = Aspect;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(WindowsStackLayer), nameof(WindowsStackLayer.AddWindow))]
    private static void FitWindowOverlays(BaseWindow window)
    {
        var content = window?.WindowContent;
        if (!content) return;
        for (var parent = content.transform; parent; parent = parent.parent)
            if (parent.name.Contains("DrawingWindow", StringComparison.OrdinalIgnoreCase)) return;

        foreach (var child in content.GetComponentsInChildren<RectTransform>(true))
        {
            if (child.name is not ("Background" or "WindowBackground" or "Vignette" or "Mask" or "DrawingVideo")) continue;
            var fitter = child.GetComponent<AspectRatioFitter>();
            if (!fitter) fitter = child.gameObject.AddComponent<AspectRatioFitter>();
            Fit(fitter);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(IntroVideoLayer), nameof(IntroVideoLayer.Prepare))]
    [HarmonyPatch(typeof(IntroVideoLayer), nameof(IntroVideoLayer.Play))]
    [HarmonyPatch(typeof(IntroVideoLayer), nameof(IntroVideoLayer.InitializeRenderTexture))]
    private static void FitIntroVideos(IntroVideoLayer __instance)
    {
        FitVideo(__instance.AlphaVideo);
        FitVideo(__instance.ColorVideo);
    }

    private static void FitVideo(VideoPlayer video)
    {
        if (!video) return;
        video.aspectRatio = VideoAspectRatio.FitVertically;
        var target = video.targetTexture;
        int videoWidth = (int)Math.Round(height * 16d / 9);
        if (!target || (target.width == videoWidth && target.height == height)) return;
        target.Release();
        target.width = videoWidth;
        target.height = height;
        target.Create();
    }
}
