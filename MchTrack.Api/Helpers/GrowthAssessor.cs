namespace MchTrack.Api.Helpers;

public static class GrowthAssessor
{
    // Simplified MUAC-based screening — standard community-health thresholds.
    // Revisit against WHO growth standards / your supervisor's guidance if
    // your report requires exact clinical citation.
    public static string AssessNutritionStatus(decimal? muacCm)
    {
        if (muacCm is null) return "Normal";
        if (muacCm < 11.5m) return "Severe";
        if (muacCm < 12.5m) return "Moderate";
        return "Normal";
    }
}