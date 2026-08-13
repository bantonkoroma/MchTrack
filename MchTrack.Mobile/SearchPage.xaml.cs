using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class SearchPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private List<MotherSearchDisplay> _allResults = new();
    private enum Filter { All, Pregnant, HighRisk }
    private Filter _filter = Filter.All;

    public SearchPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        await RunSearchAsync(null);
    }

    private async void OnSearchCompleted(object? sender, EventArgs e)
    {
        await RunSearchAsync(SearchEntry.Text?.Trim());
    }

    private async Task RunSearchAsync(string? query)
    {
        SearchLoadingIndicator.IsRunning = true;
        EmptyStateLabel.Text = string.IsNullOrWhiteSpace(query) ? "Loading mothers..." : "Searching...";

        try
        {
            var results = await _apiClient.SearchMothersAsync(query);
            _allResults = results.Select(r => new MotherSearchDisplay
            {
                Id = r.Id,
                PatientCode = r.PatientCode,
                FullName = r.FullName,
                PhoneNumber = r.PhoneNumber,
                VillageName = r.VillageName,
                OpenPregnancyId = r.OpenPregnancyId,
                RiskLevel = r.RiskLevel
            }).ToList();

            ApplyFilter();
        }
        catch (Exception ex)
        {
            EmptyStateLabel.Text = $"Could not load: {ex.Message}";
        }
        finally
        {
            SearchLoadingIndicator.IsRunning = false;
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<MotherSearchDisplay> filtered = _filter switch
        {
            Filter.Pregnant => _allResults.Where(r => r.OpenPregnancyId is not null),
            Filter.HighRisk => _allResults.Where(r => r.RiskLevel == "High"),
            _ => _allResults
        };

        var list = filtered.ToList();
        ResultsCollectionView.ItemsSource = list;
        EmptyStateLabel.Text = list.Count == 0 ? "No mothers match this filter." : "";
    }

    private void OnFilterAllTapped(object? sender, EventArgs e) => SetFilter(Filter.All);
    private void OnFilterPregnantTapped(object? sender, EventArgs e) => SetFilter(Filter.Pregnant);
    private void OnFilterHighRiskTapped(object? sender, EventArgs e) => SetFilter(Filter.HighRisk);

    private void SetFilter(Filter filter)
    {
        _filter = filter;

        FilterAllChip.Style = (Style)Application.Current!.Resources[filter == Filter.All ? "FilterChipActive" : "FilterChipInactive"];
        FilterPregnantChip.Style = (Style)Application.Current!.Resources[filter == Filter.Pregnant ? "FilterChipActive" : "FilterChipInactive"];
        FilterHighRiskChip.Style = (Style)Application.Current!.Resources[filter == Filter.HighRisk ? "FilterChipActive" : "FilterChipInactive"];

        // Re-color the label inside whichever chip is active/inactive to match.
        SetChipLabelColor(FilterAllChip, filter == Filter.All);
        SetChipLabelColor(FilterPregnantChip, filter == Filter.Pregnant);
        SetChipLabelColor(FilterHighRiskChip, filter == Filter.HighRisk);

        ApplyFilter();
    }

    private void SetChipLabelColor(Frame chip, bool active)
    {
        if (chip.Content is Label label)
        {
            label.TextColor = active ? Colors.White : (Color)Application.Current!.Resources["TextMuted"];
        }
    }

    private async void OnResultTapped(object? sender, EventArgs e)
    {
        if (sender is not Frame frame || frame.BindingContext is not MotherSearchDisplay selected)
            return;

        try
        {
            var page = new MotherProfilePage(_apiClient, selected.Id);
            await Navigation.PushAsync(page);
        }
        catch (Exception ex)
        {
            await AppAlert.Error("Navigation Error", $"{ex.GetType().Name}: {ex.Message}");
        }
    }

    private async void OnBackArrowTapped(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}