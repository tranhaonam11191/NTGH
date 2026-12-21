using System;
using System.Collections.Generic;
using UnityEngine;

namespace NTGH.UI
{
    [Serializable]
    public class SelectableItemEntry
    {
        [SerializeField] private string m_id;
        [SerializeField] private string m_displayName;
        [SerializeField] private string m_subtitle;
        [SerializeField] private string m_groupLabel;
        [SerializeField] private Sprite m_previewSprite;
        [SerializeField] private CustomizeUnlockMethod m_unlockMethod = CustomizeUnlockMethod.Gold;
        [SerializeField] private int m_priceGold;
        [SerializeField] private int m_adsRequired = 1;
        [SerializeField] private string m_payload;
        [Tooltip("Chỉ số chiến đấu: vũ khí = +Công, outfit = +HP. 0 = suy ra từ id/subtitle (cũ).")]
        [SerializeField, Min(0)] private int m_statValue;

        [Header("Weapon")]
        [Tooltip("Giây cộng thêm vào khoảng cách giữa 2 đòn đánh của địch khi địch cầm vũ khí này (vũ khí nặng đánh chậm hơn). Không ảnh hưởng player. 0 = mặc định theo id (Katana 1, MaLoan 2, còn lại 1).")]
        [SerializeField, Min(0f)] private float m_weaponAttackIntervalBonus;
        [Tooltip("Hướng mũi vũ khí trong ảnh, tính bằng độ (0 = sang phải, 45 = chéo lên phải, 90 = lên trên). Dùng để xoay mũi về phía đối thủ khi bay.")]
        [SerializeField] private float m_weaponTipAngle = 45f;

        public string Id => m_id;
        public int StatValue => m_statValue;
        public float WeaponAttackIntervalBonus => m_weaponAttackIntervalBonus > 0f ? m_weaponAttackIntervalBonus : (HasId("maloan") ? 2f : 1f);

        public float WeaponTipAngle => m_weaponTipAngle;

        private bool HasId(string part)
        {
            return !string.IsNullOrEmpty(m_id) && m_id.ToLowerInvariant().Contains(part);
        }
        // Shown text in the current language (Items table: ITEM_<id>_NAME / _SUB / _GROUP).
        public string DisplayName => LocalizedContent.Get(LocalizedContent.ItemKey(m_id, "NAME"), m_displayName);
        public string Subtitle => LocalizedContent.Get(LocalizedContent.ItemKey(m_id, "SUB"), m_subtitle);
        public string GroupLabel => LocalizedContent.Get(LocalizedContent.ItemKey(m_id, "GROUP"), m_groupLabel);
        /// <summary>Vietnamese subtitle as authored, for parsing stats out of it.</summary>
        public string SourceSubtitle => m_subtitle;
        public Sprite PreviewSprite => m_previewSprite;
        public CustomizeUnlockMethod UnlockMethod => NTGH.Economy.CurrencyConfig.GetUnlockMethod(m_id, m_unlockMethod);
        public int PriceGold => NTGH.Economy.CurrencyConfig.GetItemPrice(m_id, Mathf.Max(0, m_priceGold));
        public int AdsRequired => NTGH.Economy.CurrencyConfig.GetAdsRequired(m_id, Mathf.Max(1, m_adsRequired));
        public string Payload => m_payload;

        public SelectableItemEntry() { }

        public SelectableItemEntry(
            string id,
            string displayName,
            string subtitle,
            Sprite previewSprite,
            CustomizeUnlockMethod unlockMethod,
            int priceGold = 0,
            int adsRequired = 1,
            string groupLabel = "",
            string payload = "")
        {
            m_id = id;
            m_displayName = displayName;
            m_subtitle = subtitle;
            m_previewSprite = previewSprite;
            m_unlockMethod = unlockMethod;
            m_priceGold = Mathf.Max(0, priceGold);
            m_adsRequired = Mathf.Max(1, adsRequired);
            m_groupLabel = groupLabel ?? string.Empty;
            m_payload = payload ?? string.Empty;
        }
    }

    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "NTGH/UI/Item Catalog")]
    public class ItemCatalogSO : ScriptableObject
    {
        [Header("Popup Labels")]
        [SerializeField] private string m_defaultLabel = "CHỌN VẬT PHẨM";
        [SerializeField] private string m_equipActionLabel = "CHỌN";
        [SerializeField] private string m_equippedStatusLabel = "ĐANG DÙNG";

        [Header("Items")]
        [SerializeField] private List<SelectableItemEntry> m_items = new List<SelectableItemEntry>();

        public string DefaultLabel => LocalizedContent.Get(LocalizedContent.CatalogKey(name, "DEFAULT"), m_defaultLabel);
        public string EquipActionLabel => LocalizedContent.Get(LocalizedContent.CatalogKey(name, "EQUIP"), m_equipActionLabel);
        public string EquippedStatusLabel => LocalizedContent.Get(LocalizedContent.CatalogKey(name, "EQUIPPED"), m_equippedStatusLabel);
        public IReadOnlyList<SelectableItemEntry> Items => m_items;

        public void Configure(
            string defaultLabel,
            string equipActionLabel,
            string equippedStatusLabel,
            List<SelectableItemEntry> items)
        {
            m_defaultLabel = defaultLabel;
            m_equipActionLabel = equipActionLabel;
            m_equippedStatusLabel = equippedStatusLabel;
            m_items = items ?? new List<SelectableItemEntry>();
        }
    }
}
