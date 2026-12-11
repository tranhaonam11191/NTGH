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
    }
    #endregion
}
