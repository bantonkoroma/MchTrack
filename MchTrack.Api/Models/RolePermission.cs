using Microsoft.AspNetCore.Identity;

namespace MchTrack.Api.Models;

public class RolePermission
{
    public string RoleId { get; set; } = string.Empty;
    public IdentityRole Role { get; set; } = null!;

    public int PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;

    public string? Scope { get; set; } // e.g. "OwnVillageOnly", null = unrestricted
}