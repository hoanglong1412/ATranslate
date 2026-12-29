namespace ATranslate.E2ETests;

public sealed class TranslationTests : IDisposable
{
    private const string TwoLines = "Good morning\r\nSee you soon";

    private readonly StubServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public void StartsEmptyAndActiveAtTheBottomRight()
    {
        using var app = new AppSession(_server.Url);

        Assert.Equal(("", ""), (app.Input, app.Output));
        Assert.Equal("Active", app.State);
        Assert.Null(app.Error);
        Assert.Single(app.Windows());
        var area = System.Windows.Forms.Screen.PrimaryScreen!.WorkingArea;
        AppSession.Until(
            () => app.Popup.BoundingRectangle is var b && area.Right - b.Right is >= 0 and <= 40 && area.Bottom - b.Bottom is >= 0 and <= 40,
            $"the popup at the bottom right of {area} (it is at {app.Popup.BoundingRectangle})");
        app.Screenshot("dark-empty");
    }

    [Fact]
    public void TypedLinesAreTranslatedAndEmptyInputDoesNothing()
    {
        using var app = new AppSession(_server.Url);

        app.Click("TranslateButton");
        Thread.Sleep(500);
        Assert.Equal(("", null), (app.Output, app.Error));

        app.Translate(TwoLines);

        app.ExpectOutput(StubServer.Prefix + TwoLines);
        app.Screenshot("dark-translated");
        app.Click("ThemeButton");
        app.Screenshot("light-translated");
    }

    [Fact]
    public void RefusalDelayAndRetry()
    {
        using var app = new AppSession(_server.Url);
        _server.Mode = StubMode.Refuse;

        app.Translate("hello");

        app.ExpectError("Google refused the request. Try again later.");
        Assert.Equal(("hello", ""), (app.Input, app.Output));
        app.Screenshot("dark-error");

        _server.Mode = StubMode.Delay;
        app.Click("TranslateButton");
        AppSession.Until(() => app.Error is null, "the error box to clear");
        app.Screenshot("dark-busy");
        app.ExpectError("The request timed out.", TimeSpan.FromSeconds(15));

        _server.Mode = StubMode.Echo;
        app.Click("TranslateButton");
        app.ExpectOutput(StubServer.Prefix + "hello");
        Assert.Null(app.Error);
    }

    [Fact]
    public void AClosedPortAndATooLongTextAreReported()
    {
        using var app = new AppSession($"http://localhost:{StubServer.FreePort()}/t");

        app.Translate("hello");
        app.ExpectError("The translation service cannot be reached.");

        var tooLong = new string('a', 5001);
        app.Translate(tooLong);
        app.ExpectError("The text is longer than the limit of 5000 characters.");
        Assert.Equal(tooLong, app.Input);
    }

    [SkippableFact]
    public void LiveGoogleTranslatesTwoLinesAndDetectsFrench()
    {
        Skip.IfNot(Environment.GetEnvironmentVariable("ATRANSLATE_LIVE") == "1", "Runs only with test.e2e.ps1 -Live.");
        using var app = new AppSession();

        app.Translate("Good morning\r\nThank you very much");

        AppSession.Until(() => app.Output.Length > 0 || app.Error is not null, "an answer from Google");
        Assert.Null(app.Error);
        Assert.Equal(2, app.Output.Split("\r\n").Length);
        Assert.Contains("Chào", app.Output, StringComparison.OrdinalIgnoreCase);

        app.WriteSettings(s => (s["sourceLanguage"], s["targetLanguage"]) = ("auto", "en"));
        app.Restart();
        app.Translate("Bonjour tout le monde");

        AppSession.Until(() => app.Output.Length > 0 || app.Error is not null, "an answer from Google");
        Assert.Null(app.Error);
        Assert.Contains("everyone", app.Output, StringComparison.OrdinalIgnoreCase);
    }
}
