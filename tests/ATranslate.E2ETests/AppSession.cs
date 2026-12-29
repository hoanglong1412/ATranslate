using System.Diagnostics;
using System.Text.Json.Nodes;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;

namespace ATranslate.E2ETests;

/// <summary>One run of the built app with its own data folder.</summary>
internal sealed class AppSession : IDisposable
{
    private static readonly TimeSpan _wait = TimeSpan.FromSeconds(20);

    private readonly UIA3Automation _automation = new();

    public AppSession(string? engineUrl = null, string? dataDirectory = null)
    {
        DataDirectory = dataDirectory ?? Directory.CreateTempSubdirectory("atranslate-e2e-").FullName;
        if (engineUrl is not null)
        {
            WriteEngines(engineUrl);
        }

        Process = Start();
        WaitForPopup();
    }

    public static string Executable { get; } = Path.Combine(AppContext.BaseDirectory, "ATranslate.exe");

    public string DataDirectory { get; }

    public Process Process { get; private set; }

    /// <summary>Looked up on every use: an element taken too early can stay incomplete.</summary>
    public Window Popup => Window("ATranslate") ?? throw new InvalidOperationException("The popup is not on screen.");

    public string SettingsFile => Path.Combine(DataDirectory, "settings.json");

    public string Input
    {
        get => Box("InputBox").Text;
        set => Box("InputBox").Text = value;
    }

    public string Output => Box("OutputBox").Text;

    /// <summary>False also while UI Automation does not yet offer the window pattern.</summary>
    public bool IsTopmost => Window("ATranslate")?.Patterns.Window.PatternOrDefault?.IsTopmost.ValueOrDefault == true;

    public string State => Element("StateText").Name;

    public string? Error => Window("ATranslate")?.FindFirstDescendant(c => c.ByAutomationId("ErrorText")) is { IsOffscreen: false } e ? e.Name : null;

    public bool TranslateEnabled => Element("TranslateButton").IsEnabled;

    public Process Start()
    {
        var process = Process.Start(new ProcessStartInfo(Executable, ["--data-dir", DataDirectory]) { UseShellExecute = false })!;
        return process;
    }

    public Window? Window(string title) =>
        _automation.GetDesktop()
            .FindAllChildren(c => c.ByProcessId(Process.Id))
            .Concat(_automation.GetDesktop().FindAllChildren().SelectMany(w => w.FindAllChildren(c => c.ByProcessId(Process.Id))))
            .FirstOrDefault(w => w.Properties.Name.ValueOrDefault == title)?
            .AsWindow();

    public IEnumerable<AutomationElement> Windows() => _automation.GetDesktop().FindAllChildren(c => c.ByProcessId(Process.Id));

    public AutomationElement Element(string id, AutomationElement? root = null)
    {
        try
        {
            return WaitFor(() => (root ?? Window("ATranslate"))?.FindFirstDescendant(c => c.ByAutomationId(id)), id);
        }
        catch (TimeoutException e)
        {
            var seen = string.Join(" | ", Windows().Select(w =>
                $"'{w.Properties.Name.ValueOrDefault}' {w.Properties.ClassName.ValueOrDefault} " +
                string.Join(",", w.FindAllDescendants().Select(d => d.Properties.AutomationId.ValueOrDefault))));
            throw new TimeoutException($"{e.Message}. Windows: {seen}", e);
        }
    }

    public void Click(string id, AutomationElement? root = null) => Element(id, root).AsButton().Invoke();

    public static void Press(VirtualKeyShort modifier, VirtualKeyShort key)
    {
        Keyboard.TypeSimultaneously(modifier, key);
        Thread.Sleep(300);
    }

    public static void AltD() => Press(VirtualKeyShort.ALT, VirtualKeyShort.KEY_D);

    public static void AltQ() => Press(VirtualKeyShort.ALT, VirtualKeyShort.KEY_Q);

    public static void AltS() => Press(VirtualKeyShort.ALT, VirtualKeyShort.KEY_S);

    public void Translate(string text)
    {
        Input = text;
        Click("TranslateButton");
    }

    public static T WaitFor<T>(Func<T?> find, string what, TimeSpan? timeout = null)
        where T : class
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < (timeout ?? _wait))
        {
            if (find() is { } found)
            {
                return found;
            }

            Thread.Sleep(100);
        }

        throw new TimeoutException("Timed out waiting for " + what);
    }

    public static void Until(Func<bool> condition, string what, TimeSpan? timeout = null) =>
        WaitFor(() => condition() ? "yes" : null, what, timeout);

    public void ExpectOutput(string text) => WaitFor(
        () => Output == text ? text : null, $"output '{text}' (output is '{Output}', input '{Input}', error '{Error}')");

    public void ExpectError(string error, TimeSpan? timeout = null) =>
        Until(() => Error == error, $"error '{error}' (now '{Error}')", timeout);

    /// <summary>Ends the app and starts it again with the same data folder.</summary>
    public void Restart()
    {
        Kill();
        Process = Start();
        WaitForPopup();
    }

    public void Screenshot(string name, AutomationElement? window = null)
    {
        var folder = Environment.GetEnvironmentVariable("ATRANSLATE_SHOTS") ?? Path.Combine(AppContext.BaseDirectory, "pictures");
        Directory.CreateDirectory(folder);
        Thread.Sleep(400);
        FlaUI.Core.Capturing.Capture.Element(window ?? Popup).ToFile(Path.Combine(folder, name + ".png"));
    }

    public void WriteSettings(Action<JsonObject> change)
    {
        var settings = File.Exists(SettingsFile) ? (JsonObject)JsonNode.Parse(File.ReadAllText(SettingsFile))! : [];
        settings["version"] ??= 1;
        change(settings);
        File.WriteAllText(SettingsFile, settings.ToJsonString());
    }

    public void Dispose()
    {
        Kill();
        _automation.Dispose();
    }

    /// <summary>The app is ready once the popup has its content.</summary>
    private void WaitForPopup() => WaitFor(
        () => Window("ATranslate")?.FindFirstDescendant(c => c.ByAutomationId("InputBox")), "the popup");

    private TextBox Box(string id) => Element(id).AsTextBox();

    private void Kill()
    {
        if (!Process.HasExited)
        {
            Process.Kill();
            Process.WaitForExit();
        }
    }

    private void WriteEngines(string url)
    {
        var shipped = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "engines.json")))!;
        shipped[0]!["options"]!["url"] = url;
        File.WriteAllText(Path.Combine(DataDirectory, "engines.json"), shipped.ToJsonString());
    }
}
