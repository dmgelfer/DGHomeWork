using DGHomeWork.Core.Entities;

namespace DGHomeWork.Core.Services
{
    public interface IUserService
    {
        Task <ToDoUser> RegisterUserAsync(long telegramUserId, string telegramUserName, CancellationToken ct);
        Task <ToDoUser?> GetUserAsync(long telegramUserId, CancellationToken ct);
    }
}