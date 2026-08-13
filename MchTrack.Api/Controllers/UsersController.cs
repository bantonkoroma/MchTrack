using MchTrack.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "SystemAdministrator")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = _userManager.Users.ToList();
        var result = new List<object>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new
            {
                user.Id,
                user.Email,
                user.FullName,
                user.IsActive,
                user.VillageId,
                Roles = roles
            });
        }

        return Ok(result);
    }

    [HttpGet("roles")]
    public IActionResult GetRoles()
    {
        return Ok(_roleManager.Roles.Select(r => r.Name).ToList());
    }

    public record UpdateStatusRequest(bool IsActive);

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(string id, UpdateStatusRequest request)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.IsActive = request.IsActive;
        await _userManager.UpdateAsync(user);
        return NoContent();
    }

    public record UpdateRoleRequest(string Role);

    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateRole(string id, UpdateRoleRequest request)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, request.Role);

        return NoContent();
    }

    public record UpdateUserInfoRequest(string FullName, string Email, int? VillageId);

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUserInfo(string id, UpdateUserInfoRequest request)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.FullName = request.FullName;
        user.Email = request.Email;
        user.UserName = request.Email;
        user.NormalizedEmail = request.Email.ToUpperInvariant();
        user.NormalizedUserName = request.Email.ToUpperInvariant();
        user.VillageId = request.VillageId;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return NoContent();
    }
}