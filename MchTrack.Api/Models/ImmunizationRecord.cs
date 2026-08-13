namespace MchTrack.Api.Models;

public class ImmunizationRecord
{
    public int Id { get; set; }

    public int ChildId { get; set; }
    public Child Child { get; set; } = null!;

    public int VaccineScheduleId { get; set; }
    public VaccineSchedule VaccineSchedule { get; set; } = null!;

    public DateOnly DueDate { get; set; }      // calculated: child.DateOfBirth + DueAgeDays
    public DateOnly? DateGiven { get; set; }
    public string Status { get; set; } = "Due"; // Due, Given, Missed

    public string? CreatedBy { get; set; }
}