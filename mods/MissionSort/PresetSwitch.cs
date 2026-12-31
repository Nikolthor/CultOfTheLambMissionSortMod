using System;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using Lamb.UI;
using MMTools;
using RewiredConsts;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using src.UI.Menus;
using src.UINavigator;

namespace CotlMods.MissionSort
{
    /// <summary>
    /// The preset at the bottom of the missionary menu, between the two buttons that turn pages elsewhere in the game:
    /// LB and RB, Q and R, or what the player has bound to them. This menu has no pages, so nobody listens to them here.
    /// A click on the line works too. It is there while one of our missions is chosen; the game's own orders have no preset.
    /// </summary>
    internal sealed class PresetSwitch : MonoBehaviour
    {
        private UIMissionaryMenuController _menu;
        private Func<bool> _sorting;
        private GameObject _line;
        private TMP_Text _name;
        private LayoutElement _room;
        private Preset? _shown;

        public static void Add(UIMissionaryMenuController menu, Func<bool> sorting)
        {
            // On the parent of the line, which stays on while the line itself is off.
            var added = menu._controlPrompts.gameObject.AddComponent<PresetSwitch>();
            added._menu = menu;
            added._sorting = sorting;
            added.Build(menu._controlPrompts._cancelPromptContainer);
        }

        // A copy of the game's "Back" with its look and its key pictures.
        private void Build(GameObject back)
        {
            _line = Instantiate(back, back.transform.parent, false);
            _line.name = "Mission Sort Preset";
            _line.transform.SetAsLastSibling();
            // Away from "Back", or its left key seems to belong there.
            RectOffset edges = _line.GetComponent<HorizontalLayoutGroup>().padding;
            _line.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(edges.left + 40, edges.right, edges.top, edges.bottom);
            MMControlPrompt previous = _line.GetComponentInChildren<MMControlPrompt>(true);
            Localize own = _line.GetComponentsInChildren<Localize>(true).First(l => !l.transform.IsChildOf(previous.transform));
            _name = own.GetComponent<TMP_Text>();
            DestroyImmediate(own); // it would write "Back" again
            KeepTextScale(back, _name);
            MMControlPrompt next = Instantiate(previous.gameObject, _line.transform, false).GetComponent<MMControlPrompt>();
            next.transform.SetAsLastSibling();
            previous.Action = RewiredConsts.Action.PageLeft;
            next.Action = RewiredConsts.Action.PageRight;
            _name.alignment = TextAlignmentOptions.Center;
            _name.enableWordWrapping = false;
            if (!_name.TryGetComponent(out _room)) _room = _name.gameObject.AddComponent<LayoutElement>();
            foreach (Graphic g in _line.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = true;
            _name.gameObject.AddComponent<Click>().Clicked = Next;
            next.gameObject.AddComponent<Click>().Clicked = Next;
            previous.gameObject.AddComponent<Click>().Clicked = Previous;
            _line.SetActive(false);
        }

        // The game's text size setting: the copy has taken the enlarged size for the original one and enlarged it again.
        private static void KeepTextScale(GameObject back, TMP_Text name)
        {
            MMTextScaler copy = name.GetComponent<MMTextScaler>();
            MMTextScaler original = back.GetComponentsInChildren<MMTextScaler>(true).FirstOrDefault(s => s.name == name.name);
            if (copy == null || original == null || original._text == null) return;
            copy._originalFontSize = original._originalFontSize;
            copy._originalFontSizeMin = original._originalFontSizeMin;
            copy._originalFontSizeMax = original._originalFontSizeMax;
            name.fontSize = original._text.fontSize;
            name.fontSizeMin = original._text.fontSizeMin;
            name.fontSizeMax = original._text.fontSizeMax;
        }

        private void OnEnable()
        {
            UINavigatorNew navigator = MonoSingleton<UINavigatorNew>.Instance;
            navigator.OnPageNavigateLeft = (System.Action)Delegate.Combine(navigator.OnPageNavigateLeft, new System.Action(Previous));
            navigator.OnPageNavigateRight = (System.Action)Delegate.Combine(navigator.OnPageNavigateRight, new System.Action(Next));
        }

        private void OnDisable()
        {
            UINavigatorNew navigator = MonoSingleton<UINavigatorNew>.Instance;
            if (navigator == null) return;
            navigator.OnPageNavigateLeft = (System.Action)Delegate.Remove(navigator.OnPageNavigateLeft, new System.Action(Previous));
            navigator.OnPageNavigateRight = (System.Action)Delegate.Remove(navigator.OnPageNavigateRight, new System.Action(Next));
        }

        private void Update()
        {
            try
            {
                // Not over the card, where the mission itself is chosen.
                bool wanted = _sorting() && !_menu._choosingFollower;
                if (_line.activeSelf != wanted) _line.SetActive(wanted);
                if (wanted && _shown != Plugin.Settings.Preset) Write();
            }
            catch (Exception e)
            {
                // Once, not in every frame.
                Plugin.Log.LogError(e);
                Destroy(this);
            }
        }

        private void Write()
        {
            _shown = Plugin.Settings.Preset;
            // As wide as the longest one, so that the right button stays under the mouse.
            _room.minWidth = _room.preferredWidth = Mathf.Ceil(Enum.GetValues(typeof(Preset)).Cast<Preset>().Max(p => _name.GetPreferredValues(PresetNames.Of(p)).x));
            _name.text = PresetNames.Of(_shown.Value);
        }

        private void Previous() => Plugin.Safely(() => Step(-1));

        private void Next() => Plugin.Safely(() => Step(1));

        private void Step(int by)
        {
            if (_line == null || !_line.activeInHierarchy || _menu.IsShowing || _menu.IsHiding || !_menu.CanvasGroup.interactable) return;
            UINavigatorNew navigator = MonoSingleton<UINavigatorNew>.Instance;
            IMMSelectable before = navigator.CurrentSelectable;
            Plugin.Settings.Step(by); // the rows follow through ModSettings.Changed
            Write();
            // To the new first row, as after a choice in the sorting list; that has its own sound.
            _menu.ActivateNavigation();
            if (navigator.CurrentSelectable == before) UIManager.PlayAudio("event:/ui/change_selection");
        }

        private sealed class Click : MonoBehaviour, IPointerClickHandler
        {
            public System.Action Clicked;

            public void OnPointerClick(PointerEventData eventData)
            {
                if (eventData.button == PointerEventData.InputButton.Left) Clicked?.Invoke();
            }
        }
    }

    /// <summary>The names of the presets in the game's languages. Every other text of the mod comes from the game itself.</summary>
    internal static class PresetNames
    {
        private static readonly string[] English = { "Save Lives", "Balanced", "Quick Return", "Save Levels", "Before Old Age", "Custom" };

        // By the game's own language names (LanguageUtilities.AllLanguages), in the order of the enum.
        private static readonly Dictionary<string, string[]> Names = new Dictionary<string, string[]>
        {
            ["English"] = English,
            ["Japanese"] = new[] { "生存優先", "バランス", "早い帰還", "レベル温存", "老いる前に", "カスタム" },
            ["Russian"] = new[] { "Беречь жизни", "Баланс", "Быстрые миссии", "Беречь уровни", "Перед старостью", "Свой" },
            ["French"] = new[] { "Épargner les vies", "Équilibré", "Retour rapide", "Épargner les niveaux", "Avant la vieillesse", "Personnalisé" },
            ["German"] = new[] { "Leben schonen", "Ausgewogen", "Schnelle Rückkehr", "Stufen schonen", "Vor dem Alter", "Benutzerdefiniert" },
            ["Spanish"] = new[] { "Salvar vidas", "Equilibrado", "Regreso rápido", "Cuidar niveles", "Antes de la vejez", "Personalizado" },
            ["Portuguese (Brazil)"] = new[] { "Poupar vidas", "Equilibrado", "Retorno rápido", "Poupar níveis", "Antes da velhice", "Personalizado" },
            ["Chinese (Simplified)"] = new[] { "生存优先", "均衡", "快速返回", "低等级优先", "衰老之前", "自定义" },
            ["Chinese (Traditional)"] = new[] { "生存優先", "均衡", "快速返回", "低等級優先", "衰老之前", "自訂" },
            ["Korean"] = new[] { "생존 우선", "균형", "빠른 귀환", "낮은 레벨 우선", "노년이 되기 전", "커스텀" },
            ["Italian"] = new[] { "Salva vite", "Equilibrato", "Ritorno rapido", "Salva livelli", "Prima della vecchiaia", "Personalizzato" },
            ["Dutch"] = new[] { "Levens sparen", "Gebalanceerd", "Snel terug", "Levels sparen", "Voor de ouderdom", "Aangepast" },
            ["Turkish"] = new[] { "Hayatları Koru", "Dengeli", "Hızlı Dönüş", "Seviyeleri Koru", "Yaşlanmadan Önce", "Özel" },
            ["French (Canadian)"] = new[] { "Épargner les vies", "Équilibré", "Retour rapide", "Épargner les niveaux", "Avant la vieillesse", "Personnalisé" },
            ["Arabic"] = new[] { "حفظ الأرواح", "متوازن", "عودة سريعة", "حفظ المستويات", "قبل الشيخوخة", "مخصص" },
        };

        public static string Of(Preset preset)
        {
            string[] names = Names.TryGetValue(LocalizationManager.CurrentLanguage ?? "", out string[] own) ? own : English;
            string name = names[(int)preset];
            // What the game does with its own Arabic texts: the letters joined, then the whole turned round.
            return LocalizationManager.IsRight2Left ? I2Utils.ReverseText(LocalizationManager.ApplyRTLfix(name)) : name;
        }
    }
}
