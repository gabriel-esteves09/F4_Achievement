using F4_Achievement.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Interfaces
{
    public interface IPlayerAchievementService
    {
        Task<IEnumerable<PlayerAchievementResponseDto>> GetAllAsync();
        Task<IEnumerable<PlayerAchievementResponseDto>> GetByUserIdAsync(Guid userId);
    }
}
