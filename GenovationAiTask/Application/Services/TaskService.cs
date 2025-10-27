using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Domain.Entities;
using DomainTask = GenovationAiTask.Domain.Entities.Task;
using TaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;

namespace GenovationAiTask.Application.Services;

public class TaskService(IUnitOfWork unitOfWork, ILogger<TaskService> logger) : ITaskService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<TaskService> _logger = logger;

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        _logger.LogInformation("Creating new task: {Title}", request.Title);
        _ = await _unitOfWork.Users.GetByIdAsync(request.AssignedToUserId) ?? throw new InvalidOperationException($"User with ID {request.AssignedToUserId} does not exist.");

        var task = new DomainTask
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Status = TaskStatus.Pending,
            AssignedToUserId = request.AssignedToUserId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Tasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return await MapToResponse(task);
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(Guid id, Guid? userId = null)
    {
        _logger.LogInformation("Retrieving task with id: {TaskId}", id);

        var task = await _unitOfWork.TasksRead.GetByIdAsync(id);
        if (task is null)
        {
            return null;
        }

        if (userId.HasValue && task.AssignedToUserId != userId.Value)
        {
            return null;
        }

        return await MapToResponse(task);
    }

    public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync(Guid? userId = null)
    {
        _logger.LogInformation("Retrieving all tasks for userId: {UserId}", userId);

        IEnumerable<DomainTask> tasks;

        if (userId.HasValue)
        {
            tasks = await _unitOfWork.TasksRead.GetAllAsync();
            tasks = tasks.Where(t => t.AssignedToUserId == userId.Value);
        }
        else
        {
            tasks = await _unitOfWork.TasksRead.GetAllAsync();
        }

        var taskList = tasks.ToList();
        
        var assignedUserIds = taskList.Select(t => t.AssignedToUserId).Distinct().ToList();
        var usersDict = new Dictionary<Guid, User>();
        foreach (var assignedUserId in assignedUserIds)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(assignedUserId);
            if (user != null)
            {
                usersDict[assignedUserId] = user;
            }
        }
        
        var responses = new List<TaskResponse>();
        foreach (var task in taskList)
        {
            var userData = usersDict.GetValueOrDefault(task.AssignedToUserId);
            responses.Add(MapToResponse(task, userData));
        }

        return responses;
    }

    public async Task<TaskResponse?> UpdateTaskAsync(Guid id, UpdateTaskRequest request, Guid? userId = null)
    {
        _logger.LogInformation("Updating task with id: {TaskId}", id);

        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
        {
            return null;
        }

        if (userId.HasValue && task.AssignedToUserId != userId.Value)
        {
            return null;
        }

        if (userId.HasValue)
        {
            if (request.Status.HasValue)
            {
                task.Status = request.Status.Value;
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(request.Title))
                task.Title = request.Title;

            if (!string.IsNullOrEmpty(request.Description))
                task.Description = request.Description;

            if (request.Status.HasValue)
                task.Status = request.Status.Value;

            if (request.AssignedToUserId.HasValue)
            {
                var userExists = await _unitOfWork.Users.GetByIdAsync(request.AssignedToUserId.Value);
                if (userExists != null)
                {
                    task.AssignedToUserId = request.AssignedToUserId.Value;
                }
            }
        }

        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return await MapToResponse(task);
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        _logger.LogInformation("Deleting task with id: {TaskId}", id);

        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
        {
            return false;
        }

        await _unitOfWork.Tasks.DeleteAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private async Task<TaskResponse> MapToResponse(DomainTask task)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(task.AssignedToUserId);
        return MapToResponse(task, user);
    }

    private static TaskResponse MapToResponse(DomainTask task, User? user)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToUsername = user?.Username ?? "Unknown",
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}

