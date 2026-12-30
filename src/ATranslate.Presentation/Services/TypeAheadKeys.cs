using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;

namespace ATranslate.Services;

/// <summary>
/// Keeps typed letters unchanged while a list that is searched by typing has the focus.
/// Vietnamese typing tools such as UniKey would turn "ger" into "gẻ" before the list sees it.
/// The low-level hook installed last is asked first, so the letter is taken before the tool sees it.
/// </summary>
internal sealed class TypeAheadKeys
{
    private const int LowLevelKeyboard = 13;    // WH_KEYBOARD_LL
    private const int KeyDown = 0x0100;         // WM_KEYDOWN
    private const uint AllThreads = 0;            // a low-level hook is not tied to one thread
    private const int FirstLetter = 'A';        // virtual key codes of A to Z equal the capital letters
    private const int LastLetter = 'Z';
    private const int Control = 0x11;           // VK_CONTROL
    private const int Alt = 0x12;               // VK_MENU
    private const int LeftWindows = 0x5B;       // VK_LWIN
    private const int RightWindows = 0x5C;      // VK_RWIN
    private const short Pressed = short.MinValue; // high bit of GetAsyncKeyState
    private static readonly IntPtr _handled = 1;  // any value but zero stops the key here

    private readonly UIElement _list;
    private readonly HookProcedure _procedure; // kept so that it is not collected while Windows holds it
    private IntPtr _hook;

    private TypeAheadKeys(UIElement list)
    {
        _list = list;
        _procedure = OnKey;
    }

    private delegate IntPtr HookProcedure(int code, IntPtr message, IntPtr data);

    public static void Attach(UIElement list)
    {
        var keys = new TypeAheadKeys(list);
        list.IsKeyboardFocusWithinChanged += (_, e) => keys.Listen((bool)e.NewValue);
    }

    private void Listen(bool listen)
    {
        if (listen && _hook == IntPtr.Zero)
        {
            _hook = SetWindowsHookEx(LowLevelKeyboard, _procedure, GetModuleHandle(null), AllThreads);
        }
        else if (!listen && _hook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hook);
            _hook = IntPtr.Zero;
        }
    }

    private IntPtr OnKey(int code, IntPtr message, IntPtr data)
    {
        // A negative code must be passed on untouched. The virtual key is the first field of the data.
        if (code >= 0 && message == KeyDown && IsOwnWindowInFront() && !IsShortcut())
        {
            var key = Marshal.ReadInt32(data);
            if (key is >= FirstLetter and <= LastLetter)
            {
                var letter = char.ToLowerInvariant((char)key).ToString();
                _list.Dispatcher.BeginInvoke(() => Type(letter));
                return _handled;
            }
        }

        return CallNextHookEx(_hook, code, message, data);
    }

    private static void Type(string letter)
    {
        if (Keyboard.FocusedElement is { } focused)
        {
            TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, focused, letter));
        }
    }

    // The hook sees the keys of every app; those of other apps are never touched.
    private static bool IsOwnWindowInFront()
    {
        _ = GetWindowThreadProcessId(GetForegroundWindow(), out var process);
        return process == Environment.ProcessId;
    }

    private static bool IsShortcut() => IsDown(Control) || IsDown(Alt) || IsDown(LeftWindows) || IsDown(RightWindows);

    private static bool IsDown(int key) => (GetAsyncKeyState(key) & Pressed) != 0;

    [DllImport("user32.dll")]
    private static extern IntPtr SetWindowsHookEx(int kind, HookProcedure procedure, IntPtr module, uint thread);

    [DllImport("user32.dll")]
    private static extern bool UnhookWindowsHookEx(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr message, IntPtr data);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int key);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out int process);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? name);
}
