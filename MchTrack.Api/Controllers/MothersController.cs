using MchTrack.Api.Dtos;
using MchTrack.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MothersController : ControllerBase
{
    private readonly IMotherService _motherService;

    public MothersController(IMotherService motherService) => _motherService = motherService;

    [HttpPost]
    [Authorize(Policy = "Permission:RegisterMother")]
    public async Task<ActionResult<MotherDto>> Register(RegisterMotherRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _motherService.RegisterAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MotherDto>> GetById(int id)
    {
        var mother = await _motherService.GetByIdAsync(id);
        return mother is null ? NotFound() : Ok(mother);
    }

    [HttpGet("{id}/profile")]
    public async Task<IActionResult> GetProfile(int id)
    {
        var mother = await _motherService.GetProfileAsync(id);
        return mother is null ? NotFound() : Ok(mother);
    }


    [HttpPut("{id}")]
    [Authorize(Policy = "Permission:RegisterMother")]
    public async Task<IActionResult> UpdateMother(int id, UpdateMotherRequest request)
    {
        var result = await _motherService.UpdateAsync(id, request);
        return result is null ? NotFound() : Ok(result);
    }

    public record StartPregnancyRequest(DateOnly LastMenstrualPeriod);

    [HttpPost("{id}/pregnancies")]
    [Authorize(Policy = "Permission:RegisterMother")]
    public async Task<IActionResult> StartNewPregnancy(int id, StartPregnancyRequest request)
    {
        try
        {
            var result = await _motherService.StartNewPregnancyAsync(id, request.LastMenstrualPeriod);
            return result is null ? NotFound() : Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}