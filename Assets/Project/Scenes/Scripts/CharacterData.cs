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

    [Header("Battle Pacing (Enemy)")]
    [Tooltip("Thời gian hồi chiêu: số giây giữa 2 đòn khi nhân vật này là địch. 0 = theo màn. " +
             "Nếu màn cũng đặt chu kỳ riêng thì lấy số nhanh hơn.")]
    [Min(0f)] public float attackInterval;

    [Header("Bang Hội & Chức Vụ")]
    [SerializeField] private BangHoiData m_bangHoi;
    [SerializeField] private ChucVuData m_chucVu;

    [Header("Teammate Card – Identity (để trống Id nếu nhân vật không có thẻ)")]
    [SerializeField] private string m_id;
    [SerializeField] private string m_displayName;
    [Tooltip("Teammate: nhận được thì đưa vào đội hình được. Enemy: thẻ địch, nhận vào bộ sưu tập nhưng không đưa vào đội hình được.")]
    [SerializeField] private TeammateCardRole m_role = TeammateCardRole.Teammate;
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
    [Tooltip("Nhân vật chính (Đầu Bự): có sẵn từ đầu game, không vào đội hình; trang phục theo hệ cấp, chỉ để làm đẹp ở Home (từ 1.7.0).")]
    [SerializeField] private bool m_isMainHero;
    [Tooltip("Trang phục của nhân vật (kéo OutfitData vào). Mục đầu là trang phục mặc định, có sẵn khi sở hữu thẻ. " +
             "Để trống thì không đặt ra Home được. Mua ở nút TRANG PHỤC trên Home khi nhân vật đang đứng ở Home.")]
    [SerializeField] private List<OutfitData> m_outfits = new List<OutfitData>();

    [Header("Teammate Card – Combat Effect")]
    [Tooltip("Attack: +X Công. Defender: giảm X sát thương mỗi đòn địch. " +
             "HealOnMatch: hồi tối thiểu X máu mỗi lần ăn ô. HealOverTime: hồi X máu mỗi chu kỳ. ManaBoost: +X mana mỗi lần tích mana.")]
    [SerializeField, Min(0)] private int m_effectValue = 10;
    [Tooltip("HealOnMatch: hồi tối đa (ngẫu nhiên trong [effectValue, giá trị này]) mỗi lần ăn ô.")]
    [SerializeField, Min(0)] private int m_effectValueMax;
    [Tooltip("HealOverTime: số giây giữa hai lần hồi máu.")]
    [SerializeField, Min(0.5f)] private float m_healIntervalSeconds = 5f;

    [Tooltip("Thủ của thẻ: khi ra trận, giảm thêm X sát thương mỗi đòn nhận vào (mọi loại thẻ, cộng dồn với hiệu ứng Defender).")]
    [SerializeField, Min(0)] private int m_cardDefense;

    [Header("Special Move (Mana)")]
    [Tooltip("Số kiếm khi đầy mana tung chiêu. 0 = lấy theo thẻ liên kết (linkedCard), nếu không có thì 3.")]
    [SerializeField, Min(0)] private int m_specialSwordCount;
    [Tooltip("Hệ số sát thương mỗi kiếm (× Công, sau đó trừ Thủ). 0 = theo thẻ liên kết, nếu không có thì 1.")]
    [SerializeField, Min(0f)] private float m_specialDamageMultiplier;
    [Tooltip("Ảnh nhân vật đang tung chiêu (nền trong suốt). Trống = theo thẻ liên kết, cuối cùng dùng avatar thẻ.")]
    [SerializeField] private Sprite m_specialMoveArt;

    [Header("Fighter (1.7.0)")]
    [Tooltip("4 pose 2D (1024x1024, quay sang phải, chân y=990). Trống = theo thẻ liên kết (linkedCard); cuối cùng không có thì trận dùng ảnh thẻ.")]
    [SerializeField] private Sprite m_fighterIdle;
    [SerializeField] private Sprite m_fighterAttack;
    [SerializeField] private Sprite m_fighterSpecial;
    [SerializeField] private Sprite m_fighterHurt;
    [Tooltip("Đòn riêng của nhân vật. Trong trận, đòn thường chọn ngẫu nhiên giữa attack và attack2. Trống = chỉ dùng attack.")]
    [SerializeField] private Sprite m_fighterAttack2;
    [Tooltip("Kiểu di chuyển của đòn riêng: Combo = đấm liên hoàn, Leap = bay người, Spin = xoay người, Rise = móc hất.")]
    [SerializeField] private NTGH.Battle.FighterMove m_fighterAttack2Move;
    [Tooltip("Màu hào quang khi tung chiêu đặc biệt.")]
    [SerializeField] private Color m_fighterAuraColor = new Color(1f, 0.5f, 0.1f, 1f);
    [Tooltip("Quãng lao tới khi đánh thường (px ở thang ảnh 1024). 0 = mặc định.")]
    [SerializeField, Min(0f)] private float m_fighterAttackDash;
    [Tooltip("Quãng lao tới khi đánh chiêu đặc biệt (px ở thang ảnh 1024). 0 = mặc định.")]
    [SerializeField, Min(0f)] private float m_fighterSpecialDash;
    [Tooltip("Quãng lao tới khi đánh đòn riêng (px ở thang ảnh 1024). 0 = mặc định.")]
    [SerializeField, Min(0f)] private float m_fighterAttack2Dash;

    [Header("Teammate Card – Unlock")]
    [Tooltip("Story: chỉ nhận qua cốt truyện (thoại tặng thẻ, thẻ intro, thẻ hỗ trợ của địch gặp lần đầu). " +
             "Shop: mở bằng vàng hoặc quảng cáo trong ĐỘI HÌNH, không bao giờ được đặt vào cốt truyện.")]
    [SerializeField] private TeammateUnlockSource m_unlockSource = TeammateUnlockSource.Story;
    [Tooltip("Chỉ dùng cho thẻ Shop: Gold = mua bằng vàng, WatchAd = xem quảng cáo, Free = nhận miễn phí.")]
    [SerializeField] private CustomizeUnlockMethod m_unlockMethod = CustomizeUnlockMethod.Gold;
    [Tooltip("Chỉ dùng cho thẻ Shop mở bằng vàng.")]
    [SerializeField, Min(0)] private int m_priceGold = 300;
    [Tooltip("Chỉ dùng cho thẻ Shop mở bằng quảng cáo: số lần xem.")]
    [SerializeField, Min(1)] private int m_adsRequired = 1;
    [SerializeField] private bool m_unlockedByDefault;
    [Tooltip("Thẻ được mở khóa cùng lúc với thẻ này (cốt truyện, shop, và bù cho save cũ đã có thẻ này).")]
    [SerializeField] private List<CharacterData> m_unlockWithCards = new List<CharacterData>();

    /// <summary>True when this asset carries its own teammate card (has a card Id).</summary>
    public bool IsTeammateCard => !string.IsNullOrEmpty(m_id);
    /// <summary>The teammate card that is this character: itself when it has a card, else <see cref="linkedCard"/>.</summary>
    public CharacterData Card => IsTeammateCard ? this : (linkedCard != null && linkedCard.IsTeammateCard ? linkedCard : null);

    public string Id => m_id;
    public BangHoiData BangHoi => m_bangHoi;
    public ChucVuData ChucVu => m_chucVu;
    public string BangHoiName => m_bangHoi != null ? m_bangHoi.DisplayName : string.Empty;
    public string ChucVuName => m_chucVu != null ? m_chucVu.DisplayName : string.Empty;
    /// <summary>Card name in the current language (Names table). Use <see cref="SourceDisplayName"/> to match or save data.</summary>
    public string DisplayName => LocalizedContent.Name(m_displayName);
    /// <summary>Vietnamese card name as authored: the stable value for lookups, never shown as is.</summary>
    public string SourceDisplayName => m_displayName;
    public TeammateCardRole Role => m_role;
    /// <summary>Enemy cards are collected but can never join the player's squad.</summary>
    public bool IsEnemyCard => m_role == TeammateCardRole.Enemy;
    /// <summary>True when the player may put this card in their squad once owned.</summary>
    public bool CanJoinSquad => IsTeammateCard && !m_isMainHero && !IsEnemyCard;
    public TeammateCardType CardType => m_cardType;
    public string Description => LocalizedField(FieldDescription, m_description);
    public string Title => LocalizedField(FieldTitle, m_title);
    public string Faction => LocalizedField(FieldFaction, m_faction);
    public string Detail => LocalizedField(FieldDetail, m_detail);
    public string SkillDetail => LocalizedField(FieldSkillDetail, m_skillDetail);

    // Characters table keys: CHAR_<Id or asset name>_<field>. Exported by NTGH > Localization > Content.
    public const string FieldDescription = "DESC";
    public const string FieldTitle = "TITLE";
    public const string FieldFaction = "FACTION";
    public const string FieldDetail = "DETAIL";
    public const string FieldSkillDetail = "SKILL";

    /// <summary>Key prefix source: the card Id, or the asset name for characters without a card.</summary>
    public string ContentId => string.IsNullOrEmpty(m_id) ? name : m_id;

    string LocalizedField(string field, string source) =>
        LocalizedContent.Get(LocalizedContent.CharacterKey(ContentId, field), source);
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
    /// <summary>Passive Thủ every card brings to its side, whatever its type.</summary>
    public int CardDefense => Mathf.Max(0, m_cardDefense);
    /// <summary>Damage this card blocks per hit: <see cref="CardDefense"/> plus the Defender effect.</summary>
    public int DamageReduction => CardDefense + (m_cardType == TeammateCardType.Defender ? EffectValue : 0);
    public TeammateUnlockSource UnlockSource => m_unlockSource;
    /// <summary>Opened with gold or ads in the squad popup; never part of the story.</summary>
    public bool IsShopCard => IsTeammateCard && m_unlockSource == TeammateUnlockSource.Shop && !m_isMainHero && !m_unlockedByDefault;
    public CustomizeUnlockMethod UnlockMethod => m_unlockMethod;
    public int PriceGold => NTGH.Economy.CurrencyConfig.GetItemPrice(m_id, Mathf.Max(0, m_priceGold));
    public int AdsRequired => Mathf.Max(1, m_adsRequired);
    public bool UnlockedByDefault => m_unlockedByDefault;
    /// <summary>Companion cards unlocked together with this card. See <see cref="TeammateCompanionUnlock"/>.</summary>
    public IReadOnlyList<CharacterData> UnlockWithCards => m_unlockWithCards;

    CharacterData SpecialFallback => linkedCard != null && linkedCard != this ? linkedCard : null;
    /// <summary>Swords thrown by the special move: own value, else the linked card's, else the default.</summary>
    public int SpecialSwordCount =>
        m_specialSwordCount > 0 ? m_specialSwordCount
        : SpecialFallback != null && SpecialFallback.m_specialSwordCount > 0 ? SpecialFallback.m_specialSwordCount
        : BattleBalance.DefaultSpecialSwords;
    /// <summary>Damage multiplier per special sword (× Công): own value, else the linked card's, else the default.</summary>
    public float SpecialDamageMultiplier =>
        m_specialDamageMultiplier > 0f ? m_specialDamageMultiplier
        : SpecialFallback != null && SpecialFallback.m_specialDamageMultiplier > 0f ? SpecialFallback.m_specialDamageMultiplier
        : BattleBalance.DefaultSpecialDamageMultiplier;
    /// <summary>Cut-in art: own, else the linked card's, else the card avatar (may be null).</summary>
    public Sprite SpecialMoveArt =>
        m_specialMoveArt != null ? m_specialMoveArt
        : SpecialFallback != null && SpecialFallback.m_specialMoveArt != null ? SpecialFallback.m_specialMoveArt
        : m_avatar != null ? m_avatar
        : SpecialFallback != null ? SpecialFallback.m_avatar : null;

    /// <summary>True when this character (or its linked card) has at least an idle fighter pose.</summary>
    public bool HasFighterArt => FighterPoses != null;
    public Color FighterAuraColor => m_fighterAuraColor;
    /// <summary>Attack dash in 1024-px art scale (0 = default).</summary>
    public float FighterAttackDash => m_fighterAttackDash > 0f ? m_fighterAttackDash : (SpecialFallback != null ? SpecialFallback.m_fighterAttackDash : 0f);
    /// <summary>Special dash in 1024-px art scale (0 = default).</summary>
    public float FighterSpecialDash => m_fighterSpecialDash > 0f ? m_fighterSpecialDash : (SpecialFallback != null ? SpecialFallback.m_fighterSpecialDash : 0f);
    const float DefaultAttack2Dash = 220f;
    /// <summary>The asset whose fighter art is used: this one, or its linked card when it has no idle pose.</summary>
    CharacterData FighterSource => m_fighterIdle == null && SpecialFallback != null ? SpecialFallback : this;
    public NTGH.Battle.FighterMove FighterAttack2Move => FighterSource.m_fighterAttack2Move;
    /// <summary>Signature attack dash in 1024-px art scale.</summary>
    public float FighterAttack2Dash => FighterSource.m_fighterAttack2Dash > 0f ? FighterSource.m_fighterAttack2Dash : DefaultAttack2Dash;
    /// <summary>Fighter poses: own sprites, else the linked card's, else null.</summary>
    public NTGH.Battle.FighterPoseSet FighterPoses
    {
        get
        {
            if (m_fighterIdle != null)
                return new NTGH.Battle.FighterPoseSet(m_fighterIdle, m_fighterAttack, m_fighterSpecial, m_fighterHurt, m_fighterAttack2);
            CharacterData fb = SpecialFallback;
            return fb != null && fb.m_fighterIdle != null
                ? new NTGH.Battle.FighterPoseSet(fb.m_fighterIdle, fb.m_fighterAttack, fb.m_fighterSpecial, fb.m_fighterHurt, fb.m_fighterAttack2)
                : null;
        }
    }

    string HealRangeText => EffectValueMax > EffectValue ? $"{EffectValue}-{EffectValueMax}" : EffectValue.ToString();

    public string GetStatShortText()
    {
        switch (m_cardType)
        {
            case TeammateCardType.Attack: return ContentTexts.CardStatAttack.Format(EffectValue);
            case TeammateCardType.HealOnMatch: return ContentTexts.CardStatHealOnMatch.Format(HealRangeText);
            case TeammateCardType.HealOverTime: return ContentTexts.CardStatHealOverTime.Format(EffectValue, HealIntervalSeconds);
            case TeammateCardType.ManaBoost: return ContentTexts.CardStatMana.Format(EffectValue);
            default: return ContentTexts.CardStatDefense.Format(DamageReduction);
        }
    }

    /// <summary>Extra Thủ shown next to the main effect (Defender cards already fold it into theirs).</summary>
    bool ShowsCardDefense => CardDefense > 0 && m_cardType != TeammateCardType.Defender;

    public string GetEffectSummary()
    {
        string summary = GetMainEffectSummary();
        return ShowsCardDefense ? ContentTexts.CardEffectWithDefense.Format(summary, CardDefense) : summary;
    }

    string GetMainEffectSummary()
    {
        switch (m_cardType)
        {
            case TeammateCardType.Attack: return ContentTexts.CardEffectAttack.Format(EffectValue);
            case TeammateCardType.HealOnMatch: return ContentTexts.CardEffectHealOnMatch.Format(HealRangeText);
            case TeammateCardType.HealOverTime: return ContentTexts.CardEffectHealOverTime.Format(EffectValue, HealIntervalSeconds);
            case TeammateCardType.ManaBoost: return ContentTexts.CardEffectMana.Format(EffectValue);
            default: return ContentTexts.CardEffectDefense.Format(DamageReduction);
        }
    }

    public string GetCardTypeDisplayName()
    {
        switch (m_cardType)
        {
            case TeammateCardType.Attack: return ContentTexts.CardTypeAttack.Get();
            case TeammateCardType.HealOnMatch:
            case TeammateCardType.HealOverTime: return ContentTexts.CardTypeHeal.Get();
            case TeammateCardType.ManaBoost: return ContentTexts.CardTypeMana.Get();
            default: return ContentTexts.CardTypeDefense.Get();
        }
    }

    public string GetDetailText()
    {
        if (!string.IsNullOrWhiteSpace(m_detail))
        {
            return Detail;
        }
        return !string.IsNullOrWhiteSpace(m_description)
            ? Description
            : ContentTexts.CardDetailMissing.Get();
    }

    public string GetSkillDetailText()
    {
        string skill = GetMainSkillDetailText();
        return CardDefense > 0 ? ContentTexts.CardSkillWithDefense.Format(skill, CardDefense) : skill;
    }

    string GetMainSkillDetailText()
    {
        if (!string.IsNullOrWhiteSpace(m_skillDetail))
        {
            return SkillDetail;
        }

        switch (m_cardType)
        {
            case TeammateCardType.Attack:
                return ContentTexts.CardSkillAttack.Format(EffectValue);
            case TeammateCardType.HealOnMatch:
                return ContentTexts.CardSkillHealOnMatch.Format(HealRangeText);
            case TeammateCardType.HealOverTime:
                return ContentTexts.CardSkillHealOverTime.Format(EffectValue, HealIntervalSeconds);
            case TeammateCardType.ManaBoost:
                return ContentTexts.CardSkillMana.Format(EffectValue);
            default:
                return ContentTexts.CardSkillDefense.Format(EffectValue);
        }
    }

    public string GetUnlockSourceText()
    {
        if (m_isMainHero)
        {
            return ContentTexts.CardUnlockMainHero.Get();
        }
        if (IsEnemyCard)
        {
            return ContentTexts.CardUnlockEnemy.Get();
        }
        if (m_unlockedByDefault)
        {
            return ContentTexts.CardUnlockDefault.Get();
        }
        if (IsShopCard)
        {
            switch (m_unlockMethod)
            {
                case CustomizeUnlockMethod.WatchAd:
                    return ContentTexts.CardUnlockAds.Format(AdsRequired);
                case CustomizeUnlockMethod.Free:
                    return ContentTexts.CardUnlockFree.Get();
                default:
                    return PriceGold > 0
                        ? ContentTexts.CardUnlockGold.Format(PriceGold)
                        : ContentTexts.CardUnlockFree.Get();
            }
        }
        return ContentTexts.CardUnlockStory.Get();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (IsTeammateCard && IsEnemyCard && m_unlockSource == TeammateUnlockSource.Shop)
        {
            Debug.LogWarning($"[CharacterData] '{name}' là thẻ địch (Enemy) nhưng nguồn mở là Shop. Thẻ địch chỉ nhận qua cốt truyện, đổi nguồn mở về Story.", this);
        }
    }
#endif

    public void SetBangHoiChucVu(BangHoiData bangHoi, ChucVuData chucVu)
    {
        m_bangHoi = bangHoi;
        m_chucVu = chucVu;
    }

    public void ConfigureCard(
        string id,
        string displayName,
        TeammateCardType cardType,
        Sprite avatar,
        int effectValue,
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
        m_unlockedByDefault = unlockedByDefault;
        m_description = description;
        if (title != null) m_title = title;
        if (faction != null) m_faction = faction;
        if (detail != null) m_detail = detail;
        if (skillDetail != null) m_skillDetail = skillDetail;
    }
}
