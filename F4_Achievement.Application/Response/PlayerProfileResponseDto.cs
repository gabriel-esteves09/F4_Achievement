using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Response
{
    public record PlayerProfileResponseDto
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
        public string PlayerName { get; init; } = string.Empty;
        public int TotalXp { get; init; }
        public int TotalAchievements { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}
