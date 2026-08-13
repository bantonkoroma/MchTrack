namespace MchTrack.Api.Models;

public class AncVisit
{
    public int Id { get; set; }

    public int PregnancyId { get; set; }
    public Pregnancy Pregnancy { get; set; } = null!;

    public DateOnly VisitDate { get; set; }
    public int GestationalAgeWeeks { get; set; } // calculated from LMP, not typed

    // Clinical findings — Table 3.4/FR7
    public decimal? WeightKg { get; set; }
    public string? BloodPressure { get; set; }        // e.g. "120/80"
    public decimal? HaemoglobinLevel { get; set; }
    public string? UrineTestResult { get; set; }
    public string? Presentation { get; set; }
    public string? DangerSigns { get; set; }
    public string? TreatmentsGiven { get; set; }

    public string RiskLevelAtVisit { get; set; } = "Low"; // snapshot at the time of this visit

    public DateOnly? NextAppointmentDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
}