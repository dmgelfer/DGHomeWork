using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DGHomeWork.Infrastructure.DataAccsess
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<ToDoUser> _users = [];
        private readonly object _lock = new();

        public ToDoUser? GetUser(Guid userId)
        {
            lock (_lock)
            {
                return _users.FirstOrDefault(u => u.Id == userId);
            }
        }

        public ToDoUser? GetUserByTelegramUserId(long telegramUserId)
        {
            lock (_lock)
            {
                return _users.FirstOrDefault(u => u.TelegramUserId == telegramUserId);
            }
        }

        public void Add(ToDoUser user)
        {
            lock (_lock)
            {
                _users.Add(user);
            }
        }
    }
}
