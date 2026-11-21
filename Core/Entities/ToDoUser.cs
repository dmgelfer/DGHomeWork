using System;

namespace DGHomeWork.Core.Entities
{
    public class ToDoUser(long telegramUserId, string telegramUserName)
    {
        public Guid Id { get; } = Guid.NewGuid();
        public long TelegramUserId { get; } = telegramUserId;
        public string TelegramUserName { get; } = telegramUserName;
        public DateTime RegisteredAt { get; } = DateTime.UtcNow;
    }
}
