using System;
using UnityEngine;

namespace NTGH.Demo
{
    /// <summary>Where the weapon grip sits on a pose image (pixels, y from top) and how it rotates.</summary>
    [Serializable]
    public class WeaponSocket
    {
        [SerializeField] private Vector2 m_gripPx;
        [SerializeField] private float m_angle;
        [SerializeField] private float m_swingTo;
        [SerializeField] private bool m_hasSwing;

        public Vector2 GripPx => m_gripPx;
        public float Angle => m_angle;
        public float SwingTo => m_swingTo;
        public bool HasSwing => m_hasSwing;

        public WeaponSocket() { }

        public WeaponSocket(Vector2 gripPx, float angle, float swingTo = 0f, bool hasSwing = false)
        {
            m_gripPx = gripPx;
            m_angle = angle;
            m_swingTo = swingTo;
            m_hasSwing = hasSwing;
        }
    }
}
