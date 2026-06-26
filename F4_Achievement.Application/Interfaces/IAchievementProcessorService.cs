using Shared.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace F4_Achievement.Application.Interfaces
{
    public interface IAchievementProcessorService
    {
        Task ProcessAsync(AchievementUnlockedMessage message);
    }
}
