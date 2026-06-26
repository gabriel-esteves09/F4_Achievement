
namespace Shared.Messages
{
    public record AchievementUnlockedMessage
    {
        public Guid UserId { get; init; }
        public Guid AchievementId { get; init; }
        public string AchievementName { get; init; } = string.Empty;
        public string PlayerName { get; init; } = string.Empty;
        public string GameTitle { get; init; } = string.Empty;
        public int XpReward { get; init; }
        public DateTime UnlockedAt { get; init; }
    }
}
