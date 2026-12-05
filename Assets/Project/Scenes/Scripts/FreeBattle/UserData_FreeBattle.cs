using System.Collections.Generic;

/// <summary>
/// Free battle mode (ĐẤU TỰ DO): the last setup the player used and the one-time Home tutorial flag.
/// See <see cref="NTGH.FreeBattle.FreeBattleGate"/>.
/// </summary>
public partial class UserData
{
    #region Free Battle
    public bool free_battle_tutorial_done;
    public string free_battle_player_fighter_id;
    public string free_battle_enemy_fighter_id;
    public List<string> free_battle_player_card_ids = new List<string>();
    public List<string> free_battle_enemy_card_ids = new List<string>();

    public void EnsureFreeBattleDefaults()
    {
        if (free_battle_player_card_ids == null) free_battle_player_card_ids = new List<string>();
        if (free_battle_enemy_card_ids == null) free_battle_enemy_card_ids = new List<string>();
    }
    #endregion
}
