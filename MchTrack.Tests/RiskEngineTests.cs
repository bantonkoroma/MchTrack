using MchTrack.Api.Dtos;
using MchTrack.Api.Services;
using Xunit;

namespace MchTrack.Tests;

public class RiskEngineTests
{
    private readonly RiskEngine _riskEngine = new();

    [Fact]
    public void Evaluate_NoRiskFactors_ReturnsLow()
    {
        var result = _riskEngine.Evaluate(new RiskAssessmentInput
        {
            MotherAgeYears = 28,
            BloodPressure = "118/76",
            HaemoglobinLevel = 12.0m,
            Presentation = "Cephalic"
        });

        Assert.Equal("Low", result.RiskLevel);
        Assert.Empty(result.Reasons);
    }

    [Fact]
    public void Evaluate_AnyDangerSign_ReturnsHighRegardlessOfOtherFactors()
    {
        var result = _riskEngine.Evaluate(new RiskAssessmentInput
        {
            MotherAgeYears = 28,
            BloodPressure = "118/76",
            DangerSigns = "Severe headache"
        });

        Assert.Equal("High", result.RiskLevel);
    }

    [Theory]
    [InlineData(16)]  // under 18
    [InlineData(38)]  // over 35
    public void Evaluate_AgeOutsideNormalRange_AddsReason(int age)
    {
        var result = _riskEngine.Evaluate(new RiskAssessmentInput { MotherAgeYears = age });

        Assert.Single(result.Reasons);
        Assert.Equal("Moderate", result.RiskLevel);
    }

    [Fact]
    public void Evaluate_ElevatedBloodPressure_FlaggedCorrectly()
    {
        var result = _riskEngine.Evaluate(new RiskAssessmentInput { BloodPressure = "150/95" });

        Assert.Contains(result.Reasons, r => r.Contains("blood pressure"));
    }

    [Fact]
    public void Evaluate_LowHaemoglobin_FlaggedCorrectly()
    {
        var result = _riskEngine.Evaluate(new RiskAssessmentInput { HaemoglobinLevel = 7.5m });

        Assert.Contains(result.Reasons, r => r.Contains("haemoglobin"));
    }

    [Fact]
    public void Evaluate_BreechPresentation_FlaggedCorrectly()
    {
        var result = _riskEngine.Evaluate(new RiskAssessmentInput { Presentation = "Breech" });

        Assert.Contains(result.Reasons, r => r.Contains("presentation"));
    }
}