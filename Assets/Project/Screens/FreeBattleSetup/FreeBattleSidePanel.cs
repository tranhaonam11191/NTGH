using NTGH.Teammates;
using NTGH.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// One half of the free battle setup screen (ĐỐI THỦ on top, PHE TA below): header with quick buttons,
    /// the fighter, the team totals and the 4 card slots.
    /// </summary>
    [DisallowMultipleComponent]
    public class FreeBattleSidePanel : MonoBehaviour
    {
        [SerializeField] private bool m_isEnemy;

        [Header("Header")]
        [SerializeField] private TextMeshProUGUI m_txtHeader;
        [SerializeField] private Button m_btnQuick;
        [SerializeField] private Button m_btnClear;

        [Header("Fighter")]
        [SerializeField] private Button m_btnFighter;
        [SerializeField] private Image m_imgFighter;
        [SerializeField] private GameObject m_fighterEmpty;
        [SerializeField] private TextMeshProUGUI m_txtFighterName;
        [SerializeField] private TextMeshProUGUI m_txtFighterBase;

        [Header("Equipment (player only)")]
        [SerializeField] private GameObject m_equipmentRoot;
        [SerializeField] private Image m_imgWeapon;
        [SerializeField] private TextMeshProUGUI m_txtWeapon;
        [SerializeField] private Image m_imgOutfit;
        [SerializeField] private TextMeshProUGUI m_txtOutfit;

        [Header("Team totals")]
        [SerializeField] private TextMeshProUGUI m_txtHealth;
        [SerializeField] private TextMeshProUGUI m_txtAttack;
        [SerializeField] private TextMeshProUGUI m_txtDefense;
        [SerializeField] private TextMeshProUGUI m_txtHeal;

        [Header("Cards")]
        [SerializeField] private FreeBattleCardSlot[] m_slots = new FreeBattleCardSlot[TeammateCardDatabaseSO.MaxSquadSlots];

        public bool IsEnemy => m_isEnemy;
        public Button QuickButton => m_btnQuick;
        public Button ClearButton => m_btnClear;
        public Button FighterButton => m_btnFighter;
        public FreeBattleCardSlot[] Slots => m_slots;

        public void Refresh(FreeBattleSetup setup)
        {
            if (setup == null) return;
            var side = setup.GetSide(m_isEnemy);
            string label = m_isEnemy ? UITexts.SideEnemy.Get() : UITexts.SideAlly.Get();
            if (m_txtHeader != null) m_txtHeader.text = $"{label} ({side.CardCount}/{TeammateCardDatabaseSO.MaxSquadSlots})";

            RefreshFighter(side.Fighter);
            if (!m_isEnemy) RefreshEquipment(setup);

            var stats = setup.ComputeStats(m_isEnemy);
            bool hasFighter = side.Fighter != null;
            SetText(m_txtHealth, hasFighter ? stats.Health.ToString() : "-");
            SetText(m_txtAttack, hasFighter ? stats.Attack.ToString() : "-");
            SetText(m_txtDefense, hasFighter ? (stats.DamageReduction > 0 ? "-" + stats.DamageReduction : "0") : "-");
            SetText(m_txtHeal, hasFighter ? stats.HealText : "-");

            for (int i = 0; i < m_slots.Length; i++)
            {
                if (m_slots[i] == null) continue;
                // Prefabs authored with 4 slots: hide the ones beyond MaxSquadSlots (1.7.0).
                bool active = i < side.Cards.Length;
                m_slots[i].gameObject.SetActive(active);
                if (active) m_slots[i].Bind(side.Cards[i], setup.Database);
            }
        }

        void RefreshFighter(CharacterData fighter)
        {
            bool has = fighter != null && fighter.Character != null;
            if (m_imgFighter != null)
            {
                m_imgFighter.enabled = has && fighter.Character.avatar != null;
                if (has) m_imgFighter.sprite = fighter.Character.avatar;
            }
            if (m_fighterEmpty != null) m_fighterEmpty.SetActive(!has);
            SetText(m_txtFighterName, has ? fighter.Character.DisplayName.ToUpperInvariant() : (m_isEnemy ? UITexts.NoEnemyFighter.Get() : UITexts.PickFighter.Get()));
            SetText(m_txtFighterBase, has
                ? UITexts.FighterBaseStats.Format(fighter.Character.health, fighter.Character.attack)
                : UITexts.TapPortraitToPick.Get());
        }

        void RefreshEquipment(FreeBattleSetup setup)
        {
            if (m_equipmentRoot == null) return;
            var loadout = setup.BuildPlayerLoadout();
            m_equipmentRoot.SetActive(true);
            if (m_imgWeapon != null)
            {
                m_imgWeapon.enabled = loadout.WeaponIcon != null;
                m_imgWeapon.sprite = loadout.WeaponIcon;
            }
            // Weapons no longer add attack since 1.7.0: show the name only.
            SetText(m_txtWeapon, loadout.WeaponName);
            if (m_imgOutfit != null)
            {
                m_imgOutfit.enabled = loadout.OutfitIcon != null;
                m_imgOutfit.sprite = loadout.OutfitIcon;
            }
            // Outfits are cosmetic since 1.7.0: show the name, not an HP bonus.
            SetText(m_txtOutfit, loadout.OutfitName);
        }

        static void SetText(TextMeshProUGUI text, string value)
        {
            if (text != null) text.text = value;
        }

#if UNITY_EDITOR
        public void SetReferences(
            bool isEnemy,
            TextMeshProUGUI header, Button quick, Button clear,
            Button fighterButton, Image fighterImage, GameObject fighterEmpty,
            TextMeshProUGUI fighterName, TextMeshProUGUI fighterBase,
            GameObject equipmentRoot, Image weapon, TextMeshProUGUI weaponText, Image outfit, TextMeshProUGUI outfitText,
            TextMeshProUGUI health, TextMeshProUGUI attack, TextMeshProUGUI defense, TextMeshProUGUI heal,
            FreeBattleCardSlot[] slots)
        {
            m_isEnemy = isEnemy;
            m_txtHeader = header;
            m_btnQuick = quick;
            m_btnClear = clear;
            m_btnFighter = fighterButton;
            m_imgFighter = fighterImage;
            m_fighterEmpty = fighterEmpty;
            m_txtFighterName = fighterName;
            m_txtFighterBase = fighterBase;
            m_equipmentRoot = equipmentRoot;
            m_imgWeapon = weapon;
            m_txtWeapon = weaponText;
            m_imgOutfit = outfit;
            m_txtOutfit = outfitText;
            m_txtHealth = health;
            m_txtAttack = attack;
            m_txtDefense = defense;
            m_txtHeal = heal;
            m_slots = slots;
        }
#endif
    }
}
