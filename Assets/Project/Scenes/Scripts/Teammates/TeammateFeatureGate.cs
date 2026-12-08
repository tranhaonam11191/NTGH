namespace NTGH.Teammates
{
    /// <summary>
    /// Story-first onboarding gate for the teammate system.
    /// - Squad (ĐỘI HÌNH) is hidden until the player beats level <see cref="SquadUnlockAfterLevelNumber"/>.
    ///   Winning that level always returns to Home (SOManager.ContinueAfterWin), where the intro cards are granted
    ///   and auto-equipped, followed by the squad tutorial.
    /// - Shop cards (CharacterData.UnlockSource = Shop, opened with gold or ads) stay hidden in the squad popup until
    ///   <see cref="ShopUnlockAfterLevelNumber"/>. Story cards are never sold.
    /// Levels before the squad unlock use the fixed support list authored on LevelData.
    /// </summary>
    public static class TeammateFeatureGate
    {
        public const int SquadUnlockAfterLevelNumber = 2;
        public const int ShopUnlockAfterLevelNumber = 5;

        /// <summary>Granted on Home right after the squad unlocks. Trần Hào Nam now comes from the Level 3 victory story.</summary>
        public static readonly string[] IntroCardIds = { "tm_han_han" };

        public static bool IsSquadUnlocked
        {
            get
            {
                User.EnsureLoaded();
                return User.data != null && User.data.IsTeammateSquadUnlocked();
            }
        }

        public static bool IsShopUnlocked
        {
            get
            {
                User.EnsureLoaded();
                return User.data != null && User.data.IsTeammateShopUnlocked();
            }
        }

        public static bool IsIntroCard(string cardId)
        {
            if (string.IsNullOrEmpty(cardId)) return false;
            for (int i = 0; i < IntroCardIds.Length; i++)
            {
                if (IntroCardIds[i] == cardId) return true;
            }
            return false;
        }
    }
}
