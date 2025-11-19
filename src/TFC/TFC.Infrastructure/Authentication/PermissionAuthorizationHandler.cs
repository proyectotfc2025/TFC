using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace TFC.Infrastructure.Authentication;



public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, 
    PermissionRequirement requirement)
    {
        //verificamos que exista el usuario
        string? userId = context.User.Claims.FirstOrDefault(
            x => x.Type == ClaimTypes.NameIdentifier
        )?.Value;

        if(userId is null)
        {
            return Task.CompletedTask;
        }
        //buscamos dentro del token los permisos
        HashSet<string> permissions = context.User.Claims
        .Where(x => x.Type == CustomClaims.Permissions)
        .Select(x => x.Value).ToHashSet();

        if(permissions.Contains(requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;



    }
}
