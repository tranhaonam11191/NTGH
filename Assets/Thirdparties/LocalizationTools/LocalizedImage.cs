using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Swaps an Image sprite per language (for art with baked-in text).</summary>
[RequireComponent(typeof(Image))]
public class LocalizedImage : LocalizeElements
{
    [Serializable]
    public struct LanguageSprite
    {
        public string language;
        public Sprite sprite;
    }

    [SerializeField] LanguageSprite[] m_Sprites;
    [Tooltip("Used when the current language has no sprite.")]
    [SerializeField] Sprite m_FallbackSprite;
    [SerializeField] bool m_SetNativeSize = true;

    Image m_Image;

    public override void Refresh()
    {
        if (m_Image == null)
            m_Image = GetComponent<Image>();

        if (m_Image == null)
            return;

        string language = Localizes.CurrentLanguage();
        Sprite sprite = m_FallbackSprite;

        if (m_Sprites != null)
        {
            for (int i = 0; i < m_Sprites.Length; i++)
            {
                if (m_Sprites[i].sprite != null
                    && string.Equals(m_Sprites[i].language, language, StringComparison.OrdinalIgnoreCase))
                {
                    sprite = m_Sprites[i].sprite;
                    break;
                }
            }
        }

        if (sprite == null)
            return;

        m_Image.sprite = sprite;
        if (m_SetNativeSize)
            m_Image.SetNativeSize();
    }
}
