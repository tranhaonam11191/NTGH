using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class ContentStory
{
    public string content;

    public Sprite imgCharacter;
}

[Serializable]
public class Character
{
    [Tooltip("Tên tiếng Việt (dùng để tra cứu). Hiển thị bằng DisplayName, dịch qua bảng Names.")]
    public string Name;

    /// <summary>Name in the current language.</summary>
    public string DisplayName => LocalizedContent.Name(Name);

    public Sprite avatar;

    public int attack;

    public int health;

    public int defence;

    public bool isPlayer;
}

public class Conversation : MonoBehaviour
{
    [SerializeField] Image m_imgCharacter;

    [SerializeField] TextMeshProUGUI m_textContent;

    [SerializeField, Min(1f)] float m_charactersPerSecond = 60f;

    float m_visibleCharacterCount;

    LayoutElement m_imgCharacterLayout;

    Vector2 m_baseImageMaxSize;

    HorizontalAlignmentOptions m_baseTextAlignment;

    VerticalLayoutGroup m_rowLayout;

    TextAnchor m_baseChildAlignment;

    Vector2 m_baseImagePivot;

    ConversationData _conversationData;
    public CanvasGroup Visibility { get; private set; }
    public bool IsComplete { get; private set; } = true;

    void Awake()
    {
        Visibility = GetComponent<CanvasGroup>();
        if (Visibility == null) Visibility = gameObject.AddComponent<CanvasGroup>();
        if (m_textContent != null) m_baseTextAlignment = m_textContent.horizontalAlignment;
        if (m_imgCharacter != null) m_baseImagePivot = m_imgCharacter.rectTransform.pivot;
        m_rowLayout = GetComponent<VerticalLayoutGroup>();
        if (m_rowLayout != null) m_baseChildAlignment = m_rowLayout.childAlignment;
    }

    public void Setup(ConversationData data)
    {
        _conversationData = data;

        bool enlarged = false;
        if(_conversationData.imgCharacter != null)
        {
            m_imgCharacter.color = Color.white;
            m_imgCharacter.sprite = _conversationData.imgCharacter;
            enlarged = _conversationData.enlargeImage;
            FitCharacterImage(enlarged);
        }
        else
        {
            m_imgCharacter.color = new Color(1, 1, 1, 0);
            m_imgCharacter.sprite = null;
        }

        ApplyCenteredLayout(enlarged);

        StartTyping(_conversationData.GetDisplayText());
    }

    // Enlarged portraits sit in the middle of the row with the text centered under them.
    // The player/enemy variants pivot the image to one side, and preserveAspect draws the sprite at that pivot,
    // so the pivot is moved to the middle too. Otherwise the variant's own alignment is restored.
    void ApplyCenteredLayout(bool centered)
    {
        if (m_textContent != null)
        {
            m_textContent.horizontalAlignment = centered ? HorizontalAlignmentOptions.Center : m_baseTextAlignment;
        }

        if (m_imgCharacter != null)
        {
            Vector2 pivot = m_baseImagePivot;
            if (centered) pivot.x = 0.5f;
            m_imgCharacter.rectTransform.pivot = pivot;
        }

        if (m_rowLayout != null)
        {
            m_rowLayout.childAlignment = centered ? TextAnchor.UpperCenter : m_baseChildAlignment;
        }
    }

    const float EnlargedImageMultiplier = 2f;

    // Scale the portrait to fit LayoutElement max width/height while keeping the sprite's aspect ratio.
    // When enlarged, the max size is doubled and the image stretches across the row so preserveAspect draws it centered.
    void FitCharacterImage(bool enlarge)
    {
        m_imgCharacter.preserveAspect = true;

        if (m_imgCharacterLayout == null)
        {
            m_imgCharacterLayout = m_imgCharacter.GetComponent<LayoutElement>();
            if (m_imgCharacterLayout == null) m_imgCharacterLayout = m_imgCharacter.gameObject.AddComponent<LayoutElement>();
            m_baseImageMaxSize = new Vector2(m_imgCharacterLayout.maxWidth, m_imgCharacterLayout.maxHeight);
        }

        Vector2 size = m_imgCharacter.sprite.rect.size / m_imgCharacter.pixelsPerUnit;
        if (size.x <= 0f || size.y <= 0f) return;

        float multiplier = enlarge ? EnlargedImageMultiplier : 1f;
        float maxWidth = m_baseImageMaxSize.x > 0f ? m_baseImageMaxSize.x * multiplier : m_baseImageMaxSize.x;
        float maxHeight = m_baseImageMaxSize.y > 0f ? m_baseImageMaxSize.y * multiplier : m_baseImageMaxSize.y;
        m_imgCharacterLayout.maxWidth = maxWidth;
        m_imgCharacterLayout.maxHeight = maxHeight;

        float scale = multiplier;
        if (maxHeight > 0f) scale = Mathf.Min(scale, maxHeight / size.y);
        if (maxWidth > 0f) scale = Mathf.Min(scale, maxWidth / size.x);

        if (enlarge && m_imgCharacter.rectTransform.parent is RectTransform row && row.rect.width > 0f)
        {
            scale = Mathf.Min(scale, row.rect.width / size.x);
        }

        m_imgCharacterLayout.preferredWidth = size.x * scale;
        m_imgCharacterLayout.preferredHeight = size.y * scale;
        m_imgCharacterLayout.flexibleWidth = enlarge ? 1f : -1f;
    }

    void StartTyping(string content)
    {
        if (m_textContent == null)
        {
            IsComplete = true;
            Debug.LogError($"Conversation '{name}' is missing m_textContent.", this);
            return;
        }

        m_textContent.text = content ?? string.Empty;
        m_textContent.maxVisibleCharacters = 0;
        m_textContent.ForceMeshUpdate(true);
        m_visibleCharacterCount = 0f;
        IsComplete = m_textContent.textInfo.characterCount == 0;
    }

    void Update()
    {
        if (IsComplete || Visibility.alpha <= 0f)
        {
            return;
        }

        m_visibleCharacterCount += Mathf.Max(1f, m_charactersPerSecond) * Time.unscaledDeltaTime;
        int characterCount = m_textContent.textInfo.characterCount;
        m_textContent.maxVisibleCharacters = Mathf.Min(Mathf.FloorToInt(m_visibleCharacterCount), characterCount);
        IsComplete = m_textContent.maxVisibleCharacters >= characterCount;
    }

    void CompleteTyping()
    {
        IsComplete = true;
        if (m_textContent != null)
        {
            m_textContent.maxVisibleCharacters = int.MaxValue;
        }
    }

    public void ResetForPool()
    {
        StopAllCoroutines();
        IsComplete = true;
        m_visibleCharacterCount = 0f;

        _conversationData = null;

        if (m_textContent != null)
        {
            m_textContent.text = string.Empty;
            m_textContent.maxVisibleCharacters = 0;
        }

        if (m_imgCharacter != null)
        {
            m_imgCharacter.sprite = null;
            m_imgCharacter.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    void OnEnable()
    {
        Localizes.OnLanguageChanged += OnLanguageChanged;
    }

    void OnDisable()
    {
        Localizes.OnLanguageChanged -= OnLanguageChanged;
        CompleteTyping();
    }

    // Language changed while this line is on screen: swap in the translated text, keep the typing progress.
    void OnLanguageChanged()
    {
        if (_conversationData == null || m_textContent == null) return;
        m_textContent.text = _conversationData.GetDisplayText();
        m_textContent.ForceMeshUpdate(true);
        if (IsComplete) m_textContent.maxVisibleCharacters = int.MaxValue;
    }

    public void SkipTyping ()
    {
        SOManager.instance.PlayAudio("Click2");
        CompleteTyping();
    }    
}
