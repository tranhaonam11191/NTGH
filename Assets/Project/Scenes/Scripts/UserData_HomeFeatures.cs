using UnityEngine;

/// <summary>
/// FTUE state of the Home buttons NHÀ CỬA / TRANG PHỤC / VŨ KHÍ (see <see cref="HomeFeatureGate"/>).
/// Unlocks are stored, not derived from <see cref="level"/>, so replaying from the beginning keeps the buttons.
/// </summary>
public partial class UserData
{
    #region Home Feature Onboarding
    /// <summary>0 = save created before this gate existed; migrated once by <see cref="EnsureHomeFeatureGateDefaults"/>.</summary>
    public int home_feature_gate_version = 0;
    public bool home_house_unlocked;
    public bool home_outfit_unlocked;
    public bool home_weapon_unlocked;
    public bool home_house_tutorial_done;
    public bool home_outfit_tutorial_done;
    public bool home_weapon_tutorial_done;

    const int HomeFeatureGateVersion = 1;

    public bool IsHomeFeatureUnlocked(HomeFeatureGate.Feature feature)
    {
        EnsureHomeFeatureGateDefaults();
        // Same as the squad gate: progress set directly (debug level jump) also unlocks, never locks.
        OnHomeFeatureLevelCompleted(level);
        switch (feature)
        {
            case HomeFeatureGate.Feature.House: return home_house_unlocked;
            case HomeFeatureGate.Feature.Outfit: return home_outfit_unlocked;
            default: return home_weapon_unlocked;
        }
    }

    public bool IsHomeFeatureTutorialDone(HomeFeatureGate.Feature feature)
    {
        switch (feature)
        {
            case HomeFeatureGate.Feature.House: return home_house_tutorial_done;
            case HomeFeatureGate.Feature.Outfit: return home_outfit_tutorial_done;
            default: return home_weapon_tutorial_done;
        }
    }

    public void MarkHomeFeatureTutorialDone(HomeFeatureGate.Feature feature)
    {
        switch (feature)
        {
            case HomeFeatureGate.Feature.House: home_house_tutorial_done = true; break;
            case HomeFeatureGate.Feature.Outfit: home_outfit_tutorial_done = true; break;
            default: home_weapon_tutorial_done = true; break;
        }
    }

    public bool IsHomeFeatureTutorialPending(HomeFeatureGate.Feature feature)
    {
        return IsHomeFeatureUnlocked(feature) && !IsHomeFeatureTutorialDone(feature);
    }

    /// <summary>True while any unlocked Home button still has its tutorial to show.</summary>
    public bool HasPendingHomeFeatureOnboarding()
    {
        for (int i = 0; i < HomeFeatureGate.All.Length; i++)
        {
            if (IsHomeFeatureTutorialPending(HomeFeatureGate.All[i])) return true;
        }
        return false;
    }

    /// <summary>Call after winning a level (1-based number). Returns true when something changed.</summary>
    public bool OnHomeFeatureLevelCompleted(int completedLevelNumber)
    {
        bool changed = false;
        if (!home_house_unlocked && completedLevelNumber >= HomeFeatureGate.HouseUnlockAfterLevelNumber)
        {
            home_house_unlocked = true;
            changed = true;
        }
        if (!home_outfit_unlocked && completedLevelNumber >= HomeFeatureGate.OutfitUnlockAfterLevelNumber)
        {
            home_outfit_unlocked = true;
            changed = true;
        }
        if (!home_weapon_unlocked && completedLevelNumber >= HomeFeatureGate.WeaponUnlockAfterLevelNumber)
        {
            home_weapon_unlocked = true;
            changed = true;
        }
        return changed;
    }

    /// <summary>
    /// One-time migration. Saves from before the gate already used these buttons freely, so whatever their
    /// progress unlocks is marked as already taught. A fresh save (level 0) unlocks nothing.
    /// </summary>
    public bool EnsureHomeFeatureGateDefaults()
    {
        if (home_feature_gate_version >= HomeFeatureGateVersion) return false;
        home_feature_gate_version = HomeFeatureGateVersion;

        // `level` is the number of levels already beaten; a replay keeps the main run's progress aside.
        int beaten = replay_active ? Mathf.Max(level, replay_main_level) : level;
        OnHomeFeatureLevelCompleted(beaten);
        home_house_tutorial_done |= home_house_unlocked;
        home_outfit_tutorial_done |= home_outfit_unlocked;
        home_weapon_tutorial_done |= home_weapon_unlocked;
        return true;
    }
    #endregion
}
