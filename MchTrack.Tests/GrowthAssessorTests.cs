using MchTrack.Api.Helpers;
using Xunit;

namespace MchTrack.Tests;

public class GrowthAssessorTests
{
    [Theory]
    [InlineData(null, "Normal")]
    [InlineData(13.0, "Normal")]
    [InlineData(12.4, "Moderate")]
    [InlineData(11.5, "Moderate")]
    [InlineData(11.4, "Severe")]
    [InlineData(9.0, "Severe")]
    public void AssessNutritionStatus_ReturnsExpectedCategory(double? muac, string expected)
    {
        var result = GrowthAssessor.AssessNutritionStatus((decimal?)muac);
        Assert.Equal(expected, result);
    }
}