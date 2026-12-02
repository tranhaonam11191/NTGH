using NTGH.Teammates;

public partial class UserData
{
    #region Teammate Onboarding
    public bool teammate_squad_unlocked;
    public bool teammate_shop_unlocked;
    public bool teammate_intro_cards_claimed;
    public bool teammate_squad_tutorial_done;

    public bool IsTeammateSquadUnlocked()
    {
        EnsureTeammateOnboardingDefaults();
        return teammate_squad_unlocked;
    }

    public bool IsTeammateShopUnlocked()
    {
        EnsureTeammateOnboardingDefaults();
        return teammate_shop_unlocked;
    }

    /// <summary>True while the intro card reward or squad tutorial is still pending on Home.</summary>
    public bool HasPendingTeammateOnboarding()
    {
        EnsureTeammateOnboardingDefaults();
        return teammate_squad_unlocked && (!teammate_intro_cards_claimed || !teammate_squad_tutorial_done);
    }

    /// <summary>Call after winning a level (1-based number). Returns true when something changed.</summary>
    public bool OnTeammateLevelCompleted(int completedLevelNumber)
    {
        bool changed = false;
        if (!teammate_squad_unlocked && completedLevelNumber >= TeammateFeatureGate.SquadUnlockAfterLevelNumber)
        {
            teammate_squad_unlocked = true;
            changed = true;
        }
        if (!teammate_shop_unlocked && completedLevelNumber >= TeammateFeatureGate.ShopUnlockAfterLevelNumber)
        {
            teammate_shop_unlocked = true;
            changed = true;
        }
        return changed;
    }

    /// <summary>
    /// Migrates saves created before the onboarding gate: the stored next-level index tells how far the player got.
    /// </summary>
    public bool EnsureTeammateOnboardingDefaults()
    {
        // `level` is the 0-based index of the next level, i.e. the number of levels already beaten.
        return OnTeammateLevelCompleted(level);
    }
    #endregion
}
