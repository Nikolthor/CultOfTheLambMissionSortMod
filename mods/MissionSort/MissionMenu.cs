using System;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using Lamb.UI;
using Lamb.UI.FollowerSelect;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using src.UI.Menus;

namespace CotlMods.MissionSort
{
    /// <summary>
    /// The open missionary menu: adds the missions to the game's sorting list and keeps the rows in our order while
    /// one of them is chosen. Nothing is written to the save; the numbers come from the game.
    /// </summary>
    internal sealed class MissionMenu
    {
        private static MissionMenu _open;

        private readonly UIMissionaryMenuController _menu;
        private readonly List<Mission> _missions;
        private readonly Dictionary<FollowerInformationBox, string> _roles = new Dictionary<FollowerInformationBox, string>();
        private List<FollowerSelectEntry> _gameOrder;
        private int _gameMethods;
        private Vector4? _buttonMargin;
        private Mission _mission; // null: one of the game's own orders
        private readonly HashSet<int> _requested;

        private MissionMenu(UIMissionaryMenuController menu)
        {
            _menu = menu;
            FollowerSelectEntry anyone = menu.FollowerSelectEntries.FirstOrDefault(e => e.AvailabilityStatus == FollowerSelectEntry.Status.Available) ?? menu.FollowerSelectEntries[0];
            _missions = Missions.Offered(menu._missionInfoCardController.Card1, anyone.FollowerInfo);
            _requested = Requested(menu);
        }

        private static MissionMenu Of(object menu) => _open != null && _open._menu != null && ReferenceEquals(_open._menu, menu) ? _open : null;

        /// <summary>Before the game builds the rows: a remembered mission sorts the entries, so nothing jumps later.</summary>
        public static void Opening(UIMissionaryMenuController menu)
        {
            _open = null;
            // Other mods borrow this screen for their own choices, some as a missionary house too (SuperchargedFollowers).
            // Only somebody who sends followers on missions waits for the chosen mission.
            if (menu._followerSelectionType != UpgradeSystem.Type.Building_Missionary || menu.OnMissionaryChosen == null) return;
            if (menu.FollowerSelectEntries == null || menu.FollowerSelectEntries.Count == 0) return;
            Plugin.Settings.Reload();
            var open = new MissionMenu(menu);
            if (open._missions.Count == 0) return;
            string last = Plugin.Settings.LastMission;
            // Nothing chosen yet, or this cult doesn't have that mission: the first one, so that the mod can be seen.
            open._mission = Same(last, ModSettings.GameOrder) ? null : open._missions.FirstOrDefault(m => Same(m.Key, last)) ?? open._missions[0];
            if (open._mission != null)
            {
                open._gameOrder = menu.FollowerSelectEntries.OrderBy(e => e.AvailabilityStatus == FollowerSelectEntry.Status.Available ? 0 : 1).ToList();
                menu.FollowerSelectEntries = open.Order(open._gameOrder);
            }
            _open = open;
        }

        /// <summary>The game has filled its sorting list and made the first rows.</summary>
        public static void Opened(UIMissionaryMenuController menu)
        {
            MissionMenu open = Of(menu);
            if (open == null) return;
            MMDropdown list = menu._sortingDropdown.Dropdown;
            open._gameMethods = menu._sortingMethods.Length;
            list.PrefillContent(menu._sortingMethods.Concat(open._missions.Select(m => $"{m.Icon} {m.Name}")).ToArray());
            list.OnValueChanged = (Action<int>)Delegate.Combine(list.OnValueChanged, new Action<int>(i => Plugin.Safely(() => open.Chosen(i))));
            list.OnOpenDropdownOverlay = (Action)Delegate.Combine(list.OnOpenDropdownOverlay, new Action(() => Plugin.Safely(open.FitList)));
            Plugin.Safely(() => PresetSwitch.Add(menu, () => open._mission != null));
            if (open._mission != null)
            {
                int index = open._gameMethods + open._missions.IndexOf(open._mission);
                list.ContentIndex = index;
                menu._currentSortingMethod = index;
                open.FitButton(index);
                open.WriteNumbers();
            }
        }

        /// <summary>All rows are there. Runs after other mods that reorder them here (QoL's requested followers).</summary>
        public static void Ready(UIFollowerSelectMenuController menu)
        {
            MissionMenu open = Of(menu);
            if (open == null || open._mission == null) return;
            // "Default" in the game's list means the order of these entries: give it back.
            menu.FollowerSelectEntries = open._gameOrder;
            open.Apply(false);
        }

        /// <summary>The card opens on the chosen mission.</summary>
        public static MMButton ButtonFor(MissionInfoCard card)
        {
            if (_open == null || _open._menu == null || _open._mission == null) return null;
            MissionButton button = Missions.Buttons(card).FirstOrDefault(b => b.gameObject.activeInHierarchy && b.Type == _open._mission.Type);
            return button != null ? button.Button : null;
        }

        /// <summary>A setting was changed while the menu is open.</summary>
        public static void Refresh()
        {
            if (_open == null || _open._menu == null || _open._mission == null) return;
            // With the card in front the rows are sorted behind it, and the selection stays where it is.
            _open.Apply(!_open._menu._choosingFollower);
        }

        // Runs right after the game's own handler for the same choice.
        private void Chosen(int index)
        {
            _mission = index >= _gameMethods && index - _gameMethods < _missions.Count ? _missions[index - _gameMethods] : null;
            Plugin.Settings.LastMission = _mission?.Key ?? ModSettings.GameOrder;
            FitButton(index);
            if (_mission == null)
            {
                RestoreRoles();
                return;
            }
            if (_gameOrder == null) _gameOrder = _menu.FollowerSelectEntries;
            Apply(true);
        }

        private List<FollowerSelectEntry> Order(IReadOnlyList<FollowerSelectEntry> entries)
        {
            List<Candidate> rated = Missions.Rate(entries, _mission.Type);
            foreach (Candidate c in rated.Where(c => c.Available))
            {
                c.Requested = _requested.Contains(entries[c.Index].FollowerInfo.ID);
                if (Plugin.Settings.First == Criterion.OldAge) c.Aging = OldAge.Order(FollowerBrain.GetOrCreateBrain(entries[c.Index].FollowerInfo), Plugin.Settings.ShowAge);
            }
            return MissionOrder.Sort(rated, Plugin.Settings.First, Plugin.Settings.Tolerance).Select(c => entries[c.Index]).ToList();
        }

        private static HashSet<int> Requested(UIMissionaryMenuController menu)
        {
            if (!OtherMods.RequestedFirst) return new HashSet<int>();
            try
            {
                return new HashSet<int>(menu.FollowerSelectEntries.Where(e => menu.DoesFollowerHaveObjective(e.FollowerInfo)).Select(e => e.FollowerInfo.ID));
            }
            finally
            {
                // The game empties a list made this early and never fills it again: its own quest marks would be gone.
                menu._cachedObjectives = null;
            }
        }

        private static bool Same(string a, string b) => string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);

        // The same steps as the game's OnSortingMethodChanged after its own sorting.
        private void Apply(bool toTop)
        {
            List<FollowerSelectEntry> order = Order(_gameOrder);
            var place = new Dictionary<FollowerSelectEntry, int>();
            for (int i = 0; i < order.Count; i++) place[order[i]] = i;
            _menu._followerInfoBoxes = _menu._followerInfoBoxes.OrderBy(b => place.TryGetValue(b.FollowerSelectEntry, out int p) ? p : int.MaxValue).ToList();
            for (int i = 0; i < _menu._followerInfoBoxes.Count; i++) _menu._followerInfoBoxes[i].transform.SetSiblingIndex(i);
            WriteNumbers();
            if (!toTop || _menu._followerInfoBoxes.Count == 0) return;
            // The game goes to 0, which is the bottom, and gets back up only through the selection of a gamepad.
            _menu._scrollRect.normalizedPosition = Vector2.one;
            FollowerInformationBox first = _menu._followerInfoBoxes.FirstOrDefault(b => b.FollowerSelectEntry.AvailabilityStatus == FollowerSelectEntry.Status.Available);
            _menu.OverrideDefaultOnce((first != null ? first : _menu._followerInfoBoxes[0]).Button);
        }

        /// <summary>
        /// The card's own words; in English it says "1 days". In Arabic a text runs from right to left, and the game turns
        /// its numbers round for that.
        /// </summary>
        public static string Days(int n)
        {
            string days = string.Format(ScriptLocalization.UI_Generic.Days, LocalizeIntegration.ReverseText(n.ToString()));
            return days == "1 days" ? "1 day" : days;
        }

        /// <summary>"84% · 1 day" in place of the row's age and time in the cult.</summary>
        private void WriteNumbers()
        {
            if (!Plugin.Settings.ShowNumbers)
            {
                RestoreRoles();
                return;
            }
            List<FollowerInformationBox> boxes = _menu._followerInfoBoxes.Where(b => b.FollowerRole != null && b.FollowerSelectEntry != null).ToList();
            List<Candidate> rated = Missions.Rate(boxes.Select(b => b.FollowerSelectEntry).ToList(), _mission.Type);
            for (int i = 0; i < boxes.Count; i++)
            {
                if (!rated[i].Available) continue;
                if (!_roles.ContainsKey(boxes[i])) _roles[boxes[i]] = boxes[i].FollowerRole.text;
                Candidate c = rated[i];
                string chance = LocalizeIntegration.ReverseText($"{c.Percent}%").Colour(StaticColors.ColorForThreshold(c.Chance));
                string age = Plugin.Settings.First == Criterion.OldAge ? " · " + OldAge.Text(FollowerBrain.GetOrCreateBrain(boxes[i].FollowerInfo), Plugin.Settings.ShowAge) : "";
                // A disciple's name shows an icon where others have their level.
                string level = boxes[i].FollowerInfo.IsDisciple ? $"{ScriptLocalization.Interactions.Level} {c.Level.ToNumeral()} · " : "";
                boxes[i].FollowerRole.text = $"{level}{_mission.Icon} {chance} · {Days(c.Days)}{age}";
            }
        }

        /// <summary>
        /// A resource has a longer name than the game's own orders, and in most languages it would go to a second line.
        /// There is room on the left of the button: let the line grow that way.
        /// </summary>
        private void FitButton(int index)
        {
            MMDropdown button = _menu._sortingDropdown.Dropdown;
            TMP_Text text = button._text;
            if (_buttonMargin == null) _buttonMargin = text.margin;
            float missing = text.GetPreferredValues(button.Content[index]).x + 1f - (text.rectTransform.rect.width - _buttonMargin.Value.x - _buttonMargin.Value.z);
            text.margin = _buttonMargin.Value - new Vector4(Mathf.Max(0f, missing), 0f, 0f, 0f);
        }

        /// <summary>
        /// The opened sorting list has a fixed height for five entries, and above 1080p it hangs over the bottom of the
        /// screen. Ours is longer: stand it on its button and let it grow upwards.
        /// </summary>
        private void FitList()
        {
            MMDropdown button = _menu._sortingDropdown.Dropdown;
            UIDropdownOverlayController list = button._dropdownOverlayController;
            if (list == null) return;
            RectTransform frame = list._dropdownRectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(list._contentContainer);
            var corners = new Vector3[4]; // bottom left, top left, top right, bottom right
            ((RectTransform)frame.GetComponentInParent<Canvas>().rootCanvas.transform).GetWorldCorners(corners);
            float screenTop = corners[1].y;
            ((RectTransform)button.transform).GetWorldCorners(corners);
            float buttonTop = corners[1].y;

            float around = frame.rect.height - list._scrollRect.viewport.rect.height;
            float room = (screenTop - buttonTop) / frame.lossyScale.y * 0.85f;
            float height = Mathf.Min(list._contentContainer.rect.height + around, room);
            float grow = height - frame.rect.height;
            if (grow > 0f)
            {
                // The ornament at the bottom is fastened to the top of the frame.
                foreach (RectTransform part in frame)
                {
                    bool atBottom = part.anchorMin.y == 1f && part.anchorMax.y == 1f && -part.anchoredPosition.y > frame.rect.height * 0.75f;
                    if (atBottom) part.anchoredPosition -= new Vector2(0f, grow);
                }
                frame.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            }
            frame.GetWorldCorners(corners);
            frame.position += new Vector3(0f, buttonTop - corners[0].y, 0f);
        }

        private void RestoreRoles()
        {
            foreach (KeyValuePair<FollowerInformationBox, string> r in _roles)
            {
                if (r.Key != null && r.Key.FollowerRole != null) r.Key.FollowerRole.text = r.Value;
            }
            _roles.Clear();
        }
    }
}
