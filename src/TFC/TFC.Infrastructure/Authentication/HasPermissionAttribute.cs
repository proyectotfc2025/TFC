using TFC.Domain.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace TFC.Infrastructure.Authentication;



public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(PermissionEnum permission)
    : base(policy: permission.ToString())
    {
        
    }
}