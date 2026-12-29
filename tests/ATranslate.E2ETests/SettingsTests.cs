using System.Runtime.InteropServices;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;

namespace ATranslate.E2ETests;

public sealed class SettingsTests : IDisposable
{
    private readonly StubServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public void AChangedHotkeyIsUsedAfterARestart()
    {
        using var app = new AppSession(_server.Url);
        var settings = Open(app);
        app.Screenshot("dark-settings", settings);
        Assert.False(app.Element("gpt", settings).IsEnabled);
        Assert.False(IsWindowEnabled(app.Popup.Properties.NativeWindowHandle.Value));

        Pick(app, settings, "TranslateSelectionField");
        Keyboard.TypeSimultaneously(VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_D);
        AppSession.Until(() => Text(app, settings, "SettingsMessage") == "A hotkey must include Ctrl, Alt or Win.", "refusal");

        Pick(app, settings, "TranslateSelectionField");
        Keyboard.TypeSimultaneously(VirtualKeyShort.ALT, VirtualKeyShort.KEY_S);
        AppSession.Until(() => Text(app, settings, "SettingsMessage").Contains("already used"), "duplicate");

        Pick(app, settings, "TranslateSelectionField");
        Keyboard.Type(VirtualKeyShort.ESCAPE);
        AppSession.Until(() => Name(app, settings, "TranslateSelectionField") == "Alt+D", "cancel");

        Pick(app, settings, "TranslateSelectionField");
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_T);
        AppSession.Until(() => Name(app, settings, "TranslateSelectionField") == "Ctrl+Shift+T", "new combination");

        using (var editor = new Helper(() => Helper.Editor("while settings is open")))
        {
            PressNewKey();
            Thread.Sleep(800);
        }

        app.Click("SettingsCloseButton", settings);
        AppSession.Until(() => app.Window("Settings") is null, "settings to close");
        Assert.Equal("", app.Input);

        app.Restart();
        using var other = new Helper(() => Helper.Editor("with the new key"));
        PressNewKey();
        app.ExpectOutput(StubServer.Prefix + "with the new key");

        var reopened = Open(app);
        app.Click("RestoreButton", reopened);
        AppSession.Until(() => Name(app, reopened, "TranslateSelectionField") == "Alt+D", "restore");
    }

    [Fact]
    public void TheSettingsScreenFollowsTheTheme()
    {
        using var app = new AppSession(_server.Url);
        app.Click("ThemeButton");

        var settings = Open(app);

        app.Screenshot("light-settings", settings);
        app.Click("SettingsCloseButton", settings);
        app.Restart();
        app.Screenshot("light-empty");
    }

    [DllImport("user32.dll")]
    private static extern bool IsWindowEnabled(IntPtr window);

    private static void PressNewKey()
    {
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_T);
        Thread.Sleep(300);
    }

    private static Window Open(AppSession app)
    {
        app.Click("SettingsButton");
        return AppSession.WaitFor(() => app.Window("Settings"), "settings");
    }

    private static void Pick(AppSession app, Window settings, string field)
    {
        app.Click(field, settings);
        AppSession.Until(() => Name(app, settings, field).StartsWith("Press", StringComparison.Ordinal), "the field to wait");
    }

    private static string Name(AppSession app, Window settings, string id) => app.Element(id, settings).Name;

    private static string Text(AppSession app, Window settings, string id) =>
        settings.FindFirstDescendant(c => c.ByAutomationId(id))?.Name ?? "";
}
