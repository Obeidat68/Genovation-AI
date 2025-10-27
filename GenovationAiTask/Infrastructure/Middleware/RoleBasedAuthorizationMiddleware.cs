using System.Reflection;
using GenovationAiTask.Infrastructure.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace GenovationAiTask.Infrastructure.Middleware;

public class RoleBasedAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RoleBasedAuthorizationMiddleware> _logger;

    public RoleBasedAuthorizationMiddleware(RequestDelegate next, ILogger<RoleBasedAuthorizationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        
        if (endpoint != null)
        {
            var requireRoleAttribute = endpoint.Metadata.GetMetadata<RequireRoleAttribute>();
            
            if (requireRoleAttribute != null)
            {
                var userRole = context.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
                
                if (string.IsNullOrEmpty(userRole))
                {
                    userRole = context.Items["UserRole"]?.ToString();
                }
                
                if (string.IsNullOrEmpty(userRole) || !requireRoleAttribute.AllowedRoles.Contains(userRole))
                {
                    _logger.LogWarning("Access denied for role: {UserRole} to endpoint: {Endpoint}", 
                        userRole, context.Request.Path);
                    
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Forbidden: Insufficient permissions");
                    return;
                }
            }
        }

        await _next(context);
    }
}

