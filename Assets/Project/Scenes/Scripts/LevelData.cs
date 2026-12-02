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
    public string displayName;
    public CharacterData defaultPlayer;
    public CharacterData enemy;
    [Range(0f, 1f), Tooltip("At this fraction of enemy HP, survive the next enemy hit to win. Zero disables this objective.")]
    public float finalStandEnemyHealth;

    [Header("Enemy Attack Pacing")]
    [Min(0f), Tooltip("Số giây giữa 2 đòn đánh của địch. 0 = mặc định (~16.7s).")]
    public float enemyAttackInterval;
    [Tooltip("Địch ra đòn ngay khi trận bắt đầu (thanh tấn công bắt đầu rỗng).")]
    public bool enemyAttackOnStart;

    public float EnemyAttackInterval => enemyAttackInterval > 0f ? enemyAttackInterval : BattleBalance.DefaultEnemyAttackInterval;

    public List<LevelConversation> conversations = new List<LevelConversation>();
    public CreateItemReward itemReward;

    [Header("Story Video (Optional)")]
    public VideoClip videoClip;
    public TextAsset textJson;

    [Header("Player Support Override (Optional)")]
    [Tooltip("Bật để bỏ qua đội hình người chơi và dùng danh sách thẻ cố định bên dưới (để trống = không có support).")]
    public bool overridePlayerTeammates;
    public List<NTGH.Teammates.TeammateCardSO> fixedPlayerTeammates = new List<NTGH.Teammates.TeammateCardSO>();

    [Tooltip("Thẻ người chơi không được mang vào màn này dù đã sở hữu (nhân vật vắng mặt theo cốt truyện). " +
             "Thẻ đang ở phe địch (thẻ hỗ trợ của địch hoặc linkedCard của boss) đã tự động bị khóa, không cần thêm vào đây.")]
    public List<NTGH.Teammates.TeammateCardSO> lockedPlayerTeammates = new List<NTGH.Teammates.TeammateCardSO>();

    public enum TeammateLockReason { None, EnemySide, Absent, PlayerCharacter }

    /// <summary>
    /// Why the player cannot bring this card into the level: the character is the one the player controls
    /// (defaultPlayer.linkedCard), is on the enemy side (enemy support card or the enemy boss itself), or absent per story. Cards are matched by Id,
    /// falling back to asset reference when Id is empty.
    /// </summary>
    public TeammateLockReason GetPlayerTeammateLock(NTGH.Teammates.TeammateCardSO card)
    {
        if (card == null) return TeammateLockReason.None;

        if (defaultPlayer != null && SameCard(defaultPlayer.linkedCard, card)) return TeammateLockReason.PlayerCharacter;

        if (enemy != null)
        {
            if (SameCard(enemy.linkedCard, card)) return TeammateLockReason.EnemySide;
            if (ContainsCard(enemy.equippedTeammates, card)) return TeammateLockReason.EnemySide;
        }

        if (ContainsCard(lockedPlayerTeammates, card)) return TeammateLockReason.Absent;
        return TeammateLockReason.None;
    }

    public bool IsPlayerTeammateLocked(NTGH.Teammates.TeammateCardSO card) =>
        GetPlayerTeammateLock(card) != TeammateLockReason.None;

    static bool ContainsCard(List<NTGH.Teammates.TeammateCardSO> list, NTGH.Teammates.TeammateCardSO card)
    {
        if (list == null) return false;
        for (int i = 0; i < list.Count; i++)
        {
            if (SameCard(list[i], card)) return true;
        }
        return false;
    }

    static bool SameCard(NTGH.Teammates.TeammateCardSO a, NTGH.Teammates.TeammateCardSO b)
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

#if UNITY_EDITOR
    private void OnValidate()
    {
        ValidateTeammateSides();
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
