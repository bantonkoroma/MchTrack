namespace MchTrack.Api.Dtos;

public class AncVisitDto
{
    public int VisitId { get; set; }
    public int GestationalAgeWeeks { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public List<string> RiskReasons { get; set; } = new();
    public bool HighRiskAlertRaised { get; set; }
    public int? AppointmentId { get; set; }
}