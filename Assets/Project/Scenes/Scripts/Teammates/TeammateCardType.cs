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
        HealOverTime = 3,
        /// <summary>+X mana mỗi lần tích mana (người chơi: mỗi lần ăn ô; địch: mỗi đòn đánh).</summary>
        ManaBoost = 4
    }

    /// <summary>
    /// Which side a character card belongs to. Serialized as int: keep the numeric values stable.
    /// Every card is collected the same way (story only); an enemy card can never join the player's squad.
    /// </summary>
    public enum TeammateCardRole
    {
        /// <summary>Đồng đội: nhận được thì đưa vào đội hình được.</summary>
        Teammate = 0,
        /// <summary>Thẻ địch: nhận vào bộ sưu tập nhưng không đưa vào đội hình được.</summary>
        Enemy = 1
    }

    /// <summary>
    /// How the player gets a card. Serialized as int: keep the numeric values stable.
    /// Story cards come only from the story; Shop cards are opened with gold or ads and never appear in the story.
    /// </summary>
    public enum TeammateUnlockSource
    {
        /// <summary>Cốt truyện: thoại tặng thẻ, thẻ intro, thẻ hỗ trợ của địch gặp lần đầu.</summary>
        Story = 0,
        /// <summary>Shop: mở bằng vàng hoặc quảng cáo trong ĐỘI HÌNH, không bao giờ xuất hiện trong cốt truyện.</summary>
        Shop = 1
    }

    public static class TeammateCardTypeExtensions
    {
        public static bool IsHeal(this TeammateCardType type) =>
            type == TeammateCardType.HealOnMatch || type == TeammateCardType.HealOverTime;

        /// <summary>Every non-attack card (defender or healer) belongs to the support group.</summary>
        public static bool IsSupport(this TeammateCardType type) => type != TeammateCardType.Attack;
    }
}
