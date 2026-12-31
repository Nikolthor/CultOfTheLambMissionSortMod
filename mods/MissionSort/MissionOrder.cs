using System;
using System.Collections.Generic;
using System.Linq;

namespace CotlMods.MissionSort
{
    /// <summary>What the game says about one follower on one mission. Only Index and Available are filled in for a busy one.</summary>
    internal sealed class Candidate
    {
        public int Index;       // place in the game's own order, the last tie-break
        public bool Available;
        public bool Requested;  // has a quest to go on a mission, and another mod wants such followers on top
        public bool Unfit;      // exhausted, drunk or terrified of missions, and it lowers the chance
        public int Level;
        public int Days;
        public float Chance;    // 0..1
        public int Aging;       // what the row says about old age, the soonest lowest (OldAge.Order); only for Criterion.OldAge

        /// <summary>As the menu shows it. Compared in this form: 82% for one day must not stand below 82% for three.</summary>
        public int Percent => (int)(Chance * 100f);
    }

    /// <summary>What comes first; chance, days and level follow.</summary>
    public enum Criterion
    {
        Chance,
        Days,
        Level,
        OldAge,
    }

    /// <summary>
    /// The order itself, without the game. Those who can't go last; the exhausted, drunk and terrified before them; then what
    /// comes first (chance, days, level or old age), and among equals the followers whose chance is almost the best, by days and level.
    /// </summary>
    internal static class MissionOrder
    {
        public static List<Candidate> Sort(IEnumerable<Candidate> all, Criterion first, int tolerance)
        {
            List<Candidate> list = all.ToList();
            int Group(Candidate c) => first == Criterion.Days ? c.Days : first == Criterion.Level ? c.Level : first == Criterion.OldAge ? c.Aging : 0;

            // The best chance is looked for among equals: everybody, or those with the same days, level or old age.
            var best = new Dictionary<int, int>();
            foreach (Candidate c in list.Where(c => c.Available && !c.Unfit))
            {
                best[Group(c)] = best.TryGetValue(Group(c), out int b) ? Math.Max(b, c.Percent) : c.Percent;
            }
            bool Near(Candidate c) => !c.Unfit && best.TryGetValue(Group(c), out int b) && c.Percent >= b - tolerance;

            // Busy followers are equal in everything but Index, so they keep the game's order.
            return list
                .OrderBy(c => c.Available ? 0 : 1)
                .ThenBy(c => c.Requested ? 0 : 1)
                .ThenBy(c => c.Unfit ? 1 : 0)
                .ThenBy(Group)
                .ThenBy(c => Near(c) ? 0 : 1)
                .ThenByDescending(c => Near(c) ? 0 : c.Percent)
                .ThenBy(c => c.Days)
                .ThenBy(c => c.Level)
                .ThenByDescending(c => c.Chance)
                .ThenBy(c => c.Index)
                .ToList();
        }
    }
}
