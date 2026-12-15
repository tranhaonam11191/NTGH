using TMPro;
using UnityEngine;

/// <summary>
/// Static TextMeshPro text from the <c>UI</c> content table. The Vietnamese source is stored on the component
/// (so the exporter can read it), the key is <c>UI_&lt;PREFAB&gt;_&lt;PATH&gt;</c>. Added by
/// NTGH &gt; Localization &gt; Content &gt; Localize Static Prefab Texts; refreshes on enable and on a language change.
/// Do not use it on a text that code also writes.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedContentTMP : LocalizeElements
{
    [SerializeField] string m_key;
    [SerializeField, TextArea] string m_source;

    TMP_Text m_text;

    public string Key => m_key;
    public string Source => m_source;

    public void Setup(string key, string source)
    {
        m_key = key;
        m_source = source;
    }

    public override void Refresh()
    {
        if (string.IsNullOrEmpty(m_key)) return;
        if (m_text == null) m_text = GetComponent<TMP_Text>();
        if (m_text != null) m_text.text = LocalizedContent.Get(m_key, m_source);
    }
}
