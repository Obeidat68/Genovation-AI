using GenovationAiTask.Domain.Entities;
using DomainTask = GenovationAiTask.Domain.Entities.Task;
using TaskStatus = GenovationAiTask.Domain.Enums.TaskStatus;

namespace GenovationAiTask.Infrastructure.Persistence;

public class DatabaseSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Users.Any())
        {
            return;
        }

        var adminUser = User.Create(
            Guid.Parse("550e8400-e29b-41d4-a716-446655440001"),
            "admin",
            "admin@example.com",
            "Admin"
        );

        var regularUser = User.Create(
            Guid.Parse("550e8400-e29b-41d4-a716-446655440002"),
            "john_doe",
            "john.doe@example.com",
            "User"
        );

        context.Users.AddRange(adminUser, regularUser);
        context.SaveChanges();

        var tasks = new List<DomainTask>
        {
            DomainTask.CreateForSeeding(
                Guid.Parse("660e8400-e29b-41d4-a716-446655440001"),
                "Implement user authentication",
                "Add authentication middleware to the API",
                regularUser.Id,
                regularUser,
                TaskStatus.InProgress,
                DateTime.UtcNow
            ),
            DomainTask.CreateForSeeding(
                Guid.Parse("660e8400-e29b-41d4-a716-446655440002"),
                "Database migration script",
                "Create migration scripts for the production database",
                regularUser.Id,
                regularUser,
                TaskStatus.Pending,
                DateTime.UtcNow
            ),
            DomainTask.CreateForSeeding(
                Guid.Parse("660e8400-e29b-41d4-a716-446655440003"),
                "API documentation",
                "Complete API documentation with examples",
                adminUser.Id,
                adminUser,
                TaskStatus.Completed,
                DateTime.UtcNow
            )
        };

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }
}

