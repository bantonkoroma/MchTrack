using MchTrack.Mobile;

public static class AppPicker
{
    public static async Task<T?> ShowAsync<T>(string title, IEnumerable<T> items, Func<T, string> displaySelector,
        T? selected = default, bool searchable = false)
    {
        var options = items.Select(i => new PickerSheetOption
        {
            DisplayText = displaySelector(i),
            Value = i!,
            IsSelected = selected is not null && EqualityComparer<T>.Default.Equals(i, selected)
        });

        var page = new PickerSheetPage(title, options, searchable);
        var navigation = Application.Current!.Windows[0].Page!.Navigation;
        await navigation.PushModalAsync(page, animated: false);

        var result = await page.Result;
        return result is T typed ? typed : default;
    }
}