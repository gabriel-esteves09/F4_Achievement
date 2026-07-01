using F4_Achievement.Application.Interfaces;
using F4_Achievement.Application.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Services
{
    public class PlayerProfileService : IPlayerProfileService
    {
        private readonly IPlayerProfileRepository _repository;

        public PlayerProfileService(IPlayerProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PlayerProfileResponseDto>> GetAllAsync()
        {
            var profiles = await _repository.GetAllAsync();
            return profiles.Select(p => new PlayerProfileResponseDto
            {
                Id = p.Id,
                UserId = p.UserId,
                PlayerName = p.PlayerName,
                TotalXp = p.TotalXp,
                TotalAchievements = p.TotalAchievements,
                UpdatedAt = p.UpdatedAt
            });
        }

        public async Task<PlayerProfileResponseDto?> GetByUserIdAsync(Guid userId)
        {
            var profile = await _repository.GetByUserIdAsync(userId);
            if (profile is null) return null;

            return new PlayerProfileResponseDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                PlayerName = profile.PlayerName,
                TotalXp = profile.TotalXp,
                TotalAchievements = profile.TotalAchievements,
                UpdatedAt = profile.UpdatedAt
            };
        }
    }
}
