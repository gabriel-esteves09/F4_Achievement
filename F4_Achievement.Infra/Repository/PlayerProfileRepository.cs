using F4_Achievement.Application.Interfaces;
using F4_Achievement.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace F4_Achievement.Infra.Repository
{
    public class PlayerProfileRepository : IPlayerProfileRepository
    {
        private readonly AppDbContext _context;

        public PlayerProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PlayerProfile>> GetAllAsync()
        {
            return await _context.Profiles
                .AsNoTracking()
                .OrderByDescending(p => p.TotalXp)
                .ToListAsync();
        }

        public async Task<PlayerProfile?> GetByUserIdAsync(Guid userId)
        {
            return await _context.Profiles
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<PlayerProfile> CreateAsync(PlayerProfile playerProfile)
        {
            await _context.Profiles.AddAsync(playerProfile);
            await _context.SaveChangesAsync();
            return playerProfile;
        }

        public async Task<PlayerProfile> UpdateAsync(PlayerProfile playerProfile)
        {
            _context.Profiles.Update(playerProfile);
            await _context.SaveChangesAsync();
            return playerProfile;
        }
    }
}