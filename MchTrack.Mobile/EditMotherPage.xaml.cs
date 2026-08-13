using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class EditMotherPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly int _motherId;
    private readonly string _currentVillageName;
    private List<Village> _villages = new();
    private Village? _selectedVillage;

    public EditMotherPage(ApiClient apiClient, int motherId, string currentName, string currentPhone,
        DateOnly? currentDob, string currentVillageName)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _motherId = motherId;
        _currentVillageName = currentVillageName;

        FullNameEntry.Text = currentName;
        PhoneEntry.Text = currentPhone;
        DobPicker.Date = currentDob?.ToDateTime(TimeOnly.MinValue) ?? new DateTime(1995, 1, 1);

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;

        try
        {
            _villages = await _apiClient.GetVillagesAsync();

            var match = _villages.FirstOrDefault(v => v.Name == _currentVillageName);
            if (match is not null)
            {
                _selectedVillage = match;
                VillageDisplayLabel.Text = match.Name;
                VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
            }
        }
        catch (Exception ex)
        {
            ShowError($"Could not load villages: {ex.Message}");
        }
    }

    private async void OnVillageFieldTapped(object? sender, EventArgs e)
    {
        if (_villages.Count == 0)
        {
            try { _villages = await _apiClient.GetVillagesAsync(); }
            catch (Exception ex) { ShowError($"Could not load villages: {ex.Message}"); return; }
        }

        var picked = await AppPicker.ShowAsync("Select Village", _villages, v => v.Name, _selectedVillage, searchable: true);
        if (picked is null) return;

        _selectedVillage = picked;
        VillageDisplayLabel.Text = picked.Name;
        VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(FullNameEntry.Text))
        {
            ShowError("Full name is required.");
            return;
        }

        if (_selectedVillage is not { } village)
        {
            ShowError("Please select a village.");
            return;
        }

        SaveButton.IsEnabled = false;
        SaveButton.Text = "Saving...";

        var dob = DateOnly.FromDateTime(DobPicker.Date ?? DateTime.Today);

        var (success, error) = await _apiClient.UpdateMotherAsync(
            _motherId, FullNameEntry.Text.Trim(), PhoneEntry.Text?.Trim() ?? "", dob, village.Id);

        SaveButton.IsEnabled = true;
        SaveButton.Text = "Save Changes";

        if (!success)
        {
            ShowError(error ?? "Could not save changes.");
            return;
        }

        await AppAlert.Success("Mother Updated", "Changes saved successfully.");
        await Navigation.PopAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}