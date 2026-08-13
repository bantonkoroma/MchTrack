using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MchTrack.Api.Models;

namespace MchTrack.Api.Data;

public static class DbSeeder
{
    private static readonly string[] Roles =
    {
        "SystemAdministrator",
        "CommunityHealthOfficer",
        "NurseMidwife",
        "MchAide",
        "DataClerk",
        "CommunityHealthWorker"
    };

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<MchTrackDbContext>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // One starter admin account so you have a way to log in at all.
        const string adminEmail = "admin@mchtrack.local";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                MustChangePassword = true,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "ChangeMe123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "SystemAdministrator");
        }

        if (!await db.VaccineSchedules.AnyAsync())
        {
            db.VaccineSchedules.AddRange(
                new VaccineSchedule { VaccineName = "BCG", DueAgeDays = 0, DisplayOrder = 1 },
                new VaccineSchedule { VaccineName = "OPV 0", DueAgeDays = 0, DisplayOrder = 2 },
                new VaccineSchedule { VaccineName = "Penta 1 / OPV 1 / PCV 1", DueAgeDays = 42, DisplayOrder = 3 },
                new VaccineSchedule { VaccineName = "Penta 2 / OPV 2 / PCV 2", DueAgeDays = 70, DisplayOrder = 4 },
                new VaccineSchedule { VaccineName = "Penta 3 / OPV 3 / PCV 3", DueAgeDays = 98, DisplayOrder = 5 },
                new VaccineSchedule { VaccineName = "Measles / Yellow Fever", DueAgeDays = 270, DisplayOrder = 6 }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Permissions.AnyAsync())
        {
            var permissions = new[]
            {
        new Permission { Code = "RegisterMother", Description = "Register a new mother/pregnancy" },
        new Permission { Code = "RecordAncVisit", Description = "Record an antenatal care visit" },
        new Permission { Code = "RegisterChild", Description = "Register a child at birth" },
        new Permission { Code = "RecordImmunization", Description = "Record a vaccine dose given" },
        new Permission { Code = "RecordGrowth", Description = "Record a growth/nutrition check" },
        new Permission { Code = "ViewDefaulters", Description = "View mothers who missed appointments" },
        new Permission { Code = "ManageUsers", Description = "Create/manage user accounts" }
    };
            db.Permissions.AddRange(permissions);
            await db.SaveChangesAsync();

            var permissionsByCode = permissions.ToDictionary(p => p.Code);

            var roleAssignments = new Dictionary<string, string[]>
            {
                ["NurseMidwife"] = ["RegisterMother", "RecordAncVisit", "RegisterChild", "RecordImmunization", "RecordGrowth"],
                ["MchAide"] = ["RecordImmunization", "RecordGrowth"],
                ["DataClerk"] = ["RegisterMother", "RegisterChild"],
                ["CommunityHealthOfficer"] = ["ViewDefaulters"],
                ["CommunityHealthWorker"] = ["ViewDefaulters"]
                // SystemAdministrator deliberately has no rows — the handler bypasses it entirely.
            };

            foreach (var (roleName, permissionCodes) in roleAssignments)
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role is null) continue;

                foreach (var code in permissionCodes)
                {
                    db.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permissionsByCode[code].Id,
                        Scope = roleName == "CommunityHealthWorker" ? "OwnVillageOnly" : null
                    });
                }
            }

            await db.SaveChangesAsync();
        }
    }
}