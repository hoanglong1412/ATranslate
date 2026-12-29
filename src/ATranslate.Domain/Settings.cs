namespace ATranslate.Domain;

public enum AppTheme
{
    Dark,
    Light,
}

/// <summary>Top-left corner of the popup in physical screen pixels.</summary>
public sealed record ScreenPoint(int X, int Y);

/// <summary>The choices that are kept after a restart. Pin and active state are deliberately absent.</summary>
public sealed record AppSettings
{
    public const int CurrentVersion = 1;

    public const string DefaultEngineId = "google";

    public int Version { get; init; } = CurrentVersion;

    public string EngineId { get; init; } = DefaultEngineId;

    public Hotkey ToggleHotkey { get; init; } = DefaultHotkeys.For(HotkeyAction.ToggleActive);

    public Hotkey SelectionHotkey { get; init; } = DefaultHotkeys.For(HotkeyAction.TranslateSelection);

    public Hotkey RegionHotkey { get; init; } = DefaultHotkeys.For(HotkeyAction.SelectRegion);

    public string SourceLanguage { get; init; } = Language.DefaultSourceCode;

    public string TargetLanguage { get; init; } = Language.DefaultTargetCode;

    public AppTheme Theme { get; init; } = AppTheme.Dark;

    public ScreenPoint? PopupPosition { get; init; }

    public Hotkey HotkeyFor(HotkeyAction action) => action switch
    {
        HotkeyAction.ToggleActive => ToggleHotkey,
        HotkeyAction.TranslateSelection => SelectionHotkey,
        HotkeyAction.SelectRegion => RegionHotkey,
        _ => throw new ArgumentOutOfRangeException(nameof(action)),
    };

    public AppSettings WithHotkey(HotkeyAction action, Hotkey hotkey) => action switch
    {
        HotkeyAction.ToggleActive => this with { ToggleHotkey = hotkey },
        HotkeyAction.TranslateSelection => this with { SelectionHotkey = hotkey },
        HotkeyAction.SelectRegion => this with { RegionHotkey = hotkey },
        _ => throw new ArgumentOutOfRangeException(nameof(action)),
    };
}
