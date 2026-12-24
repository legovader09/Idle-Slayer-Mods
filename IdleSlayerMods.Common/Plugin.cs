using System.Reflection;
using HarmonyLib;
using IdleSlayerMods.Common;
using IdleSlayerMods.Common.Data;
using IdleSlayerMods.Common.Extensions;
using IdleSlayerMods.Common.HarmonyPatches;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Logging;
using MelonLoader.Pastel;

[assembly: MelonInfo(typeof(Plugin), MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION, MyPluginInfo.PLUGIN_AUTHOR)]
[assembly: MelonGame(MyPluginInfo.GAME_DEVELOPER, MyPluginInfo.GAME_NAME)]
[assembly: MelonPlatformDomain(MelonPlatformDomainAttribute.CompatibleDomains.IL2CPP)]
[assembly: MelonIncompatibleAssemblies("AntiSpashScreen", "AntiSplashScreen", "SilverRandomBoxFix", "NoSyncGameLoad")]
[assembly: MelonPriority(100)]
[assembly: MelonColor(1, 1, 255, 100)]
[assembly: MelonAuthorColor(1, 1, 155, 70)]

namespace IdleSlayerMods.Common;

/// <inheritdoc />
public class Plugin : MelonMod
{
    internal static readonly Settings Settings = new(MyPluginInfo.PLUGIN_GUID);
    internal static readonly MelonLogger.Instance Logger = Melon<Plugin>.Logger;

    /// <inheritdoc />
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        InitializeAntiSplashScreen(HarmonyInstance);

        foreach (var method in HarmonyInstance.GetPatchedMethods())
        {
            Logger.Debug($"Patched {method.FullDescription().Pastel(ColorARGB.GreenYellow)}");
        }
    }

    /// <inheritdoc />
    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName == "Title Screen")
        {
            ModUtils.RegisterComponent<TitleChanger>(false);
        }

        if (sceneName != "Game") return;
        ModUtils.RegisterComponent<ModHelper>();
        InitializeSilverRandomBoxFix();
    }

#if DEBUG
    /// <inheritdoc />
    public override void OnLateInitializeMelon()
    {
        Logger.Debug($"---Dumping(LoadGameSceneMethod)---");
        //DumpLoadGameSceneMethod();
        Logger.Debug($"---Dumping(Calls)---");
        ModUtils.PrintCalls();
    }
#endif

    private static void InitializeAntiSplashScreen(HarmonyLib.Harmony harmony)
    {
        if (Settings == null || !Settings.EnableAntiSplashScreen.Value) return;

        Logger.Msg($"---Started ({AntiSplashScreenPluginInfo.PLUGIN_GUID} v{AntiSplashScreenPluginInfo.PLUGIN_VERSION})---");

        Logger.Msg("Applying AntiSplashScreen Patches...");
        var antiSplashScreenPrefix = new HarmonyMethod(typeof(AntiSplashScreenPatch).GetMethod(nameof(AntiSplashScreenPatch.SplashScreenPrefix)));
        PatchAll(harmony, AntiSplashScreenPatch.GetTargetMethods(), antiSplashScreenPrefix);

        Logger.Msg("Applying PlayerInventory Patches...");
        var playerInventoryPrefix = new HarmonyMethod(typeof(PlayerInventoryPatch).GetMethod(nameof(PlayerInventoryPatch.PlayerInventoryPrefix)));
        PatchAll(harmony, PlayerInventoryPatch.GetTargetMethods(), playerInventoryPrefix);

        Logger.Msg("Applying Caller Patches...");
        var callerPrefix = new HarmonyMethod(typeof(CallerPatches).GetMethod(nameof(CallerPatches.HookPrefix)));
        PatchAll(harmony, CallerPatches.GetTargetMethods(), callerPrefix);

        if (Settings != null && Settings.CreateBackups.Value)
        {
            Logger.Msg($"---Creating Backup Saves---");
            ModUtils.CreateGameBackup();
            Logger.Msg($"---Backups Created---");
        }
    }

    // Patches each method on its own, so one that is missing or cannot be detoured on this platform
    // (macOS builds are compiled differently from Windows ones) does not stop the rest of the mod loading.
    private static void PatchAll(HarmonyLib.Harmony harmony, IEnumerable<MethodBase> methods, HarmonyMethod prefix)
    {
        var patched = 0;
        foreach (var method in methods)
        {
            if (method == null) continue; // Already logged by AntiSplashScreenHelper.ProcessMethod
            try
            {
                harmony.Patch(method, prefix: prefix);
                patched++;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to patch {method.FullDescription()}: {ex.Message}");
            }
        }

        // The caller scan only understands x86 code, so finding none is expected on Apple silicon.
        Logger.Msg($"Patched {patched} method(s)");
    }

    private static void InitializeSilverRandomBoxFix()
    {
        var lastTimeUsed = SilverRandomBoxManager.instance.lastTimeUsed;
        Logger.Msg($"\"Silver Random Box DateTime\" is set to \"{lastTimeUsed}\"({TimeManager.GetDateTime(lastTimeUsed).ToLocalTime()}) ");
        if (!(lastTimeUsed > TimeManager.lastWorkingTime)) return;

        var lastTime = TimeManager.lastWorkingTime - 30 * 60;
        SilverRandomBoxManager.instance.lastTimeUsed = lastTime;
        // ReSharper disable once SpecifyACultureInStringConversionExplicitly
        SaveManager.SetString("Silver Random Box DateTime", lastTime.ToString());
        Logger.Warning($"Silver Boxes were shadowbanned fixed DateTime to \"{lastTime}\"({TimeManager.GetDateTime(lastTime).ToLocalTime()})");
    }
}
