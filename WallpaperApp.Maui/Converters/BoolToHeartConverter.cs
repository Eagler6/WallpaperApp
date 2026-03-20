using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace WallpaperApp.Maui.Converters;

public class BoolToHeartConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b && b)
            return "heart_filled.svg";
        return "heart_outline.svg";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
