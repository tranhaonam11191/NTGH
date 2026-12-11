using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace NTGH.Editor
{
    /// <summary>
    /// Captures the Game view (or converts an image file) into the sizes and formats Google Play accepts.
    /// Specs: https://support.google.com/googleplay/android-developer/answer/9866151
    /// </summary>
    public class StoreScreenshotWindow : EditorWindow
    {
        private class Preset
        {
            public string folder;
            public string label;
            public int width;
            public int height;
            public bool isScreenshot;   // rendered at native size; otherwise cropped from a capture
            public bool alpha;          // only the app icon is a 32-bit PNG
            public long maxBytes;
            public int minCount;
            public int maxCount;
            public bool onByDefault;

            public string PrefKey { get { return "NTGH.StoreScreenshot." + folder; } }
        }

        private const long MB = 1024 * 1024;
        private const string OutputRoot = "StoreAssets/GooglePlay/captures";
        private const string TempCapture = "Temp/ntgh_store_capture.png";
        private const string CustomSizeName = "Google Play";
        private const KeyCode Hotkey = KeyCode.F9;
        private const int SettleFrames = 12;    // layout needs a few frames after a resize
        private const double TimeoutSeconds = 15;

        private static readonly Preset[] Presets =
        {
            new Preset { folder = "phone_1080x1920", label = "Điện thoại", width = 1080, height = 1920, isScreenshot = true, maxBytes = 8 * MB, minCount = 2, maxCount = 8, onByDefault = true },
            new Preset { folder = "tablet7_1080x1920", label = "Máy tính bảng 7\"", width = 1080, height = 1920, isScreenshot = true, maxBytes = 8 * MB, minCount = 4, maxCount = 8, onByDefault = true },
            new Preset { folder = "tablet10_1440x2560", label = "Máy tính bảng 10\"", width = 1440, height = 2560, isScreenshot = true, maxBytes = 8 * MB, minCount = 4, maxCount = 8, onByDefault = true },
            new Preset { folder = "feature_graphic_1024x500", label = "Ảnh bìa (feature graphic)", width = 1024, height = 500, maxBytes = 15 * MB, minCount = 1, maxCount = 1 },
            new Preset { folder = "icon_512x512", label = "Icon ứng dụng", width = 512, height = 512, alpha = true, maxBytes = 1 * MB, minCount = 1, maxCount = 1 },
        };

        private enum Step { Idle, Settling, WaitingForFile }

        [SerializeField] private string m_shotName = "screen";
        [SerializeField] private bool m_freezeTime = true;
        [SerializeField] private Vector2 m_focus = new Vector2(0.5f, 0.5f);

        private readonly List<string> m_log = new List<string>();
        private readonly Queue<Vector2Int> m_sizes = new Queue<Vector2Int>();
        private List<Preset> m_active = new List<Preset>();
        private Vector2 m_scroll;
        private Vector2Int m_size;
        private Step m_step = Step.Idle;
        private string m_stamp;
        private int m_readyFrame;
        private double m_deadline;
        private int m_savedSizeIndex = -1;
        private uint m_savedWidth;
        private uint m_savedHeight;
        private float m_savedTimeScale = 1f;
        private bool m_frozen;

        [MenuItem("NTGH/Store/Chụp ảnh Google Play")]
        private static void Open()
        {
            GetWindow<StoreScreenshotWindow>("Ảnh Google Play").minSize = new Vector2(380f, 420f);
        }

        private void OnEnable()
        {
            EditorApplication.update += Tick;
            Canvas.willRenderCanvases += CheckHotkey;
        }

        private void OnDisable()
        {
            EditorApplication.update -= Tick;
            Canvas.willRenderCanvases -= CheckHotkey;
            if (m_step != Step.Idle) Finish("Đã huỷ lượt chụp.");
        }

        // The Game view swallows menu shortcuts while playing, so the key is read inside the player loop.
        private void CheckHotkey()
        {
            if (!EditorApplication.isPlaying || m_step != Step.Idle) return;
            if (Input.GetKeyDown(Hotkey)) EditorApplication.delayCall += StartCapture;
        }

        private void OnGUI()
        {
            bool busy = m_step != Step.Idle;
            using (new EditorGUI.DisabledScope(busy))
            {
                m_shotName = EditorGUILayout.TextField("Tên ảnh", m_shotName);
                m_freezeTime = EditorGUILayout.Toggle(new GUIContent("Dừng hình khi chụp", "Đặt Time.timeScale = 0 để các kích thước chụp cùng một khoảnh khắc."), m_freezeTime);

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Xuất ra", EditorStyles.boldLabel);
                foreach (Preset p in Presets)
                {
                    bool on = IsOn(p);
                    string text = string.Format("{0} — {1}×{2}, {3}", p.label, p.width, p.height, p.alpha ? "PNG 32-bit" : "PNG 24-bit");
                    bool next = EditorGUILayout.ToggleLeft(text, on);
                    if (next != on) EditorPrefs.SetBool(p.PrefKey, next);
                }

                if (Presets.Any(p => !p.isScreenshot && IsOn(p)))
                {
                    EditorGUILayout.HelpBox("Ảnh bìa và icon được cắt từ ảnh gốc. Chỉnh vị trí vùng cắt ở đây.", MessageType.None);
                    m_focus.x = EditorGUILayout.Slider("Cắt: trái → phải", m_focus.x, 0f, 1f);
                    m_focus.y = EditorGUILayout.Slider("Cắt: trên → dưới", m_focus.y, 0f, 1f);
                }

                EditorGUILayout.Space();
                bool canPlay = EditorApplication.isPlaying && !EditorApplication.isPaused;
                using (new EditorGUI.DisabledScope(!canPlay))
                {
                    if (GUILayout.Button(busy ? "Đang chụp..." : "CHỤP (" + Hotkey + ")", GUILayout.Height(36f))) StartCapture();
                }
                if (!canPlay) EditorGUILayout.HelpBox("Bấm Play (không Pause) để chụp từ game.", MessageType.Info);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Chuyển ảnh có sẵn...")) ConvertFile();
                    if (GUILayout.Button("Mở thư mục ảnh"))
                    {
                        Directory.CreateDirectory(OutputRoot);
                        EditorUtility.RevealInFinder(OutputRoot);
                    }
                }
            }

            m_scroll = EditorGUILayout.BeginScrollView(m_scroll);
            foreach (string line in m_log) EditorGUILayout.LabelField(line, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndScrollView();
        }

        private static bool IsOn(Preset p) { return EditorPrefs.GetBool(p.PrefKey, p.onByDefault); }

        private bool Begin()
        {
            m_log.Clear();
            m_active = Presets.Where(IsOn).ToList();
            m_stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            if (m_active.Count > 0) return true;
            m_log.Add("Chưa chọn định dạng nào.");
            Repaint();
            return false;
        }

        // ---- Capture from the Game view ----

        private void StartCapture()
        {
            if (m_step != Step.Idle || !EditorApplication.isPlaying || EditorApplication.isPaused || !Begin()) return;

            m_sizes.Clear();
            foreach (Vector2Int size in m_active.Select(CaptureSize).Distinct()) m_sizes.Enqueue(size);

            SaveGameViewSize();
            m_frozen = m_freezeTime;
            if (m_frozen)
            {
                m_savedTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
            NextSize();
        }

        // Cropped assets reuse the sharpest portrait capture.
        private static Vector2Int CaptureSize(Preset p)
        {
            return p.isScreenshot ? new Vector2Int(p.width, p.height) : new Vector2Int(1440, 2560);
        }

        private void NextSize()
        {
            if (m_sizes.Count == 0)
            {
                Finish(null);
                return;
            }
            m_size = m_sizes.Dequeue();
            PlayModeWindow.SetCustomRenderingResolution((uint)m_size.x, (uint)m_size.y, CustomSizeName);
            m_readyFrame = Time.frameCount + SettleFrames;
            m_deadline = EditorApplication.timeSinceStartup + TimeoutSeconds;
            m_step = Step.Settling;
        }

        private void Tick()
        {
            if (m_step == Step.Idle) return;
            if (!EditorApplication.isPlaying)
            {
                Finish("Đã thoát Play, huỷ lượt chụp.");
                return;
            }
            if (EditorApplication.timeSinceStartup > m_deadline)
            {
                Finish("Lỗi: Game view không trả ảnh. Hãy mở tab Game rồi chụp lại.");
                return;
            }

            if (m_step == Step.Settling)
            {
                if (Time.frameCount < m_readyFrame) return;
                File.Delete(TempCapture);
                ScreenCapture.CaptureScreenshot(TempCapture);
                m_step = Step.WaitingForFile;
                return;
            }

            byte[] bytes = TryReadFile(TempCapture);
            if (bytes == null) return;
            Texture2D source = LoadTexture(bytes);
            if (source == null) return; // still being written

            try
            {
                if (source.width != m_size.x || source.height != m_size.y)
                {
                    Finish(string.Format("Lỗi: Game view ra {0}×{1} thay vì {2}×{3}. Hãy mở tab Game (không phải Simulator).", source.width, source.height, m_size.x, m_size.y));
                    return;
                }
                foreach (Preset p in m_active.Where(p => CaptureSize(p) == m_size)) Export(source, p);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Finish("Lỗi khi lưu ảnh: " + e.Message);
                return;
            }
            finally
            {
                DestroyImmediate(source);
            }
            NextSize();
        }

        private void Finish(string message)
        {
            m_step = Step.Idle;
            m_sizes.Clear();
            RestoreGameViewSize();
            // Leave timeScale alone if the game changed it meanwhile.
            if (m_frozen && Time.timeScale == 0f) Time.timeScale = m_savedTimeScale;
            m_frozen = false;
            if (message != null) m_log.Add(message);
            else AddCounts();
            Repaint();
        }

        // ---- Convert an existing image ----

        private void ConvertFile()
        {
            string path = EditorUtility.OpenFilePanelWithFilters("Chọn ảnh", "StoreAssets/GooglePlay", new[] { "Ảnh", "png,jpg,jpeg" });
            if (string.IsNullOrEmpty(path) || !Begin()) return;

            Texture2D source = LoadTexture(File.ReadAllBytes(path));
            if (source == null)
            {
                m_log.Add("Lỗi: không đọc được ảnh " + path);
                return;
            }
            try
            {
                foreach (Preset p in m_active)
                {
                    Export(source, p);
                    if (source.width < p.width || source.height < p.height) m_log.Add("   ⚠ Ảnh gốc nhỏ hơn kích thước này nên sẽ hơi mờ.");
                }
                AddCounts();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                m_log.Add("Lỗi khi lưu ảnh: " + e.Message);
            }
            finally
            {
                DestroyImmediate(source);
            }
        }

        // ---- Output ----

        private void Export(Texture2D source, Preset p)
        {
            Texture2D image = CropTo(source, p);
            byte[] data;
            string extension = "png";
            try
            {
                data = image.EncodeToPNG();
                // Google takes JPEG for everything but the icon, so it is the way under the size cap.
                for (int quality = 95; data.LongLength > p.maxBytes && !p.alpha && quality >= 60; quality -= 5)
                {
                    data = image.EncodeToJPG(quality);
                    extension = "jpg";
                }
            }
            finally
            {
                DestroyImmediate(image);
            }

            string folder = Path.Combine(OutputRoot, p.folder);
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, string.Format("{0}_{1}.{2}", SafeName(), m_stamp, extension)).Replace('\\', '/');
            File.WriteAllBytes(file, data);

            bool ok = data.LongLength <= p.maxBytes;
            m_log.Add(string.Format("{0} {1} ({2:0.0} MB)", ok ? "✓" : "⚠ Quá dung lượng:", file, data.LongLength / (float)MB));
        }

        private string SafeName()
        {
            string name = string.IsNullOrWhiteSpace(m_shotName) ? "screen" : m_shotName.Trim();
            return string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
        }

        // Scales the source to cover the target, then crops around m_focus.
        private Texture2D CropTo(Texture2D source, Preset p)
        {
            float sourceAspect = source.width / (float)source.height;
            float targetAspect = p.width / (float)p.height;
            Vector2 scale = sourceAspect > targetAspect
                ? new Vector2(targetAspect / sourceAspect, 1f)
                : new Vector2(1f, sourceAspect / targetAspect);
            Vector2 offset = new Vector2((1f - scale.x) * m_focus.x, (1f - scale.y) * (1f - m_focus.y));

            RenderTexture previous = RenderTexture.active;
            RenderTexture rt = RenderTexture.GetTemporary(p.width, p.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                Graphics.Blit(source, rt, scale, offset);
                RenderTexture.active = rt;
                Texture2D result = new Texture2D(p.width, p.height, p.alpha ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
                result.ReadPixels(new Rect(0, 0, p.width, p.height), 0, 0);
                result.Apply();
                return result;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        private void AddCounts()
        {
            foreach (Preset p in m_active)
            {
                int count = Directory.GetFiles(Path.Combine(OutputRoot, p.folder)).Count(f => f.EndsWith(".png") || f.EndsWith(".jpg"));
                string need = p.minCount == p.maxCount ? p.minCount.ToString() : p.minCount + "–" + p.maxCount;
                m_log.Add(string.Format("{0}: đang có {1} ảnh, Google cần {2}.", p.label, count, need));
            }
        }

        private static byte[] TryReadFile(string path)
        {
            if (!File.Exists(path)) return null;
            try { return File.ReadAllBytes(path); }
            catch (IOException) { return null; }
        }

        private static Texture2D LoadTexture(byte[] bytes)
        {
            // Mipmaps keep downscaled crops smooth.
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            texture.filterMode = FilterMode.Trilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            if (texture.LoadImage(bytes)) return texture;
            DestroyImmediate(texture);
            return null;
        }

        // ---- Game view size ----

        private static EditorWindow FindGameView(out PropertyInfo sizeIndex)
        {
            Type type = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            sizeIndex = type == null ? null : type.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (sizeIndex == null) return null;
            return Resources.FindObjectsOfTypeAll(type).FirstOrDefault() as EditorWindow;
        }

        private void SaveGameViewSize()
        {
            PlayModeWindow.GetRenderingResolution(out m_savedWidth, out m_savedHeight);
            PropertyInfo sizeIndex;
            EditorWindow view = FindGameView(out sizeIndex);
            m_savedSizeIndex = view == null ? -1 : (int)sizeIndex.GetValue(view, null);
        }

        private void RestoreGameViewSize()
        {
            PropertyInfo sizeIndex;
            EditorWindow view = FindGameView(out sizeIndex);
            if (view != null && m_savedSizeIndex >= 0)
            {
                sizeIndex.SetValue(view, m_savedSizeIndex, null);
                view.Repaint();
            }
            else if (m_savedWidth > 0)
            {
                PlayModeWindow.SetCustomRenderingResolution(m_savedWidth, m_savedHeight, CustomSizeName);
            }
        }
    }
}
