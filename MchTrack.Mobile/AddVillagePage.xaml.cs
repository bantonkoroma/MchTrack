using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class AddVillagePage : ContentPage
{
    private readonly ApiClient _apiClient;

    private List<Province> _provinces = new();
    private List<District> _districts = new();
    private List<Chiefdom> _chiefdoms = new();

    private Province? _selectedProvince;
    private District? _selectedDistrict;
    private Chiefdom? _selectedChiefdom;

    public AddVillagePage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        try { _provinces = await _apiClient.GetProvincesAsync(); }
        catch (Exception ex) { ShowError($"Could not load provinces: {ex.Message}"); }
    }

    private async void OnProvinceFieldTapped(object? sender, EventArgs e)
    {
        if (_provinces.Count == 0)
        {
            try { _provinces = await _apiClient.GetProvincesAsync(); }
            catch (Exception ex) { ShowError($"Could not load provinces: {ex.Message}"); return; }
        }

        var picked = await AppPicker.ShowAsync("Select Province", _provinces, p => p.Name, _selectedProvince);
        if (picked is null) return;

        _selectedProvince = picked;
        ProvinceDisplayLabel.Text = picked.Name;
        ProvinceDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];

        _selectedDistrict = null;
        _districts.Clear();
        DistrictDisplayLabel.Text = "Select district";
        DistrictDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];

        _selectedChiefdom = null;
        _chiefdoms.Clear();
        ChiefdomDisplayLabel.Text = "Select chiefdom";
        ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
    }

    private async void OnDistrictFieldTapped(object? sender, EventArgs e)
    {
        if (_selectedProvince is not { } province)
        {
            await AppAlert.Error("Select Province First", "Please choose a province before selecting a district.");
            return;
        }

        try { _districts = await _apiClient.GetDistrictsAsync(province.Id); }
        catch (Exception ex) { ShowError($"Could not load districts: {ex.Message}"); return; }

        var picked = await AppPicker.ShowAsync("Select District", _districts, d => d.Name, _selectedDistrict);
        if (picked is null) return;

        _selectedDistrict = picked;
        DistrictDisplayLabel.Text = picked.Name;
        DistrictDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];

        _selectedChiefdom = null;
        _chiefdoms.Clear();
        ChiefdomDisplayLabel.Text = "Select chiefdom";
        ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
    }

    private async void OnChiefdomFieldTapped(object? sender, EventArgs e)
    {
        if (_selectedDistrict is not { } district)
        {
            await AppAlert.Error("Select District First", "Please choose a district before selecting a chiefdom.");
            return;
        }

        try { _chiefdoms = await _apiClient.GetChiefdomsAsync(district.Id); }
        catch (Exception ex) { ShowError($"Could not load chiefdoms: {ex.Message}"); return; }

        var picked = await AppPicker.ShowAsync("Select Chiefdom", _chiefdoms, c => c.Name, _selectedChiefdom, searchable: true);
        if (picked is null) return;

        _selectedChiefdom = picked;
        ChiefdomDisplayLabel.Text = picked.Name;
        ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnAddChiefdomClicked(object? sender, EventArgs e)
    {
        if (_selectedDistrict is not { } district)
        {
            ShowError("Please select a district first.");
            return;
        }

        var name = await DisplayPromptAsync("New Chiefdom", "Enter the chiefdom name:");
        if (string.IsNullOrWhiteSpace(name)) return;

        var (success, error) = await _apiClient.CreateChiefdomAsync(name.Trim(), district.Id);
        if (!success)
        {
            ShowError(error ?? "Could not create chiefdom.");
            return;
        }

        _chiefdoms = await _apiClient.GetChiefdomsAsync(district.Id);
        var created = _chiefdoms.FirstOrDefault(c => c.Name == name.Trim());
        if (created is not null)
        {
            _selectedChiefdom = created;
            ChiefdomDisplayLabel.Text = created.Name;
            ChiefdomDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (_selectedChiefdom is not { } chiefdom)
        {
            ShowError("Please select a chiefdom.");
            return;
        }

        if (string.IsNullOrWhiteSpace(VillageNameEntry.Text))
        {
            ShowError("Please enter a village name.");
            return;
        }

        SaveButton.IsEnabled = false;
        SaveButton.Text = "Adding...";

        var (success, error) = await _apiClient.CreateVillageAsync(VillageNameEntry.Text.Trim(), chiefdom.Id);

        SaveButton.IsEnabled = true;
        SaveButton.Text = "Add Village";

        if (!success)
        {
            ShowError(error ?? "Could not add village.");
            return;
        }

        await AppAlert.Success("Village Added", $"{VillageNameEntry.Text.Trim()} has been added.");
        await Navigation.PopAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}