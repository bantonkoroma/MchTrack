using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class RegisterChildPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly int _pregnancyId;

    private static readonly string[] GenderOptions = { "Male", "Female" };
    private static readonly string[] DeliveryModeOptions = { "Vaginal", "Cesarean", "Assisted" };
    private static readonly string[] PlaceOfDeliveryOptions = { "Health Facility", "Home", "En Route" };

    private string? _selectedGender;
    private string? _selectedDeliveryMode;
    private string? _selectedPlaceOfDelivery;

    public RegisterChildPage(ApiClient apiClient, int pregnancyId, string motherName)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _pregnancyId = pregnancyId;
        MotherContextLabel.Text = $"Registering a child for {motherName}";
        DobPicker.Date = DateTime.Today;
    }

    private async void OnGenderFieldTapped(object? sender, EventArgs e)
    {
        var picked = await AppPicker.ShowAsync("Select Gender", GenderOptions, g => g, _selectedGender);
        if (picked is null) return;

        _selectedGender = picked;
        GenderDisplayLabel.Text = picked;
        GenderDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnDeliveryModeFieldTapped(object? sender, EventArgs e)
    {
        var picked = await AppPicker.ShowAsync("Select Mode of Delivery", DeliveryModeOptions, m => m, _selectedDeliveryMode);
        if (picked is null) return;

        _selectedDeliveryMode = picked;
        DeliveryModeDisplayLabel.Text = picked;
        DeliveryModeDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnPlaceOfDeliveryFieldTapped(object? sender, EventArgs e)
    {
        var picked = await AppPicker.ShowAsync("Select Place of Delivery", PlaceOfDeliveryOptions, p => p, _selectedPlaceOfDelivery);
        if (picked is null) return;

        _selectedPlaceOfDelivery = picked;
        PlaceOfDeliveryDisplayLabel.Text = picked;
        PlaceOfDeliveryDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextDark"];
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(FullNameEntry.Text))
        {
            ShowError("Child's full name is required.");
            return;
        }

        if (_selectedGender is not { } gender)
        {
            ShowError("Please select a gender.");
            return;
        }

        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Registering...";

        var request = new RegisterChildRequest
        {
            PregnancyId = _pregnancyId,
            FullName = FullNameEntry.Text.Trim(),
            DateOfBirth = DateOnly.FromDateTime(DobPicker.Date ?? DateTime.Today),
            Gender = gender,
            DeliveryMode = _selectedDeliveryMode,
            PlaceOfDelivery = _selectedPlaceOfDelivery,
            DeliveryComplications = string.IsNullOrWhiteSpace(ComplicationsEntry.Text) ? null : ComplicationsEntry.Text.Trim(),
            CloseDelivery = !MultipleBirthCheckBox.IsChecked
        };

        var (success, result, error) = await _apiClient.RegisterChildAsync(request);

        SubmitButton.IsEnabled = true;
        SubmitButton.Text = "Register Child";

        if (!success || result is null)
        {
            ShowError($"Registration failed: {error}");
            return;
        }

        if (MultipleBirthCheckBox.IsChecked)
        {
            await AppAlert.Success("Child Registered", $"{result.FullName} registered. Now enter details for the next child.");

            FullNameEntry.Text = string.Empty;
            DobPicker.Date = DateTime.Today;
            _selectedGender = null;
            GenderDisplayLabel.Text = "Select gender";
            GenderDisplayLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
            MultipleBirthCheckBox.IsChecked = false;
            return;
        }

        await AppAlert.Success("Child Registered",
            $"{result.FullName} registered successfully.\n{result.ImmunizationDosesScheduled} immunization doses scheduled.");
        await Navigation.PopAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}