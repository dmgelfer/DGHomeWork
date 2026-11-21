using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;
using DGHomeWork.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DGHomeWork.Infrastructure.DataAccsess
{
    public class InMemoryToDoRepository : IToDoRepository
    {
        private readonly List<ToDoItem> _tasks = [];
        private readonly object _lock = new();

        public IReadOnlyList<ToDoItem> GetAllByUserId(Guid userId)
        {
            lock (_lock)
            {
                return _tasks
                    .Where(t => t.ItemUser.Id == userId)
                    .ToList();
            }
        }

        public IReadOnlyList<ToDoItem> GetActiveByUserId(Guid userId)
        {
            lock (_lock)
            {
                return _tasks
                    .Where(t => t.ItemUser.Id == userId && t.State == ToDoItemState.Active)
                    .ToList();
            }
        }

        public ToDoItem? Get(Guid id)
        {
            lock (_lock)
            {
                return _tasks.FirstOrDefault(t => t.ItemId == id);
            }
        }

        public void Add(ToDoItem item)
        {
            lock (_lock) 
            {
                _tasks.Add(item); 
            }
        }

        public void Update(ToDoItem item)
        {
            lock (_lock)
            {
                var index = _tasks.FindIndex(t => t.ItemId == item.ItemId);
                if (index < 0)
                {
                    throw new TaskNotFoundException(item.ItemId);
                }
                    
                _tasks[index] = item;
            }
        }

        public void Delete(Guid id)
        {
            lock (_lock)
            {
                _tasks.RemoveAll(t => t.ItemId == id);
            }
        }

        public bool ExistsByName(Guid userId, string name)
        {
            lock (_lock)
            {
                return _tasks.Any(t => t.ItemUser.Id == userId && t.ItemName == name);
            }
        }

        public int CountActive(Guid userId)
        {
            lock (_lock)
            {
                return _tasks.Count(t => t.ItemUser.Id == userId && t.State == ToDoItemState.Active);
            }
        }

        public IReadOnlyList<ToDoItem> Find(Guid userId, Func<ToDoItem, bool> predicate)
        {
            lock (_lock)
            {
                return _tasks
                    .Where(t => t.ItemUser.Id == userId)
                    .Where(predicate)
                    .ToList();
            }
        }
    }
}
