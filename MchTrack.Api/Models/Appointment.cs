namespace MchTrack.Api.Models;

public class Appointment
{
    public int Id { get; set; }

    public int PregnancyId { get; set; }
    public Pregnancy Pregnancy { get; set; } = null!;

    public DateOnly ScheduledDate { get; set; }

    // One flag per reminder stage — these are what make the future reminder
    // engine safe to run more than once in a day without duplicate messages.
    public bool Reminder3DaySent { get; set; }
    public bool Reminder1DaySent { get; set; }
    public bool ReminderSameDaySent { get; set; }
    public bool DefaulterFollowUpSent { get; set; }

    public string Status { get; set; } = "Scheduled"; // Scheduled, Attended, Missed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TimeOnly? ScheduledTime { get; set; }
}