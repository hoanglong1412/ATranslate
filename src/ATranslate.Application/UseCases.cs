using ATranslate.Domain;

namespace ATranslate.Application;

/// <summary>Translates the text that is selected in the focused app.</summary>
public sealed class TranslateSelectionUseCase(ISelectionReader reader)
{
    private bool _reading;

    /// <summary>Returns <see cref="TextCapture.Cancelled"/> while an earlier read is still running.</summary>
    public async Task<TextCapture> ReadAsync()
    {
        if (_reading)
        {
            return TextCapture.Cancelled;
        }

        _reading = true;
        try
        {
            return await reader.ReadAsync(CancellationToken.None);
        }
        finally
        {
            _reading = false;
        }
    }
}

/// <summary>Translates the text in a screen region the user drags over.</summary>
public sealed class TranslateRegionUseCase(IScreenTextReader reader)
{
    public bool IsSelecting => reader.IsSelecting;

    public Task<TextCapture> ReadAsync() =>
        reader.IsSelecting ? Task.FromResult(TextCapture.Cancelled) : reader.ReadAsync(CancellationToken.None);

    public void Cancel() => reader.Cancel();
}
