using System;
using System.Collections.Generic;
using NTGH.Teammates;
using NTGH.UI;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// Bottom-sheet picker of the free battle setup (concept 3.2 / 3.3): teammate cards for one side
    /// (player: owned cards only, enemy: every card) or a fighter for one side.
    /// </summary>
    [DisallowMultipleComponent]
    public class FreeBattlePickerController : MonoBehaviour, IKeyBack
    {
        public const string ScreenResourceName = "FreeBattlePicker";

        enum Mode { Cards, Fighters }
        enum Filter { All, Attack, Defense, Heal }

        static readonly Color Jade = new Color(0.18f, 0.90f, 0.72f, 1f);
        static readonly Color Red = new Color(0.92f, 0.26f, 0.24f, 1f);
        static readonly Color Slate = new Color(0.45f, 0.50f, 0.56f, 1f);

        [Header("Header")]
        [SerializeField] private Image m_headerImage;
        [SerializeField] private TextMeshProUGUI m_txtTitle;
        [SerializeField] private TextMeshProUGUI m_txtSubtitle;
        [SerializeField] private Button m_btnClose;

        [Header("Filter (cards only)")]
        [SerializeField] private GameObject m_filterRoot;
        [SerializeField] private Button[] m_filterButtons = new Button[4];

        [Header("Grid")]
        [SerializeField] private ScrollRect m_scroll;
        [SerializeField] private RectTransform m_gridContent;
        [SerializeField] private GridLayoutGroup m_grid;
        [SerializeField] private FreeBattlePickerItem m_cardTemplate;
        [SerializeField] private FreeBattlePickerItem m_fighterTemplate;
        [SerializeField] private Vector2 m_cardCellSize = new Vector2(184f, 268f);
        [SerializeField] private Vector2 m_fighterCellSize = new Vector2(196f, 248f);

        [Header("Footer")]
        [SerializeField] private TextMeshProUGUI m_txtFooter;

        readonly List<FreeBattlePickerItem> m_items = new List<FreeBattlePickerItem>();
        FreeBattleSetup m_setup;
        FreeBattleSetupController m_owner;
        Action m_onChanged;
        Mode m_mode;
        bool m_forEnemy;
        int m_slot;
        Filter m_filter;
        bool m_closing;

        /// <summary>Picks the card of one slot (0-3); the first tile empties it.</summary>
        public static void OpenCards(FreeBattleSetup setup, bool forEnemy, int slot, FreeBattleSetupController owner, Action onChanged)
        {
            Open(setup, Mode.Cards, forEnemy, slot, owner, onChanged);
        }

        public static void OpenFighters(FreeBattleSetup setup, bool forEnemy, FreeBattleSetupController owner, Action onChanged)
        {
            Open(setup, Mode.Fighters, forEnemy, 0, owner, onChanged);
        }

        static void Open(FreeBattleSetup setup, Mode mode, bool forEnemy, int slot, FreeBattleSetupController owner, Action onChanged)
        {
            if (setup == null) return;
            Core.Add<FreeBattlePickerController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: true,
                onScreenLoad: picker => picker.Setup(setup, mode, forEnemy, slot, owner, onChanged),
                hasShield: true,
                shieldAlpha: 0.75f,
                hideTopScreen: false);
        }

        void Awake()
        {
            if (m_btnClose != null) m_btnClose.onClick.AddListener(Close);
            for (int i = 0; i < m_filterButtons.Length; i++)
            {
                if (m_filterButtons[i] == null) continue;
                var filter = (Filter)i;
                m_filterButtons[i].onClick.AddListener(() => SetFilter(filter));
            }
            if (m_cardTemplate != null) m_cardTemplate.gameObject.SetActive(false);
            if (m_fighterTemplate != null) m_fighterTemplate.gameObject.SetActive(false);
        }

        void Setup(FreeBattleSetup setup, Mode mode, bool forEnemy, int slot, FreeBattleSetupController owner, Action onChanged)
        {
            m_setup = setup;
            m_mode = mode;
            m_forEnemy = forEnemy;
            m_slot = slot;
            m_owner = owner;
            m_onChanged = onChanged;
            m_filter = Filter.All;
            m_closing = false;

            string side = forEnemy ? UITexts.SideEnemy.Get() : UITexts.SideAlly.Get();
            if (m_txtTitle != null) m_txtTitle.text = (mode == Mode.Cards ? UITexts.PickCardsTitle : UITexts.PickFighterTitle).Format(side);
            if (m_headerImage != null && UIKitSkinSO.Instance != null)
            {
                var sprite = UIKitSkinSO.Instance.GetHeader(forEnemy ? PopupHeaderTone.Red : PopupHeaderTone.Jade);
                if (sprite != null) m_headerImage.sprite = sprite;
            }
            if (m_filterRoot != null) m_filterRoot.SetActive(mode == Mode.Cards);
            if (m_grid != null) m_grid.cellSize = mode == Mode.Cards ? m_cardCellSize : m_fighterCellSize;

            Rebuild();
            if (m_scroll != null) m_scroll.verticalNormalizedPosition = 1f;
        }

        void SetFilter(Filter filter)
        {
            PlayClick();
            m_filter = filter;
            Rebuild();
        }

        void RefreshFilterTabs()
        {
            for (int i = 0; i < m_filterButtons.Length; i++)
            {
                var button = m_filterButtons[i];
                if (button == null) continue;
                UIKitSkinSO.ApplyTab(button.targetGraphic as Image, i == (int)m_filter, button.GetComponentInChildren<TextMeshProUGUI>(true));
            }
        }

        #region Build

        void Rebuild()
        {
            ClearItems();
            if (m_mode == Mode.Cards) BuildCards();
            else BuildFighters();
            RefreshFilterTabs();
        }

        void ClearItems()
        {
            for (int i = 0; i < m_items.Count; i++)
            {
                if (m_items[i] != null) Destroy(m_items[i].gameObject);
            }
            m_items.Clear();
        }

        FreeBattlePickerItem Spawn(FreeBattlePickerItem template)
        {
            var item = Instantiate(template, m_gridContent);
            item.gameObject.SetActive(true);
            m_items.Add(item);
            return item;
        }

        void BuildCards()
        {
            var db = m_setup.Database;
            if (db == null || m_cardTemplate == null) return;

            var none = Spawn(m_cardTemplate);
            none.BindNone(string.Empty);
            none.SetSelected(SlotCard == null, m_forEnemy ? Red : Jade);
            none.SetDimmed(Localizes.GetString(LocalizedKey.FREE_BATTLE_NO_CARD));
            none.SetTag(null, Slate);
            none.Clicked += () => PickCard(null);

            int hiddenUnowned = 0;
            int shown = 0;
            for (int i = 0; i < db.Cards.Count; i++)
            {
                var card = db.Cards[i];
                if (card == null || !PassesFilter(card)) continue;
                if (!m_forEnemy && !FreeBattleSetup.CanUseForPlayer(card))
                {
                    // Enemy cards never join the player's team: not counted as "unowned".
                    if (!card.IsEnemyCard) hiddenUnowned++;
                    continue;
                }

                var item = Spawn(m_cardTemplate);
                item.BindCard(card, db.GetTheme(card.CardType));
                ApplyCardState(item, card);
                var captured = card;
                item.Clicked += () => OnCardClicked(captured);
                item.LongPressed += () => CardDetailScreenController.Open(captured, db.GetTheme(captured.CardType), GetComponentInParent<Canvas>());
                shown++;
            }

            if (m_txtSubtitle != null)
            {
                int count = m_setup.GetSide(m_forEnemy).CardCount;
                m_txtSubtitle.text = UITexts.PickCardsSubtitle.Format(count, TeammateCardDatabaseSO.MaxSquadSlots);
            }
            if (m_txtFooter != null)
            {
                if (m_forEnemy) m_txtFooter.text = UITexts.EnemyUsesAnyCard.Get();
                else if (shown == 0 && hiddenUnowned > 0) m_txtFooter.text = UITexts.NoCardsYet.Get();
                else if (hiddenUnowned > 0) m_txtFooter.text = UITexts.CardsNotOwned.Format(hiddenUnowned);
                else m_txtFooter.text = string.Empty;
            }
        }

        bool PassesFilter(CharacterData card)
        {
            switch (m_filter)
            {
                case Filter.Attack: return card.CardType == TeammateCardType.Attack;
                case Filter.Defense: return card.CardType == TeammateCardType.Defender || card.CardType == TeammateCardType.ManaBoost;
                case Filter.Heal: return card.CardType == TeammateCardType.HealOnMatch || card.CardType == TeammateCardType.HealOverTime;
                default: return true;
            }
        }

        void ApplyCardState(FreeBattlePickerItem item, CharacterData card)
        {
            Color self = m_forEnemy ? Red : Jade;
            Color other = m_forEnemy ? Jade : Red;
            string otherLabel = m_forEnemy ? UITexts.SideAlly.Get() : UITexts.SideEnemy.Get();
            var usage = m_setup.GetCardUsage(card, m_forEnemy);

            bool inThisSlot = usage == FreeBattleSetup.Usage.CardThisSide && FreeBattleSetup.SameCard(SlotCard, card);
            item.SetSelected(inThisSlot, self);
            item.SetDimmed(usage == FreeBattleSetup.Usage.FighterThisSide || usage == FreeBattleSetup.Usage.FighterOtherSide ? UITexts.IsFighter.Get() : null);
            switch (usage)
            {
                case FreeBattleSetup.Usage.CardThisSide: item.SetTag(inThisSlot ? UITexts.Selected.Get() : "#" + (m_setup.GetSide(m_forEnemy).IndexOf(card) + 1), self); break;
                case FreeBattleSetup.Usage.CardOtherSide: item.SetTag(otherLabel, other); break;
                default: item.SetTag(null, Slate); break;
            }
        }

        void BuildFighters()
        {
            var roster = m_setup.Roster;
            if (roster == null || m_fighterTemplate == null) return;

            for (int i = 0; i < roster.Fighters.Count; i++)
            {
                var fighter = roster.Fighters[i];
                if (fighter == null || fighter.Character == null) continue;
                var item = Spawn(m_fighterTemplate);
                item.BindFighter(fighter);
                ApplyFighterState(item, fighter);
                var captured = fighter;
                item.Clicked += () => OnFighterClicked(captured);
            }

            if (m_txtSubtitle != null)
            {
                m_txtSubtitle.text = m_forEnemy
                    ? UITexts.PickEnemyFighterHint.Get()
                    : UITexts.PickAllyFighterHint.Get();
            }
            if (m_txtFooter != null) m_txtFooter.text = string.Empty;
        }

        void ApplyFighterState(FreeBattlePickerItem item, CharacterData fighter)
        {
            Color self = m_forEnemy ? Red : Jade;
            Color other = m_forEnemy ? Jade : Red;
            var usage = m_setup.GetFighterUsage(fighter, m_forEnemy);

            item.SetSelected(usage == FreeBattleSetup.Usage.FighterThisSide, self);
            item.SetDimmed(null);
            switch (usage)
            {
                case FreeBattleSetup.Usage.FighterThisSide: item.SetTag(UITexts.Selected.Get(), self); break;
                case FreeBattleSetup.Usage.FighterOtherSide: item.SetTag(m_forEnemy ? UITexts.SideAlly.Get() : UITexts.SideEnemy.Get(), other); break;
                case FreeBattleSetup.Usage.CardThisSide: item.SetTag(UITexts.CardTagSide.Format(m_forEnemy ? UITexts.SideEnemy.Get() : UITexts.SideAlly.Get()), self); break;
                case FreeBattleSetup.Usage.CardOtherSide: item.SetTag(UITexts.CardTagSide.Format(m_forEnemy ? UITexts.SideAlly.Get() : UITexts.SideEnemy.Get()), other); break;
                default: item.SetTag(null, Slate); break;
            }
        }

        #endregion

        #region Clicks

        void OnCardClicked(CharacterData card)
        {
            PlayClick();
            var usage = m_setup.GetCardUsage(card, m_forEnemy);
            switch (usage)
            {
                case FreeBattleSetup.Usage.FighterThisSide:
                case FreeBattleSetup.Usage.FighterOtherSide:
                    Toast(UITexts.FighterInBattle.Get());
                    return;

                case FreeBattleSetup.Usage.CardOtherSide:
                    string from = m_forEnemy ? UITexts.SideAlly.Get() : UITexts.SideEnemy.Get();
                    string to = m_forEnemy ? UITexts.SideEnemy.Get() : UITexts.SideAlly.Get();
                    NeonDialogPopupController.ShowConfirm(
                        UITexts.MoveSideTitle.Get(),
                        UITexts.MoveSideMessage.Format(card.DisplayName, from, to),
                        onYes: () => PickCard(card),
                        yesLabel: UITexts.MoveSideYes.Get(),
                        noLabel: UITexts.Cancel.Get(),
                        callerCanvas: GetComponentInParent<Canvas>());
                    return;

                default:
                    PickCard(card);
                    return;
            }
        }

        CharacterData SlotCard => m_setup.GetSide(m_forEnemy).Cards[m_slot];

        /// <summary>Puts the card in the slot (null empties it) and closes the picker.</summary>
        void PickCard(CharacterData card)
        {
            if (m_closing) return;
            if (card == null) PlayClick();
            m_setup.SetCardAt(card, m_forEnemy, m_slot);
            m_onChanged?.Invoke();
            Close();
        }

        void OnFighterClicked(CharacterData fighter)
        {
            PlayClick();
            var usage = m_setup.GetFighterUsage(fighter, m_forEnemy);
            switch (usage)
            {
                case FreeBattleSetup.Usage.FighterThisSide:
                    Close();
                    return;

                case FreeBattleSetup.Usage.FighterOtherSide:
                    NeonDialogPopupController.ShowConfirm(
                        UITexts.SwapFighterTitle.Get(),
                        UITexts.SwapFighterMessage.Format(fighter.Character.DisplayName),
                        onYes: () => PickFighter(fighter),
                        yesLabel: UITexts.SwapFighterYes.Get(),
                        noLabel: UITexts.Cancel.Get(),
                        callerCanvas: GetComponentInParent<Canvas>());
                    return;

                case FreeBattleSetup.Usage.CardThisSide:
                case FreeBattleSetup.Usage.CardOtherSide:
                    NeonDialogPopupController.ShowConfirm(
                        UITexts.PickFighterDialogTitle.Get(),
                        UITexts.PickFighterMessage.Format(fighter.Character.DisplayName),
                        onYes: () => PickFighter(fighter),
                        yesLabel: UITexts.Agree.Get(),
                        noLabel: UITexts.Cancel.Get(),
                        callerCanvas: GetComponentInParent<Canvas>());
                    return;

                default:
                    PickFighter(fighter);
                    return;
            }
        }

        void PickFighter(CharacterData fighter)
        {
            m_setup.SetFighter(fighter, m_forEnemy);
            m_onChanged?.Invoke();
            Close();
        }

        void Toast(string message)
        {
            if (m_txtFooter != null) m_txtFooter.text = $"<color=#FFD147>{message}</color>";
            m_owner?.Toast(message);
        }

        #endregion

        public void OnKeyBack() => Close();

        void Close()
        {
            if (m_closing) return;
            m_closing = true;
            Core.Close(this);
        }

        static void PlayClick()
        {
            if (SOManager.instance != null) SOManager.instance.PlayAudio("Click2");
        }

#if UNITY_EDITOR
        public void SetReferences(
            Image headerImage, TextMeshProUGUI title, TextMeshProUGUI subtitle, Button close,
            GameObject filterRoot, Button[] filterButtons,
            ScrollRect scroll, RectTransform gridContent, GridLayoutGroup grid,
            FreeBattlePickerItem cardTemplate, FreeBattlePickerItem fighterTemplate,
            TextMeshProUGUI footer)
        {
            m_headerImage = headerImage;
            m_txtTitle = title;
            m_txtSubtitle = subtitle;
            m_btnClose = close;
            m_filterRoot = filterRoot;
            m_filterButtons = filterButtons;
            m_scroll = scroll;
            m_gridContent = gridContent;
            m_grid = grid;
            m_cardTemplate = cardTemplate;
            m_fighterTemplate = fighterTemplate;
            m_txtFooter = footer;
        }
#endif
    }
}
