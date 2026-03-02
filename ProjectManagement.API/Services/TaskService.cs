using ProjectManagement.API.Data;
using ProjectManagement.API.DTOs;
using ProjectManagement.API.Models;
using ProjectManagement.API.Repositories;
using ProjectManagement.API.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ApplicationDbContext _context;

    public TaskService(ITaskRepository repository,
                       ApplicationDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
    {
        var project = await _context.Projects.FindAsync(dto.ProjectId);
        if (project == null)
            throw new KeyNotFoundException("Project not found");

        var user = await _context.Users.FindAsync(dto.AssignedToUserId);
        if (user == null)
            throw new KeyNotFoundException("Assigned user not found");

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            AssignedToUserId = dto.AssignedToUserId
        };

        var created = await _repository.AddAsync(task);

        return new TaskResponseDto
        {
            TaskItemId = created.TaskItemId,
            Title = created.Title,
            Status = created.Status,
            Priority = created.Priority,
            ProjectName = project.Name,
            AssignedUserName = user.Name,
            DueDate = created.DueDate
        };
    }

    public async Task<object> GetTasksAsync(string? status, string? priority, int pageNumber, int pageSize)
    {
        var (tasks, totalCount) =
            await _repository.GetFilteredPagedAsync(status, priority, pageNumber, pageSize);

        var result = tasks.Select(t => new TaskResponseDto
        {
            TaskItemId = t.TaskItemId,
            Title = t.Title,
            Status = t.Status,
            Priority = t.Priority,
            ProjectName = t.Project.Name,
            AssignedUserName = t.AssignedToUser.Name,
            DueDate = t.DueDate
        }).ToList();

        return new
        {
            totalCount,
            pageNumber,
            pageSize,
            data = result
        };
    }

    public async Task DeleteTaskAsync(int taskId)
    {
        await _repository.SoftDeleteAsync(taskId);
    }
}