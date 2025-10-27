using GenovationAiTask.Domain.Entities;
using Task = GenovationAiTask.Domain.Entities.Task;

namespace GenovationAiTask.Domain.Services;

public interface ITaskDomainService
{
    bool CanUserUpdateTask(User user, Task task);
    bool CanUserViewTask(User user, Task task);
}

