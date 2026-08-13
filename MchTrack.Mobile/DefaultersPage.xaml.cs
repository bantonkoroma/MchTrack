using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class DefaultersPage : ContentPage
{
    private readonly ApiClient _apiClient;

    public DefaultersPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        await LoadDefaultersAsync();
    }

    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadDefaultersAsync();
        RefreshViewControl.IsRefreshing = false;
    }

    private async Task LoadDefaultersAsync()
    {
        LoadingIndicator.IsRunning = true;
        EmptyStateLabel.Text = "";

        try
        {
            var defaulters = await _apiClient.GetDefaultersAsync();
            DefaultersCollectionView.ItemsSource = defaulters;

            SummaryLabel.Text = defaulters.Count == 0
                ? ""
                : $"{defaulters.Count} patient(s) with missed appointments";

            EmptyStateLabel.Text = defaulters.Count == 0
                ? "No defaulters right now — everyone is up to date."
                : "";
        }
        catch (Exception ex)
        {
            EmptyStateLabel.Text = $"Could not load defaulters: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }
}