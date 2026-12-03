/// <summary>
/// FTUE gate for the Home buttons NHÀ CỬA / TRANG PHỤC / VŨ KHÍ (see docs/FTUE/FTUE.md).
/// Each button stays hidden until the player beats its unlock level. Winning that level always returns to Home
/// (SOManager.ContinueAfterWin), where the button appears and a one-time tutorial highlights it.
/// </summary>
public static class HomeFeatureGate
{
    public enum Feature
    {
        House,
        Outfit,
        Weapon,
    }

    /// <summary>Order in which pending tutorials run on Home.</summary>
    public static readonly Feature[] All = { Feature.House, Feature.Outfit, Feature.Weapon };

    public const int HouseUnlockAfterLevelNumber = 3;
    public const int OutfitUnlockAfterLevelNumber = 4;
    public const int WeaponUnlockAfterLevelNumber = 5;

    public static int GetUnlockAfterLevelNumber(Feature feature)
    {
        switch (feature)
        {
            case Feature.House: return HouseUnlockAfterLevelNumber;
            case Feature.Outfit: return OutfitUnlockAfterLevelNumber;
            default: return WeaponUnlockAfterLevelNumber;
        }
    }

    public static bool IsUnlocked(Feature feature)
    {
        User.EnsureLoaded();
        return User.data != null && User.data.IsHomeFeatureUnlocked(feature);
    }
}
