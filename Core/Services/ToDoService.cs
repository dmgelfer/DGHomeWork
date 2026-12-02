using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;
using DGHomeWork.Core.Exceptions;

namespace DGHomeWork.Core.Services
{
    public class ToDoService(int taskCountLimit, int taskLengthLimit, IToDoRepository toDoRepository) : IToDoService
    {
        public int TaskCountLimit { get; } = taskCountLimit;
        public int TaskLengthLimit { get; } = taskLengthLimit;

        private readonly IToDoRepository _toDoRepository = toDoRepository;

        public async Task< IReadOnlyList<ToDoItem>> GetAllByUserIdAsync(Guid userId, CancellationToken ct)
        {
            return await _toDoRepository.GetAllByUserIdAsync(userId, ct);
        }

        public async Task<IReadOnlyList<ToDoItem>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct)
        {
            return await _toDoRepository.GetActiveByUserIdAsync(userId, ct); 
        }

        public async Task<ToDoItem> AddAsync(ToDoUser user, string name, CancellationToken ct)
        {
            if (await _toDoRepository.CountActiveAsync(user.Id, ct) >= TaskCountLimit)
            {
                throw new TaskCountLimitException(TaskCountLimit);
            }

            if (name.Length > TaskLengthLimit)
            {
                throw new TaskLengthLimitException(name.Length, TaskLengthLimit);
            }

            if (await _toDoRepository.ExistsByNameAsync(user.Id, name, ct))
            {
                throw new DuplicateTaskException(name);
            }

            var newTask = new ToDoItem(user, name);
            await _toDoRepository.AddAsync(newTask, ct);
            return newTask;
        }

        public async Task MarkCompletedAsync(Guid id, CancellationToken ct)
        {
            var task = await _toDoRepository.GetAsync(id, ct)
                ?? throw new TaskNotFoundException(id);

            task.Complete();
            await _toDoRepository.UpdateAsync(task, ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct)
        {
            _ = await _toDoRepository.GetAsync(id, ct)
                ?? throw new TaskNotFoundException(id);

            await _toDoRepository.DeleteAsync(id, ct);
        }

        public async Task <IReadOnlyList<ToDoItem>> FindAsync(ToDoUser user, string namePrefix, CancellationToken ct)
        {
            return await _toDoRepository.FindAsync(
                user.Id,
                t => t.ItemName.StartsWith(namePrefix, StringComparison.OrdinalIgnoreCase),
                ct);
        }
    }
}
