namespace MchTrack.Api.Models.Views;

public class DueReminderView
{
    public int AppointmentId { get; set; }
    public int MotherId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly ScheduledDate { get; set; }
    public bool Reminder3DaySent { get; set; }
    public bool Reminder1DaySent { get; set; }
    public bool ReminderSameDaySent { get; set; }
    public int DaysUntilAppointment { get; set; }
}