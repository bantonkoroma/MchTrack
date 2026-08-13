using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class GrowthMonitoringPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly int _childId;

    public GrowthMonitoringPage(ApiClient apiClient, int childId, string childName)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _childId = childId;
        ChildContextLabel.Text = $"Growth records for {childName}";
        VisitDatePicker.Date = DateTime.Today;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        await LoadHistoryAsync();
    }

    private async Task LoadHistoryAsync()
    {
        HistoryContainer.Children.Clear();

        try
        {
            var records = await _apiClient.GetGrowthRecordsAsync(_childId);

            if (records.Count == 0)
            {
                HistoryContainer.Children.Add(new Label
                {
                    Text = "No growth records yet.",
                    FontSize = 12,
                    TextColor = (Color)Application.Current!.Resources["TextMuted"]
                });
                return;
            }

            foreach (var record in records)
                HistoryContainer.Children.Add(BuildHistoryCard(record));
        }
        catch (Exception ex)
        {
            HistoryContainer.Children.Add(new Label
            {
                Text = $"Could not load history: {ex.Message}",
                FontSize = 12,
                TextColor = (Color)Application.Current!.Resources["DangerRed"]
            });
        }
    }

    private Frame BuildHistoryCard(GrowthRecordResult record)
    {
        var statusColor = record.NutritionStatus switch
        {
            "Severe" => Color.FromArgb("#DC2626"),
            "Moderate" => Color.FromArgb("#F2994A"),
            _ => Color.FromArgb("#27AE60")
        };

        var row = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) } };

        var textStack = new VerticalStackLayout { Spacing = 3 };
        textStack.Children.Add(new Label
        {
            Text = record.VisitDate.ToString("d MMM yyyy"),
            FontSize = 13,
            FontAttributes = FontAttributes.Bold,
            TextColor = (Color)Application.Current!.Resources["TextDark"]
        });

        var detailsText = $"Weight: {record.WeightKg} kg";
        if (record.HeightCm is { } h) detailsText += $"  •  Height: {h} cm";
        if (record.MuacCm is { } m) detailsText += $"  •  MUAC: {m} cm";

        textStack.Children.Add(new Label
        {
            Text = detailsText,
            FontSize = 11,
            TextColor = (Color)Application.Current!.Resources["TextMuted"]
        });
        row.Children.Add(textStack);
        Grid.SetColumn(textStack, 0);

        var badge = new Frame
        {
            Padding = new Thickness(8, 4),
            CornerRadius = 10,
            HasShadow = false,
            BorderColor = Colors.Transparent,
            BackgroundColor = statusColor,
            VerticalOptions = LayoutOptions.Center,
            Content = new Label { Text = record.NutritionStatus, FontSize = 10, TextColor = Colors.White, FontAttributes = FontAttributes.Bold }
        };
        row.Children.Add(badge);
        Grid.SetColumn(badge, 1);

        return new Frame
        {
            Padding = 14,
            CornerRadius = 12,
            HasShadow = true,
            BackgroundColor = (Color)Application.Current!.Resources["CardBackground"],
            BorderColor = (Color)Application.Current!.Resources["PrimaryLight"],
            Content = row
        };
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (!decimal.TryParse(WeightEntry.Text, out var weight))
        {
            ShowError("Please enter a valid weight.");
            return;
        }

        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Saving...";

        var request = new RecordGrowthRequest
        {
            VisitDate = DateOnly.FromDateTime(VisitDatePicker.Date ?? DateTime.Today),
            WeightKg = weight,
            HeightCm = decimal.TryParse(HeightEntry.Text, out var height) ? height : null,
            MuacCm = decimal.TryParse(MuacEntry.Text, out var muac) ? muac : null
        };

        var (success, result, error) = await _apiClient.RecordGrowthAsync(_childId, request);

        SubmitButton.IsEnabled = true;
        SubmitButton.Text = "Save Measurement";

        if (!success || result is null)
        {
            ShowError($"Could not save: {error}");
            return;
        }

        WeightEntry.Text = string.Empty;
        HeightEntry.Text = string.Empty;
        MuacEntry.Text = string.Empty;

        await AppAlert.Success("Measurement Recorded", $"Nutrition status: {result.NutritionStatus}");
        await LoadHistoryAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}