using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace F4_Achievement.Domain.Entity
{
    public class PlayerAchievement
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public Guid AchievementId { get; set; }
        public string AchievementName { get; set; } = string.Empty;
        public string GameTitle { get; set; } = string.Empty;
        public int XpReward { get; set; }
        public DateTime UnlockedAt { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}
