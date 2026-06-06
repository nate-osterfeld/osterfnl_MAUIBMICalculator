using System.Globalization;
using Microsoft.Maui.Controls;

namespace osterfnl_MAUIBMICalculator;

public class BoolToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue && boolValue)
        {
            string colorParam = parameter as string ?? string.Empty;

            if (colorParam.Equals("Blue", StringComparison.OrdinalIgnoreCase))
            {
                return new SolidColorBrush(Color.FromArgb("#4A90E2"));
            }
            if (colorParam.Equals("Pink", StringComparison.OrdinalIgnoreCase))
            {
                return new SolidColorBrush(Color.FromArgb("#E24A8A"));
            }
        }

        return SolidColorBrush.Transparent;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}