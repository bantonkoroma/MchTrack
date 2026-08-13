using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class ForgotPasswordPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private string _email = string.Empty;

    public ForgotPasswordPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
    }

    private async void OnRequestClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            ShowError("Please enter your email.");
            return;
        }

        RequestButton.IsEnabled = false;
        RequestButton.Text = "Sending...";

        var (success, resetToken, message) = await _apiClient.ForgotPasswordAsync(EmailEntry.Text.Trim());

        RequestButton.IsEnabled = true;
        RequestButton.Text = "Send Reset Code";

        if (!success)
        {
            ShowError(message);
            return;
        }

        _email = EmailEntry.Text.Trim();
        RequestSection.IsVisible = false;
        ResetSection.IsVisible = true;
        StatusLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
        StatusLabel.Text = message;

    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(TokenEntry.Text) || string.IsNullOrWhiteSpace(NewPasswordEntry.Text))
        {
            ShowError("Please enter the reset code and a new password.");
            return;
        }

        if (NewPasswordEntry.Text.Length < 8)
        {
            ShowError("New password must be at least 8 characters.");
            return;
        }

        ResetButton.IsEnabled = false;
        ResetButton.Text = "Resetting...";

        var (success, error) = await _apiClient.ResetPasswordAsync(_email, TokenEntry.Text.Trim(), NewPasswordEntry.Text);

        ResetButton.IsEnabled = true;
        ResetButton.Text = "Reset Password";

        if (!success)
        {
            ShowError(error ?? "Could not reset password.");
            return;
        }

        await AppAlert.Success("Password Reset", "Your password has been reset. Please sign in with your new password.");
        Application.Current!.Windows[0].Page = new MainPage(_apiClient);
    }

    private void OnBackToSignInTapped(object? sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page = new MainPage(_apiClient);
    }

    private void ShowError(string message)
    {
        StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
        StatusLabel.Text = message;
    }
}