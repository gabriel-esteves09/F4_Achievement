using F4_Achievement.Application.Interfaces;
using F4_Achievement.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace F4_Achievement.Infra.Repository
{
    public class PlayerAchievementRepository : IPlayerAchievementRepository
    {
        private readonly AppDbContext _context;

        public PlayerAchievementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PlayerAchievement>> GetAllAsync()
        {
            return await _context.Achievements
                .AsNoTracking()
                .OrderByDescending(p => p.ProcessedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PlayerAchievement>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Achievements
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        public async Task<PlayerAchievement> CreateAsync(PlayerAchievement playerAchievement)
        {
            await _context.Achievements.AddAsync(playerAchievement);
            await _context.SaveChangesAsync();
            return playerAchievement;
        }
    }
}