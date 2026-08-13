using MchTrack.Api.Helpers;
using Xunit;

namespace MchTrack.Tests;

public class PregnancyDateCalculatorTests
{
    [Fact]
    public void CalculateExpectedDeliveryDate_AddsTwoEightyDays()
    {
        var lmp = new DateOnly(2026, 1, 1);
        var edd = PregnancyDateCalculator.CalculateExpectedDeliveryDate(lmp);
        Assert.Equal(new DateOnly(2026, 10, 8), edd); // 2026-01-01 + 280 days
    }

    [Theory]
    [InlineData("2026-01-01", "2026-01-08", 1)]  // exactly 1 week later
    [InlineData("2026-01-01", "2026-01-01", 0)]  // same day
    [InlineData("2026-01-01", "2026-02-26", 8)]  // 56 days later
    public void CalculateGestationalAgeWeeks_ReturnsCompletedWeeks(string lmp, string asOf, int expectedWeeks)
    {
        var result = PregnancyDateCalculator.CalculateGestationalAgeWeeks(
            DateOnly.Parse(lmp), DateOnly.Parse(asOf));

        Assert.Equal(expectedWeeks, result);
    }
}