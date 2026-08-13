using MchTrack.Api.Data;
using MchTrack.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/geography")]
[Authorize]
public class GeographyController : ControllerBase
{
    private readonly MchTrackDbContext _db;

    public GeographyController(MchTrackDbContext db) => _db = db;

    [HttpGet("provinces")]
    public async Task<IActionResult> GetProvinces()
    {
        var provinces = await _db.Provinces
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, p.Name })
            .ToListAsync();
        return Ok(provinces);
    }

    [HttpGet("districts")]
    public async Task<IActionResult> GetDistricts([FromQuery] int? provinceId)
    {
        var query = _db.Districts.AsQueryable();
        if (provinceId.HasValue)
            query = query.Where(d => d.ProvinceId == provinceId.Value);

        var districts = await query
            .OrderBy(d => d.Name)
            .Select(d => new { d.Id, d.Name, d.ProvinceId })
            .ToListAsync();
        return Ok(districts);
    }

    [HttpGet("chiefdoms")]
    public async Task<IActionResult> GetChiefdoms([FromQuery] int? districtId)
    {
        var query = _db.Chiefdoms.AsQueryable();
        if (districtId.HasValue)
            query = query.Where(c => c.DistrictId == districtId.Value);

        var chiefdoms = await query
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name, c.DistrictId })
            .ToListAsync();
        return Ok(chiefdoms);
    }

    [HttpGet("villages")]
    public async Task<IActionResult> GetVillagesByChiefdom([FromQuery] int? chiefdomId)
    {
        var query = _db.Villages.AsQueryable();
        if (chiefdomId.HasValue)
            query = query.Where(v => v.ChiefdomId == chiefdomId.Value);

        var villages = await query
            .OrderBy(v => v.Name)
            .Select(v => new { v.Id, v.Name, v.ChiefdomId })
            .ToListAsync();
        return Ok(villages);
    }

    public record CreateVillageRequest(string Name, int ChiefdomId);

    [HttpPost("villages")]
    [Authorize(Roles = "SystemAdministrator")]
    public async Task<IActionResult> CreateVillage(CreateVillageRequest request)
    {
        var chiefdomExists = await _db.Chiefdoms.AnyAsync(c => c.Id == request.ChiefdomId);
        if (!chiefdomExists) return BadRequest(new { message = "Selected chiefdom does not exist." });

        var duplicate = await _db.Villages.AnyAsync(v => v.ChiefdomId == request.ChiefdomId && v.Name == request.Name);
        if (duplicate) return BadRequest(new { message = "A village with this name already exists in that chiefdom." });

        var village = new Village { Name = request.Name, ChiefdomId = request.ChiefdomId };
        _db.Villages.Add(village);
        await _db.SaveChangesAsync();

        return Ok(new { village.Id, village.Name });
    }

    public record CreateChiefdomRequest(string Name, int DistrictId);

    [HttpPost("chiefdoms")]
    [Authorize(Roles = "SystemAdministrator")]
    public async Task<IActionResult> CreateChiefdom(CreateChiefdomRequest request)
    {
        var districtExists = await _db.Districts.AnyAsync(d => d.Id == request.DistrictId);
        if (!districtExists) return BadRequest(new { message = "Selected district does not exist." });

        var chiefdom = new Chiefdom { Name = request.Name, DistrictId = request.DistrictId };
        _db.Chiefdoms.Add(chiefdom);
        await _db.SaveChangesAsync();

        return Ok(new { chiefdom.Id, chiefdom.Name });
    }
}