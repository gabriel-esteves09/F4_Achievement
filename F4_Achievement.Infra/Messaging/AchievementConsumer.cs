using F4_Achievement.Application.Interfaces;
using Shared.Messages;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace F4_Achievement.Infra.Messaging
{
    public class AchievementConsumer : IConsumer<AchievementUnlockedMessage>
    {
        private readonly IAchievementProcessorService _processorService;
        private readonly ILogger<AchievementConsumer> _logger;

        public AchievementConsumer(
            IAchievementProcessorService processorService,
            ILogger<AchievementConsumer> logger)
        {
            _processorService = processorService;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<AchievementUnlockedMessage> context)
        {
            var message = context.Message;

            _logger.LogInformation(
                "Processando conquista: {AchievementName} para UserId: {UserId}",
                message.AchievementName,
                message.UserId);

            await _processorService.ProcessAsync(message);

            _logger.LogInformation(
                "Conquista {AchievementName} processada com sucesso!",
                message.AchievementName);
        }
    }
}