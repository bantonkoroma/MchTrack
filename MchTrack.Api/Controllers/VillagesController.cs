using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/villages")]
[Authorize]
public class VillagesController : ControllerBase
{
    private readonly MchTrackDbContext _db;

    public VillagesController(MchTrackDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var villages = await _db.Villages
            .Select(v => new { v.Id, v.Name })
            .OrderBy(v => v.Name)
            .ToListAsync();

        return Ok(villages);
    }
}