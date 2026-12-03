using System;
using System.Collections.Generic;
using NTGH.Teammates;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "StoryConversation", menuName = "NTGH/Story Conversation")]
public class StoryConversations : ScriptableObject
{
    public ConversationData[] conversations;
}
[Serializable]
public class ConversationData
{
    public const int MaxRewardCardsPerLine = 3;

    public string content;

    public Sprite imgCharacter;
    public bool isPlayer;

    [Tooltip("Phóng ảnh to gấp đôi bình thường và căn giữa khung thoại (text bên dưới giữ nguyên).")]
    public bool enlargeImage;

    [Header("Free Card Reward (Optional)")]
    [Tooltip("Kéo 1-3 thẻ đồng đội tặng miễn phí khi thoại chạy đến dòng này.")]
    public List<TeammateCardSO> rewardTeammateCards = new List<TeammateCardSO>();

    [Header("Inline Cutscene Video (Optional)")]
    [Tooltip("Phát video này trong screen Story trước khi hiện câu thoại của dòng (nếu có).")]
    public VideoClip videoClip;

    public bool HasText => !string.IsNullOrWhiteSpace(content) || imgCharacter != null;
    public bool HasVideo => videoClip != null;
    public bool HasDialogueContent => HasText || HasVideo;
    public bool HasRewardCards => rewardTeammateCards != null && rewardTeammateCards.Count > 0;
}
