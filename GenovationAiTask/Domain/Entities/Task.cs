using GenovationAiTask.Domain.Common;
using GenovationAiTask.Domain.Enums;
using GenovationAiTask.Domain.Events;
using GenovationAiTask.Domain.ValueObjects;
using DomainTaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;

namespace GenovationAiTask.Domain.Entities;

public class Task : BaseEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DomainTaskStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Guid AssignedToUserId { get; set; }
    
    public User AssignedToUser { get; set; } = null!;

    public static Task Create(Guid id, string title, string description, Guid assignedToUserId, User assignedToUser)
    {
        var titleObj = new TaskTitle(title);
        var descObj = new TaskDescription(description);
        
        var task = new Task
        {
            Id = id,
            Title = titleObj.Value,
            Description = descObj.Value,
            AssignedToUserId = assignedToUserId,
            AssignedToUser = assignedToUser,
            Status = DomainTaskStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        task.AddDomainEvent(new TaskCreatedEvent(id, assignedToUserId));
        return task;
    }

    public static Task CreateForSeeding(Guid id, string title, string description, Guid assignedToUserId, User assignedToUser, DomainTaskStatus status, DateTime createdAt)
    {
        var titleObj = new TaskTitle(title);
        var descObj = new TaskDescription(description);
        
        return new Task
        {
            Id = id,
            Title = titleObj.Value,
            Description = descObj.Value,
            AssignedToUserId = assignedToUserId,
            AssignedToUser = assignedToUser,
            Status = status,
            CreatedAt = createdAt
        };
    }

    public void UpdateTitle(string title)
    {
        var titleObj = new TaskTitle(title);
        Title = titleObj.Value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDescription(string description)
    {
        var descObj = new TaskDescription(description);
        Description = descObj.Value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(DomainTaskStatus status)
    {
        var previousStatus = Status;
        Status = status;
        UpdatedAt = DateTime.UtcNow;

        if (previousStatus != DomainTaskStatus.Completed && status == DomainTaskStatus.Completed)
        {
            AddDomainEvent(new TaskCompletedEvent(Id, AssignedToUserId));
        }
    }

    public void ChangeAssignee(User newAssignee)
    {
        AssignedToUserId = newAssignee.Id;
        AssignedToUser = newAssignee;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanBeViewedBy(User user)
    {
        if (user == null) return false;
        return user.IsAdmin() || user.Id == AssignedToUserId;
    }

    public bool CanBeUpdatedBy(User user)
    {
        if (user == null) return false;
        return user.IsAdmin() || user.Id == AssignedToUserId;
    }
}

