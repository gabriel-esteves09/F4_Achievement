using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.DTO
{
    public record PlayerAchievementResponseDto
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
        public string PlayerName { get; init; } = string.Empty;
        public Guid AchievementId { get; init; }
        public string AchievementName { get; init; } = string.Empty;
        public string GameTitle { get; init; } = string.Empty;
        public int XpReward { get; init; }
        public DateTime UnlockedAt { get; init; }
        public DateTime ProcessedAt { get; init; }
    }
}
