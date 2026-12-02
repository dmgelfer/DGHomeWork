using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;
using DGHomeWork.Core.Exceptions;

namespace DGHomeWork.Infrastructure.DataAccsess
{
    public class InMemoryToDoRepository : IToDoRepository
    {
        private readonly List<ToDoItem> _tasks = [];
        private readonly object _lock = new();

        public Task<IReadOnlyList<ToDoItem>> GetAllByUserIdAsync(Guid userId, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                return Task.FromResult<IReadOnlyList<ToDoItem>>(
                    _tasks.Where(t => t.ItemUser.Id == userId).ToList());
            }
        }

        public Task<IReadOnlyList<ToDoItem>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                return Task.FromResult<IReadOnlyList<ToDoItem>>(
                    _tasks.Where(t => t.ItemUser.Id == userId && t.State == ToDoItemState.Active)
                          .ToList());
            }
        }

        public Task<ToDoItem?> GetAsync(Guid id, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                return Task.FromResult(_tasks.FirstOrDefault(t => t.ItemId == id));
            }
        }

        public Task AddAsync(ToDoItem item, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();
                _tasks.Add(item);
            }

            return Task.CompletedTask;
        }

        public Task UpdateAsync(ToDoItem item, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                var index = _tasks.FindIndex(t => t.ItemId == item.ItemId);
                if (index < 0)
                {
                    throw new TaskNotFoundException(item.ItemId);
                }

                _tasks[index] = item;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();
                _tasks.RemoveAll(t => t.ItemId == id);
            }

            return Task.CompletedTask;
        }

        public Task<bool> ExistsByNameAsync(Guid userId, string name, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                return Task.FromResult(_tasks.Any(t => t.ItemUser.Id == userId && t.ItemName == name));
            }
        }

        public Task<int> CountActiveAsync(Guid userId, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                return Task.FromResult(_tasks.Count(t => t.ItemUser.Id == userId && t.State == ToDoItemState.Active));
            }
        }

        public Task<IReadOnlyList<ToDoItem>> FindAsync(Guid userId, Func<ToDoItem, bool> predicate, CancellationToken ct)
        {
            lock (_lock)
            {
                ct.ThrowIfCancellationRequested();

                return Task.FromResult<IReadOnlyList<ToDoItem>>(_tasks.Where(t => t.ItemUser.Id == userId)
                          .Where(predicate)
                          .ToList());
            }
        }
    }
}
