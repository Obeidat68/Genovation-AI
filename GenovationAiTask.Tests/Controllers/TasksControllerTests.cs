using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TestTask = System.Threading.Tasks.Task;
using TaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;
using Xunit;

namespace GenovationAiTask.Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _taskServiceMock;
    private readonly Mock<ILogger<TasksController>> _loggerMock;
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _taskServiceMock = new Mock<ITaskService>();
        _loggerMock = new Mock<ILogger<TasksController>>();
        _controller = new TasksController(_taskServiceMock.Object, _loggerMock.Object);
        
        var httpContext = new Mock<HttpContext>();
        var items = new Dictionary<object, object?>
        {
            { "UserRole", "Admin" },
            { "UserId", Guid.NewGuid() }
        };
        httpContext.Setup(x => x.Items).Returns(items);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext.Object
        };
    }

    [Fact]
    public async TestTask CreateTask_ShouldReturnCreated_WhenRequestIsValid()
    {
        
        var request = new CreateTaskRequest
        {
            Title = "New Task",
            Description = "Description",
            AssignedToUserId = Guid.NewGuid()
        };

        var expectedTask = new TaskResponse
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Status = TaskStatus.Pending
        };

        _taskServiceMock.Setup(s => s.CreateTaskAsync(request)).ReturnsAsync(expectedTask);

        
        var result = await _controller.CreateTask(request);

        
        var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedTask = Assert.IsType<TaskResponse>(createdAtResult.Value);
        Assert.Equal(expectedTask.Id, returnedTask.Id);
    }

    [Fact]
    public async TestTask GetTask_ShouldReturnOk_WhenTaskExistsForUser()
    {
        
        var taskId = Guid.NewGuid();
        var expectedTask = new TaskResponse
        {
            Id = taskId,
            Title = "Task Title"
        };

        _taskServiceMock.Setup(s => s.GetTaskByIdAsync(taskId, null)).ReturnsAsync(expectedTask);

        
        var result = await _controller.GetTask(taskId);

        
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTask = Assert.IsType<TaskResponse>(okResult.Value);
        Assert.Equal(expectedTask.Id, returnedTask.Id);
    }

    [Fact]
    public async TestTask GetTask_ShouldReturnNotFound_WhenTaskDoesNotExist()
    {
        
        var taskId = Guid.NewGuid();
        _taskServiceMock.Setup(s => s.GetTaskByIdAsync(taskId, null)).ReturnsAsync((TaskResponse?)null);

        
        var result = await _controller.GetTask(taskId);

        
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Contains("not found", notFoundResult.Value?.ToString() ?? string.Empty);
    }

    [Fact]
    public async TestTask UpdateTask_ShouldReturnOk_WhenUpdateSucceeds()
    {
        
        var taskId = Guid.NewGuid();
        var request = new UpdateTaskRequest { Status = TaskStatus.Completed };
        var expectedTask = new TaskResponse
        {
            Id = taskId,
            Status = TaskStatus.Completed
        };

        _taskServiceMock.Setup(s => s.UpdateTaskAsync(taskId, request, null)).ReturnsAsync(expectedTask);

        
        var result = await _controller.UpdateTask(taskId, request);

        
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTask = Assert.IsType<TaskResponse>(okResult.Value);
        Assert.Equal(TaskStatus.Completed, returnedTask.Status);
    }

    [Fact]
    public async TestTask DeleteTask_ShouldReturnNoContent_WhenDeleted()
    {
        
        var taskId = Guid.NewGuid();
        _taskServiceMock.Setup(s => s.DeleteTaskAsync(taskId)).ReturnsAsync(true);

        
        var result = await _controller.DeleteTask(taskId);

        
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async TestTask DeleteTask_ShouldReturnNotFound_WhenTaskDoesNotExist()
    {
        
        var taskId = Guid.NewGuid();
        _taskServiceMock.Setup(s => s.DeleteTaskAsync(taskId)).ReturnsAsync(false);

        
        var result = await _controller.DeleteTask(taskId);

        
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Contains("not found", notFoundResult.Value?.ToString() ?? string.Empty);
    }

    [Fact]
    public async TestTask CreateTask_ShouldReturnBadRequest_WhenInvalidOperationException()
    {
        
        var request = new CreateTaskRequest
        {
            Title = "Task",
            Description = "Description",
            AssignedToUserId = Guid.NewGuid()
        };

        _taskServiceMock.Setup(s => s.CreateTaskAsync(request))
            .ThrowsAsync(new InvalidOperationException("User does not exist"));

        
        var result = await _controller.CreateTask(request);

        
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("User does not exist", badRequestResult.Value);
    }

    [Fact]
    public async TestTask GetAllTasks_ShouldReturnOk_WithTasksList()
    {
        
        var tasks = new List<TaskResponse>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1" },
            new() { Id = Guid.NewGuid(), Title = "Task 2" }
        };

        _taskServiceMock.Setup(s => s.GetAllTasksAsync(null)).ReturnsAsync(tasks);

        
        var result = await _controller.GetAllTasks();

        
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTasks = Assert.IsAssignableFrom<IEnumerable<TaskResponse>>(okResult.Value);
        Assert.Equal(2, returnedTasks.Count());
    }

    [Fact]
    public async TestTask UpdateTask_ShouldReturnNotFound_WhenTaskDoesNotExist()
    {
        
        var taskId = Guid.NewGuid();
        var request = new UpdateTaskRequest { Status = TaskStatus.Completed };

        _taskServiceMock.Setup(s => s.UpdateTaskAsync(taskId, request, null)).ReturnsAsync((TaskResponse?)null);

        
        var result = await _controller.UpdateTask(taskId, request);

        
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Contains("not found", notFoundResult.Value?.ToString() ?? string.Empty);
    }
}

