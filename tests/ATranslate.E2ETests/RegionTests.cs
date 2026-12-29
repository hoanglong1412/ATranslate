using ATranslate.Infrastructure.Ocr;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;

namespace ATranslate.E2ETests;

public sealed class RegionTests : IDisposable
{
    private const string Overlay = "ATranslate region";

    private readonly StubServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public void TheOverlayCanBeLeftWithoutTranslating()
    {
        using var app = new AppSession(_server.Url);

        AppSession.AltS();
        AppSession.Until(() => app.Window(Overlay) is not null, "the overlay");
        Assert.Null(app.Window("ATranslate"));
        var overlays = app.Windows().Count();
        AppSession.AltS();
        Assert.Equal(overlays, app.Windows().Count());
        app.Screenshot("overlay", app.Window(Overlay));
        Keyboard.Type(VirtualKeyShort.ESCAPE);
        Closed(app);

        AppSession.AltS();
        AppSession.Until(() => app.Window(Overlay) is not null, "the overlay");
        Mouse.RightClick(new System.Drawing.Point(200, 200));
        Closed(app);

        AppSession.AltS();
        AppSession.Until(() => app.Window(Overlay) is not null, "the overlay");
        Mouse.LeftClick(new System.Drawing.Point(200, 200));
        Closed(app);

        AppSession.AltS();
        AppSession.Until(() => app.Window(Overlay) is not null, "the overlay");
        AppSession.AltQ();
        AppSession.Until(() => app.Window(Overlay) is null, "deactivation to cancel");
        Assert.Null(app.Error);
        Assert.Equal("", app.Input);
    }

    [SkippableFact]
    public void DraggingOverAPictureTranslatesItsLines()
    {
        Skip.IfNot(WindowsOcr.IsRecognizerInstalled, "The English OCR recognizer is not installed on this machine.");
        using var app = new AppSession(_server.Url);
        var pictures = Pictures();

        using (var picture = new Helper(() => Helper.Picture("The quick brown fox", "jumps over the dog")))
        {
            Drag(app, picture);
        }

        const string expected = "The quick brown fox\r\njumps over the dog";
        app.ExpectOutput(StubServer.Prefix + expected);
        Assert.Equal(expected, app.Input);
        Assert.Equal(pictures, Pictures());

        using (var blank = new Helper(() => Helper.Picture()))
        {
            Drag(app, blank);
        }

        app.ExpectError("No text was recognized.");
        Assert.Equal(expected, app.Input);
    }

    /// <summary>
    /// Uses Ctrl+Shift+S: Windows closes an open menu as soon as Alt goes down, before Alt+S is complete.
    /// </summary>
    [SkippableFact]
    public void AnOpenMenuStaysInTheFrozenPicture()
    {
        Skip.IfNot(WindowsOcr.IsRecognizerInstalled, "The English OCR recognizer is not installed on this machine.");
        var folder = Directory.CreateTempSubdirectory("atranslate-e2e-").FullName;
        File.WriteAllText(
            Path.Combine(folder, "settings.json"),
            """{"version":1,"regionHotkey":{"modifiers":"Control, Shift","key":83}}""");
        using var app = new AppSession(_server.Url, folder);
        using var helper = new Helper(() => Helper.Picture());
        var menu = helper.Run(form =>
        {
            var strip = new System.Windows.Forms.ContextMenuStrip
            {
                Font = new System.Drawing.Font("Segoe UI", 28),
                ShowImageMargin = false,
            };
            strip.Items.Add("Open the window");
            strip.Show(form, new System.Drawing.Point(60, 60));
            return strip;
        });
        var area = helper.Run(_ => menu.Bounds);

        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_S);
        DragOverlay(app, area);

        app.ExpectOutput(StubServer.Prefix + "Open the window");
        helper.Run(_ => menu.Dispose());
    }

    [SkippableFact]
    public void ThePopupIsNotInThePicture()
    {
        Skip.IfNot(WindowsOcr.IsRecognizerInstalled, "The English OCR recognizer is not installed on this machine.");
        using var app = new AppSession(_server.Url);
        var popup = app.Popup.BoundingRectangle;
        using var picture = new Helper(() => Helper.Picture("Under the popup"));
        picture.Run(f => f.Bounds = popup);
        app.Click("PinButton");
        AppSession.Until(() => app.Popup.Patterns.Window.Pattern.IsTopmost, "pinned");
        app.Input = "popup words";

        Drag(app, new System.Drawing.Rectangle(popup.Left + 10, popup.Top + 40, popup.Width - 20, popup.Height - 50));

        app.ExpectOutput(StubServer.Prefix + "Under the popup");
    }

    private static void Closed(AppSession app)
    {
        AppSession.Until(() => app.Window(Overlay) is null, "the overlay to close");
        AppSession.Until(() => app.Window("ATranslate") is not null, "the popup to return");
    }

    private static void Drag(AppSession app, Helper picture) =>
        Drag(app, picture.Run(f => f.RectangleToScreen(f.ClientRectangle)));

    private static void Drag(AppSession app, System.Drawing.Rectangle area)
    {
        AppSession.AltS();
        DragOverlay(app, area);
    }

    private static void DragOverlay(AppSession app, System.Drawing.Rectangle area)
    {
        AppSession.Until(() => app.Window(Overlay) is not null, "the overlay");
        Thread.Sleep(500);
        Mouse.Drag(
            new System.Drawing.Point(area.Left + 5, area.Top + 5),
            new System.Drawing.Point(area.Right - 5, area.Bottom - 5));
        AppSession.Until(() => app.Window(Overlay) is null, "the overlay to close");
    }

    /// <summary>Picture files in the places an app would write to.</summary>
    private static int Pictures() => new[] { Path.GetTempPath(), AppContext.BaseDirectory }
        .SelectMany(folder => new[] { "*.png", "*.bmp", "*.jpg" }.SelectMany(p => Directory.EnumerateFiles(folder, p)))
        .Count();
}
