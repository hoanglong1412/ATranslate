using System.Globalization;
using System.Resources;
using System.Windows.Markup;
using ATranslate.Domain;

namespace ATranslate.Services;

/// <summary>Every text the user sees, read from _resources/Strings.resx.</summary>
public static class Strings
{
    private static readonly ResourceManager _resources = new("ATranslate.Resources.Strings", typeof(Strings).Assembly);

    public static string Get(string key) => _resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    public static string Format(string key, params object[] values) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), values);

    public static string For(AppError error) => error == AppError.TextTooLong
        ? Format("Error" + error, Application.TranslationCoordinator.MaximumLength)
        : Get("Error" + error);

    public static string ActionName(HotkeyAction action) => Get(action switch
    {
        HotkeyAction.ToggleActive => "HotkeyToggle",
        HotkeyAction.TranslateSelection => "HotkeySelection",
        HotkeyAction.SelectRegion => "HotkeyRegion",
        _ => throw new ArgumentOutOfRangeException(nameof(action)),
    });
}

/// <summary>XAML: Text="{s:Str Translate}".</summary>
public sealed class StrExtension(string key) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider) => Strings.Get(key);
}
