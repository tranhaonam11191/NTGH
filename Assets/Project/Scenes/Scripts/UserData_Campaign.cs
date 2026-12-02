using Newtonsoft.Json;
using UnityEngine;

/// <summary>
/// Campaign completion and "replay from the beginning" state.
/// - When every level is beaten, <see cref="UserData.level"/> stays at the total level count (no wrap-around),
///   so levels added by a later update continue the main story naturally.
/// - Replaying from the beginning snapshots the whole save (main run). When new story content ships while the
///   player is still behind the main run, they may restore that snapshot; everything earned during the replay is lost.
/// </summary>
public partial class UserData
{
    #region Campaign
    public bool replay_active = false;
    /// <summary>0-based next-level index of the main run at the moment the replay started.</summary>
    public int replay_main_level = 0;
    /// <summary>Level count for which the player declined "continue latest story"; avoids asking again.</summary>
    public int replay_prompt_dismissed_total = 0;

    /// <summary>
    /// Migrates old saves: players who wrapped back to level 0 after finishing the arc, or reached the squad unlock,
    /// have clearly beaten Level 1 and must not be pushed into the Level 1 FTUE.
    /// </summary>
    public bool EnsureCampaignDefaults()
    {
        if (ftue_level1_completed) return false;
        if (level >= 1 || teammate_squad_unlocked)
        {
            ftue_level1_completed = true;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Called when a level is won. Returns true when the replay has caught up with the main run
    /// (the replay becomes the main run and the snapshot is no longer needed).
    /// </summary>
    public bool HasReplayCaughtUp()
    {
        return replay_active && level >= replay_main_level;
    }
    #endregion
}

public static partial class User
{
    const string MAIN_RUN_SNAPSHOT_KEY = "USER_DATA_MAIN_RUN_SNAPSHOT";

    public static bool HasMainRunSnapshot => PlayerPrefs.HasKey(MAIN_RUN_SNAPSHOT_KEY);

    /// <summary>
    /// Snapshots the current save as the main run, then resets story progress to Level 1.
    /// Gold, items, teammates and boosters are kept for the replay.
    /// </summary>
    public static void StartReplayFromBeginning()
    {
        EnsureLoaded();
        if (data == null) return;

        // If a replay is already running, the existing snapshot is still the furthest main run: keep it.
        if (!data.replay_active || !HasMainRunSnapshot)
        {
            PlayerPrefs.SetString(MAIN_RUN_SNAPSHOT_KEY, JsonConvert.SerializeObject(data));
            data.replay_main_level = data.level;
        }

        data.replay_active = true;
        data.replay_prompt_dismissed_total = 0;
        data.level = 0;
        data.EnsureConversationsInitialized();
        data.watched_conversations.Clear();
        data.EnsureStoryVideoInitialized();
        data.watched_story_videos.Clear();
        Save();
    }

    /// <summary>
    /// Replaces the save with the main-run snapshot. All replay progress (level, gold, items, ...) is lost.
    /// Audio settings are kept. Returns false when no snapshot exists.
    /// </summary>
    public static bool RestoreMainRun()
    {
        EnsureLoaded();
        string json = PlayerPrefs.GetString(MAIN_RUN_SNAPSHOT_KEY, string.Empty);
        if (string.IsNullOrEmpty(json)) return false;

        UserData restored;
        try
        {
            restored = JsonConvert.DeserializeObject<UserData>(json);
        }
        catch (JsonException ex)
        {
            Debug.LogError($"[User] Cannot restore main-run snapshot: {ex.Message}");
            return false;
        }

        if (restored == null) return false;

        if (data != null)
        {
            restored.bgm_volume = data.bgm_volume;
            restored.sfx_volume = data.sfx_volume;
        }

        restored.replay_active = false;
        restored.replay_main_level = 0;
        restored.replay_prompt_dismissed_total = 0;
        data = restored;
        PlayerPrefs.DeleteKey(MAIN_RUN_SNAPSHOT_KEY);
        Save();
        NotifyGoldChanged(data.gold);
        return true;
    }

    /// <summary>Ends the replay and keeps the current save as the main run.</summary>
    public static void DiscardMainRunSnapshot()
    {
        EnsureLoaded();
        PlayerPrefs.DeleteKey(MAIN_RUN_SNAPSHOT_KEY);
        if (data != null)
        {
            data.replay_active = false;
            data.replay_main_level = 0;
            data.replay_prompt_dismissed_total = 0;
        }
        Save();
    }
}
