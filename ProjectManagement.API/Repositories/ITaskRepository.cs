using ProjectManagement.API.Models;

namespace ProjectManagement.API.Repositories
{
    public interface ITaskRepository
    {
        Task<TaskItem> AddAsync(TaskItem task);
        Task<(List<TaskItem> tasks, int totalCount)> GetFilteredPagedAsync(string? status, string? priority, int pageNumber, int pageSize);
        Task SoftDeleteAsync(int taskId);
    }
}
