using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class NotificationsPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private List<NotificationDisplay> _notifications = new();

    public NotificationsPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        await LoadNotificationsAsync();
    }

    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadNotificationsAsync();
        RefreshViewControl.IsRefreshing = false;
    }

    private async Task LoadNotificationsAsync()
    {
        LoadingIndicator.IsRunning = true;
        EmptyIconLabel.IsVisible = false;
        EmptyStateLabel.Text = "";

        try
        {
            var notifications = await _apiClient.GetNotificationsAsync();
            _notifications = notifications.Select(n => new NotificationDisplay
            {
                Id = n.Id,
                Type = n.Type,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();

            NotificationsCollectionView.ItemsSource = _notifications;

            var unreadCount = _notifications.Count(n => !n.IsRead);
            SummaryLabel.Text = _notifications.Count == 0
                ? ""
                : unreadCount > 0
                    ? $"{unreadCount} unread"
                    : "All caught up";
            MarkAllReadLabel.IsVisible = unreadCount > 0;

            if (_notifications.Count == 0)
            {
                EmptyIconLabel.IsVisible = true;
                EmptyStateLabel.Text = "No notifications yet.";
            }
        }
        catch (Exception ex)
        {
            EmptyIconLabel.IsVisible = true;
            EmptyStateLabel.Text = $"Could not load notifications: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnNotificationTapped(object? sender, EventArgs e)
    {
        if (sender is not Frame frame || frame.BindingContext is not NotificationDisplay notification)
            return;

        if (notification.IsRead) return;

        try
        {
            await _apiClient.MarkNotificationReadAsync(notification.Id);
            await LoadNotificationsAsync();
        }
        catch
        {
            // Non-critical — the notification just stays marked unread visually.
        }
    }

    private async void OnSwipeMarkReadInvoked(object? sender, EventArgs e)
    {
        if (sender is not SwipeItem swipeItem || swipeItem.BindingContext is not NotificationDisplay notification)
            return;

        if (notification.IsRead) return;

        try
        {
            await _apiClient.MarkNotificationReadAsync(notification.Id);
            await LoadNotificationsAsync();
        }
        catch
        {
            await AppAlert.Error("Error", "Could not mark notification as read.");
        }
    }

    private async void OnMarkAllReadTapped(object? sender, EventArgs e)
    {
        var unread = _notifications.Where(n => !n.IsRead).ToList();
        if (unread.Count == 0) return;

        foreach (var n in unread)
        {
            try { await _apiClient.MarkNotificationReadAsync(n.Id); }
            catch { /* continue marking the rest even if one fails */ }
        }

        await LoadNotificationsAsync();
    }
}