/// <summary>
/// Text templates built in code from game data, with their Vietnamese source. They are exported to the
/// <c>Common</c> content table (NTGH &gt; Localization &gt; Content &gt; Export Source CSVs). Keep the <c>{n}</c>
/// placeholders when translating.
/// </summary>
public static class ContentTexts
{
    // Card stat line (collection grid, squad slots)
    public static readonly ContentText CardStatAttack = new ContentText("CARD_STAT_ATTACK", "+{0} Công");
    public static readonly ContentText CardStatHealOnMatch = new ContentText("CARD_STAT_HEAL_ON_MATCH", "+{0} Máu/lượt");
    public static readonly ContentText CardStatHealOverTime = new ContentText("CARD_STAT_HEAL_OVER_TIME", "+{0} Máu/{1:0.#}s");
    public static readonly ContentText CardStatDefense = new ContentText("CARD_STAT_DEFENSE", "+{0} Thủ");
    public static readonly ContentText CardStatMana = new ContentText("CARD_STAT_MANA", "+{0} Mana/lượt");

    // Card effect summary
    public static readonly ContentText CardEffectWithDefense = new ContentText("CARD_EFFECT_WITH_DEFENSE", "{0}, +{1} Thủ");
    public static readonly ContentText CardEffectAttack = new ContentText("CARD_EFFECT_ATTACK", "Tăng +{0} Công");
    public static readonly ContentText CardEffectHealOnMatch = new ContentText("CARD_EFFECT_HEAL_ON_MATCH", "Hồi {0} máu mỗi lần ăn ô");
    public static readonly ContentText CardEffectHealOverTime = new ContentText("CARD_EFFECT_HEAL_OVER_TIME", "Hồi {0} máu mỗi {1:0.#} giây");
    public static readonly ContentText CardEffectDefense = new ContentText("CARD_EFFECT_DEFENSE", "Giảm {0} sát thương mỗi đòn địch");
    public static readonly ContentText CardEffectMana = new ContentText("CARD_EFFECT_MANA", "Tăng thêm {0} mana mỗi lần ăn ô");

    // Card type label
    public static readonly ContentText CardTypeAttack = new ContentText("CARD_TYPE_ATTACK", "TẤN CÔNG");
    public static readonly ContentText CardTypeHeal = new ContentText("CARD_TYPE_HEAL", "HỒI MÁU");
    public static readonly ContentText CardTypeDefense = new ContentText("CARD_TYPE_DEFENSE", "PHÒNG THỦ");
    public static readonly ContentText CardTypeMana = new ContentText("CARD_TYPE_MANA", "MANA");

    // Card detail view
    public static readonly ContentText CardDetailMissing = new ContentText("CARD_DETAIL_MISSING", "Chưa có thông tin chi tiết về đồng đội này.");
    public static readonly ContentText CardSkillWithDefense = new ContentText("CARD_SKILL_WITH_DEFENSE", "{0} Thủ của thẻ: giảm thêm {1} sát thương mỗi đòn nhận vào.");
    public static readonly ContentText CardSkillAttack = new ContentText("CARD_SKILL_ATTACK", "Khi ra trận, bạn được cộng thêm +{0} Công. Mỗi lần ăn 3 ô gây sát thương bằng Công (ăn 4 ô ×1.5, ăn 5 ô ×2).");
    public static readonly ContentText CardSkillHealOnMatch = new ContentText("CARD_SKILL_HEAL_ON_MATCH", "Khi ra trận, mỗi lần bạn ăn ô sẽ được hồi ngẫu nhiên {0} máu.");
    public static readonly ContentText CardSkillHealOverTime = new ContentText("CARD_SKILL_HEAL_OVER_TIME", "Khi ra trận, cứ mỗi {1:0.#} giây bạn được hồi {0} máu.");
    public static readonly ContentText CardSkillDefense = new ContentText("CARD_SKILL_DEFENSE", "Khi ra trận ở hàng thủ, tự động che chắn và giảm {0} sát thương từ mỗi đòn tấn công của kẻ địch.");
    public static readonly ContentText CardSkillMana = new ContentText("CARD_SKILL_MANA", "Khi ra trận, mỗi lần bạn ăn ô được cộng thêm {0} mana. Đầy mana sẽ tự tung chiêu đặc biệt.");

    // Card unlock source
    public static readonly ContentText CardUnlockMainHero = new ContentText("CARD_UNLOCK_MAIN_HERO", "Nhân vật chính, có sẵn từ đầu game");
    public static readonly ContentText CardUnlockEnemy = new ContentText("CARD_UNLOCK_ENEMY", "Thẻ địch: nhận khi gặp lần đầu trong trận, không đưa vào đội hình được");
    public static readonly ContentText CardUnlockDefault = new ContentText("CARD_UNLOCK_DEFAULT", "Mở khóa mặc định ngay từ đầu");
    public static readonly ContentText CardUnlockAds = new ContentText("CARD_UNLOCK_ADS", "Chiêu mộ tại màn hình Đội Hình bằng {0} lần xem quảng cáo");
    public static readonly ContentText CardUnlockFree = new ContentText("CARD_UNLOCK_FREE", "Chiêu mộ miễn phí tại màn hình Đội Hình");
    public static readonly ContentText CardUnlockGold = new ContentText("CARD_UNLOCK_GOLD", "Chiêu mộ tại màn hình Đội Hình với giá {0:N0} $");
    public static readonly ContentText CardUnlockStory = new ContentText("CARD_UNLOCK_STORY", "Nhận miễn phí khi tiến triển cốt truyện");

    // Battle intro title (GameController)
    public static readonly ContentText BattleVersus = new ContentText("BATTLE_VERSUS", "{0}\n{1} vs {2}");
}
