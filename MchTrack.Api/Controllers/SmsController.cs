using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/sms")]
public class SmsController : ControllerBase
{
    private readonly MchTrackDbContext _db;

    public SmsController(MchTrackDbContext db) => _db = db;

    [HttpPost("status-callback")]
    [AllowAnonymous]
    public async Task<IActionResult> StatusCallback([FromForm] string MessageSid, [FromForm] string MessageStatus)
    {
        var log = await _db.SmsLogs.FirstOrDefaultAsync(l => l.ProviderMessageId == MessageSid);
        if (log is not null)
        {
            log.Status = MessageStatus;
            await _db.SaveChangesAsync();
        }

        return NoContent();
    }
}