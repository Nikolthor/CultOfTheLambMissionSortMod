using System.Collections.Generic;
using System.Linq;
using Lamb.UI.FollowerSelect;
using UnityEngine;
using src.UI.Menus;
using ITEM = InventoryItem.ITEM_TYPE;

namespace CotlMods.MissionSort
{
    /// <summary>A mission of the menu. Key is what the config remembers: the seed changes daily, "SEEDS" stays.</summary>
    internal sealed class Mission
    {
        public ITEM Type;
        public string Key;
        public string Icon;
        public string Name;
    }

    /// <summary>Asks the game: which missions there are, and what chance and how many days a follower has.</summary>
    internal static class Missions
    {
        public static StructureBrain.TYPES House()
        {
            List<Structures_Missionary> houses = StructureManager.GetAllStructuresOfType<Structures_Missionary>();
            return houses.Count > 0 ? houses[0].Data.Type : StructureBrain.TYPES.MISSIONARY;
        }

        /// <summary>
        /// The missions the card offers, in its order and its words. The game's own card decides (it is filled in for any
        /// follower and asked which buttons are left), so a mission added by an update needs nothing here.
        /// </summary>
        public static List<Mission> Offered(MissionInfoCard card, FollowerInfo anyone)
        {
            // Filling the card in replaces "seeds" by the seed of the day; what the button was before is remembered.
            Dictionary<MissionButton, ITEM> before = Buttons(card).ToDictionary(b => b, b => b.Type);
            Random.State random = Random.state;
            try
            {
                card.Configure(anyone);
            }
            finally
            {
                // It skips the follower it already holds; let the game fill it in from the start when it shows the card.
                card._followerInfo = null;
                Random.state = random;
            }
            return Buttons(card).Where(b => b.gameObject.activeSelf).Select(b => new Mission
            {
                Type = b.Type,
                Key = (before.TryGetValue(b, out ITEM type) ? type : b.Type).ToString(),
                Icon = b._icon.text,
                Name = b._titleText.text,
            }).GroupBy(m => m.Type).Select(g => g.First()).ToList();
        }

        /// <summary>The card's own buttons, then those a mod has put on it without adding them to its list (COTL_API's custom missions).</summary>
        public static List<MissionButton> Buttons(MissionInfoCard card) =>
            card.MissionButtons.Concat(card.GetComponentsInChildren<MissionButton>(true)).Where(b => b != null).Distinct().ToList();

        public static List<Candidate> Rate(IReadOnlyList<FollowerSelectEntry> entries, ITEM mission)
        {
            StructureBrain.TYPES house = House();
            // The game's own duration call seeds Unity's random; leave it as it was.
            Random.State random = Random.state;
            try
            {
                return entries.Select((e, i) =>
                {
                    var c = new Candidate { Index = i, Available = e.AvailabilityStatus == FollowerSelectEntry.Status.Available };
                    if (!c.Available) return c;
                    c.Level = e.FollowerInfo.XPLevel;
                    c.Chance = MissionaryManager.GetChance(mission, e.FollowerInfo, house);
                    c.Days = MissionaryManager.GetDurationDeterministic(e.FollowerInfo, mission);
                    c.Unfit = c.Chance < 1f && IsUnfit(FollowerBrain.GetOrCreateBrain(e.FollowerInfo));
                    return c;
                }).ToList();
            }
            finally
            {
                Random.state = random;
            }
        }

        // What MissionaryManager.GetBaseChanceMultiplier takes points off for.
        private static bool IsUnfit(FollowerBrain brain) =>
            brain.CurrentState?.Type == FollowerStateType.Exhausted || brain.CurrentState?.Type == FollowerStateType.Drunk ||
            brain.HasTrait(FollowerTrait.TraitType.MissionaryTerrified);
    }
}
