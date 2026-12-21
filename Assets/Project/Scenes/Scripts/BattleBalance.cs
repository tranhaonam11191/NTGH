using UnityEngine;

/// <summary>
/// Shared battle math. Numbers and formulas mirror Tools/Balance/NTGH_Balance_Sim.xlsx.
/// - Công (power)  = character attack + weapon + attack cards (max <see cref="MaxAttackCards"/>).
/// - Thủ (defense) = character defence + support cards.
/// - Match damage  = Công × multiplier (3 tiles ×1, 4 tiles ×1.5, 5+ tiles ×2), then reduced by the target's Thủ.
/// - Every hit deals at least <see cref="DamageFloorPercent"/> of its raw damage.
/// - An enemy holding a weapon waits that weapon's extra seconds between attacks (GameController.EnemyAttackInterval).
/// - Mana (0..<see cref="MaxMana"/>): the player gains it per match, the enemy per attack; a full bar auto-casts a special move of several swords.
/// </summary>
public static class BattleBalance
{
    public const float DefaultEnemyAttackInterval = 1f / 0.06f; // ≈16.7s, the original fixed pace
    public const float DamageFloorPercent = 0.2f;
    public const int MaxAttackCards = 2;
    /// <summary>Fixed bonus HP every player gets since 1.7.0 (the old top-outfit value). Outfits are cosmetic.</summary>
    public const int PlayerBonusHealth = 250;
    public const int MaxMana = 100;
    public const int ManaPerMatch = 20;
    public const int ManaPerEnemyAttack = 20;
    public const int DefaultSpecialSwords = 3;
    public const float DefaultSpecialDamageMultiplier = 1f;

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

    public static int SpecialSwordDamage(int power, float multiplier)
    {
        return Mathf.Max(1, Mathf.FloorToInt(Mathf.Max(0, power) * Mathf.Max(0f, multiplier)));
    }

    public static int ApplyDefense(int rawDamage, int defense)
    {
        int raw = Mathf.Max(1, rawDamage);
        int floor = Mathf.Max(1, Mathf.CeilToInt(raw * DamageFloorPercent));
        return Mathf.Max(floor, raw - Mathf.Max(0, defense));
    }
}
