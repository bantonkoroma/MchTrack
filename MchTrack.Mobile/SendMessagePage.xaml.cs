using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class SendMessagePage : ContentPage
{
    private readonly ApiClient _apiClient;
    private enum Target { Mother, Number, Village }
    private Target _target = Target.Mother;
    private int? _selectedMotherId;

    public SendMessagePage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        try
        {
            var villages = await _apiClient.GetVillagesAsync();
            VillagePicker.ItemsSource = villages;
        }
        catch
        {
            // Village picker just stays empty if this fails — not fatal for the other two tabs.
        }
    }

    private void OnTabMotherClicked(object sender, EventArgs e) => SetTarget(Target.Mother);
    private void OnTabNumberClicked(object sender, EventArgs e) => SetTarget(Target.Number);
    private void OnTabVillageClicked(object sender, EventArgs e) => SetTarget(Target.Village);

    private void SetTarget(Target target)
    {
        _target = target;

        MotherSection.IsVisible = target == Target.Mother;
        NumberSection.IsVisible = target == Target.Number;
        VillageSection.IsVisible = target == Target.Village;

        var primary = (Color)Application.Current!.Resources["Primary"];
        var muted = (Color)Application.Current!.Resources["TextMuted"];

        TabMotherButton.BackgroundColor = target == Target.Mother ? primary : Colors.Transparent;
        TabMotherButton.TextColor = target == Target.Mother ? Colors.White : muted;
        TabNumberButton.BackgroundColor = target == Target.Number ? primary : Colors.Transparent;
        TabNumberButton.TextColor = target == Target.Number ? Colors.White : muted;
        TabVillageButton.BackgroundColor = target == Target.Village ? primary : Colors.Transparent;
        TabVillageButton.TextColor = target == Target.Village ? Colors.White : muted;
    }

    private async void OnMotherSearchCompleted(object? sender, EventArgs e)
    {
        var query = MotherSearchEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            MotherSearchHintLabel.Text = "Type something to search for.";
            MotherResultsCollectionView.IsVisible = false;
            return;
        }

        MotherSearchLoadingIndicator.IsRunning = true;
        MotherSearchHintLabel.Text = "Searching...";

        try
        {
            var results = await _apiClient.SearchMothersAsync(query);
            MotherResultsCollectionView.ItemsSource = results;
            MotherResultsCollectionView.IsVisible = results.Count > 0;

            MotherSearchHintLabel.Text = results.Count == 0
                ? $"No mothers found for \"{query}\"."
                : $"{results.Count} result(s) — tap one to select.";
        }
        catch (Exception ex)
        {
            MotherResultsCollectionView.IsVisible = false;
            MotherSearchHintLabel.Text = $"Search failed: {ex.Message}";
        }
        finally
        {
            MotherSearchLoadingIndicator.IsRunning = false;
        }
    }

    private void OnMotherResultTapped(object? sender, EventArgs e)
    {
        if (sender is not Frame frame || frame.BindingContext is not MotherSearchResult selected)
            return;

        _selectedMotherId = selected.Id;

        SelectedMotherNameLabel.Text = selected.FullName;
        SelectedMotherDetailLabel.Text = $"{selected.PatientCode}  •  {selected.VillageName}";

        MotherSearchBox.IsVisible = false;
        SelectedMotherCard.IsVisible = true;

        MotherSearchEntry.Text = string.Empty;
        MotherResultsCollectionView.IsVisible = false;
    }

    private void OnChangeMotherTapped(object? sender, EventArgs e)
    {
        _selectedMotherId = null;
        SelectedMotherCard.IsVisible = false;
        MotherSearchBox.IsVisible = true;
        MotherSearchHintLabel.Text = "Search for the mother by name or patient code.";
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        var message = MessageEditor.Text?.Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            ShowError("Please enter a message.");
            return;
        }

        SendButton.IsEnabled = false;
        SendButton.Text = "Sending...";

        try
        {
            (bool Success, int SentTo, string? Error) result;

            switch (_target)
            {
                case Target.Mother:
                    if (_selectedMotherId is not { } motherId)
                    {
                        ShowError("Please select a mother.");
                        return;
                    }
                    result = await _apiClient.SendToMotherAsync(motherId, message);
                    break;

                case Target.Number:
                    if (string.IsNullOrWhiteSpace(PhoneNumberEntry.Text))
                    {
                        ShowError("Please enter a phone number.");
                        return;
                    }
                    result = await _apiClient.SendToNumberAsync(PhoneNumberEntry.Text.Trim(), message);
                    break;

                default:
                    if (VillagePicker.SelectedItem is not Village village)
                    {
                        ShowError("Please select a village.");
                        return;
                    }
                    result = await _apiClient.SendToVillageAsync(village.Id, message);
                    break;
            }

            if (!result.Success)
            {
                ShowError(result.Error ?? "Message could not be sent.");
                return;
            }

            await DisplayAlert("Message Sent", $"Sent to {result.SentTo} recipient(s).", "OK");
            MessageEditor.Text = string.Empty;
        }
        finally
        {
            SendButton.IsEnabled = true;
            SendButton.Text = "Send Now";
        }
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
        SendButton.IsEnabled = true;
        SendButton.Text = "Send Now";
    }
}