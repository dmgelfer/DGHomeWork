using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;
using System;
using System.Linq;

namespace DGHomeWork.Core.Services
{
    public class ToDoReportService(IToDoRepository toDoRepository) : IToDoReportService
    {
        private readonly IToDoRepository _toDoRepository = toDoRepository;

        public (int total, int completed, int active, DateTime generatedAt) GetUserStats(Guid userId)
        {
            var all = _toDoRepository.GetAllByUserId(userId);
            var completed = all.Count(t => t.State == ToDoItemState.Completed);
            var active = all.Count(t => t.State == ToDoItemState.Active);

            return (all.Count, completed, active, DateTime.Now);
        }
    }
}
