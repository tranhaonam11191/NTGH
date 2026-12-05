using System.Collections.Generic;

public partial class UserData
{
    #region Home Hero
    /// <summary>True when the player picked the Home character; false follows the current arc's hero.</summary>
    public bool home_hero_manual;
    /// <summary>Card id shown on Home when <see cref="home_hero_manual"/>; empty means the main hero (Đầu Bự).</summary>
    public string home_hero_card_id = string.Empty;
    /// <summary>Arc index seen on the last Home visit. Entering a new arc drops the manual pick.</summary>
    public int home_hero_arc_index = -1;
    /// <summary>Card id → outfit id worn on Home (cards other than Đầu Bự, whose outfit is <see cref="current_outfit_id"/>).
    /// Bought outfits of every character are listed in <see cref="unlocked_outfit_ids"/>.</summary>
    public Dictionary<string, string> home_hero_outfits = new Dictionary<string, string>();
    /// <summary>First-time hint on the card detail screen has been shown and used.</summary>
    public bool home_hero_tutorial_done;

    public bool EnsureHomeHeroDefaults()
    {
        bool changed = false;
        if (home_hero_card_id == null)
        {
            home_hero_card_id = string.Empty;
            changed = true;
        }

        if (home_hero_outfits == null)
        {
            home_hero_outfits = new Dictionary<string, string>();
            changed = true;
        }

        return changed;
    }

    public string GetHomeHeroOutfitId(string cardId)
    {
        EnsureHomeHeroDefaults();
        return !string.IsNullOrEmpty(cardId) && home_hero_outfits.TryGetValue(cardId, out string id) && id != null
            ? id
            : string.Empty;
    }

    public void SetHomeHeroOutfitId(string cardId, string outfitId)
    {
        if (string.IsNullOrEmpty(cardId)) return;
        EnsureHomeHeroDefaults();
        if (string.IsNullOrEmpty(outfitId))
            home_hero_outfits.Remove(cardId);
        else
            home_hero_outfits[cardId] = outfitId;
    }
    #endregion
}
