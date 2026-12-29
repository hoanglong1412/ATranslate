using ATranslate.Domain;

namespace ATranslate.Application;

/// <summary>Owns the active state and decides which hotkeys are registered.</summary>
public sealed class HotkeyController
{
    private readonly IHotkeyService _service;
    private readonly SettingsSession _settings;
    private readonly HashSet<HotkeyAction> _registered = [];
    private bool _capturing;

    public HotkeyController(IHotkeyService service, SettingsSession settings)
    {
        _service = service;
        _settings = settings;
        _service.Pressed += OnPressed;
    }

    public event EventHandler? ActiveChanged;

    /// <summary>Raised with the combinations that could not be registered.</summary>
    public event EventHandler<IReadOnlyList<Hotkey>>? RegistrationFailed;

    public event EventHandler? TranslateSelectionRequested;

    public event EventHandler? SelectRegionRequested;

    public bool IsActive { get; private set; } = true;

    /// <summary>While the settings screen is open the translation hotkeys do nothing.</summary>
    public bool IsSettingsOpen { get; set; }

    public void Start() => Apply();

    public void Toggle()
    {
        IsActive = !IsActive;
        Apply();
        ActiveChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Releases every hotkey so that a settings field can receive the key press.</summary>
    public void BeginCapture()
    {
        _capturing = true;
        ReleaseAll();
    }

    public void EndCapture()
    {
        if (!_capturing)
        {
            return;
        }

        _capturing = false;
        Apply();
    }

    /// <summary>Registers again after a hotkey was changed.</summary>
    public void Refresh()
    {
        if (_capturing)
        {
            return;
        }

        ReleaseAll();
        Apply();
    }

    public void ReleaseAll()
    {
        foreach (var action in _registered.ToList())
        {
            _service.Unregister(action);
            _registered.Remove(action);
        }
    }

    private void Apply()
    {
        var failed = new List<Hotkey>();
        foreach (var action in Enum.GetValues<HotkeyAction>())
        {
            var wanted = IsActive || action == HotkeyAction.ToggleActive;
            if (wanted && !_registered.Contains(action))
            {
                var hotkey = _settings.Current.HotkeyFor(action);
                if (_service.Register(action, hotkey))
                {
                    _registered.Add(action);
                }
                else
                {
                    failed.Add(hotkey);
                }
            }
            else if (!wanted && _registered.Remove(action))
            {
                _service.Unregister(action);
            }
        }

        if (failed.Count > 0)
        {
            RegistrationFailed?.Invoke(this, failed);
        }
    }

    private void OnPressed(object? sender, HotkeyAction action)
    {
        if (action == HotkeyAction.ToggleActive)
        {
            Toggle();
        }
        else if (IsActive && !IsSettingsOpen)
        {
            var handler = action == HotkeyAction.TranslateSelection ? TranslateSelectionRequested : SelectRegionRequested;
            handler?.Invoke(this, EventArgs.Empty);
        }
    }
}
