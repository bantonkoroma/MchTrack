using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class ChildImmunizationPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly int _childId;
    private string _childName = string.Empty;

    public ChildImmunizationPage(ApiClient apiClient, int childId)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _childId = childId;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var detail = await _apiClient.GetChildImmunizationsAsync(_childId);
            if (detail is null) return;

            ChildNameLabel.Text = detail.FullName;
            var ageMonths = ((DateTime.Today.Year - detail.DateOfBirth.Year) * 12) + DateTime.Today.Month - detail.DateOfBirth.Month;
            ChildInfoLabel.Text = ageMonths >= 1 ? $"{ageMonths} months old" : "Newborn";
            _childName = detail.FullName;

            BuildTimeline(detail.Doses);
        }
        catch (Exception ex)
        {
            await AppAlert.Error("Error", $"Could not load immunization card: {ex.Message}");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            ContentScrollView.IsVisible = true;
            AddRecordButton.IsVisible = true;
        }
    }

    private void BuildTimeline(List<ImmunizationDose> doses)
    {
        TimelineGrid.Children.Clear();
        TimelineGrid.RowDefinitions.Clear();

        for (int i = 0; i < doses.Count; i++)
        {
            TimelineGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            var dose = doses[i];
            var isLast = i == doses.Count - 1;

            var (dotColor, statusText, pillBg, pillText) = dose.Status switch
            {
                "Given" => (Color.FromArgb("#27AE60"), dose.VaccineName, Color.FromArgb("#E4F5EA"), "Completed"),
                "Missed" => (Color.FromArgb("#DC2626"), dose.VaccineName, Color.FromArgb("#FCE9E9"), "Missed"),
                _ when dose.DueDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(14)) &&
                       dose.DueDate >= DateOnly.FromDateTime(DateTime.Today)
                    => (Color.FromArgb("#F2994A"), dose.VaccineName, Color.FromArgb("#FDEFE0"), "Due soon"),
                _ => (Color.FromArgb("#3B82F6"), dose.VaccineName, Color.FromArgb("#E5EEFC"), "Upcoming")
            };

            // Column 0: dot + connecting line
            var dotColumn = new Grid { RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) } };

            var dot = new Frame
            {
                Style = (Style)Application.Current!.Resources["TimelineDot"],
                BackgroundColor = dotColor
            };
            dotColumn.Children.Add(dot);
            Grid.SetRow(dot, 0);

            if (!isLast)
            {
                var line = new BoxView
                {
                    WidthRequest = 2,
                    BackgroundColor = Color.FromArgb("#E5E7EB"),
                    HorizontalOptions = LayoutOptions.Center,
                    Margin = new Thickness(0, 2)
                };
                dotColumn.Children.Add(line);
                Grid.SetRow(line, 1);
            }

            TimelineGrid.Children.Add(dotColumn);
            Grid.SetRow(dotColumn, i);
            Grid.SetColumn(dotColumn, 0);

            // Column 1: content row
            var contentGrid = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                Margin = new Thickness(0, 0, 0, 22)
            };

            var textStack = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
            textStack.Children.Add(new Label
            {
                Text = statusText,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = (Color)Application.Current!.Resources["TextDark"]
            });
            textStack.Children.Add(new Label
            {
                Text = dose.Status == "Given"
                    ? dose.DateGiven?.ToString("d MMM yyyy") ?? ""
                    : $"Due {dose.DueDate:d MMM yyyy}",
                FontSize = 11,
                TextColor = (Color)Application.Current!.Resources["TextMuted"]
            });
            contentGrid.Children.Add(textStack);
            Grid.SetColumn(textStack, 0);

            var pill = new Frame
            {
                Style = (Style)Application.Current!.Resources["StatusPill"],
                BackgroundColor = pillBg,
                VerticalOptions = LayoutOptions.Center,
                Content = new Label { Text = pillText, FontSize = 11, FontAttributes = FontAttributes.Bold, TextColor = dotColor }
            };

            if (dose.Status != "Given")
            {
                var tap = new TapGestureRecognizer();
                tap.Tapped += async (s, e) =>
                {
                    var confirm = await Application.Current!.Windows[0].Page!.DisplayAlert(
                        "Mark as Given", $"Record {dose.VaccineName} as administered today?", "Yes", "Cancel");
                    if (!confirm) return;

                    var success = await _apiClient.AdministerDoseAsync(dose.Id, DateOnly.FromDateTime(DateTime.Today));
                    if (success) await LoadAsync();
                    else await AppAlert.Error("Error", "Could not update this dose. Please try again.");
                };
                pill.GestureRecognizers.Add(tap);
            }

            contentGrid.Children.Add(pill);
            Grid.SetColumn(pill, 1);

            TimelineGrid.Children.Add(contentGrid);
            Grid.SetRow(contentGrid, i);
            Grid.SetColumn(contentGrid, 1);
        }
    }

    private async void OnGrowthClicked(object sender, EventArgs e)
    {
        var page = new GrowthMonitoringPage(_apiClient, _childId, _childName);
        await Navigation.PushAsync(page);
    }

    private async void OnAddRecordClicked(object sender, EventArgs e)
    {
        await AppAlert.Error("Immunization Records",
            "Tap any status pill above (Due soon / Upcoming / Missed) to mark that dose as given.");
    }
}