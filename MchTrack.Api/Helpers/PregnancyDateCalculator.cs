namespace MchTrack.Api.Helpers;

public static class PregnancyDateCalculator
{
    // Standard clinical rule: EDD = LMP + 280 days (40 weeks)
    public static DateOnly CalculateExpectedDeliveryDate(DateOnly lastMenstrualPeriod) =>
        lastMenstrualPeriod.AddDays(280);

    // Gestational age in completed weeks, as of a given visit date
    public static int CalculateGestationalAgeWeeks(DateOnly lastMenstrualPeriod, DateOnly asOfDate) =>
        (asOfDate.DayNumber - lastMenstrualPeriod.DayNumber) / 7;
}