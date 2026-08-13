using Microsoft.Extensions.DependencyInjection;
using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class ChangePasswordPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private readonly string _fullNameOrEmail;
    private readonly List<string> _roles;

    public ChangePasswordPage(ApiClient apiClient, string fullNameOrEmail, List<string> roles)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _fullNameOrEmail = fullNameOrEmail;
        _roles = roles;
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(CurrentPasswordEntry.Text) || string.IsNullOrWhiteSpace(NewPasswordEntry.Text))
        {
            ShowError("Please fill in all fields.");
            return;
        }

        if (NewPasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            ShowError("New password and confirmation do not match.");
            return;
        }

        if (NewPasswordEntry.Text.Length < 8)
        {
            ShowError("New password must be at least 8 characters.");
            return;
        }

        SubmitButton.IsEnabled = false;
        SubmitButton.Text = "Updating...";

        var (success, error) = await _apiClient.ChangePasswordAsync(CurrentPasswordEntry.Text, NewPasswordEntry.Text);

        SubmitButton.IsEnabled = true;
        SubmitButton.Text = "Update Password";

        if (!success)
        {
            ShowError($"Could not update password: {error}");
            return;
        }

        Application.Current!.Windows[0].Page = new NavigationPage(new HomePage(_fullNameOrEmail, _roles));
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}