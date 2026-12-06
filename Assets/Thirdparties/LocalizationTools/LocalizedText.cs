using UnityEngine;
using UnityEngine.UI;

/// <summary>Legacy uGUI Text version of <see cref="LocalizedTMproText"/>.</summary>
[RequireComponent(typeof(Text))]
public class LocalizedText : LocalizeElements
{
    [SerializeField] string m_Id;

    Text m_Text;

    public override void Refresh()
    {
        if (m_Text == null)
            m_Text = GetComponent<Text>();

        if (m_Text != null && !string.IsNullOrEmpty(m_Id))
            m_Text.text = Localizes.GetString(m_Id);
    }
}
