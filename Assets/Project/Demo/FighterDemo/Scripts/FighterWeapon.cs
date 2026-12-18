using System;
using UnityEngine;

namespace NTGH.Demo
{
    /// <summary>A purchasable weapon shown as a separate sprite in the fighter's hand.</summary>
    [Serializable]
    public class FighterWeapon
    {
        [SerializeField] private string m_name;
        [SerializeField] private Sprite m_sprite;
        [SerializeField] private Color m_slashColor = Color.white;
        [SerializeField] private int m_bonusDamage;

        public string Name => m_name;
        public Sprite Sprite => m_sprite;
        public Color SlashColor => m_slashColor;
        public int BonusDamage => m_bonusDamage;
    }
}
