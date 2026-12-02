namespace NTGH.Teammates
{
    /// <summary>
    /// Story-first onboarding gate for the teammate system.
    /// - Squad (ĐỘI HÌNH) is hidden until the player beats level <see cref="SquadUnlockAfterLevelNumber"/>.
    ///   At that moment the intro cards are granted on Home, followed by the squad tutorial.
    /// - Buying / unlocking new cards in the squad popup stays hidden until <see cref="ShopUnlockAfterLevelNumber"/>.
    /// Levels before the squad unlock use the fixed support list authored on LevelData.
    /// </summary>
    public static class TeammateFeatureGate
    {
        public const int SquadUnlockAfterLevelNumber = 3;
        public const int ShopUnlockAfterLevelNumber = 5;

        public static readonly string[] IntroCardIds = { "tm_han_han", "tm_tran_hao_nam" };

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
