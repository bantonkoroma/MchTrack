namespace MchTrack.Api.Dtos;

public class MotherProfileDto
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string VillageName { get; set; } = string.Empty;

    public List<PregnancySummaryDto> Pregnancies { get; set; } = new();
    public List<ChildSummaryDto> Children { get; set; } = new();
}

public class PregnancySummaryDto
{
    public int Id { get; set; }
    public DateOnly LastMenstrualPeriod { get; set; }
    public DateOnly ExpectedDeliveryDate { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public string? DeliveryMode { get; set; }
    public string? DeliveryComplications { get; set; }
    public string? PlaceOfDelivery { get; set; }
    public List<AncVisitSummaryDto> Visits { get; set; } = new();
}

public class AncVisitSummaryDto
{
    public int Id { get; set; }
    public DateOnly VisitDate { get; set; }
    public int GestationalAgeWeeks { get; set; }
    public string RiskLevelAtVisit { get; set; } = string.Empty;
    public string? BloodPressure { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal? HaemoglobinLevel { get; set; }
}
public class ChildSummaryDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int DosesGiven { get; set; }
    public int DosesTotal { get; set; }
}