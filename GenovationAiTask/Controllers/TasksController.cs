using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Infrastructure.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace GenovationAiTask.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[ApiVersion("1.0")]
public class TasksController(ITaskService taskService, ILogger<TasksController> logger) : ControllerBase
{
    private readonly ITaskService _taskService = taskService;
    private readonly ILogger<TasksController> _logger = logger;

    [HttpPost]
    [RequireRole("Admin")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TaskResponse>> CreateTask([FromBody] CreateTaskRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var task = await _taskService.CreateTaskAsync(request);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error while creating task");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetTask(Guid id)
    {
        var userRole = HttpContext.Items["UserRole"]?.ToString();
        var userId = (Guid?)HttpContext.Items["UserId"];

        var task = await _taskService.GetTaskByIdAsync(id, userRole == "User" ? userId : null);

        if (task == null)
        {
            return NotFound($"Task with ID {id} not found or you don't have permission to view it.");
        }

        return Ok(task);
    }

    [HttpGet]
    [RequireRole("Admin")]
    [ProducesResponseType(typeof(IEnumerable<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<TaskResponse>>> GetAllTasks()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        return Ok(tasks);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> UpdateTask(Guid id, [FromBody] UpdateTaskRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userRole = HttpContext.Items["UserRole"]?.ToString();
        var userId = (Guid?)HttpContext.Items["UserId"];

        var task = await _taskService.UpdateTaskAsync(id, request, userRole == "User" ? userId : null);

        if (task == null)
        {
            return NotFound($"Task with ID {id} not found or you don't have permission to update it.");
        }

        return Ok(task);
    }

    [HttpDelete("{id}")]
    [RequireRole("Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> DeleteTask(Guid id)
    {
        var success = await _taskService.DeleteTaskAsync(id);
        if (!success)
        {
            return NotFound($"Task with ID {id} not found.");
        }
        return NoContent();
    }
}

