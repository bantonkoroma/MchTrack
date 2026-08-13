namespace MchTrack.Api.Dtos;

public class RiskAssessmentInput
{
    public int? MotherAgeYears { get; set; }
    public string? BloodPressure { get; set; }      // e.g. "140/90"
    public decimal? HaemoglobinLevel { get; set; }
    public string? DangerSigns { get; set; }
    public string? Presentation { get; set; }
}