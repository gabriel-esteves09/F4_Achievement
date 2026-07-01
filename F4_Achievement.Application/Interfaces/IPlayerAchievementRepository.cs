using F4_Achievement.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Interfaces
{
    public interface IPlayerAchievementRepository
    {
        Task<IEnumerable<PlayerAchievement>> GetAllAsync();
        Task<IEnumerable<PlayerAchievement>> GetByUserIdAsync(Guid userId);
        Task<PlayerAchievement> CreateAsync(PlayerAchievement playerAchievement);
    }
}
