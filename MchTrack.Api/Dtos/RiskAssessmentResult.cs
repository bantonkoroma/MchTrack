namespace MchTrack.Api.Dtos;

public class RiskAssessmentResult
{
    public string RiskLevel { get; set; } = "Low"; // Low, Moderate, High
    public List<string> Reasons { get; set; } = new();
}