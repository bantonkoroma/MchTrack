using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class SplashPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private CancellationTokenSource? _dotAnimationCts;

    public SplashPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _dotAnimationCts = new CancellationTokenSource();
        _ = AnimateDotsAsync(_dotAnimationCts.Token);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _dotAnimationCts?.Cancel();
    }

    private async Task AnimateDotsAsync(CancellationToken token)
    {
        var dots = new[] { Dot1, Dot2, Dot3 };
        var active = (Color)Application.Current!.Resources["Primary"];
        var inactive = (Color)Application.Current!.Resources["PrimarySoft"];
        int active_index = 0;

        while (!token.IsCancellationRequested)
        {
            for (int i = 0; i < dots.Length; i++)
                dots[i].Fill = new SolidColorBrush(i == active_index ? active : inactive);

            active_index = (active_index + 1) % dots.Length;

            try { await Task.Delay(400, token); }
            catch (TaskCanceledException) { break; }
        }
    }

    private void OnGetStartedClicked(object sender, EventArgs e) => GoToLogin();
    private void OnSignInTapped(object sender, EventArgs e) => GoToLogin();

    private void GoToLogin()
    {
        Application.Current!.Windows[0].Page = new MainPage(_apiClient);
    }
}