using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.Infrastructure.Engines;
using ATranslate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ATranslate.ViewModels;

public sealed partial class EngineItem(EngineDefinition definition, bool isSelected, Action<string> select) : ObservableObject
{
    public string Id => definition.Id;

    public string Name => definition.Name;

    public string IconKey => definition.Icon;

    public bool IsEnabled => definition.Enabled;

    [ObservableProperty]
    private bool _isSelected = isSelected;

    partial void OnIsSelectedChanged(bool value)
    {
        if (value && IsEnabled)
        {
            select(Id);
        }
    }
}

public sealed partial class HotkeyField(HotkeyAction action, Hotkey hotkey) : ObservableObject
{
    public HotkeyAction Action { get; } = action;

    public string Label { get; } = Strings.ActionName(action);

    /// <summary>Automation id of the field.</summary>
    public string Id => Action + "Field";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Display))]
    private Hotkey _hotkey = hotkey;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Display))]
    private bool _isWaiting;

    public string Display => IsWaiting ? Strings.Get("HotkeyWaiting") : Hotkey.ToString();
}

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsSession _settings;
    private readonly HotkeyController _hotkeys;

    [ObservableProperty]
    private string? _message;

    public SettingsViewModel(SettingsSession settings, HotkeyController hotkeys, EngineCatalog catalog)
    {
        _settings = settings;
        _hotkeys = hotkeys;
        var selected = catalog.Selected?.Id;
        Engines = catalog.Engines
            .Select(e => new EngineItem(e, e.Id == selected, id => settings.Update(s => s with { EngineId = id })))
            .ToList();
        Fields = Enum.GetValues<HotkeyAction>()
            .Select(a => new HotkeyField(a, settings.Current.HotkeyFor(a)))
            .ToList();
    }

    public IReadOnlyList<EngineItem> Engines { get; }

    public IReadOnlyList<HotkeyField> Fields { get; }

    public HotkeyField? Waiting => Fields.FirstOrDefault(f => f.IsWaiting);

    /// <summary>Starts waiting for a new combination. Hotkeys are released so that the field gets the keys.</summary>
    [RelayCommand]
    private void Pick(HotkeyField field)
    {
        foreach (var other in Fields)
        {
            other.IsWaiting = ReferenceEquals(other, field);
        }

        Message = null;
        _hotkeys.BeginCapture();
    }

    public void CancelPick()
    {
        foreach (var field in Fields)
        {
            field.IsWaiting = false;
        }

        _hotkeys.EndCapture();
    }

    /// <summary>Takes the combination pressed while a field is waiting.</summary>
    public void Offer(Hotkey hotkey)
    {
        var field = Waiting;
        if (field is null)
        {
            return;
        }

        var other = Fields.FirstOrDefault(f => f != field && f.Hotkey == hotkey);
        if (!hotkey.IsValid)
        {
            Message = Strings.Get("HotkeyNeedsModifier");
        }
        else if (other is not null)
        {
            Message = Strings.Format("HotkeyInUse", hotkey.ToString(), other.Label);
        }
        else
        {
            field.Hotkey = hotkey;
            _settings.Update(s => s.WithHotkey(field.Action, hotkey));
        }

        CancelPick();
    }

    [RelayCommand]
    private void Restore()
    {
        CancelPick();
        foreach (var field in Fields)
        {
            field.Hotkey = DefaultHotkeys.For(field.Action);
            _settings.Update(s => s.WithHotkey(field.Action, field.Hotkey));
        }

        Message = null;
        _hotkeys.Refresh();
    }
}
