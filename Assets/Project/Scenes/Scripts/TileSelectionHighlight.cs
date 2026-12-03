using UnityEngine;

/// <summary>
/// Lights up a board tile while it is selected for a tap swap: enlarges it slightly
/// and draws a pulsing white copy of its sprite on top. Enable to show, disable to hide.
/// </summary>
[DisallowMultipleComponent]
public class TileSelectionHighlight : MonoBehaviour
{
    const float ScaleMultiplier = 1.12f;
    const float MinOverlayAlpha = 0.2f;
    const float MaxOverlayAlpha = 0.55f;
    const float PulseSpeed = 5f;

    SpriteRenderer m_source;
    SpriteRenderer m_overlay;
    Vector3 m_baseScale = Vector3.one;
    float m_pulseTime;

    public static void Show(GameObject tile)
    {
        if (tile == null) return;

        TileSelectionHighlight highlight = tile.GetComponent<TileSelectionHighlight>();
        if (highlight == null)
            highlight = tile.AddComponent<TileSelectionHighlight>();
        highlight.enabled = true;
    }

    public static void Hide(GameObject tile)
    {
        if (tile == null) return;

        TileSelectionHighlight highlight = tile.GetComponent<TileSelectionHighlight>();
        if (highlight != null)
            highlight.enabled = false;
    }

    void OnEnable()
    {
        m_baseScale = transform.localScale;
        transform.localScale = m_baseScale * ScaleMultiplier;
        m_pulseTime = 0f;

        if (m_source == null)
            m_source = GetComponent<SpriteRenderer>();
        if (m_source == null) return;

        if (m_overlay == null)
        {
            GameObject overlayGo = new GameObject("TapHighlight");
            overlayGo.transform.SetParent(transform, false);
            m_overlay = overlayGo.AddComponent<SpriteRenderer>();
        }

        m_overlay.gameObject.SetActive(true);
        SyncOverlay();
        m_overlay.color = new Color(1f, 1f, 1f, MaxOverlayAlpha);
    }

    void Update()
    {
        if (m_overlay == null) return;

        SyncOverlay();
        m_pulseTime += Time.deltaTime * PulseSpeed;
        float t = (Mathf.Sin(m_pulseTime) + 1f) * 0.5f;
        m_overlay.color = new Color(1f, 1f, 1f, Mathf.Lerp(MinOverlayAlpha, MaxOverlayAlpha, t));
    }

    void SyncOverlay()
    {
        if (m_source == null) return;

        m_overlay.sprite = m_source.sprite;
        m_overlay.flipX = m_source.flipX;
        m_overlay.flipY = m_source.flipY;
        m_overlay.sortingLayerID = m_source.sortingLayerID;
        m_overlay.sortingOrder = m_source.sortingOrder + 1;
    }

    void OnDisable()
    {
        transform.localScale = m_baseScale;
        if (m_overlay != null)
            m_overlay.gameObject.SetActive(false);
    }
}
