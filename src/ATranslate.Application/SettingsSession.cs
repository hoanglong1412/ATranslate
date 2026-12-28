using ATranslate.Domain;

namespace ATranslate.Application;

/// <summary>The settings in use. Every change is written at once.</summary>
public sealed class SettingsSession(ISettingsStore store)
{
    private AppSettings? _current;

    public AppSettings Current => _current ??= store.Load();

    public void Update(Func<AppSettings, AppSettings> change)
    {
        var next = change(Current);
        if (next == Current)
        {
            return;
        }

        _current = next;
        store.Save(next);
    }
}
