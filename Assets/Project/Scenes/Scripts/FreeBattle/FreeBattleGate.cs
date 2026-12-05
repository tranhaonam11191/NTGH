namespace NTGH.FreeBattle
{
    /// <summary>
    /// FTUE gate for the TỰ DO button on Home (docs/FTUE/FTUE.md): it stays hidden until the whole Home
    /// tutorial chain is done (the last step is the VŨ KHÍ tutorial after Level 5).
    /// </summary>
    public static class FreeBattleGate
    {
        public static bool IsUnlocked
        {
            get
            {
                User.EnsureLoaded();
                var data = User.data;
                if (data == null) return false;
                if (!data.IsHomeFeatureUnlocked(HomeFeatureGate.Feature.Weapon)) return false;
                return !data.HasPendingTeammateOnboarding() && !data.HasPendingHomeFeatureOnboarding();
            }
        }

        /// <summary>True when the one-time "TỰ DO" spotlight on Home has not run yet.</summary>
        public static bool IsTutorialPending
        {
            get
            {
                User.EnsureLoaded();
                return IsUnlocked && User.data != null && !User.data.free_battle_tutorial_done;
            }
        }
    }
}
