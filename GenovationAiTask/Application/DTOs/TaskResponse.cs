using GenovationAiTask.Domain.Entities;
using TaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;

namespace GenovationAiTask.Application.DTOs;

public class TaskResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; }
    public Guid AssignedToUserId { get; set; }
    public string AssignedToUsername { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

