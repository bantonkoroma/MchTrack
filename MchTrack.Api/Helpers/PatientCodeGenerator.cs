using MchTrack.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Helpers;

public static class PatientCodeGenerator
{
    public static async Task<string> GenerateAsync(MchTrackDbContext db)
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"MCH-{year}-";

        var countThisYear = await db.Mothers
            .CountAsync(m => m.PatientCode.StartsWith(prefix));

        return $"{prefix}{(countThisYear + 1):D5}"; // e.g. MCH-2026-00001
    }
}