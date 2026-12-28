using System.Windows;
using System.Windows.Input;
using ATranslate.Domain;
using ATranslate.Services;
using ATranslate.ViewModels;

namespace ATranslate.Views;

public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;

    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        CloseButton.Click += (_, _) => Close();
        TitleBar.MouseLeftButtonDown += (_, _) => DragMove();
        Deactivated += (_, _) => _viewModel.CancelPick();
        Closed += (_, _) => _viewModel.CancelPick();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        NativeWindow.EnableBlur(this);
    }

    protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (_viewModel.Waiting is null)
        {
            return;
        }

        e.Handled = true;

        // With Alt held, WPF reports Key.System and puts the real key in SystemKey.
        var key = KeyInterop.VirtualKeyFromKey(e.Key == Key.System ? e.SystemKey : e.Key);
        if (Hotkey.IsModifierKey(key))
        {
            return;
        }

        var modifiers = Modifiers();
        if (e.Key == Key.Escape && modifiers == HotkeyModifiers.None)
        {
            _viewModel.CancelPick();
            return;
        }

        _viewModel.Offer(new Hotkey(modifiers, key));
    }

    private static HotkeyModifiers Modifiers()
    {
        var pressed = Keyboard.Modifiers;
        var result = HotkeyModifiers.None;
        if (pressed.HasFlag(ModifierKeys.Alt))
        {
            result |= HotkeyModifiers.Alt;
        }

        if (pressed.HasFlag(ModifierKeys.Control))
        {
            result |= HotkeyModifiers.Control;
        }

        if (pressed.HasFlag(ModifierKeys.Shift))
        {
            result |= HotkeyModifiers.Shift;
        }

        if (Keyboard.IsKeyDown(Key.LWin) || Keyboard.IsKeyDown(Key.RWin))
        {
            result |= HotkeyModifiers.Win;
        }

        return result;
    }
}
