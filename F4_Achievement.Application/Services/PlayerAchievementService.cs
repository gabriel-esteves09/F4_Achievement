using F4_Achievement.Application.DTO;
using F4_Achievement.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Services
{
    public class PlayerAchievementService : IPlayerAchievementService
    {
        private readonly IPlayerAchievementRepository _repository;

        public PlayerAchievementService(IPlayerAchievementRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PlayerAchievementResponseDto>> GetAllAsync()
        {
            var achievements = await _repository.GetAllAsync();
            return achievements.Select(a => new PlayerAchievementResponseDto
            {
                Id = a.Id,
                UserId = a.UserId,
                PlayerName = a.PlayerName,
                AchievementId = a.AchievementId,
                AchievementName = a.AchievementName,
                GameTitle = a.GameTitle,
                XpReward = a.XpReward,
                UnlockedAt = a.UnlockedAt,
                ProcessedAt = a.ProcessedAt
            });
        }

        public async Task<IEnumerable<PlayerAchievementResponseDto>> GetByUserIdAsync(Guid userId)
        {
            var achievements = await _repository.GetByUserIdAsync(userId);
            return achievements.Select(a => new PlayerAchievementResponseDto
            {
                Id = a.Id,
                UserId = a.UserId,
                PlayerName = a.PlayerName,
                AchievementId = a.AchievementId,
                AchievementName = a.AchievementName,
                GameTitle = a.GameTitle,
                XpReward = a.XpReward,
                UnlockedAt = a.UnlockedAt,
                ProcessedAt = a.ProcessedAt
            });
        }
    }
}
