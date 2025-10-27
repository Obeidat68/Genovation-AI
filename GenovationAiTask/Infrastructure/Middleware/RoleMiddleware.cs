namespace GenovationAiTask.Infrastructure.Middleware;

public class RoleMiddleware
{
    private readonly RequestDelegate _next;
    private const string UserIdHeader = "X-User-Id";
    private const string UserRoleHeader = "X-User-Role";

    public RoleMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var userId = context.Request.Headers[UserIdHeader].ToString();
        var userRole = context.Request.Headers[UserRoleHeader].ToString();

        if (!string.IsNullOrEmpty(userId))
        {
            context.Items["UserId"] = Guid.TryParse(userId, out var parsedId) ? parsedId : null;
        }

        if (!string.IsNullOrEmpty(userRole))
        {
            context.Items["UserRole"] = userRole;
        }

        await _next(context);
    }
}

