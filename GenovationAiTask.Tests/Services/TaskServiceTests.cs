using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Application.Services;
using GenovationAiTask.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using TestTask = System.Threading.Tasks.Task;
using DomainTask = GenovationAiTask.Domain.Entities.Task;
using TaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;
using Xunit;

namespace GenovationAiTask.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly TaskService _taskService;
    private readonly Mock<ILogger<TaskService>> _loggerMock;

    public TaskServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<TaskService>>();
        _taskService = new TaskService(_unitOfWorkMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async TestTask CreateTaskAsync_ShouldThrowException_WhenUserDoesNotExist()
    {
        
        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            Description = "Test Description",
            AssignedToUserId = Guid.NewGuid()
        };

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.GetByIdAsync(request.AssignedToUserId)).ReturnsAsync((User?)null);
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);

        
        await Assert.ThrowsAsync<InvalidOperationException>(() => _taskService.CreateTaskAsync(request));
    }

    [Fact]
    public async TestTask GetTaskByIdAsync_ShouldReturnNull_WhenUserTriesToAccessOtherUsersTask()
    {
        
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        var task = new DomainTask
        {
            Id = taskId,
            Title = "Task",
            Description = "Description",
            Status = TaskStatus.Pending,
            AssignedToUserId = otherUserId,
            CreatedAt = DateTime.UtcNow
        };

        var taskReadRepositoryMock = new Mock<IReadRepository<DomainTask>>();
        taskReadRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _unitOfWorkMock.Setup(u => u.TasksRead).Returns(taskReadRepositoryMock.Object);

        
        var result = await _taskService.GetTaskByIdAsync(taskId, userId);

        
        Assert.Null(result);
    }

    [Fact]
    public async TestTask GetAllTasksAsync_ShouldReturnAllTasks_WhenCalledByAdmin()
    {
        
        var tasks = new List<DomainTask>
        {
            new() {
                Id = Guid.NewGuid(),
                Title = "Task 1",
                AssignedToUserId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            },
            new() {
                Id = Guid.NewGuid(),
                Title = "Task 2",
                AssignedToUserId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            }
        };

        var taskReadRepositoryMock = new Mock<IReadRepository<DomainTask>>();
        taskReadRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(tasks);
        _unitOfWorkMock.Setup(u => u.TasksRead).Returns(taskReadRepositoryMock.Object);

        var userRepositoryMock = new Mock<IRepository<User>>();
        foreach (var task in tasks)
        {
            userRepositoryMock.Setup(r => r.GetByIdAsync(task.AssignedToUserId)).ReturnsAsync(new User
            {
                Id = task.AssignedToUserId,
                Username = $"user{task.Id}"
            });
        }
        _unitOfWorkMock.Setup(u => u.Users).Returns(userRepositoryMock.Object);

        
        var result = await _taskService.GetAllTasksAsync();

        
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async TestTask GetAllTasksAsync_ShouldReturnOnlyUserTasks_WhenCalledByUser()
    {
        
        var userId = Guid.NewGuid();
        var tasks = new List<DomainTask>
        {
            new() {
                Id = Guid.NewGuid(),
                Title = "User's Task",
                AssignedToUserId = userId,
                CreatedAt = DateTime.UtcNow
            },
            new() {
                Id = Guid.NewGuid(),
                Title = "Other Task",
                AssignedToUserId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            }
        };

        var taskReadRepositoryMock = new Mock<IReadRepository<DomainTask>>();
        taskReadRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(tasks);
        _unitOfWorkMock.Setup(u => u.TasksRead).Returns(taskReadRepositoryMock.Object);

        var userRepositoryMock = new Mock<IRepository<User>>();
        userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(new User
        {
            Id = userId,
            Username = "user"
        });
        _unitOfWorkMock.Setup(u => u.Users).Returns(userRepositoryMock.Object);

        
        var result = await _taskService.GetAllTasksAsync(userId);

        
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("User's Task", result.First().Title);
    }

    [Fact]
    public async TestTask UpdateTaskAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        
        var taskId = Guid.NewGuid();
        var request = new UpdateTaskRequest { Title = "Updated" };

        var repositoryMock = new Mock<IRepository<DomainTask>>();
        repositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((DomainTask?)null);
        _unitOfWorkMock.Setup(u => u.Tasks).Returns(repositoryMock.Object);

        
        var result = await _taskService.UpdateTaskAsync(taskId, request);

        
        Assert.Null(result);
    }

    [Fact]
    public async TestTask UpdateTaskAsync_ShouldOnlyUpdateStatus_WhenUserUpdatesOwnTask()
    {
        
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new UpdateTaskRequest { Status = TaskStatus.Completed };

        var task = new DomainTask
        {
            Id = taskId,
            Title = "Original Title",
            Description = "Original Description",
            Status = TaskStatus.Pending,
            AssignedToUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var taskRepositoryMock = new Mock<IRepository<DomainTask>>();
        taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((DomainTask?)task);
        _unitOfWorkMock.Setup(u => u.Tasks).Returns(taskRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var userRepositoryMock = new Mock<IRepository<User>>();
        userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(new User
        {
            Id = userId,
            Username = "user"
        });
        _unitOfWorkMock.Setup(u => u.Users).Returns(userRepositoryMock.Object);

        
        var result = await _taskService.UpdateTaskAsync(taskId, request, userId);

        
        Assert.NotNull(result);
        Assert.Equal(TaskStatus.Completed, task.Status);
    }

    [Fact]
    public async TestTask DeleteTaskAsync_ShouldReturnTrue_WhenTaskExists()
    {
        
        var taskId = Guid.NewGuid();
        var task = new DomainTask { Id = taskId };

        var repositoryMock = new Mock<IRepository<DomainTask>>();
        repositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _unitOfWorkMock.Setup(u => u.Tasks).Returns(repositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        
        var result = await _taskService.DeleteTaskAsync(taskId);

        
        Assert.True(result);
    }

    [Fact]
    public async TestTask DeleteTaskAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        
        var taskId = Guid.NewGuid();

        var repositoryMock = new Mock<IRepository<DomainTask>>();
        repositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((DomainTask?)null);
        _unitOfWorkMock.Setup(u => u.Tasks).Returns(repositoryMock.Object);

        
        var result = await _taskService.DeleteTaskAsync(taskId);

        
        Assert.False(result);
    }

    [Fact]
    public async TestTask UpdateTaskAsync_ShouldNotUpdateFields_WhenUserIdProvidedButInvalidTitleAndDescription()
    {
        
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new UpdateTaskRequest 
        { 
            Title = "New Title",
            Description = "New Description"
        };

        var task = new DomainTask
        {
            Id = taskId,
            Title = "Original Title",
            Description = "Original Description",
            AssignedToUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var taskRepositoryMock = new Mock<IRepository<DomainTask>>();
        taskRepositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((DomainTask?)task);
        _unitOfWorkMock.Setup(u => u.Tasks).Returns(taskRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var userRepositoryMock = new Mock<IRepository<User>>();
        userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(new User
        {
            Id = userId,
            Username = "user"
        });
        _unitOfWorkMock.Setup(u => u.Users).Returns(userRepositoryMock.Object);

        
        var result = await _taskService.UpdateTaskAsync(taskId, request, userId);

        
        Assert.NotNull(result);
        Assert.Equal("Original Title", task.Title);
        Assert.Equal("Original Description", task.Description);
    }
}

