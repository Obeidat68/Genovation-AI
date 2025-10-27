using GenovationAiTask.Domain.Entities;
using Task = GenovationAiTask.Domain.Entities.Task;

namespace GenovationAiTask.Domain.Services;

public class TaskDomainService : ITaskDomainService
{
    public bool CanUserUpdateTask(User user, Task task)
    {
        if (user == null || task == null)
            return false;

        if (user.Role == "Admin")
            return true;

        return user.Role == "User" && task.AssignedToUserId == user.Id;
    }

    public bool CanUserViewTask(User user, Task task)
    {
        if (user == null || task == null)
            return false;

        if (user.Role == "Admin")
            return true;

        return user.Role == "User" && task.AssignedToUserId == user.Id;
    }
}

