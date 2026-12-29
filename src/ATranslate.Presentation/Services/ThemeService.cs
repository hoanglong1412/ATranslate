using System.Windows;
using ATranslate.Domain;

namespace ATranslate.Services;

/// <summary>A theme is one resource dictionary; all themes define the same keys.</summary>
public static class ThemeService
{
    /// <summary>The theme dictionary is the first merged dictionary of App.xaml.</summary>
    private const int ThemeSlot = 0;

    public static void Apply(AppTheme theme) =>
        System.Windows.Application.Current.Resources.MergedDictionaries[ThemeSlot] = new ResourceDictionary
        {
            Source = new Uri($"/ATranslate;component/Themes/{theme}.xaml", UriKind.Relative),
        };
}
