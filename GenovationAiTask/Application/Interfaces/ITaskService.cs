using GenovationAiTask.Application.DTOs;

namespace GenovationAiTask.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);
    Task<TaskResponse?> GetTaskByIdAsync(Guid id, Guid? userId = null);
    Task<IEnumerable<TaskResponse>> GetAllTasksAsync(Guid? userId = null);
    Task<TaskResponse?> UpdateTaskAsync(Guid id, UpdateTaskRequest request, Guid? userId = null);
    Task<bool> DeleteTaskAsync(Guid id);
}

