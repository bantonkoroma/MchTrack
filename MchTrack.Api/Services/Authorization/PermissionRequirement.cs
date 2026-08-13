using Microsoft.AspNetCore.Authorization;

namespace MchTrack.Api.Services.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string PermissionCode { get; }
    public PermissionRequirement(string permissionCode) => PermissionCode = permissionCode;
}