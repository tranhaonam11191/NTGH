using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime-built tutorial overlay: dims the whole screen except a hole around <c>target</c>,
/// shows a pulsing frame + message, and only lets the player tap the highlighted button.
/// </summary>
public class HomeSquadTutorialOverlay : MonoBehaviour
{
    private const float HolePadding = 14f;
    private const float FrameThickness = 6f;
    private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.78f);
    private static readonly Color FrameColor = new Color(1f, 0.82f, 0.28f, 1f);

    private RectTransform m_root;
    private RectTransform m_target;
    private RectTransform m_frame;
    private Action m_onTargetClicked;
    private Tween m_pulseTween;
    private bool m_clicked;

    public static HomeSquadTutorialOverlay Show(RectTransform target, string message, Action onTargetClicked)
    {
        if (target == null)
        {
            onTargetClicked?.Invoke();
            return null;
        }

        Canvas rootCanvas = target.GetComponentInParent<Canvas>();
        if (rootCanvas != null) rootCanvas = rootCanvas.rootCanvas;
        if (rootCanvas == null)
        {
            onTargetClicked?.Invoke();
            return null;
        }

        var go = new GameObject("SquadTutorialOverlay", typeof(RectTransform));
        go.layer = rootCanvas.gameObject.layer;
        var rt = (RectTransform)go.transform;
        rt.SetParent(rootCanvas.transform, false);
        Stretch(rt);
        rt.SetAsLastSibling();

        var canvas = go.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = rootCanvas.sortingOrder + 50;
        go.AddComponent<GraphicRaycaster>();

        var overlay = go.AddComponent<HomeSquadTutorialOverlay>();
        overlay.Build(rt, target, message, onTargetClicked);
        return overlay;
    }

    private void Build(RectTransform root, RectTransform target, string message, Action onTargetClicked)
    {
        m_root = root;
        m_target = target;
        m_onTargetClicked = onTargetClicked;

        Canvas.ForceUpdateCanvases();
        Rect hole = GetTargetRectInRoot();
        hole.xMin -= HolePadding;
        hole.yMin -= HolePadding;
        hole.xMax += HolePadding;
        hole.yMax += HolePadding;

        Rect full = m_root.rect;

        // Four dim panels around the hole (they also block raycasts).
        CreateDim("DimTop", new Rect(full.xMin, hole.yMax, full.width, full.yMax - hole.yMax));
        CreateDim("DimBottom", new Rect(full.xMin, full.yMin, full.width, hole.yMin - full.yMin));
        CreateDim("DimLeft", new Rect(full.xMin, hole.yMin, hole.xMin - full.xMin, hole.height));
        CreateDim("DimRight", new Rect(hole.xMax, hole.yMin, full.xMax - hole.xMax, hole.height));

        // Pulsing frame around the hole.
        m_frame = CreateRect("Frame", m_root, hole);
        CreateFrameBar(m_frame, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, FrameThickness));
        CreateFrameBar(m_frame, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, FrameThickness));
        CreateFrameBar(m_frame, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(FrameThickness, 0f));
        CreateFrameBar(m_frame, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(FrameThickness, 0f));
        m_pulseTween = m_frame.DOScale(1.08f, 0.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);

        // Transparent click catcher over the hole.
        var hit = CreateRect("HoleButton", m_root, hole);
        var hitImg = hit.gameObject.AddComponent<Image>();
        hitImg.color = new Color(0f, 0f, 0f, 0f);
        var btn = hit.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(OnClickHole);

        CreateMessage(message, hole, full);
    }

    private Rect GetTargetRectInRoot()
    {
        var corners = new Vector3[4];
        m_target.GetWorldCorners(corners);
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        for (int i = 0; i < 4; i++)
        {
            Vector3 local = m_root.InverseTransformPoint(corners[i]);
            min = Vector2.Min(min, local);
            max = Vector2.Max(max, local);
        }
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private void CreateDim(string name, Rect rect)
    {
        if (rect.width <= 0f || rect.height <= 0f) return;
        var rt = CreateRect(name, m_root, rect);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = DimColor;
        img.raycastTarget = true;
    }

    private static void CreateFrameBar(RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
    {
        var go = new GameObject("Bar", typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.color = FrameColor;
        img.raycastTarget = false;
    }

    private void CreateMessage(string message, Rect hole, Rect full)
    {
        const float width = 620f;
        const float height = 170f;
        const float gap = 36f;

        bool placeAbove = hole.center.y < full.center.y;
        float y = placeAbove ? hole.yMax + gap : hole.yMin - gap - height;
        float x = Mathf.Clamp(hole.center.x - width * 0.5f, full.xMin + 20f, full.xMax - 20f - width);

        var panel = CreateRect("MessagePanel", m_root, new Rect(x, y, width, height));
        var bg = panel.gameObject.AddComponent<Image>();
        bg.color = new Color(0.06f, 0.09f, 0.14f, 0.96f);
        bg.raycastTarget = false;
        var outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = FrameColor;
        outline.effectDistance = new Vector2(3f, -3f);

        var textGo = new GameObject("Text", typeof(RectTransform));
        textGo.layer = panel.gameObject.layer;
        var textRt = (RectTransform)textGo.transform;
        textRt.SetParent(panel, false);
        Stretch(textRt);
        textRt.offsetMin = new Vector2(24f, 16f);
        textRt.offsetMax = new Vector2(-24f, -16f);

        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        var sourceFont = m_target.GetComponentInChildren<TextMeshProUGUI>(true);
        if (sourceFont != null && sourceFont.font != null) tmp.font = sourceFont.font;
        tmp.text = message;
        tmp.fontSize = 34f;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 20f;
        tmp.fontSizeMax = 34f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
    }

    private RectTransform CreateRect(string name, RectTransform parent, Rect rect)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        // Root rect is centered on its pivot; position children relative to the root's own rect.
        rt.anchorMin = rt.anchorMax = parent.pivot;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = rect.size;
        rt.anchoredPosition = rect.center;
        return rt;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private void OnClickHole()
    {
        if (m_clicked) return;
        m_clicked = true;

        var callback = m_onTargetClicked;
        m_onTargetClicked = null;
        Destroy(gameObject);
        callback?.Invoke();
    }

    private void OnDestroy()
    {
        m_pulseTween?.Kill();
        m_pulseTween = null;
    }
}
