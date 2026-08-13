using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class RegisterMotherPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private List<Village> _villages = new();
    private Village? _selectedVillage;
    private int _currentStep = 1;

    public RegisterMotherPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        DobPicker.Date = new DateTime(1995, 1, 1);
        LmpPicker.Date = DateTime.Today;
        Loaded += OnPageLoaded;
        UpdateStepUi();
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        try
        {
            _villages = await _apiClient.GetVillagesAsync();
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

    private void OnLmpDateSelected(object? sender, DateChangedEventArgs e)
    {
        var lmp = LmpPicker.Date ?? DateTime.Today;
        var edd = lmp.AddDays(280);
        EddPreviewLabel.Text = edd.ToString("d MMMM yyyy");
    }

    private void OnHasPregnancyChanged(object sender, CheckedChangedEventArgs e)
    {
        LmpSection.IsVisible = e.Value;
        if (e.Value) OnLmpDateSelected(null, new DateChangedEventArgs(DateTime.Today, DateTime.Today));
    }

    private async void OnBackArrowTapped(object? sender, EventArgs e) => await Navigation.PopAsync();

    private void OnBackClicked(object sender, EventArgs e)
    {
        if (_currentStep == 1) { Navigation.PopAsync(); return; }
        _currentStep--;
        UpdateStepUi();
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (_currentStep == 1)
        {
            if (string.IsNullOrWhiteSpace(FullNameEntry.Text)) { ShowError("Full name is required."); return; }
            if (_selectedVillage is null) { ShowError("Please select a village."); return; }
        }
        else if (_currentStep == 3)
        {
            if (string.IsNullOrWhiteSpace(PhoneEntry.Text)) { ShowError("Phone number is required."); return; }
        }
        else if (_currentStep == 4)
        {
            await SubmitAsync();
            return;
        }

        _currentStep++;
        if (_currentStep == 4) BuildReview();
        UpdateStepUi();
    }

    private void UpdateStepUi()
    {
        Step1Panel.IsVisible = _currentStep == 1;
        Step2Panel.IsVisible = _currentStep == 2;
        Step3Panel.IsVisible = _currentStep == 3;
        Step4Panel.IsVisible = _currentStep == 4;

        StepLabel.Text = $"Step {_currentStep} of 4";
        ContinueButton.Text = _currentStep == 4 ? "Register Mother" : "Continue";

        var primary = (Color)Application.Current!.Resources["Primary"];
        var light = (Color)Application.Current!.Resources["PrimaryLight"];
        Step1Dot.BackgroundColor = _currentStep >= 1 ? primary : light;
        Step2Dot.BackgroundColor = _currentStep >= 2 ? primary : light;
        Step3Dot.BackgroundColor = _currentStep >= 3 ? primary : light;
        Step4Dot.BackgroundColor = _currentStep >= 4 ? primary : light;
    }

    private void BuildReview()
    {
        ReviewContainer.Children.Clear();

        void AddRow(string label, string value)
        {
            var labelControl = new Label
            {
                Text = label,
                FontSize = 12,
                TextColor = (Color)Application.Current!.Resources["TextMuted"]
            };
            var valueControl = new Label
            {
                Text = value,
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                TextColor = (Color)Application.Current!.Resources["TextDark"],
                HorizontalTextAlignment = TextAlignment.End
            };

            var grid = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
            };
            grid.Children.Add(labelControl);
            grid.Children.Add(valueControl);
            Grid.SetColumn(labelControl, 0);
            Grid.SetColumn(valueControl, 1);

            ReviewContainer.Children.Add(grid);

            // Thin separator between rows
            ReviewContainer.Children.Add(new BoxView
            {
                HeightRequest = 1,
                BackgroundColor = Color.FromArgb("#F0F0F0"),
                Margin = new Thickness(0, 4, 0, 4)
            });
        }

        AddRow("Name", FullNameEntry.Text ?? "");
        AddRow("Date of Birth", (DobPicker.Date ?? DateTime.Today).ToString("d MMM yyyy"));
        AddRow("Village", _selectedVillage?.Name ?? "");
        AddRow("Phone", PhoneEntry.Text ?? "");
        AddRow("Active Pregnancy", HasPregnancyCheckBox.IsChecked ? "Yes" : "No");
        if (HasPregnancyCheckBox.IsChecked)
            AddRow("Expected Delivery", EddPreviewLabel.Text ?? "");
    }

    private async Task SubmitAsync()
    {
        ContinueButton.IsEnabled = false;
        ContinueButton.Text = "Registering...";

        var request = new RegisterMotherRequest
        {
            FullName = FullNameEntry.Text.Trim(),
            PhoneNumber = PhoneEntry.Text.Trim(),
            DateOfBirth = DateOnly.FromDateTime(DobPicker.Date ?? DateTime.Today),
            VillageId = _selectedVillage!.Id,
            LastMenstrualPeriod = HasPregnancyCheckBox.IsChecked
                ? DateOnly.FromDateTime(LmpPicker.Date ?? DateTime.Today)
                : null
        };

        var (success, mother, error) = await _apiClient.RegisterMotherAsync(request);

        ContinueButton.IsEnabled = true;
        ContinueButton.Text = "Register Mother";

        if (!success || mother is null)
        {
            ShowError($"Registration failed: {error}");
            return;
        }

        var message = $"Patient code: {mother.PatientCode}";
        if (mother.ExpectedDeliveryDate is { } edd)
            message += $"\nExpected delivery: {edd:d MMM yyyy}";

        await AppAlert.Success("Mother Registered", message);
        await Navigation.PopAsync();
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}