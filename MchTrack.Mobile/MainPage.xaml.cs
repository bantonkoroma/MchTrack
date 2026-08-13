using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiClient _apiClient;

    public MainPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;
        LoginButton.IsEnabled = false;

        try
        {
            var result = await _apiClient.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

            if (result is null)
            {
                StatusLabel.Text = "Invalid email or password.";
                return;
            }

            await SecureStorage.SetAsync("auth_token", result.Token);
            await SecureStorage.SetAsync("user_roles", string.Join(",", result.Roles));
            await SecureStorage.SetAsync("user_email", EmailEntry.Text);

            _apiClient.SetToken(result.Token);

            if (result.MustChangePassword)
            {
                Application.Current!.Windows[0].Page = new ChangePasswordPage(_apiClient, EmailEntry.Text, result.Roles);
            }
            else
            {
                Application.Current!.Windows[0].Page = new NavigationPage(new HomePage(EmailEntry.Text, result.Roles));
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.GetType().Name} — {ex.Message}" +
                (ex.InnerException is not null ? $" | Inner: {ex.InnerException.Message}" : "");
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }

    private bool _isPasswordVisible = false;

    private void OnTogglePasswordTapped(object sender, EventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;
        PasswordEntry.IsPassword = !_isPasswordVisible;
        TogglePasswordLabel.Text = _isPasswordVisible ? "\uD83D\uDE48" : "\uD83D\uDC41";
    }

    private void OnForgotPasswordTapped(object? sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page = new ForgotPasswordPage(_apiClient);
    }
}