using Microsoft.EntityFrameworkCore;
using ProjectManagement.API.Data;
using ProjectManagement.API.Models;
using ProjectManagement.API.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem> AddAsync(TaskItem task)
    {
        _context.TaskItems.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<(List<TaskItem>, int)> GetFilteredPagedAsync(string? status, string? priority, int pageNumber, int pageSize)
    {
        var query = _context.TaskItems
            .Include(t => t.Project)
            .Include(t => t.AssignedToUser)
            .Where(t => !t.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrEmpty(priority))
            query = query.Where(t => t.Priority == priority);

        var totalCount = await query.CountAsync();

        var tasks = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (tasks, totalCount);
    }

    public async Task SoftDeleteAsync(int taskId)
    {
        var task = await _context.TaskItems.FindAsync(taskId);

        if (task == null)
            throw new KeyNotFoundException("Task not found");

        task.IsDeleted = true;

        await _context.SaveChangesAsync();
    }
}