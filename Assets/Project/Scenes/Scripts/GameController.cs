using DG.Tweening;
using NTGH.Battle;
using NTGH.Teammates;
using NTGH.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SS.UI;

public delegate void callback();

[Serializable]
public class CharacterOnGame
{

    public Image m_imgAvatar;

    public Image m_Health;


    public Image m_timeToAttack;

    public ParticleSystem m_effHit;

    public TextMeshProUGUI m_txtName;

    public TextMeshProUGUI m_txtLevel;

    [Tooltip("Rank / title line next to the name (chuc vu). Optional.")]
    public TextMeshProUGUI m_txtTitle;

    public TextMeshProUGUI m_txtHealth;


    [Header("Support Loadout UI")]
    public Image m_imgWeaponSlot;

    public Image m_imgOutfitSlot;

    public TeammateCardView[] m_teammateSlots;

    [Header("Mana")]
    public ManaBarView m_manaBar;

    Vector2 m_avatarBaseAnchoredPos;
    Color m_avatarBaseColor = Color.white;
    bool m_avatarDefaultsCached;
    Sequence m_hitFeedbackSeq;

    public void ApplyLoadout(BattleLoadout loadout)
    {
        if (loadout == null) return;

        if (m_imgWeaponSlot != null && loadout.WeaponIcon != null)
        {
            m_imgWeaponSlot.sprite = loadout.WeaponIcon;
            m_imgWeaponSlot.color = Color.white;
        }

        if (m_imgOutfitSlot != null && loadout.OutfitIcon != null)
        {
            m_imgOutfitSlot.sprite = loadout.OutfitIcon;
            m_imgOutfitSlot.color = Color.white;
        }

        if (m_teammateSlots != null)
        {
            for (int i = 0; i < m_teammateSlots.Length; i++)
            {
                var slotView = m_teammateSlots[i];
                if (slotView == null) continue;

                CharacterData card = i < loadout.Teammates.Length ? loadout.Teammates[i] : null;
                slotView.Bind(card);
            }
        }
    }

    Character m_character;
    CharacterData m_titleSource;

    /// <summary>Remembers the character whose rank (chuc vu) fills the title line.</summary>
    public void SetTitleSource(CharacterData data)
    {
        m_titleSource = data;
        RefreshTitle();
    }

    void RefreshTitle()
    {
        if (m_txtTitle == null) return;
        string title = m_titleSource != null ? m_titleSource.ChucVuName : string.Empty;
        m_txtTitle.text = title;
        m_txtTitle.gameObject.SetActive(!string.IsNullOrEmpty(title));
    }

    /// <summary>Writes the fighter's name in the current language.</summary>
    public void RefreshName()
    {
        RefreshTitle();
        if (m_txtName != null && m_character != null && !string.IsNullOrEmpty(m_character.Name))
        {
            m_txtName.text = m_character.DisplayName;
        }
    }

    public void Setup(Character character)
    {
        if (m_imgAvatar != null && character.avatar != null)
        {
            m_imgAvatar.sprite = character.avatar;
        }
        if (m_Health != null)
        {
            m_Health.fillAmount = 1f;
        }
        if (m_timeToAttack != null)
        {
            m_timeToAttack.fillAmount = 1f;
        }
        m_character = character;
        RefreshName();
        CacheAvatarDefaults();
        UpdateHealthText(character.health, character.health);
    }

    private void CacheAvatarDefaults()
    {
        if (m_avatarDefaultsCached || m_imgAvatar == null) return;
        m_avatarBaseAnchoredPos = m_imgAvatar.rectTransform.anchoredPosition;
        m_avatarBaseColor = m_imgAvatar.color;
        m_avatarDefaultsCached = true;
    }

    public void PlayHitFeedback(bool shielded = false)
    {
        if (m_imgAvatar == null) return;
        CacheAvatarDefaults();

        m_hitFeedbackSeq?.Kill();
        m_imgAvatar.DOKill();
        m_imgAvatar.rectTransform.DOKill();

        m_imgAvatar.rectTransform.anchoredPosition = m_avatarBaseAnchoredPos;
        Color flashColor = shielded
            ? Color.Lerp(m_avatarBaseColor, new Color(0.75f, 0.90f, 1f, m_avatarBaseColor.a), 0.35f)
            : new Color(1f, 0.28f, 0.28f, m_avatarBaseColor.a);
        float duration = shielded ? 0.22f : 0.28f;
        float shakeStrength = shielded ? 6f : 14f;
        int shakeVibrato = shielded ? 16 : 24;

        m_imgAvatar.color = flashColor;

        m_hitFeedbackSeq = DOTween.Sequence().SetLink(m_imgAvatar.gameObject)
            .Join(m_imgAvatar.DOColor(m_avatarBaseColor, duration).SetEase(Ease.OutQuad))
            .Join(m_imgAvatar.rectTransform.DOShakeAnchorPos(duration, shakeStrength, shakeVibrato, 90f, false, true))
            .OnComplete(() =>
            {
                if (m_imgAvatar != null)
                {
                    m_imgAvatar.color = m_avatarBaseColor;
                    m_imgAvatar.rectTransform.anchoredPosition = m_avatarBaseAnchoredPos;
                }
            });
    }

    public bool HasEquippedCardType(TeammateCardType cardType)
    {
        if (m_teammateSlots == null) return false;
        for (int i = 0; i < m_teammateSlots.Length; i++)
        {
            var slot = m_teammateSlots[i];
            if (slot != null && slot.CurrentCard != null && slot.CurrentCard.CardType == cardType)
            {
                return true;
            }
        }
        return false;
    }

    public void PlaySupportCardsGlow()
    {
        if (m_teammateSlots == null) return;
        for (int i = 0; i < m_teammateSlots.Length; i++)
        {
            var slot = m_teammateSlots[i];
            if (slot != null && slot.CurrentCard != null && slot.CurrentCard.CardType == TeammateCardType.Defender)
            {
                slot.PlaySupportGlow();
            }
        }
    }

    public void PlayHealCardsPulse(TeammateCardType healType)
    {
        if (m_teammateSlots == null) return;
        for (int i = 0; i < m_teammateSlots.Length; i++)
        {
            var slot = m_teammateSlots[i];
            if (slot != null && slot.CurrentCard != null && slot.CurrentCard.CardType == healType)
            {
                slot.PlayHealPulse();
            }
        }
    }

    public void PlayManaCardsPulse()
    {
        PlayHealCardsPulse(TeammateCardType.ManaBoost);
    }

    public void UpdateMana(float current, float max, bool animate = true)
    {
        if (m_manaBar != null) m_manaBar.SetMana(current, max, animate);
    }

    public void KillTweens()
    {
        m_Health?.DOKill();
        m_hitFeedbackSeq?.Kill();
        if (m_imgAvatar != null)
        {
            m_imgAvatar.DOKill();
            m_imgAvatar.rectTransform.DOKill();
        }
        if (m_teammateSlots != null)
        {
            for (int i = 0; i < m_teammateSlots.Length; i++)
            {
                m_teammateSlots[i]?.KillHighlightTween(restoreVisuals: false);
            }
        }
    }

    public void UpdateAttackTimer(float progress)
    {
        float clamped = Mathf.Clamp01(progress);
        Image timer = EnsureAttackTimer();
        if (timer == null) return;

        if (timer.sprite != null && timer.type == Image.Type.Filled)
        {
            timer.fillAmount = clamped;
        }
        else
        {
            RectTransform rect = timer.rectTransform;
            rect.anchorMax = new Vector2(clamped, rect.anchorMax.y);
        }
    }

    private Image EnsureAttackTimer()
    {
        if (m_timeToAttack != null)
        {
            return m_timeToAttack;
        }

        if (m_imgAvatar == null)
        {
            return null;
        }

        GameObject timerObj = new GameObject("AttackTimer", typeof(RectTransform), typeof(Image));
        RectTransform rect = timerObj.GetComponent<RectTransform>();
        rect.SetParent(m_imgAvatar.rectTransform, false);
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0f, 0f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(0f, 10f);

        Image timer = timerObj.GetComponent<Image>();
        timer.color = new Color(1f, 0.55f, 0f, 1f);
        timer.raycastTarget = false;

        Sprite barSprite = m_Health != null ? m_Health.sprite : null;
        if (barSprite != null)
        {
            timer.sprite = barSprite;
            timer.type = Image.Type.Filled;
            timer.fillMethod = Image.FillMethod.Horizontal;
            timer.fillOrigin = (int)Image.OriginHorizontal.Left;
            timer.fillAmount = 1f;
        }

        m_timeToAttack = timer;
        return m_timeToAttack;
    }

    public void UpdateHealthText(float currentHp, int maxHp)
    {
        if (m_txtHealth == null) return;
        int cur = Mathf.Max(0, Mathf.CeilToInt(currentHp));
        m_txtHealth.text = $"{FormatNumber(cur)} / {FormatNumber(maxHp)}";
    }

    private static string FormatNumber(int value)
    {
        return value.ToString("N0").Replace(",", ".");
    }
}

public class GameController : MonoBehaviour
{
    public const string SCENE_NAME = "Game";     
    public static GameController instance;

    [SerializeField] float speedMove;

    private void RefreshStageTitle()
    {
        if (m_StageTitle == null || Data == null) return;
        m_StageTitle.text = m_IsFreeBattle
            ? ContentTexts.BattleVersus.Format(Data.DisplayName, Data.defaultPlayer.Character.DisplayName, Data.enemy.Character.DisplayName)
            : UITexts.StageTitle.Format(SOManager.instance.CurrentLevelNumber, Data.DisplayName);
    }

    // The Settings popup can change the language mid-battle: rewrite what this controller set in code.
    // Teammate cards, dialogue lines, the booster bar and localized components refresh themselves.
    private void OnLanguageChanged()
    {
        RefreshStageTitle();
        Player?.RefreshName();
        Enemy?.RefreshName();
    }

    private void Awake()
    {
        instance = this;
        Localizes.OnLanguageChanged += OnLanguageChanged;
        if (m_EnemyPanel != null)
        {
            m_EnemyPanelParent = (RectTransform)m_EnemyPanel.parent;
            m_EnemyTopMargin = -m_EnemyPanel.anchoredPosition.y;
        }
        Core.Init();
    }
    [SerializeField] GameItem gameItemBase;
    public Item[] arrGameItem;
    [SerializeField] Transform m_content;

    public static GameItem CurrentItem1;
    public static GameItem CurrentItem2;

    public List<GameItem> lstGameItem = new List<GameItem>();

    public List<GameItem> lstGameCompleteHorizontal = new List<GameItem>();
    public List<GameItem> lstGameItemCompleteVertical = new List<GameItem>();

    public List<List<GameItem>> allListItemVertical = new List<List<GameItem>>();
    public List<List<GameItem>> allListItemHorizontal = new List<List<GameItem>>();


    public static bool moving;

    public static bool canClick;

    bool GameOver;

    LevelData Data;

    [SerializeField] CharacterOnGame Player, Enemy;


    [SerializeField] RectTransform m_EnemyPanel;
    RectTransform m_EnemyPanelParent;
    float m_EnemyTopMargin;

    [SerializeField] TextMeshProUGUI m_StageTitle;

    //Effect
    [Header("Effect")]
    [SerializeField] ParticleSystem m_effAttack;
    [SerializeField] ParticleSystem m_effShield;
    [SerializeField] float m_shieldEffectScale = 0.35f;

    [Header("Special Move")]
    [SerializeField] SpecialMoveCutInView m_specialCutIn;
    [SerializeField] float m_specialSwordSpread = 0.6f;
    [SerializeField] float m_specialSwordStagger = 0.1f;
    float m_PlayerMana, m_EnemyMana;
    bool m_SpecialPlaying;

    [Header("Weapon")]
    [SerializeField] Image m_WeaponImage;
    CreateItemReward weapon;
    [Tooltip("Weapon support slot of the player (cooldown in seconds, then a sword volley). Optional.")]
    [SerializeField] WeaponSlotView m_playerWeaponSlot;
    [Tooltip("Weapon support slot of the enemy. Optional.")]
    [SerializeField] WeaponSlotView m_enemyWeaponSlot;

    [Header("Stage (1.7.0)")]
    [Tooltip("Fighters + stage background. Optional: without it the battle runs with the HUD only.")]
    [SerializeField] NTGH.Battle.BattleStageController m_battleStage;

    /// <summary>Raised when a special move lands (true = player cast it).</summary>
    public event Action<bool> SpecialImpact;
    /// <summary>Raised when a normal attack lands (true = player match attack, false = enemy timed attack).</summary>
    public event Action<bool> NormalAttackImpact;

    struct ElevatedHudSlot
    {
        public RectTransform Target;
        public Transform OriginalParent;
        public int OriginalSiblingIndex;
        public Vector2 OriginalAnchorMin;
        public Vector2 OriginalAnchorMax;
        public Vector2 OriginalPivot;
        public Vector2 OriginalAnchoredPos;
        public Vector2 OriginalSizeDelta;
        public Vector3 OriginalScale;
        public bool IsElevated;

        public void Elevate(RectTransform target, RectTransform topContainer)
        {
            if (target == null || topContainer == null || IsElevated)
                return;

            Target = target;
            OriginalParent = target.parent;
            OriginalSiblingIndex = target.GetSiblingIndex();
            OriginalAnchorMin = target.anchorMin;
            OriginalAnchorMax = target.anchorMax;
            OriginalPivot = target.pivot;
            OriginalAnchoredPos = target.anchoredPosition;
            OriginalSizeDelta = target.sizeDelta;
            OriginalScale = target.localScale;

            target.SetParent(topContainer, false);
            target.anchorMin = OriginalAnchorMin;
            target.anchorMax = OriginalAnchorMax;
            target.pivot = OriginalPivot;
            target.sizeDelta = OriginalSizeDelta;
            target.anchoredPosition = OriginalAnchoredPos;
            target.localScale = OriginalScale;
            target.SetAsLastSibling();

            IsElevated = true;
        }

        public void Restore()
        {
            if (!IsElevated)
                return;

            IsElevated = false;

            if (Target == null)
                return;

            if (OriginalParent != null)
            {
                Target.SetParent(OriginalParent, false);
                Target.SetSiblingIndex(OriginalSiblingIndex);
                Target.anchorMin = OriginalAnchorMin;
                Target.anchorMax = OriginalAnchorMax;
                Target.pivot = OriginalPivot;
                Target.sizeDelta = OriginalSizeDelta;
                Target.anchoredPosition = OriginalAnchoredPos;
                Target.localScale = OriginalScale;
            }
            else if (Target.gameObject != null)
            {
                Destroy(Target.gameObject);
            }

            Target = null;
            OriginalParent = null;
        }
    }

    [Header("Battle Result Popups")]
    [SerializeField] HeartDisplayView m_heartDisplay;
    [SerializeField] CurrencyDisplayView m_currencyDisplay;
    [SerializeField] GameObject m_settingsButton;
    const string SettingsButtonName = "BtnSettings";
    [SerializeField] int m_winRewardGold = 350;
    [SerializeField] int m_loseGoldPenalty = 200;
    [SerializeField] int m_reviveGoldCost = 200;
    [SerializeField, Range(0.1f, 1f)] float m_reviveHealthPercent = 1f;

    ElevatedHudSlot m_heartHudSlot;
    ElevatedHudSlot m_currencyHudSlot;
    int m_battleHudElevateRefCount;
    bool m_battleHudIsElevated;
    
    readonly HashSet<LevelConversation> m_Played = new HashSet<LevelConversation>();
    readonly List<ConversationData> m_PendingLines = new List<ConversationData>();
    readonly List<string> m_PendingConversationKeys = new List<string>();
    bool m_ShowingStory;
    float m_PlayerHp, m_EnemyHp;
    // HealOverTime cards: seconds left until each card's next heal (index = loadout slot).
    readonly float[] m_PlayerHealTimers = new float[TeammateCardDatabaseSO.MaxSquadSlots];
    readonly float[] m_EnemyHealTimers = new float[TeammateCardDatabaseSO.MaxSquadSlots];
    int m_PlayerMaxHp, m_EnemyMaxHp;
    BattleLoadout m_PlayerLoadout, m_EnemyLoadout;
    int m_PlayerPower, m_PlayerDefense, m_EnemyPower, m_EnemyDefense;
    float m_EnemyAttackProgress = 1f;
    bool m_FinalStand;
    bool m_HasClicked;
    float m_SecondsSinceFirstClick;
    resultType m_Result;
    bool m_ResultShown;
    float m_LastPlayerShieldTime = -10f;
    float m_LastEnemyShieldTime = -10f;
    int m_BoosterPopupOpenCount;
    int m_SettingsPopupOpenCount;
    int m_DebugPopupOpenCount;

    public bool BlocksBoard => Data == null || endGame || m_ShowingStory || m_PendingLines.Count > 0 || m_BoosterPopupOpenCount > 0 || m_SettingsPopupOpenCount > 0 || m_DebugPopupOpenCount > 0 || m_SpecialPlaying;
    public Canvas BattleCanvas => GetBattleCanvas();

    public void PushBoosterPopupBlock()
    {
        m_BoosterPopupOpenCount++;
    }

    public void PopBoosterPopupBlock()
    {
        m_BoosterPopupOpenCount = Mathf.Max(0, m_BoosterPopupOpenCount - 1);
    }

    public void PushSettingsPopupBlock()
    {
        m_SettingsPopupOpenCount++;
    }

    public void PopSettingsPopupBlock()
    {
        m_SettingsPopupOpenCount = Mathf.Max(0, m_SettingsPopupOpenCount - 1);
    }

    public void PushDebugPopupBlock()
    {
        m_DebugPopupOpenCount++;
    }

    public void PopDebugPopupBlock()
    {
        m_DebugPopupOpenCount = Mathf.Max(0, m_DebugPopupOpenCount - 1);
    }

    public bool CanDebugForceResult => Data != null && !endGame;

    /// <summary>
    /// Debug only: ends the battle immediately as a win or a loss, following the same
    /// path as a killing blow so rewards, level advance and result popups behave normally.
    /// </summary>
    public bool DebugForceResult(bool win)
    {
        if (!CanDebugForceResult)
            return false;

        CharacterOnGame target = win ? Enemy : Player;
        int maxHp = win ? m_EnemyMaxHp : m_PlayerMaxHp;
        if (win) m_EnemyHp = 0f;
        else m_PlayerHp = 0f;

        if (target != null)
        {
            if (target.m_Health != null)
            {
                target.m_Health.DOKill();
                target.m_Health.fillAmount = 0f;
            }
            target.UpdateHealthText(0f, maxHp);
        }

        endGame = true;
        m_Result = win ? resultType.win : resultType.lose;
        if (win)
        {
            User.ClearPendingBattleHeartAndSave();
            if (!m_IsFreeBattle)
                SOManager.instance?.AdvanceAfterWin(Data);
            QueueConversations(ConversationTrigger.Victory);
        }
        QueueConversations(ConversationTrigger.End);
        return true;
    }

    public void OnClickSettings()
    {
        if (m_IsFtueBattle || Data == null || endGame || m_ShowingStory || m_SettingsPopupOpenCount > 0)
            return;

        if (SOManager.instance != null)
            SOManager.instance.PlayAudio("Click2");

        PushSettingsPopupBlock();
        SettingsPopupController.OpenForGame(
            onExitGame: HandleExitGameFromSettings,
            onClosed: PopSettingsPopupBlock,
            callerCanvas: GetBattleCanvas());
    }

    GameObject ResolveSettingsButton()
    {
        if (m_settingsButton != null)
            return m_settingsButton;

        Canvas battleCanvas = GetBattleCanvas();
        if (battleCanvas != null)
            m_settingsButton = FindChildRecursive(battleCanvas.transform, SettingsButtonName);

        if (m_settingsButton == null)
            m_settingsButton = FindChildRecursive(transform, SettingsButtonName);

        if (m_settingsButton == null && gameObject.scene.IsValid())
        {
            GameObject[] roots = gameObject.scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length && m_settingsButton == null; i++)
            {
                if (roots[i].name == SettingsButtonName)
                    m_settingsButton = roots[i];
                else
                    m_settingsButton = FindChildRecursive(roots[i].transform, SettingsButtonName);
            }
        }

        return m_settingsButton;
    }

    static GameObject FindChildRecursive(Transform parent, string childName)
    {
        if (parent == null) return null;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == childName) return child.gameObject;
            GameObject found = FindChildRecursive(child, childName);
            if (found != null) return found;
        }
        return null;
    }

    void RefreshSettingsButtonVisibility()
    {
        GameObject settingsBtn = ResolveSettingsButton();
        if (settingsBtn != null)
        {
            settingsBtn.SetActive(!m_IsFtueBattle);
        }
    }

    private void HandleExitGameFromSettings()
    {
        if (endGame)
            return;

        endGame = true;
        m_ResultShown = true;
        canClick = false;
        moving = false;

        if (m_IsHeartFreeBattle)
            User.ClearPendingBattleHeartAndSave();
        else
            User.CommitPendingBattleHeartAndSave(1);

        GetGameHeartDisplay()?.RefreshFromUserData();
        SOManager.LoadHome();
    }

    IEnumerator Start()
    {
        // SS supplies the level in its load callback. Also support opening Game directly.
        yield return null;
        if (Data == null && SOManager.instance != null)
            Setup(SOManager.instance.CurrentLevelData, openingPlayed: false, playerLoadout: SOManager.instance.BuildPlayerBattleLoadout());
    }

    /// <summary>Starts a free battle (ĐẤU TỰ DO) built by <see cref="NTGH.FreeBattle.FreeBattleSetup"/>.</summary>
    public void SetupFreeBattle(LevelData level, BattleLoadout playerLoadout)
    {
        if (Data != null) return;
        m_IsFreeBattle = true;
        Setup(level, openingPlayed: true, playerLoadout: playerLoadout);
    }

    public void Setup(LevelData level, bool openingPlayed = false, BattleLoadout playerLoadout = null)
    {
        if (Data != null) return;
        if (level == null || !level.HasCombatants)
        {
            Debug.LogError("Cannot start battle without a level and valid combatants.", this);
            return;
        }
        Data = level;
        m_BattleLevelNumber = SOManager.instance != null ? SOManager.instance.CurrentLevelNumber : 1;
        User.EnsureLoaded();
        // Captured at start: winning Level 1 sets the FTUE flag mid-battle.
        m_IsFtueBattle = !m_IsFreeBattle && User.data != null && !User.data.HasCompletedLevel1();
        m_IsHeartFreeBattle = !m_IsFreeBattle && SOManager.IsHeartFreeLevel(m_BattleLevelNumber);
        RefreshSettingsButtonVisibility();
        AdsController.EnsureInstance().ShowBanner();
        if (!m_IsHeartFreeBattle)
            User.BeginBattleHeartReservationAndSave();
        m_PlayerLoadout = playerLoadout ?? (SOManager.instance != null ? SOManager.instance.BuildPlayerBattleLoadout() : new BattleLoadout());
        m_EnemyLoadout = SOManager.instance != null ? SOManager.instance.BuildEnemyBattleLoadout(Data) : new BattleLoadout();

        m_PlayerMaxHp = Mathf.Max(1, Data.defaultPlayer.Character.health + m_PlayerLoadout.OutfitBonusHealth);
        m_EnemyMaxHp = Mathf.Max(1, Data.enemy.Character.health + m_EnemyLoadout.OutfitBonusHealth);
        m_PlayerHp = m_PlayerMaxHp;
        m_EnemyHp = m_EnemyMaxHp;
        m_PlayerMana = 0f;
        m_EnemyMana = 0f;
        m_SpecialPlaying = false;
        Player?.UpdateMana(0f, BattleBalance.MaxMana, false);
        Enemy?.UpdateMana(0f, BattleBalance.MaxMana, false);
        m_PlayerPower = m_PlayerLoadout.GetPower(Data.defaultPlayer.Character);
        m_PlayerDefense = m_PlayerLoadout.GetDefense(Data.defaultPlayer.Character);
        m_EnemyPower = m_EnemyLoadout.GetPower(Data.enemy.Character);
        m_EnemyDefense = m_EnemyLoadout.GetDefense(Data.enemy.Character);
        m_EnemyAttackProgress = Data.enemyAttackOnStart ? 0f : 1f;
        ResetHealTimers(m_PlayerLoadout, m_PlayerHealTimers);
        ResetHealTimers(m_EnemyLoadout, m_EnemyHealTimers);
        canClick = true;
        moving = false;

        RefreshStageTitle();
        SetupCharacter();
        SetupWeapon();
        SetupWeaponSlots();
        SetupBattleStage();
        if (m_effAttack != null)
        {
            ObjectPoolManager.Instance.Prewarm(m_effAttack, 8);
        }
        if (m_effShield != null)
        {
            ObjectPoolManager.Instance.Prewarm(m_effShield, 4);
        }
        if (!openingPlayed) QueueConversations(ConversationTrigger.Start);
        QueueNewEnemyCardReveal();
        StartCoroutine(PrepareBoard());
    }

    /// <summary>
    /// First meeting with an enemy support card (LevelData.enemyTeammates) at battle start: the player receives it with
    /// the new card reveal. A reward-only story line does it, so StoryController grants the card and its companions.
    /// Free battles never grant cards.
    /// </summary>
    void QueueNewEnemyCardReveal()
    {
        if (m_IsFreeBattle || Data == null || Data.enemyTeammates == null) return;
        User.EnsureLoaded();
        if (User.data == null) return;

        var newCards = new List<CharacterData>();
        for (int i = 0; i < Data.enemyTeammates.Count; i++)
        {
            var card = Data.enemyTeammates[i];
            // Shop cards are never given by the story (LevelData.OnValidate warns when one is placed here).
            if (card == null || !card.IsTeammateCard || card.IsShopCard || newCards.Contains(card)) continue;
            if (User.data.IsTeammateUnlocked(card.Id)) continue;
            newCards.Add(card);
        }
        if (newCards.Count == 0) return;

        m_PendingLines.Add(new ConversationData { rewardTeammateCards = newCards });
    }

    IEnumerator PrepareBoard()
    {
        yield return new WaitForSeconds(.5f);
        var grid = FindObjectOfType<GridLayoutGroup>();
        if (grid != null) grid.enabled = false;
        checkAll();
    }

    void QueueConversations(ConversationTrigger moment, float previous = 0, float current = 0)
    {
        if (Data == null || Data.conversations == null) return;

        User.EnsureLoaded();
        for (int i = 0; i < Data.conversations.Count; i++)
        {
            var group = Data.conversations[i];
            if (group == null || !group.Matches(moment, previous, current)) continue;

            string convKey = Data.GetConversationKey(i);
            if (User.data != null && User.data.IsConversationWatched(convKey)) continue;

            if (!m_Played.Add(group)) continue;

            int addedCount = 0;
            if (group.lines != null)
            {
                for (int j = 0; j < group.lines.Count; j++)
                {
                    var line = group.lines[j];
                    if (line != null)
                    {
                        m_PendingLines.Add(line);
                        addedCount++;
                    }
                }
            }

            if (addedCount > 0 && !string.IsNullOrEmpty(convKey))
            {
                m_PendingConversationKeys.Add(convKey);
            }
        }
    }

    void FitEnemyPanelToSafeArea()
    {
        if (m_EnemyPanelParent == null || Screen.height <= 0) return;

        float topInset = (Screen.height - Screen.safeArea.yMax) / Screen.height * m_EnemyPanelParent.rect.height;
        float topMargin = Mathf.Max(m_EnemyTopMargin, topInset + 16f);
        Vector2 position = m_EnemyPanel.anchoredPosition;
        if (Mathf.Approximately(position.y, -topMargin)) return;

        position.y = -topMargin;
        m_EnemyPanel.anchoredPosition = position;
    }

    void LateUpdate()
    {
        FitEnemyPanelToSafeArea();
        if (m_ShowingStory) return;
        if (m_PendingLines.Count > 0)
        {
            var lines = m_PendingLines.ToArray();
            var conversationKeys = m_PendingConversationKeys.ToArray();
            m_PendingLines.Clear();
            m_PendingConversationKeys.Clear();
            m_ShowingStory = true;
            StoryController.Show(lines, () =>
            {
                User.EnsureLoaded();
                if (User.data != null && User.data.MarkConversationsWatched(conversationKeys))
                {
                    User.Save();
                }
                m_ShowingStory = false;
            }, showBattleShield: true);
        }
        else if (endGame && !m_ResultShown)
        {
            m_ResultShown = true;
            ShowBattleResultPopup();
        }
    }

    Canvas GetBattleCanvas()
    {
        return GetComponentInChildren<Canvas>();
    }

    void ShowBattleResultPopup()
    {
        Canvas battleCanvas = GetBattleCanvas();

        if (m_Result == resultType.win)
        {
            int winReward = NTGH.Economy.CurrencyConfig.GetRuleGold(
                NTGH.Economy.CurrencyConfig.RuleIds.BattleWinBase,
                m_winRewardGold);
            // Interstitials are paced: one every 2-3 eligible wins (see UserData_Ads).
            User.EnsureLoaded();
            PopupProgress freeBattleProgress = m_IsFreeBattle
                ? NTGH.FreeBattle.FreeBattleLevel.ToProgress(NTGH.FreeBattle.FreeBattleLevel.AddBattleExp(true))
                : null;
            bool shouldShowInterstitial = User.data != null && User.data.RegisterWinForInterstitial(m_BattleLevelNumber);
            User.Save();
            // Every win continues to the next level (pending story video first, Coming Soon after the last level).
            // A free battle has no next level: its main button is ĐẤU LẠI, with ĐỔI ĐỘI HÌNH / VỀ HOME below.
            Action onContinueAfterWin = m_IsFreeBattle
                ? (Action)(() => NTGH.FreeBattle.FreeBattleSession.Retry(battleCanvas))
                : () => SOManager.instance?.ContinueAfterWin(battleCanvas);
            GameWinPopupController.Open(
                winReward,
                onNext: () =>
                {
                    var ads = AdsController.EnsureInstance();
                    if (shouldShowInterstitial && ads.IsInterstitialReady())
                    {
                        User.EnsureLoaded();
                        User.data?.MarkInterstitialShown();
                        User.Save();
                        ads.ShowInterstitial(onContinueAfterWin);
                    }
                    else if (shouldShowInterstitial)
                    {
                        // Not loaded yet: this triggers a reload and continues at once; the ad stays due for the next win.
                        ads.ShowInterstitial(onContinueAfterWin);
                    }
                    else
                    {
                        onContinueAfterWin.Invoke();
                    }
                },
                callerCanvas: battleCanvas,
                nextLabel: m_IsFreeBattle ? UITexts.Rematch.Get() : null,
                extraActions: m_IsFreeBattle ? BuildFreeBattleResultActions(includeHome: true) : null,
                progress: freeBattleProgress);

            if (Data != null && Data.itemReward != null &&
                AdsController.instance != null && AdsController.instance.checkReward())
            {
                StartCoroutine(coPopupReward());
            }
            return;
        }

        User.EnsureLoaded();
        int configuredPenalty = NTGH.Economy.CurrencyConfig.GetRuleGold(
            NTGH.Economy.CurrencyConfig.RuleIds.BattleLosePenalty,
            m_loseGoldPenalty);
        int reviveCost = NTGH.Economy.CurrencyConfig.GetRuleGold(
            NTGH.Economy.CurrencyConfig.RuleIds.BattleReviveCost,
            m_reviveGoldCost);
        int actualPenalty = User.data != null
            ? Mathf.Min(User.data.gold, Mathf.Max(0, configuredPenalty))
            : 0;

        LoseWarningPopupController.Open(
            actualPenalty,
            reviveCost,
            onRevive: HandleReviveFromWarning,
            onCloseToLose: () => HandleConfirmDefeat(actualPenalty),
            callerCanvas: battleCanvas);
    }

    void HandleReviveFromWarning(bool viaAd)
    {
        m_PlayerHp = Mathf.Clamp(m_PlayerMaxHp * m_reviveHealthPercent, 1f, m_PlayerMaxHp);
        if (Player != null)
        {
            if (Player.m_Health != null)
            {
                Player.m_Health.DOKill();
                Player.m_Health.fillAmount = m_PlayerHp / m_PlayerMaxHp;
            }
            Player.UpdateHealthText(m_PlayerHp, m_PlayerMaxHp);
        }

        m_EnemyAttackProgress = 1f;
        Enemy?.UpdateAttackTimer(m_EnemyAttackProgress);

        endGame = false;
        m_ResultShown = false;
        canClick = true;
        moving = false;
    }

    void HandleConfirmDefeat(int goldPenalty)
    {
        int deducted = 0;
        User.EnsureLoaded();
        PopupProgress freeBattleProgress = m_IsFreeBattle
            ? NTGH.FreeBattle.FreeBattleLevel.ToProgress(NTGH.FreeBattle.FreeBattleLevel.AddBattleExp(false))
            : null;
        if (User.data != null)
        {
            if (goldPenalty > 0)
            {
                deducted = Mathf.Min(User.data.gold, goldPenalty);
                if (deducted > 0)
                {
                    User.data.TrySpendGold(deducted);
                }
            }

            if (m_IsHeartFreeBattle)
                User.data.ClearPendingBattleHeart();
            else
                User.data.CommitPendingBattleHeartAndConsume(1);
            User.Save();
        }

        Canvas battleCanvas = GetBattleCanvas();
        bool allowHome = !m_IsFtueBattle;
        if (m_IsFreeBattle)
        {
            // The close button already goes Home, so only ĐỔI ĐỘI HÌNH is added under ĐẤU LẠI.
            GameLosePopupController.Open(
                deducted,
                onRetry: () => NTGH.FreeBattle.FreeBattleSession.Retry(battleCanvas),
                onHome: NTGH.FreeBattle.FreeBattleSession.GoHome,
                callerCanvas: battleCanvas,
                allowHome: true,
                extraActions: BuildFreeBattleResultActions(includeHome: false),
                progress: freeBattleProgress);
            return;
        }

        GameLosePopupController.Open(
            deducted,
            onRetry: () => SOManager.instance?.PlayCurrentLevel(battleCanvas),
            onHome: SOManager.LoadHome,
            callerCanvas: battleCanvas,
            allowHome: allowHome);
    }

    /// <summary>Second-row buttons of the free battle result popups.</summary>
    static List<PopupExtraAction> BuildFreeBattleResultActions(bool includeHome)
    {
        var actions = new List<PopupExtraAction>
        {
            new PopupExtraAction(UITexts.ChangeSquad.Get(), NeonButtonPreset.BuyAmber, NTGH.FreeBattle.FreeBattleSession.ReturnToSetup),
        };
        if (includeHome)
            actions.Add(new PopupExtraAction(UITexts.BackHome.Get(), NeonButtonPreset.NeutralSlate, NTGH.FreeBattle.FreeBattleSession.GoHome));
        return actions;
    }

    void OnDestroy()
    {
        Localizes.OnLanguageChanged -= OnLanguageChanged;
        AdsController.instance?.HideBanner();
        RestoreBattleHudImmediate();
        Player?.KillTweens();
        Enemy?.KillTweens();
        if (ObjectPoolManager.HasInstance)
        {
            if (m_effAttack != null)
            {
                ObjectPoolManager.Instance.ClearPool(m_effAttack.gameObject);
            }
            if (m_effShield != null)
            {
                ObjectPoolManager.Instance.ClearPool(m_effShield.gameObject);
            }
        }
    }

    public HeartDisplayView GetGameHeartDisplay()
    {
        if (m_heartDisplay == null)
        {
            m_heartDisplay = GetComponentInChildren<HeartDisplayView>(true);
        }
        return m_heartDisplay;
    }

    public CurrencyDisplayView GetGameCurrencyDisplay()
    {
        if (m_currencyDisplay == null)
        {
            m_currencyDisplay = GetComponentInChildren<CurrencyDisplayView>(true);
        }
        return m_currencyDisplay;
    }

    public void PushHeartDisplayOverShield()
    {
        PushBattleHudOverShield();
    }

    public void PopHeartDisplayOverShield()
    {
        PopBattleHudOverShield();
    }

    public void PushBattleHudOverShield()
    {
        HeartDisplayView heart = GetGameHeartDisplay();
        CurrencyDisplayView currency = GetGameCurrencyDisplay();
        if (heart == null && currency == null)
            return;

        Core.Init();
        RectTransform topContainer = Core.Top;
        if (topContainer == null)
            return;

        m_battleHudElevateRefCount++;
        if (!m_battleHudIsElevated)
        {
            if (currency != null)
                m_currencyHudSlot.Elevate(currency.transform as RectTransform, topContainer);

            if (heart != null)
                m_heartHudSlot.Elevate(heart.transform as RectTransform, topContainer);

            m_battleHudIsElevated = true;
        }

        if (currency != null)
            currency.RefreshFromUserData();

        if (heart != null)
            heart.RefreshFromUserData();
    }

    public void PopBattleHudOverShield()
    {
        if (m_battleHudElevateRefCount > 0)
            m_battleHudElevateRefCount--;

        if (m_battleHudElevateRefCount == 0 && m_battleHudIsElevated)
        {
            RestoreBattleHudImmediate();
        }
    }

    void RestoreBattleHudImmediate()
    {
        if (!m_battleHudIsElevated)
            return;

        m_battleHudIsElevated = false;
        m_battleHudElevateRefCount = 0;

        m_currencyHudSlot.Restore();
        m_heartHudSlot.Restore();
    }

    void SetupWeapon()
    {
        weapon = SOManager.instance.GetWeapon();
        if(weapon != null && m_WeaponImage != null)
        {
            m_WeaponImage.sprite = weapon.ItemReward.Sprite;
        }
    }

    void SetupBattleStage()
    {
        if (m_battleStage == null || Data == null) return;
        m_battleStage.Begin(Data, Data.defaultPlayer, Data.enemy,
            Player != null && Player.m_imgAvatar != null ? Player.m_imgAvatar.sprite : null,
            Enemy != null && Enemy.m_imgAvatar != null ? Enemy.m_imgAvatar.sprite : null);
    }

    void SetupWeaponSlots()
    {
        SetupWeaponSlot(m_playerWeaponSlot, m_PlayerLoadout);
        SetupWeaponSlot(m_enemyWeaponSlot, m_EnemyLoadout);
    }

    static void SetupWeaponSlot(WeaponSlotView slot, BattleLoadout loadout)
    {
        if (slot == null) return;
        if (loadout == null || loadout.WeaponSwordCount <= 0 || loadout.WeaponCooldownSeconds <= 0f)
        {
            slot.SetEmpty();
            return;
        }
        slot.Setup(loadout.WeaponIcon, loadout.WeaponCooldownSeconds);
    }

    void TickWeaponSlots()
    {
        TickWeaponSlot(m_playerWeaponSlot, m_PlayerLoadout, true);
        TickWeaponSlot(m_enemyWeaponSlot, m_EnemyLoadout, false);
    }

    void TickWeaponSlot(WeaponSlotView slot, BattleLoadout loadout, bool isPlayer)
    {
        if (slot == null || !slot.HasWeapon || loadout == null) return;
        slot.Tick(Time.deltaTime);
        if (!slot.IsReady) return;
        slot.ResetCharge();
        slot.PlayFire();
        LaunchWeaponVolley(slot, isPlayer, loadout);
    }

    /// <summary>
    /// Weapon slot volley: the match-3 attack effect with the sword replaced by the equipped weapon's image, flying
    /// from the slot to the opponent. Each one deals its own (defended) damage.
    /// </summary>
    void LaunchWeaponVolley(WeaponSlotView slot, bool isPlayer, BattleLoadout loadout)
    {
        int count = loadout.WeaponSwordCount;
        if (endGame || Data == null || count <= 0) return;
        CharacterOnGame target = isPlayer ? Enemy : Player;
        int power = isPlayer ? m_PlayerPower : m_EnemyPower;
        int defense = isPlayer ? m_EnemyDefense : m_PlayerDefense;
        int damage = BattleBalance.ApplyDefense(
            BattleBalance.SpecialSwordDamage(power, loadout.WeaponDamageMultiplier), defense);

        Action onHit = () =>
        {
            if (isPlayer) Attack(Enemy, ref m_EnemyHp, m_EnemyMaxHp, damage, ConversationTrigger.EnemyHealth);
            else Attack(Player, ref m_PlayerHp, m_PlayerMaxHp, damage, ConversationTrigger.PlayerHealth);
            if (m_battleStage != null) m_battleStage.PlayWeaponHit(!isPlayer);
        };

        float effectZ = m_effAttack != null ? m_effAttack.transform.position.z : 0f;
        Vector3 center = GetRectWorldPosition(slot.transform as RectTransform, effectZ);
        // The slot sits at the screen edge: line the weapons up toward the middle so none starts off-screen.
        float inward = isPlayer ? 1f : -1f;
        for (int i = 0; i < count; i++)
        {
            Vector3 start = center + new Vector3(inward * (1f + i * 0.5f * m_specialSwordSpread), 0f, 0f);
            LaunchAttackEffect(start, target, damage, onHit, i * m_specialSwordStagger,
                loadout.WeaponIcon, loadout.WeaponTipAngle);
        }
    }

    private void Update()
    {
        if (Data == null || endGame) return;

        if (m_HasClicked && !BlocksBoard)
            m_SecondsSinceFirstClick += Time.deltaTime;
        else if (!m_HasClicked && !BlocksBoard)
            m_HasClicked = Input.GetMouseButtonDown(0);

        if (m_HasClicked)
            QueueConversations(ConversationTrigger.TimeAfterFirstClick, current: m_SecondsSinceFirstClick);

        if (!BlocksBoard)
        {
            TryStartSpecialMove();
        }

        if (!BlocksBoard)
        {
            EnemyAttack();
            TickHealOverTime();
            if (!BlocksBoard && !endGame) TickWeaponSlots();
        }
    }

    [SerializeField] WeaponScripts enemyWeapon;

    void EnemyAttack()
    {
        if (m_EnemyAttackProgress > 0f)
        {
            m_EnemyAttackProgress = Mathf.Max(0f, m_EnemyAttackProgress - Time.deltaTime / Data.EnemyAttackInterval);
        }
        else
        {
            int mainDamage = BattleBalance.ApplyDefense(m_EnemyPower, m_PlayerDefense);
            m_EnemyAttackProgress = 1f;

            float effectZ = m_effAttack != null ? m_effAttack.transform.position.z : 0f;
            Vector3 enemyStartWorld = GetAvatarWorldPosition(Enemy, effectZ);
            LaunchAttackEffect(enemyStartWorld, Player, mainDamage, () =>
            {
                Attack(Player, ref m_PlayerHp, m_PlayerMaxHp,
                    mainDamage, ConversationTrigger.PlayerHealth);
                if (m_battleStage != null) m_battleStage.PlayAttack(false);
                NormalAttackImpact?.Invoke(false);
            });

            LaunchAttackCards(Enemy, Player);
            HealOnMatch(m_EnemyLoadout, Enemy, ref m_EnemyHp, m_EnemyMaxHp);
            GainMana(false, ManaGain(m_EnemyLoadout, BattleBalance.ManaPerEnemyAttack));
        }

        Enemy?.UpdateAttackTimer(m_EnemyAttackProgress);
    }

    #region oldCode
    void Setup()
    {
        for (int j = 0; j < 8; j++)
        {
            List<GameItem> lstGameItemHorizontal = new List<GameItem>();
            for (int i = 0; i < 8; i++)
            {
                GameItem item = Instantiate(gameItemBase, m_content);
                item.Setup(j + 1, i + 1, i, i + " " + j, speedMove);
                lstGameItem.Add(item);
                lstGameItemHorizontal.Add(item);
            }
            allListItemHorizontal.Add(lstGameItemHorizontal);
        }
        for (int j = 0; j < 8; j++)
        {
            List<GameItem> lstGameItemVertical = new List<GameItem>();
            for (int i = j; i <= j + 56; i += 8)
            {
                GameItem item = lstGameItem[i];
                lstGameItemVertical.Add(item);
                item.SetLst(lstGameItemVertical);
            }
            allListItemVertical.Add(lstGameItemVertical);
        }
    }

    void SetupCharacter()
    {
        Player.Setup(Data.defaultPlayer.Character);
        Enemy.Setup(Data.enemy.Character);
        Player.SetTitleSource(Data.defaultPlayer);
        Enemy.SetTitleSource(Data.enemy);

        Player.ApplyLoadout(m_PlayerLoadout);
        Enemy.ApplyLoadout(m_EnemyLoadout);

        Player.UpdateHealthText(m_PlayerHp, m_PlayerMaxHp);
        Enemy.UpdateHealthText(m_EnemyHp, m_EnemyMaxHp);
        Enemy.UpdateAttackTimer(m_EnemyAttackProgress);
    }

    public List<GameItem> lstOK = new List<GameItem>();


    public void checkAll()
    {
        lstOK.Clear();
        lstMove.Clear();
        checkHorizontal();
        checkVertical();
        Setcomplete();
    }
    public void checkHorizontal()
    {
        List<GameItem> lst = new List<GameItem>(checkList(allListItemHorizontal));
        Debug.Log("Horizontal.count: " + lst.Count);
        foreach (GameItem item in lst)
        {
            if (!lstOK.Contains(item))
            {
                lstOK.Add(item);
            }
        }

    }

    public void checkVertical()
    {
        List<GameItem> lst = new List<GameItem>(checkList(allListItemVertical));
        Debug.Log("Vertical.count: " + lst.Count);
        foreach (GameItem item in lst)
        {
            if (!lstOK.Contains(item))
            {
                lstOK.Add(item);
            }
        }
    }

    public List<GameItem> checkList(List<List<GameItem>> LstlstgameItem)
    {
        List<GameItem> lstReturn = new List<GameItem>();

        foreach (List<GameItem> lstGameItem in LstlstgameItem)
        {
            List<GameItem> _lst = new List<GameItem>();
            for (int i = 0; i < lstGameItem.Count - 2; i++)
            {
                GameItem gameItem = lstGameItem[i];
                GameItem gameItem2 = lstGameItem[i + 1];
                GameItem gameItem3 = lstGameItem[i + 2];
                if (gameItem.Item.item == gameItem2.Item.item && gameItem2.Item.item == gameItem3.Item.item)
                {
                    if (!_lst.Contains(gameItem))
                    {
                        _lst.Add(gameItem);
                    }
                    if (!_lst.Contains(gameItem2))
                    {
                        _lst.Add(gameItem2);
                    }
                    if (!_lst.Contains(gameItem3))
                    {
                        _lst.Add(gameItem3);
                    }
                }
            }
            if (_lst.Count >= 3)
            {
                foreach (GameItem item in _lst)
                {
                    if (!lstReturn.Contains(item))
                    {
                        lstReturn.Add(item);
                    }
                    else
                        Debug.LogError("lstreturn.contains item");
                }
            }
        }

        return lstReturn;
    }

    public List<GameItem> lstMove = new List<GameItem>();
    public void Setcomplete()
    {
        if (lstOK.Count >= 3)
        {
            canClick = false; Debug.Log("canClick false: " + canClick);
            foreach (GameItem item in lstOK)
            {
                item.OnComplete();
            }
            foreach (GameItem item in lstOK)
            {
                item.checkFront();
            }
            foreach (GameItem item in lstMove)
            {
                item.MoveDown();
            }
            foreach (GameItem item in lstOK)
            {
                item.MoveUp();
            }
            //StartCoroutine(coMoveDown());            
        }
        else
        {
            canClick = true; Debug.Log("canClick true: " + canClick);
        }

        //lstMove.Clear();
        //lstOK.Clear();
    }
    IEnumerator coMoveDown()
    {
        yield return new WaitForSeconds(.25f);
        foreach (GameItem item in lstMove)
        {
            item.MoveDown();
        }
        StartCoroutine(coMoveUp());
    }

    IEnumerator coMoveUp()
    {
        yield return new WaitForSeconds(.25f);
        foreach (GameItem item in lstOK)
        {
            item.MoveUp();
        }
    }


    public void switchItem(GameItem item1, GameItem item2)
    {
        if (checkSwitch(item1, item2))
        {
            canClick = false;
            moving = true;
            Item _item1 = item1.Item;
            _item1.transform.SetParent(item2.posItem);
            _item1.transform.DOMove(item2.transform.position, .5f);
            Item _item2 = item2.Item;
            _item2.transform.SetParent(item1.posItem);
            _item2.transform.DOMove(item1.transform.position, .5f).OnComplete(() =>
            {
                moving = false;

                lstOK.Clear();
                checkHorizontal();
                checkVertical();

                Debug.Log("lstOK: " + lstOK.Count);
                if (lstOK.Count < 3)
                {
                    moving = true;
                    _item1.transform.SetParent(item1.posItem);
                    _item1.transform.DOMove(item1.transform.position, speedMove);
                    _item2.transform.SetParent(item2.posItem);
                    _item2.transform.DOMove(item2.transform.position, speedMove).OnComplete(() =>
                    {
                        canClick = true;
                        moving = false;
                        lstOK.Clear();
                        lstMove.Clear();
                    });

                }
                else
                {
                    moving = false;
                    Setcomplete();
                }

                CurrentItem1 = CurrentItem2 = null;
            }
            );
        }
        else
        {
            canClick = true;
        }
    }

    public int rowCheckFalling = 64;




    public bool checkSwitch(GameItem item1, GameItem item2)
    {
        if (item1.gameItemData.x == item2.gameItemData.x)
        {
            return true;
        }
        if (item1.gameItemData.y == item2.gameItemData.y)
        {
            return true;
        }
        return false;
    }

    public List<GameItem> lstCompleteAll = new List<GameItem>();
    int j = 0;

    #endregion
    [SerializeField] string _attackAudio;

    void Attack(CharacterOnGame target, ref float hp, int maxHp, int damage,
        ConversationTrigger trigger)
    {
        if (endGame) return;
        SoundManager.instance.PlaySfx(_attackAudio);
        bool hasSupport = HasSupportCard(target);
        target?.PlayHitFeedback(shielded: hasSupport);
        if (hasSupport)
        {
            target?.PlaySupportCardsGlow();
            PlayShieldEffect(target);
        }
        float previous = hp;
        float minimumHp = target == Enemy ? maxHp * Data.finalStandEnemyHealth : 0f;
        hp = Mathf.Clamp(hp - damage, minimumHp, maxHp);
        target.m_Health.DOKill();
        target.m_Health.DOFillAmount(hp / maxHp, 1f);
        target.UpdateHealthText(hp, maxHp);
        QueueConversations(trigger, previous / maxHp, hp / maxHp);
        if (target == Enemy && minimumHp > 0f && hp <= minimumHp && !m_FinalStand)
        {
            m_FinalStand = true;
            m_EnemyAttackProgress = .25f;
            Enemy?.UpdateAttackTimer(m_EnemyAttackProgress);
        }
        bool survivedFinalHit = m_FinalStand && target == Player && hp > 0;
        if (hp > 0 && !survivedFinalHit) return;

        endGame = true;
        m_Result = target == Enemy || survivedFinalHit ? resultType.win : resultType.lose;
        if (m_Result == resultType.win)
        {
            User.ClearPendingBattleHeartAndSave();
            if (!m_IsFreeBattle)
                SOManager.instance.AdvanceAfterWin(Data);
            QueueConversations(ConversationTrigger.Victory);
        }
        QueueConversations(ConversationTrigger.End);
    }


    bool endGame;
    int m_BattleLevelNumber = 1;
    bool m_IsFtueBattle;
    bool m_IsHeartFreeBattle;
    // ĐẤU TỰ DO: a player-built level (NTGH.FreeBattle). Costs a heart, pays the win reward, never advances the story.
    bool m_IsFreeBattle;

    #region PlayerAction
    public void AttackWithMatch(int clearedItems, Vector3 boardPosition)
    {
        if (Data == null || endGame || clearedItems < Constants.MinimumMatches) return;
        PlayerHitEnemy(clearedItems, boardPosition);
        HealOnMatch(m_PlayerLoadout, Player, ref m_PlayerHp, m_PlayerMaxHp);
        GainMana(true, ManaGain(m_PlayerLoadout, BattleBalance.ManaPerMatch));
    }

    #region Mana / special move
    /// <summary>Base mana plus the EffectValue of every ManaBoost card (pulses those card slots).</summary>
    private int ManaGain(BattleLoadout loadout, int baseGain)
    {
        int total = baseGain;
        bool boosted = false;
        var cards = loadout != null ? loadout.Teammates : null;
        if (cards != null)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                var card = cards[i];
                if (card == null || card.CardType != TeammateCardType.ManaBoost) continue;
                total += card.EffectValue;
                boosted = true;
            }
        }
        if (boosted)
        {
            (loadout == m_PlayerLoadout ? Player : Enemy)?.PlayManaCardsPulse();
        }
        return total;
    }

    private void GainMana(bool isPlayer, int amount)
    {
        if (endGame || amount <= 0) return;
        float max = BattleBalance.MaxMana;
        if (isPlayer)
        {
            m_PlayerMana = Mathf.Clamp(m_PlayerMana + amount, 0f, max);
            Player?.UpdateMana(m_PlayerMana, max);
        }
        else
        {
            m_EnemyMana = Mathf.Clamp(m_EnemyMana + amount, 0f, max);
            Enemy?.UpdateMana(m_EnemyMana, max);
        }
    }

    private void TryStartSpecialMove()
    {
        if (endGame || m_SpecialPlaying) return;
        if (m_PlayerMana >= BattleBalance.MaxMana) StartSpecialMove(true);
        else if (m_EnemyMana >= BattleBalance.MaxMana) StartSpecialMove(false);
    }

    private void StartSpecialMove(bool isPlayer)
    {
        m_SpecialPlaying = true;
        if (isPlayer) m_PlayerMana = 0f; else m_EnemyMana = 0f;
        var attacker = isPlayer ? Player : Enemy;
        attacker?.UpdateMana(0f, BattleBalance.MaxMana);

        CharacterData data = isPlayer ? Data.defaultPlayer : Data.enemy;
        Sprite art = data != null ? data.SpecialMoveArt : null;
        if (art == null && attacker != null && attacker.m_imgAvatar != null) art = attacker.m_imgAvatar.sprite;
        int swords = data != null ? data.SpecialSwordCount : BattleBalance.DefaultSpecialSwords;
        float mult = data != null ? data.SpecialDamageMultiplier : BattleBalance.DefaultSpecialDamageMultiplier;

        if (m_specialCutIn != null && m_specialCutIn.gameObject.activeInHierarchy)
        {
            m_specialCutIn.Play(art, !isPlayer,
                onImpact: () => ApplySpecialImpact(isPlayer, swords, mult),
                onFinished: () => m_SpecialPlaying = false);
        }
        else
        {
            ApplySpecialImpact(isPlayer, swords, mult);
            m_SpecialPlaying = false;
        }
    }

    /// <summary>
    /// Special move impact: no flying swords anymore (those belong to the weapon slot). One hit dealing
    /// count x per-sword damage, defense applied per sword.
    /// </summary>
    private void ApplySpecialImpact(bool isPlayer, int count, float multiplier)
    {
        if (endGame || Data == null) return;
        CharacterOnGame target = isPlayer ? Enemy : Player;
        int power = isPlayer ? m_PlayerPower : m_EnemyPower;
        int defense = isPlayer ? m_EnemyDefense : m_PlayerDefense;
        int perSword = BattleBalance.ApplyDefense(BattleBalance.SpecialSwordDamage(power, multiplier), defense);
        int damage = perSword * Mathf.Max(1, count);

        if (isPlayer) Attack(Enemy, ref m_EnemyHp, m_EnemyMaxHp, damage, ConversationTrigger.EnemyHealth);
        else Attack(Player, ref m_PlayerHp, m_PlayerMaxHp, damage, ConversationTrigger.PlayerHealth);

        Image avatar = target != null ? target.m_imgAvatar : null;
        Canvas canvas = avatar != null && avatar.canvas != null ? avatar.canvas.rootCanvas : null;
        if (canvas != null)
        {
            var layer = (RectTransform)canvas.transform;
            Vector3 centerWorld = avatar.rectTransform.TransformPoint(avatar.rectTransform.rect.center);
            ShowMatchDamage(layer, layer.InverseTransformPoint(centerWorld), damage);
        }
        if (m_battleStage != null) m_battleStage.PlaySpecial(isPlayer);
        SpecialImpact?.Invoke(isPlayer);
    }
    #endregion

    #region Heal cards
    /// <summary>
    /// HealOnMatch cards: each one rolls a random heal in [EffectValue, EffectValueMax].
    /// Player: per match. Enemy (never matches): per enemy attack.
    /// </summary>
    private void HealOnMatch(BattleLoadout loadout, CharacterOnGame target, ref float hp, int maxHp)
    {
        if (loadout == null) return;

        int total = 0;
        var cards = loadout.Teammates;
        for (int i = 0; i < cards.Length; i++)
        {
            var card = cards[i];
            if (card == null || card.CardType != TeammateCardType.HealOnMatch) continue;
            total += UnityEngine.Random.Range(card.EffectValue, card.EffectValueMax + 1);
        }

        if (total <= 0) return;
        Heal(target, ref hp, maxHp, total);
        target?.PlayHealCardsPulse(TeammateCardType.HealOnMatch);
    }

    private static void ResetHealTimers(BattleLoadout loadout, float[] timers)
    {
        for (int i = 0; i < timers.Length; i++)
        {
            var card = loadout != null && i < loadout.Teammates.Length ? loadout.Teammates[i] : null;
            timers[i] = card != null && card.CardType == TeammateCardType.HealOverTime ? card.HealIntervalSeconds : 0f;
        }
    }

    /// <summary>HealOverTime cards heal every HealIntervalSeconds of unpaused battle time (both sides).</summary>
    private void TickHealOverTime()
    {
        TickHealOverTime(m_PlayerLoadout, m_PlayerHealTimers, Player, ref m_PlayerHp, m_PlayerMaxHp);
        TickHealOverTime(m_EnemyLoadout, m_EnemyHealTimers, Enemy, ref m_EnemyHp, m_EnemyMaxHp);
    }

    private void TickHealOverTime(BattleLoadout loadout, float[] timers, CharacterOnGame target, ref float hp, int maxHp)
    {
        if (loadout == null || endGame) return;

        int total = 0;
        for (int i = 0; i < timers.Length && i < loadout.Teammates.Length; i++)
        {
            var card = loadout.Teammates[i];
            if (card == null || card.CardType != TeammateCardType.HealOverTime) continue;

            timers[i] -= Time.deltaTime;
            if (timers[i] > 0f) continue;

            timers[i] += card.HealIntervalSeconds;
            total += card.EffectValue;
        }

        if (total <= 0) return;
        Heal(target, ref hp, maxHp, total);
        target?.PlayHealCardsPulse(TeammateCardType.HealOverTime);
    }

    private void Heal(CharacterOnGame target, ref float hp, int maxHp, int amount)
    {
        if (endGame || target == null || amount <= 0 || hp <= 0f || hp >= maxHp) return;

        hp = Mathf.Min(maxHp, hp + amount);
        if (target.m_Health != null)
        {
            target.m_Health.DOKill();
            target.m_Health.DOFillAmount(hp / maxHp, 0.35f);
        }
        target.UpdateHealthText(hp, maxHp);
        ShowHealText(target, amount);
    }

    private void ShowHealText(CharacterOnGame target, int amount)
    {
        Image avatar = target != null ? target.m_imgAvatar : null;
        Canvas canvas = avatar != null && avatar.canvas != null ? avatar.canvas.rootCanvas : null;
        if (canvas == null) return;

        var layer = (RectTransform)canvas.transform;
        Vector3 avatarCenterWorld = avatar.rectTransform.TransformPoint(avatar.rectTransform.rect.center);
        Vector2 local = layer.InverseTransformPoint(avatarCenterWorld);

        var label = new GameObject("HealAmount", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(layer, false);
        label.rectTransform.localPosition = local + new Vector2(-28f, 12f);
        label.rectTransform.sizeDelta = new Vector2(84f, 42f);
        if (target.m_txtHealth != null) label.font = target.m_txtHealth.font;
        label.text = "+" + amount;
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color32(110, 255, 130, 255);
        label.raycastTarget = false;
        DOTween.Sequence().SetLink(label.gameObject)
            .Append(label.rectTransform.DOLocalMoveY(label.rectTransform.localPosition.y + 24f, 0.5f))
            .Insert(0.25f, label.DOFade(0f, 0.25f))
            .OnComplete(() => Destroy(label.gameObject));
    }
    #endregion

    public void AttackFromBooster(int clearedItems, Vector3 boardPosition)
    {
        if (Data == null || endGame || clearedItems <= 0) return;
        PlayerHitEnemy(clearedItems, boardPosition);
    }

    /// <summary>Damage = Công × match multiplier, reduced by the enemy's Thủ (see BattleBalance).</summary>
    private void PlayerHitEnemy(int clearedItems, Vector3 boardPosition)
    {
        int raw = BattleBalance.MatchDamage(m_PlayerPower, clearedItems);
        int damage = BattleBalance.ApplyDefense(raw, m_EnemyDefense);

        LaunchAttackEffect(boardPosition, Enemy, damage, () =>
        {
            Attack(Enemy, ref m_EnemyHp, m_EnemyMaxHp, damage, ConversationTrigger.EnemyHealth);
            if (m_battleStage != null) m_battleStage.PlayAttack(true);
            NormalAttackImpact?.Invoke(true);
        });

        LaunchAttackCards(Player, Enemy);
    }

    private bool HasSupportCard(CharacterOnGame target)
    {
        if (target == null) return false;
        // Only Defender cards show the shield; the Thủ of other cards (CardDefense) reduces damage silently.
        return target.HasEquippedCardType(TeammateCardType.Defender);
    }

    /// <summary>
    /// Attack cards are folded into Công: each one pulses and throws a sword at the target, landing together with
    /// the main hit. Visual only, the damage is dealt by the main hit.
    /// </summary>
    private void LaunchAttackCards(CharacterOnGame attacker, CharacterOnGame target)
    {
        if (attacker == null || attacker.m_teammateSlots == null) return;

        bool canFly = m_effAttack != null && target != null && target.m_imgAvatar != null;
        float effectZ = canFly ? m_effAttack.transform.position.z : 0f;
        Vector3 targetWorld = canFly ? GetAvatarWorldPosition(target, effectZ) : Vector3.zero;
        for (int i = 0; i < attacker.m_teammateSlots.Length; i++)
        {
            var slot = attacker.m_teammateSlots[i];
            if (slot != null && slot.CurrentCard != null && slot.CurrentCard.CardType == TeammateCardType.Attack)
            {
                slot.PlayAttackPulse();
                if (canFly && slot.isActiveAndEnabled)
                {
                    FlySword(GetRectWorldPosition(slot.transform as RectTransform, effectZ), targetWorld, null);
                }
            }
        }
    }

    private void PlayShieldEffect(CharacterOnGame target)
    {
        if (m_effShield == null || target == null || target.m_imgAvatar == null) return;

        float now = Time.time;
        if (target == Player)
        {
            if (now - m_LastPlayerShieldTime < 0.12f) return;
            m_LastPlayerShieldTime = now;
        }
        else
        {
            if (now - m_LastEnemyShieldTime < 0.12f) return;
            m_LastEnemyShieldTime = now;
        }

        float shieldZ = m_effAttack != null ? m_effAttack.transform.position.z : m_effShield.transform.position.z;
        Vector3 avatarWorld = GetAvatarWorldPosition(target, shieldZ);
        ParticleSystem effect = ObjectPoolManager.Instance.Rent(m_effShield, avatarWorld, m_effShield.transform.rotation);
        if (effect == null) return;

        effect.name = "SupportShieldEffect";
        effect.transform.DOKill();
        effect.transform.localScale = Vector3.one * Mathf.Max(0.05f, m_shieldEffectScale);
        effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        int sortingLayerID = 0;
        int sortingOrder = 5;
        if (m_effAttack != null && m_effAttack.TryGetComponent<ParticleSystemRenderer>(out var attackRenderer))
        {
            sortingLayerID = attackRenderer.sortingLayerID;
            sortingOrder = Mathf.Max(5, attackRenderer.sortingOrder + 1);
        }

        foreach (ParticleSystemRenderer psRenderer in effect.GetComponentsInChildren<ParticleSystemRenderer>(true))
        {
            psRenderer.sortingLayerID = sortingLayerID;
            psRenderer.sortingOrder = sortingOrder;
        }

        if (!effect.TryGetComponent<PooledParticleAutoReturn>(out _))
        {
            effect.gameObject.AddComponent<PooledParticleAutoReturn>();
        }
        var rootMain = effect.main;
        rootMain.stopAction = ParticleSystemStopAction.Callback;
        effect.Play(true);
    }

    private Vector3 GetAvatarWorldPosition(CharacterOnGame character, float effectZ)
    {
        Image avatar = character != null ? character.m_imgAvatar : null;
        return avatar != null ? GetRectWorldPosition(avatar.rectTransform, effectZ) : new Vector3(0f, 0f, effectZ);
    }

    private Vector3 GetRectWorldPosition(RectTransform rect, float effectZ)
    {
        if (rect == null) return new Vector3(0f, 0f, effectZ);

        Canvas canvas = rect.GetComponentInParent<Canvas>();
        if (canvas != null) canvas = canvas.rootCanvas;
        Vector3 centerWorld = rect.TransformPoint(rect.rect.center);
        Camera mainCamera = Camera.main;
        Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, centerWorld);
        Vector3 worldPos = mainCamera != null
            ? mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Mathf.Abs(effectZ - mainCamera.transform.position.z)))
            : centerWorld;
        worldPos.z = effectZ;
        return worldPos;
    }

    private void LaunchAttackEffect(Vector3 startPosition, CharacterOnGame target, int damageAmount, Action onHit, float startDelay = 0f,
        Sprite weaponSprite = null, float weaponTipAngle = SwordTipAngle)
    {
        if (startDelay > 0f)
        {
            DOVirtual.DelayedCall(startDelay, () =>
            {
                if (endGame) return;
                LaunchAttackEffect(startPosition, target, damageAmount, onHit, 0f, weaponSprite, weaponTipAngle);
            }).SetLink(gameObject);
            return;
        }
        Image avatar = target != null ? target.m_imgAvatar : null;
        Canvas canvas = avatar != null && avatar.canvas != null ? avatar.canvas.rootCanvas : null;
        RectTransform layer = canvas != null ? (RectTransform)canvas.transform : null;
        Vector3 avatarCenterWorld = avatar != null
            ? avatar.rectTransform.TransformPoint(avatar.rectTransform.rect.center)
            : Vector3.zero;
        Vector2 targetLocal = layer != null ? (Vector2)layer.InverseTransformPoint(avatarCenterWorld) : Vector2.zero;

        if (m_effAttack == null || avatar == null)
        {
            onHit?.Invoke();
            if (layer != null) ShowMatchDamage(layer, targetLocal, damageAmount);
            return;
        }

        float effectZ = m_effAttack.transform.position.z;
        Vector3 startWorld = new Vector3(startPosition.x, startPosition.y, effectZ);
        Vector3 targetWorld = GetAvatarWorldPosition(target, effectZ);

        bool launched = FlySword(startWorld, targetWorld, () =>
        {
            if (endGame) return;
            onHit?.Invoke();
            if (layer != null) ShowMatchDamage(layer, targetLocal, damageAmount);
        }, weaponSprite, weaponTipAngle);
        if (!launched)
        {
            onHit?.Invoke();
            if (layer != null) ShowMatchDamage(layer, targetLocal, damageAmount);
        }
    }

    /// <summary>The BuffAttack_01 sword texture points straight up.</summary>
    private const float SwordTipAngle = 90f;

    /// <summary>
    /// Throws one pooled sword effect from start to target. With <paramref name="weaponSprite"/> the sword layers show
    /// that weapon instead (its tip points at <paramref name="tipAngle"/> degrees in the image).
    /// Returns false when no effect could be spawned.
    /// </summary>
    private bool FlySword(Vector3 startWorld, Vector3 targetWorld, Action onArrive,
        Sprite weaponSprite = null, float tipAngle = SwordTipAngle)
    {
        Vector2 dir = new Vector2(targetWorld.x - startWorld.x, targetWorld.y - startWorld.y);
        // Atan2(x, y) aims an image that points straight up; Billboard startRotation is clockwise in radians.
        float swordRotationRad = dir.sqrMagnitude > 0.0001f ? Mathf.Atan2(dir.x, dir.y) : 0f;
        swordRotationRad += (tipAngle - SwordTipAngle) * Mathf.Deg2Rad;

        ParticleSystem effect = ObjectPoolManager.Instance.Rent(m_effAttack, startWorld, m_effAttack.transform.rotation);
        if (effect == null) return false;

        effect.name = "MatchAttackEffect";
        effect.transform.DOKill();
        effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        foreach (ParticleSystem ps in effect.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = ps.main;
            main.simulationSpace = ps.name == "Star"
                ? ParticleSystemSimulationSpace.World
                : ParticleSystemSimulationSpace.Local;
            if (ps == effect || ps.name == "Sword")
            {
                main.startRotation = swordRotationRad;
                SetSwordSprite(ps, weaponSprite);
            }
        }
        if (!effect.TryGetComponent<PooledParticleAutoReturn>(out _))
        {
            effect.gameObject.AddComponent<PooledParticleAutoReturn>();
        }
        var rootMain = effect.main;
        rootMain.stopAction = ParticleSystemStopAction.Callback;
        effect.Play(true);

        Vector3 approachDir = dir.sqrMagnitude > 0.0001f ? (Vector3)dir.normalized : Vector3.up;
        Vector3 windUpWorld = startWorld - approachDir * 0.9f;
        Vector3 recoilWorld = targetWorld - approachDir * 0.35f;

        DOTween.Sequence().SetLink(effect.gameObject, LinkBehaviour.KillOnDisable)
            .AppendInterval(0.25f)
            .Append(effect.transform.DOMove(windUpWorld, 0.18f).SetEase(Ease.OutCubic))
            .Append(effect.transform.DOMove(targetWorld, 0.28f).SetEase(Ease.InCubic))
            .AppendCallback(() => onArrive?.Invoke())
            .Append(effect.transform.DOMove(recoilWorld, 0.12f).SetEase(Ease.OutBack));
        return true;
    }

    /// <summary>Shows a weapon image on a sword layer, or the material's own sword when null (instances are pooled).</summary>
    private static void SetSwordSprite(ParticleSystem ps, Sprite weaponSprite)
    {
        var sheet = ps.textureSheetAnimation;
        sheet.enabled = weaponSprite != null;
        if (weaponSprite == null) return;
        // Sprite mode also works when the icon is packed in an atlas.
        sheet.mode = ParticleSystemAnimationMode.Sprites;
        if (sheet.spriteCount == 0) sheet.AddSprite(weaponSprite);
        else sheet.SetSprite(0, weaponSprite);
    }

    private void ShowMatchDamage(RectTransform layer, Vector2 target, int amount)
    {
        var label = new GameObject("MatchDamage", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(layer, false);
        label.rectTransform.localPosition = target + new Vector2(28f, 12f);
        label.rectTransform.sizeDelta = new Vector2(84f, 42f);
        if (Enemy.m_txtHealth != null) label.font = Enemy.m_txtHealth.font;
        label.text = "-" + amount;
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color32(255, 210, 100, 255);
        label.raycastTarget = false;
        DOTween.Sequence().SetLink(label.gameObject)
            .Append(label.rectTransform.DOLocalMoveY(label.rectTransform.localPosition.y + 24f, 0.4f))
            .Insert(0.15f, label.DOFade(0f, 0.25f))
            .OnComplete(() => Destroy(label.gameObject));
    }

    IEnumerator coPopupReward()
    {
        yield return new WaitForSeconds(.25f);        
        SS.UI.Core.Load<PopupReward>("PopupReward", LoadSceneMode.Additive, popup => popup.Setup(Data.itemReward.ItemReward));
    }

    #endregion

}


public enum typeShape
{
    HongCon, TuCuu, GiayCo, LongDau, QuatGiay
}
