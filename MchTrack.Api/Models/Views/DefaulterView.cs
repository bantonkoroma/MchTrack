namespace MchTrack.Api.Models.Views;

public class DefaulterView
{
    public int AppointmentId { get; set; }
    public int MotherId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public DateOnly ScheduledDate { get; set; }
    public int DaysOverdue { get; set; }
    public bool DefaulterFollowUpSent { get; set; }
}