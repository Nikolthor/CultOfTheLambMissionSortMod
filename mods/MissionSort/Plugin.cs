using System;
using BepInEx;
using BepInEx.Logging;
using CotlMods.MissionSort.Patches;
using HarmonyLib;

namespace CotlMods.MissionSort
{
    /// <summary>
    /// Mission Sort. Checked against game build 27132732 (1.5.26).
    /// Adds the missions to the sorting list of the missionary menu (MissionMenu), sorts the followers for the chosen one
    /// (MissionOrder) and writes its chance and days into the rows. Every number comes from the game (Missions).
    /// Writes nothing to the save. Never touches the achievement code (AchievementsWrapper, Steamworks).
    /// </summary>
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, "Mission Sort", MyPluginInfo.PLUGIN_VERSION)]
#if DEBUG
    // A Debug build runs only next to DevSafety, the author's private test harness (blocks achievements, sends saves to a
    // sandbox), so testing can never unlock an achievement. Without it BepInEx will not load a Debug build. Do not remove;
    // build Release to play.
    [BepInDependency("cotl.dev.devsafety", BepInDependency.DependencyFlags.HardDependency)]
#endif
    public sealed class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        internal static ModSettings Settings;

        private void Awake()
        {
            Log = Logger;
            Settings = new ModSettings(Config);
            Settings.Changed += () => Safely(MissionMenu.Refresh);
            try
            {
                new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
            }
            catch (Exception e)
            {
                // After a game update: the menu stays as the game made it.
                new Harmony(MyPluginInfo.PLUGIN_GUID).UnpatchSelf();
                Log.LogError($"The missionary menu has changed, the mod is off: {e}");
                return;
            }
            Log.LogInfo($"Mission Sort {MyPluginInfo.PLUGIN_VERSION} loaded; {Settings}");
        }

        /// <summary>Everything the game calls goes through here: a failure of ours must never break the menu.</summary>
        internal static void Safely(Action step)
        {
            try
            {
                step();
            }
            catch (Exception e)
            {
                Log.LogError(e);
            }
        }
    }
}
