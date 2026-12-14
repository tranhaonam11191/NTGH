using UnityEngine;

/// <summary>
/// Master table entry for a rank / position (Chức Vụ).
/// Referenced by <see cref="CharacterData"/>.
/// </summary>
[CreateAssetMenu(fileName = "ChucVu_", menuName = "ScriptableObjects/ChucVuData", order = 3)]
public class ChucVuData : ScriptableObject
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
