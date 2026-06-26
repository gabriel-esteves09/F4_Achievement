using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace F4_Achievement.Domain.Entity
{
    public class PlayerProfile
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int TotalXp { get; set; } = 0;
        public int TotalAchievements { get; set; } = 0;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
