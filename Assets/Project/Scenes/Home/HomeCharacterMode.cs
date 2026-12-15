using System.Collections.Generic;
using DG.Tweening;
using NTGH.Teammates;
using NTGH.UI;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Character mode on Home, opened by the NHÂN VẬT button (bottom-right, same row as CỐT TRUYỆN and NHÀ CỬA).
/// Works like house mode: the Home HUD slides off-screen, leaving the character with
/// - an upgrade arrow beside them that opens the TRANG PHỤC popup of whoever stands on Home,
/// - a CHỌN NHÂN VẬT button that lists the owned cards with full-body Home art,
/// - a Back button at the top-right.
/// The buttons are cloned at runtime from the existing Home buttons (BtnHouse, BtnPlay, BtnHouseBack,
/// BtnUpgradeDoor) so they keep the Home style without a scene builder.
/// </summary>
[DisallowMultipleComponent]
public class HomeCharacterMode : MonoBehaviour
{
    private const string CharacterButtonName = "BtnCharacter";
    private const string MainHeroEntryId = "__main_hero__";

    [SerializeField] private HomeController m_homeController;
    [SerializeField] private HomeHouseUpgradeMode m_houseMode;
    [SerializeField] private HomeHeroView m_heroView;

    [Header("Layout")]
    [Tooltip("NHÂN VẬT, neo góc phải dưới (đối xứng NHÀ CỬA ở góc trái).")]
    [SerializeField] private Vector2 m_characterButtonPosition = new Vector2(-80f, 190f);
    [Tooltip("CHỌN NHÂN VẬT, neo giữa đáy màn.")]
    [SerializeField] private Vector2 m_selectButtonPosition = new Vector2(0f, 190f);
    [Tooltip("Nút Back, neo góc phải trên (cùng chỗ nút Back của chế độ nhà).")]
    [SerializeField] private Vector2 m_backButtonPosition = new Vector2(-28f, -44f);
    [Tooltip("Khoảng cách từ mép phải ảnh nhân vật tới nút nâng cấp.")]
    [SerializeField] private float m_upgradeButtonGap = 24f;
    [Tooltip("Độ cao nút nâng cấp, tính theo chiều cao ảnh nhân vật (0 = chân, 1 = đỉnh đầu).")]
    [SerializeField, Range(0f, 1f)] private float m_upgradeButtonHeight = 0.55f;

    [Header("Animation")]
    [SerializeField] private float m_slideDuration = 0.34f;
    [SerializeField] private float m_topSlideOffset = 240f;
    [SerializeField] private float m_sideSlideOffset = 260f;
    [SerializeField] private float m_bottomSlideOffset = 380f;
    [SerializeField] private float m_backSlideOffset = 240f;

    private struct SlideTarget
    {
        public RectTransform Rect;
        public Vector2 HiddenOffset;
        public Vector2 Origin;
    }

    // Neon palette of an affordable house upgrade arrow (HousePartUpgradeButton), reused for the outfit arrow.
    private static readonly Color ColUpgradeFill = new Color(0.05f, 0.16f, 0.22f, 0.92f);
    private static readonly Color ColUpgradeOuter = new Color(0.16f, 0.92f, 0.88f, 1f);
    private static readonly Color ColUpgradeInner = new Color(1.00f, 0.80f, 0.30f, 1f);
    private static readonly Color ColUpgradeArrow = new Color(1.00f, 0.92f, 0.45f, 1f);
    private static readonly Color ColUpgradeLabel = new Color(1.00f, 0.92f, 0.62f, 1f);

    private readonly List<SlideTarget> m_hud = new List<SlideTarget>();

    private RectTransform m_characterButton;
    private Image m_characterIcon;
    private Sprite m_characterDefaultIcon;
    private TextMeshProUGUI m_characterLabel;
    private RectTransform m_backButton;
    private RectTransform m_selectButton;
    private RectTransform m_upgradeButton;
    private CanvasGroup m_upgradeGroup;
    private RectTransform m_upgradeArrow;
    private Vector2 m_upgradeArrowOrigin;
    private TextMeshProUGUI m_upgradeLabel;

    private Sequence m_transitionSeq;
    private Sequence m_upgradeSeq;
    private Tween m_arrowBob;
    private Canvas m_canvas;
    private ScreenManager m_screenManager;
    private bool m_built;
    private bool m_isCharacterMode;

    public bool IsCharacterMode => m_isCharacterMode;

    /// <summary>NHÂN VẬT shows once the squad (cards to pick) or the outfits are unlocked (docs/FTUE/FTUE.md).</summary>
    public static bool IsUnlocked =>
        TeammateFeatureGate.IsSquadUnlocked || HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.Outfit);

    private void OnDestroy()
    {
        HomeHero.Changed -= HandleHeroChanged;
        Localizes.OnLanguageChanged -= RefreshTexts;
        m_transitionSeq?.Kill();
        m_upgradeSeq?.Kill();
        m_arrowBob?.Kill();
    }

    private void Update()
    {
        if (!m_isCharacterMode || !Input.GetKeyDown(KeyCode.Escape)) return;

        if (m_screenManager == null)
            m_screenManager = FindAnyObjectByType<ScreenManager>();

        // Only handle Escape when no SS.UI popup is open on top.
        if (m_screenManager == null || m_screenManager.IsNoMoreScreen)
            ExitCharacterMode();
    }

    /// <summary>Builds the mode's buttons once. Call after every Awake on Home has run (HomeController.Start).</summary>
    public void EnsureBuilt()
    {
        if (m_built) return;
        m_built = true;

        if (m_homeController == null) m_homeController = GetComponent<HomeController>();
        if (m_houseMode == null) m_houseMode = GetComponent<HomeHouseUpgradeMode>();
        if (m_heroView == null) m_heroView = GetComponentInChildren<HomeHeroView>(true);
        m_canvas = GetComponentInChildren<Canvas>();

        RectTransform house = FindRect("BtnHouse");
        if (house == null)
        {
            Debug.LogWarning("[HomeCharacterMode] BtnHouse not found: NHÂN VẬT button is not built.");
            return;
        }

        m_characterButton = BuildCharacterButton(house);
        m_backButton = BuildBackButton(FindRect("BtnHouseBack"));
        m_selectButton = BuildSelectButton(FindRect("BtnPlay"));
        m_upgradeButton = BuildUpgradeButton(FindRect("BtnUpgradeDoor"));

        RectTransform rightMenu = FindRect("RightMenuGroup");
        RectTransform stageRibbon = FindRect("StageRibbon");
        RectTransform freePlay = FindRect("BtnFreePlay");
        Vector2 up = new Vector2(0f, m_topSlideOffset);
        Vector2 left = new Vector2(-m_sideSlideOffset, 0f);
        Vector2 right = new Vector2(m_sideSlideOffset, 0f);
        Vector2 down = new Vector2(0f, -m_bottomSlideOffset);

        AddHud(FindRect("HeartDisplay"), up);
        AddHud(FindRect("CurrencyDisplay"), up);
        AddHud(FindRect("LeftMenuGroup"), left);
        AddHud(rightMenu, right);
        AddHud(stageRibbon, down);
        AddHud(FindRect("BtnPlay"), down);
        AddHud(freePlay, down);
        AddHud(house, down);
        AddHud(m_characterButton, down);

        // House mode also clears the new button and the HUD it used to leave on screen.
        if (m_houseMode != null)
        {
            m_houseMode.AddExtraHud(rightMenu, right);
            m_houseMode.AddExtraHud(stageRibbon, down);
            m_houseMode.AddExtraHud(freePlay, down);
            m_houseMode.AddExtraHud(m_characterButton, down);
        }

        HomeHero.Changed += HandleHeroChanged;
        Localizes.OnLanguageChanged += RefreshTexts;
        RefreshTexts();
        RefreshCharacterButtonIcon();
        SetModeVisualsImmediate();
    }

    /// <summary>Shows or hides NHÂN VẬT by its unlock gate.</summary>
    public void RefreshVisibility()
    {
        EnsureBuilt();
        if (m_characterButton != null)
            m_characterButton.gameObject.SetActive(IsUnlocked);
    }

    public void EnterCharacterMode()
    {
        EnsureBuilt();
        if (m_isCharacterMode || m_characterButton == null) return;
        if (m_houseMode != null && m_houseMode.IsHouseMode) return;

        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");

        CaptureOrigins();
        m_isCharacterMode = true;

        m_transitionSeq?.Kill();
        m_transitionSeq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

        foreach (SlideTarget target in m_hud)
            m_transitionSeq.Join(target.Rect.DOAnchorPos(target.Origin + target.HiddenOffset, m_slideDuration).SetEase(Ease.InBack));

        if (m_backButton != null)
        {
            m_backButton.gameObject.SetActive(true);
            m_backButton.anchoredPosition = m_backButtonPosition + new Vector2(m_backSlideOffset, 0f);
            m_transitionSeq.Insert(m_slideDuration * 0.35f,
                m_backButton.DOAnchorPos(m_backButtonPosition, m_slideDuration).SetEase(Ease.OutBack));
        }

        if (m_selectButton != null)
        {
            m_selectButton.gameObject.SetActive(true);
            m_selectButton.anchoredPosition = m_selectButtonPosition + new Vector2(0f, -m_bottomSlideOffset);
            m_transitionSeq.Insert(m_slideDuration * 0.45f,
                m_selectButton.DOAnchorPos(m_selectButtonPosition, m_slideDuration).SetEase(Ease.OutBack));
        }

        RefreshUpgradeButton(animated: true, delay: m_slideDuration * 0.45f);
    }

    public void ExitCharacterMode()
    {
        if (!m_isCharacterMode) return;
        m_isCharacterMode = false;

        m_transitionSeq?.Kill();
        m_transitionSeq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

        HideUpgradeButton(animated: true);

        if (m_backButton != null)
        {
            m_transitionSeq.Join(m_backButton
                .DOAnchorPos(m_backButtonPosition + new Vector2(m_backSlideOffset, 0f), m_slideDuration * 0.8f)
                .SetEase(Ease.InBack));
        }

        if (m_selectButton != null)
        {
            m_transitionSeq.Join(m_selectButton
                .DOAnchorPos(m_selectButtonPosition + new Vector2(0f, -m_bottomSlideOffset), m_slideDuration * 0.8f)
                .SetEase(Ease.InBack));
        }

        foreach (SlideTarget target in m_hud)
            m_transitionSeq.Insert(0.10f, target.Rect.DOAnchorPos(target.Origin, m_slideDuration).SetEase(Ease.OutBack));

        m_transitionSeq.OnComplete(() =>
        {
            if (m_isCharacterMode) return;
            if (m_backButton != null) m_backButton.gameObject.SetActive(false);
            if (m_selectButton != null) m_selectButton.gameObject.SetActive(false);
        });

        if (m_homeController != null)
            m_homeController.SetData();
    }

    // ── Actions ────────────────────────────────────────────────────────────────

    private void OnClickUpgrade()
    {
        if (m_homeController == null) return;
        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");
        m_homeController.OnClickOutfit();
    }

    /// <summary>CHỌN NHÂN VẬT: owned cards with full-body Home art, Đầu Bự first.</summary>
    private void OnClickSelectCharacter()
    {
        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");

        var cardsById = new Dictionary<string, CharacterData>();
        List<SelectableItemEntry> entries = BuildCharacterEntries(cardsById);

        ItemSelectPopupController.Open(
            entries,
            Localizes.GetString(LocalizedKey.BUTTON_SELECT_CHARACTER),
            onItemSelected: item =>
            {
                if (item == null) return;
                cardsById.TryGetValue(item.Id, out CharacterData card);
                HomeHero.SetCard(card); // Null = Đầu Bự. Raises HomeHero.Changed → hero view + buttons refresh.
            },
            isEquipped: item => item != null && IsEntryOnHome(item.Id, cardsById),
            isUnlocked: _ => true,
            equipActionText: Localizes.GetString(LocalizedKey.BUTTON_SELECT),
            equippedStatusText: Localizes.GetString(LocalizedKey.TEXT_ON_HOME),
            callerCanvas: m_canvas);
    }

    private List<SelectableItemEntry> BuildCharacterEntries(Dictionary<string, CharacterData> cardsById)
    {
        var entries = new List<SelectableItemEntry>();
        CharacterData mainCard = HomeHero.MainHeroCard;

        entries.Add(BuildEntry(MainHeroEntryId, mainCard));
        cardsById[MainHeroEntryId] = null;

        TeammateCardDatabaseSO db = SOManager.instance != null ? SOManager.instance.TeammateDatabase : null;
        if (db == null || db.Cards == null) return entries;

        foreach (CharacterData card in db.Cards)
        {
            if (card == null || card.IsMainHero || card == mainCard || string.IsNullOrEmpty(card.Id)) continue;
            if (!HomeHero.CanUse(card) || cardsById.ContainsKey(card.Id)) continue; // Owned + has full-body art.

            entries.Add(BuildEntry(card.Id, card));
            cardsById[card.Id] = card;
        }

        return entries;
    }

    private SelectableItemEntry BuildEntry(string id, CharacterData card)
    {
        OutfitProgression progression = m_heroView != null ? m_heroView.GetProgression(card) : null;
        OutfitData outfit = null;
        if (progression != null)
        {
            int index = progression.CurrentOutfitIndex;
            if (index >= 0 && index < progression.Outfits.Count) outfit = progression.Outfits[index];
        }

        string name = card != null && !string.IsNullOrEmpty(card.DisplayName) ? card.DisplayName : UITexts.DefaultHeroName.Get();
        string subtitle = outfit != null ? outfit.DisplayName : string.Empty;
        Sprite art = m_heroView != null ? m_heroView.GetHomeSprite(card) : null;
        return new SelectableItemEntry(id, name, subtitle, art, CustomizeUnlockMethod.Free);
    }

    private static bool IsEntryOnHome(string id, Dictionary<string, CharacterData> cardsById)
    {
        if (id == MainHeroEntryId) return HomeHero.IsMainHeroOnHome;
        return cardsById.TryGetValue(id, out CharacterData card) && HomeHero.IsOnHome(card);
    }

    private void HandleHeroChanged()
    {
        RefreshCharacterButtonIcon();
        if (m_isCharacterMode)
            RefreshUpgradeButton(animated: true, delay: 0f);
    }

    // ── Upgrade arrow beside the character ─────────────────────────────────────

    /// <summary>The arrow shows while TRANG PHỤC is unlocked and the Home character has outfits.</summary>
    private bool CanUpgradeOutfit()
    {
        if (!HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.Outfit)) return false;
        if (HomeHero.IsMainHeroOnHome) return true;
        return m_heroView != null && m_heroView.CurrentProgression != null;
    }

    private void RefreshUpgradeButton(bool animated, float delay)
    {
        if (m_upgradeButton == null) return;
        if (!CanUpgradeOutfit())
        {
            HideUpgradeButton(animated);
            return;
        }

        // Sit at the right edge of the hero sprite; the image is sized to the sprite by HomeHeroView.Fit.
        Canvas.ForceUpdateCanvases();
        RectTransform image = m_heroView != null ? m_heroView.ImageRect : null;
        if (image != null)
        {
            Vector2 size = image.rect.size;
            float halfButton = m_upgradeButton.rect.width * 0.5f;
            m_upgradeButton.anchoredPosition = new Vector2(
                size.x * 0.5f + m_upgradeButtonGap + halfButton,
                size.y * m_upgradeButtonHeight);
        }

        bool wasVisible = m_upgradeButton.gameObject.activeSelf && m_upgradeGroup.alpha > 0.99f;
        m_upgradeButton.gameObject.SetActive(true);
        m_upgradeGroup.blocksRaycasts = true;
        StartArrowBob();
        if (wasVisible) return;

        m_upgradeSeq?.Kill();
        if (!animated)
        {
            m_upgradeButton.localScale = Vector3.one;
            m_upgradeGroup.alpha = 1f;
            return;
        }

        m_upgradeButton.localScale = Vector3.one * 0.55f;
        m_upgradeGroup.alpha = 0f;
        m_upgradeSeq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
            .AppendInterval(delay)
            .Append(m_upgradeButton.DOScale(Vector3.one, 0.32f).SetEase(Ease.OutBack))
            .Join(m_upgradeGroup.DOFade(1f, 0.2f));
    }

    private void HideUpgradeButton(bool animated)
    {
        if (m_upgradeButton == null || !m_upgradeButton.gameObject.activeSelf) return;

        m_upgradeSeq?.Kill();
        StopArrowBob();
        m_upgradeGroup.blocksRaycasts = false;
        if (!animated)
        {
            m_upgradeGroup.alpha = 0f;
            m_upgradeButton.gameObject.SetActive(false);
            return;
        }

        m_upgradeSeq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
            .Append(m_upgradeButton.DOScale(Vector3.one * 0.55f, 0.2f).SetEase(Ease.InBack))
            .Join(m_upgradeGroup.DOFade(0f, 0.16f))
            .OnComplete(() => m_upgradeButton.gameObject.SetActive(false));
    }

    private void StartArrowBob()
    {
        if (m_upgradeArrow == null || (m_arrowBob != null && m_arrowBob.IsActive())) return;
        m_upgradeArrow.anchoredPosition = m_upgradeArrowOrigin;
        m_arrowBob = m_upgradeArrow.DOAnchorPosY(m_upgradeArrowOrigin.y + 5f, 0.65f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(m_upgradeArrow.gameObject);
    }

    private void StopArrowBob()
    {
        m_arrowBob?.Kill();
        m_arrowBob = null;
        if (m_upgradeArrow != null) m_upgradeArrow.anchoredPosition = m_upgradeArrowOrigin;
    }

    // ── Building (clones of existing Home buttons) ─────────────────────────────

    private RectTransform BuildCharacterButton(RectTransform house)
    {
        RectTransform rt = Clone(house, CharacterButtonName, house.parent);
        rt.SetSiblingIndex(house.GetSiblingIndex() + 1);
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = m_characterButtonPosition;
        rt.localScale = Vector3.one;

        Transform icon = rt.Find("Icon");
        m_characterIcon = icon != null ? icon.GetComponent<Image>() : null;
        m_characterDefaultIcon = m_characterIcon != null ? m_characterIcon.sprite : null;
        m_characterLabel = rt.GetComponentInChildren<TextMeshProUGUI>(true);
        if (m_characterLabel != null)
        {
            m_characterLabel.enableAutoSizing = true;
            m_characterLabel.fontSizeMin = 18f;
            m_characterLabel.fontSizeMax = 30f;
        }

        rt.GetComponent<Button>().onClick.AddListener(EnterCharacterMode);
        rt.gameObject.SetActive(IsUnlocked);
        return rt;
    }

    private RectTransform BuildBackButton(RectTransform houseBack)
    {
        if (houseBack == null) return null;
        RectTransform rt = Clone(houseBack, "BtnCharacterBack", houseBack.parent);
        rt.anchoredPosition = m_backButtonPosition;
        rt.localScale = Vector3.one;
        Button button = rt.GetComponent<Button>();
        if (button != null) button.onClick.AddListener(ExitCharacterMode);
        return rt;
    }

    private RectTransform BuildSelectButton(RectTransform play)
    {
        if (play == null) return null;
        RectTransform rt = Clone(play, "BtnSelectCharacter", play.parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = m_selectButtonPosition;
        rt.localScale = Vector3.one;
        Button button = rt.GetComponent<Button>();
        if (button != null) button.onClick.AddListener(OnClickSelectCharacter);
        return rt;
    }

    private RectTransform BuildUpgradeButton(RectTransform partButton)
    {
        if (partButton == null || m_heroView == null) return null;

        RectTransform rt = Clone(partButton, "BtnUpgradeOutfit", m_heroView.transform);
        // Keep the visuals of the house arrow, drop its house logic and runtime price tag.
        HousePartUpgradeButton houseLogic = rt.GetComponent<HousePartUpgradeButton>();
        if (houseLogic != null) DestroyImmediate(houseLogic);
        Transform priceTag = rt.Find("PriceTag");
        if (priceTag != null) DestroyImmediate(priceTag.gameObject);

        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
        rt.SetAsLastSibling();

        m_upgradeGroup = rt.GetComponent<CanvasGroup>();
        if (m_upgradeGroup == null) m_upgradeGroup = rt.gameObject.AddComponent<CanvasGroup>();

        Transform arrow = rt.Find("ArrowIcon");
        m_upgradeArrow = arrow as RectTransform;
        if (m_upgradeArrow != null) m_upgradeArrowOrigin = m_upgradeArrow.anchoredPosition;

        NeonButtonStyle style = rt.GetComponent<NeonButtonStyle>();
        if (style != null)
            style.SetPalette(ColUpgradeFill, ColUpgradeOuter, ColUpgradeInner, ColUpgradeArrow, Color.white);

        BuildUpgradeLabel(rt);

        Button button = rt.GetComponent<Button>();
        if (button != null)
        {
            button.interactable = true;
            button.onClick.AddListener(OnClickUpgrade);
        }
        return rt;
    }

    // Caption under the arrow ("TRANG PHỤC"), in the font of the Home buttons.
    private void BuildUpgradeLabel(RectTransform button)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var rt = (RectTransform)go.transform;
        rt.SetParent(button, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -6f);
        rt.sizeDelta = new Vector2(180f, 40f);

        m_upgradeLabel = go.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI fontSource = m_characterLabel;
        if (fontSource != null) m_upgradeLabel.font = fontSource.font;
        m_upgradeLabel.fontSize = 26f;
        m_upgradeLabel.fontStyle = FontStyles.Bold;
        m_upgradeLabel.alignment = TextAlignmentOptions.Center;
        m_upgradeLabel.color = ColUpgradeLabel;
        m_upgradeLabel.outlineWidth = 0.25f;
        m_upgradeLabel.outlineColor = new Color32(10, 18, 26, 255);
        m_upgradeLabel.raycastTarget = false;
        m_upgradeLabel.textWrappingMode = TextWrappingModes.NoWrap;
    }

    private void RefreshTexts()
    {
        if (m_upgradeLabel != null) m_upgradeLabel.text = Localizes.GetString(LocalizedKey.LABEL_OUTFIT);
        if (m_characterLabel != null) m_characterLabel.text = Localizes.GetString(LocalizedKey.BUTTON_CHARACTER);
        if (m_selectButton != null)
        {
            TextMeshProUGUI label = m_selectButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label != null) label.text = Localizes.GetString(LocalizedKey.BUTTON_SELECT_CHARACTER);
        }
    }

    /// <summary>NHÂN VẬT shows the avatar of the Home character; the text label is the fallback.</summary>
    private void RefreshCharacterButtonIcon()
    {
        if (m_characterButton == null) return;

        CharacterData card = HomeHero.CurrentCard;
        Sprite avatar = card != null ? card.Avatar : null;

        bool hasIcon = m_characterIcon != null && avatar != null;
        if (m_characterIcon != null)
        {
            m_characterIcon.sprite = hasIcon ? avatar : m_characterDefaultIcon;
            m_characterIcon.preserveAspect = true;
            m_characterIcon.gameObject.SetActive(hasIcon);
        }
        if (m_characterLabel != null)
            m_characterLabel.gameObject.SetActive(!hasIcon);
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private void SetModeVisualsImmediate()
    {
        if (m_backButton != null)
        {
            m_backButton.anchoredPosition = m_backButtonPosition + new Vector2(m_backSlideOffset, 0f);
            m_backButton.gameObject.SetActive(false);
        }
        if (m_selectButton != null)
        {
            m_selectButton.anchoredPosition = m_selectButtonPosition + new Vector2(0f, -m_bottomSlideOffset);
            m_selectButton.gameObject.SetActive(false);
        }
        if (m_upgradeButton != null)
        {
            m_upgradeGroup.alpha = 0f;
            m_upgradeGroup.blocksRaycasts = false;
            m_upgradeButton.gameObject.SetActive(false);
        }
    }

    private void AddHud(RectTransform rect, Vector2 hiddenOffset)
    {
        if (rect == null) return;
        m_hud.Add(new SlideTarget { Rect = rect, HiddenOffset = hiddenOffset, Origin = rect.anchoredPosition });
    }

    // Re-read resting positions on each entry (CỐT TRUYỆN and its ribbon move when TỰ DO unlocks),
    // except for a rect still sliding back from house mode or this mode.
    private void CaptureOrigins()
    {
        for (int i = 0; i < m_hud.Count; i++)
        {
            SlideTarget target = m_hud[i];
            if (DOTween.IsTweening(target.Rect)) continue;
            target.Origin = target.Rect.anchoredPosition;
            m_hud[i] = target;
        }
    }

    private RectTransform FindRect(string childName)
    {
        Transform found = FindChildRecursive(transform, childName);
        return found as RectTransform;
    }

    private static Transform FindChildRecursive(Transform parent, string childName)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == childName) return child;
            Transform found = FindChildRecursive(child, childName);
            if (found != null) return found;
        }
        return null;
    }

    // Copy of a scene button with its click events dropped (persistent calls included).
    private static RectTransform Clone(RectTransform source, string name, Transform parent)
    {
        GameObject go = Instantiate(source.gameObject, parent, false);
        go.name = name;
        Button button = go.GetComponent<Button>();
        if (button != null) button.onClick = new Button.ButtonClickedEvent();
        // The copy gets its own label from code: drop the source button's localized text.
        LocalizeElements.StripFrom(go);
        return (RectTransform)go.transform;
    }
}
