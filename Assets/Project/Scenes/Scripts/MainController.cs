using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainController : MonoBehaviour
{
    [SerializeField] Image m_Background;
    [SerializeField] GameObject m_BackgroundDonDestroy;
    [Tooltip("Thời gian tối đa để thanh loading chạy từ 0 đến 100% (giây).")]
    [SerializeField] float m_loadingDuration = 0.5f;
    [Tooltip("Giữ thanh ở 100% một chút cho người chơi thấy chạy xong rồi mới vào game (giây).")]
    [SerializeField] float m_completeHold = 0.12f;
    [Tooltip("Số đoạn tốc độ ngẫu nhiên (nhanh/chậm xen kẽ).")]
    [SerializeField] int m_speedSegments = 5;
    [SerializeField] Vector2 m_barSize = new Vector2(600f, 30f);
    [SerializeField] float m_barBottomOffset = 160f;
    [SerializeField] Color m_trackColor = new Color(0f, 0f, 0f, 0.55f);
    [SerializeField] Color m_fillColor = new Color(1f, 0.78f, 0.2f, 1f);

    const int CapTextureSize = 64;
    const float FillInset = 4f;

    RectTransform m_fillRect;
    TextMeshProUGUI m_percentText;
    float m_fillMaxWidth;
    float m_fillMinWidth;
    Sprite m_capsuleSprite;

    void Awake()
    {
        User.EnsureLoaded();
        SS.UI.Core.Init();

        // Không còn clip intro: hiện ngay ảnh nền.
        if (m_Background != null)
        {
            Color color = m_Background.color;
            color.a = 1f;
            m_Background.color = color;
        }
    }

    IEnumerator Start()
    {
        bool hasBar = CreateProgressBar();
        SetProgress(0f);

        // Chia thời gian và quãng đường thành các đoạn ngẫu nhiên để tốc độ lúc nhanh lúc chậm.
        int segments = Mathf.Max(1, m_speedSegments);
        float[] times = RandomCumulative(segments, 0.4f, 1.6f);
        float[] values = RandomCumulative(segments, 0.2f, 1.8f);
        float duration = Mathf.Max(0.05f, m_loadingDuration);

        float elapsed = 0f;
        int segment = 0;
        while (elapsed < duration)
        {
            yield return null;
            // Giờ thật: vẫn chạy khi timeScale = 0; chặn khung hình dài (debugger) để không nhảy cóc.
            elapsed += Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
            float t = Mathf.Clamp01(elapsed / duration);
            while (segment < segments - 1 && t > times[segment + 1])
            {
                segment++;
            }

            float segStart = times[segment];
            float segEnd = times[segment + 1];
            float local = segEnd > segStart ? Mathf.Clamp01((t - segStart) / (segEnd - segStart)) : 1f;
            local = Mathf.SmoothStep(0f, 1f, local);
            if (hasBar)
            {
                SetProgress(Mathf.Lerp(values[segment], values[segment + 1], local));
            }
        }

        SetProgress(1f);
        yield return new WaitForSecondsRealtime(m_completeHold);
        SOManager.LoadHome();
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    void OnDestroy()
    {
        if (m_capsuleSprite != null)
        {
            Destroy(m_capsuleSprite.texture);
            Destroy(m_capsuleSprite);
        }
    }

    // Trả về các mốc tăng dần từ 0 đến 1, mỗi bước có độ dài ngẫu nhiên trong [minWeight, maxWeight].
    static float[] RandomCumulative(int count, float minWeight, float maxWeight)
    {
        var result = new float[count + 1];
        float total = 0f;
        for (int i = 1; i <= count; i++)
        {
            total += Random.Range(minWeight, maxWeight);
            result[i] = total;
        }
        for (int i = 1; i <= count; i++)
        {
            result[i] /= total;
        }
        result[count] = 1f;
        return result;
    }

    void SetProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);
        if (m_fillRect != null)
        {
            Vector2 size = m_fillRect.sizeDelta;
            size.x = Mathf.Lerp(m_fillMinWidth, m_fillMaxWidth, progress);
            m_fillRect.sizeDelta = size;
        }
        if (m_percentText != null)
        {
            m_percentText.text = Mathf.FloorToInt(progress * 100f) + "%";
        }
    }

    bool CreateProgressBar()
    {
        Transform parent = m_Background != null ? m_Background.transform.parent : null;
        if (parent == null)
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            parent = canvas != null ? canvas.transform : null;
        }
        if (parent == null)
        {
            return false;
        }

        Sprite capsule = CreateCapsuleSprite();
        m_capsuleSprite = capsule;

        var root = new GameObject("LoadingBar", typeof(RectTransform));
        var rootRect = (RectTransform)root.transform;
        rootRect.SetParent(parent, false);
        rootRect.anchorMin = new Vector2(0.5f, 0f);
        rootRect.anchorMax = new Vector2(0.5f, 0f);
        rootRect.pivot = new Vector2(0.5f, 0f);
        rootRect.anchoredPosition = new Vector2(0f, m_barBottomOffset);
        rootRect.sizeDelta = m_barSize;

        // Rãnh nền bo tròn.
        Image track = CreateRoundedImage("Track", rootRect, capsule, m_trackColor, m_barSize.y);
        var trackRect = track.rectTransform;
        trackRect.anchorMin = Vector2.zero;
        trackRect.anchorMax = Vector2.one;
        trackRect.offsetMin = Vector2.zero;
        trackRect.offsetMax = Vector2.zero;

        // Phần chạy: đổi chiều rộng thay vì Filled để hai đầu luôn tròn.
        float fillHeight = Mathf.Max(2f, m_barSize.y - FillInset * 2f);
        Image fill = CreateRoundedImage("Fill", rootRect, capsule, m_fillColor, fillHeight);
        m_fillRect = fill.rectTransform;
        m_fillRect.anchorMin = new Vector2(0f, 0.5f);
        m_fillRect.anchorMax = new Vector2(0f, 0.5f);
        m_fillRect.pivot = new Vector2(0f, 0.5f);
        m_fillRect.anchoredPosition = new Vector2(FillInset, 0f);
        m_fillRect.sizeDelta = new Vector2(fillHeight, fillHeight);
        m_fillMinWidth = fillHeight;
        m_fillMaxWidth = Mathf.Max(fillHeight, m_barSize.x - FillInset * 2f);

        // Chữ % phía trên thanh.
        var textGo = new GameObject("Percent", typeof(RectTransform), typeof(TextMeshProUGUI));
        var textRect = (RectTransform)textGo.transform;
        textRect.SetParent(rootRect, false);
        textRect.anchorMin = new Vector2(0f, 1f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.pivot = new Vector2(0.5f, 0f);
        textRect.anchoredPosition = new Vector2(0f, 8f);
        textRect.sizeDelta = new Vector2(0f, 44f);
        m_percentText = textGo.GetComponent<TextMeshProUGUI>();
        m_percentText.alignment = TextAlignmentOptions.Center;
        m_percentText.fontSize = 32f;
        m_percentText.fontStyle = FontStyles.Bold;
        m_percentText.color = Color.white;
        m_percentText.raycastTarget = false;
        return true;
    }

    static Image CreateRoundedImage(string name, RectTransform parent, Sprite capsule, Color color, float height)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.sprite = capsule;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        // Bán kính góc = nửa chiều cao để hai đầu là nửa hình tròn.
        image.pixelsPerUnitMultiplier = CapTextureSize / Mathf.Max(1f, height);
        return image;
    }

    // Hình tròn trắng khử răng cưa, cắt 9 phần với viền bằng bán kính.
    static Sprite CreateCapsuleSprite()
    {
        int size = CapTextureSize;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            name = "LoadingBarCap"
        };
        float radius = size * 0.5f;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - radius;
                float dy = y + 0.5f - radius;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                byte alpha = (byte)(Mathf.Clamp01(radius - distance) * 255f);
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);

        float border = radius - 1f;
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(border, border, border, border));
    }
}
