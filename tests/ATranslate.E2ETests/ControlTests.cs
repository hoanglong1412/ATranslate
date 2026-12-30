using System.Drawing;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;

namespace ATranslate.E2ETests;

/// <summary>The controls of the popup that no other test presses.</summary>
public sealed class ControlTests : IDisposable
{
    private readonly StubServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public void SwapAndCopyWork()
    {
        using var app = new AppSession(_server.Url);
        using var other = new Helper(() => new CopyForm());

        app.Input = "copy me";
        app.Click("CopySourceButton");
        AppSession.Until(() => other.Run(_ => System.Windows.Forms.Clipboard.GetText()) == "copy me", "the clipboard");

        app.Click("SwapButton");
        AppSession.Until(() => File.Exists(app.SettingsFile) && File.ReadAllText(app.SettingsFile).Contains("\"vi\""), "the swapped languages");
    }

    [Fact]
    public void TheSwitchTurnsTheAppOffAndOn()
    {
        using var app = new AppSession(_server.Url);

        app.Click("ActiveSwitch");
        AppSession.Until(() => app.State == "Inactive", "inactive");
        Assert.False(app.Element("RegionButton").IsEnabled);

        app.Click("ActiveSwitch");
        AppSession.Until(() => app.State == "Active", "active");
    }

    [Fact]
    public void TheRegionButtonSelectsAndEscBringsThePopupBack()
    {
        using var app = new AppSession(_server.Url);

        app.Click("RegionButton");
        AppSession.Until(() => app.Window("ATranslate") is null, "the popup to hide");
        Thread.Sleep(800);
        Keyboard.Press(VirtualKeyShort.ESCAPE);

        AppSession.Until(() => app.Window("ATranslate") is not null, "the popup to come back");
    }

    [Fact]
    public void TryAgainTranslatesOnceTheServiceAnswers()
    {
        _server.Mode = StubMode.Refuse;
        using var app = new AppSession(_server.Url);
        app.Translate("again");
        AppSession.Until(() => app.Error is not null, "the error");

        _server.Mode = StubMode.Echo;
        app.Click("RetryButton");

        app.ExpectOutput(StubServer.Prefix + "again");
    }

    [Fact]
    public void ThePopupCanBeResizedDownToItsMinimum()
    {
        using var app = new AppSession(_server.Url);
        var start = app.Popup.BoundingRectangle;

        // The bottom-right corner, inside the margin that holds the shadow.
        Mouse.Drag(new Point(start.Right - 14, start.Bottom - 14), new Point(start.Left + 50, start.Top + 50));
        Thread.Sleep(800);
        var small = app.Popup.BoundingRectangle;

        Assert.InRange(small.Width, 1, start.Width - 1);
        Assert.InRange(small.Height, 1, start.Height - 1);
        Assert.InRange(small.Width, start.Width * 0.9, start.Width);  // 472 of 512 units.
    }
}
