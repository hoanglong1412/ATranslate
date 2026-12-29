namespace ATranslate.Domain;

/// <summary>Every failure the user can be told about.</summary>
public enum AppError
{
    ServiceUnreachable,
    Timeout,
    Refused,
    InvalidResponse,
    TextTooLong,
    NoSelectedText,
    SourceAppIsAdministrator,
    SelectionUnreadable,
    OcrRecognizerMissing,
    NoTextRecognized,
    ScreenCaptureFailed,
    TextRecognitionFailed,
}

/// <summary>Result of obtaining text from another app or from the screen.</summary>
public sealed record TextCapture(string? Text, AppError? Error)
{
    /// <summary>The user left the capture: nothing to translate and nothing to report.</summary>
    public static TextCapture Cancelled { get; } = new(null, null);

    public static TextCapture Found(string text) => new(text, null);

    public static TextCapture Failed(AppError error) => new(null, error);
}

/// <summary>Answer of a translation engine: a translation or a typed error.</summary>
public sealed record TranslationOutcome(string? Text, AppError? Error)
{
    public static TranslationOutcome Success(string text) => new(text, null);

    public static TranslationOutcome Failure(AppError error) => new(null, error);
}
