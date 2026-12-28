using System.Diagnostics;
using System.Runtime.InteropServices;
using FlaUI.Core.Input;

namespace ATranslate.E2ETests;

public sealed class StateTests : IDisposable
{
    private const uint Alt = 0x1;  // MOD_ALT
    private const int HelperHotkeyId = 1;

    private readonly StubServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public void InactiveReleasesTheKeysAndARestartIsActive()
    {
        using var app = new AppSession(_server.Url);
        using var other = new Helper(() => new CopyForm { Selection = "x" });

        AppSession.AltQ();

        AppSession.Until(() => app.State == "Inactive", "inactive");
        Assert.False(app.TranslateEnabled);
        app.Screenshot("dark-inactive");
        other.Focus();
        AppSession.AltD();
        Assert.Contains("D, Alt", other.Run(f => ((CopyForm)f).Received));
        Assert.Equal("", app.Input);

        app.Restart();
        Assert.Equal("Active", app.State);
        other.Focus();
        AppSession.AltD();
        app.ExpectOutput(StubServer.Prefix + "x");
    }

    [Fact]
    public void AKeyHeldByAnotherAppDoesNotStopTheApp()
    {
        using var other = new Helper(() => new CopyForm());
        Assert.True(other.Run(f => RegisterHotKey(f.Handle, HelperHotkeyId, Alt, 'D')));
        try
        {
            using var app = new AppSession(_server.Url);
            Thread.Sleep(1000);

            Assert.False(app.Process.HasExited);
            Assert.Equal("Active", app.State);
            AppSession.AltQ();
            AppSession.Until(() => app.State == "Inactive", "the other hotkeys to work");
        }
        finally
        {
            other.Run(f => { UnregisterHotKey(f.Handle, HelperHotkeyId); });
        }
    }

    [Fact]
    public void ASecondStartShowsTheFirstPopup()
    {
        using var app = new AppSession(_server.Url);
        app.Click("CloseButton");
        AppSession.Until(() => app.Window("ATranslate") is null, "the popup to hide");

        using var second = app.Start();

        Assert.True(second.WaitForExit(TimeSpan.FromSeconds(20)));
        AppSession.Until(() => app.Window("ATranslate") is not null, "the popup of the first instance");
        Assert.Single(Process.GetProcessesByName("ATranslate"));
    }

    [Fact]
    public void AMovedPopupKeepsItsPlaceAndPinIsNotKept()
    {
        using var app = new AppSession(_server.Url);
        var start = app.Popup.BoundingRectangle;

        Mouse.Drag(new System.Drawing.Point(start.Left + 180, start.Top + 18), new System.Drawing.Point(start.Left - 120, start.Top - 82));
        Thread.Sleep(800);
        var moved = app.Popup.BoundingRectangle;
        Assert.NotEqual(start.Location, moved.Location);
        app.Click("PinButton");
        AppSession.Until(() => app.Popup.Patterns.Window.Pattern.IsTopmost, "pinned");

        using (var other = new Helper(() => Helper.Editor("other")))
        {
            Assert.True(app.Popup.Patterns.Window.Pattern.IsTopmost);
        }

        app.Restart();

        Assert.Equal(moved.Location, app.Popup.BoundingRectangle.Location);
        Assert.False(app.Popup.Patterns.Window.Pattern.IsTopmost);
    }

    [Theory]
    [InlineData("{\"version\":1,\"popupPosition\":{\"x\":90000,\"y\":90000}}")]
    [InlineData("{ damaged")]
    public void OffScreenOrDamagedChoicesStartWithDefaults(string content)
    {
        var folder = Directory.CreateTempSubdirectory("atranslate-e2e-").FullName;
        File.WriteAllText(Path.Combine(folder, "settings.json"), content);

        using var app = new AppSession(_server.Url, folder);

        var area = System.Windows.Forms.Screen.PrimaryScreen!.WorkingArea;
        Assert.InRange(area.Right - app.Popup.BoundingRectangle.Right, 0, 40);
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr window, int id);
}
