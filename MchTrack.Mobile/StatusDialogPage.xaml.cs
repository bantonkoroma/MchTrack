namespace MchTrack.Mobile;

public partial class StatusDialogPage : ContentPage
{
    public StatusDialogPage(bool isSuccess, string title, string message)
    {
        InitializeComponent();

        IconFrame.BackgroundColor = isSuccess ? Color.FromArgb("#E4F5EA") : Color.FromArgb("#FCE9E9");
        IconLabel.Text = isSuccess ? "\u2713" : "\u2715";
        IconLabel.TextColor = isSuccess ? Color.FromArgb("#27AE60") : (Color)Application.Current!.Resources["DangerRed"];

        TitleLabel.Text = title;
        MessageLabel.Text = message;
    }

    private async void OnDismissClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}