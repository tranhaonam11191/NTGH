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

    [Tooltip("Key trong bảng Story (STORY_<asset>_<số>). Gán bằng NTGH > Localization > Content > Assign Keys; không sửa tay, không dùng lại.")]
    public string key;

    [Tooltip("Tên người nói (tiếng Việt, ví dụ 'Tường Chảy', '???'). Dịch qua bảng Names. Để trống nếu là lời dẫn.")]
    public string speaker;

    [Tooltip("Câu thoại tiếng Việt (không kèm tên người nói). Bản gốc để dịch sang bảng Story.")]
    public string content;

    public Sprite imgCharacter;
    public bool isPlayer;

    [Tooltip("Phóng ảnh to gấp đôi bình thường và căn giữa khung thoại (text bên dưới giữ nguyên).")]
    public bool enlargeImage;

    [Header("Free Card Reward (Optional)")]
    [Tooltip("Kéo 1-3 thẻ đồng đội tặng miễn phí khi thoại chạy đến dòng này.")]
    public List<CharacterData> rewardTeammateCards = new List<CharacterData>();

    [Header("Inline Cutscene Video (Optional)")]
    [Tooltip("Phát video này trong screen Story trước khi hiện câu thoại của dòng (nếu có).")]
    public VideoClip videoClip;

    [Tooltip("Bản video riêng cho từng ngôn ngữ (chỉ khi video có chữ in sẵn). Thiếu ngôn ngữ nào thì phát videoClip.")]
    public List<LocalizedVideoClip> videoClipVariants = new List<LocalizedVideoClip>();

    /// <summary>Clip to play in the current language.</summary>
    public VideoClip GetVideoClip() => LocalizedContent.PickClip(videoClip, videoClipVariants);

    /// <summary>Line text in the current language: <c>Speaker: text</c>, or the text alone when there is no speaker.</summary>
    public string GetDisplayText()
    {
        string text = LocalizedContent.Get(key, content);
        if (string.IsNullOrWhiteSpace(speaker))
            return text;
        string name = LocalizedContent.Name(speaker);
        return string.IsNullOrEmpty(text) ? name : $"{name}: {text}";
    }

    const int MaxSpeakerLength = 32;
    const int MaxSpeakerWords = 4;

    /// <summary>
    /// Moves a leading <c>"Name: "</c> out of <paramref name="content"/> into <paramref name="speaker"/> when the speaker
    /// is empty or is that same name (old data wrote the name into the line).
    /// </summary>
    public static void SplitSpeaker(ref string speaker, ref string content)
    {
        if (!TrySplitSpeaker(content, out string name, out string text))
            return;
        if (string.IsNullOrWhiteSpace(speaker) || string.Equals(speaker.Trim(), name, StringComparison.OrdinalIgnoreCase))
        {
            speaker = name;
            content = text;
        }
    }

    /// <summary>
    /// Splits <c>"Tường Chảy: Bọn mày…"</c> into name and text. The name is at most 4 words without sentence
    /// punctuation; <c>???</c> counts as a name.
    /// </summary>
    public static bool TrySplitSpeaker(string line, out string name, out string text)
    {
        name = null;
        text = line;
        if (string.IsNullOrEmpty(line))
            return false;

        int colon = line.IndexOf(':');
        if (colon <= 0 || colon > MaxSpeakerLength || colon + 1 >= line.Length || !char.IsWhiteSpace(line[colon + 1]))
            return false;

        string candidate = line.Substring(0, colon).Trim();
        if (candidate.Length == 0 || candidate.IndexOf('\n') >= 0)
            return false;

        bool allQuestionMarks = candidate.Trim('?').Length == 0;
        if (!allQuestionMarks)
        {
            if (candidate.IndexOfAny(new[] { '.', '!', '?', ',', ';', '"', '“', '”', '(', ')' }) >= 0)
                return false;
            if (candidate.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length > MaxSpeakerWords)
                return false;
        }

        name = candidate;
        text = line.Substring(colon + 1).Trim();
        return true;
    }

    public bool HasText => !string.IsNullOrWhiteSpace(content) || !string.IsNullOrWhiteSpace(speaker) || imgCharacter != null;
    public bool HasVideo => videoClip != null;
    public bool HasDialogueContent => HasText || HasVideo;
    public bool HasRewardCards => rewardTeammateCards != null && rewardTeammateCards.Count > 0;
}
