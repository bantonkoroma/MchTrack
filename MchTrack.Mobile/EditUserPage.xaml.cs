using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class EditUserPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly ManagedUserDisplay _user;
    private List<Village> _villages = new();
    private Village? _selectedVillage;

    public EditUserPage(ApiClient apiClient, ManagedUserDisplay user)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _user = user;

        FullNameEntry.Text = user.FullName;
        EmailEntry.Text = user.Email;

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;

        try
        {
            _villages = await _apiClient.GetVillagesAsync();
        }
        catch { /* village field stays at default until tapped, will retry loading fresh */ }
    }

    private async void OnVillageFieldTapped(object? sender, EventArgs e)
    {
        if (_villages.Count == 0)
        {
            try { _villages = await _apiClient.GetVillagesAsync(); }
            catch { await AppAlert.Error("Error", "Could not load villages."); return; }
        }

        var picked = await AppPicker.ShowAsync("Select Village", _villages, v => v.Name, _selectedVillage, searchable: true);
        if (picked is null) return;

        _selectedVillage = picked;
        VillageDisplayLabel.Text = picked.Name;
        VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(FullNameEntry.Text) || string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            ShowError("Name and email are required.");
            return;
        }

        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Saving...";

        var villageId = _selectedVillage?.Id;

        var success = await _apiClient.UpdateUserInfoAsync(
            _user.Id, FullNameEntry.Text.Trim(), EmailEntry.Text.Trim(), villageId);

        SubmitButton.IsEnabled = true;
        SubmitButton.Text = "Save Changes";

        if (!success)
        {
            ShowError("Could not save changes.");
            return;
        }

        await Navigation.PopAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}