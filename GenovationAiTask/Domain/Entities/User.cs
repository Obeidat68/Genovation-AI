using DomainTask = GenovationAiTask.Domain.Entities.Task;
using GenovationAiTask.Domain.Common;
using GenovationAiTask.Domain.ValueObjects;

namespace GenovationAiTask.Domain.Entities;

public class User : BaseEntity
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<DomainTask> AssignedTasks { get; set; } = [];

    public static User Create(Guid id, string username, string email, string role)
    {
        var userObj = new Username(username);
        var emailObj = new Email(email);
        
        return new User
        {
            Id = id,
            Username = userObj.Value,
            Email = emailObj.Value,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateUsername(string username)
    {
        var usernameObj = new Username(username);
        Username = usernameObj.Value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEmail(string email)
    {
        var emailObj = new Email(email);
        Email = emailObj.Value;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsAdmin() => Role == "Admin";
}

