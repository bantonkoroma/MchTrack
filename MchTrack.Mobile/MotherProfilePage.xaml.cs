using MchTrack.Mobile.Services;
using MchTrack.Mobile.Extensions;

namespace MchTrack.Mobile;

public partial class MotherProfilePage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly int _motherId;
    private int? _openPregnancyId;
    private string _motherName = string.Empty;
    private string _motherPhone = string.Empty;
    private DateOnly? _motherDob;
    private string _motherVillage = string.Empty;

    public MotherProfilePage(ApiClient apiClient, int motherId)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _motherId = motherId;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;

        try
        {
            var profile = await _apiClient.GetMotherProfileAsync(_motherId);
            if (profile is null)
            {
                NoDataLabel.Text = "Mother not found.";
                NoDataLabel.IsVisible = true;
                return;
            }

            NameLabel.Text = profile.FullName;
            PatientCodeLabel.Text = profile.PatientCode;
            _motherName = profile.FullName;
            _motherPhone = profile.PhoneNumber;
            _motherDob = profile.DateOfBirth;
            _motherVillage = profile.VillageName;

            var openPregnancy = profile.Pregnancies.FirstOrDefault(p => !p.IsClosed);
            if (openPregnancy is not null)
            {
                _openPregnancyId = openPregnancy.Id;
                RecordVisitButton.IsVisible = true;
                RegisterChildButton.IsVisible = true;
                QuickActionsRow.IsVisible = true;

                ShowPregnancyHero(openPregnancy);

                var latestVisit = openPregnancy.Visits.OrderByDescending(v => v.VisitDate).FirstOrDefault();
                if (latestVisit is not null)
                    ShowHealthOverview(latestVisit, openPregnancy.RiskLevel);
            } else

                if (openPregnancy is not null)
                {
                    _openPregnancyId = openPregnancy.Id;
                    RecordVisitButton.IsVisible = true;
                    RegisterChildButton.IsVisible = true;
                    QuickActionsRow.IsVisible = true;

                    ShowPregnancyHero(openPregnancy);

                    var latestVisit = openPregnancy.Visits.OrderByDescending(v => v.VisitDate).FirstOrDefault();
                    if (latestVisit is not null)
                        ShowHealthOverview(latestVisit, openPregnancy.RiskLevel);
                }
                else if (profile.Pregnancies.Count > 0)
                {
                    // She's delivered before but has no active pregnancy right now.
                    StartPregnancyButton.IsVisible = true;
                }

            if (profile.Pregnancies.Count == 0)
            {
                PregnanciesContainer.Children.Add(new Label
                {
                    Text = "No pregnancy records yet.",
                    FontSize = 12,
                    TextColor = (Color)Application.Current!.Resources["TextMuted"]
                });
            }
            else
            {
                foreach (var pregnancy in profile.Pregnancies)
                    PregnanciesContainer.Children.Add(BuildPregnancyCard(pregnancy));
            }

            if (profile.Children.Count == 0)
            {
                ChildrenContainer.Children.Add(new Label
                {
                    Text = "No children registered yet.",
                    FontSize = 12,
                    TextColor = (Color)Application.Current!.Resources["TextMuted"]
                });
            }
            else
            {
                foreach (var child in profile.Children)
                    ChildrenContainer.Children.Add(BuildChildCard(child));
            }
        }
        catch (Exception ex)
        {
            NoDataLabel.Text = $"Could not load profile: {ex.Message}";
            NoDataLabel.IsVisible = true;
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            ContentScrollView.IsVisible = true;
        }
    }

    private void ShowPregnancyHero(PregnancySummary pregnancy)
    {
        var latestVisit = pregnancy.Visits.OrderByDescending(v => v.VisitDate).FirstOrDefault();
        var weeks = latestVisit?.GestationalAgeWeeks
            ?? (DateOnly.FromDateTime(DateTime.Today).DayNumber - pregnancy.LastMenstrualPeriod.DayNumber) / 7;

        WeeksLabel.Text = $"{weeks}";
        var trimester = weeks < 13 ? "First Trimester" : weeks < 27 ? "Second Trimester" : "Third Trimester";
        TrimesterLabel.Text = trimester;

        var primary = (Color)Application.Current!.Resources["Primary"];
        var light = (Color)Application.Current!.Resources["PrimaryLight"];

        Dot1.BackgroundColor = primary;
        Dot2.BackgroundColor = weeks >= 13 ? primary : light;
        Dot3.BackgroundColor = weeks >= 27 ? primary : light;
        Dot4.BackgroundColor = light;

        PregnancyHeroCard.IsVisible = true;

        EddDateLabel.Text = pregnancy.ExpectedDeliveryDate.ToString("d MMMM yyyy");
        var daysToGo = pregnancy.ExpectedDeliveryDate.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
        DaysToGoLabel.Text = daysToGo > 0 ? $"{daysToGo} days to go" : "Due date has passed";
        EddCard.IsVisible = true;
    }

    private void ShowHealthOverview(AncVisitSummary visit, string riskLevel)
    {
        BpLabel.Text = visit.BloodPressure ?? "—";
        WeightLabel.Text = visit.WeightKg is { } w ? $"{w} kg" : "—";
        HaemoglobinLabel.Text = visit.HaemoglobinLevel is { } h ? $"{h} g/dL" : "—";
        RiskStatusLabel.Text = riskLevel;
        HealthOverviewSection.IsVisible = true;
    }

    private async void OnScrollToHistoryClicked(object? sender, EventArgs e)
    {
        await ContentScrollView.ScrollToAsync(HistoryAnchorLabel, ScrollToPosition.Start, true);
    }

    private void OnSendMessageClicked(object? sender, EventArgs e)
    {
        MessageSheetTitleLabel.Text = $"Message {_motherName}";
        MessageEditor.Text = string.Empty;
        MessageStatusLabel.Text = string.Empty;

        MessageSheet.IsVisible = true;
        MessageBackdrop.IsVisible = true;
    }

    private void OnMessageBackdropTapped(object? sender, EventArgs e)
    {
        MessageSheet.IsVisible = false;
        MessageBackdrop.IsVisible = false;
    }

    private async void OnSendInlineMessageClicked(object? sender, EventArgs e)
    {
        var message = MessageEditor.Text?.Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            MessageStatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
            MessageStatusLabel.Text = "Please enter a message.";
            return;
        }

        SendMessageButton.IsEnabled = false;
        SendMessageButton.Text = "Sending...";

        var (success, sentTo, error) = await _apiClient.SendToMotherAsync(_motherId, message);

        SendMessageButton.IsEnabled = true;
        SendMessageButton.Text = "Send";

        MessageSheet.IsVisible = false;
        MessageBackdrop.IsVisible = false;

        if (!success)
        {
            await AppAlert.Error("Message Not Sent", error ?? "Could not send message.");
            return;
        }

        await AppAlert.Success("Message Sent", $"Your message was delivered to {_motherName}.");
    }

    private async void OnRegisterChildClicked(object sender, EventArgs e)
    {
        if (_openPregnancyId is not { } pregnancyId) return;

        var page = new RegisterChildPage(_apiClient, pregnancyId, _motherName);
        await Navigation.PushAsync(page);
    }

    private async void OnRecordVisitClicked(object sender, EventArgs e)
    {
        if (_openPregnancyId is not { } pregnancyId) return;

        var page = new RecordAncVisitPage(_apiClient, pregnancyId, _motherName);
        await Navigation.PushAsync(page);
    }

    private Frame BuildPregnancyCard(PregnancySummary pregnancy)
    {
        var riskColor = pregnancy.RiskLevel switch
        {
            "High" => Color.FromArgb("#DC2626"),
            "Moderate" => Color.FromArgb("#F2994A"),
            _ => Color.FromArgb("#1B7A6E")
        };

        var stack = new VerticalStackLayout { Spacing = 6 };

        stack.Children.Add(new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection { new(GridLength.Star), new(GridLength.Auto) },
            Children =
            {
                new Label
                {
                    Text = pregnancy.IsClosed ? "Delivered" : $"Due {pregnancy.ExpectedDeliveryDate:d MMM yyyy}",
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 14,
                    TextColor = (Color)Application.Current!.Resources["TextDark"]
                }.Column(0),
                new Frame
                {
                    Padding = new Thickness(8, 3), CornerRadius = 10, HasShadow = false,
                    BorderColor = Colors.Transparent, BackgroundColor = riskColor,
                    Content = new Label { Text = pregnancy.RiskLevel, FontSize = 10, TextColor = Colors.White, FontAttributes = FontAttributes.Bold }
                }.Column(1)
            }
        });

        stack.Children.Add(new Label
        {
            Text = $"LMP: {pregnancy.LastMenstrualPeriod:d MMM yyyy}  •  {pregnancy.Visits.Count} visit(s) recorded",
            FontSize = 11,
            TextColor = (Color)Application.Current!.Resources["TextMuted"]
        });

        if (pregnancy.IsClosed && !string.IsNullOrWhiteSpace(pregnancy.DeliveryMode))
        {
            var outcomeText = $"Delivery: {pregnancy.DeliveryMode}";
            if (!string.IsNullOrWhiteSpace(pregnancy.PlaceOfDelivery))
                outcomeText += $" at {pregnancy.PlaceOfDelivery}";
            if (!string.IsNullOrWhiteSpace(pregnancy.DeliveryComplications))
                outcomeText += $" — {pregnancy.DeliveryComplications}";

            stack.Children.Add(new Label
            {
                Text = outcomeText,
                FontSize = 11,
                TextColor = (Color)Application.Current!.Resources["TextDark"]
            });
        }

        foreach (var visit in pregnancy.Visits.Take(3))
        {
            stack.Children.Add(new Label
            {
                Text = $"  {visit.VisitDate:d MMM}: {visit.GestationalAgeWeeks}wks, {visit.RiskLevelAtVisit} risk" +
                       (visit.BloodPressure is not null ? $", BP {visit.BloodPressure}" : ""),
                FontSize = 11,
                TextColor = (Color)Application.Current!.Resources["TextDark"]
            });
        }

        return new Frame
        {
            Padding = 14,
            CornerRadius = 16,
            HasShadow = true,
            BackgroundColor = (Color)Application.Current!.Resources["CardBackground"],
            BorderColor = Colors.Transparent,
            Content = stack
        };
    }

    private Frame BuildChildCard(ChildSummary child)
    {
        var stack = new VerticalStackLayout { Spacing = 4 };

        stack.Children.Add(new Label
        {
            Text = $"{child.FullName} ({child.Gender})",
            FontAttributes = FontAttributes.Bold,
            FontSize = 14,
            TextColor = (Color)Application.Current!.Resources["TextDark"]
        });

        stack.Children.Add(new Label
        {
            Text = $"Born {child.DateOfBirth:d MMM yyyy}",
            FontSize = 11,
            TextColor = (Color)Application.Current!.Resources["TextMuted"]
        });

        stack.Children.Add(new Label
        {
            Text = $"Immunizations: {child.DosesGiven} of {child.DosesTotal} given",
            FontSize = 11,
            TextColor = (Color)Application.Current!.Resources["Primary"]
        });

        var frame = new Frame
        {
            Padding = 14,
            CornerRadius = 16,
            HasShadow = true,
            BackgroundColor = (Color)Application.Current!.Resources["CardBackground"],
            BorderColor = Colors.Transparent,
            Content = stack
        };

        var tap = new TapGestureRecognizer();
        tap.Tapped += async (s, e) =>
        {
            var page = new ChildImmunizationPage(_apiClient, child.Id);
            await Navigation.PushAsync(page);
        };
        frame.GestureRecognizers.Add(tap);

        return frame;
    }

    private async void OnEditMotherClicked(object? sender, EventArgs e)
    {
        var page = new EditMotherPage(_apiClient, _motherId, _motherName, _motherPhone, _motherDob, _motherVillage);
        await Navigation.PushAsync(page);
    }

    private async void OnStartPregnancyClicked(object? sender, EventArgs e)
    {
        var result = await DisplayPromptAsync("Start New Pregnancy",
            "Enter the Last Menstrual Period date (yyyy-mm-dd):", initialValue: DateTime.Today.ToString("yyyy-MM-dd"));

        if (string.IsNullOrWhiteSpace(result)) return;

        if (!DateOnly.TryParse(result, out var lmp))
        {
            await AppAlert.Error("Invalid Date", "Please enter the date as yyyy-mm-dd.");
            return;
        }

        var (success, pregnancyId, error) = await _apiClient.StartNewPregnancyAsync(_motherId, lmp);

        if (!success)
        {
            await AppAlert.Error("Could Not Start Pregnancy", error ?? "Something went wrong.");
            return;
        }

        await AppAlert.Success("Pregnancy Started", "The new pregnancy has been recorded.");

        // Reload the whole page so the new open pregnancy shows correctly.
        var page = new MotherProfilePage(_apiClient, _motherId);
        await Navigation.PushAsync(page);
        Navigation.RemovePage(this);
    }
}