using System.IO;
using System.Windows;
using ATranslate.Application;
using ATranslate.Services;
using ATranslate.ViewModels;
using ATranslate.Views;
using Microsoft.Extensions.DependencyInjection;

namespace ATranslate;

public partial class App : System.Windows.Application
{
    /// <summary>Command line argument that replaces the data folder; tests use it.</summary>
    private const string DataDirectoryArgument = "--data-dir";

    private SingleInstance? _instance;
    private ServiceProvider? _services;
    private TrayIcon? _tray;
    private SettingsWindow? _settingsWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var dataDirectory = DataDirectory(e.Args);
        _instance = new SingleInstance(dataDirectory);
        if (!_instance.IsFirst)
        {
            _instance.AskFirstToShow();
            Shutdown();
            return;
        }

        _services = Composition.Create(dataDirectory);
        ThemeService.Apply(_services.GetRequiredService<SettingsSession>().Current.Theme);

        var popup = _services.GetRequiredService<PopupWindow>();
        var viewModel = _services.GetRequiredService<PopupViewModel>();
        var hotkeys = _services.GetRequiredService<HotkeyController>();
        _services.GetRequiredService<ScreenRegionReader>().Popup = popup;

        _tray = new TrayIcon();
        _tray.ShowRequested += (_, _) => ShowPopup(popup);
        _tray.ExitRequested += (_, _) => Quit(popup);
        hotkeys.ActiveChanged += (_, _) => _tray.SetActive(hotkeys.IsActive);
        hotkeys.RegistrationFailed += (_, failed) => _tray.NotifyRegistrationFailed(failed);

        viewModel.ShowRequested += (_, _) => ShowPopup(popup);
        viewModel.ThemeChanged += (_, theme) => ThemeService.Apply(theme);
        viewModel.SettingsRequested += (_, _) => OpenSettings(popup, hotkeys);

        _instance.Listen(() => Dispatcher.BeginInvoke(() => ShowPopup(popup)));
        hotkeys.Start();
        popup.Reveal();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _tray?.Dispose();
        _services?.Dispose();
        _instance?.Dispose();
        base.OnExit(e);
    }

    private static string DataDirectory(string[] arguments)
    {
        var index = Array.IndexOf(arguments, DataDirectoryArgument);
        return index >= 0 && index + 1 < arguments.Length
            ? Path.GetFullPath(arguments[index + 1])
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ATranslate");
    }

    private void ShowPopup(PopupWindow popup)
    {
        popup.Reveal();
        _settingsWindow?.Activate();
    }

    private void OpenSettings(PopupWindow popup, HotkeyController hotkeys)
    {
        if (_settingsWindow is not null || _services is null)
        {
            _settingsWindow?.Activate();
            return;
        }

        var window = _services.GetRequiredService<SettingsWindow>();
        window.Owner = popup;
        _settingsWindow = window;
        hotkeys.IsSettingsOpen = true;
        try
        {
            window.ShowDialog();
        }
        finally
        {
            hotkeys.IsSettingsOpen = false;
            _settingsWindow = null;
        }
    }

    private void Quit(PopupWindow popup)
    {
        popup.IsExiting = true;
        _settingsWindow?.Close();
        popup.Close();
        Shutdown();
    }
}
