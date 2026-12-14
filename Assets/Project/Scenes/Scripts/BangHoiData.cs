using UnityEngine;

/// <summary>
/// Master table entry for a gang / society (Bang Hội).
/// Referenced by <see cref="CharacterData"/>.
/// </summary>
[CreateAssetMenu(fileName = "BangHoi_", menuName = "ScriptableObjects/BangHoiData", order = 2)]
public class BangHoiData : ScriptableObject
{
    [SerializeField] private string m_id;
    [SerializeField] private string m_displayName;
    [SerializeField, TextArea(1, 3)] private string m_note;

    public string Id => m_id;
    public string DisplayName => m_displayName;
    public string Note => m_note;

    public void Configure(string id, string displayName, string note = "")
    {
        m_id = id;
        m_displayName = displayName;
        m_note = note;
    }
}
