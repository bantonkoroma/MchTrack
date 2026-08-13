using Microsoft.Extensions.DependencyInjection;
using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class HomePage : ContentPage
{
    private readonly ApiClient _apiClient;

    public HomePage(string fullNameOrEmail, IEnumerable<string> roles)
    {
        InitializeComponent();

        var roleList = roles.ToList();
        GreetingLabel.Text = $"{GetTimeBasedGreeting()},";
        WelcomeLabel.Text = fullNameOrEmail;
        AvatarInitialLabel.Text = fullNameOrEmail.Length > 0 ? fullNameOrEmail[0].ToString().ToUpper() : "?";

        MenuEmailLabel.Text = fullNameOrEmail;
        MenuRoleLabel.Text = roleList.Count > 0 ? FormatRoleName(roleList[0]) : "User";

        _apiClient = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<ApiClient>();

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        try
        {
            var summary = await _apiClient.GetDashboardSummaryAsync();
            if (summary is not null)
            {
                TotalMothersLabel.Text = summary.TotalMothers.ToString();
                TotalChildrenLabel.Text = summary.TotalChildren.ToString();
                AppointmentsTodayLabel.Text = summary.AppointmentsToday.ToString();
                NeedsAttentionLabel.Text = (summary.HighRiskPregnancies + summary.TotalDefaulters).ToString();

                HighRiskSubLabel.Text = summary.HighRiskPregnancies > 0
                    ? $"{summary.HighRiskPregnancies} pregnancy(ies) to review"
                    : "None right now";
                DefaultersSubLabel.Text = summary.TotalDefaulters > 0
                    ? $"{summary.TotalDefaulters} patient(s) need follow-up"
                    : "None right now";

                StatsGrid.IsVisible = true;
                await LoadTodayScheduleAsync();

            }
        }
        catch
        {
            // Quick actions remain usable even if the summary fails to load.
        }
        finally
        {
            StatsLoadingIndicator.IsRunning = false;
            StatsLoadingIndicator.IsVisible = false;
        }
    }

    private static string GetTimeBasedGreeting()
    {
        var hour = DateTime.Now.Hour;
        return hour switch
        {
            < 12 => "Good morning",
            < 17 => "Good afternoon",
            _ => "Good evening"
        };
    }

    private static string FormatRoleName(string role)
    {
        var result = new System.Text.StringBuilder();
        foreach (var c in role)
        {
            if (char.IsUpper(c) && result.Length > 0)
                result.Append(' ');
            result.Append(c);
        }
        return result.ToString();
    }

    private void OnProfileIconTapped(object sender, EventArgs e)
    {
        var opening = !ProfileMenu.IsVisible;
        ProfileMenu.IsVisible = opening;
        MenuBackdrop.IsVisible = opening;
    }

    private void OnBackdropTapped(object sender, EventArgs e)
    {
        ProfileMenu.IsVisible = false;
        MenuBackdrop.IsVisible = false;
    }

    private async void OnHighRiskTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<SearchPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnDefaultersTapped(object sender, EventArgs e)
    {
        try
        {
            var page = Application.Current!.Handler!.MauiContext!.Services
                .GetRequiredService<DefaultersPage>();
            await Navigation.PushAsync(page);
        }
        catch (Exception ex)
        {
            await AppAlert.Error("Coming Soon", "This module isn't built yet.");
        }
    }

    private async void OnRegisterMotherTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<RegisterMotherPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnSearchTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<SearchPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnComingSoonTapped(object sender, EventArgs e)
    {
        await AppAlert.Error("Coming Soon", "This module isn't built yet.");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        SecureStorage.Remove("auth_token");
        SecureStorage.Remove("user_roles");
        SecureStorage.Remove("user_email");

        Application.Current!.Windows[0].Page = new MainPage(_apiClient);
    }

    private async void OnNotificationsTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<NotificationsPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnReportsTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<ReportsPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnAuditLogTapped(object sender, EventArgs e)
    {
        ProfileMenu.IsVisible = false;
        MenuBackdrop.IsVisible = false;

        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<AuditLogPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnGrowthQuickActionTapped(object sender, EventArgs e)
    {
        await AppAlert.Error("Find a Child", "Search for the mother, then open the child's card to record a growth measurement.");

        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<SearchPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnImmunizationsDueTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<ImmunizationsDuePage>();
        await Navigation.PushAsync(page);
    }

    private async void OnSendMessageTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<SendMessagePage>();
        await Navigation.PushAsync(page);
    }

    private async void OnManageUsersTapped(object sender, EventArgs e)
    {
        ProfileMenu.IsVisible = false;
        MenuBackdrop.IsVisible = false;

        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<ManageUsersPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnAppointmentsTapped(object sender, EventArgs e)
    {
        var page = Application.Current!.Handler!.MauiContext!.Services
            .GetRequiredService<AppointmentsPage>();
        await Navigation.PushAsync(page);
    }

    private async Task LoadTodayScheduleAsync()
    {
        try
        {
            var schedule = await _apiClient.GetTodayScheduleAsync();

            ScheduleTimeColumn.Children.Clear();
            ScheduleListContainer.Children.Clear();

            if (schedule.Count == 0)
            {
                ScheduleListContainer.Children.Add(new Label
                {
                    Text = "No appointments scheduled for today.",
                    FontSize = 12,
                    TextColor = (Color)Application.Current!.Resources["TextMuted"]
                });
                return;
            }

            // No stored time-of-day yet, so show a simple sequential placeholder time per slot.
            var placeholderTimes = new[] { "09:00\nAM", "11:30\nAM", "02:00\nPM", "04:00\nPM", "05:30\nPM" };

            for (int i = 0; i < schedule.Count; i++)
            {
                var appt = schedule[i];

                var timeText = appt.ScheduledTime.HasValue
                    ? appt.ScheduledTime.Value.ToString("h:mm\ntt")
                    : "Time\nTBD";

                ScheduleTimeColumn.Children.Add(new Label
                {
                    Text = timeText,
                    FontSize = 10,
                    TextColor = (Color)Application.Current!.Resources["TextMuted"],
                    HorizontalTextAlignment = TextAlignment.Center
                });

                var frame = new Frame
                {
                    Style = (Style)Application.Current!.Resources["ScheduleRow"]
                };

                var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12 };

                var avatar = new Frame
                {
                    Padding = 0,
                    CornerRadius = 20,
                    WidthRequest = 40,
                    HeightRequest = 40,
                    BackgroundColor = (Color)Application.Current!.Resources["PrimaryLight"],
                    HasShadow = false,
                    BorderColor = Colors.Transparent,
                    VerticalOptions = LayoutOptions.Center,
                    Content = new Label
                    {
                        Text = appt.MotherName.Length > 0 ? appt.MotherName[0].ToString().ToUpper() : "?",
                        FontSize = 15,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = (Color)Application.Current!.Resources["Primary"],
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    }
                };
                row.Children.Add(avatar);
                Grid.SetColumn(avatar, 0);

                var textStack = new VerticalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center };
                textStack.Children.Add(new Label { Text = appt.MotherName, FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = (Color)Application.Current!.Resources["TextDark"] });
                textStack.Children.Add(new Label { Text = "Antenatal Visit", FontSize = 11, TextColor = (Color)Application.Current!.Resources["TextMuted"] });
                row.Children.Add(textStack);
                Grid.SetColumn(textStack, 1);

                var chevron = new Label { Text = "\u203A", FontSize = 20, TextColor = (Color)Application.Current!.Resources["TextMuted"], VerticalOptions = LayoutOptions.Center };
                row.Children.Add(chevron);
                Grid.SetColumn(chevron, 2);

                frame.Content = row;

                var tap = new TapGestureRecognizer();
                var motherId = appt.MotherId;
                tap.Tapped += async (s, e) =>
                {
                    var page = new MotherProfilePage(_apiClient, motherId);
                    await Navigation.PushAsync(page);
                };
                frame.GestureRecognizers.Add(tap);

                ScheduleListContainer.Children.Add(frame);
            }
        }
        catch
        {
            // Non-critical — dashboard remains usable even if today's schedule fails to load.
        }
    }
}