using F4_Achievement.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Interfaces
{
    public interface IPlayerProfileRepository
    {
        Task<IEnumerable<PlayerProfile>> GetAllAsync();
        Task<PlayerProfile?> GetByUserIdAsync(Guid userId);
        Task<PlayerProfile> CreateAsync(PlayerProfile playerProfile);
        Task<PlayerProfile> UpdateAsync(PlayerProfile playerProfile);
    }
}
