using ATranslate.Domain;

namespace ATranslate.Application;

/// <summary>Runs one translation at a time: a new request replaces the running one.</summary>
public sealed class TranslationCoordinator(ITranslationEngineSource engines, TimeSpan timeout)
{
    public const int MaximumLength = 5000;

    public static TimeSpan DefaultTimeout { get; } = TimeSpan.FromSeconds(10);

    private CancellationTokenSource? _running;

    /// <summary>Drops the running translation; its answer is ignored.</summary>
    public void Cancel()
    {
        _running?.Cancel();
        _running = null;
    }

    /// <summary>Returns null when a newer request or a cancel replaced this one, so its answer must be ignored.</summary>
    public async Task<TranslationOutcome?> TranslateAsync(string text, LanguagePair languages)
    {
        _running?.Cancel();
        var source = new CancellationTokenSource();
        _running = source;

        TranslationOutcome outcome;
        if (text.ReplaceLineEndings("\n").Length > MaximumLength)
        {
            outcome = TranslationOutcome.Failure(AppError.TextTooLong);
        }
        else
        {
            // The limit is enforced here as well as by cancellation, in case an engine ignores the token.
            using var timer = CancellationTokenSource.CreateLinkedTokenSource(source.Token);
            timer.CancelAfter(timeout);
            try
            {
                outcome = await engines.Current.TranslateAsync(text, languages, timer.Token).WaitAsync(timer.Token);
            }
            catch (OperationCanceledException)
            {
                outcome = TranslationOutcome.Failure(AppError.Timeout);
            }
        }

        var isLatest = ReferenceEquals(_running, source);
        if (isLatest)
        {
            _running = null;
        }

        source.Dispose();
        return isLatest ? outcome : null;
    }
}
