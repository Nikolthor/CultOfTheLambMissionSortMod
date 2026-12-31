using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx.Configuration;

namespace CotlMods.MissionSort
{
    public enum Preset
    {
        SaveLives,
        Balanced,
        QuickReturn,
        SaveLevels,
        BeforeOldAge,
        Custom,
    }

    /// <summary>
    /// Two values make the order: what comes first, and which chances count as almost the best.
    /// The preset decides; <see cref="_first"/> and <see cref="_tolerance"/> count only in Custom, and F1 shows the
    /// preset's values there.
    /// </summary>
    internal sealed class ModSettings
    {
        /// <summary>LastMission when the player went back to one of the game's own orders.</summary>
        public const string GameOrder = "NONE";

        private static readonly Preset[] Ready = { Preset.SaveLives, Preset.Balanced, Preset.QuickReturn, Preset.SaveLevels, Preset.BeforeOldAge };

        private readonly ConfigFile _file;
        private readonly ConfigEntry<Preset> _preset;
        private readonly ConfigEntry<Criterion> _first;
        private readonly ConfigEntry<int> _tolerance;
        private readonly ConfigEntry<AgeDisplay> _showAge;
        private readonly ConfigEntry<bool> _showNumbers;
        private readonly ConfigEntry<string> _lastMission;
        private readonly ConfigEntry<string> _ownOrder;
        private bool _quiet;
        private bool _toldUnsaved;

        /// <summary>A setting that changes the open menu was changed.</summary>
        public event Action Changed;

        public ModSettings(ConfigFile file)
        {
            _file = file;
            _preset = file.Bind("1. Order", "Preset", Preset.Balanced, new ConfigDescription(
                "Who comes first for the chosen resource.\n" +
                "SaveLives: the best chance to come back, then fewer days.\n" +
                "Balanced: fewer days and a lower level among followers whose chance is almost the best (up to 10 points lower).\n" +
                "QuickReturn: the fewest days, then the best chance.\n" +
                "SaveLevels: the lowest level, then almost the best chance and fewer days.\n" +
                "BeforeOldAge: those who will soon be too old for missions (or die of rot), then almost the best chance and fewer days.\n" +
                "Custom: your own two values below.", null, new ConfigurationManagerAttributes { Order = 4 }));
            _showAge = file.Bind("1. Order", "ShowAge", AgeDisplay.Icon, new ConfigDescription(
                "Only for BeforeOldAge: what the rows say about old age. The order goes by the same.\n" +
                "Age: the age, as in the game. It says little about somebody who came back from the dead.\n" +
                "Icon: a colour. Red: 5 days or less until old age, orange: 10, yellow: 15, green: more. The game keeps this limit hidden.\n" +
                "Days: the exact number of days until old age.",
                null, new ConfigurationManagerAttributes { Order = 3, DispName = "Show old age as (Before Old Age)" }));
            _first = file.Bind("1. Order", "ComesFirst", FirstOf(Preset.Balanced), new ConfigDescription(
                "What comes first: the chance, the number of days, the level or old age.\n" +
                "Changing it switches the preset. In the file it counts only with Preset = Custom.",
                null, new ConfigurationManagerAttributes { Order = 2, DispName = "What comes first" }));
            _tolerance = file.Bind("1. Order", "ChanceTolerance", ToleranceOf(Preset.Balanced), new ConfigDescription(
                "How many points of chance may be given up for fewer days or a lower level. 0: only the best chance will do.\n" +
                "Moving it switches the preset. In the file it counts only with Preset = Custom.",
                new AcceptableValueRange<int>(0, 100), new ConfigurationManagerAttributes { Order = 1, DispName = "Chance tolerance (points)" }));
            _showNumbers = file.Bind("2. List", "ShowNumbers", true, new ConfigDescription(
                "Show the days and the chance for the chosen resource in every row of the list.",
                null, new ConfigurationManagerAttributes { DispName = "Show days and chance for the chosen resource" }));
            _lastMission = file.Bind("3. Memory", "LastMission", "", new ConfigDescription(
                "The resource chosen last, written by the mod. Empty: the first in the list. " + GameOrder + ": the game's own orders.",
                null, new ConfigurationManagerAttributes { Browsable = false }));
            _ownOrder = file.Bind("3. Memory", "OwnOrder", "", new ConfigDescription(
                "Your values of the preset Custom, written by the mod, so that they are still there after you have looked at other presets.",
                null, new ConfigurationManagerAttributes { Browsable = false }));

            Validate();
            _preset.SettingChanged += (_, __) =>
            {
                if (_quiet) return;
                FollowPreset();
                Changed?.Invoke();
            };
            _first.SettingChanged += (_, __) => ValueChanged();
            _tolerance.SettingChanged += (_, __) => ValueChanged();
            _showAge.SettingChanged += (_, __) => { if (!_quiet) Changed?.Invoke(); };
            _showNumbers.SettingChanged += (_, __) => { if (!_quiet) Changed?.Invoke(); };
        }

        public Preset Preset => _preset.Value;
        public Criterion First => _preset.Value == Preset.Custom ? _first.Value : FirstOf(_preset.Value);
        public int Tolerance => _preset.Value == Preset.Custom ? _tolerance.Value : ToleranceOf(_preset.Value);
        public AgeDisplay ShowAge => _showAge.Value;
        public bool ShowNumbers => _showNumbers.Value;

        public string LastMission
        {
            get => _lastMission.Value ?? "";
            set => Set(_lastMission, value);
        }

        /// <summary>The preset after or before this one, for the buttons in the menu. Custom is among them once the player has values of their own.</summary>
        public void Step(int by)
        {
            List<Preset> all = Ready.ToList();
            if (_preset.Value == Preset.Custom || Own(out _, out _)) all.Add(Preset.Custom);
            Set(_preset, all[(all.IndexOf(_preset.Value) + by + all.Count) % all.Count]);
            FollowPreset();
            Changed?.Invoke();
        }

        /// <summary>Picks up a file edited by hand; called when the menu opens. Whatever is in it, the settings stay usable.</summary>
        public void Reload()
        {
            _quiet = true;
            try
            {
                // Values that can't be read are reported by BepInEx and left as they were; numbers are put into their range.
                _file.Reload();
            }
            catch (Exception e)
            {
                // The file is gone, open in another program, or has a line BepInEx can't take.
                Plugin.Log.LogWarning($"The settings file could not be read to the end, the rest stays as it was: {e.Message}");
            }
            finally
            {
                _quiet = false;
            }
            Validate();
        }

        // An enum also takes any number: "Preset = 7" is read without an error.
        private void Validate()
        {
            if (!Enum.IsDefined(typeof(Preset), _preset.Value)) Set(_preset, Unknown(_preset, Preset.Balanced));
            if (!Enum.IsDefined(typeof(Criterion), _first.Value)) Set(_first, Unknown(_first, Criterion.Chance));
            if (!Enum.IsDefined(typeof(AgeDisplay), _showAge.Value)) Set(_showAge, Unknown(_showAge, AgeDisplay.Icon));
            // In a file with Custom the two values count, whatever was remembered.
            if (_preset.Value == Preset.Custom) Remember();
            else FollowPreset();
        }

        private static T Unknown<T>(ConfigEntry<T> entry, T instead)
        {
            Plugin.Log.LogWarning($"{entry.Definition.Key} = {entry.Value} is not one of its values, {instead} is used.");
            return instead;
        }

        private void FollowPreset()
        {
            Preset p = _preset.Value;
            Criterion first = FirstOf(p);
            int tolerance = ToleranceOf(p);
            // Custom without values of its own starts from what was there.
            if (p == Preset.Custom && !Own(out first, out tolerance)) return;
            Set(_first, first);
            Set(_tolerance, tolerance);
        }

        private void Remember()
        {
            if (Named(_first.Value, _tolerance.Value) == Preset.Custom) Set(_ownOrder, $"{_first.Value} {_tolerance.Value}");
        }

        private bool Own(out Criterion first, out int tolerance)
        {
            first = default;
            tolerance = 0;
            string[] parts = (_ownOrder.Value ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 2 && Enum.TryParse(parts[0], true, out first) && Enum.IsDefined(typeof(Criterion), first)
                && int.TryParse(parts[1], out tolerance) && tolerance >= 0 && tolerance <= 100 && Named(first, tolerance) == Preset.Custom;
        }

        // The values of a preset are that preset; anything else is the player's own.
        private static Preset Named(Criterion first, int tolerance) =>
            Ready.Where(p => FirstOf(p) == first && ToleranceOf(p) == tolerance).DefaultIfEmpty(Preset.Custom).First();

        private void ValueChanged()
        {
            if (_quiet) return;
            Set(_preset, Named(_first.Value, _tolerance.Value));
            Remember();
            Changed?.Invoke();
        }

        /// <summary>A change of ours: no event for the menu, and a file that can't be written is no reason to stop.</summary>
        private void Set<T>(ConfigEntry<T> entry, T value)
        {
            _quiet = true;
            try
            {
                entry.Value = value;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // The value itself is taken by then.
                if (!_toldUnsaved) Plugin.Log.LogWarning($"The settings can't be saved, they work until the game is closed: {e.Message}");
                _toldUnsaved = true;
            }
            finally
            {
                _quiet = false;
            }
        }

        private static Criterion FirstOf(Preset p) =>
            p == Preset.QuickReturn ? Criterion.Days : p == Preset.SaveLevels ? Criterion.Level : p == Preset.BeforeOldAge ? Criterion.OldAge : Criterion.Chance;

        private static int ToleranceOf(Preset p) => p == Preset.SaveLives || p == Preset.QuickReturn ? 0 : 10;

        public override string ToString() => $"preset {_preset.Value}, {First} first, tolerance {Tolerance}, old age as {ShowAge}, numbers {ShowNumbers}";
    }

    /// <summary>Read by BepInEx.ConfigurationManager through reflection, by field name; no reference to it is needed.</summary>
#pragma warning disable 0649, 0169, 0414
    internal sealed class ConfigurationManagerAttributes
    {
        public int? Order;
        public bool? Browsable;
        public string DispName;
    }
#pragma warning restore 0649, 0169, 0414
}
