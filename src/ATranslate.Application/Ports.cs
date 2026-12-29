using ATranslate.Domain;

namespace ATranslate.Application;

public interface ITranslationEngine
{
    /// <summary>Translates text. Failures come back as a typed error; only cancellation throws.</summary>
    Task<TranslationOutcome> TranslateAsync(string text, LanguagePair languages, CancellationToken cancellationToken);
}

/// <summary>Gives the engine that is selected now.</summary>
public interface ITranslationEngineSource
{
    ITranslationEngine Current { get; }
}

public interface ISelectionReader
{
    Task<TextCapture> ReadAsync(CancellationToken cancellationToken);
}

/// <summary>A picture held in memory: 32-bit BGR pixels (the fourth byte is unused), row by row from the top.</summary>
public sealed record PixelImage(int Width, int Height, byte[] Pixels)
{
    public const int BytesPerPixel = 4;

    public int Stride => Width * BytesPerPixel;
}

/// <summary>Reads the text in a picture.</summary>
public interface IOcrEngine
{
    Task<TextCapture> RecognizeAsync(PixelImage picture, CancellationToken cancellationToken);
}

/// <summary>Lets the user pick a screen region and reads the text in it.</summary>
public interface IScreenTextReader
{
    bool IsSelecting { get; }

    Task<TextCapture> ReadAsync(CancellationToken cancellationToken);

    void Cancel();
}

public interface ISettingsStore
{
    /// <summary>Never throws: unreadable settings give the defaults.</summary>
    AppSettings Load();

    /// <summary>Returns false when the settings could not be written.</summary>
    bool Save(AppSettings settings);
}

public interface IHotkeyService
{
    event EventHandler<HotkeyAction>? Pressed;

    /// <summary>Returns false when Windows refuses the combination, usually because another app holds it.</summary>
    bool Register(HotkeyAction action, Hotkey hotkey);

    void Unregister(HotkeyAction action);
}
