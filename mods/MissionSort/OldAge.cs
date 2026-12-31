using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using TMPro;
using UnityEngine;
using ITEM = InventoryItem.ITEM_TYPE;

namespace CotlMods.MissionSort
{
    /// <summary>What a row says about old age. The order goes by exactly that and never knows more than the player sees.</summary>
    public enum AgeDisplay
    {
        Age,
        Icon,
        Days,
    }

    /// <summary>
    /// When a follower grows too old for missions. Age alone doesn't tell: the game keeps a hidden limit for everybody,
    /// and coming back from the dead moves it on. Those infected with rot die of that instead, after a fixed time the
    /// game shows in the description of their trait.
    /// </summary>
    internal static class OldAge
    {
        private const int StageDays = 5;
        private static readonly Color[] Stages = { StaticColors.RedColor, StaticColors.OrangeColor, new Color(0.9f, 0.82f, 0.2f), StaticColors.GreenColor };

        private static bool Rots(FollowerBrain brain) => brain.HasTrait(FollowerTrait.TraitType.Mutated);

        /// <summary>
        /// New days until old age (or death by rot) at the earliest, 1 = tomorrow; null = never. FollowerBrain.OnNewDay
        /// compares the age before adding a day to it, hence one day more than the difference. Only one follower a day
        /// grows old, so with several at the limit it can take longer.
        /// </summary>
        public static int? DaysLeft(FollowerBrain brain)
        {
            FollowerInfo info = brain._directInfoAccess;
            if (Rots(brain))
            {
                if (brain.Info.Necklace == ITEM.Necklace_Weird || info.DayBecameMutated == -1) return null;
                return Mathf.Max(1, FollowerBrainInfo.DAYS_TILL_ROT_DEATH - (TimeManager.CurrentDay - info.DayBecameMutated));
            }
            if (brain.HasTrait(FollowerTrait.TraitType.Immortal)) return null;
            // Info.LifeExpectancy counts the necklace that doubles it, the field in FollowerInfo doesn't.
            return Mathf.Max(1, brain.Info.LifeExpectancy - brain.Info.Age + 1);
        }

        private static int Stage(int days) => Mathf.Min((days - 1) / StageDays, Stages.Length - 1);

        /// <summary>Who comes first: the lower the sooner. Those who never grow old are last.</summary>
        public static int Order(FollowerBrain brain, AgeDisplay shown)
        {
            if (shown == AgeDisplay.Age) return brain.HasTrait(FollowerTrait.TraitType.Immortal) ? int.MaxValue : -brain.Info.Age;
            int? days = DaysLeft(brain);
            return days == null ? int.MaxValue : shown == AgeDisplay.Icon ? Stage(days.Value) : days.Value;
        }

        /// <summary>The same for the row, in the game's own words.</summary>
        public static string Text(FollowerBrain brain, AgeDisplay shown)
        {
            const string immortal = "<sprite name=\"icon_Trait_Immortal\">";
            int? left = DaysLeft(brain);
            if (shown == AgeDisplay.Age)
            {
                string age = string.Format(ScriptLocalization.UI_FollowerInfo.Age, LocalizeIntegration.ReverseText(brain.Info.Age.ToString()));
                return brain.HasTrait(FollowerTrait.TraitType.Immortal) ? $"{age} {immortal}" : age;
            }
            if (left == null) return Rots(brain) ? "<sprite name=\"icon_Trait_Mutated\">" : immortal;
            string icon = $"<sprite name=\"{(Rots(brain) ? "icon_Trait_Mutated" : ElderIcon.Name())}\" tint=1>".Colour(Stages[Stage(left.Value)]);
            return shown == AgeDisplay.Icon ? icon : $"{icon} {MissionMenu.Days(left.Value)}";
        }
    }

    /// <summary>
    /// The game's picture of an old follower with a stick. It is not among the icons for texts, only on the particles of
    /// a relic (damage per follower: the young, the old...), so it is taken from there and made an icon while the game runs.
    /// </summary>
    internal static class ElderIcon
    {
        private const string Own = "missionsort_elder";
        private const string Instead = "icon_Trait_RespectElders";
        private static TMP_SpriteAsset _asset;
        private static bool _tried;

        /// <summary>The name for a sprite tag. Without the picture (a game update): the trait "respects elders".</summary>
        public static string Name()
        {
            TMP_SpriteAsset icons = TMP_Settings.defaultSpriteAsset;
            if (icons == null) return Instead;
            if (!_tried)
            {
                _tried = true;
                Plugin.Safely(() => _asset = Make(Picture()));
                if (_asset == null) Plugin.Log.LogWarning("The picture of an old follower was not found, another icon is used.");
            }
            if (_asset == null) return Instead;
            // Texts look for an icon here after their own ones.
            if (icons.fallbackSpriteAssets == null) icons.fallbackSpriteAssets = new List<TMP_SpriteAsset>();
            if (!icons.fallbackSpriteAssets.Contains(_asset)) icons.fallbackSpriteAssets.Add(_asset);
            return Own;
        }

        private static Texture Picture()
        {
            foreach (RelicType relic in new[] { RelicType.DealDamagePerFollower_Blessed, RelicType.DealDamagePerFollower, RelicType.DealDamagePerFollower_Dammed })
            {
                VFXAbilitySequenceData effect = EquipmentManager.GetRelicData(relic)?.VFXData;
                if (effect == null) continue;
                Texture found = (effect.ActivationVFXObjects ?? new VFXObject[0]).Append(effect.ImpactVFXObject).Where(o => o != null)
                    .SelectMany(o => o.GetComponentsInChildren<ParticleSystemRenderer>(true)).SelectMany(r => r.sharedMaterials)
                    .Where(m => m != null && m.HasProperty("_MainTex")).Select(m => m.GetTexture("_MainTex")).FirstOrDefault(t => t != null && t.name == "FollowerElderly");
                if (found != null) return found;
            }
            return null;
        }

        private static TMP_SpriteAsset Make(Texture picture)
        {
            if (picture == null) return null;
            var asset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
            asset.name = Own;
            asset.hideFlags = HideFlags.HideAndDontSave;
            asset.hashCode = TMP_TextUtilities.GetSimpleHashCode(Own);
            asset.spriteSheet = picture;
            asset.material = new Material(Shader.Find("TextMeshPro/Sprite")) { mainTexture = picture, hideFlags = HideFlags.HideAndDontSave };
            // TextMeshPro turns this list into its present tables by itself.
            asset.spriteInfoList = new List<TMP_Sprite>
            {
                new TMP_Sprite
                {
                    id = 0, name = Own, hashCode = TMP_TextUtilities.GetSimpleHashCode(Own), scale = 1.35f, // at 1 it is as high as a letter
                    width = picture.width, height = picture.height, xAdvance = picture.width, yOffset = picture.height * 0.86f,
                },
            };
            asset.UpdateLookupTables();
            return asset;
        }
    }
}
