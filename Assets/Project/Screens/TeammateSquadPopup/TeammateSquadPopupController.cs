using System;
using System.Collections.Generic;
using DG.Tweening;
using NTGH.Teammates;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// SS UI Screen for managing the player's 4-slot Teammate Squad and purchasing new Teammate Cards on Home.
    /// Reuses TeammateCardView (separated character portrait + Attack/Support card frame).
    /// </summary>
    [DisallowMultipleComponent]
    public class TeammateSquadPopupController : MonoBehaviour, IKeyBack
    {
        public const string ScreenResourceName = "TeammateSquadPopup";

        private enum FilterMode { All, Attack, Support, Heal }

        [Header("Header & Currency")]
        [SerializeField] private TextMeshProUGUI m_txtTitle;
        [SerializeField] private TextMeshProUGUI m_txtGold;
        [SerializeField] private TextMeshProUGUI m_txtSquadHeader;
        [SerializeField] private TextMeshProUGUI m_txtStatusNotice;
        [SerializeField] private Button m_btnClose;

        [Header("4 Equipped Squad Slots")]
        [SerializeField] private TeammateCardView[] m_squadSlotViews = new TeammateCardView[4];
        [SerializeField] private Button[] m_squadSlotButtons = new Button[4];

        [Header("Filter Tabs")]
        [SerializeField] private Button m_btnFilterAll;
        [SerializeField] private Button m_btnFilterAttack;
        [SerializeField] private Button m_btnFilterSupport;
        [Tooltip("Optional HỒI MÁU tab. When set, the support tab shows only Defender cards.")]
        [SerializeField] private Button m_btnFilterHeal;

        [Header("Shop / Collection Grid")]
        [SerializeField] private ScrollRect m_scrollRect;
        [SerializeField] private RectTransform m_gridContent;
        [SerializeField] private GameObject m_shopItemTemplate;

        [Header("Pre-Battle Action")]
        [SerializeField] private Button m_btnStartBattle;
        [SerializeField] private TextMeshProUGUI m_txtStartBattleLabel;

        // Button presets from docs/concepts/ui-redesign/concept.md.
        private static readonly Color ColBtnConfirmJade = new Color(0.10f, 0.72f, 0.56f, 1f);  // jade, darker than #2EE6B8 for white text
        private static readonly Color ColBtnBuyAmber = new Color(0.96f, 0.65f, 0.14f, 1f);     // #F5A623
        private static readonly Color ColBtnNeutralSlate = new Color(0.20f, 0.24f, 0.30f, 1f);
        private static readonly Color ColBtnLocked = new Color(0.30f, 0.32f, 0.36f, 1f);

        private TeammateCardDatabaseSO m_database;
        private Action m_onChanged;
        private Action m_onClosed;
        private bool m_isPreBattle;
        private LevelData m_level;
        private bool m_isClosing;
        private FilterMode m_filterMode = FilterMode.All;
        private readonly HashSet<string> m_sessionNewCardIds = new HashSet<string>();
        private readonly List<GameObject> m_spawnedItems = new List<GameObject>();
        private readonly List<string> m_tutorialCardIds = new List<string>();
        private readonly List<Tween> m_tutorialTweens = new List<Tween>();

        private bool IsTutorial => m_tutorialCardIds.Count > 0;

        public static void Open(
            TeammateCardDatabaseSO database,
            Action onChanged = null,
            Canvas callerCanvas = null,
            IReadOnlyList<string> highlightedNewCardIds = null,
            Action onClosed = null,
            LevelData level = null)
        {
            if (database == null)
            {
                Debug.LogWarning("[TeammateSquadPopupController] Cannot open popup: database is null.");
                onClosed?.Invoke();
                return;
            }

            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);

            Core.Add<TeammateSquadPopupController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: true,
                onScreenLoad: popup => popup.Setup(
                    database,
                    onChanged: onChanged,
                    isPreBattle: false,
                    highlightedNewCardIds: highlightedNewCardIds,
                    onClosed: onClosed,
                    level: ResolveLevel(level)),
                hasShield: true,
                hideTopScreen: false);
        }

        public static void OpenForPreBattle(
            TeammateCardDatabaseSO database,
            IReadOnlyList<string> highlightedNewCardIds,
            Action onConfirmBattle,
            Canvas callerCanvas = null,
            LevelData level = null)
        {
            if (database == null)
            {
                Debug.LogWarning("[TeammateSquadPopupController] Cannot open pre-battle popup: database is null.");
                onConfirmBattle?.Invoke();
                return;
            }

            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);

            Core.Add<TeammateSquadPopupController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: false,
                onScreenLoad: popup => popup.Setup(
                    database,
                    onChanged: null,
                    isPreBattle: true,
                    highlightedNewCardIds: highlightedNewCardIds,
                    onClosed: onConfirmBattle,
                    level: ResolveLevel(level)),
                hasShield: true,
                hideTopScreen: false);
        }

        /// <summary>
        /// Squad tutorial (after the squad feature unlocks): highlights the given cards and asks the player
        /// to put them into the squad. onClosed fires when the popup closes.
        /// </summary>
        public static void OpenForTutorial(
            TeammateCardDatabaseSO database,
            IReadOnlyList<string> tutorialCardIds,
            Action onClosed,
            Action onChanged = null,
            Canvas callerCanvas = null)
        {
            if (database == null)
            {
                Debug.LogWarning("[TeammateSquadPopupController] Cannot open tutorial popup: database is null.");
                onClosed?.Invoke();
                return;
            }

            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);

            Core.Add<TeammateSquadPopupController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: false,
                onScreenLoad: popup => popup.Setup(
                    database,
                    onChanged: onChanged,
                    isPreBattle: false,
                    highlightedNewCardIds: tutorialCardIds,
                    onClosed: onClosed,
                    tutorialCardIds: tutorialCardIds,
                    level: ResolveLevel(null)),
                hasShield: true,
                hideTopScreen: false);
        }

        /// <summary>Defaults to the level the player will play next.</summary>
        private static LevelData ResolveLevel(LevelData level)
        {
            if (level != null) return level;
            return SOManager.instance != null ? SOManager.instance.CurrentLevelData : null;
        }

        /// <summary>
        /// Lock state of a card for the upcoming level (on the enemy side / absent per story).
        /// Ignored when the level forces a fixed support list, since the squad is not used then.
        /// </summary>
        private LevelData.TeammateLockReason GetLevelLock(CharacterData card)
        {
            if (m_level == null || card == null || m_level.overridePlayerTeammates)
            {
                return LevelData.TeammateLockReason.None;
            }
            return m_level.GetPlayerTeammateLock(card);
        }

        private static string GetLockLabel(LevelData.TeammateLockReason reason)
        {
            switch (reason)
            {
                case LevelData.TeammateLockReason.EnemySide: return "PHE ĐỊCH";
                case LevelData.TeammateLockReason.PlayerCharacter: return "ĐANG CHƠI";
                default: return "VẮNG MẶT";
            }
        }

        private static string GetLockNotice(CharacterData card, LevelData.TeammateLockReason reason)
        {
            switch (reason)
            {
                case LevelData.TeammateLockReason.EnemySide:
                    return $"{card.DisplayName} đang ở phe địch trong màn này, không thể ra trận cùng bạn.";
                case LevelData.TeammateLockReason.PlayerCharacter:
                    return $"Bạn đang điều khiển {card.DisplayName} trong màn này, không thể mang thẻ này làm hỗ trợ.";
                default:
                    return $"{card.DisplayName} vắng mặt trong màn này, không thể ra trận cùng bạn.";
            }
        }

        private void Awake()
        {
            if (m_btnClose != null) m_btnClose.onClick.AddListener(ClosePopup);
            if (m_btnStartBattle != null) m_btnStartBattle.onClick.AddListener(ClosePopup);
            if (m_btnFilterAll != null) m_btnFilterAll.onClick.AddListener(() => SetFilter(FilterMode.All));
            if (m_btnFilterAttack != null) m_btnFilterAttack.onClick.AddListener(() => SetFilter(FilterMode.Attack));
            if (m_btnFilterSupport != null) m_btnFilterSupport.onClick.AddListener(() => SetFilter(FilterMode.Support));
            if (m_btnFilterHeal != null) m_btnFilterHeal.onClick.AddListener(() => SetFilter(FilterMode.Heal));

            if (m_squadSlotButtons != null)
            {
                for (int i = 0; i < m_squadSlotButtons.Length; i++)
                {
                    int slotIndex = i;
                    if (m_squadSlotButtons[i] != null)
                    {
                        m_squadSlotButtons[i].onClick.AddListener(() => OnClickSquadSlot(slotIndex));
                        if (m_squadSlotViews != null && i < m_squadSlotViews.Length && m_squadSlotViews[i] != null)
                        {
                            m_squadSlotViews[i].OpenDetailOnClick = false;
                        }
                    }
                }
            }

            if (m_shopItemTemplate != null)
            {
                m_shopItemTemplate.SetActive(false);
            }
        }

        private void OnEnable()
        {
            User.OnGoldChanged += HandleGoldChanged;
        }

        private void OnDisable()
        {
            User.OnGoldChanged -= HandleGoldChanged;
            KillTutorialTweens();
        }

        private void OnDestroy()
        {
            KillTutorialTweens();
        }

        private void KillTutorialTweens()
        {
            for (int i = 0; i < m_tutorialTweens.Count; i++)
            {
                m_tutorialTweens[i]?.Kill();
            }
            m_tutorialTweens.Clear();
        }

        public void OnKeyBack()
        {
            ClosePopup();
        }

        public void ClosePopup()
        {
            if (m_isClosing) return;
            m_isClosing = true;

            User.EnsureLoaded();
            if (User.data != null && User.data.ClearAllNewTeammates())
            {
                User.Save();
            }

            var onClosed = m_onClosed;
            m_onClosed = null;
            Core.Close(this, () => onClosed?.Invoke());
        }

        public void Setup(
            TeammateCardDatabaseSO database,
            Action onChanged = null,
            bool isPreBattle = false,
            IReadOnlyList<string> highlightedNewCardIds = null,
            Action onClosed = null,
            IReadOnlyList<string> tutorialCardIds = null,
            LevelData level = null)
        {
            m_database = database;
            m_level = level;
            m_tutorialCardIds.Clear();
            if (tutorialCardIds != null)
            {
                for (int i = 0; i < tutorialCardIds.Count; i++)
                {
                    if (!string.IsNullOrEmpty(tutorialCardIds[i]))
                    {
                        m_tutorialCardIds.Add(tutorialCardIds[i]);
                    }
                }
            }
            m_onChanged = onChanged;
            m_onClosed = onClosed;
            m_isPreBattle = isPreBattle;
            m_isClosing = false;
            m_filterMode = FilterMode.All;

            User.EnsureLoaded();
            if (User.data != null && User.data.EnsureTeammateDefaults(m_database))
            {
                User.Save();
            }

            m_sessionNewCardIds.Clear();
            if (User.data?.unseen_teammate_ids != null)
            {
                for (int i = 0; i < User.data.unseen_teammate_ids.Count; i++)
                {
                    if (!string.IsNullOrEmpty(User.data.unseen_teammate_ids[i]))
                    {
                        m_sessionNewCardIds.Add(User.data.unseen_teammate_ids[i]);
                    }
                }
            }
            if (highlightedNewCardIds != null)
            {
                for (int i = 0; i < highlightedNewCardIds.Count; i++)
                {
                    if (!string.IsNullOrEmpty(highlightedNewCardIds[i]))
                    {
                        m_sessionNewCardIds.Add(highlightedNewCardIds[i]);
                    }
                }
            }

            ApplyPreBattleLayout();
            string lockedNotice = BuildEquippedLockedNotice();
            SetNotice(!string.IsNullOrEmpty(lockedNotice)
                ? lockedNotice
                : (m_isPreBattle ? "Đồng đội mới đã gia nhập! Chạm XUẤT TRẬN để xếp vào đội hình." : string.Empty));
            RefreshAll();
            UpdateTutorialNotice();

            if (m_scrollRect != null)
            {
                m_scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void ApplyPreBattleLayout()
        {
            if (m_btnStartBattle != null)
            {
                m_btnStartBattle.gameObject.SetActive(m_isPreBattle);
                if (m_isPreBattle)
                {
                    var startBg = m_btnStartBattle.targetGraphic as Image ?? m_btnStartBattle.GetComponent<Image>();
                    UIKitSkinSO.ApplyButtonSkin(startBg, NeonButtonPreset.CtaRed);
                }
            }

            if (m_txtStartBattleLabel != null)
            {
                m_txtStartBattleLabel.text = "VÀO TRẬN";
            }

            if (m_scrollRect != null)
            {
                var rt = m_scrollRect.GetComponent<RectTransform>();
                if (rt != null)
                {
                    var offsetMin = rt.offsetMin;
                    offsetMin.y = m_isPreBattle ? 88f : 20f;
                    rt.offsetMin = offsetMin;
                }
            }
        }

        private void HandleGoldChanged(int gold)
        {
            if (m_txtGold != null)
            {
                m_txtGold.text = $"{gold:N0} $";
            }
        }

        private void SetFilter(FilterMode mode)
        {
            m_filterMode = mode;
            RefreshGrid();
            RefreshFilterVisuals();
        }

        private void RefreshAll()
        {
            User.EnsureLoaded();
            if (m_txtTitle != null) m_txtTitle.text = m_isPreBattle ? "SẮP XẾP ĐỘI HÌNH" : "ĐỘI HÌNH ĐỒNG ĐỘI";
            if (m_txtGold != null && User.data != null) m_txtGold.text = $"{User.data.gold:N0} $";

            RefreshSquadSlots();
            RefreshFilterVisuals();
            RefreshGrid();
        }

        private void RefreshSquadSlots()
        {
            if (User.data == null || m_database == null) return;

            int equippedCount = User.data.GetEquippedTeammateCount();
            if (m_txtSquadHeader != null)
            {
                m_txtSquadHeader.text = $"ĐỘI HÌNH XUẤT TRẬN ({equippedCount}/{UserData.MaxTeammateSlots})  •  Chạm ô để tháo";
            }

            for (int i = 0; i < m_squadSlotViews.Length; i++)
            {
                var view = m_squadSlotViews[i];
                if (view == null) continue;

                string cardId = User.data.GetEquippedTeammateAt(i);
                var card = m_database.GetCardById(cardId);
                var theme = card != null ? m_database.GetTheme(card.CardType) : null;
                view.Bind(card, theme, $"Ô {i + 1}");
                view.SetDimmed(GetLevelLock(card) != LevelData.TeammateLockReason.None);
            }
        }

        /// <summary>Warns when equipped cards will sit out the upcoming level.</summary>
        private string BuildEquippedLockedNotice()
        {
            if (User.data == null || m_database == null) return string.Empty;

            var names = new List<string>();
            for (int i = 0; i < UserData.MaxTeammateSlots; i++)
            {
                var card = m_database.GetCardById(User.data.GetEquippedTeammateAt(i));
                if (GetLevelLock(card) != LevelData.TeammateLockReason.None)
                {
                    names.Add(card.DisplayName);
                }
            }

            return names.Count > 0
                ? $"{string.Join(", ", names)} không thể ra trận ở màn này (phe địch / vắng mặt). Ô đó sẽ để trống."
                : string.Empty;
        }

        private void RefreshFilterVisuals()
        {
            SetTabStyle(m_btnFilterAll, m_filterMode == FilterMode.All);
            SetTabStyle(m_btnFilterAttack, m_filterMode == FilterMode.Attack);
            SetTabStyle(m_btnFilterSupport, m_filterMode == FilterMode.Support);
            SetTabStyle(m_btnFilterHeal, m_filterMode == FilterMode.Heal);
        }

        private static void SetTabStyle(Button btn, bool active)
        {
            if (btn == null) return;
            var img = btn.GetComponent<Image>();
            if (UIKitSkinSO.ApplyTab(img, active, btn.GetComponentInChildren<TextMeshProUGUI>(true)))
                return;

            if (img != null)
            {
                img.color = active
                    ? new Color(0.12f, 0.52f, 0.58f, 0.96f)
                    : new Color(0.08f, 0.11f, 0.16f, 0.88f);
            }
        }

        private void RefreshGrid()
        {
            KillTutorialTweens();
            for (int i = 0; i < m_spawnedItems.Count; i++)
            {
                if (m_spawnedItems[i] != null) Destroy(m_spawnedItems[i]);
            }
            m_spawnedItems.Clear();

            if (m_database == null || m_shopItemTemplate == null || m_gridContent == null) return;

            var cards = m_database.Cards;
            var newCards = new List<CharacterData>();
            var otherCards = new List<CharacterData>();

            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                // The main hero is the player and enemy cards never join the squad.
                if (card == null || !card.CanJoinSquad) continue;

                bool unlocked = User.data != null && User.data.IsTeammateUnlocked(card.Id);
                // Story cards are never sold: hidden until the story grants them.
                if (!unlocked && !card.IsShopCard) continue;
                // Shop cards (gold / ads) open later than the squad itself.
                if (!unlocked && (IsTutorial || !TeammateFeatureGate.IsShopUnlocked)) continue;

                if (m_filterMode == FilterMode.Attack && card.CardType != TeammateCardType.Attack) continue;
                if (m_filterMode == FilterMode.Support && !MatchesSupportFilter(card.CardType)) continue;
                if (m_filterMode == FilterMode.Heal && !card.CardType.IsHeal()) continue;

                if (m_sessionNewCardIds.Contains(card.Id))
                {
                    newCards.Add(card);
                }
                else
                {
                    otherCards.Add(card);
                }
            }

            newCards.AddRange(otherCards);

            for (int i = 0; i < newCards.Count; i++)
            {
                var card = newCards[i];
                var itemGo = Instantiate(m_shopItemTemplate, m_gridContent);
                itemGo.name = $"ShopCard_{card.Id}";
                itemGo.SetActive(true);
                m_spawnedItems.Add(itemGo);

                BindShopItem(itemGo, card);
            }
        }

        /// <summary>With a separate heal tab the support tab keeps only Defender cards.</summary>
        private bool MatchesSupportFilter(TeammateCardType type)
        {
            return m_btnFilterHeal != null ? type == TeammateCardType.Defender : type.IsSupport();
        }

        private void BindShopItem(GameObject itemGo, CharacterData card)
        {
            var cardView = itemGo.GetComponentInChildren<TeammateCardView>(true);
            var levelLock = GetLevelLock(card);
            bool levelLocked = levelLock != LevelData.TeammateLockReason.None;

            if (cardView != null)
            {
                cardView.Bind(card, m_database.GetTheme(card.CardType));
                cardView.SetDimmed(levelLocked);
            }

            var badgeNew = itemGo.transform.Find("BadgeNew");
            if (badgeNew != null)
            {
                badgeNew.gameObject.SetActive(false);
            }

            var effectTmp = itemGo.transform.Find("TxtEffect")?.GetComponent<TextMeshProUGUI>();
            if (effectTmp != null)
            {
                effectTmp.text = card.GetEffectSummary();
            }

            var actionBtn = itemGo.transform.Find("BtnAction")?.GetComponent<Button>();
            var actionBg = actionBtn != null ? actionBtn.GetComponent<Image>() : null;
            var actionLabel = actionBtn != null ? actionBtn.GetComponentInChildren<TextMeshProUGUI>() : null;

            bool unlocked = User.data != null && User.data.IsTeammateUnlocked(card.Id);
            bool equipped = User.data != null && User.data.IsTeammateEquipped(card.Id);

            if (cardView != null)
            {
                cardView.SetDeployed(equipped);
            }

            if (actionLabel != null)
            {
                if (!unlocked)
                {
                    actionLabel.text = GetShopActionLabel(card);
                }
                else if (equipped)
                {
                    actionLabel.text = "GỠ";
                }
                else if (levelLocked)
                {
                    actionLabel.text = GetLockLabel(levelLock);
                }
                else
                {
                    actionLabel.text = "XUẤT TRẬN";
                }
            }

            if (actionBg != null)
            {
                NeonButtonPreset preset;
                Color fallback;
                if (!unlocked)
                {
                    preset = NeonButtonPreset.BuyAmber;
                    fallback = ColBtnBuyAmber;
                }
                else if (equipped)
                {
                    preset = NeonButtonPreset.NeutralSlate;
                    fallback = ColBtnNeutralSlate;
                }
                else if (levelLocked)
                {
                    preset = NeonButtonPreset.NeutralSlate;
                    fallback = ColBtnLocked;
                }
                else
                {
                    preset = NeonButtonPreset.ConfirmJade;
                    fallback = ColBtnConfirmJade;
                }

                // UI kit sprites carry their own colors; tint only when no skin is set up.
                if (!UIKitSkinSO.ApplyButtonSkin(actionBg, preset))
                {
                    actionBg.color = fallback;
                }
            }

            if (actionBtn != null)
            {
                actionBtn.onClick.RemoveAllListeners();
                actionBtn.onClick.AddListener(() => OnClickCardAction(card));

                if (IsTutorial && unlocked && !equipped && !levelLocked && m_tutorialCardIds.Contains(card.Id))
                {
                    var btnTransform = actionBtn.transform;
                    btnTransform.localScale = Vector3.one;
                    m_tutorialTweens.Add(btnTransform.DOScale(1.12f, 0.45f)
                        .SetEase(Ease.InOutSine)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetUpdate(true));
                }
            }
        }

        private void UpdateTutorialNotice()
        {
            if (!IsTutorial || User.data == null) return;

            var pendingNames = new List<string>();
            for (int i = 0; i < m_tutorialCardIds.Count; i++)
            {
                string id = m_tutorialCardIds[i];
                if (User.data.IsTeammateEquipped(id)) continue;
                var card = m_database != null ? m_database.GetCardById(id) : null;
                pendingNames.Add(card != null ? card.DisplayName : id);
            }

            SetNotice(pendingNames.Count > 0
                ? $"Chạm XUẤT TRẬN để đưa {string.Join(" và ", pendingNames)} vào đội hình. Đồng đội sẽ cùng bạn chiến đấu!"
                : "Tuyệt vời! Đội hình đã sẵn sàng. Thẻ Tấn công tăng sát thương, thẻ Hỗ trợ giảm sát thương nhận vào. Đóng để quay lại.");
        }

        private void OnClickSquadSlot(int slotIndex)
        {
            if (User.data == null) return;
            if (User.data.UnequipTeammateAt(slotIndex))
            {
                User.Save();
                SetNotice($"Đã tháo đồng đội khỏi ô {slotIndex + 1}.");
                RefreshAll();
                UpdateTutorialNotice();
                m_onChanged?.Invoke();
            }
        }

        private void OnClickCardAction(CharacterData card)
        {
            if (card == null || User.data == null || !card.CanJoinSquad) return;

            if (!User.data.IsTeammateUnlocked(card.Id))
            {
                if (card.IsShopCard) TryUnlockShopCard(card);
                return;
            }

            var levelLock = GetLevelLock(card);
            if (User.data.IsTeammateEquipped(card.Id))
            {
                User.data.UnequipTeammate(card.Id);
                User.Save();
                SetNotice($"Đã tháo {card.DisplayName} khỏi đội hình.");
            }
            else if (levelLock != LevelData.TeammateLockReason.None && m_isPreBattle)
            {
                // Right before the battle: never let the same character join both sides.
                SetNotice(GetLockNotice(card, levelLock));
                return;
            }
            else if (IsAttackCardLimitReached(card))
            {
                SetNotice($"Tối đa {BattleBalance.MaxAttackCards} thẻ CÔNG trong đội hình! Tháo bớt 1 thẻ CÔNG để thay.");
                return;
            }
            else if (User.data.TryEquipTeammate(card.Id))
            {
                User.Save();
                SetNotice(levelLock != LevelData.TeammateLockReason.None
                    ? $"Đã đưa {card.DisplayName} vào đội hình. Lưu ý: {GetLockNotice(card, levelLock)}"
                    : $"Đã đưa {card.DisplayName} vào đội hình!");
            }
            else
            {
                SetNotice("Đội hình đã đủ 4/4 đồng đội! Chạm vào 1 ô phía trên để tháo bớt.");
            }

            RefreshAll();
            UpdateTutorialNotice();
            m_onChanged?.Invoke();
        }

        private static string GetShopActionLabel(CharacterData card)
        {
            switch (card.UnlockMethod)
            {
                case CustomizeUnlockMethod.WatchAd:
                    return card.AdsRequired > 1 ? $"XEM QC {GetCardAdProgress(card)}/{card.AdsRequired}" : "XEM QC";
                case CustomizeUnlockMethod.Free:
                    return "NHẬN MIỄN PHÍ";
                default:
                    return card.PriceGold > 0 ? $"MUA {card.PriceGold:N0}$" : "NHẬN MIỄN PHÍ";
            }
        }

        /// <summary>Shop cards only: pay gold, watch the ads (one plays at once, 2+ open AdUnlockPopup) or take it free.</summary>
        private void TryUnlockShopCard(CharacterData card)
        {
            if (card.UnlockMethod == CustomizeUnlockMethod.WatchAd)
            {
                AdUnlockPopupController.WatchOrOpen(new AdUnlockRequest
                {
                    ItemName = card.DisplayName,
                    Subtitle = card.GetEffectSummary(),
                    Preview = card.Avatar,
                    AdsRequired = card.AdsRequired,
                    GetProgress = () => GetCardAdProgress(card),
                    RecordWatch = () =>
                    {
                        User.EnsureLoaded();
                        int watched = User.data.IncrementCustomizeAdProgress(GetCardAdProgressKey(card));
                        bool unlockedNow = watched >= card.AdsRequired;
                        if (unlockedNow) GrantShopCard(card);
                        User.Save();
                        return unlockedNow;
                    },
                    OnWatched = unlockedNow =>
                    {
                        if (this == null) return;
                        SetNotice(unlockedNow
                            ? $"Đã chiêu mộ {card.DisplayName}!"
                            : $"Đã xem quảng cáo ({GetCardAdProgress(card)}/{card.AdsRequired})");
                        RefreshAll();
                        m_onChanged?.Invoke();
                    }
                }, GetComponentInParent<Canvas>(), SetNotice);
                return;
            }

            int price = card.UnlockMethod == CustomizeUnlockMethod.Free ? 0 : card.PriceGold;
            if (price > 0 && !User.data.TrySpendGold(price))
            {
                int adReward = NTGH.Economy.CurrencyConfig.GetRuleGold(
                    NTGH.Economy.CurrencyConfig.RuleIds.AdFreeGoldDefault, 400);
                NotEnoughGoldPopupController.Open(
                    price,
                    adRewardGold: Mathf.Max(adReward, price),
                    onRewardClaimed: RefreshAll,
                    callerCanvas: GetComponentInParent<Canvas>());
                return;
            }

            GrantShopCard(card);
            User.Save();
            SetNotice($"Đã chiêu mộ {card.DisplayName}!");
            RefreshAll();
            m_onChanged?.Invoke();
        }

        /// <summary>Unlocks a shop card with its companions and equips it when the attack limit allows.</summary>
        private void GrantShopCard(CharacterData card)
        {
            var companionIds = TeammateCompanionUnlock.UnlockWithCompanions(User.data, card, markAsNew: false);
            for (int i = 0; i < companionIds.Count; i++)
            {
                // The card itself is equipped below; companions only get the NEW badge.
                if (companionIds[i] != card.Id) User.data.MarkTeammateAsNew(companionIds[i]);
            }
            if (!IsAttackCardLimitReached(card))
            {
                User.data.TryEquipTeammate(card.Id);
            }
        }

        private static int GetCardAdProgress(CharacterData card)
        {
            User.EnsureLoaded();
            return User.data != null ? User.data.GetCustomizeAdProgress(GetCardAdProgressKey(card)) : 0;
        }

        private static string GetCardAdProgressKey(CharacterData card) => $"card_{card.Id}";

        /// <summary>True when equipping this attack card would exceed BattleBalance.MaxAttackCards.</summary>
        private bool IsAttackCardLimitReached(CharacterData card)
        {
            if (card == null || card.CardType != TeammateCardType.Attack || User.data == null || m_database == null) return false;

            int attackCount = 0;
            for (int i = 0; i < UserData.MaxTeammateSlots; i++)
            {
                var equipped = m_database.GetCardById(User.data.GetEquippedTeammateAt(i));
                if (equipped != null && equipped.CardType == TeammateCardType.Attack) attackCount++;
            }
            return attackCount >= BattleBalance.MaxAttackCards;
        }

        private void SetNotice(string message)
        {
            if (m_txtStatusNotice == null) return;
            m_txtStatusNotice.text = message ?? string.Empty;
            m_txtStatusNotice.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }

        public void SetEditorReferences(
            TextMeshProUGUI txtTitle,
            TextMeshProUGUI txtGold,
            TextMeshProUGUI txtSquadHeader,
            TextMeshProUGUI txtStatusNotice,
            Button btnClose,
            TeammateCardView[] squadSlotViews,
            Button[] squadSlotButtons,
            Button btnFilterAll,
            Button btnFilterAttack,
            Button btnFilterSupport,
            ScrollRect scrollRect,
            RectTransform gridContent,
            GameObject shopItemTemplate,
            Button btnStartBattle,
            TextMeshProUGUI txtStartBattleLabel,
            Button btnFilterHeal = null)
        {
            m_btnFilterHeal = btnFilterHeal;
            m_txtTitle = txtTitle;
            m_txtGold = txtGold;
            m_txtSquadHeader = txtSquadHeader;
            m_txtStatusNotice = txtStatusNotice;
            m_btnClose = btnClose;
            m_squadSlotViews = squadSlotViews;
            m_squadSlotButtons = squadSlotButtons;
            m_btnFilterAll = btnFilterAll;
            m_btnFilterAttack = btnFilterAttack;
            m_btnFilterSupport = btnFilterSupport;
            m_scrollRect = scrollRect;
            m_gridContent = gridContent;
            m_shopItemTemplate = shopItemTemplate;
            m_btnStartBattle = btnStartBattle;
            m_txtStartBattleLabel = txtStartBattleLabel;
        }
    }
}
