using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/search")]
[Authorize]
public class SearchController : ControllerBase
{
    private readonly MchTrackDbContext _db;

    public SearchController(MchTrackDbContext db) => _db = db;

    // FR22: search by name, phone, patient identifier or village.
    [HttpGet("mothers")]
    public async Task<IActionResult> SearchMothers([FromQuery] string? q)
    {
        var term = q?.Trim() ?? string.Empty;

        var query = _db.Mothers
            .Include(m => m.Village)
            .Include(m => m.Pregnancies.Where(p => !p.IsClosed))
            .AsQueryable();

        // FR25: a Community Health Worker only ever sees mothers in their own
        // village. Applied inside the query itself, not by hiding a UI element.
        var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(r => r.Value);
        if (userRoles.Contains("CommunityHealthWorker"))
        {
            var villageIdClaim = User.FindFirst("villageId")?.Value;
            if (int.TryParse(villageIdClaim, out var villageId))
            {
                query = query.Where(m => m.VillageId == villageId);
            }
            else
            {
                // A CHW with no assigned village sees nothing, rather than everything.
                return Ok(Array.Empty<object>());
            }
        }

        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(m =>
                m.FullName.Contains(term) ||
                m.PhoneNumber.Contains(term) ||
                m.PatientCode.Contains(term) ||
                m.Village.Name.Contains(term));
        }

        var results = await query
            .OrderBy(m => m.FullName)
            .Take(50)
            .Select(m => new
            {
                m.Id,
                m.PatientCode,
                m.FullName,
                m.PhoneNumber,
                VillageName = m.Village.Name,
                OpenPregnancyId = m.Pregnancies.Select(p => (int?)p.Id).FirstOrDefault(),
                RiskLevel = m.Pregnancies.Select(p => p.RiskLevel).FirstOrDefault()
            })
            .ToListAsync();

        return Ok(results);
    }
}