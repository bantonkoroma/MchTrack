using MchTrack.Api.Data;
using MchTrack.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Services;

public class ReminderService : IReminderService
{
    private readonly MchTrackDbContext _db;
    private readonly ISmsService _smsService;

    public ReminderService(MchTrackDbContext db, ISmsService smsService)
    {
        _db = db;
        _smsService = smsService;
    }

    public async Task RunAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        await RunForwardPassAsync(today);
        await RunBackwardPassAsync(today);
    }

    // Forward pass: send the 3-day, 1-day, and same-day reminders for
    // appointments that are still upcoming. Each stage is guarded by its own
    // boolean flag, so re-running this job the same day never double-sends.
    private async Task RunForwardPassAsync(DateOnly today)
    {
        var upcoming = await _db.Appointments
            .Include(a => a.Pregnancy).ThenInclude(p => p.Mother)
            .Where(a => a.Status == "Scheduled")
            .Where(a => !a.Reminder3DaySent || !a.Reminder1DaySent || !a.ReminderSameDaySent)
            .ToListAsync();

        foreach (var appointment in upcoming)
        {
            var daysUntil = appointment.ScheduledDate.DayNumber - today.DayNumber;
            var mother = appointment.Pregnancy.Mother;

            if (daysUntil == 3 && !appointment.Reminder3DaySent)
            {
                await _smsService.SendAsync(mother.Id, mother.PhoneNumber,
                    $"Dear {mother.FullName}, your antenatal appointment is in 3 days, on {appointment.ScheduledDate:d MMM yyyy}.",
                    "Reminder3Day");
                appointment.Reminder3DaySent = true;
            }
            else if (daysUntil == 1 && !appointment.Reminder1DaySent)
            {
                await _smsService.SendAsync(mother.Id, mother.PhoneNumber,
                    $"Dear {mother.FullName}, your antenatal appointment is tomorrow, {appointment.ScheduledDate:d MMM yyyy}.",
                    "Reminder1Day");
                appointment.Reminder1DaySent = true;
            }
            else if (daysUntil == 0 && !appointment.ReminderSameDaySent)
            {
                await _smsService.SendAsync(mother.Id, mother.PhoneNumber,
                    $"Dear {mother.FullName}, your antenatal appointment is today. Please visit the facility.",
                    "ReminderSameDay");
                appointment.ReminderSameDaySent = true;
            }
        }

        await _db.SaveChangesAsync();
    }

    // Backward pass: any appointment whose date has already passed and is
    // still "Scheduled" gets marked Missed, and gets exactly one follow-up
    // message, guarded the same way.
    private async Task RunBackwardPassAsync(DateOnly today)
    {
        var overdue = await _db.Appointments
            .Include(a => a.Pregnancy).ThenInclude(p => p.Mother)
            .Where(a => a.Status == "Scheduled" && a.ScheduledDate < today)
            .ToListAsync();

        foreach (var appointment in overdue)
        {
            appointment.Status = "Missed";
            var mother = appointment.Pregnancy.Mother;

            if (!appointment.DefaulterFollowUpSent)
            {
                await _smsService.SendAsync(mother.Id, mother.PhoneNumber,
                    $"Dear {mother.FullName}, we missed you at your antenatal appointment on " +
                    $"{appointment.ScheduledDate:d MMM yyyy}. Please visit the facility as soon as possible.",
                    "DefaulterFollowUp");
                appointment.DefaulterFollowUpSent = true;
            }
        }

        await _db.SaveChangesAsync();
    }
}