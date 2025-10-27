namespace GenovationAiTask.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}

