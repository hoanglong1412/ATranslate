using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ATranslate.ViewModels;

public sealed partial class PopupViewModel : ObservableObject
{
    private const string MoonIcon = "IconMoon";
    private const string SunIcon = "IconSun";

    private readonly SettingsSession _settings;
    private readonly HotkeyController _hotkeys;
    private readonly TranslationCoordinator _coordinator;
    private readonly TranslateSelectionUseCase _selection;
    private readonly TranslateRegionUseCase _region;
    private readonly HeaderButton _pinButton;
    private readonly HeaderButton _themeButton;

    [ObservableProperty]
    private string _inputText = "";

    [ObservableProperty]
    private string _outputText = "";

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isBusy;

    /// <summary>True while the shown error is one that translating again may fix.</summary>
    [ObservableProperty]
    private bool _canRetry;

    [ObservableProperty]
    private bool _isPinned;

    public PopupViewModel(
        SettingsSession settings,
        HotkeyController hotkeys,
        TranslationCoordinator coordinator,
        TranslateSelectionUseCase selection,
        TranslateRegionUseCase region,
        IReadOnlyList<Language> languages)
    {
        _settings = settings;
        _hotkeys = hotkeys;
        _coordinator = coordinator;
        _selection = selection;
        _region = region;

        TargetLanguages = languages;
        SourceLanguages = [new Language(Language.AutoCode, Strings.Get("AutoDetect")), .. languages];

        TranslateCommand = new AsyncRelayCommand(TranslateInputAsync, () => IsActive, AsyncRelayCommandOptions.AllowConcurrentExecutions);

        SwapCommand = new AsyncRelayCommand(SwapAsync, () => IsActive && !IsBusy && SourceLanguage != Language.AutoCode);
        ToggleActiveCommand = new RelayCommand(hotkeys.Toggle);
        RegionCommand = new AsyncRelayCommand(TranslateRegionAsync, () => IsActive, AsyncRelayCommandOptions.AllowConcurrentExecutions);
        RetryCommand = new AsyncRelayCommand(TranslateInputAsync, () => IsActive, AsyncRelayCommandOptions.AllowConcurrentExecutions);

        _pinButton = new HeaderButton("PinButton", "IconPin", "Pin", new RelayCommand(() => IsPinned = !IsPinned));
        _themeButton = new HeaderButton("ThemeButton", IconFor(settings.Current.Theme), "Theme", new RelayCommand(SwitchTheme));
        var settingsButton = new HeaderButton(
            "SettingsButton", "IconSettings", "Settings", new RelayCommand(() => SettingsRequested?.Invoke(this, EventArgs.Empty)));
        HeaderButtons = [_pinButton, _themeButton, settingsButton];

        hotkeys.ActiveChanged += OnActiveChanged;
        hotkeys.TranslateSelectionRequested += async (_, _) => await TranslateSelectionAsync();
        hotkeys.SelectRegionRequested += async (_, _) => await TranslateRegionAsync();
    }

    /// <summary>A hotkey translation wants the popup in front.</summary>
    public event EventHandler? ShowRequested;

    public event EventHandler? SettingsRequested;

    public event EventHandler<AppTheme>? ThemeChanged;

    public IReadOnlyList<Language> SourceLanguages { get; }

    public IReadOnlyList<Language> TargetLanguages { get; }

    public IReadOnlyList<HeaderButton> HeaderButtons { get; }

    public IAsyncRelayCommand TranslateCommand { get; }

    public IAsyncRelayCommand SwapCommand { get; }

    public IRelayCommand ToggleActiveCommand { get; }

    public IAsyncRelayCommand RegionCommand { get; }

    public IAsyncRelayCommand RetryCommand { get; }

    public bool IsActive => _hotkeys.IsActive;

    public string StateText => Strings.Get(IsActive ? "StateActive" : "StateInactive");

    public string SourceLanguage
    {
        get => Known(SourceLanguages, _settings.Current.SourceLanguage, Language.DefaultSourceCode);
        set
        {
            if (value is not null)
            {
                _settings.Update(s => s with { SourceLanguage = value });
                OnPropertyChanged();
                SwapCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string TargetLanguage
    {
        get => Known(TargetLanguages, _settings.Current.TargetLanguage, Language.DefaultTargetCode);
        set
        {
            if (value is not null)
            {
                _settings.Update(s => s with { TargetLanguage = value });
                OnPropertyChanged();
            }
        }
    }

    public async Task TranslateSelectionAsync()
    {
        var capture = await _selection.ReadAsync();
        await AcceptAsync(capture);
    }

    public async Task TranslateRegionAsync()
    {
        var capture = await _region.ReadAsync();
        await AcceptAsync(capture);
    }

    private static string Known(IReadOnlyList<Language> languages, string code, string fallback) =>
        languages.Any(l => l.Code == code) ? code : fallback;

    private static string IconFor(AppTheme theme) => theme == AppTheme.Dark ? SunIcon : MoonIcon;

    // A translation and its error belong to the input, so they go when the input is emptied.
    partial void OnInputTextChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        _coordinator.Cancel();
        IsBusy = false;
        OutputText = "";
        ErrorMessage = null;
        CanRetry = false;
    }

    partial void OnIsPinnedChanged(bool value) => _pinButton.IsOn = value;

    partial void OnIsBusyChanged(bool value) => SwapCommand.NotifyCanExecuteChanged();

    private async Task AcceptAsync(TextCapture capture)
    {
        if (capture.Error is { } error)
        {
            CanRetry = false;
            ErrorMessage = Strings.For(error);
            ShowRequested?.Invoke(this, EventArgs.Empty);
        }
        else if (capture.Text is { } text)
        {
            InputText = text;
            ShowRequested?.Invoke(this, EventArgs.Empty);
            await TranslateAsync();
        }
    }

    private Task TranslateInputAsync() =>
        string.IsNullOrWhiteSpace(InputText) ? Task.CompletedTask : TranslateAsync();

    private async Task TranslateAsync()
    {
        ErrorMessage = null;
        CanRetry = false;
        IsBusy = true;
        var outcome = await _coordinator.TranslateAsync(InputText, new LanguagePair(SourceLanguage, TargetLanguage));
        if (outcome is null)
        {
            // A newer translation owns the popup now.
            return;
        }

        IsBusy = false;
        if (outcome.Error is { } error)
        {
            OutputText = "";
            CanRetry = error != AppError.TextTooLong;
            ErrorMessage = Strings.For(error);
        }
        else
        {
            OutputText = outcome.Text ?? "";
        }
    }

    private async Task SwapAsync()
    {
        var translation = OutputText;
        var (source, target) = (SourceLanguage, TargetLanguage);
        _settings.Update(s => s with { SourceLanguage = target, TargetLanguage = source });
        OnPropertyChanged(nameof(SourceLanguage));
        OnPropertyChanged(nameof(TargetLanguage));

        // Without a translation only the languages change, so that the typed text is kept.
        if (!string.IsNullOrWhiteSpace(translation))
        {
            InputText = translation;
            await TranslateAsync();
        }
    }

    private void SwitchTheme()
    {
        var theme = _settings.Current.Theme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
        _settings.Update(s => s with { Theme = theme });
        _themeButton.IconKey = IconFor(theme);
        ThemeChanged?.Invoke(this, theme);
    }

    private void OnActiveChanged(object? sender, EventArgs e)
    {
        if (!IsActive)
        {
            _region.Cancel();
        }

        OnPropertyChanged(nameof(IsActive));
        OnPropertyChanged(nameof(StateText));
        TranslateCommand.NotifyCanExecuteChanged();
        RegionCommand.NotifyCanExecuteChanged();
        RetryCommand.NotifyCanExecuteChanged();
        SwapCommand.NotifyCanExecuteChanged();
    }
}
