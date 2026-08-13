using MchTrack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Controllers;

[ApiController]
[Route("api/audit-log")]
[Authorize(Roles = "SystemAdministrator")]
public class AuditLogController : ControllerBase
{
    private readonly MchTrackDbContext _db;
    private readonly UserManager<Models.ApplicationUser> _userManager;

    public AuditLogController(MchTrackDbContext db, UserManager<Models.ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var entries = await _db.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(100)
            .ToListAsync();

        // Look up every distinct user in one batch, rather than one query per row.
        var userIds = entries.Where(e => e.UserId != null).Select(e => e.UserId!).Distinct().ToList();
        var users = await _db.Users
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);

        var result = entries.Select(a => new
        {
            a.Id,
            UserName = a.UserId != null && users.TryGetValue(a.UserId, out var name) ? name : "System",
            a.TableName,
            a.RecordId,
            a.Action,
            a.Timestamp,
            ChangedFields = SummarizeChanges(a.BeforeValues, a.AfterValues, a.Action)
        });

        return Ok(result);
    }

    private static List<string> SummarizeChanges(string? before, string? after, string action)
    {
        var summary = new List<string>();

        if (action == "Insert" && after is not null)
        {
            var afterDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object?>>(after);
            if (afterDict is not null)
            {
                var interesting = afterDict
                    .Where(kv => kv.Key != "Id" && kv.Value is not null && kv.Value.ToString() != "")
                    .Take(4);
                foreach (var (key, value) in interesting)
                    summary.Add($"{key}: {value}");
            }
        }
        else if (action == "Update" && before is not null && after is not null)
        {
            var beforeDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object?>>(before);
            var afterDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object?>>(after);

            if (beforeDict is not null && afterDict is not null)
            {
                foreach (var key in afterDict.Keys)
                {
                    if (key == "Id") continue;

                    var oldVal = beforeDict.TryGetValue(key, out var ov) ? ov?.ToString() : null;
                    var newVal = afterDict.TryGetValue(key, out var nv) ? nv?.ToString() : null;

                    if (oldVal != newVal)
                        summary.Add($"{key}: {oldVal ?? "—"} → {newVal ?? "—"}");
                }
            }
        }

        return summary.Take(5).ToList();
    }
}