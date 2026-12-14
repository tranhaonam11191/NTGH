using System;
using System.Collections;
using System.Collections.Generic;
using NTGH.Teammates;
using NTGH.UI;
using UnityEngine;
using UnityEngine.UI;
using SS.UI;

public class StoryController : MonoBehaviour, IKeyBack
{
    readonly Queue<ConversationData> m_Lines = new Queue<ConversationData>();
    readonly List<string> m_NewlyUnlockedCardIds = new List<string>();
    Action<IReadOnlyList<string>> m_OnClosed;
    ConversationData m_CurrentLineData;
    bool m_WaitingForReward;
    bool m_Closing;
    const float ScrollDuration = 0.16f;
    const float RevealDuration = 0.12f;

    [SerializeField] ScrollRect _scrollView;
    [SerializeField] GameObject _storyPanel;
    [SerializeField] Conversation _playerConversation;
    [SerializeField] Conversation _enemyConversation;

    [Header("Inline Cutscene Video")]
    [Tooltip("Overlay RawImage + VideoPlayer phát ConversationData.videoClip. Nếu để trống sẽ tự tạo lúc chạy.")]
    [SerializeField] StoryInlineVideoView m_InlineVideo;
    bool m_PlayingVideo;

    Conversation _currentConversation;
    ConversationPool _conversationPool;
    readonly List<Conversation> _activeConversations = new List<Conversation>();

    public static void Show(IEnumerable<ConversationData> lines, Action onClosed, bool showBattleShield = false)
    {
        Show(lines, _ => onClosed?.Invoke(), showBattleShield);
    }

    public static void Show(
        IEnumerable<ConversationData> lines,
        Action<IReadOnlyList<string>> onClosedWithNewCards,
        bool showBattleShield = false)
    {
        var hideAnimation = showBattleShield ? ScreenAnimation.FadeHide : ScreenAnimation.None;
        Core.Add<StoryController>("Story", ScreenAnimation.None, hideAnimation,
            onScreenLoad: story => story.Setup(lines, onClosedWithNewCards), hasShield: showBattleShield, shieldAlpha: 0.5f);
    }

    void Setup(IEnumerable<ConversationData> lines, Action<IReadOnlyList<string>> onClosed)
    {
        m_OnClosed = onClosed;
        m_NewlyUnlockedCardIds.Clear();
        m_CurrentLineData = null;
        m_WaitingForReward = false;
        m_Closing = false;
        m_PlayingVideo = false;
        _conversationPool = ConversationPool.Instance;
        if (lines != null)
        {
            foreach (var line in lines)
            {
                if (line != null) m_Lines.Enqueue(line);
            }
        }
        ShowConversation();
    }

    void ShowConversation()
    {
        while (m_Lines.Count > 0)
        {
            var conversationData = m_Lines.Dequeue();
            if (!conversationData.HasDialogueContent)
            {
                var rewardOnlyCards = CollectUnownedRewardCards(conversationData);
                if (rewardOnlyCards.Count > 0)
                {
                    _currentConversation = null;
                    m_CurrentLineData = null;
                    ShowRewardsBatched(rewardOnlyCards, 0, ShowConversation);
                    return;
                }
                continue;
            }

            if (conversationData.HasVideo)
            {
                PlayLineVideo(conversationData);
                return;
            }

            ShowLineDialogue(conversationData);
            return;
        }

        m_Closing = true;
        StartCoroutine(CloseStory());
    }

    void PlayLineVideo(ConversationData conversationData)
    {
        m_CurrentLineData = conversationData;
        _currentConversation = null;
        m_PlayingVideo = true;

        if (m_InlineVideo == null)
        {
            m_InlineVideo = StoryInlineVideoView.Build(transform);
        }

        m_InlineVideo.Play(conversationData.GetVideoClip(), () =>
        {
            m_PlayingVideo = false;
            if (m_Closing) return;

            if (conversationData.HasText)
            {
                ShowLineDialogue(conversationData);
            }
            else
            {
                // Video-only line: grant its reward cards (if any) then move to the next line.
                TryShowPendingRewardsAndContinue();
            }
        });
    }

    void ShowLineDialogue(ConversationData conversationData)
    {
        m_CurrentLineData = conversationData;
        Conversation prefab = conversationData.isPlayer ? _playerConversation : _enemyConversation;
        Conversation conversation = _conversationPool.Rent(prefab, _storyPanel.transform);
        _activeConversations.Add(conversation);
        _currentConversation = null;
        conversation.Visibility.alpha = 0f;
        conversation.Setup(conversationData);
        StartCoroutine(ScrollAndReveal(conversation));
    }

    void ReturnConversations()
    {
        if (_conversationPool != null)
        {
            foreach (Conversation conversation in _activeConversations)
            {
                _conversationPool.Return(conversation);
            }
        }

        _activeConversations.Clear();
        _currentConversation = null;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        m_PlayingVideo = false;
        if (m_InlineVideo != null) m_InlineVideo.StopAndRelease();
        ReturnConversations();
    }

    IEnumerator ScrollAndReveal(Conversation conversation)
    {
        // The hidden row participates in the normal canvas layout pass.
        yield return null;

        // Each row nests ContentSizeFitters (text -> row layout group -> panel), so its final
        // height settles a frame late. Measuring before that made a row that just overflowed
        // the viewport (e.g. Dũng's 2nd line in Lv1) skip the scroll entirely.
        RebuildConversationLayout(conversation);

        if (_scrollView.content.rect.height > _scrollView.viewport.rect.height)
        {
            _scrollView.StopMovement();
            float start = Mathf.Clamp01(_scrollView.verticalNormalizedPosition);
            if (start > 0f)
            {
                for (float elapsed = 0f; elapsed < ScrollDuration; elapsed += Time.unscaledDeltaTime)
                {
                    float remaining = 1f - elapsed / ScrollDuration;
                    _scrollView.verticalNormalizedPosition = start * remaining * remaining;
                    yield return null;
                }
                _scrollView.verticalNormalizedPosition = 0f;
            }
        }

        for (float elapsed = 0f; elapsed < RevealDuration; elapsed += Time.unscaledDeltaTime)
        {
            conversation.Visibility.alpha = elapsed / RevealDuration;
            yield return null;
        }
        conversation.Visibility.alpha = 1f;

        // Late size changes (character portrait AspectRatioFitter) can still grow the row: stay pinned to the bottom.
        RebuildConversationLayout(conversation);
        if (_scrollView.content.rect.height > _scrollView.viewport.rect.height)
        {
            _scrollView.verticalNormalizedPosition = 0f;
        }
        _currentConversation = conversation;
    }

    void RebuildConversationLayout(Conversation conversation)
    {
        var row = conversation.transform as RectTransform;
        if (row != null)
        {
            // Twice: the nested fitters need a second pass to report the settled child height.
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);
        }

        var content = _scrollView.content;
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }
    void Update()
    {
        if (m_Closing || m_WaitingForReward || m_PlayingVideo || _currentConversation == null) return;
        if (Input.GetMouseButtonDown(0))
        {
            Advance();
        }
        else if (m_Lines.Count == 0 && _currentConversation.IsComplete)
        {
            TryShowPendingRewardsAndContinue();
        }
    }

    public void OnKeyBack()
    {
        if (m_PlayingVideo)
        {
            if (m_InlineVideo != null) m_InlineVideo.RequestSkip();
            return;
        }
        Advance();
    }

    void Advance()
    {
        if (m_Closing || m_WaitingForReward || m_PlayingVideo || _currentConversation == null) return;
        if (!_currentConversation.IsComplete) _currentConversation.SkipTyping();
        else TryShowPendingRewardsAndContinue();
    }

    void TryShowPendingRewardsAndContinue()
    {
        var line = m_CurrentLineData;
        m_CurrentLineData = null;

        var unownedCards = CollectUnownedRewardCards(line);
        if (unownedCards.Count > 0)
        {
            ShowRewardsBatched(unownedCards, 0, ShowConversation);
            return;
        }

        ShowConversation();
    }

    List<CharacterData> CollectUnownedRewardCards(ConversationData line)
    {
        var result = new List<CharacterData>();
        if (line == null || !line.HasRewardCards) return result;

        User.EnsureLoaded();
        var seenIds = new HashSet<string>();

        for (int i = 0; i < line.rewardTeammateCards.Count; i++)
        {
            var card = line.rewardTeammateCards[i];
            if (card == null || string.IsNullOrEmpty(card.Id)) continue;
            // Shop cards (gold / ads) are never given by the story; LevelData.OnValidate warns about them.
            if (card.IsShopCard) continue;
            if (!seenIds.Add(card.Id)) continue;
            if (User.data != null && User.data.IsTeammateUnlocked(card.Id)) continue;

            result.Add(card);
        }

        // Companion cards ("mở thẻ cùng", e.g. Hạt Tiêu with Trần Hạo Nam) are revealed in the same reward flow.
        return TeammateCompanionUnlock.ExpandWithCompanions(result, User.data);
    }

    void ShowRewardsBatched(List<CharacterData> cards, int startIndex, Action onAllDone)
    {
        if (cards == null || startIndex >= cards.Count)
        {
            m_WaitingForReward = false;
            onAllDone?.Invoke();
            return;
        }

        m_WaitingForReward = true;

        var pending = startIndex == 0 ? cards : cards.GetRange(startIndex, cards.Count - startIndex);

        // Every card is granted & saved up front; the reward screen reveals them
        // at most MaxCardsPerReveal at a time and queues the rest for its next screens.
        UnlockRewardBatch(pending);

        var database = SOManager.instance != null ? SOManager.instance.TeammateDatabase : null;
        TeammateCardRewardController.Open(
            database,
            pending,
            onClaimed: () =>
            {
                m_WaitingForReward = false;
                onAllDone?.Invoke();
            },
            callerCanvas: GetComponentInParent<Canvas>());
    }

    void UnlockRewardBatch(List<CharacterData> batch)
    {
        if (batch == null || batch.Count == 0) return;

        User.EnsureLoaded();
        if (User.data == null) return;

        bool changed = false;
        for (int i = 0; i < batch.Count; i++)
        {
            var card = batch[i];
            if (card == null || string.IsNullOrEmpty(card.Id)) continue;

            if (User.data.UnlockTeammate(card.Id, markAsNew: true))
            {
                changed = true;
                if (!m_NewlyUnlockedCardIds.Contains(card.Id))
                {
                    m_NewlyUnlockedCardIds.Add(card.Id);
                }
            }
        }

        if (changed)
        {
            User.Save();
        }
    }

    IEnumerator CloseStory()
    {
        yield return new WaitForSecondsRealtime(1f);
        ReturnConversations();
        var onClosed = m_OnClosed;
        var unlockedCopy = new List<string>(m_NewlyUnlockedCardIds);
        Core.Close(this, () => onClosed?.Invoke(unlockedCopy));
    }
}
