using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;

namespace CotlMods.MissionSort
{
    /// <summary>Settings of other mods that decide the same thing as we do. No reference to them is needed.</summary>
    internal static class OtherMods
    {
        private const string QoL = "p1xel8ted.cotl.CultOfQoLCollection";

        /// <summary>
        /// Cult of QoL's "Prioritize Requested Followers" (off by default): followers with a quest go to the top when a
        /// menu opens. Whoever has switched it on wants them there in our orders too.
        /// </summary>
        public static bool RequestedFirst
        {
            get
            {
                if (!Chainloader.PluginInfos.TryGetValue(QoL, out PluginInfo qol) || qol.Instance == null) return false;
                ConfigFile config = qol.Instance.Config;
                ConfigDefinition key = config.Keys.FirstOrDefault(d => d.Key == "Prioritize Requested Followers");
                return key != null && config[key].BoxedValue is bool on && on;
            }
        }
    }
}
