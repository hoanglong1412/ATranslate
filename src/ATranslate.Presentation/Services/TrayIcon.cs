using ATranslate.Domain;
using Microsoft.Win32;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace ATranslate.Services;

/// <summary>The tray icon, its menu and its notifications.</summary>
public sealed class TrayIcon : IDisposable
{
    private const string PersonalizeKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string TaskbarThemeValue = "SystemUsesLightTheme";
    private const int LightTaskbar = 1;                  // SystemUsesLightTheme: 1 = light, 0 = dark
    private const int NotificationMilliseconds = 5000;

    private readonly Forms.NotifyIcon _icon = new();

    // "dark" and "light" name the taskbar the icon is drawn for.
    private readonly Drawing.Icon _darkActive = Load("tray-dark.ico");
    private readonly Drawing.Icon _darkInactive = Load("tray-dark-paused.ico");
    private readonly Drawing.Icon _lightActive = Load("tray-light.ico");
    private readonly Drawing.Icon _lightInactive = Load("tray-light-paused.ico");
    private bool _isActive = true;

    public TrayIcon()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(Strings.Get("TrayShow"), null, (_, _) => ShowRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Strings.Get("TrayExit"), null, (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty));
        _icon.ContextMenuStrip = menu;
        _icon.DoubleClick += (_, _) => ShowRequested?.Invoke(this, EventArgs.Empty);
        SetActive(true);
        _icon.Visible = true;
        SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
    }

    public event EventHandler? ShowRequested;

    public event EventHandler? ExitRequested;

    public void SetActive(bool active)
    {
        _isActive = active;
        ShowIcon();
        _icon.Text = $"{Strings.Get("AppName")} - {Strings.Get(active ? "StateActive" : "StateInactive")}";
    }

    public void NotifyRegistrationFailed(IReadOnlyList<Hotkey> hotkeys) => _icon.ShowBalloonTip(
        NotificationMilliseconds,
        Strings.Get("AppName"),
        Strings.Format("NotificationHotkeyFailed", string.Join(", ", hotkeys)),
        Forms.ToolTipIcon.Warning);

    public void Dispose()
    {
        // A static event: without this the tray icon would never be collected.
        SystemEvents.UserPreferenceChanged -= OnPreferenceChanged;
        _icon.Visible = false;
        _icon.Dispose();
        _darkActive.Dispose();
        _darkInactive.Dispose();
        _lightActive.Dispose();
        _lightInactive.Dispose();
    }

    /// <summary>Reads the frame of an embedded .ico file that fits the tray at the current scale.</summary>
    private static Drawing.Icon Load(string name)
    {
        using var stream = typeof(TrayIcon).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException("Missing embedded icon: " + name);
        return new Drawing.Icon(stream, Forms.SystemInformation.SmallIconSize);
    }

    private static bool IsTaskbarLight() => Registry.GetValue(PersonalizeKey, TaskbarThemeValue, null) is LightTaskbar;

    private void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e) => ShowIcon();

    private void ShowIcon()
    {
        var light = IsTaskbarLight();
        _icon.Icon = _isActive
            ? light ? _lightActive : _darkActive
            : light ? _lightInactive : _darkInactive;
    }
}
