namespace MchTrack.Api.Models;

public class Permission
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;        // e.g. "RegisterMother"
    public string Description { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}