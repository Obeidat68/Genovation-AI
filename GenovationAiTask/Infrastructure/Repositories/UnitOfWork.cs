using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Domain.Entities;
using GenovationAiTask.Infrastructure.Persistence;
using DomainTask = GenovationAiTask.Domain.Entities.Task;

namespace GenovationAiTask.Infrastructure.Repositories;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    private readonly ApplicationDbContext _context = context;
    private IRepository<User>? _users;
    private IRepository<DomainTask>? _tasks;

    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<DomainTask> Tasks => _tasks ??= new Repository<DomainTask>(_context);
    
    public IReadRepository<User> UsersRead => _users ??= new Repository<User>(_context);
    public IReadRepository<DomainTask> TasksRead => _tasks ??= new Repository<DomainTask>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}

