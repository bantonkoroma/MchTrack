using MchTrack.Api.Data;
using MchTrack.Api.Dtos;
using MchTrack.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _childService;
    private readonly MchTrackDbContext _db;

    public ChildrenController(IChildService childService, MchTrackDbContext db)
    {
        _childService = childService;
        _db = db;
    }

    [HttpPost]
    [Authorize(Policy = "Permission:RegisterChild")]
    public async Task<ActionResult<ChildDto>> Register(RegisterChildRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _childService.RegisterAsync(request, userId);
        return Ok(result);
    }

    [HttpPost("{childId}/growth-records")]
    [Authorize(Policy = "Permission:RecordGrowth")]
    public async Task<ActionResult<GrowthRecordDto>> RecordGrowth(int childId, RecordGrowthRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _childService.RecordGrowthAsync(childId, request, userId);
        return Ok(result);
    }

    [HttpGet("{id}/immunizations")]
    public async Task<IActionResult> GetImmunizations(int id)
    {
        var child = await _db.Children
            .Include(c => c.Pregnancy).ThenInclude(p => p.Mother)
            .Include(c => c.ImmunizationRecords).ThenInclude(r => r.VaccineSchedule)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (child is null) return NotFound();

        if (!UserCanAccessVillage(child.Pregnancy.Mother.VillageId))
            return Forbid();

        var result = new
        {
            child.Id,
            child.FullName,
            child.DateOfBirth,
            child.Gender,
            Doses = child.ImmunizationRecords
                .OrderBy(r => r.VaccineSchedule.DisplayOrder)
                .Select(r => new
                {
                    r.Id,
                    VaccineName = r.VaccineSchedule.VaccineName,
                    r.DueDate,
                    r.DateGiven,
                    r.Status
                })
        };

        return Ok(result);
    }

    [HttpGet("{id}/growth-records")]
    public async Task<IActionResult> GetGrowthRecords(int id)
    {
        var child = await _db.Children
            .Include(c => c.Pregnancy).ThenInclude(p => p.Mother)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (child is null) return NotFound();

        if (!UserCanAccessVillage(child.Pregnancy.Mother.VillageId))
            return Forbid();

        var records = await _db.GrowthRecords
            .Where(g => g.ChildId == id)
            .OrderByDescending(g => g.VisitDate)
            .Select(g => new
            {
                g.Id,
                g.VisitDate,
                g.WeightKg,
                g.HeightCm,
                g.MuacCm,
                g.NutritionStatus
            })
            .ToListAsync();

        return Ok(records);
    }

    private bool UserCanAccessVillage(int villageId)
    {
        var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(r => r.Value);
        if (!userRoles.Contains("CommunityHealthWorker")) return true;

        var villageIdClaim = User.FindFirst("villageId")?.Value;
        return int.TryParse(villageIdClaim, out var userVillageId) && userVillageId == villageId;
    }
}