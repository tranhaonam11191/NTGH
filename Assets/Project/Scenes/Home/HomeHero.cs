using System;
using NTGH.Teammates;

/// <summary>
/// Decides which character stands on Home: the player's pick (a card with outfits) or, without a pick,
/// the current arc's hero, falling back to the main hero card (Đầu Bự). Outfits are bought and worn
/// from the TRANG PHỤC popup on Home, for whoever stands there (<see cref="HomeHeroView.CurrentProgression"/>).
/// </summary>
public static class HomeHero
{
    /// <summary>Raised after the Home character changes.</summary>
    public static event Action Changed;

    static TeammateCardDatabaseSO Database => SOManager.instance != null ? SOManager.instance.TeammateDatabase : null;

    /// <summary>Đầu Bự's card, or null when the database has none.</summary>
    public static TeammateCardSO MainHeroCard => Database != null ? Database.MainHeroCard : null;

    /// <summary>Card standing on Home. Null only when there is no main hero card (Đầu Bự is shown then).</summary>
    public static TeammateCardSO CurrentCard
    {
        get
        {
            User.EnsureLoaded();
            SOManager so = SOManager.instance;
            if (User.data == null || so == null) return null;

            SyncArc(so);
            TeammateCardSO picked = User.data.home_hero_manual
                ? Usable(Database != null ? Database.GetCardById(User.data.home_hero_card_id) : null, true)
                : Usable(so.CurrentArcHeroCard, false);
            return picked != null ? picked : MainHeroCard;
        }
    }

    /// <summary>True when Home shows Đầu Bự (his rank outfits).</summary>
    public static bool IsMainHeroOnHome
    {
        get
        {
            TeammateCardSO card = CurrentCard;
            return card == null || card.IsMainHero;
        }
    }

    public static bool IsOnHome(TeammateCardSO card) => card != null && CurrentCard == card;

    /// <summary>A card can stand on Home once owned and given outfits; the main hero always can.</summary>
    public static bool CanUse(TeammateCardSO card)
    {
        if (card == null) return false;
        if (card.IsMainHero) return true;
        User.EnsureLoaded();
        return card.HasHomeArt && User.data != null && User.data.IsTeammateUnlocked(card.Id);
    }

    /// <summary>Puts the card on Home; null or the main hero card puts Đầu Bự back.</summary>
    public static void SetCard(TeammateCardSO card)
    {
        if (card != null && !CanUse(card)) return;
        User.EnsureLoaded();
        if (User.data == null) return;

        string id = card != null && !card.IsMainHero ? card.Id : string.Empty;
        if (User.data.home_hero_manual && User.data.home_hero_card_id == id) return;

        User.data.home_hero_manual = true;
        User.data.home_hero_card_id = id;
        User.Save();
        Changed?.Invoke();
    }

    // Entering a new arc shows that arc's hero again, even after a manual pick.
    static void SyncArc(SOManager so)
    {
        int arc = so.CurrentArcIndex;
        if (arc < 0 || User.data.home_hero_arc_index == arc) return;

        if (User.data.home_hero_arc_index >= 0)
            User.data.home_hero_manual = false;
        User.data.home_hero_arc_index = arc;
        User.Save();
    }

    // The arc hero shows without being owned; a manual pick must still be owned. Empty id = main hero.
    static TeammateCardSO Usable(TeammateCardSO card, bool requireOwned)
    {
        if (card == null || card.IsMainHero || !card.HasHomeArt) return null;
        return !requireOwned || CanUse(card) ? card : null;
    }
}
