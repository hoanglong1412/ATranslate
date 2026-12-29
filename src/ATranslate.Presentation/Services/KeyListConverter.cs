using System.Globalization;
using System.Windows.Data;

namespace ATranslate.Services;

/// <summary>Splits a hotkey such as "Ctrl+Shift+T" into its keys, so that each one gets its own cap.</summary>
public sealed class KeyListConverter : IValueConverter
{
    private const char Separator = '+';

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var text = value as string ?? "";
        var keys = text.Split(Separator);

        // A key that is itself named "+" would leave empty parts; show the text whole then.
        return keys.All(k => k.Length > 0) ? keys : new[] { text };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
