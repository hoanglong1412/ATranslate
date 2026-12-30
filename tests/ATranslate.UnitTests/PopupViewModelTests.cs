using ATranslate.Domain;
using ATranslate.Services;

namespace ATranslate.UnitTests;

public class PopupViewModelTests
{
    [Fact]
    public async Task TranslatePutsTheTranslationOfTheInputInTheOutput()
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "Good morning";

        await popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        Assert.Equal("vi:Good morning", popup.ViewModel.OutputText);
        Assert.Equal(LanguagePair.Default, popup.Engine.Requests.Single().Languages);
    }

    [Fact]
    public async Task EmptyInputDoesNothing()
    {
        var popup = new Popup();

        await popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        Assert.Empty(popup.Engine.Requests);
        Assert.Null(popup.ViewModel.ErrorMessage);
    }

    [Fact]
    public async Task BusyWhileTranslatingAndNotAfter()
    {
        var popup = new Popup();
        popup.Engine.Reply = null;
        popup.ViewModel.InputText = "a";

        var running = popup.ViewModel.TranslateCommand.ExecuteAsync(null);
        Assert.True(popup.ViewModel.IsBusy);
        popup.Engine.Requests[0].Answer.SetResult(TranslationOutcome.Failure(AppError.Refused));
        await running;

        Assert.False(popup.ViewModel.IsBusy);
    }

    [Fact]
    public async Task FailureKeepsInputClearsOutputAndRetryWorks()
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "a";
        popup.ViewModel.OutputText = "old";
        popup.Engine.Reply = _ => TranslationOutcome.Failure(AppError.ServiceUnreachable);

        await popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        Assert.Equal("a", popup.ViewModel.InputText);
        Assert.Equal("", popup.ViewModel.OutputText);
        Assert.Equal(Strings.For(AppError.ServiceUnreachable), popup.ViewModel.ErrorMessage);

        popup.Engine.Reply = text => TranslationOutcome.Success("ok " + text);
        await popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        Assert.Equal("ok a", popup.ViewModel.OutputText);
        Assert.Null(popup.ViewModel.ErrorMessage);
    }

    [Fact]
    public async Task LateAnswerOfAnOlderRequestIsIgnored()
    {
        var popup = new Popup();
        popup.Engine.Reply = null;
        popup.ViewModel.InputText = "first";
        var first = popup.ViewModel.TranslateCommand.ExecuteAsync(null);
        popup.ViewModel.InputText = "second";
        var second = popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        popup.Engine.Requests[1].Answer.SetResult(TranslationOutcome.Success("2"));
        await second;
        popup.Engine.Requests[0].Answer.TrySetResult(TranslationOutcome.Success("1"));
        await first;

        Assert.Equal("2", popup.ViewModel.OutputText);
        Assert.False(popup.ViewModel.IsBusy);
    }

    [Fact]
    public void SelectionHotkeyFillsTheInputShowsThePopupAndTranslates()
    {
        var popup = new Popup();

        popup.Keys.Press(HotkeyAction.TranslateSelection);

        Assert.Equal("selected", popup.ViewModel.InputText);
        Assert.Equal("vi:selected", popup.ViewModel.OutputText);
        Assert.Equal(1, popup.Shown);
    }

    [Theory]
    [InlineData(AppError.NoSelectedText)]
    [InlineData(AppError.SourceAppIsAdministrator)]
    [InlineData(AppError.SelectionUnreadable)]
    public async Task SelectionFailureShowsTheErrorAndKeepsBothBoxes(AppError error)
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "in";
        popup.ViewModel.OutputText = "out";
        popup.Selection.Result = TextCapture.Failed(error);

        await popup.ViewModel.TranslateSelectionAsync();

        Assert.Equal(Strings.For(error), popup.ViewModel.ErrorMessage);
        Assert.Equal(("in", "out"), (popup.ViewModel.InputText, popup.ViewModel.OutputText));
        Assert.Equal(1, popup.Shown);
        Assert.Empty(popup.Engine.Requests);
    }

    [Fact]
    public async Task CancelledRegionChangesNothing()
    {
        var popup = new Popup();
        popup.Screen.Result = TextCapture.Cancelled;

        await popup.ViewModel.TranslateRegionAsync();

        Assert.Equal(0, popup.Shown);
        Assert.Null(popup.ViewModel.ErrorMessage);
        Assert.Empty(popup.Engine.Requests);
    }

    [Fact]
    public void RegionHotkeyTranslatesTheRecognizedTextWithTheChosenLanguages()
    {
        var popup = new Popup();
        popup.ViewModel.SourceLanguage = "fr";

        popup.Keys.Press(HotkeyAction.SelectRegion);

        Assert.Equal("from screen", popup.ViewModel.InputText);
        Assert.Equal("fr", popup.Engine.Requests.Single().Languages.Source);
        Assert.Equal("fr", popup.Store.Saved.SourceLanguage);
    }

    [Fact]
    public void DeactivatingDisablesTranslateAndCancelsTheRegion()
    {
        var popup = new Popup();

        popup.Keys.Press(HotkeyAction.ToggleActive);

        Assert.False(popup.ViewModel.TranslateCommand.CanExecute(null));
        Assert.Equal(Strings.Get("StateInactive"), popup.ViewModel.StateText);
        Assert.Equal(1, popup.Screen.Cancellations);
    }

    [Fact]
    public async Task ARunningTranslationStillFinishesAfterDeactivating()
    {
        var popup = new Popup();
        popup.Engine.Reply = null;
        popup.ViewModel.InputText = "a";
        var running = popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        popup.Keys.Press(HotkeyAction.ToggleActive);
        popup.Engine.Requests[0].Answer.SetResult(TranslationOutcome.Success("done"));
        await running;

        Assert.Equal("done", popup.ViewModel.OutputText);
    }

    [Fact]
    public void HeaderButtonsComeFromAListAndTheThemeIsSaved()
    {
        var popup = new Popup();

        Assert.Equal(["PinButton", "ThemeButton", "SettingsButton"], popup.ViewModel.HeaderButtons.Select(b => b.Id));
        popup.ViewModel.HeaderButtons[1].Command.Execute(null);

        Assert.Equal(AppTheme.Light, popup.Store.Saved.Theme);
    }

    [Fact]
    public void SwapExchangesTheLanguagesButNotWithAutoDetect()
    {
        var popup = new Popup();

        popup.ViewModel.SwapCommand.Execute(null);

        Assert.Equal(("vi", "en"), (popup.ViewModel.SourceLanguage, popup.ViewModel.TargetLanguage));
        Assert.Equal("vi", popup.Store.Saved.SourceLanguage);

        popup.ViewModel.SourceLanguage = Language.AutoCode;

        Assert.False(popup.ViewModel.SwapCommand.CanExecute(null));
    }

    [Theory]
    [InlineData(AppError.ServiceUnreachable, true)]
    [InlineData(AppError.TextTooLong, false)]
    public async Task RetryIsOfferedOnlyWhenTranslatingAgainCanHelp(AppError error, bool offered)
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "a";
        popup.Engine.Reply = _ => TranslationOutcome.Failure(error);

        await popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        Assert.Equal(offered, popup.ViewModel.CanRetry);
    }

    [Fact]
    public async Task ACaptureErrorOffersNoRetry()
    {
        var popup = new Popup();
        popup.Selection.Result = TextCapture.Failed(AppError.NoSelectedText);

        await popup.ViewModel.TranslateSelectionAsync();

        Assert.False(popup.ViewModel.CanRetry);
    }

    [Fact]
    public void TheSwitchTurnsTheAppOffAndOn()
    {
        var popup = new Popup();

        popup.ViewModel.ToggleActiveCommand.Execute(null);

        Assert.False(popup.ViewModel.IsActive);
        Assert.False(popup.ViewModel.RegionCommand.CanExecute(null));

        popup.ViewModel.ToggleActiveCommand.Execute(null);

        Assert.True(popup.ViewModel.IsActive);
    }

    [Fact]
    public async Task SwapExchangesTheLanguagesAndTranslatesTheTranslation()
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "a";
        popup.ViewModel.OutputText = "b";

        await popup.ViewModel.SwapCommand.ExecuteAsync(null);

        var swapped = new LanguagePair("vi", "en");
        Assert.Equal("b", popup.ViewModel.InputText);
        Assert.Equal("vi:b", popup.ViewModel.OutputText);
        Assert.Equal(swapped, popup.Engine.Requests.Single().Languages);
        Assert.Equal(("vi", "en"), (popup.Store.Saved.SourceLanguage, popup.Store.Saved.TargetLanguage));
    }

    [Fact]
    public async Task SwapWithoutATranslationKeepsTheInput()
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "a";

        await popup.ViewModel.SwapCommand.ExecuteAsync(null);

        Assert.Equal("a", popup.ViewModel.InputText);
        Assert.Equal("vi", popup.ViewModel.SourceLanguage);
        Assert.Empty(popup.Engine.Requests);
    }

    [Fact]
    public async Task SwapIsDisabledForAutoDetectWhileBusyAndWhileInactive()
    {
        var popup = new Popup();
        popup.ViewModel.SourceLanguage = Language.AutoCode;
        Assert.False(popup.ViewModel.SwapCommand.CanExecute(null));

        popup.ViewModel.SourceLanguage = "en";
        popup.Engine.Reply = null;
        popup.ViewModel.InputText = "a";
        var running = popup.ViewModel.TranslateCommand.ExecuteAsync(null);
        Assert.False(popup.ViewModel.SwapCommand.CanExecute(null));

        popup.Engine.Requests[0].Answer.SetResult(TranslationOutcome.Success("b"));
        await running;
        Assert.True(popup.ViewModel.SwapCommand.CanExecute(null));

        popup.Keys.Press(HotkeyAction.ToggleActive);
        Assert.False(popup.ViewModel.SwapCommand.CanExecute(null));
    }


    [Fact]
    public async Task EmptyingTheInputClearsTheOutputAndTheError()
    {
        var popup = new Popup();
        popup.ViewModel.InputText = "a";
        popup.Engine.Reply = _ => TranslationOutcome.Failure(AppError.Timeout);
        await popup.ViewModel.TranslateCommand.ExecuteAsync(null);
        popup.ViewModel.OutputText = "old";

        popup.ViewModel.InputText = "";

        Assert.Equal("", popup.ViewModel.OutputText);
        Assert.Null(popup.ViewModel.ErrorMessage);
        Assert.False(popup.ViewModel.CanRetry);
    }

    [Fact]
    public async Task EmptyingTheInputDropsTheRunningTranslation()
    {
        var popup = new Popup();
        popup.Engine.Reply = null;
        popup.ViewModel.InputText = "a";
        var running = popup.ViewModel.TranslateCommand.ExecuteAsync(null);

        popup.ViewModel.InputText = "";
        popup.Engine.Requests[0].Answer.TrySetResult(TranslationOutcome.Success("late"));
        await running;

        Assert.Equal("", popup.ViewModel.OutputText);
        Assert.Null(popup.ViewModel.ErrorMessage);
        Assert.False(popup.ViewModel.IsBusy);
    }
}
