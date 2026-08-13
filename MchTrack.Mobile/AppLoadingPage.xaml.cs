namespace MchTrack.Mobile;

public partial class AppLoadingPage : ContentPage
{
    private CancellationTokenSource? _dotAnimationCts;

    public AppLoadingPage()
    {
        InitializeComponent();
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
        int activeIndex = 0;

        while (!token.IsCancellationRequested)
        {
            for (int i = 0; i < dots.Length; i++)
                dots[i].Fill = new SolidColorBrush(i == activeIndex ? active : inactive);

            activeIndex = (activeIndex + 1) % dots.Length;

            try { await Task.Delay(400, token); }
            catch (TaskCanceledException) { break; }
        }
    }
}