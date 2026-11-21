using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;
using DGHomeWork.Core.Exceptions;
using System;
using System.Collections.Generic;

namespace DGHomeWork.Core.Services
{
    public class ToDoService(int taskCountLimit, int taskLengthLimit, IToDoRepository toDoRepository) : IToDoService
    {
        public int TaskCountLimit { get; } = taskCountLimit;
        public int TaskLengthLimit { get; } = taskLengthLimit;

        private readonly IToDoRepository _toDoRepository = toDoRepository;

        public IReadOnlyList<ToDoItem> GetAllByUserId(Guid userId)
        => _toDoRepository.GetAllByUserId(userId);

        public IReadOnlyList<ToDoItem> GetActiveByUserId(Guid userId)
            => _toDoRepository.GetActiveByUserId(userId);

        public ToDoItem Add(ToDoUser user, string name)
        {
            if (_toDoRepository.CountActive(user.Id) >= TaskCountLimit)
            {
                throw new TaskCountLimitException(TaskCountLimit);
            }

            if (name.Length > TaskLengthLimit)
            {
                throw new TaskLengthLimitException(name.Length, TaskLengthLimit);
            }

            if (_toDoRepository.ExistsByName(user.Id, name))
            {
                throw new DuplicateTaskException(name);
            }

            var newTask = new ToDoItem(user, name);
            _toDoRepository.Add(newTask);
            return newTask;
        }

        public void MarkCompleted(Guid id)
        {
            var task = _toDoRepository.Get(id)
                ?? throw new TaskNotFoundException(id);

            task.Complete();
            _toDoRepository.Update(task);
        }

        public void Delete(Guid id)
        {
            var task = _toDoRepository.Get(id)
                ?? throw new TaskNotFoundException(id);

            _toDoRepository.Delete(id);
        }

        public IReadOnlyList<ToDoItem> Find(ToDoUser user, string namePrefix)
        {
            return _toDoRepository.Find(
                user.Id,
                t => t.ItemName.StartsWith(namePrefix, StringComparison.OrdinalIgnoreCase));
        }
    }
}
