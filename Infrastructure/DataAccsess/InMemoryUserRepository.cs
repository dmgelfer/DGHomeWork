using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;

namespace DGHomeWork.Infrastructure.DataAccsess
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<ToDoUser> _users = [];
        private readonly object _lock = new();

        public Task<ToDoUser?> GetUserAsync(Guid userId, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(_users.FirstOrDefault(u => u.Id == userId));
            }
        }

        public Task<ToDoUser?> GetUserByTelegramUserIdAsync(long telegramUserId, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(_users.FirstOrDefault(u => u.TelegramUserId == telegramUserId));
            }
        }

        public Task AddAsync(ToDoUser user, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();
                _users.Add(user);
            }

            return Task.CompletedTask;
        }
    }
}
