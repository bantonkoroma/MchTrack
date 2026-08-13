using System.Globalization;

namespace MchTrack.Mobile.Converters;

public class RiskColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value as string switch
        {
            "High" => Color.FromArgb("#DC2626"),   // red — needs attention
            "Moderate" => Color.FromArgb("#F2994A"), // orange — follow-up
            "Low" => Color.FromArgb("#27AE60"),      // green — completed/stable
            _ => Color.FromArgb("#9CA3AF")           // gray — no active pregnancy
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}