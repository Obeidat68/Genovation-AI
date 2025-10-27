namespace GenovationAiTask.Infrastructure.Extensions;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RequireRoleAttribute(params string[] allowedRoles) : Attribute
{
    public string[] AllowedRoles { get; } = allowedRoles;
}

