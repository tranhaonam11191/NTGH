namespace NTGH.Teammates
{
    /// <summary>
    /// Serialized as int: keep the numeric values stable.
    /// Defender (1) was formerly named "Support".
    /// </summary>
    public enum TeammateCardType
    {
        /// <summary>+X Công.</summary>
        Attack = 0,
        /// <summary>Giảm X sát thương mỗi đòn địch.</summary>
        Defender = 1,
        /// <summary>Hồi ngẫu nhiên [X, XMax] máu mỗi lần người chơi ăn ô.</summary>
        HealOnMatch = 2,
        /// <summary>Hồi X máu mỗi N giây.</summary>
        HealOverTime = 3
    }

    public static class TeammateCardTypeExtensions
    {
        public static bool IsHeal(this TeammateCardType type) =>
            type == TeammateCardType.HealOnMatch || type == TeammateCardType.HealOverTime;

        /// <summary>Every non-attack card (defender or healer) belongs to the support group.</summary>
        public static bool IsSupport(this TeammateCardType type) => type != TeammateCardType.Attack;
    }
}
