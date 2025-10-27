using GenovationAiTask.Domain.Entities;
using DomainTask = GenovationAiTask.Domain.Entities.Task;

namespace GenovationAiTask.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<DomainTask> Tasks { get; }    
    IReadRepository<User> UsersRead { get; }
    IReadRepository<DomainTask> TasksRead { get; }
    
    Task<int> SaveChangesAsync();
}

