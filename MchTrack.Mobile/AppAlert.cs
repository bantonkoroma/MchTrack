namespace MchTrack.Mobile;

public static class AppAlert
{
    public static async Task ShowAsync(bool isSuccess, string title, string message)
    {
        var page = new StatusDialogPage(isSuccess, title, message);
        var navigation = Application.Current!.Windows[0].Page!.Navigation;
        await navigation.PushModalAsync(page, animated: true);
    }

    public static Task Success(string title, string message) => ShowAsync(true, title, message);
    public static Task Error(string title, string message) => ShowAsync(false, title, message);
}