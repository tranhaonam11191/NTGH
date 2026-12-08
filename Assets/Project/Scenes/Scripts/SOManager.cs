using System.Collections.Generic;
using NTGH.Boosters;
using NTGH.Teammates;
using NTGH.UI;
using UnityEngine;
using UnityEngine.UI;
using SS.UI;

public class SOManager : MonoBehaviour
{
    public static SOManager instance;

    [SerializeField] ArcsData m_ArcsData;
    List<LevelData> m_Levels;
    int m_LevelIndex;
    bool m_Loading;

    public ArcsData ArcsData => m_ArcsData;
    public LevelData CurrentLevelData => m_Levels == null || m_LevelIndex < 0 || m_LevelIndex >= m_Levels.Count ? null : m_Levels[m_LevelIndex];
    public int CurrentLevelIndex => m_LevelIndex;
    public int CurrentLevelNumber => m_LevelIndex + 1;
    public int TotalLevels => m_Levels != null ? m_Levels.Count : 0;

    /// <summary>True once every authored level has been beaten (the save stays at TotalLevels, no wrap-around).</summary>
    public bool IsCampaignCompleted => m_Levels != null && m_Levels.Count > 0 && m_LevelIndex >= m_Levels.Count;

    /// <summary>0-based arc of the current level (the last arc once the campaign is completed); -1 without data.</summary>
    public int CurrentArcIndex
    {
        get
        {
            if (m_ArcsData == null || m_Levels == null || m_Levels.Count == 0) return -1;
            int flat = Mathf.Clamp(m_LevelIndex, 0, m_Levels.Count - 1);
            return m_ArcsData.TryGetArcAndLevelIndex(flat, out int arc, out _, out _) ? arc : -1;
        }
    }

    /// <summary>Hero card of the current arc; null means Đầu Bự.</summary>
    public CharacterData CurrentArcHeroCard
    {
        get
        {
            int arc = CurrentArcIndex;
            return arc >= 0 && arc < m_ArcsData.Arcs.Count && m_ArcsData.Arcs[arc] != null
                ? m_ArcsData.Arcs[arc].heroCard
                : null;
        }
    }

    /// <summary>Level 1 never reserves or consumes hearts.</summary>
    public static bool IsHeartFreeLevel(int levelNumber) => levelNumber == 1;
    public bool CurrentLevelRequiresHeart => !IsHeartFreeLevel(CurrentLevelNumber);

    // Set when a story video is played between two battles; the video then continues to the battle instead of Home.
    bool m_ContinueToBattleAfterVideo;

    [SerializeField] CreateItemReward[] itemRewards;

    [Header("Loadout Catalogs & Teammate Database")]
    [SerializeField] ItemCatalogSO m_weaponCatalog;
    [SerializeField] ItemCatalogSO m_outfitCatalog;
    [SerializeField] TeammateCardDatabaseSO m_teammateDatabase;
    [SerializeField] BoosterDatabaseSO m_boosterDatabase;

    public ItemCatalogSO WeaponCatalog => m_weaponCatalog;
    public ItemCatalogSO OutfitCatalog => m_outfitCatalog;
    public TeammateCardDatabaseSO TeammateDatabase => m_teammateDatabase;
    public BoosterDatabaseSO BoosterDatabase => m_boosterDatabase;

    [SerializeField] AudioSource m_audioSource;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        User.EnsureLoaded();
        if (User.data != null && User.data.EnsureTeammateDefaults(m_teammateDatabase))
        {
            User.Save();
        }
        if (User.data != null && User.data.EnsureCampaignDefaults())
        {
            User.Save();
        }
        MigrateLegacyWeapons();
        m_Levels = m_ArcsData != null ? m_ArcsData.GetOrderedLevels() : new List<LevelData>();
        SyncLevelIndexFromSave();
    }

    /// <summary>Index range is [0, TotalLevels]; TotalLevels means the campaign is completed.</summary>
    void SyncLevelIndexFromSave()
    {
        if (m_Levels == null || m_Levels.Count == 0 || User.data == null) return;
        m_LevelIndex = Mathf.Clamp(User.data.level, 0, m_Levels.Count);
    }

    void MigrateLegacyWeapons()
    {
        if (itemRewards == null || itemRewards.Length == 0) return;

        var ids = new List<string>(itemRewards.Length);
        foreach (CreateItemReward item in itemRewards)
        {
            if (item != null && item.ItemReward != null && !string.IsNullOrEmpty(item.ItemReward.ID))
            {
                ids.Add(item.ItemReward.ID);
            }
        }

        User.MigrateLegacyUnlockedItems(ids);
    }

    public void PlayCurrentLevel(Canvas callerCanvas = null)
    {
        if (m_Loading) return;
        if (IsCampaignCompleted)
        {
            ShowComingSoon(callerCanvas);
            return;
        }

        var level = CurrentLevelData;
        User.RefreshHeartsAndSave();
        if (CurrentLevelRequiresHeart && User.data != null && !User.data.HasHeart())
        {
            BuyHeartPopupController.Open(callerCanvas: callerCanvas);
            return;
        }

        if (level == null || !level.HasCombatants)
        {
            Debug.LogError("Assign a level with two characters and positive HP in ArcsData.", this);
            return;
        }

        m_Loading = true;
        Core.Init();
        User.EnsureLoaded();
        var opening = new List<ConversationData>();
        var openingKeys = new List<string>();
        if (level.conversations != null)
        {
            for (int i = 0; i < level.conversations.Count; i++)
            {
                var group = level.conversations[i];
                if (group == null || group.trigger != ConversationTrigger.Start || group.lines == null)
                {
                    continue;
                }

                string convKey = level.GetConversationKey(i);
                if (User.data != null && User.data.IsConversationWatched(convKey))
                {
                    continue;
                }

                int addedCount = 0;
                for (int j = 0; j < group.lines.Count; j++)
                {
                    var line = group.lines[j];
                    if (line != null)
                    {
                        opening.Add(line);
                        addedCount++;
                    }
                }

                if (addedCount > 0 && !string.IsNullOrEmpty(convKey))
                {
                    openingKeys.Add(convKey);
                }
            }
        }

        if (opening.Count == 0)
        {
            LoadBattle(level);
            return;
        }

        Core.Load<Canvas>("StoryIntro", onSceneLoaded: canvas =>
            StoryController.Show(opening, newlyUnlockedIds =>
            {
                MarkConversationsWatched(openingKeys);
                OnStoryIntroCompleted(level, newlyUnlockedIds, canvas);
            }));
    }

    static void MarkConversationsWatched(IEnumerable<string> conversationKeys)
    {
        if (conversationKeys == null)
        {
            return;
        }

        User.EnsureLoaded();
        if (User.data != null && User.data.MarkConversationsWatched(conversationKeys))
        {
            User.Save();
        }
    }

    void OnStoryIntroCompleted(LevelData level, IReadOnlyList<string> newlyUnlockedIds, Canvas callerCanvas)
    {
        // Cards that cannot join this level (e.g. the character the player controls) are not offered pre-battle.
        newlyUnlockedIds = FilterUsableInLevel(level, newlyUnlockedIds);
        if (newlyUnlockedIds != null && newlyUnlockedIds.Count > 0 && m_teammateDatabase != null
            && TeammateFeatureGate.IsSquadUnlocked && (level == null || !level.overridePlayerTeammates))
        {
            TeammateSquadPopupController.OpenForPreBattle(
                m_teammateDatabase,
                newlyUnlockedIds,
                onConfirmBattle: () => LoadBattle(level),
                level: level,
                callerCanvas: callerCanvas);
            return;
        }

        LoadBattle(level);
    }

    IReadOnlyList<string> FilterUsableInLevel(LevelData level, IReadOnlyList<string> cardIds)
    {
        if (cardIds == null || level == null || m_teammateDatabase == null) return cardIds;

        var result = new List<string>(cardIds.Count);
        for (int i = 0; i < cardIds.Count; i++)
        {
            var card = m_teammateDatabase.GetCardById(cardIds[i]);
            if (card != null && level.IsPlayerTeammateLocked(card)) continue;
            result.Add(cardIds[i]);
        }
        return result;
    }

    void LoadBattle(LevelData level, bool openingPlayed = true)
    {
        var playerLoadout = BuildPlayerBattleLoadout(level);
        Core.Load<GameController>(GameController.SCENE_NAME, onSceneLoaded: game =>
        {
            m_Loading = false;
            game.Setup(level, openingPlayed: openingPlayed, playerLoadout: playerLoadout);
        });
    }

    /// <summary>
    /// FTUE entry: before Level 1 has been cleared, bypass Home and enter Level 1 battle directly,
    /// allowing Level 1's opening Start conversation to play over the battle screen if unwatched.
    /// </summary>
    public void EnterLevel1FTUE()
    {
        if (m_Loading) return;

        User.EnsureLoaded();
        // FTUE only runs while Level 1 is not cleared, so the save already points at index 0.
        m_LevelIndex = 0;

        var level = CurrentLevelData;
        if (level == null || !level.HasCombatants)
        {
            Debug.LogError("Assign a level with two characters and positive HP in ArcsData.", this);
            return;
        }

        m_Loading = true;
        Core.Init();
        LoadBattle(level, openingPlayed: false);
    }

    /// <summary>
    /// Debug helper: jumps directly to the specified 0-based flat level index in ArcsData,
    /// bypassing heart checks and opening story cutscenes.
    /// </summary>
    public bool ForceLoadLevel(int flatIndex)
    {
        if (m_ArcsData != null)
        {
            m_Levels = m_ArcsData.GetOrderedLevels();
        }

        if (m_Levels == null || m_Levels.Count == 0 || flatIndex < 0 || flatIndex >= m_Levels.Count)
        {
            Debug.LogWarning($"[SOManager] ForceLoadLevel failed: invalid flatIndex {flatIndex}.", this);
            return false;
        }

        var level = m_Levels[flatIndex];
        if (level == null || !level.HasCombatants)
        {
            Debug.LogError($"[SOManager] ForceLoadLevel failed: level at index {flatIndex} has no valid combatants.", this);
            return false;
        }

        m_LevelIndex = flatIndex;
        User.EnsureLoaded();
        if (User.data != null)
        {
            User.data.level = m_LevelIndex;
            User.Save();
        }

        m_Loading = true;
        Core.Init();
        LoadBattle(level);
        return true;
    }

    public BattleLoadout BuildPlayerBattleLoadout()
    {
        return BuildPlayerBattleLoadout(CurrentLevelData);
    }

    public BattleLoadout BuildPlayerBattleLoadout(LevelData level)
    {
        User.EnsureLoaded();
        var loadout = BattleLoadout.FromUserData(
            User.data,
            m_weaponCatalog,
            m_outfitCatalog,
            m_teammateDatabase,
            GetWeapon());
        ApplyLevelTeammateRules(level, loadout);
        return loadout;
    }

    /// <summary>
    /// Story levels can force a fixed support list (Lv1-2: none).
    /// Before the squad feature unlocks the player never brings their own teammates.
    /// Each card fights at most once per battle, and never as a support of the character the player controls.
    /// </summary>
    static void ApplyLevelTeammateRules(LevelData level, BattleLoadout loadout)
    {
        if (loadout == null) return;

        bool useFixed = level != null && level.overridePlayerTeammates;
        if (useFixed || !TeammateFeatureGate.IsSquadUnlocked)
        {
            for (int i = 0; i < loadout.Teammates.Length; i++)
            {
                CharacterData card = null;
                if (useFixed && level.fixedPlayerTeammates != null && i < level.fixedPlayerTeammates.Count)
                {
                    card = level.fixedPlayerTeammates[i];
                }
                loadout.Teammates[i] = card;
            }
        }

        loadout.RemoveDuplicateTeammates();
        RemoveLockedTeammates(level, loadout);
    }

    /// <summary>
    /// A character can never fight twice in one level: cards that are the player's own character, on the enemy side
    /// (or absent per story) are dropped from this battle only. The saved squad is left untouched,
    /// so the card returns automatically in later levels. Enemy cards never fight on the player's side.
    /// </summary>
    static void RemoveLockedTeammates(LevelData level, BattleLoadout loadout)
    {
        for (int i = 0; i < loadout.Teammates.Length; i++)
        {
            var card = loadout.Teammates[i];
            if (card != null && (!card.CanJoinSquad || (level != null && level.IsPlayerTeammateLocked(card))))
            {
                loadout.Teammates[i] = null;
            }
        }
    }

    public BattleLoadout BuildEnemyBattleLoadout(CharacterData enemyData)
    {
        return BattleLoadout.FromCharacterData(enemyData, m_weaponCatalog, m_outfitCatalog);
    }

    /// <summary>The enemy's loadout for a level: weapon/outfit from the enemy asset, support cards from LevelData.enemyTeammates.</summary>
    public BattleLoadout BuildEnemyBattleLoadout(LevelData level)
    {
        if (level == null) return new BattleLoadout();
        var loadout = BuildEnemyBattleLoadout(level.enemy);
        loadout.SetTeammates(level.enemyTeammates);
        return loadout;
    }

    public void AdvanceAfterWin(LevelData completed)
    {
        if (completed == null || completed != CurrentLevelData) return;
        User.EnsureLoaded();
        int completedLevelNumber = m_LevelIndex + 1;
        if (completedLevelNumber == 1)
        {
            User.data.ftue_level1_completed = true;
        }
        // No wrap-around: after the last level the index stays at TotalLevels (campaign completed).
        m_LevelIndex = Mathf.Min(m_LevelIndex + 1, m_Levels.Count);
        User.data.level = m_LevelIndex;
        User.data.OnTeammateLevelCompleted(completedLevelNumber);
        User.data.OnHomeFeatureLevelCompleted(completedLevelNumber);
        if (User.data.HasReplayCaughtUp())
        {
            // The replay reached the main run's progress: it becomes the main run.
            User.DiscardMainRunSnapshot();
        }
        User.Save();
    }

    /// <summary>
    /// "Next" on the win popup: play the next level's pending story video first (then the battle),
    /// show Coming Soon after the last level, otherwise go straight to the next battle.
    /// </summary>
    public void ContinueAfterWin(Canvas callerCanvas = null)
    {
        if (m_Loading) return;
        Core.Init();

        if (IsCampaignCompleted)
        {
            ShowComingSoon(callerCanvas);
            return;
        }

        // FTUE on Home (docs/FTUE/FTUE.md): squad after Level 2, house / outfit / weapon after Level 3 / 4 / 5.
        User.EnsureLoaded();
        if (User.data != null &&
            (User.data.HasPendingTeammateOnboarding() || User.data.HasPendingHomeFeatureOnboarding()))
        {
            LoadHome();
            return;
        }

        User.RefreshHeartsAndSave();
        if (CurrentLevelRequiresHeart && User.data != null && !User.data.HasHeart())
        {
            // Home owns the buy-heart flow and keeps a Play button; the battle scene has no UI left after the win popup.
            LoadHome();
            return;
        }

        if (TryPlayPendingStoryVideo(continueToBattle: true))
        {
            return;
        }

        PlayCurrentLevel(callerCanvas);
    }

    /// <summary>Called by StoryVideoController when the video ends.</summary>
    public static void OnStoryVideoFinished()
    {
        if (instance != null && instance.m_ContinueToBattleAfterVideo)
        {
            instance.m_ContinueToBattleAfterVideo = false;
            Core.Init();
            User.RefreshHeartsAndSave();
            bool canPlay = !instance.CurrentLevelRequiresHeart || User.data == null || User.data.HasHeart();
            if (canPlay && !instance.IsCampaignCompleted)
            {
                instance.PlayCurrentLevel();
                return;
            }
        }

        LoadHome();
    }

    #region Campaign completion / replay

    public void ShowComingSoon(Canvas callerCanvas = null)
    {
        Core.Init();
        bool inHome = HomeController.instance != null && HomeController.instance.isActiveAndEnabled;
        NeonDialogPopupController.ShowConfirm(
            "Sắp ra mắt",
            "Bạn đã hoàn thành toàn bộ cốt truyện hiện có!\n" +
            "Chương mới đang được phát triển, hãy đón chờ bản cập nhật tiếp theo.\n\n" +
            "Bạn có muốn chơi lại từ đầu? Tiến độ hiện tại được giữ lại, khi có chương mới bạn có thể quay về chơi tiếp.",
            onYes: StartReplayFromBeginning,
            onNo: inHome ? (System.Action)null : LoadHome,
            yesLabel: "Chơi lại",
            noLabel: inHome ? "Đóng" : "Về nhà",
            callerCanvas: callerCanvas);
    }

    void StartReplayFromBeginning()
    {
        User.StartReplayFromBeginning();
        SyncLevelIndexFromSave();
        LoadHome();
    }

    /// <summary>
    /// While replaying: if an update added levels past the main run, offer to continue the latest story
    /// from the main-run snapshot. Returns true when the prompt was shown.
    /// </summary>
    public bool TryPromptContinueLatestStory(Canvas callerCanvas = null)
    {
        User.EnsureLoaded();
        var data = User.data;
        if (data == null || !data.replay_active || !User.HasMainRunSnapshot) return false;

        int total = TotalLevels;
        if (total <= data.replay_main_level || data.replay_prompt_dismissed_total == total) return false;

        Core.Init();
        NeonDialogPopupController.ShowConfirm(
            "Cốt truyện mới",
            $"Đã có chương mới! Bạn có muốn tiếp tục cốt truyện từ lần chơi trước (Màn {data.replay_main_level + 1})?\n\n" +
            "<color=#FF5A5A>Lưu ý: toàn bộ dữ liệu của lần chơi lại (tiến độ, vàng, vật phẩm, đồng đội... nhận được từ khi chơi lại) " +
            "sẽ bị mất và không thể khôi phục.</color>",
            onYes: ContinueLatestStory,
            onNo: () =>
            {
                User.EnsureLoaded();
                if (User.data != null)
                {
                    User.data.replay_prompt_dismissed_total = total;
                    User.Save();
                }
            },
            yesLabel: "Chơi tiếp",
            noLabel: "Để sau",
            callerCanvas: callerCanvas);
        return true;
    }

    void ContinueLatestStory()
    {
        if (!User.RestoreMainRun())
        {
            Debug.LogWarning("[SOManager] Main-run snapshot missing; staying on the replay.", this);
            return;
        }

        SyncLevelIndexFromSave();
        LoadHome();
    }

    #endregion

    public static void LoadHome()
    {
        Core.Init();
        if (instance != null && instance.TryPlayPendingStoryVideoBeforeHome())
        {
            return;
        }

        if (instance != null && instance.ShouldForceLevel1FTUE())
        {
            instance.EnterLevel1FTUE();
            return;
        }

        Core.Load<HomeController>("Home");
    }

    private bool ShouldForceLevel1FTUE()
    {
        User.EnsureLoaded();
        return User.data != null && !User.data.HasCompletedLevel1();
    }

    private bool TryPlayPendingStoryVideoBeforeHome()
    {
        User.EnsureLoaded();
        SyncLevelIndexFromSave();
        return TryPlayPendingStoryVideo(continueToBattle: false);
    }

    private bool TryPlayPendingStoryVideo(bool continueToBattle)
    {
        var level = CurrentLevelData;
        if (level == null || !level.HasStoryVideo || User.data == null)
        {
            return false;
        }

        string videoKey = level.GetStoryVideoKey();
        if (User.data.IsStoryVideoWatched(videoKey))
        {
            return false;
        }

        m_ContinueToBattleAfterVideo = continueToBattle;
        Core.Load<StoryVideoController>(StoryVideoController.SCENE_NAME, onSceneLoaded: controller =>
        {
            if (controller != null)
            {
                controller.Setup(level);
            }
        });
        return true;
    }

    public void PlayAudio(string fileName)
    {
        SoundManager.instance.PlaySfx(fileName);
    }

    // Start is called before the first frame update
    void Start()
    {
        m_imgFade.color = new Color(0, 0, 0, 0);
    }


    public CreateItemReward GetWeapon()
    {
        User.EnsureLoaded();
        string currentWeaponId = User.data.current_weapon_id;
        if (!string.IsNullOrEmpty(currentWeaponId))
        {
            foreach (CreateItemReward item in itemRewards)
            {
                if (item != null && item.ItemReward != null && item.ItemReward.ID.Equals(currentWeaponId))
                {
                    return item;
                }
            }
        }
        return null;
    }

    public Image m_imgFade;        
}
