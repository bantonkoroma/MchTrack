using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class ImmunizationsDuePage : ContentPage
{
    private readonly ApiClient _apiClient;

    public ImmunizationsDuePage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        await LoadAsync();
    }

    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadAsync();
        RefreshViewControl.IsRefreshing = false;
    }

    private async Task LoadAsync()
    {
        LoadingIndicator.IsRunning = true;
        EmptyStateLabel.Text = "";

        try
        {
            var due = await _apiClient.GetImmunizationsDueThisWeekAsync();
            DueCollectionView.ItemsSource = due;

            EmptyStateLabel.Text = due.Count == 0 ? "No immunizations due this week." : "";
        }
        catch (Exception ex)
        {
            EmptyStateLabel.Text = $"Could not load: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnItemTapped(object? sender, EventArgs e)
    {
        if (sender is not Frame frame || frame.BindingContext is not DueImmunization item)
            return;

        var page = new ChildImmunizationPage(_apiClient, item.ChildId);
        await Navigation.PushAsync(page);
    }
}