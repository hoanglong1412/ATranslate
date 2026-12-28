using System.Security.Cryptography;
using System.Text;

namespace ATranslate.Services;

/// <summary>A named mutex marks the first instance; a named event asks it to show itself.</summary>
public sealed class SingleInstance : IDisposable
{
    private readonly Mutex _mutex;
    private readonly EventWaitHandle _show;
    private RegisteredWaitHandle? _wait;

    /// <summary>Instances are counted per data folder, so that tests do not collide with a real one.</summary>
    public SingleInstance(string dataDirectory)
    {
        var suffix = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(dataDirectory.ToUpperInvariant())));
        _mutex = new Mutex(true, "ATranslate.Instance." + suffix, out var createdNew);
        _show = new EventWaitHandle(false, EventResetMode.AutoReset, "ATranslate.Show." + suffix);
        IsFirst = createdNew;
    }

    public bool IsFirst { get; }

    public void Listen(Action show) =>
        _wait = ThreadPool.RegisterWaitForSingleObject(_show, (_, _) => show(), null, Timeout.Infinite, executeOnlyOnce: false);

    public void AskFirstToShow()
    {
        NativeWindow.AllowOtherProcessToTakeFocus();
        _show.Set();
    }

    public void Dispose()
    {
        _wait?.Unregister(null);
        _show.Dispose();
        _mutex.Dispose();
    }
}
