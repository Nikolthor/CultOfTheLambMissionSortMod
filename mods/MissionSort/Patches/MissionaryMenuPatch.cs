using HarmonyLib;
using Lamb.UI;
using Lamb.UI.FollowerSelect;
using src.UI.Menus;

namespace CotlMods.MissionSort.Patches
{
    /// <summary>
    /// Hooks on the missionary menu. A failure of ours must never break the menu, so each hook logs and steps aside.
    /// The sorting itself lives in the game's generic base class (UIFollowerSelectBase&lt;T&gt;), which Harmony can't patch
    /// safely; these overrides are ordinary methods.
    /// </summary>
    [HarmonyPatch]
    internal static class MissionaryMenuPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(UIMissionaryMenuController), nameof(UIMissionaryMenuController.OnShowStarted))]
        private static void Opening(UIMissionaryMenuController __instance) => Plugin.Safely(() => MissionMenu.Opening(__instance));

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIMissionaryMenuController), nameof(UIMissionaryMenuController.OnShowStarted))]
        private static void Opened(UIMissionaryMenuController __instance) => Plugin.Safely(() => MissionMenu.Opened(__instance));

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        [HarmonyPatch(typeof(UIFollowerSelectMenuController), nameof(UIFollowerSelectMenuController.OnShowFinished))]
        private static void Ready(UIFollowerSelectMenuController __instance) => Plugin.Safely(() => MissionMenu.Ready(__instance));

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MissionInfoCard), nameof(MissionInfoCard.FirstAvailableButton))]
        private static void FirstButton(MissionInfoCard __instance, ref MMButton __result)
        {
            MMButton ours = null;
            Plugin.Safely(() => ours = MissionMenu.ButtonFor(__instance));
            if (ours != null) __result = ours;
        }
    }
}
