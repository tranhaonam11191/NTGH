using UnityEngine;

/// <summary>
/// Shared battle math. Numbers and formulas mirror Tools/Balance/NTGH_Balance_Sim.xlsx.
/// - Công (power)  = character attack + weapon + attack cards (max <see cref="MaxAttackCards"/>).
/// - Thủ (defense) = character defence + support cards.
/// - Match damage  = Công × multiplier (3 tiles ×1, 4 tiles ×1.5, 5+ tiles ×2), then reduced by the target's Thủ.
/// - Every hit deals at least <see cref="DamageFloorPercent"/> of its raw damage.
/// </summary>
public static class BattleBalance
{
    public const float DefaultEnemyAttackInterval = 1f / 0.06f; // ≈16.7s, the original fixed pace
    public const float DamageFloorPercent = 0.2f;
    public const int MaxAttackCards = 2;

    public static float MatchMultiplier(int clearedItems)
    {
        if (clearedItems >= 5) return 2f;
        if (clearedItems == 4) return 1.5f;
        return 1f;
    }

    public static int MatchDamage(int power, int clearedItems)
    {
        return Mathf.Max(1, Mathf.FloorToInt(Mathf.Max(0, power) * MatchMultiplier(clearedItems)));
    }

    public static int ApplyDefense(int rawDamage, int defense)
    {
        int raw = Mathf.Max(1, rawDamage);
        int floor = Mathf.Max(1, Mathf.CeilToInt(raw * DamageFloorPercent));
        return Mathf.Max(floor, raw - Mathf.Max(0, defense));
    }
}
