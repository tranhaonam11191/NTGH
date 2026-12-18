using System.Collections.Generic;

/// <summary>
/// Free battle mode (ĐẤU TỰ DO): the last setup the player used and the one-time Home tutorial flag.
/// See <see cref="NTGH.FreeBattle.FreeBattleGate"/>.
/// </summary>
public partial class UserData
{
    #region Free Battle
    public bool free_battle_tutorial_done;
    /// <summary>Player level of the free battle mode and the EXP inside that level (see FreeBattleLevel).</summary>
    public int free_battle_level = 1;
    public int free_battle_exp;
    public string free_battle_player_fighter_id;
    public string free_battle_enemy_fighter_id;
    public List<string> free_battle_player_card_ids = new List<string>();
    public List<string> free_battle_enemy_card_ids = new List<string>();

    public void EnsureFreeBattleDefaults()
    {
        if (free_battle_level < 1) free_battle_level = 1;
        if (free_battle_exp < 0) free_battle_exp = 0;
        if (free_battle_player_card_ids == null) free_battle_player_card_ids = new List<string>();
        if (free_battle_enemy_card_ids == null) free_battle_enemy_card_ids = new List<string>();
        // Saves from before 1.7.0 may hold 4 cards: drop the extras (the cards themselves stay owned).
        TrimToSquadSlots(free_battle_player_card_ids);
        TrimToSquadSlots(free_battle_enemy_card_ids);
    }

    static void TrimToSquadSlots(List<string> ids)
    {
        int max = NTGH.Teammates.TeammateCardDatabaseSO.MaxSquadSlots;
        if (ids.Count > max) ids.RemoveRange(max, ids.Count - max);
    }
    #endregion
}
