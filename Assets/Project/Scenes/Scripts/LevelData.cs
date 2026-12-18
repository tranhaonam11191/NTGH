using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public enum ConversationTrigger
{
    Start, PlayerHealth, EnemyHealth, End, TimeAfterFirstClick, Victory
}

[Serializable]
public class LevelConversation
{
    public ConversationTrigger trigger;
    [Range(0f, 1f), Tooltip("Fraction of maximum HP remaining")] public float healthThreshold;
    [Min(0f), Tooltip("Seconds of battle time since the first click")] public float delaySeconds;
    public List<ConversationData> lines = new List<ConversationData>();

    public bool Matches(ConversationTrigger moment, float previous, float current)
    {
        if (trigger != moment) return false;
        if (moment == ConversationTrigger.Start || moment == ConversationTrigger.End ||
            moment == ConversationTrigger.Victory) return true;
        if (moment == ConversationTrigger.TimeAfterFirstClick) return current >= delaySeconds;
        return current < previous && previous >= healthThreshold && current <= healthThreshold;
    }
}

[CreateAssetMenu(fileName = "Level", menuName = "NTGH/Level Data")]
public class LevelData : ScriptableObject
{
    [Tooltip("Tên màn tiếng Việt. Dịch qua bảng Items (LEVEL_<asset>_NAME); hiển thị bằng DisplayName.")]
    public string displayName;

    /// <summary>Level name in the current language.</summary>
    public string DisplayName => LocalizedContent.Get(LocalizedContent.LevelNameKey(name), displayName);
    public CharacterData defaultPlayer;
    public CharacterData enemy;
    [Range(0f, 1f), Tooltip("At this fraction of enemy HP, survive the next enemy hit to win. Zero disables this objective.")]
    public float finalStandEnemyHealth;

    [Header("Enemy Attack Pacing")]
    [Min(0f), Tooltip("Số giây giữa 2 đòn đánh của địch. 0 = mặc định (~16.7s). Nếu địch có hồi chiêu riêng (CharacterData.attackInterval) thì lấy số nhanh hơn.")]
    public float enemyAttackInterval;
    [Tooltip("Địch ra đòn ngay khi trận bắt đầu (thanh tấn công bắt đầu rỗng).")]
    public bool enemyAttackOnStart;

    /// <summary>Seconds between enemy hits: the faster of the level's pace and the enemy character's own cooldown.</summary>
    public float EnemyAttackInterval
    {
        get
        {
            float interval = enemyAttackInterval > 0f ? enemyAttackInterval : BattleBalance.DefaultEnemyAttackInterval;
            return enemy != null && enemy.attackInterval > 0f ? Mathf.Min(interval, enemy.attackInterval) : interval;
        }
    }

    [Header("Stage (1.7.0)")]
    [Tooltip("Nền sân khấu của màn (1440x800, góc máy chuẩn, xem docs/Battle/Fighter.md). Trống = nền mặc định của màn Game.")]
    public Sprite stageBackground;
    [Range(0f, 1f), Tooltip("Vị trí đường chân nhân vật trên nền, tính từ đáy ảnh theo tỉ lệ chiều cao (0.15 = 15%).")]
    public float stageGroundY = 0.15f;

    [Header("Enemy Support")]
    [Tooltip("Thẻ hỗ trợ của địch trong màn này (tối đa 3, để trống = địch không có support). " +
             "Thẻ người chơi chưa có sẽ hiện hiệu ứng mở thẻ mới và được nhận ngay đầu trận.")]
    public List<CharacterData> enemyTeammates = new List<CharacterData>();

    public List<LevelConversation> conversations = new List<LevelConversation>();
    public CreateItemReward itemReward;

    [Header("Story Video (Optional)")]
    public VideoClip videoClip;
    [Tooltip("Phụ đề của video (StoryVideoCuesData). Mỗi cue có id để dịch qua bảng VideoSubs.")]
    public TextAsset textJson;
    [Tooltip("Bản video riêng cho từng ngôn ngữ (chỉ khi video có chữ in sẵn). Thiếu ngôn ngữ nào thì phát videoClip.")]
    public List<LocalizedVideoClip> videoClipVariants = new List<LocalizedVideoClip>();

    /// <summary>Story video to play in the current language. Watched-state keys keep using <see cref="videoClip"/>.</summary>
    public VideoClip GetStoryVideoClip() => LocalizedContent.PickClip(videoClip, videoClipVariants);

    [Header("Player Support Override (Optional)")]
    [Tooltip("Bật để bỏ qua đội hình người chơi và dùng danh sách thẻ cố định bên dưới (để trống = không có support).")]
    public bool overridePlayerTeammates;
    public List<CharacterData> fixedPlayerTeammates = new List<CharacterData>();

    [Tooltip("Thẻ người chơi không được mang vào màn này dù đã sở hữu (nhân vật vắng mặt theo cốt truyện). " +
             "Thẻ đang ở phe địch (thẻ hỗ trợ của địch hoặc linkedCard của boss) đã tự động bị khóa, không cần thêm vào đây.")]
    public List<CharacterData> lockedPlayerTeammates = new List<CharacterData>();

    public enum TeammateLockReason { None, EnemySide, Absent, PlayerCharacter }

    /// <summary>
    /// Why the player cannot bring this card into the level: the character is the one the player controls
    /// (defaultPlayer.Card), is on the enemy side (enemy support card or the enemy boss itself), or absent per story. Cards are matched by Id,
    /// falling back to asset reference when Id is empty.
    /// </summary>
    public TeammateLockReason GetPlayerTeammateLock(CharacterData card)
    {
        if (card == null) return TeammateLockReason.None;

        if (defaultPlayer != null && SameCard(defaultPlayer.Card, card)) return TeammateLockReason.PlayerCharacter;

        if (enemy != null && SameCard(enemy.Card, card)) return TeammateLockReason.EnemySide;
        if (ContainsCard(enemyTeammates, card)) return TeammateLockReason.EnemySide;

        if (ContainsCard(lockedPlayerTeammates, card)) return TeammateLockReason.Absent;
        return TeammateLockReason.None;
    }

    public bool IsPlayerTeammateLocked(CharacterData card) =>
        GetPlayerTeammateLock(card) != TeammateLockReason.None;

    static bool ContainsCard(List<CharacterData> list, CharacterData card)
    {
        if (list == null) return false;
        for (int i = 0; i < list.Count; i++)
        {
            if (SameCard(list[i], card)) return true;
        }
        return false;
    }

    static bool SameCard(CharacterData a, CharacterData b)
    {
        if (a == null || b == null) return false;
        if (a == b) return true;
        return !string.IsNullOrEmpty(a.Id) && a.Id == b.Id;
    }

    public bool HasStoryVideo => videoClip != null;
    public string GetStoryVideoKey() => videoClip != null ? $"{name}_{videoClip.name}" : string.Empty;

    public string GetConversationKey(int conversationIndex)
    {
        if (conversations == null || conversationIndex < 0 || conversationIndex >= conversations.Count)
        {
            return string.Empty;
        }

        var group = conversations[conversationIndex];
        if (group == null)
        {
            return string.Empty;
        }

        return $"{name}_conv_{conversationIndex}_{group.trigger}";
    }

    public bool HasCombatants => defaultPlayer != null && defaultPlayer.Character != null &&
        defaultPlayer.Character.health > 0 && enemy != null && enemy.Character != null &&
        enemy.Character.health > 0;

    /// <summary>
    /// Shop cards (gold / ads) must never appear in the story. Lists every place in this level that breaks it:
    /// the fighters themselves, the enemy support cards, the fixed player support and dialogue card rewards.
    /// </summary>
    public List<string> FindShopCardsInStory()
    {
        var issues = new List<string>();
        if (defaultPlayer != null && defaultPlayer.Card != null && defaultPlayer.Card.IsShopCard)
            issues.Add($"defaultPlayer = '{defaultPlayer.Card.DisplayName}'");
        if (enemy != null && enemy.Card != null && enemy.Card.IsShopCard)
            issues.Add($"enemy = '{enemy.Card.DisplayName}'");
        AddShopCards(issues, "enemyTeammates", enemyTeammates);
        AddShopCards(issues, "fixedPlayerTeammates", fixedPlayerTeammates);
        if (conversations != null)
        {
            for (int i = 0; i < conversations.Count; i++)
            {
                var lines = conversations[i]?.lines;
                if (lines == null) continue;
                for (int j = 0; j < lines.Count; j++)
                {
                    AddShopCards(issues, $"conversations[{i}].lines[{j}] thẻ thưởng", lines[j]?.rewardTeammateCards);
                }
            }
        }
        return issues;
    }

    static void AddShopCards(List<string> issues, string where, List<CharacterData> cards)
    {
        if (cards == null) return;
        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i] != null ? cards[i].Card : null;
            if (card != null && card.IsShopCard) issues.Add($"{where} có '{card.DisplayName}'");
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        ValidateTeammateSides();
        var shopIssues = FindShopCardsInStory();
        if (shopIssues.Count > 0)
        {
            Debug.LogWarning(
                $"[LevelData] '{name}': thẻ Shop (mở bằng vàng/quảng cáo) không được nằm trong cốt truyện: {string.Join("; ", shopIssues)}. " +
                "Đổi nguồn mở của thẻ về Story hoặc bỏ thẻ khỏi màn này.",
                this);
        }
        if (conversations == null) return;

        for (int i = 0; i < conversations.Count; i++)
        {
            var group = conversations[i];
            if (group == null || group.lines == null) continue;

            for (int j = 0; j < group.lines.Count; j++)
            {
                var line = group.lines[j];
                if (line?.rewardTeammateCards == null) continue;

                if (line.rewardTeammateCards.Count > ConversationData.MaxRewardCardsPerLine)
                {
                    Debug.LogWarning(
                        $"[LevelData] '{name}' conversation[{i}].lines[{j}] có {line.rewardTeammateCards.Count} thẻ thưởng, vượt giới hạn {ConversationData.MaxRewardCardsPerLine} thẻ/lần.",
                        this);
                }
            }
        }
    }

    private void ValidateTeammateSides()
    {
        const int maxSlots = NTGH.Teammates.TeammateCardDatabaseSO.MaxSquadSlots;
        if (enemyTeammates != null && enemyTeammates.Count > maxSlots)
        {
            Debug.LogWarning(
                $"[LevelData] '{name}' enemyTeammates có {enemyTeammates.Count} thẻ, chỉ {maxSlots} thẻ đầu được dùng.",
                this);
        }

        if (!overridePlayerTeammates || fixedPlayerTeammates == null) return;

        for (int i = 0; i < fixedPlayerTeammates.Count; i++)
        {
            var card = fixedPlayerTeammates[i];
            var reason = GetPlayerTeammateLock(card);
            if (reason == TeammateLockReason.None) continue;

            string detail = reason == TeammateLockReason.EnemySide
                ? "cũng đang ở phe địch (thẻ hỗ trợ của địch hoặc linkedCard của boss)"
                : reason == TeammateLockReason.PlayerCharacter
                    ? "chính là nhân vật người chơi điều khiển (linkedCard của defaultPlayer)"
                    : "nằm trong lockedPlayerTeammates";
            Debug.LogWarning(
                $"[LevelData] '{name}' fixedPlayerTeammates[{i}] = '{card.DisplayName}' {detail}. Thẻ này sẽ bị bỏ khỏi phe người chơi khi vào trận.",
                this);
        }
    }
#endif
}
