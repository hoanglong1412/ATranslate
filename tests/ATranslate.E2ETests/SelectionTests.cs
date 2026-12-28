using System.Diagnostics;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using Forms = System.Windows.Forms;

namespace ATranslate.E2ETests;

public sealed class SelectionTests : IDisposable
{
    private const string NoSelection = "No selected text was found.";

    private readonly StubServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public void SelectedLinesAreTranslatedEvenWhenThePopupIsHidden()
    {
        using var app = new AppSession(_server.Url);
        app.Click("CloseButton");
        AppSession.Until(() => app.Window("ATranslate") is null, "the popup to hide");
        using var editor = new Helper(() => Helper.Editor("first line\r\nsecond line"));

        AppSession.AltD();

        AppSession.Until(() => app.Window("ATranslate") is not null, "the popup to show");
        app.ExpectOutput(StubServer.Prefix + "first line\r\nsecond line");
        Assert.Equal("first line\r\nsecond line", app.Input);
        Assert.Equal("first line\r\nsecond line", editor.Run(f => f.Controls[0].Text));
    }

    [Fact]
    public void WithoutATextPatternCtrlInsertIsUsedAndTheClipboardSurvives()
    {
        using var app = new AppSession(_server.Url);
        using var other = new Helper(() => new CopyForm { Selection = "copied by the app" });
        Helper.OnClipboardThread(() => Forms.Clipboard.SetText("what the user had"));

        AppSession.AltD();

        app.ExpectOutput(StubServer.Prefix + "copied by the app");
        Helper.OnClipboardThread(() => Assert.Equal("what the user had", Forms.Clipboard.GetText()));
        Assert.False(other.Run(f => ((CopyForm)f).ReceivedControlC));
    }

    [Fact]
    public void NothingSelectedKeepsBothBoxesAndACopiedImageSurvives()
    {
        using var app = new AppSession(_server.Url);
        app.Translate("before");
        app.ExpectOutput(StubServer.Prefix + "before");
        using var other = new Helper(() => new CopyForm());
        Helper.OnClipboardThread(() => Forms.Clipboard.SetImage(new System.Drawing.Bitmap(7, 5)));

        AppSession.AltD();

        app.ExpectError(NoSelection);
        Assert.Equal(("before", StubServer.Prefix + "before"), (app.Input, app.Output));
        Helper.OnClipboardThread(() => Assert.Equal(7, Forms.Clipboard.GetImage()!.Width));
    }

    [Fact]
    public void ARunningTerminalProgramKeepsRunning()
    {
        using var app = new AppSession(_server.Url);
        using var terminal = Process.Start(new ProcessStartInfo("cmd.exe", "/c ping -n 120 127.0.0.1") { UseShellExecute = true })!;
        try
        {
            Thread.Sleep(3000);

            AppSession.AltD();
            Thread.Sleep(3000);

            Assert.False(terminal.HasExited);
        }
        finally
        {
            terminal.Kill(entireProcessTree: true);
        }
    }

    [SkippableTheory]
    [InlineData("sample.txt", "plain text sample", "notepad.exe")]
    [InlineData("sample.md", "# markdown sample", "notepad.exe")]
    [InlineData("sample.html", "html sample paragraph", "msedge.exe")]
    public void TextSelectedInARealAppIsTranslated(string file, string content, string program)
    {
        using var app = new AppSession(_server.Url);
        var folder = Directory.CreateTempSubdirectory("atranslate-sample-").FullName;
        var path = Path.Combine(folder, file);
        var html = file.EndsWith(".html", StringComparison.Ordinal);
        File.WriteAllText(path, html ? $"<html><body><p>{content}</p></body></html>" : content);
        var executable = html
            ? @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
            : Path.Combine(Environment.SystemDirectory, program);
        Skip.IfNot(File.Exists(executable), program + " is not installed.");
        var arguments = html
            ? $"--user-data-dir=\"{folder}\\profile\" --no-first-run --no-default-browser-check --new-window \"{path}\""
            : $"\"{path}\"";

        using var process = Process.Start(executable, arguments);
        try
        {
            Thread.Sleep(html ? 8000 : 3000);
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
            Thread.Sleep(500);

            AppSession.AltD();

            app.ExpectOutput(StubServer.Prefix + content);
            Assert.Equal(html ? $"<html><body><p>{content}</p></body></html>" : content, File.ReadAllText(path));
        }
        finally
        {
            process.Kill(entireProcessTree: true);
        }
    }
}
