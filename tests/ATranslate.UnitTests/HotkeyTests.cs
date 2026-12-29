using ATranslate.Domain;

namespace ATranslate.UnitTests;

public class HotkeyTests
{
    private const int F8 = 0x77;

    [Fact]
    public void DefaultsAreAltQAltDAltS() =>
        Assert.Equal(["Alt+Q", "Alt+D", "Alt+S"], Enum.GetValues<HotkeyAction>().Select(a => DefaultHotkeys.For(a).ToString()));

    [Theory]
    [InlineData(HotkeyModifiers.None, F8, false)]
    [InlineData(HotkeyModifiers.Shift, 'D', false)]
    [InlineData(HotkeyModifiers.Control, 'D', true)]
    [InlineData(HotkeyModifiers.Alt, 'D', true)]
    [InlineData(HotkeyModifiers.Win, 'D', true)]
    public void CtrlAltOrWinIsRequired(HotkeyModifiers modifiers, int key, bool valid) =>
        Assert.Equal(valid, new Hotkey(modifiers, key).IsValid);

    [Fact]
    public void InactiveKeepsOnlyTheToggleRegistered()
    {
        var popup = new Popup();

        popup.Hotkeys.Toggle();
        Assert.Equal([HotkeyAction.ToggleActive], popup.Keys.Registered.Keys);

        popup.Hotkeys.Toggle();
        Assert.Equal(3, popup.Keys.Registered.Count);
    }

    [Fact]
    public void AKeyHeldByAnotherAppIsReportedKeptAndTheOthersWork()
    {
        var popup = new Popup();
        var reported = new List<Hotkey>();
        popup.Hotkeys.RegistrationFailed += (_, failed) => reported.AddRange(failed);
        var held = DefaultHotkeys.For(HotkeyAction.TranslateSelection);
        popup.Keys.Held.Add(held);

        popup.Hotkeys.Refresh();

        Assert.Equal([held], reported);
        Assert.Equal(held, popup.Settings.Current.SelectionHotkey);
        Assert.Equal(2, popup.Keys.Registered.Count);
    }

    [Fact]
    public void TranslationHotkeysAreIgnoredWhileSettingsIsOpen()
    {
        var popup = new Popup();
        popup.Hotkeys.IsSettingsOpen = true;

        popup.Keys.Press(HotkeyAction.TranslateSelection);
        popup.Keys.Press(HotkeyAction.SelectRegion);

        Assert.Empty(popup.Engine.Requests);
    }
}
