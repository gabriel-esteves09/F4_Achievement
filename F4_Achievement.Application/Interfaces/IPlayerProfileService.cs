using F4_Achievement.Application.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Interfaces
{
    public interface IPlayerProfileService
    {
        Task<IEnumerable<PlayerProfileResponseDto>> GetAllAsync();
        Task<PlayerProfileResponseDto?> GetByUserIdAsync(Guid userId);
    }
}
