using System.Globalization;

namespace ATranslate.Domain;

/// <summary>Modifier keys. The values are the MOD_* flags of the Win32 RegisterHotKey function.</summary>
[Flags]
public enum HotkeyModifiers
{
    None = 0x0,
    Alt = 0x1,
    Control = 0x2,
    Shift = 0x4,
    Win = 0x8,
}

public enum HotkeyAction
{
    ToggleActive,
    TranslateSelection,
    SelectRegion,
}

/// <summary>A key combination. <see cref="Key"/> is a Win32 virtual-key code.</summary>
public sealed record Hotkey(HotkeyModifiers Modifiers, int Key)
{
    // Virtual-key codes (winuser.h).
    private const int Digit0 = 0x30;
    private const int Digit9 = 0x39;
    private const int LetterA = 0x41;
    private const int LetterZ = 0x5A;
    private const int F1 = 0x70;
    private const int F24 = 0x87;
    private const int Numpad0 = 0x60;
    private const int Numpad9 = 0x69;

    /// <summary>Shift, Ctrl, Alt (generic and left/right) and both Windows keys.</summary>
    private static readonly int[] _modifierKeys = [0x10, 0x11, 0x12, 0x5B, 0x5C, 0xA0, 0xA1, 0xA2, 0xA3, 0xA4, 0xA5];

    private static readonly Dictionary<int, string> _namedKeys = new()
    {
        [0x08] = "Backspace",
        [0x09] = "Tab",
        [0x0D] = "Enter",
        [0x13] = "Pause",
        [0x20] = "Space",
        [0x21] = "PageUp",
        [0x22] = "PageDown",
        [0x23] = "End",
        [0x24] = "Home",
        [0x25] = "Left",
        [0x26] = "Up",
        [0x27] = "Right",
        [0x28] = "Down",
        [0x2C] = "PrintScreen",
        [0x2D] = "Insert",
        [0x2E] = "Delete",
        [0xBA] = ";",
        [0xBB] = "=",
        [0xBC] = ",",
        [0xBD] = "-",
        [0xBE] = ".",
        [0xBF] = "/",
        [0xC0] = "`",
        [0xDB] = "[",
        [0xDC] = "\\",
        [0xDD] = "]",
        [0xDE] = "'",
    };

    /// <summary>A hotkey needs Ctrl, Alt or Win, and a key that is not itself a modifier.</summary>
    public bool IsValid =>
        (Modifiers & (HotkeyModifiers.Alt | HotkeyModifiers.Control | HotkeyModifiers.Win)) != 0
        && Key > 0
        && !IsModifierKey(Key);

    public static bool IsModifierKey(int key) => _modifierKeys.Contains(key);

    public override string ToString()
    {
        var parts = new List<string>();
        if (Modifiers.HasFlag(HotkeyModifiers.Control))
        {
            parts.Add("Ctrl");
        }

        if (Modifiers.HasFlag(HotkeyModifiers.Alt))
        {
            parts.Add("Alt");
        }

        if (Modifiers.HasFlag(HotkeyModifiers.Shift))
        {
            parts.Add("Shift");
        }

        if (Modifiers.HasFlag(HotkeyModifiers.Win))
        {
            parts.Add("Win");
        }

        parts.Add(KeyName(Key));
        return string.Join('+', parts);
    }

    private static string KeyName(int key) => key switch
    {
        >= Digit0 and <= Digit9 or >= LetterA and <= LetterZ => ((char)key).ToString(),
        >= F1 and <= F24 => "F" + (key - F1 + 1).ToString(CultureInfo.InvariantCulture),
        >= Numpad0 and <= Numpad9 => "Num" + (key - Numpad0).ToString(CultureInfo.InvariantCulture),
        _ => _namedKeys.TryGetValue(key, out var name) ? name : "Key" + key.ToString(CultureInfo.InvariantCulture),
    };
}

public static class DefaultHotkeys
{
    private const int KeyQ = 'Q';
    private const int KeyD = 'D';
    private const int KeyS = 'S';

    public static Hotkey For(HotkeyAction action) => action switch
    {
        HotkeyAction.ToggleActive => new Hotkey(HotkeyModifiers.Alt, KeyQ),
        HotkeyAction.TranslateSelection => new Hotkey(HotkeyModifiers.Alt, KeyD),
        HotkeyAction.SelectRegion => new Hotkey(HotkeyModifiers.Alt, KeyS),
        _ => throw new ArgumentOutOfRangeException(nameof(action)),
    };
}
