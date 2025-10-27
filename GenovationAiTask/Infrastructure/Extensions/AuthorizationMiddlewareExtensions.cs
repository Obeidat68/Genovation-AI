using GenovationAiTask.Infrastructure.Middleware;

namespace GenovationAiTask.Infrastructure.Extensions;

public static class AuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UseRoleAuthorization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RoleBasedAuthorizationMiddleware>();
    }
}

