using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;
using UnityEngine;


namespace FontReplacer;


[BepInPlugin("chaoray.fontreplacer", "Font Replacer", "1.0.0")]
public class Plugin : BasePlugin
{
    public static TMP_FontAsset TMPTranslateFont;
    public static ConfigEntry<string> SystemFontNameConfig;

    public override void Load()
    {
        SystemFontNameConfig = Config.Bind<string>("config", "SystemFontName", "Microsoft YaHei", "The name of any compatible font installed on your system.");
        LoadFont();
        Harmony.CreateAndPatchAll(typeof(Plugin));
        Log.LogInfo("Font Replacer Plugin Loaded.");
    }

    public void LoadFont()
    {
        string userFontName = SystemFontNameConfig.Value;
        string[] systemFontNames = Font.GetOSInstalledFontNames();
        bool matched = false;
        for (int i = 0; i < systemFontNames.Length; i++)
        {
            if (systemFontNames[i] == userFontName)
            {
                matched = true;
            }
        }

        if (matched)
        {
            TMPTranslateFont = TMP_FontAsset.CreateFontAsset(userFontName, "");
            Log.LogInfo($"TextMeshPro font asset from '{userFontName}' created successfully.");
        } else
        {
            Log.LogError($"Font '{userFontName}' was not found on this system.");
            Log.LogInfo("Please specify a valid font from the available system fonts listed below:");
            for (int i = 0; i < systemFontNames.Length; i++)
            {
                Log.LogInfo($"[{i}] {systemFontNames[i]}");
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
    public static void TMPFontPatch(TextMeshProUGUI __instance)
    {
        if (TMPTranslateFont == null) return;

        if (__instance.font != null && __instance.font.name != TMPTranslateFont.name)
        {
            __instance.font = TMPTranslateFont;
        }
    }
}
