using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public class AuditLogEntryDisplay
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public List<string> ChangedFields { get; set; } = new();
    public bool HasChanges => ChangedFields.Count > 0;
}

public partial class AuditLogPage : ContentPage
{
    private readonly ApiClient _apiClient;

    public AuditLogPage(ApiClient apiClient)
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
            var (success, entries, error) = await _apiClient.GetAuditLogAsync();

            if (!success)
            {
                EmptyStateLabel.Text = error == "403"
                    ? "Only System Administrators can view the audit log."
                    : $"Could not load audit log: {error}";
                return;
            }

            var display = entries.Select(e => new AuditLogEntryDisplay
            {
                Id = e.Id,
                UserName = e.UserName,
                TableName = e.TableName,
                RecordId = e.RecordId,
                Action = e.Action,
                Timestamp = e.Timestamp,
                ChangedFields = e.ChangedFields
            }).ToList();

            LogCollectionView.ItemsSource = display;
            EmptyStateLabel.Text = display.Count == 0 ? "No activity recorded yet." : "";
        }
        catch (Exception ex)
        {
            EmptyStateLabel.Text = $"Could not load audit log: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }
}