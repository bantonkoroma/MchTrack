using System.Globalization;

namespace MchTrack.Mobile.Converters;

public class ActionColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value as string switch
        {
            "Insert" => Color.FromArgb("#27AE60"),
            "Update" => Color.FromArgb("#F2994A"),
            "Delete" => Color.FromArgb("#DC2626"),
            _ => Color.FromArgb("#9CA3AF")
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}