using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.API.DTOs;
using ProjectManagement.API.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly ITaskService _service;

    public TaskController(ITaskService service)
    {
        _service = service;
    }

    // Only Admin or Manager can create task
    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var result = await _service.CreateTaskAsync(dto);
        return Ok(result);
    }

    // All authenticated users can view tasks
    [HttpGet]
    public async Task<IActionResult> Get(string? status, string? priority, int pageNumber = 1, int pageSize = 5)
    {
        var result = await _service.GetTasksAsync(status, priority, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteTaskAsync(id);
        return Ok("Task deleted successfully");
    }
}