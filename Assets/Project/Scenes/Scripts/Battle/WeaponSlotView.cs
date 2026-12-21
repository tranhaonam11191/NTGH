using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Battle
{
    /// <summary>
    /// Shows the equipped weapon's icon under the health bar. The weapon never attacks on its own: it adds Công
    /// (and slows an enemy's attacks), and the player's match swords take its image.
    /// </summary>
    public class WeaponSlotView : MonoBehaviour
    {
        [SerializeField] Image m_icon;
        [Tooltip("Old cooldown ring, hidden since the weapon stopped attacking on its own.")]
        [SerializeField] Image m_cooldownRing;
        [Tooltip("Old cooldown text, cleared since the weapon stopped attacking on its own.")]
        [SerializeField] TextMeshProUGUI m_txtRemaining;

        public bool HasWeapon { get; private set; }

        /// <summary>Shows the icon, or hides the slot when there is no weapon.</summary>
        public void Setup(Sprite icon)
        {
            if (m_cooldownRing != null) m_cooldownRing.gameObject.SetActive(false);
            if (m_txtRemaining != null) m_txtRemaining.text = string.Empty;

            HasWeapon = icon != null;
            if (!HasWeapon)
            {
                SetEmpty();
                return;
            }
            gameObject.SetActive(true);
            if (m_icon != null)
            {
                m_icon.sprite = icon;
                m_icon.enabled = true;
            }
        }

        public void SetEmpty()
        {
            HasWeapon = false;
            gameObject.SetActive(false);
        }
    }
}
