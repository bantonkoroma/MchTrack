using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class RecordAncVisitPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly int _pregnancyId;

    public RecordAncVisitPage(ApiClient apiClient, int pregnancyId, string motherName)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _pregnancyId = pregnancyId;
        MotherNameLabel.Text = motherName;
        VisitDatePicker.Date = DateTime.Today;
    }

    private void OnHasNextAppointmentChanged(object sender, CheckedChangedEventArgs e)
    {
        NextAppointmentSection.IsVisible = e.Value;
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;
        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Saving...";

        var request = new RecordAncVisitRequest
        {
            VisitDate = DateOnly.FromDateTime(VisitDatePicker.Date ?? DateTime.Today),
            WeightKg = decimal.TryParse(WeightEntry.Text, out var weight) ? weight : null,
            BloodPressure = string.IsNullOrWhiteSpace(BloodPressureEntry.Text) ? null : BloodPressureEntry.Text.Trim(),
            HaemoglobinLevel = decimal.TryParse(HaemoglobinEntry.Text, out var hb) ? hb : null,
            UrineTestResult = string.IsNullOrWhiteSpace(UrineTestEntry.Text) ? null : UrineTestEntry.Text.Trim(),
            Presentation = string.IsNullOrWhiteSpace(PresentationEntry.Text) ? null : PresentationEntry.Text.Trim(),
            DangerSigns = string.IsNullOrWhiteSpace(DangerSignsEntry.Text) ? null : DangerSignsEntry.Text.Trim(),
            TreatmentsGiven = string.IsNullOrWhiteSpace(TreatmentsEntry.Text) ? null : TreatmentsEntry.Text.Trim(),
            NextAppointmentDate = HasNextAppointmentCheckBox.IsChecked
    ? DateOnly.FromDateTime(NextAppointmentPicker.Date ?? DateTime.Today)
    : null,
            NextAppointmentTime = HasNextAppointmentCheckBox.IsChecked
    ? TimeOnly.FromTimeSpan(NextAppointmentTimePicker.Time ?? new TimeSpan(9, 0, 0))
    : null
        };

        var (success, result, error) = await _apiClient.RecordAncVisitAsync(_pregnancyId, request);

        SubmitButton.IsEnabled = true;
        SubmitButton.Text = "Save Visit";

        if (!success || result is null)
        {
            StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
            StatusLabel.Text = $"Could not save visit: {error}";
            return;
        }

        ShowRiskPanel(result);

        var message = $"Gestational age: {result.GestationalAgeWeeks} weeks\nRisk level: {result.RiskLevel}";
        if (result.HighRiskAlertRaised)
            message += "\n\nA high-risk alert has been raised for staff review.";

        await AppAlert.Success("Visit Recorded", message);
    }

    private void ShowRiskPanel(AncVisitResult result)
    {
        RiskPanel.IsVisible = true;

        RiskPanel.BackgroundColor = result.RiskLevel switch
        {
            "High" => (Color)Application.Current!.Resources["DangerRed"],
            "Moderate" => (Color)Application.Current!.Resources["Accent"],
            _ => Color.FromArgb("#27AE60")
        };

        RiskLevelLabel.Text = $"{result.RiskLevel} Risk — {result.GestationalAgeWeeks} weeks";
        RiskReasonsLabel.Text = result.RiskReasons.Count > 0
            ? string.Join(" ", result.RiskReasons)
            : "No risk factors identified at this visit.";
    }
}