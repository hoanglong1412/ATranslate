using System.Windows.Interop;
using ATranslate.Application;
using ATranslate.Domain;

namespace ATranslate.Infrastructure.Windows;

/// <summary>RegisterHotKey on a hidden window. Create and use it on the UI thread.</summary>
public sealed class GlobalHotkeyService : IHotkeyService, IDisposable
{
    private const int HotkeyMessage = 0x0312;  // WM_HOTKEY
    private const uint NoRepeat = 0x4000;      // MOD_NOREPEAT: holding the keys sends one message.
    private static readonly IntPtr _messageOnlyParent = new(-3);  // HWND_MESSAGE

    private readonly HwndSource _window;

    public GlobalHotkeyService()
    {
        _window = new HwndSource(new HwndSourceParameters("ATranslate.Hotkeys") { ParentWindow = _messageOnlyParent });
        _window.AddHook(Receive);
    }

    public event EventHandler<HotkeyAction>? Pressed;

    public bool Register(HotkeyAction action, Hotkey hotkey) =>
        NativeMethods.RegisterHotKey(_window.Handle, Id(action), (uint)hotkey.Modifiers | NoRepeat, (uint)hotkey.Key);

    public void Unregister(HotkeyAction action) => NativeMethods.UnregisterHotKey(_window.Handle, Id(action));

    public void Dispose()
    {
        foreach (var action in Enum.GetValues<HotkeyAction>())
        {
            Unregister(action);
        }

        _window.Dispose();
    }

    // Hotkey ids must be positive.
    private static int Id(HotkeyAction action) => (int)action + 1;

    private IntPtr Receive(IntPtr window, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == HotkeyMessage)
        {
            handled = true;
            Pressed?.Invoke(this, (HotkeyAction)(wParam.ToInt32() - 1));
        }

        return IntPtr.Zero;
    }
}
