using TMPro;
using UnityEngine;

namespace NTGH.FreeBattle
{
    /// <summary>The player's free battle level and EXP bar on the setup screen.</summary>
    [DisallowMultipleComponent]
    public class FreeBattleLevelView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_txtLevel;
        [SerializeField] private TextMeshProUGUI m_txtExp;
        [Tooltip("Thanh EXP: co giãn theo anchorMax.x.")]
        [SerializeField] private RectTransform m_fill;

        public void Refresh()
        {
            if (m_txtLevel != null) m_txtLevel.text = FreeBattleLevel.LevelText;
            if (m_txtExp != null) m_txtExp.text = FreeBattleLevel.ExpText;
            if (m_fill != null) m_fill.anchorMax = new Vector2(FreeBattleLevel.Progress, 1f);
        }
    }
}
