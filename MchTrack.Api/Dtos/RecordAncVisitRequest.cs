namespace MchTrack.Api.Dtos;

public class RecordAncVisitRequest
{
    public DateOnly VisitDate { get; set; }
    public decimal? WeightKg { get; set; }
    public string? BloodPressure { get; set; }
    public decimal? HaemoglobinLevel { get; set; }
    public string? UrineTestResult { get; set; }
    public string? Presentation { get; set; }
    public string? DangerSigns { get; set; }
    public string? TreatmentsGiven { get; set; }
    public DateOnly? NextAppointmentDate { get; set; }
    public TimeOnly? NextAppointmentTime { get; set; }
}