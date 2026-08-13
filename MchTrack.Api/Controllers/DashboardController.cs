using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly MchTrackDbContext _db;

    public DashboardController(MchTrackDbContext db) => _db = db;

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(r => r.Value);

        if (userRoles.Contains("CommunityHealthWorker"))
        {
            var villageIdClaim = User.FindFirst("villageId")?.Value;
            if (!int.TryParse(villageIdClaim, out var villageId))
            {
                return Ok(new
                {
                    TotalMothers = 0,
                    OpenPregnancies = 0,
                    HighRiskPregnancies = 0,
                    TotalChildren = 0,
                    TotalDefaulters = 0,
                    AppointmentsToday = 0
                });
            }

            var totalMothers = await _db.Mothers.CountAsync(m => m.VillageId == villageId);
            var openPregnancies = await _db.Pregnancies
                .CountAsync(p => !p.IsClosed && p.Mother.VillageId == villageId);
            var highRisk = await _db.Pregnancies
                .CountAsync(p => !p.IsClosed && p.RiskLevel == "High" && p.Mother.VillageId == villageId);
            var totalChildren = await _db.Children
                .CountAsync(c => c.Pregnancy.Mother.VillageId == villageId);
            var today = DateOnly.FromDateTime(DateTime.Today);
            var appointmentsToday = await _db.Appointments
                .CountAsync(a => a.Status == "Scheduled" && a.ScheduledDate == today && a.Pregnancy.Mother.VillageId == villageId);

            var villageName = await _db.Villages.Where(v => v.Id == villageId).Select(v => v.Name).FirstOrDefaultAsync();
            var totalDefaulters = await _db.Defaulters.CountAsync(d => d.VillageName == villageName);

            return Ok(new
            {
                TotalMothers = totalMothers,
                OpenPregnancies = openPregnancies,
                HighRiskPregnancies = highRisk,
                TotalChildren = totalChildren,
                TotalDefaulters = totalDefaulters,
                AppointmentsToday = appointmentsToday
            });
        }

        var summary = await _db.DashboardSummary.FirstOrDefaultAsync();
        return Ok(summary);
    }

    [HttpGet("today-schedule")]
    public async Task<IActionResult> GetTodaySchedule()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var query = _db.Appointments
            .Include(a => a.Pregnancy).ThenInclude(p => p.Mother)
            .Where(a => a.ScheduledDate == today && a.Status == "Scheduled");

        var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(r => r.Value);
        if (userRoles.Contains("CommunityHealthWorker"))
        {
            var villageIdClaim = User.FindFirst("villageId")?.Value;
            if (int.TryParse(villageIdClaim, out var villageId))
                query = query.Where(a => a.Pregnancy.Mother.VillageId == villageId);
            else
                return Ok(Array.Empty<object>());
        }

        var appointments = await query
            .OrderBy(a => a.Id)
            .Take(5)
            .Select(a => new
            {
                a.Id,
                MotherId = a.Pregnancy.Mother.Id,
                MotherName = a.Pregnancy.Mother.FullName,
                a.ScheduledTime
            })
            .ToListAsync();

        return Ok(appointments);
    }
}