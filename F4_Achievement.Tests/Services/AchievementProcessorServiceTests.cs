using F4_Achievement.Application.Interfaces;
using F4_Achievement.Application.Services;
using F4_Achievement.Domain.Entity;
using FluentAssertions;
using Moq;
using Shared.Messages;
using System.Timers;

namespace F4_Achievement.Tests.Services
{
    public class AchievementProcessorServiceTests
    {
        private readonly Mock<IPlayerAchievementRepository> _achievementRepoMock;
        private readonly Mock<IPlayerProfileRepository> _profileRepoMock;
        private readonly AchievementProcessorService _service;

        public AchievementProcessorServiceTests()
        {
            _achievementRepoMock = new Mock<IPlayerAchievementRepository>();
            _profileRepoMock = new Mock<IPlayerProfileRepository>();
            _service = new AchievementProcessorService(
                _achievementRepoMock.Object,
                _profileRepoMock.Object);
        }

        [Fact]
        public async Task ProcessAsync_WhenProfileNotExists_ShouldCreateProfile()
        {
            // Arrange
            var message = new AchievementUnlockedMessage
            {
                UserId = Guid.NewGuid(),
                AchievementId = Guid.NewGuid(),
                AchievementName = "Sobrevivente",
                GameTitle = "The Last of Us",
                XpReward = 500,
                UnlockedAt = DateTime.UtcNow
            };

            _profileRepoMock.Setup(r => r.GetByUserIdAsync(message.UserId))
                .ReturnsAsync((PlayerProfile?)null);

            _achievementRepoMock.Setup(r => r.CreateAsync(It.IsAny<PlayerAchievement>()))
                .ReturnsAsync((PlayerAchievement a) => a);

            _profileRepoMock.Setup(r => r.CreateAsync(It.IsAny<PlayerProfile>()))
                .ReturnsAsync((PlayerProfile p) => p);

            // Act
            await _service.ProcessAsync(message);

            // Assert
            _profileRepoMock.Verify(r => r.CreateAsync(It.Is<PlayerProfile>(p =>
                p.UserId == message.UserId &&
                p.TotalXp == 500 &&
                p.TotalAchievements == 1)), Times.Once);

            _achievementRepoMock.Verify(r => r.CreateAsync(It.IsAny<PlayerAchievement>()), Times.Once);
        }

        [Fact]
        public async Task ProcessAsync_WhenProfileExists_ShouldUpdateProfile()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var message = new AchievementUnlockedMessage
            {
                UserId = userId,
                AchievementId = Guid.NewGuid(),
                AchievementName = "Elden Lord",
                GameTitle = "Elden Ring",
                XpReward = 1000,
                UnlockedAt = DateTime.UtcNow
            };

            var existingProfile = new PlayerProfile
            {
                UserId = userId,
                TotalXp = 500,
                TotalAchievements = 1
            };

            _profileRepoMock.Setup(r => r.GetByUserIdAsync(userId))
                .ReturnsAsync(existingProfile);

            _achievementRepoMock.Setup(r => r.CreateAsync(It.IsAny<PlayerAchievement>()))
                .ReturnsAsync((PlayerAchievement a) => a);

            _profileRepoMock.Setup(r => r.UpdateAsync(It.IsAny<PlayerProfile>()))
                .ReturnsAsync((PlayerProfile p) => p);

            // Act
            await _service.ProcessAsync(message);

            // Assert
            _profileRepoMock.Verify(r => r.UpdateAsync(It.Is<PlayerProfile>(p =>
                p.TotalXp == 1500 &&
                p.TotalAchievements == 2)), Times.Once);

            _profileRepoMock.Verify(r => r.CreateAsync(It.IsAny<PlayerProfile>()), Times.Never);
        }

        [Fact]
        public async Task ProcessAsync_ShouldSavePlayerAchievement()
        {
            // Arrange
            var message = new AchievementUnlockedMessage
            {
                UserId = Guid.NewGuid(),
                AchievementId = Guid.NewGuid(),
                AchievementName = "Campeão",
                GameTitle = "FIFA 25",
                XpReward = 300,
                UnlockedAt = DateTime.UtcNow
            };

            _profileRepoMock.Setup(r => r.GetByUserIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((PlayerProfile?)null);

            _achievementRepoMock.Setup(r => r.CreateAsync(It.IsAny<PlayerAchievement>()))
                .ReturnsAsync((PlayerAchievement a) => a);

            _profileRepoMock.Setup(r => r.CreateAsync(It.IsAny<PlayerProfile>()))
                .ReturnsAsync((PlayerProfile p) => p);

            // Act
            await _service.ProcessAsync(message);

            // Assert
            _achievementRepoMock.Verify(r => r.CreateAsync(It.Is<PlayerAchievement>(a =>
                a.AchievementName == "Campeão" &&
                a.GameTitle == "FIFA 25" &&
                a.XpReward == 300)), Times.Once);
        }
    }
}