using System.Collections.ObjectModel;

namespace MchTrack.Mobile;

public class PickerSheetOption
{
    public string DisplayText { get; set; } = string.Empty;
    public object Value { get; set; } = null!;
    public bool IsSelected { get; set; }
}

public partial class PickerSheetPage : ContentPage
{
    private readonly List<PickerSheetOption> _allOptions;
    private readonly ObservableCollection<PickerSheetOption> _visibleOptions = new();
    private readonly TaskCompletionSource<object?> _tcs = new();

    public PickerSheetPage(string title, IEnumerable<PickerSheetOption> options, bool searchable = false)
    {
        InitializeComponent();

        TitleLabel.Text = title;
        _allOptions = options.ToList();

        foreach (var o in _allOptions)
            _visibleOptions.Add(o);

        OptionsCollectionView.ItemsSource = _visibleOptions;

        if (searchable && _allOptions.Count > 8)
            SearchEntry.IsVisible = true;

        SheetFrame.TranslationY = 400;
        BackdropGrid.Opacity = 0;
    }

    public Task<object?> Result => _tcs.Task;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.WhenAll(
            BackdropGrid.FadeTo(1, 200, Easing.CubicOut),
            SheetFrame.TranslateTo(0, 0, 250, Easing.CubicOut)
        );
    }

    private async Task DismissAsync()
    {
        await Task.WhenAll(
            BackdropGrid.FadeTo(0, 180, Easing.CubicIn),
            SheetFrame.TranslateTo(0, 400, 200, Easing.CubicIn)
        );
        await Navigation.PopModalAsync(animated: false);
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue?.Trim() ?? string.Empty;
        _visibleOptions.Clear();

        var filtered = string.IsNullOrEmpty(query)
            ? _allOptions
            : _allOptions.Where(o => o.DisplayText.Contains(query, StringComparison.OrdinalIgnoreCase));

        foreach (var o in filtered)
            _visibleOptions.Add(o);
    }

    private async void OnOptionTapped(object? sender, EventArgs e)
    {
        if (sender is not Grid grid || grid.BindingContext is not PickerSheetOption option)
            return;

        _tcs.TrySetResult(option.Value);
        await DismissAsync();
    }

    private async void OnBackdropTapped(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(null);
        await DismissAsync();
    }
}