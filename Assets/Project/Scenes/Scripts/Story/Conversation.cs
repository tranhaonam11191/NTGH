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
    public string Name;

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

    ConversationData _conversationData;
    public CanvasGroup Visibility { get; private set; }
    public bool IsComplete { get; private set; } = true;

    void Awake()
    {
        Visibility = GetComponent<CanvasGroup>();
        if (Visibility == null) Visibility = gameObject.AddComponent<CanvasGroup>();
    }

    public void Setup(ConversationData data)
    {
        _conversationData = data;

        if(_conversationData.imgCharacter != null)
        {
            m_imgCharacter.color = Color.white;
            m_imgCharacter.sprite = _conversationData.imgCharacter;
            FitCharacterImage(_conversationData.enlargeImage);
        }
        else
        {
            m_imgCharacter.color = new Color(1, 1, 1, 0);
            m_imgCharacter.sprite = null;
        }

        StartTyping(_conversationData.content);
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

    void OnDisable()
    {
        CompleteTyping();
    }

    public void SkipTyping ()
    {
        SOManager.instance.PlayAudio("Click2");
        CompleteTyping();
    }    
}
