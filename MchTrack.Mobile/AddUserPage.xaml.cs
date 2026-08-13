using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class AddUserPage : ContentPage
{
    private readonly ApiClient _apiClient;

    private List<string> _roles = new();
    private List<Province> _provinces = new();
    private List<District> _districts = new();
    private List<Chiefdom> _chiefdoms = new();
    private List<VillageWithChiefdom> _villages = new();

    private string? _selectedRole;
    private Province? _selectedProvince;
    private District? _selectedDistrict;
    private Chiefdom? _selectedChiefdom;
    private VillageWithChiefdom? _selectedVillage;

    public AddUserPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;

        try { _provinces = await _apiClient.GetProvincesAsync(); }
        catch { /* province field stays empty until tapped, will retry loading roles fresh */ }
    }

    private async void OnRoleFieldTapped(object? sender, EventArgs e)
    {
        if (_roles.Count == 0)
        {
            try { _roles = await _apiClient.GetRolesAsync(); }
            catch { await AppAlert.Error("Error", "Could not load roles."); return; }
        }

        var picked = await AppPicker.ShowAsync("Select Role", _roles, r => r, _selectedRole);
        if (picked is null) return;

        _selectedRole = picked;
        RoleDisplayLabel.Text = picked;
        RoleDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnProvinceFieldTapped(object? sender, EventArgs e)
    {
        if (_provinces.Count == 0)
        {
            try { _provinces = await _apiClient.GetProvincesAsync(); }
            catch { await AppAlert.Error("Error", "Could not load provinces."); return; }
        }

        var picked = await AppPicker.ShowAsync("Select Province", _provinces, p => p.Name, _selectedProvince);
        if (picked is null) return;

        _selectedProvince = picked;
        ProvinceDisplayLabel.Text = picked.Name;
        ProvinceDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];

        // Reset everything downstream of Province.
        _selectedDistrict = null;
        _districts.Clear();
        DistrictDisplayLabel.Text = "Select district";
        DistrictDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];

        _selectedChiefdom = null;
        _chiefdoms.Clear();
        ChiefdomDisplayLabel.Text = "Select chiefdom";
        ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];

        _selectedVillage = null;
        _villages.Clear();
        VillageDisplayLabel.Text = "Select village";
        VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
    }

    private async void OnDistrictFieldTapped(object? sender, EventArgs e)
    {
        if (_selectedProvince is not { } province)
        {
            await AppAlert.Error("Select Province First", "Please choose a province before selecting a district.");
            return;
        }

        try { _districts = await _apiClient.GetDistrictsAsync(province.Id); }
        catch { await AppAlert.Error("Error", "Could not load districts."); return; }

        var picked = await AppPicker.ShowAsync("Select District", _districts, d => d.Name, _selectedDistrict);
        if (picked is null) return;

        _selectedDistrict = picked;
        DistrictDisplayLabel.Text = picked.Name;
        DistrictDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];

        _selectedChiefdom = null;
        _chiefdoms.Clear();
        ChiefdomDisplayLabel.Text = "Select chiefdom";
        ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];

        _selectedVillage = null;
        _villages.Clear();
        VillageDisplayLabel.Text = "Select village";
        VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
    }

    private async void OnChiefdomFieldTapped(object? sender, EventArgs e)
    {
        if (_selectedDistrict is not { } district)
        {
            await AppAlert.Error("Select District First", "Please choose a district before selecting a chiefdom.");
            return;
        }

        try { _chiefdoms = await _apiClient.GetChiefdomsAsync(district.Id); }
        catch { await AppAlert.Error("Error", "Could not load chiefdoms."); return; }

        var picked = await AppPicker.ShowAsync("Select Chiefdom", _chiefdoms, c => c.Name, _selectedChiefdom, searchable: true);
        if (picked is null) return;

        _selectedChiefdom = picked;
        ChiefdomDisplayLabel.Text = picked.Name;
        ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];

        _selectedVillage = null;
        _villages.Clear();
        VillageDisplayLabel.Text = "Select village";
        VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
    }

    private async void OnVillageFieldTapped(object? sender, EventArgs e)
    {
        if (_selectedChiefdom is not { } chiefdom)
        {
            await AppAlert.Error("Select Chiefdom First", "Please choose a chiefdom before selecting a village.");
            return;
        }

        try { _villages = await _apiClient.GetVillagesByChiefdomAsync(chiefdom.Id); }
        catch { await AppAlert.Error("Error", "Could not load villages."); return; }

        var picked = await AppPicker.ShowAsync("Select Village", _villages, v => v.Name, _selectedVillage, searchable: true);
        if (picked is null) return;

        _selectedVillage = picked;
        VillageDisplayLabel.Text = picked.Name;
        VillageDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(FullNameEntry.Text) || string.IsNullOrWhiteSpace(EmailEntry.Text)
            || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            ShowError("Please fill in name, email, and password.");
            return;
        }

        if (_selectedRole is not { } role)
        {
            ShowError("Please select a role.");
            return;
        }

        int? villageId = _selectedVillage?.Id;

        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Creating...";

        var (success, error) = await _apiClient.CreateUserAsync(
            EmailEntry.Text.Trim(), FullNameEntry.Text.Trim(), PasswordEntry.Text, role, villageId);

        SubmitButton.IsEnabled = true;
        SubmitButton.Text = "Create User";

        if (!success)
        {
            ShowError($"Could not create user: {error}");
            return;
        }

        await AppAlert.Success("User Created", $"{FullNameEntry.Text} has been added.");
        await Navigation.PopAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}