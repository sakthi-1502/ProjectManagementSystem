using ProjectManagement.API.DTOs;

namespace ProjectManagement.API.Services
{
    public interface ITaskService
    {
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto);
        Task<object> GetTasksAsync(string? status, string? priority, int pageNumber, int pageSize);
        Task DeleteTaskAsync(int taskId);
    }
}
