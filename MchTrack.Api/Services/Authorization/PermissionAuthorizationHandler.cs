using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MchTrack.Api.Services.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly MchTrackDbContext _db;

    public PermissionAuthorizationHandler(MchTrackDbContext db) => _db = db;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var userRoles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        if (userRoles.Count == 0) return;

        // System Administrator bypasses fine-grained checks entirely —
        // matches your document's description of that role's scope.
        if (userRoles.Contains("SystemAdministrator"))
        {
            context.Succeed(requirement);
            return;
        }

        var hasPermission = await _db.RolePermissions
            .Include(rp => rp.Permission)
            .Where(rp => userRoles.Contains(rp.RoleId) || userRoles.Contains(rp.Role.Name!))
            .AnyAsync(rp => rp.Permission.Code == requirement.PermissionCode);

        if (hasPermission)
            context.Succeed(requirement);

        // Note: this only confirms the user's ROLE has this permission at
        // all. A scope like "OwnVillageOnly" is enforced separately, inside
        // the relevant service's database query (see Step 6) — not here,
        // since that check needs the specific record being requested, which
        // this handler doesn't have visibility into.
    }
}