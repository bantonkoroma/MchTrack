using MchTrack.Api.Data;
using MchTrack.Api.Dtos;
using MchTrack.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/immunization-records")]
[Authorize]
public class ImmunizationRecordsController : ControllerBase
{
    private readonly IChildService _childService;
    private readonly MchTrackDbContext _db;

    public ImmunizationRecordsController(IChildService childService, MchTrackDbContext db)
    {
        _childService = childService;
        _db = db;
    }

    [HttpPut("{id}/administer")]
    [Authorize(Policy = "Permission:RecordImmunization")]
    public async Task<IActionResult> Administer(int id, RecordImmunizationRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var success = await _childService.RecordImmunizationAsync(id, request, userId);
        return success ? NoContent() : NotFound();
    }

    [HttpGet("due-this-week")]
    public async Task<IActionResult> GetDueThisWeek()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var weekFromNow = today.AddDays(7);

        var query = _db.ImmunizationRecords
            .Include(r => r.Child).ThenInclude(c => c.Pregnancy).ThenInclude(p => p.Mother)
            .Include(r => r.VaccineSchedule)
            .Where(r => r.Status == "Due" && r.DueDate >= today && r.DueDate <= weekFromNow);

        var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(r => r.Value);
        if (userRoles.Contains("CommunityHealthWorker"))
        {
            var villageIdClaim = User.FindFirst("villageId")?.Value;
            if (int.TryParse(villageIdClaim, out var villageId))
                query = query.Where(r => r.Child.Pregnancy.Mother.VillageId == villageId);
            else
                return Ok(Array.Empty<object>());
        }

        var records = await query
            .OrderBy(r => r.DueDate)
            .Select(r => new
            {
                r.Id,
                ChildId = r.Child.Id,
                ChildName = r.Child.FullName,
                VaccineName = r.VaccineSchedule.VaccineName,
                r.DueDate
            })
            .ToListAsync();

        return Ok(records);
    }
}