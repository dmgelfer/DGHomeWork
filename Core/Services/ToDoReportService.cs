using DGHomeWork.Core.DataAccess;
using DGHomeWork.Core.Entities;

namespace DGHomeWork.Core.Services
{
    public class ToDoReportService(IToDoRepository toDoRepository) : IToDoReportService
    {
        private readonly IToDoRepository _toDoRepository = toDoRepository;

        public async Task<(int total, int completed, int active, DateTime generatedAt)> GetUserStatsAsync(Guid userId, CancellationToken ct)
        {
            
            var all = await _toDoRepository.GetAllByUserIdAsync(userId, ct);
            ct.ThrowIfCancellationRequested();

            var completed = all.Count(t => t.State == ToDoItemState.Completed);
            var active = all.Count(t => t.State == ToDoItemState.Active);

            return (all.Count, completed, active, DateTime.Now);
            
        }
    }
}
