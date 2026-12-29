using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.ViewModels;

namespace ATranslate.UnitTests;

internal sealed class FakeStore : ISettingsStore
{
    public AppSettings Saved { get; set; } = new();

    public AppSettings Load() => Saved;

    public bool Save(AppSettings settings)
    {
        Saved = settings;
        return true;
    }
}

internal sealed class FakeHotkeyService : IHotkeyService
{
    public Dictionary<HotkeyAction, Hotkey> Registered { get; } = [];

    /// <summary>Combinations that another app is holding.</summary>
    public HashSet<Hotkey> Held { get; } = [];

    public event EventHandler<HotkeyAction>? Pressed;

    public bool Register(HotkeyAction action, Hotkey hotkey)
    {
        if (Held.Contains(hotkey))
        {
            return false;
        }

        Registered[action] = hotkey;
        return true;
    }

    public void Unregister(HotkeyAction action) => Registered.Remove(action);

    public void Press(HotkeyAction action) => Pressed?.Invoke(this, action);
}

/// <summary>An engine whose answers the test releases by hand.</summary>
internal sealed class FakeEngine : ITranslationEngine, ITranslationEngineSource
{
    public List<(string Text, LanguagePair Languages, TaskCompletionSource<TranslationOutcome> Answer)> Requests { get; } = [];

    /// <summary>When set, requests are answered at once.</summary>
    public Func<string, TranslationOutcome>? Reply { get; set; } = text => TranslationOutcome.Success("vi:" + text);

    public ITranslationEngine Current => this;

    public Task<TranslationOutcome> TranslateAsync(string text, LanguagePair languages, CancellationToken cancellationToken)
    {
        var answer = new TaskCompletionSource<TranslationOutcome>();
        Requests.Add((text, languages, answer));
        if (Reply is not null)
        {
            answer.SetResult(Reply(text));
        }

        return answer.Task;
    }
}

internal sealed class FakeSelectionReader : ISelectionReader
{
    public TextCapture Result { get; set; } = TextCapture.Found("selected");

    public Task<TextCapture> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(Result);
}

internal sealed class FakeScreenReader : IScreenTextReader
{
    public TextCapture Result { get; set; } = TextCapture.Found("from screen");

    public bool IsSelecting { get; set; }

    public int Cancellations { get; private set; }

    public Task<TextCapture> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(Result);

    public void Cancel() => Cancellations++;
}

internal sealed class Popup
{
    public Popup()
    {
        Settings = new SettingsSession(Store);
        Hotkeys = new HotkeyController(Keys, Settings);
        Coordinator = new TranslationCoordinator(Engine, TimeSpan.FromSeconds(10));
        ViewModel = new PopupViewModel(
            Settings,
            Hotkeys,
            Coordinator,
            new TranslateSelectionUseCase(Selection),
            new TranslateRegionUseCase(Screen),
            [new Language("en", "English"), new Language("vi", "Vietnamese"), new Language("fr", "French")]);
        ViewModel.ShowRequested += (_, _) => Shown++;
        Hotkeys.Start();
    }

    public FakeStore Store { get; } = new();

    public FakeHotkeyService Keys { get; } = new();

    public FakeEngine Engine { get; } = new();

    public FakeSelectionReader Selection { get; } = new();

    public FakeScreenReader Screen { get; } = new();

    public SettingsSession Settings { get; }

    public HotkeyController Hotkeys { get; }

    public TranslationCoordinator Coordinator { get; }

    public PopupViewModel ViewModel { get; }

    public int Shown { get; private set; }
}
