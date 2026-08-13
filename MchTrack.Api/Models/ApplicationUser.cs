using Microsoft.AspNetCore.Identity;

namespace MchTrack.Api.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; } = true;

    // Scopes a Community Health Worker (or any role) to one village. Null = not scoped.
    public int? VillageId { get; set; }
    public Village? Village { get; set; }

    public bool IsActive { get; set; } = true; // nothing is ever hard-deleted
}