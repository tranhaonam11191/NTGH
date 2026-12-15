using System.Collections;
using System.Collections.Generic;
using NTGH.Teammates;
using NTGH.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using SS.UI;

public class HomeController : MonoBehaviour
{
    public static HomeController instance;

    [SerializeField] private HomeHeroView m_outfitView;
    [SerializeField] private HomeHouseTheme m_houseTheme;
    [SerializeField] private CurrencyDisplayView m_currencyDisplay;
    [SerializeField] private HeartDisplayView m_heartDisplay;
    [SerializeField] private HomeHouseUpgradeMode m_houseUpgradeMode;
    [Tooltip("Chế độ NHÂN VẬT. Để trống sẽ tự thêm component lúc chạy.")]
    [SerializeField] private HomeCharacterMode m_characterMode;

    [Header("Item Catalogs (ScriptableObjects)")]
    [SerializeField] private ItemCatalogSO m_outfitCatalog;
    [SerializeField] private ItemCatalogSO m_houseCatalog;
    [SerializeField] private ItemCatalogSO m_weaponCatalog;
    [SerializeField] private TeammateCardDatabaseSO m_teammateDatabase;

    [Header("Teammate Onboarding")]
    [Tooltip("Nút ĐỘI HÌNH. Để trống sẽ tự tìm GameObject tên BtnTeammates.")]
    [SerializeField] private GameObject m_teammateButton;
    private const string TeammateButtonName = "BtnTeammates";

    [Header("Home Feature Onboarding (FTUE)")]
    [Tooltip("Nút NHÀ CỬA. Để trống sẽ tự tìm GameObject tên BtnHouse.")]
    [SerializeField] private GameObject m_houseButton;
    [Tooltip("Nút TRANG PHỤC. Để trống sẽ tự tìm GameObject tên BtnOutfit.")]
    [SerializeField] private GameObject m_outfitButton;
    [Tooltip("Nút VŨ KHÍ. Để trống sẽ tự tìm GameObject tên BtnWeapon.")]
    [SerializeField] private GameObject m_weaponButton;
    [Tooltip("Nút CHƠI. Để trống sẽ tự tìm GameObject tên BtnPlay. Luôn neo giữa đáy màn.")]
    [SerializeField] private RectTransform m_playButton;
    [Tooltip("Dải tên màn ngay trên nút CHƠI (MÀN 5 · TÊN MÀN). Có thể để trống.")]
    [SerializeField] private TextMeshProUGUI m_stageRibbonText;
    [Tooltip("Nút TỰ DO (đấu tự do) dưới nút CỐT TRUYỆN. Để trống sẽ tự tìm GameObject tên BtnFreePlay.")]
    [SerializeField] private GameObject m_freePlayButton;
    private const string FreePlayButtonName = "BtnFreePlay";
    private const string HouseButtonName = "BtnHouse";
    private const string OutfitButtonName = "BtnOutfit";
    private const string WeaponButtonName = "BtnWeapon";
    private const string PlayButtonName = "BtnPlay";
    private Vector2 m_playButtonOrigin;
    private Vector2 m_stageRibbonOrigin;
    private bool m_hasPlayButtonOrigin;
    // Distance from the CỐT TRUYỆN row down to the TỰ DO row in Home.unity (300 -> 190).
    private const float FreePlayRowDrop = 110f;

    public HomeHouseTheme HouseTheme => m_houseTheme;
    public OutfitProgression Outfits => m_outfitView != null ? m_outfitView.Progression : null;

    private void Awake()
    {
        instance = this;
        SS.UI.Core.Init();
    }
    [SerializeField] TextMeshProUGUI m_textGold, m_textExp;

    public void Start()
    {
        if (Outfits != null)
            Outfits.RankChanged += OnOutfitUpgraded;
        Localizes.OnLanguageChanged += OnLanguageChanged;
        User.ResolveAbandonedBattleHeartAndSave();
        SetData();
        RefreshTeammateFeatureVisibility();
        RefreshHomeFeatureVisibility();
        RefreshFreePlayVisibility();
        RefreshCharacterVisibility();

        User.EnsureLoaded();
        if (User.data != null &&
            (User.data.HasPendingTeammateOnboarding() || User.data.HasPendingHomeFeatureOnboarding() ||
             NTGH.FreeBattle.FreeBattleGate.IsTutorialPending))
        {
            StartCoroutine(RunHomeOnboarding());
        }
        else if (SOManager.instance != null)
        {
            // Replaying from the beginning while an update added new story: offer to continue the main run.
            SOManager.instance.TryPromptContinueLatestStory(GetComponentInChildren<Canvas>());
        }

        AdsController.EnsureInstance().ShowBanner();
    }

    private void OnOutfitUpgraded(int rank) => SetData();

    // Settings popup changes the language over Home: rewrite the texts this controller sets in code.
    private void OnLanguageChanged() => RefreshStageRibbon();

    private void OnDestroy()
    {
        Localizes.OnLanguageChanged -= OnLanguageChanged;
        if (m_outfitView && Outfits != null)
            Outfits.RankChanged -= OnOutfitUpgraded;
        AdsController.instance?.HideBanner();
    }

    public void SetData()
    {
        User.EnsureLoaded();

        if (m_textExp != null)
            m_textExp.text = User.data.exp.ToString();

        int gold = User.data.gold;
        if (m_currencyDisplay != null)
            m_currencyDisplay.SetAmount(gold);
        else if (m_textGold != null)
            m_textGold.text = gold.ToString("N0");

        if (m_heartDisplay != null)
            m_heartDisplay.RefreshFromUserData();

        RefreshStageRibbon();
    }

    private void RefreshStageRibbon()
    {
        if (m_stageRibbonText == null || SOManager.instance == null) return;

        var level = SOManager.instance.CurrentLevelData;
        string title = level != null && !string.IsNullOrEmpty(level.displayName)
            ? level.DisplayName.ToUpperInvariant()
            : string.Empty;
        m_stageRibbonText.text = string.IsNullOrEmpty(title)
            ? UITexts.StageNumber.Format(SOManager.instance.CurrentLevelNumber)
            : UITexts.StageNumberWithName.Format(SOManager.instance.CurrentLevelNumber, title);
    }
    public void onCLickPlay()
    {
        if (SOManager.instance != null && SOManager.instance.IsCampaignCompleted)
        {
            SOManager.instance.ShowComingSoon(GetComponentInChildren<Canvas>());
            return;
        }

        User.RefreshHeartsAndSave();
        bool requiresHeart = SOManager.instance == null || SOManager.instance.CurrentLevelRequiresHeart;
        if (requiresHeart && User.data != null && !User.data.HasHeart())
        {
            BuyHeartPopupController.Open(
                onHeartsUpdated: SetData,
                callerCanvas: GetComponentInChildren<Canvas>());
            return;
        }

        SOManager.instance.PlayCurrentLevel(GetComponentInChildren<Canvas>());
    }

    public void OnClickHeart()
    {
        BuyHeartPopupController.Open(
            onHeartsUpdated: SetData,
            callerCanvas: GetComponentInChildren<Canvas>());
    }

    public void SetHeartDisplayReference(HeartDisplayView heartDisplay)
    {
        m_heartDisplay = heartDisplay;
    }

    public void OnClickWeapon()
    {
        if (!HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.Weapon)) return;

        if (m_weaponCatalog != null)
        {
            ItemSelectPopupController.Open(
                m_weaponCatalog,
                onItemSelected: HandleWeaponSelected,
                isEquipped: item => User.data != null && User.data.current_weapon_id == item.Id,
                isUnlocked: item => User.data != null && User.data.IsItemUnlocked(item.Id),
                labelOverride: UITexts.Weapon.Get(),
                callerCanvas: GetComponentInChildren<Canvas>());
            return;
        }

        SS.UI.Core.Load<ShopWeapon>("ShopWeapon", LoadSceneMode.Additive);
    }

    public void OnClickEvent()
    {
        Debug.Log("[HomeController] OnClickEvent");
    }

    public void OnClickOutfit()
    {
        if (!HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.Outfit)) return;

        // Outfits of whoever stands on Home: Đầu Bự's rank catalog, another card's own outfits, or nothing.
        if (HomeHero.IsMainHeroOnHome)
        {
            if (m_outfitCatalog == null)
            {
                Debug.LogWarning("[HomeController] Outfit catalog is not assigned.");
                return;
            }

            ItemSelectPopupController.Open(
                m_outfitCatalog,
                onItemSelected: HandleOutfitSelected,
                isEquipped: item => Outfits != null && Outfits.CurrentOutfitId == item.Id,
                isUnlocked: item => Outfits != null && Outfits.IsUnlocked(item.Id),
                labelOverride: UITexts.Outfit.Get(),
                callerCanvas: GetComponentInChildren<Canvas>());
            return;
        }

        OutfitProgression progression = m_outfitView != null ? m_outfitView.CurrentProgression : null;
        ItemSelectPopupController.Open(
            BuildOutfitEntries(progression),
            UITexts.Outfit.Get(),
            onItemSelected: item =>
            {
                if (item == null || progression == null) return;
                progression.UnlockAndEquipById(item.Id);
                SetData();
            },
            isEquipped: item => progression != null && progression.CurrentOutfitId == item.Id,
            isUnlocked: item => progression != null && progression.IsUnlocked(item.Id),
            callerCanvas: GetComponentInChildren<Canvas>());
    }

    // Popup entries for a non-main character's outfits; empty when the character has none.
    private static List<SelectableItemEntry> BuildOutfitEntries(OutfitProgression progression)
    {
        var entries = new List<SelectableItemEntry>();
        if (progression == null) return entries;

        foreach (OutfitData outfit in progression.Outfits)
        {
            if (outfit == null || string.IsNullOrEmpty(outfit.OutfitId)) continue;
            entries.Add(new SelectableItemEntry(
                outfit.OutfitId,
                outfit.DisplayName,
                outfit.RankTitle,
                outfit.PreviewSprite,
                outfit.UnlockMethod,
                outfit.PriceGold,
                outfit.AdsRequired));
        }

        return entries;
    }

    /// <summary>NHÂN VẬT: hides the Home HUD and shows outfit upgrade + character pick around the hero.</summary>
    public void OnClickCharacter()
    {
        if (!HomeCharacterMode.IsUnlocked) return;
        ResolveCharacterMode().EnterCharacterMode();
    }

    private HomeCharacterMode ResolveCharacterMode()
    {
        if (m_characterMode == null)
        {
            m_characterMode = GetComponent<HomeCharacterMode>();
            if (m_characterMode == null) m_characterMode = gameObject.AddComponent<HomeCharacterMode>();
        }
        m_characterMode.EnsureBuilt();
        return m_characterMode;
    }

    /// <summary>NHÂN VẬT appears with the squad or the outfits (docs/FTUE/FTUE.md).</summary>
    private void RefreshCharacterVisibility()
    {
        ResolveCharacterMode().RefreshVisibility();
    }

    public void OnClickHouse()
    {
        if (!HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.House)) return;

        if (m_houseUpgradeMode != null)
        {
            m_houseUpgradeMode.EnterHouseMode();
            return;
        }

        if (m_houseCatalog == null)
        {
            Debug.LogWarning("[HomeController] House catalog is not assigned.");
            return;
        }

        ItemSelectPopupController.Open(
            m_houseCatalog,
            onItemSelected: HandleHouseSelected,
            isEquipped: IsHouseEntryEquipped,
            isUnlocked: IsHouseEntryUnlocked,
            labelOverride: UITexts.House.Get(),
            callerCanvas: GetComponentInChildren<Canvas>());
    }

    private void HandleOutfitSelected(SelectableItemEntry item)
    {
        if (item == null || Outfits == null) return;
        Outfits.UnlockAndEquipById(item.Id);
        SetData();
    }

    private void HandleHouseSelected(SelectableItemEntry item)
    {
        if (item == null || m_houseTheme == null) return;
        if (TryParseHousePayload(item.Payload, out HomeHouseTheme.Part part, out HomeHouseTheme.Level level))
        {
            m_houseTheme.SetPartLevel(part, level);
            SetData();
        }
    }

    private void HandleWeaponSelected(SelectableItemEntry item)
    {
        if (item == null) return;
        User.EnsureLoaded();
        User.data.UnlockItem(item.Id);
        User.data.SetCurrentWeapon(item.Id);
        User.Save();
        SetData();
    }

    private bool IsHouseEntryEquipped(SelectableItemEntry item)
    {
        if (item == null || m_houseTheme == null) return false;
        return TryParseHousePayload(item.Payload, out HomeHouseTheme.Part part, out HomeHouseTheme.Level level)
               && m_houseTheme.GetPartLevel(part) == level;
    }

    private bool IsHouseEntryUnlocked(SelectableItemEntry item)
    {
        if (item == null || m_houseTheme == null) return false;
        return TryParseHousePayload(item.Payload, out HomeHouseTheme.Part part, out HomeHouseTheme.Level level)
               && m_houseTheme.IsPartLevelUnlocked(part, level);
    }

    private static bool TryParseHousePayload(string payload, out HomeHouseTheme.Part part, out HomeHouseTheme.Level level)
    {
        part = HomeHouseTheme.Part.Awning;
        level = HomeHouseTheme.Level.Dilapidated;
        if (string.IsNullOrEmpty(payload)) return false;

        string[] tokens = payload.Split(':');
        if (tokens.Length != 2) return false;

        if (!System.Enum.TryParse(tokens[0], out part)) return false;
        if (!int.TryParse(tokens[1], out int lvlInt)) return false;

        level = (HomeHouseTheme.Level)Mathf.Clamp(lvlInt, (int)HomeHouseTheme.Level.Dilapidated, (int)HomeHouseTheme.Level.Renovated);
        return true;
    }

    public void OnClickAddCurrency()
    {
        Debug.Log("[HomeController] OnClickAddCurrency");
    }

    public void OnClickMap()
    {

    }

    public void OnCLickPeople()
    {
        OnClickTeammates();
    }

    private TeammateCardDatabaseSO ResolveTeammateDatabase()
    {
        return m_teammateDatabase != null
            ? m_teammateDatabase
            : (SOManager.instance != null ? SOManager.instance.TeammateDatabase : null);
    }

    private GameObject ResolveTeammateButton()
    {
        if (m_teammateButton == null)
        {
            m_teammateButton = FindChildRecursive(transform, TeammateButtonName);
        }
        return m_teammateButton;
    }

    private static GameObject FindChildRecursive(Transform parent, string childName)
    {
        if (parent == null) return null;
        for (int i = 0; i < parent.childCount; i++)
        {
            var child = parent.GetChild(i);
            if (child.name == childName) return child.gameObject;
            var found = FindChildRecursive(child, childName);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>The squad button stays hidden while the story-only levels are being played.</summary>
    private void RefreshTeammateFeatureVisibility()
    {
        var button = ResolveTeammateButton();
        if (button != null)
        {
            button.SetActive(TeammateFeatureGate.IsSquadUnlocked);
        }
    }

    /// <summary>Hides NHÀ CỬA / TRANG PHỤC / VŨ KHÍ until their FTUE unlock level is beaten.</summary>
    private void RefreshHomeFeatureVisibility()
    {
        for (int i = 0; i < HomeFeatureGate.All.Length; i++)
        {
            var feature = HomeFeatureGate.All[i];
            var button = ResolveHomeFeatureButton(feature);
            if (button != null)
            {
                button.SetActive(HomeFeatureGate.IsUnlocked(feature));
            }
        }
        RefreshPlayButtonLayout(HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.House));
    }

    /// <summary>CHƠI stays at the bottom center whether or not NHÀ CỬA is unlocked (UI redesign, concept 3.1).</summary>
    private void RefreshPlayButtonLayout(bool houseVisible)
    {
        if (m_playButton == null)
        {
            var go = FindChildRecursive(transform, PlayButtonName);
            if (go != null) m_playButton = go.transform as RectTransform;
        }
        if (m_playButton == null) return;

        RectTransform ribbon = m_stageRibbonText != null ? m_stageRibbonText.transform.parent as RectTransform : null;
        if (!m_hasPlayButtonOrigin)
        {
            m_playButtonOrigin = m_playButton.anchoredPosition;
            if (ribbon != null) m_stageRibbonOrigin = ribbon.anchoredPosition;
            m_hasPlayButtonOrigin = true;
        }

        // BtnPlay is anchored at bottom-center, so x = 0 centers it. NHÀ CỬA sits on the left
        // without pushing CHƠI off center, so houseVisible no longer moves it.
        // CỐT TRUYỆN sits above TỰ DO; while TỰ DO is locked it drops into TỰ DO's row (with its stage ribbon).
        float drop = NTGH.FreeBattle.FreeBattleGate.IsUnlocked ? 0f : FreePlayRowDrop;
        m_playButton.anchoredPosition = new Vector2(0f, m_playButtonOrigin.y - drop);
        if (ribbon != null) ribbon.anchoredPosition = m_stageRibbonOrigin - new Vector2(0f, drop);
    }

    private GameObject ResolveHomeFeatureButton(HomeFeatureGate.Feature feature)
    {
        switch (feature)
        {
            case HomeFeatureGate.Feature.House:
                if (m_houseButton == null) m_houseButton = FindChildRecursive(transform, HouseButtonName);
                return m_houseButton;
            case HomeFeatureGate.Feature.Outfit:
                if (m_outfitButton == null) m_outfitButton = FindChildRecursive(transform, OutfitButtonName);
                return m_outfitButton;
            default:
                if (m_weaponButton == null) m_weaponButton = FindChildRecursive(transform, WeaponButtonName);
                return m_weaponButton;
        }
    }

    /// <summary>
    /// FTUE on Home (docs/FTUE/FTUE.md): squad onboarding first, then each newly unlocked Home button in order.
    /// Each step waits for the screen it opened to close before the next one starts.
    /// </summary>
    private IEnumerator RunHomeOnboarding()
    {
        // Let Home finish its first layout pass so the tutorials can measure their buttons.
        yield return null;
        yield return null;

        if (User.data == null) yield break;

        if (User.data.HasPendingTeammateOnboarding())
        {
            yield return RunTeammateOnboarding();
        }

        for (int i = 0; i < HomeFeatureGate.All.Length; i++)
        {
            var feature = HomeFeatureGate.All[i];
            if (User.data != null && User.data.IsHomeFeatureTutorialPending(feature))
            {
                yield return RunHomeFeatureTutorial(feature);
            }
        }

        // The whole chain is done: TỰ DO appears and gets its own spotlight once.
        RefreshFreePlayVisibility();
        RefreshCharacterVisibility();
        if (NTGH.FreeBattle.FreeBattleGate.IsTutorialPending)
        {
            yield return RunFreePlayTutorial();
        }
    }

    private IEnumerator RunFreePlayTutorial()
    {
        var button = ResolveFreePlayButton();
        if (button == null || !button.activeInHierarchy) yield break;

        bool clicked = false;
        HomeSquadTutorialOverlay.Show(
            button.transform as RectTransform,
            UITexts.TutorialFreeBattle.Get(),
            () =>
            {
                clicked = true;
                User.EnsureLoaded();
                if (User.data != null)
                {
                    User.data.free_battle_tutorial_done = true;
                    User.Save();
                }
                OnClickFreePlay();
            });

        while (!clicked) yield return null;
        yield return WaitForHomeIdle();
    }

    private GameObject ResolveFreePlayButton()
    {
        if (m_freePlayButton == null) m_freePlayButton = FindChildRecursive(transform, FreePlayButtonName);
        return m_freePlayButton;
    }

    /// <summary>TỰ DO stays hidden until the Home tutorial chain is done (docs/FTUE/FTUE.md).</summary>
    private void RefreshFreePlayVisibility()
    {
        var button = ResolveFreePlayButton();
        if (button != null) button.SetActive(NTGH.FreeBattle.FreeBattleGate.IsUnlocked);
        RefreshPlayButtonLayout(HomeFeatureGate.IsUnlocked(HomeFeatureGate.Feature.House));
    }

    /// <summary>TỰ DO: opens the free battle setup screen.</summary>
    public void OnClickFreePlay()
    {
        if (!NTGH.FreeBattle.FreeBattleGate.IsUnlocked) return;

        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");

        NTGH.FreeBattle.FreeBattleSetupController.Open(GetComponentInChildren<Canvas>(), onClosed: SetData);
    }

    private IEnumerator RunHomeFeatureTutorial(HomeFeatureGate.Feature feature)
    {
        var button = ResolveHomeFeatureButton(feature);
        if (button != null) button.SetActive(true);
        if (feature == HomeFeatureGate.Feature.House) RefreshPlayButtonLayout(true);
        RefreshCharacterVisibility();

        bool clicked = false;
        HomeSquadTutorialOverlay.Show(
            button != null ? button.transform as RectTransform : null,
            GetHomeFeatureTutorialMessage(feature),
            () =>
            {
                clicked = true;
                User.EnsureLoaded();
                if (User.data != null)
                {
                    User.data.MarkHomeFeatureTutorialDone(feature);
                    User.Save();
                }
                OpenHomeFeature(feature);
            });

        while (!clicked) yield return null;
        yield return WaitForHomeIdle();
    }

    private static string GetHomeFeatureTutorialMessage(HomeFeatureGate.Feature feature)
    {
        switch (feature)
        {
            case HomeFeatureGate.Feature.House:
                return UITexts.TutorialHouse.Get();
            case HomeFeatureGate.Feature.Outfit:
                return UITexts.TutorialOutfit.Get();
            default:
                return UITexts.TutorialWeapon.Get();
        }
    }

    private void OpenHomeFeature(HomeFeatureGate.Feature feature)
    {
        switch (feature)
        {
            case HomeFeatureGate.Feature.House: OnClickHouse(); break;
            case HomeFeatureGate.Feature.Outfit: OnClickOutfit(); break;
            default: OnClickWeapon(); break;
        }
    }

    /// <summary>Waits until no SS.UI popup is open and house mode has been left (and its slide-back finished).</summary>
    private IEnumerator WaitForHomeIdle()
    {
        // Give a just-opened popup a frame to register with the screen manager.
        yield return null;
        while (!SS.UI.Core.IsNoMoreScreen() || (m_houseUpgradeMode != null && m_houseUpgradeMode.IsHouseMode)
               || (m_characterMode != null && m_characterMode.IsCharacterMode))
        {
            yield return null;
        }
        // The Home HUD slides back after popups / house mode; the next overlay measures button positions.
        yield return new WaitForSecondsRealtime(0.5f);
    }

    private IEnumerator RunTeammateOnboarding()
    {
        var db = ResolveTeammateDatabase();
        if (db == null || User.data == null) yield break;

        Canvas callerCanvas = GetComponentInChildren<Canvas>();

        if (!User.data.teammate_intro_cards_claimed)
        {
            var cards = new List<CharacterData>();
            for (int i = 0; i < TeammateFeatureGate.IntroCardIds.Length; i++)
            {
                var card = db.GetCardById(TeammateFeatureGate.IntroCardIds[i]);
                if (card != null && !User.data.IsTeammateUnlocked(card.Id))
                {
                    cards.Add(card);
                }
            }

            bool claimed = false;
            TeammateCardRewardController.Open(
                db,
                cards,
                onClaimed: () => claimed = true,
                callerCanvas: callerCanvas,
                openSquadOnClose: false,
                claimButtonLabel: UITexts.Continue.Get());

            while (!claimed) yield return null;

            User.data.teammate_intro_cards_claimed = true;
            // Intro cards join the squad at once so they fight in the very next level.
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i].CanJoinSquad) User.data.TryEquipTeammate(cards[i].Id);
            }
            User.data.EnsureTeammateDefaults(db);
            User.Save();
        }

        if (!User.data.teammate_squad_tutorial_done)
        {
            bool clicked = false;
            ShowSquadTutorial(db, callerCanvas, () => clicked = true);
            while (!clicked) yield return null;
            yield return WaitForHomeIdle();
        }
    }

    private void ShowSquadTutorial(TeammateCardDatabaseSO db, Canvas callerCanvas, System.Action onTargetClicked)
    {
        var button = ResolveTeammateButton();
        if (button != null) button.SetActive(true);
        RefreshCharacterVisibility();

        HomeSquadTutorialOverlay.Show(
            button != null ? button.transform as RectTransform : null,
            UITexts.TutorialSquad.Get(),
            () =>
            {
                onTargetClicked?.Invoke();
                TeammateSquadPopupController.OpenForTutorial(
                    db,
                    TeammateFeatureGate.IntroCardIds,
                    onClosed: () =>
                    {
                        User.EnsureLoaded();
                        if (User.data != null)
                        {
                            User.data.teammate_squad_tutorial_done = true;
                            User.Save();
                        }
                        SetData();
                    },
                    onChanged: SetData,
                    callerCanvas: callerCanvas);
            });
    }

    public void OnClickTeammates()
    {
        if (!TeammateFeatureGate.IsSquadUnlocked) return;

        var db = ResolveTeammateDatabase();

        if (db == null)
        {
            Debug.LogWarning("[HomeController] TeammateCardDatabaseSO is not assigned.");
            return;
        }

        TeammateSquadPopupController.Open(
            db,
            onChanged: SetData,
            callerCanvas: GetComponentInChildren<Canvas>());
    }

    /// <summary>BỘ SƯU TẬP: thẻ các nhân vật đã xuất hiện (nút BtnCollection trên Home).</summary>
    public void OnClickCollection()
    {
        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");

        CollectionScreenController.Open(
            ResolveTeammateDatabase(),
            GetComponentInChildren<Canvas>());
    }

    [SerializeField] SoundSettings _soundSettings;

    public void OnClickSettings()
    {
        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");

        SettingsPopupController.OpenForHome(GetComponentInChildren<Canvas>());
    }
}
