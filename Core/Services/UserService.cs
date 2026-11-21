using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;

namespace DGHomeWork.Core.Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository;

        public ToDoUser RegisterUser(long telegramUserId, string telegramUserName)
        {
            var existing = _userRepository.GetUserByTelegramUserId(telegramUserId);
            if (existing is not null)
            {
                return existing;
            }

            var user = new ToDoUser(telegramUserId, telegramUserName);
            _userRepository.Add(user);
            return user;
        }

        public ToDoUser? GetUser(long telegramUserId) 
            => _userRepository.GetUserByTelegramUserId(telegramUserId);
    }
}
