namespace TFC.Domain.Permissions;




public sealed class RolePermission
{

    public int RoleId { get; set;}
    public PermissionId? PermissionId {get; set;}

}