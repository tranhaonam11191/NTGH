using UnityEngine;

/// <summary>
/// TextMeshPro text set from code with a <see cref="LocalizedKey"/> and format arguments,
/// e.g. <c>SetText(LocalizedKey.LEVEL_NUMBER_FORMAT, level)</c>. Re-formats when the language changes.
/// </summary>
public class LocalizedKeyText : LocalizedTMproText
{
    bool m_HasKey;
    LocalizedKey m_Key;
    object[] m_Args;

    public void SetText(LocalizedKey key, params object[] args)
    {
        m_HasKey = true;
        m_Key = key;
        m_Args = args;
        Refresh();
    }

    public override void Refresh()
    {
        if (!m_HasKey)
        {
            base.Refresh();
            return;
        }

        if (Text != null)
            Text.text = Localizes.Format(m_Key, m_Args);
    }
}
