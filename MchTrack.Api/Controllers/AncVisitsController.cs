using MchTrack.Api.Dtos;
using MchTrack.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/pregnancies/{pregnancyId}/anc-visits")]
[Authorize]
public class AncVisitsController : ControllerBase
{
    private readonly IMotherService _motherService;

    public AncVisitsController(IMotherService motherService) => _motherService = motherService;

    [HttpPost]
    [Authorize(Policy = "Permission:RecordAncVisit")]
    public async Task<ActionResult<AncVisitDto>> RecordVisit(int pregnancyId, RecordAncVisitRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _motherService.RecordAncVisitAsync(pregnancyId, request, userId);
        return Ok(result);
    }
}