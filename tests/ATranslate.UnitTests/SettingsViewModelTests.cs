using ATranslate.Domain;
using ATranslate.Infrastructure.Engines;
using ATranslate.Services;
using ATranslate.ViewModels;

namespace ATranslate.UnitTests;

public sealed class SettingsViewModelTests : IDisposable
{
    private const int KeyT = 'T';
    private readonly string _engines = Path.GetTempFileName();
    private readonly Popup _popup = new();

    public SettingsViewModelTests() => File.WriteAllText(
        _engines,
        """
        [ {"id":"google","name":"Google Translate","class_handle":"Known","enabled":true},
          {"id":"gpt","name":"GPT","class_handle":"Known","enabled":false},
          {"id":"odd","name":"Odd","class_handle":"System.Diagnostics.Process","enabled":true} ]
        """);

    public void Dispose() => File.Delete(_engines);

    [Fact]
    public void DisabledAndUnknownEnginesCannotBeSelected()
    {
        var view = Create();

        Assert.Equal([true, false, false], view.Engines.Select(e => e.IsEnabled));
        Assert.True(view.Engines[0].IsSelected);
        view.Engines[1].IsSelected = true;
        Assert.Equal("google", _popup.Settings.Current.EngineId);
    }

    [Fact]
    public void ANewCombinationIsSavedAndInEffectAtOnce()
    {
        var view = Create();
        var chosen = new Hotkey(HotkeyModifiers.Control | HotkeyModifiers.Shift, KeyT);

        view.PickCommand.Execute(view.Fields[1]);
        Assert.Empty(_popup.Keys.Registered);
        view.Offer(chosen);

        Assert.Equal("Ctrl+Shift+T", view.Fields[1].Display);
        Assert.Equal(chosen, _popup.Store.Saved.SelectionHotkey);
        Assert.Equal(chosen, _popup.Keys.Registered[HotkeyAction.TranslateSelection]);
    }

    [Fact]
    public void AKeyWithoutCtrlAltOrWinIsRefused()
    {
        var view = Create();

        view.PickCommand.Execute(view.Fields[1]);
        view.Offer(new Hotkey(HotkeyModifiers.Shift, 'D'));

        Assert.Equal(DefaultHotkeys.For(HotkeyAction.TranslateSelection), view.Fields[1].Hotkey);
        Assert.Equal(Strings.Get("HotkeyNeedsModifier"), view.Message);
    }

    [Fact]
    public void ACombinationUsedTwiceNamesTheOtherAction()
    {
        var view = Create();

        view.PickCommand.Execute(view.Fields[1]);
        view.Offer(DefaultHotkeys.For(HotkeyAction.SelectRegion));

        Assert.Contains(Strings.ActionName(HotkeyAction.SelectRegion), view.Message);
        Assert.Equal(DefaultHotkeys.For(HotkeyAction.TranslateSelection), view.Fields[1].Hotkey);
    }

    [Fact]
    public void CancelKeepsThePreviousHotkeyAndRegistersAgain()
    {
        var view = Create();

        view.PickCommand.Execute(view.Fields[0]);
        view.CancelPick();

        Assert.Equal("Alt+Q", view.Fields[0].Display);
        Assert.Equal(3, _popup.Keys.Registered.Count);
    }

    [Fact]
    public void AChangeWhileInactiveIsUsedOnceActive()
    {
        _popup.Hotkeys.Toggle();
        var view = Create();
        var chosen = new Hotkey(HotkeyModifiers.Control, KeyT);

        view.PickCommand.Execute(view.Fields[2]);
        view.Offer(chosen);
        Assert.Single(_popup.Keys.Registered);
        _popup.Hotkeys.Toggle();

        Assert.Equal(chosen, _popup.Keys.Registered[HotkeyAction.SelectRegion]);
    }

    [Fact]
    public void RestoreBringsBackTheDefaultsAtOnce()
    {
        var view = Create();
        view.PickCommand.Execute(view.Fields[0]);
        view.Offer(new Hotkey(HotkeyModifiers.Control, KeyT));

        view.RestoreCommand.Execute(null);

        Assert.Equal(["Alt+Q", "Alt+D", "Alt+S"], view.Fields.Select(f => f.Display));
        Assert.Equal(DefaultHotkeys.For(HotkeyAction.ToggleActive), _popup.Keys.Registered[HotkeyAction.ToggleActive]);
    }

    private SettingsViewModel Create()
    {
        var factories = new Dictionary<string, Func<EngineDefinition, Application.ITranslationEngine>>
        {
            ["Known"] = _ => _popup.Engine,
        };
        return new SettingsViewModel(_popup.Settings, _popup.Hotkeys, new EngineCatalog(_engines, factories, _popup.Settings));
    }
}
