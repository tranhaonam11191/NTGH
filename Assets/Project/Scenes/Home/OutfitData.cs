using UnityEngine;

/// <summary>One Đầu Bự outfit: shop/unlock data plus the full-body art shown on Home.</summary>
[CreateAssetMenu(fileName = "OutfitData", menuName = "NTGH/Outfit Data")]
public class OutfitData : ScriptableObject
{
    [Header("Info")]
    [SerializeField] private string m_outfitId;
    [SerializeField] private string m_displayName;
    [SerializeField] private string m_rankTitle;
    [SerializeField] private int m_priceGold;
    [SerializeField] private CustomizeUnlockMethod m_unlockMethod = CustomizeUnlockMethod.Gold;
    [SerializeField] private int m_adsRequired = 1;

    [Header("Bonus Stats")]
    [SerializeField] private int m_bonusHealth;
    [SerializeField] private int m_bonusDefence;

    [Header("Visuals")]
    [Tooltip("Ảnh nguyên con (đầu tới chân, nền trong suốt) đứng ở Home. Để trống thì dùng Preview Sprite.")]
    [SerializeField] private Sprite m_homeSprite;
    [Tooltip("Ảnh nhỏ trong thẻ chọn trang phục.")]
    [SerializeField] private Sprite m_previewSprite;

    public string OutfitId => m_outfitId;
    // Items table: OUTFIT_<id>_NAME / _RANK.
    public string DisplayName => LocalizedContent.Get(LocalizedContent.OutfitKey(m_outfitId, "NAME"), m_displayName);
    public string RankTitle => LocalizedContent.Get(LocalizedContent.OutfitKey(m_outfitId, "RANK"), m_rankTitle);
    public int PriceGold => NTGH.Economy.CurrencyConfig.GetItemPrice(m_outfitId, Mathf.Max(0, m_priceGold));
    public CustomizeUnlockMethod UnlockMethod => NTGH.Economy.CurrencyConfig.GetUnlockMethod(m_outfitId, m_unlockMethod);
    public int AdsRequired => NTGH.Economy.CurrencyConfig.GetAdsRequired(m_outfitId, Mathf.Max(1, m_adsRequired));
    public int BonusHealth => m_bonusHealth;
    public int BonusDefence => m_bonusDefence;
    public Sprite PreviewSprite => m_previewSprite != null ? m_previewSprite : m_homeSprite;
    public Sprite HomeSprite => m_homeSprite != null ? m_homeSprite : m_previewSprite;
}
