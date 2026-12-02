using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;

namespace DGHomeWork.Core.Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<ToDoUser> RegisterUserAsync(long telegramUserId, string telegramUserName, CancellationToken ct)
        {
            var existing = await _userRepository.GetUserByTelegramUserIdAsync(telegramUserId, ct);
            if (existing is not null)
            {
                return existing;
            }

            var user = new ToDoUser(telegramUserId, telegramUserName);
            await _userRepository.AddAsync(user, ct);
            return user;
        }

        public async Task<ToDoUser?> GetUserAsync(long telegramUserId, CancellationToken ct)
        {
            var user = await _userRepository.GetUserByTelegramUserIdAsync(telegramUserId, ct);
            return user;
        }
    }
}
