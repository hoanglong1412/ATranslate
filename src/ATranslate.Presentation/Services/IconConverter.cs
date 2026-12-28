using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ATranslate.Services;

/// <summary>Turns an icon key from a view model or engines.json into its geometry.</summary>
public sealed class IconConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string key ? System.Windows.Application.Current.TryFindResource(key) : null;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        DependencyProperty.UnsetValue;
}
