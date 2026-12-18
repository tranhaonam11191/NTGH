using System.Collections.Generic;
using DG.Tweening;
using NTGH.Teammates;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Character standing on Home: one full-body sprite, feet anchored at the bottom of this rect,
/// with a breathing idle tween. Shows the outfit worn by the character picked in <see cref="HomeHero"/>.
/// </summary>
public class HomeHeroView : MonoBehaviour
{
    /// <summary>The Home scene's view, or null outside Home.</summary>
    public static HomeHeroView Active { get; private set; }

    [Tooltip("Trang phục Đầu Bự theo thứ tự cấp (Lv1 → Lv5).")]
    [SerializeField] private List<OutfitData> m_outfits = new List<OutfitData>();
    [Tooltip("Ảnh nhân vật. Để trống sẽ tự tạo con 'HeroImage'.")]
    [SerializeField] private Image m_image;

    [Header("Idle")]
    [SerializeField, Min(0.1f)] private float m_breathSeconds = 1.8f;
    [SerializeField, Range(0f, 0.05f)] private float m_breathScale = 0.015f;
    [SerializeField, Range(0f, 3f)] private float m_swayDegrees = 0.6f;

    private Sequence m_idle;
    private Sequence m_swap;
    private Sprite m_shown;

    private readonly Dictionary<CharacterData, OutfitProgression> m_cardProgressions = new Dictionary<CharacterData, OutfitProgression>();

    /// <summary>Đầu Bự's rank outfits (cosmetic since 1.7.0; no battle HP bonus).</summary>
    public OutfitProgression Progression { get; private set; }

    /// <summary>Outfits of the character standing on Home: what the TRANG PHỤC popup sells.</summary>
    public OutfitProgression CurrentProgression => GetProgression(HomeHero.CurrentCard);

    private void Awake()
    {
        Active = this;
        EnsureImage();
        Progression = new OutfitProgression(m_outfits);
        Progression.OutfitChanged += OnOutfitChanged;
        HomeHero.Changed += Refresh;
        Refresh();
    }

    /// <summary>Outfits of the given card; Đầu Bự's for null or the main hero card; null for a card without outfits.</summary>
    public OutfitProgression GetProgression(CharacterData card)
    {
        if (card == null || card.IsMainHero) return Progression;
        if (m_cardProgressions.TryGetValue(card, out OutfitProgression progression)) return progression;
        if (card.Outfits == null || card.Outfits.Count == 0) return null;

        progression = new OutfitProgression(card.Outfits, card.Id);
        progression.OutfitChanged += OnOutfitChanged;
        m_cardProgressions[card] = progression;
        return progression;
    }

    private void OnEnable() => PlayIdle();

    private void OnDisable()
    {
        m_idle?.Kill();
        m_swap?.Kill();
        if (m_image != null)
        {
            m_image.rectTransform.localScale = Vector3.one;
            m_image.rectTransform.localRotation = Quaternion.identity;
            m_image.color = Color.white;
        }
    }

    private void OnDestroy()
    {
        if (Active == this) Active = null;
        HomeHero.Changed -= Refresh;
        if (Progression != null)
            Progression.OutfitChanged -= OnOutfitChanged;
        foreach (OutfitProgression progression in m_cardProgressions.Values)
            progression.OutfitChanged -= OnOutfitChanged;
        m_idle?.Kill();
        m_swap?.Kill();
    }

    private void OnOutfitChanged(string outfitId) => Refresh();

    private void Refresh()
    {
        Sprite sprite = ResolveSprite();
        if (sprite == m_shown) return;

        bool first = m_shown == null;
        m_shown = sprite;
        if (first || !isActiveAndEnabled)
        {
            Apply(sprite);
            return;
        }

        // Quick fade + pop so a swap reads as a change, not a glitch.
        m_swap?.Kill();
        m_idle?.Kill();
        m_image.rectTransform.localScale = Vector3.one;
        m_swap = DOTween.Sequence()
            .Append(m_image.DOFade(0f, 0.12f))
            .AppendCallback(() => Apply(sprite))
            .Append(m_image.DOFade(1f, 0.18f))
            .Join(m_image.rectTransform.DOPunchScale(new Vector3(0.06f, 0.06f, 0f), 0.35f, 6, 0.6f))
            .OnComplete(PlayIdle)
            .SetLink(gameObject);
    }

    /// <summary>Rect of the hero image (feet pivot, sized to the sprite by <see cref="Fit"/>).</summary>
    public RectTransform ImageRect => m_image != null ? m_image.rectTransform : null;

    private Sprite ResolveSprite() => GetHomeSprite(HomeHero.CurrentCard);

    /// <summary>Full-body Home art of the card in the outfit it wears now; Đầu Bự's for null or the main hero.</summary>
    public Sprite GetHomeSprite(CharacterData card)
    {
        OutfitProgression progression = GetProgression(card) ?? Progression;
        int index = progression.CurrentOutfitIndex;
        OutfitData outfit = index >= 0 && index < progression.Outfits.Count ? progression.Outfits[index] : null;
        if (outfit != null && outfit.HomeSprite != null) return outfit.HomeSprite;
        return card != null && card.DefaultOutfit != null ? card.DefaultOutfit.HomeSprite : null;
    }

    private void Apply(Sprite sprite)
    {
        m_image.sprite = sprite;
        m_image.enabled = sprite != null;
        Fit();
    }

    private void OnRectTransformDimensionsChange()
    {
        if (m_image != null) Fit();
    }

    // Largest size that fits this rect with the sprite's aspect, pivoted at the feet.
    private void Fit()
    {
        Sprite sprite = m_image.sprite;
        if (sprite == null) return;

        Rect area = ((RectTransform)transform).rect;
        float aspect = sprite.rect.width / sprite.rect.height;
        float height = Mathf.Min(area.height, area.width / aspect);
        m_image.rectTransform.sizeDelta = new Vector2(height * aspect, height);
    }

    private void PlayIdle()
    {
        if (m_image == null) return;
        m_idle?.Kill();

        RectTransform rt = m_image.rectTransform;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;

        // Inhale stretches up and slightly in; the sway runs at half speed so the loop never looks mechanical.
        m_idle = DOTween.Sequence()
            .Append(rt.DOScale(new Vector3(1f - m_breathScale * 0.5f, 1f + m_breathScale, 1f), m_breathSeconds).SetEase(Ease.InOutSine))
            .Append(rt.DOScale(Vector3.one, m_breathSeconds).SetEase(Ease.InOutSine))
            .Insert(0f, rt.DOLocalRotate(new Vector3(0f, 0f, m_swayDegrees), m_breathSeconds * 2f).SetEase(Ease.InOutSine))
            .Append(rt.DOScale(new Vector3(1f - m_breathScale * 0.5f, 1f + m_breathScale, 1f), m_breathSeconds).SetEase(Ease.InOutSine))
            .Append(rt.DOScale(Vector3.one, m_breathSeconds).SetEase(Ease.InOutSine))
            .Insert(m_breathSeconds * 2f, rt.DOLocalRotate(new Vector3(0f, 0f, -m_swayDegrees), m_breathSeconds * 2f).SetEase(Ease.InOutSine))
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }

    private void EnsureImage()
    {
        if (m_image == null)
        {
            var go = new GameObject("HeroImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            m_image = go.GetComponent<Image>();
        }

        RectTransform rt = m_image.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = Vector2.zero;
        m_image.preserveAspect = true;
        m_image.raycastTarget = false;
    }
}
