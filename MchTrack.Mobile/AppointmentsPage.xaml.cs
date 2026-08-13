using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class AppointmentsPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private DateOnly _selectedDate = DateOnly.FromDateTime(DateTime.Today);
    private readonly List<Frame> _dayFrames = new();

    public AppointmentsPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        BuildWeekStrip();
        await LoadAppointmentsAsync();
    }

    private void BuildWeekStrip()
    {
        WeekStripContainer.Children.Clear();
        _dayFrames.Clear();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek); // Sunday start

        MonthLabel.Text = today.ToString("MMMM yyyy");

        for (int i = 0; i < 7; i++)
        {
            var day = startOfWeek.AddDays(i);
            var isSelected = day == _selectedDate;

            var stack = new VerticalStackLayout { Spacing = 4, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
            stack.Children.Add(new Label
            {
                Text = day.ToString("ddd").ToUpper(),
                FontSize = 9,
                TextColor = isSelected ? Colors.White : (Color)Application.Current!.Resources["TextMuted"],
                HorizontalOptions = LayoutOptions.Center
            });
            stack.Children.Add(new Label
            {
                Text = day.Day.ToString(),
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = isSelected ? Colors.White : (Color)Application.Current!.Resources["TextDark"],
                HorizontalOptions = LayoutOptions.Center
            });

            var frame = new Frame
            {
                Style = (Style)Application.Current!.Resources[isSelected ? "DayPillActive" : "DayPillInactive"],
                Content = stack
            };

            var capturedDay = day;
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (s, e) =>
            {
                _selectedDate = capturedDay;
                BuildWeekStrip();
                await LoadAppointmentsAsync();
            };
            frame.GestureRecognizers.Add(tap);

            _dayFrames.Add(frame);
            WeekStripContainer.Children.Add(frame);
        }
    }

    private async Task LoadAppointmentsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        SelectedDateLabel.Text = _selectedDate == today
            ? $"Today, {_selectedDate:d MMMM}"
            : _selectedDate.ToString("dddd, d MMMM");

        LoadingIndicator.IsRunning = true;
        EmptyStateLabel.Text = "";

        try
        {
            var appointments = await _apiClient.GetAppointmentsByDateAsync(_selectedDate);
            var display = appointments.Select(a => new
            {
                a.Id,
                a.MotherId,
                a.MotherName,
                DisplayTime = a.ScheduledTime.HasValue ? a.ScheduledTime.Value.ToString("h:mm tt") : "Time TBD"
            }).ToList();

            AppointmentsCollectionView.ItemsSource = display;
            EmptyStateLabel.Text = display.Count == 0 ? "No appointments scheduled for this day." : "";
        }
        catch (Exception ex)
        {
            EmptyStateLabel.Text = $"Could not load appointments: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnAppointmentTapped(object? sender, EventArgs e)
    {
        if (sender is not Frame frame) return;

        var motherIdProp = frame.BindingContext?.GetType().GetProperty("MotherId");
        if (motherIdProp?.GetValue(frame.BindingContext) is not int motherId) return;

        var page = new MotherProfilePage(_apiClient, motherId);
        await Navigation.PushAsync(page);
    }

    private async void OnAddAppointmentTapped(object? sender, EventArgs e)
    {
        await AppAlert.Success("Schedule Appointment", "Appointments are scheduled automatically when you record an ANC visit with a follow-up date.");
    }
}