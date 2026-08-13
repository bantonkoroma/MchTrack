using MchTrack.Api.Data;
using MchTrack.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly MchTrackDbContext _db;

    public ReportsController(IReportService reportService, MchTrackDbContext db)
    {
        _reportService = reportService;
        _db = db;
    }

    [HttpGet("defaulters")]
    [Authorize(Policy = "Permission:ViewDefaulters")]
    public async Task<IActionResult> GetDefaulters()
    {
        var query = _db.Defaulters.AsQueryable();

        var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(r => r.Value);
        if (userRoles.Contains("CommunityHealthWorker"))
        {
            var villageIdClaim = User.FindFirst("villageId")?.Value;
            if (int.TryParse(villageIdClaim, out var villageId))
            {
                // v_defaulters already exposes VillageName; join back to Villages by name
                // is fragile, so instead filter defaulters by matching mother's village directly.
                var villageName = await _db.Villages
                    .Where(v => v.Id == villageId)
                    .Select(v => v.Name)
                    .FirstOrDefaultAsync();

                query = query.Where(d => d.VillageName == villageName);
            }
            else
            {
                return Ok(Array.Empty<object>());
            }
        }

        var defaulters = await query
            .OrderByDescending(d => d.DaysOverdue)
            .ToListAsync();

        return Ok(defaulters);
    }

    [HttpGet("defaulters/pdf")]
    [Authorize(Policy = "Permission:ViewDefaulters")]
    public async Task<IActionResult> DefaultersPdf()
    {
        var bytes = await _reportService.GenerateDefaultersPdfAsync();
        return File(bytes, "application/pdf", $"defaulters_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }

    [HttpGet("defaulters/excel")]
    [Authorize(Policy = "Permission:ViewDefaulters")]
    public async Task<IActionResult> DefaultersExcel()
    {
        var bytes = await _reportService.GenerateDefaultersExcelAsync();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"defaulters_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }

    [HttpGet("summary")]
    [Authorize(Policy = "Permission:ViewDefaulters")]
    public async Task<IActionResult> GetSummary()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var previousMonthStart = monthStart.AddMonths(-1);
        var previousMonthEnd = monthStart.AddDays(-1);

        var newMothersThisMonth = await _db.Mothers.CountAsync(m => DateOnly.FromDateTime(m.CreatedAt) >= monthStart);
        var newMothersLastMonth = await _db.Mothers.CountAsync(m =>
            DateOnly.FromDateTime(m.CreatedAt) >= previousMonthStart && DateOnly.FromDateTime(m.CreatedAt) <= previousMonthEnd);

        var ancVisitsThisMonth = await _db.AncVisits.CountAsync(v => v.VisitDate >= monthStart);
        var ancVisitsLastMonth = await _db.AncVisits.CountAsync(v => v.VisitDate >= previousMonthStart && v.VisitDate <= previousMonthEnd);

        var immunizationsThisMonth = await _db.ImmunizationRecords.CountAsync(r => r.DateGiven != null && r.DateGiven >= monthStart);
        var immunizationsLastMonth = await _db.ImmunizationRecords.CountAsync(r =>
            r.DateGiven != null && r.DateGiven >= previousMonthStart && r.DateGiven <= previousMonthEnd);

        var highRiskNow = await _db.Pregnancies.CountAsync(p => !p.IsClosed && p.RiskLevel == "High");
        var highRiskLastMonth = await _db.AncVisits.CountAsync(v =>
            v.RiskLevelAtVisit == "High" && v.VisitDate >= previousMonthStart && v.VisitDate <= previousMonthEnd);

        static int PercentChange(int current, int previous)
        {
            if (previous == 0) return current > 0 ? 100 : 0;
            return (int)Math.Round((current - previous) / (double)previous * 100);
        }

        // Weekly ANC attendance for the last 4 weeks
        var weeks = new List<object>();
        for (int i = 3; i >= 0; i--)
        {
            var weekStart = today.AddDays(-7 * i - (int)today.DayOfWeek);
            var weekEnd = weekStart.AddDays(6);
            var count = await _db.AncVisits.CountAsync(v => v.VisitDate >= weekStart && v.VisitDate <= weekEnd);
            weeks.Add(new { Label = $"Week {4 - i}", Count = count });
        }

        return Ok(new
        {
            NewMothers = newMothersThisMonth,
            NewMothersChangePercent = PercentChange(newMothersThisMonth, newMothersLastMonth),
            AncVisits = ancVisitsThisMonth,
            AncVisitsChangePercent = PercentChange(ancVisitsThisMonth, ancVisitsLastMonth),
            Immunizations = immunizationsThisMonth,
            ImmunizationsChangePercent = PercentChange(immunizationsThisMonth, immunizationsLastMonth),
            HighRisk = highRiskNow,
            HighRiskChangePercent = PercentChange(highRiskNow, highRiskLastMonth),
            WeeklyAttendance = weeks
        });
    }
}