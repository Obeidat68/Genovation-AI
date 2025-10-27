using GenovationAiTask.Domain.Common;

namespace GenovationAiTask.Domain.Events;

public class TaskCompletedEvent(Guid taskId, Guid assignedToUserId) : IDomainEvent
{
    public Guid TaskId { get; } = taskId;
    public Guid AssignedToUserId { get; } = assignedToUserId;
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

