using System.Collections.Generic;
using NTGH.Teammates;
using UnityEngine;

/// <summary>
/// One character: battle stats/loadout (<see cref="Character"/>) and, when <see cref="Id"/> is set,
/// its teammate card (collection, squad, shop, Home display). Replaces the old TeammateCardSO.
/// </summary>
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CharacterData", order = 1)]
public class CharacterData : ScriptableObject
{
    public Character Character;

    [Tooltip("Nhân vật mang thẻ đồng đội đại diện cho nhân vật này (để trống nếu chính asset này có thẻ hoặc không có thẻ). " +
             "Dùng cho bản biến thể như boss/bị thương. Khi nhân vật này là kẻ địch của màn, người chơi không được mang thẻ này vào trận.")]
    public CharacterData linkedCard;

    [Header("Battle Support Loadout (Enemy / Preset)")]
    public string equippedWeaponId;
    public Sprite weaponIcon;
    [Min(0)] public int weaponBonusAttack;

    public string equippedOutfitId;
    public Sprite outfitIcon;
    [Min(0)] public int outfitBonusHealth;

    [Tooltip("Up to 4 teammate cards equipped by this character/enemy in battle.")]
    public List<CharacterData> equippedTeammates = new List<CharacterData>();

    [Header("Teammate Card – Identity (để trống Id nếu nhân vật không có thẻ)")]
    [SerializeField] private string m_id;
    [SerializeField] private string m_displayName;
    [SerializeField] private TeammateCardType m_cardType = TeammateCardType.Attack;
    [SerializeField, TextArea(2, 3)] private string m_description;

    [Header("Teammate Card – Detail Info")]
    [SerializeField] private string m_title;
    [SerializeField] private string m_faction;
    [SerializeField, TextArea(3, 6)] private string m_detail;
    [SerializeField, TextArea(2, 4)] private string m_skillDetail;

    [Header("Teammate Card – Portrait (Separate from Card Frame)")]
    [SerializeField] private Sprite m_avatar;

    [Header("Teammate Card – Home Display")]
    [Tooltip("Nhân vật chính (Đầu Bự): có sẵn từ đầu game, không vào đội hình; trang phục theo hệ cấp và cộng máu trong trận.")]
    [SerializeField] private bool m_isMainHero;
    [Tooltip("Trang phục của nhân vật (kéo OutfitData vào). Mục đầu là trang phục mặc định, có sẵn khi sở hữu thẻ. " +
             "Để trống thì không đặt ra Home được. Mua ở nút TRANG PHỤC trên Home khi nhân vật đang đứng ở Home.")]
    [SerializeField] private List<OutfitData> m_outfits = new List<OutfitData>();

    [Header("Teammate Card – Combat Effect")]
    [Tooltip("Attack: +X Công. Defender: giảm X sát thương mỗi đòn địch. " +
             "HealOnMatch: hồi tối thiểu X máu mỗi lần ăn ô. HealOverTime: hồi X máu mỗi chu kỳ.")]
    [SerializeField, Min(0)] private int m_effectValue = 10;
    [Tooltip("HealOnMatch: hồi tối đa (ngẫu nhiên trong [effectValue, giá trị này]) mỗi lần ăn ô.")]
    [SerializeField, Min(0)] private int m_effectValueMax;
    [Tooltip("HealOverTime: số giây giữa hai lần hồi máu.")]
    [SerializeField, Min(0.5f)] private float m_healIntervalSeconds = 5f;

    [Header("Teammate Card – Shop / Unlock")]
    [SerializeField, Min(0)] private int m_priceGold = 300;
    [SerializeField] private bool m_unlockedByDefault;
    [Tooltip("Thẻ độc quyền cốt truyện: ẩn khỏi shop khi chưa mở khóa, chỉ nhận qua kịch bản thoại.")]
    [SerializeField] private bool m_storyOnly;
    [Tooltip("Thẻ được mở khóa cùng lúc với thẻ này (cốt truyện, shop, và bù cho save cũ đã có thẻ này).")]
    [SerializeField] private List<CharacterData> m_unlockWithCards = new List<CharacterData>();

    /// <summary>True when this asset carries its own teammate card (has a card Id).</summary>
    public bool IsTeammateCard => !string.IsNullOrEmpty(m_id);
    /// <summary>The teammate card that is this character: itself when it has a card, else <see cref="linkedCard"/>.</summary>
    public CharacterData Card => IsTeammateCard ? this : (linkedCard != null && linkedCard.IsTeammateCard ? linkedCard : null);

    public string Id => m_id;
    public string DisplayName => m_displayName;
    public TeammateCardType CardType => m_cardType;
    public string Description => m_description;
    public string Title => m_title;
    public string Faction => m_faction;
    public string Detail => m_detail;
    public string SkillDetail => m_skillDetail;
    public Sprite Avatar => m_avatar;
    public bool IsMainHero => m_isMainHero;
    public IReadOnlyList<OutfitData> Outfits => m_outfits;
    /// <summary>Default outfit (first entry), or null when the card has none.</summary>
    public OutfitData DefaultOutfit => m_outfits != null && m_outfits.Count > 0 ? m_outfits[0] : null;
    /// <summary>True when the card has full-body art and can stand on Home.</summary>
    public bool HasHomeArt => DefaultOutfit != null && DefaultOutfit.HomeSprite != null;
    public int EffectValue => Mathf.Max(0, m_effectValue);
    /// <summary>Upper bound of the HealOnMatch roll (never below <see cref="EffectValue"/>).</summary>
    public int EffectValueMax => Mathf.Max(EffectValue, m_effectValueMax);
    public float HealIntervalSeconds => Mathf.Max(0.5f, m_healIntervalSeconds);
    public int PriceGold => NTGH.Economy.CurrencyConfig.GetItemPrice(m_id, Mathf.Max(0, m_priceGold));
    public bool UnlockedByDefault => m_unlockedByDefault;
    public bool StoryOnly => m_storyOnly;
    /// <summary>Companion cards unlocked together with this card. See <see cref="TeammateCompanionUnlock"/>.</summary>
    public IReadOnlyList<CharacterData> UnlockWithCards => m_unlockWithCards;

    string HealRangeText => EffectValueMax > EffectValue ? $"{EffectValue}-{EffectValueMax}" : EffectValue.ToString();

    public string GetStatShortText()
    {
        switch (m_cardType)
        {
            case TeammateCardType.Attack: return $"+{EffectValue} Công";
            case TeammateCardType.HealOnMatch: return $"+{HealRangeText} Máu/lượt";
            case TeammateCardType.HealOverTime: return $"+{EffectValue} Máu/{HealIntervalSeconds:0.#}s";
            default: return $"+{EffectValue} Thủ";
        }
    }

    public string GetEffectSummary()
    {
        switch (m_cardType)
        {
            case TeammateCardType.Attack: return $"Tăng +{EffectValue} Công";
            case TeammateCardType.HealOnMatch: return $"Hồi {HealRangeText} máu mỗi lần ăn ô";
            case TeammateCardType.HealOverTime: return $"Hồi {EffectValue} máu mỗi {HealIntervalSeconds:0.#} giây";
            default: return $"Giảm {EffectValue} sát thương mỗi đòn địch";
        }
    }

    public string GetCardTypeDisplayName()
    {
        switch (m_cardType)
        {
            case TeammateCardType.Attack: return "TẤN CÔNG";
            case TeammateCardType.HealOnMatch:
            case TeammateCardType.HealOverTime: return "HỒI MÁU";
            default: return "PHÒNG THỦ";
        }
    }

    public string GetDetailText()
    {
        if (!string.IsNullOrWhiteSpace(m_detail))
        {
            return m_detail;
        }
        return !string.IsNullOrWhiteSpace(m_description)
            ? m_description
            : "Chưa có thông tin chi tiết về đồng đội này.";
    }

    public string GetSkillDetailText()
    {
        if (!string.IsNullOrWhiteSpace(m_skillDetail))
        {
            return m_skillDetail;
        }

        switch (m_cardType)
        {
            case TeammateCardType.Attack:
                return $"Khi ra trận, bạn được cộng thêm +{EffectValue} Công. Mỗi lần ăn 3 ô gây sát thương bằng Công (ăn 4 ô ×1.5, ăn 5 ô ×2).";
            case TeammateCardType.HealOnMatch:
                return $"Khi ra trận, mỗi lần bạn ăn ô sẽ được hồi ngẫu nhiên {HealRangeText} máu.";
            case TeammateCardType.HealOverTime:
                return $"Khi ra trận, cứ mỗi {HealIntervalSeconds:0.#} giây bạn được hồi {EffectValue} máu.";
            default:
                return $"Khi ra trận ở hàng thủ, tự động che chắn và giảm {EffectValue} sát thương từ mỗi đòn tấn công của kẻ địch.";
        }
    }

    public string GetUnlockSourceText()
    {
        if (m_isMainHero)
        {
            return "Nhân vật chính, có sẵn từ đầu game";
        }
        if (m_unlockedByDefault)
        {
            return "Mở khóa mặc định ngay từ đầu";
        }
        if (m_storyOnly)
        {
            return "Thẻ độc quyền cốt truyện (nhận miễn phí khi tiến triển kịch bản)";
        }
        if (PriceGold <= 0)
        {
            return "Chiêu mộ miễn phí tại màn hình Đội Hình";
        }
        return $"Chiêu mộ tại màn hình Đội Hình với giá {PriceGold:N0} $";
    }

    public void ConfigureCard(
        string id,
        string displayName,
        TeammateCardType cardType,
        Sprite avatar,
        int effectValue,
        int priceGold,
        bool unlockedByDefault,
        string description,
        string title = null,
        string faction = null,
        string detail = null,
        string skillDetail = null)
    {
        m_id = id;
        m_displayName = displayName;
        m_cardType = cardType;
        m_avatar = avatar;
        m_effectValue = Mathf.Max(0, effectValue);
        m_priceGold = Mathf.Max(0, priceGold);
        m_unlockedByDefault = unlockedByDefault;
        m_description = description;
        if (title != null) m_title = title;
        if (faction != null) m_faction = faction;
        if (detail != null) m_detail = detail;
        if (skillDetail != null) m_skillDetail = skillDetail;
    }
}
