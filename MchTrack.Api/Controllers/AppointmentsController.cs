using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly MchTrackDbContext _db;

    public AppointmentsController(MchTrackDbContext db) => _db = db;

    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate([FromQuery] DateOnly date)
    {
        var query = _db.Appointments
            .Include(a => a.Pregnancy).ThenInclude(p => p.Mother)
            .Where(a => a.ScheduledDate == date && a.Status == "Scheduled");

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
            .Select(a => new
            {
                a.Id,
                MotherId = a.Pregnancy.Mother.Id,
                MotherName = a.Pregnancy.Mother.FullName,
                a.ScheduledDate,
                a.ScheduledTime,
                a.Status
            })
            .ToListAsync();

        return Ok(appointments);
    }
}