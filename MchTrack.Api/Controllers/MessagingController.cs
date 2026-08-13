using MchTrack.Api.Data;
using MchTrack.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/messaging")]
[Authorize]
public class MessagingController : ControllerBase
{
    private readonly ISmsService _smsService;
    private readonly MchTrackDbContext _db;

    public MessagingController(ISmsService smsService, MchTrackDbContext db)
    {
        _smsService = smsService;
        _db = db;
    }

    public record SendToMotherRequest(int MotherId, string Message);
    public record SendToNumberRequest(string PhoneNumber, string Message);
    public record SendToVillageRequest(int VillageId, string Message);

    [HttpPost("send/mother")]
    public async Task<IActionResult> SendToMother(SendToMotherRequest request)
    {
        var mother = await _db.Mothers.FirstOrDefaultAsync(m => m.Id == request.MotherId);
        if (mother is null) return NotFound();

        try
        {
            await _smsService.SendAsync(mother.Id, mother.PhoneNumber, request.Message, "AdHoc");
            return Ok(new { sentTo = 1 });
        }
        catch (InvalidOperationException)
        {
            return BadRequest(new
            {
                message = $"The message to {mother.FullName} contains sensitive health information that can't be sent by SMS. Please rephrase it."
            });
        }
    }

    [HttpPost("send/number")]
    public async Task<IActionResult> SendToNumber(SendToNumberRequest request)
    {
        // No MotherId to associate — use 0 as a sentinel; SmsLog still records the number and message.
        try
        {
            await _smsService.SendAsync(0, request.PhoneNumber, request.Message, "AdHocNumber");
            return Ok(new { sentTo = 1 });
        }
        catch (InvalidOperationException)
        {
            return BadRequest(new
            {
                message = "This message contains sensitive health information that can't be sent by SMS. Please rephrase it."
            });
        }
    }

    [HttpPost("send/village")]
    public async Task<IActionResult> SendToVillage(SendToVillageRequest request)
    {
        var mothers = await _db.Mothers
            .Where(m => m.VillageId == request.VillageId)
            .ToListAsync();

        if (mothers.Count == 0)
            return Ok(new { sentTo = 0 });

        var sentCount = 0;
        var blocked = false;
        string? blockedMotherName = null;

        foreach (var mother in mothers)
        {
            try
            {
                await _smsService.SendAsync(mother.Id, mother.PhoneNumber, request.Message, "AdHocVillage");
                sentCount++;
            }
            catch (InvalidOperationException)
            {
                blocked = true;
                blockedMotherName = mother.FullName;
                break; // stop the whole broadcast the moment the filter rejects the message
            }
        }

        if (blocked)
        {
            return BadRequest(new
            {
                message = $"This message contains sensitive health information that can't be sent by SMS. " +
                          $"The broadcast was stopped before reaching {blockedMotherName} — no messages were sent."
            });
        }

        return Ok(new { sentTo = sentCount });
    }
}