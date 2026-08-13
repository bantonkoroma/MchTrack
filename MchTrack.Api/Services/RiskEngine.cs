using MchTrack.Api.Dtos;
using MchTrack.Api.Services.Interfaces;

namespace MchTrack.Api.Services;

// Deliberately free of any database access — a pure function of clinical
// inputs to a risk level. This is what makes it trivial to unit test later,
// and it's the single place your document's "high-risk" definition lives.
public class RiskEngine : IRiskEngine
{
    public RiskAssessmentResult Evaluate(RiskAssessmentInput input)
    {
        var reasons = new List<string>();

        if (input.MotherAgeYears is { } age)
        {
            if (age < 18) reasons.Add("Mother is under 18 years old.");
            if (age > 35) reasons.Add("Mother is over 35 years old.");
        }

        if (TryParseBloodPressure(input.BloodPressure, out var systolic, out var diastolic))
        {
            if (systolic >= 140 || diastolic >= 90)
                reasons.Add($"Elevated blood pressure ({systolic}/{diastolic}).");
        }

        if (input.HaemoglobinLevel is { } hb && hb < 9)
            reasons.Add($"Low haemoglobin ({hb} g/dL).");

        if (!string.IsNullOrWhiteSpace(input.DangerSigns))
            reasons.Add($"Danger sign(s) recorded: {input.DangerSigns}.");

        if (!string.IsNullOrWhiteSpace(input.Presentation) &&
            (input.Presentation.Contains("breech", StringComparison.OrdinalIgnoreCase) ||
             input.Presentation.Contains("transverse", StringComparison.OrdinalIgnoreCase)))
            reasons.Add($"Abnormal presentation: {input.Presentation}.");

        var level = reasons.Count switch
        {
            0 => "Low",
            1 => "Moderate",
            _ => "High"
        };

        // Any danger sign alone is high risk regardless of count.
        if (!string.IsNullOrWhiteSpace(input.DangerSigns))
            level = "High";

        return new RiskAssessmentResult { RiskLevel = level, Reasons = reasons };
    }

    private static bool TryParseBloodPressure(string? bp, out int systolic, out int diastolic)
    {
        systolic = 0; diastolic = 0;
        if (string.IsNullOrWhiteSpace(bp)) return false;

        var parts = bp.Split('/');
        return parts.Length == 2
            && int.TryParse(parts[0], out systolic)
            && int.TryParse(parts[1], out diastolic);
    }
}