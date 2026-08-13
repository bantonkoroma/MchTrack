namespace MchTrack.Api.Models.Views;

public class DashboardSummaryView
{
    public int TotalMothers { get; set; }
    public int OpenPregnancies { get; set; }
    public int HighRiskPregnancies { get; set; }
    public int TotalChildren { get; set; }
    public int TotalDefaulters { get; set; }
    public int AppointmentsToday { get; set; }
}