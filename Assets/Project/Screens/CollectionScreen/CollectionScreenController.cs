using System;
using System.Collections.Generic;
using DG.Tweening;
using NTGH.Teammates;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// BỘ SƯU TẬP: grid of character cards (art only) for every card in the database.
    /// Cards the player has met are shown in full; the rest are silhouettes.
    /// Tapping a met card opens a viewer with one large card (art + name) and an info button
    /// that opens <see cref="CardDetailScreenController"/>.
    /// <see cref="OpenCardViewer"/> opens the same viewer alone (grid hidden), so other screens such as the
    /// card reward screen can reuse it; closing the viewer then closes the screen.
    /// Prefab Assets/Project/Screens/CollectionScreen/CollectionScreen.prefab (dựng qua Unity MCP, không có builder): sửa layout trực tiếp trên prefab.
    /// </summary>
    [DisallowMultipleComponent]
    public class CollectionScreenController : MonoBehaviour, IKeyBack
    {
        public const string ScreenResourceName = "CollectionScreen";

        private const float ViewerShowDuration = 0.25f;
        private const float ViewerHideDuration = 0.15f;

        [Header("Grid")]
        [SerializeField] private TextMeshProUGUI m_txtTitle;
        [SerializeField] private TextMeshProUGUI m_txtProgress;
        [SerializeField] private Button m_btnClose;
        [SerializeField] private ScrollRect m_scrollRect;
        [SerializeField] private RectTransform m_gridContent;
        [SerializeField] private CollectionCardTile m_tileTemplate;

        [Header("Card Viewer")]
        [SerializeField] private GameObject m_viewerRoot;
        [SerializeField] private CanvasGroup m_viewerCanvasGroup;
        [SerializeField] private Button m_btnViewerDim;
        [SerializeField] private RectTransform m_viewerCard;
        [SerializeField] private Image m_viewerFrame;
        [SerializeField] private Image m_viewerPortrait;
        [SerializeField] private AspectRatioFitter m_viewerPortraitFitter;
        [SerializeField] private Image m_viewerBorder;
        [SerializeField] private Image m_viewerNameplate;
        [SerializeField] private TextMeshProUGUI m_viewerName;
        [SerializeField] private Button m_btnViewerInfo;
        [SerializeField] private Button m_btnViewerClose;

        private readonly List<CollectionCardTile> m_tiles = new List<CollectionCardTile>();
        private TeammateCardDatabaseSO m_database;
        private CharacterData m_viewerCardData;
        private Action m_onClosed;
        private bool m_isClosing;
        private bool m_viewerOnly;
        private Sequence m_viewerTween;

        public CollectionCardTile TileTemplate => m_tileTemplate;

        public static void Open(TeammateCardDatabaseSO database, Canvas callerCanvas = null, Action onClosed = null)
        {
            if (database == null)
            {
                Debug.LogWarning("[CollectionScreenController] TeammateCardDatabaseSO is not assigned.");
                onClosed?.Invoke();
                return;
            }

            if (Resources.Load<ScreenReference>("Screens/" + ScreenResourceName) == null)
            {
                Debug.LogWarning("[CollectionScreenController] Missing Resources/Screens/CollectionScreen.asset.");
                onClosed?.Invoke();
                return;
            }

            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);

            Core.Add<CollectionScreenController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: true,
                onScreenLoad: screen => screen.Setup(database, onClosed),
                hasShield: true,
                shieldAlpha: 0.85f,
                hideTopScreen: false);
        }

        /// <summary>Opens only the card viewer (big card + info button) for one card, as when a collection tile is tapped.</summary>
        public static void OpenCardViewer(CharacterData card, TeammateCardDatabaseSO database, Canvas callerCanvas = null, Action onClosed = null)
        {
            if (card == null || LoadPrefab() == null)
            {
                onClosed?.Invoke();
                return;
            }

            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);

            Core.Add<CollectionScreenController>(
                ScreenResourceName,
                showAnimation: "",
                hideAnimation: "",
                useExistingScreen: false,
                onScreenLoad: screen => screen.SetupViewerOnly(card, database, onClosed),
                hasShield: false,
                hideTopScreen: false);
        }

        /// <summary>The grid tile template of the collection prefab, for screens that show cards the same way.</summary>
        public static CollectionCardTile LoadTileTemplate()
        {
            var prefab = LoadPrefab();
            return prefab != null ? prefab.TileTemplate : null;
        }

        private static CollectionScreenController LoadPrefab()
        {
            var reference = Resources.Load<ScreenReference>("Screens/" + ScreenResourceName);
            if (reference == null || reference.ScreenPrefab == null)
            {
                Debug.LogWarning("[CollectionScreenController] Missing Resources/Screens/CollectionScreen.asset.");
                return null;
            }
            return reference.ScreenPrefab.GetComponent<CollectionScreenController>();
        }

        private void Awake()
        {
            if (m_tileTemplate != null) m_tileTemplate.gameObject.SetActive(false);
            if (m_viewerRoot != null) m_viewerRoot.SetActive(false);

            if (m_btnClose != null) m_btnClose.onClick.AddListener(CloseScreen);
            if (m_btnViewerDim != null) m_btnViewerDim.onClick.AddListener(HideViewer);
            if (m_btnViewerClose != null) m_btnViewerClose.onClick.AddListener(HideViewer);
            if (m_btnViewerInfo != null) m_btnViewerInfo.onClick.AddListener(OpenViewerInfo);
        }

        private void OnDisable()
        {
            KillViewerTween();
        }

        private void OnDestroy()
        {
            KillViewerTween();
            if (m_btnClose != null) m_btnClose.onClick.RemoveListener(CloseScreen);
            if (m_btnViewerDim != null) m_btnViewerDim.onClick.RemoveListener(HideViewer);
            if (m_btnViewerClose != null) m_btnViewerClose.onClick.RemoveListener(HideViewer);
            if (m_btnViewerInfo != null) m_btnViewerInfo.onClick.RemoveListener(OpenViewerInfo);
        }

        public void Setup(TeammateCardDatabaseSO database, Action onClosed = null)
        {
            m_database = database;
            m_onClosed = onClosed;
            m_isClosing = false;
            SetViewerOnly(false);

            if (m_txtTitle != null) m_txtTitle.text = UITexts.CollectionTitle.Get();

            HideViewerImmediate();
            RefreshGrid();
        }

        private void SetupViewerOnly(CharacterData card, TeammateCardDatabaseSO database, Action onClosed)
        {
            m_database = database;
            m_onClosed = onClosed;
            m_isClosing = false;
            SetViewerOnly(true);

            HideViewerImmediate();
            ShowViewer(card);
        }

        /// <summary>Viewer-only mode hides every sibling of the viewer (the grid panel).</summary>
        private void SetViewerOnly(bool viewerOnly)
        {
            m_viewerOnly = viewerOnly;
            if (m_viewerRoot == null) return;

            Transform viewer = m_viewerRoot.transform;
            Transform parent = viewer.parent;
            if (parent == null) return;

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child != viewer) child.gameObject.SetActive(!viewerOnly);
            }
        }

        private void RefreshGrid()
        {
            List<CardCollection.Entry> entries = CardCollection.BuildEntries(m_database);

            if (m_txtProgress != null)
            {
                m_txtProgress.text = $"{CardCollection.CountCollected(entries)}/{entries.Count}";
            }

            if (m_tileTemplate == null || m_gridContent == null) return;

            for (int i = 0; i < entries.Count; i++)
            {
                CollectionCardTile tile;
                if (i < m_tiles.Count)
                {
                    tile = m_tiles[i];
                }
                else
                {
                    tile = Instantiate(m_tileTemplate, m_gridContent);
                    tile.name = $"Tile_{i + 1}";
                    tile.HideNameplate();
                    m_tiles.Add(tile);
                }

                var entry = entries[i];
                tile.gameObject.SetActive(true);
                tile.Bind(entry.Card, entry.IsCollected, ResolveTheme(entry.Card), ShowViewer);
            }

            for (int i = entries.Count; i < m_tiles.Count; i++)
            {
                m_tiles[i].gameObject.SetActive(false);
            }

            if (m_scrollRect != null) m_scrollRect.verticalNormalizedPosition = 1f;
        }

        private TeammateCardThemeSO ResolveTheme(CharacterData card)
        {
            return card != null && m_database != null ? m_database.GetTheme(card.CardType) : null;
        }

        private void ShowViewer(CharacterData card)
        {
            if (card == null || m_viewerRoot == null || m_isClosing) return;

            m_viewerCardData = card;
            var theme = ResolveTheme(card);

            if (m_viewerFrame != null && theme != null && theme.CardBackgroundSprite != null)
            {
                m_viewerFrame.sprite = theme.CardBackgroundSprite;
                m_viewerFrame.color = theme.BackgroundTint;
            }

            ApplyViewerSprite(m_viewerBorder, theme != null ? theme.CardBorderSprite : null);
            ApplyViewerSprite(m_viewerNameplate, theme != null ? theme.NameplateSprite : null);

            if (m_viewerPortrait != null)
            {
                m_viewerPortrait.enabled = card.Avatar != null;
                m_viewerPortrait.sprite = card.Avatar;
                if (m_viewerPortraitFitter != null && card.Avatar != null && card.Avatar.rect.height > 0f)
                {
                    m_viewerPortraitFitter.aspectRatio = card.Avatar.rect.width / card.Avatar.rect.height;
                }
            }

            if (m_viewerName != null) m_viewerName.text = card.DisplayName;

            KillViewerTween();
            m_viewerRoot.SetActive(true);
            if (m_viewerCanvasGroup != null)
            {
                m_viewerCanvasGroup.alpha = 0f;
                m_viewerCanvasGroup.interactable = true;
                m_viewerCanvasGroup.blocksRaycasts = true;
            }
            if (m_viewerCard != null) m_viewerCard.localScale = Vector3.one * 0.6f;

            m_viewerTween = DOTween.Sequence().SetUpdate(true);
            if (m_viewerCanvasGroup != null)
            {
                m_viewerTween.Join(m_viewerCanvasGroup.DOFade(1f, ViewerShowDuration));
            }
            if (m_viewerCard != null)
            {
                m_viewerTween.Join(m_viewerCard.DOScale(1f, ViewerShowDuration).SetEase(Ease.OutBack));
            }
        }

        private static void ApplyViewerSprite(Image image, Sprite sprite)
        {
            if (image == null) return;
            image.enabled = sprite != null;
            if (sprite == null) return;
            image.sprite = sprite;
            image.type = sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
        }

        private void HideViewer()
        {
            if (m_viewerRoot == null || !m_viewerRoot.activeSelf) return;

            KillViewerTween();
            if (m_viewerCanvasGroup != null) m_viewerCanvasGroup.interactable = false;

            m_viewerTween = DOTween.Sequence().SetUpdate(true);
            if (m_viewerCanvasGroup != null)
            {
                m_viewerTween.Join(m_viewerCanvasGroup.DOFade(0f, ViewerHideDuration));
            }
            if (m_viewerCard != null)
            {
                m_viewerTween.Join(m_viewerCard.DOScale(0.8f, ViewerHideDuration).SetEase(Ease.InQuad));
            }
            m_viewerTween.OnComplete(() =>
            {
                HideViewerImmediate();
                if (m_viewerOnly) CloseScreen();
            });
        }

        private void HideViewerImmediate()
        {
            KillViewerTween();
            m_viewerCardData = null;
            if (m_viewerCard != null) m_viewerCard.localScale = Vector3.one;
            if (m_viewerCanvasGroup != null) m_viewerCanvasGroup.alpha = 1f;
            if (m_viewerRoot != null) m_viewerRoot.SetActive(false);
        }

        private bool IsViewerOpen => m_viewerRoot != null && m_viewerRoot.activeSelf;

        private void OpenViewerInfo()
        {
            if (m_viewerCardData == null) return;
            CardDetailScreenController.Open(
                m_viewerCardData,
                ResolveTheme(m_viewerCardData),
                GetComponentInParent<Canvas>());
        }

        private void KillViewerTween()
        {
            if (m_viewerTween != null)
            {
                m_viewerTween.Kill();
                m_viewerTween = null;
            }
        }

        public void OnKeyBack()
        {
            if (IsViewerOpen)
            {
                HideViewer();
                return;
            }
            CloseScreen();
        }

        private void CloseScreen()
        {
            if (m_isClosing) return;
            m_isClosing = true;
            KillViewerTween();

            var onClosed = m_onClosed;
            m_onClosed = null;
            Core.Close(this, () => onClosed?.Invoke());
        }

        public void SetEditorReferences(
            TextMeshProUGUI txtTitle,
            TextMeshProUGUI txtProgress,
            Button btnClose,
            ScrollRect scrollRect,
            RectTransform gridContent,
            CollectionCardTile tileTemplate,
            GameObject viewerRoot,
            CanvasGroup viewerCanvasGroup,
            Button btnViewerDim,
            RectTransform viewerCard,
            Image viewerFrame,
            Image viewerPortrait,
            AspectRatioFitter viewerPortraitFitter,
            TextMeshProUGUI viewerName,
            Button btnViewerInfo,
            Button btnViewerClose)
        {
            m_txtTitle = txtTitle;
            m_txtProgress = txtProgress;
            m_btnClose = btnClose;
            m_scrollRect = scrollRect;
            m_gridContent = gridContent;
            m_tileTemplate = tileTemplate;
            m_viewerRoot = viewerRoot;
            m_viewerCanvasGroup = viewerCanvasGroup;
            m_btnViewerDim = btnViewerDim;
            m_viewerCard = viewerCard;
            m_viewerFrame = viewerFrame;
            m_viewerPortrait = viewerPortrait;
            m_viewerPortraitFitter = viewerPortraitFitter;
            m_viewerName = viewerName;
            m_btnViewerInfo = btnViewerInfo;
            m_btnViewerClose = btnViewerClose;
        }
    }
}
