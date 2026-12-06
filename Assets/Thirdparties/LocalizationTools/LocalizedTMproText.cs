using TMPro;
using UnityEngine;

/// <summary>Sets a TextMeshPro text from a LocalizedData id.</summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedTMproText : LocalizeElements
{
    [SerializeField] string m_Id;

    protected TMP_Text m_Text;

    public string Id => m_Id;

    protected TMP_Text Text
    {
        get
        {
            if (m_Text == null)
                m_Text = GetComponent<TMP_Text>();
            return m_Text;
        }
    }

    public void SetId(string id)
    {
        m_Id = id;

        // Editor builders call this outside Play Mode: don't touch the save there.
        if (Application.isPlaying)
            Refresh();
    }

    public void SetId(LocalizedKey key)
    {
        SetId(key.ToString());
    }

    public override void Refresh()
    {
        if (Text != null && !string.IsNullOrEmpty(m_Id))
            Text.text = Localizes.GetString(m_Id);
    }
}
