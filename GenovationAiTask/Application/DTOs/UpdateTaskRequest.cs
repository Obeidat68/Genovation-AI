using TaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;

namespace GenovationAiTask.Application.DTOs;

public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public TaskStatus? Status { get; set; }
    public Guid? AssignedToUserId { get; set; }
}

