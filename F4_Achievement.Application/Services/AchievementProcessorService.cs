using F4_Achievement.Application.Interfaces;
using Shared.Messages;
using F4_Achievement.Domain.Entity;

namespace F4_Achievement.Application.Services
{
    public class AchievementProcessorService : IAchievementProcessorService
    {
        private readonly IPlayerAchievementRepository _achievementRepository;
        private readonly IPlayerProfileRepository _profileRepository;

        public AchievementProcessorService(
            IPlayerAchievementRepository achievementRepository,
            IPlayerProfileRepository profileRepository)
        {
            _achievementRepository = achievementRepository;
            _profileRepository = profileRepository;
        }

        public async Task ProcessAsync(AchievementUnlockedMessage message)
        {
            // Salva a conquista do jogador
            var playerAchievement = new PlayerAchievement
            {
                UserId = message.UserId,
                PlayerName = message.PlayerName,
                AchievementId = message.AchievementId,
                AchievementName = message.AchievementName,
                GameTitle = message.GameTitle,
                XpReward = message.XpReward,
                UnlockedAt = message.UnlockedAt,
                ProcessedAt = DateTime.UtcNow
            };

            await _achievementRepository.CreateAsync(playerAchievement);

            // Atualiza ou cria o perfil do jogador
            var profile = await _profileRepository.GetByUserIdAsync(message.UserId);

            if (profile is null)
            {
                profile = new PlayerProfile
                {
                    UserId = message.UserId,
                    PlayerName = message.PlayerName,
                    TotalXp = message.XpReward,
                    TotalAchievements = 1,
                    UpdatedAt = DateTime.UtcNow
                };

                await _profileRepository.CreateAsync(profile);
            }
            else
            {
                profile.TotalXp += message.XpReward;
                profile.TotalAchievements += 1;
                profile.UpdatedAt = DateTime.UtcNow;

                await _profileRepository.UpdateAsync(profile);
            }
        }
    }
}