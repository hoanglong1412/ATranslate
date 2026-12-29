using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Interop;
using ATranslate.Application;
using ATranslate.Domain;

namespace ATranslate.Infrastructure.Windows;

/// <summary>
/// Reads the selection of the focused app: first through UI Automation, which touches neither the keyboard
/// nor the clipboard, then with Ctrl+Insert. Ctrl+C is never sent because it stops programs in a terminal.
/// Call it on the UI thread.
/// </summary>
public sealed class SelectionReader(IElevationDetector elevation) : ISelectionReader, IDisposable
{
    private const uint KeyboardInputType = 1;  // INPUT_KEYBOARD
    private const uint ExtendedKey = 0x0001;   // KEYEVENTF_EXTENDEDKEY
    private const uint KeyUp = 0x0002;         // KEYEVENTF_KEYUP
    private const ushort ControlKey = 0x11;    // VK_CONTROL
    private const ushort InsertKey = 0x2D;     // VK_INSERT
    private const int KeyDownBit = 0x8000;     // Set by GetAsyncKeyState while a key is down.

    // VK_SHIFT, VK_CONTROL, VK_MENU (Alt), VK_LWIN, VK_RWIN.
    private static readonly ushort[] _modifiers = [0x10, 0x11, 0x12, 0x5B, 0x5C];

    private static readonly TimeSpan _automationTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan _releaseTimeout = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan _copyTimeout = TimeSpan.FromMilliseconds(600);
    private static readonly TimeSpan _poll = TimeSpan.FromMilliseconds(20);

    // Restoring the clipboard needs an owner window. WindowStyle 0 keeps it invisible.
    private readonly HwndSource _clipboardOwner = new(new HwndSourceParameters("ATranslate.Clipboard") { WindowStyle = 0 });

    public async Task<TextCapture> ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (elevation.IsFocusedAppOutOfReach())
            {
                return TextCapture.Failed(AppError.SourceAppIsAdministrator);
            }

            // UI Automation calls block while the other app answers, so keep them off the UI thread.
            var (supported, text) = await ReadWithAutomationAsync(cancellationToken);
            if (supported)
            {
                return Result(text);
            }

            return await ReadWithClipboardAsync(cancellationToken);
        }
        catch (Exception e) when (e is COMException or InvalidOperationException or ElementNotAvailableException)
        {
            return TextCapture.Failed(AppError.SelectionUnreadable);
        }
    }

    public void Dispose() => _clipboardOwner.Dispose();

    private static TextCapture Result(string? text) =>
        string.IsNullOrWhiteSpace(text)
            ? TextCapture.Failed(AppError.NoSelectedText)
            : TextCapture.Found(text.ReplaceLineEndings(Environment.NewLine));

    private static async Task<(bool Supported, string? Text)> ReadWithAutomationAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await Task.Run(ReadFocusedSelection, cancellationToken).WaitAsync(_automationTimeout, cancellationToken);
        }
        catch (Exception e) when (e is TimeoutException or COMException or InvalidOperationException
            or ElementNotAvailableException or ArgumentException)
        {
            return (false, null);
        }
    }

    private static (bool Supported, string? Text) ReadFocusedSelection()
    {
        var element = AutomationElement.FocusedElement;
        if (element is null || !element.TryGetCurrentPattern(TextPattern.Pattern, out var pattern))
        {
            return (false, null);
        }

        TextPatternRange[] ranges = ((TextPattern)pattern).GetSelection();
        return (true, string.Join(Environment.NewLine, ranges.Select(r => r.GetText(-1))));
    }

    private async Task<TextCapture> ReadWithClipboardAsync(CancellationToken cancellationToken)
    {
        await ReleaseModifiersAsync(cancellationToken);

        var owner = _clipboardOwner.Handle;
        var snapshot = ClipboardSnapshot.Take(owner);
        if (snapshot is null)
        {
            return TextCapture.Failed(AppError.SelectionUnreadable);
        }

        var before = NativeMethods.GetClipboardSequenceNumber();
        SendCopy();

        var deadline = DateTime.UtcNow + _copyTimeout;
        while (NativeMethods.GetClipboardSequenceNumber() == before)
        {
            if (DateTime.UtcNow > deadline)
            {
                // Nothing was copied, so the clipboard is as it was.
                return TextCapture.Failed(AppError.NoSelectedText);
            }

            await Task.Delay(_poll, cancellationToken);
        }

        // Some apps fill the clipboard in several steps.
        await Task.Delay(_poll * 3, cancellationToken);
        try
        {
            return Result(Clipboard.ContainsText() ? Clipboard.GetText() : null);
        }
        finally
        {
            snapshot.Restore(owner);
        }
    }

    // The user is still holding the hotkey; Ctrl+Insert would otherwise arrive as Alt+Ctrl+Insert.
    private static async Task ReleaseModifiersAsync(CancellationToken cancellationToken)
    {
        var deadline = DateTime.UtcNow + _releaseTimeout;
        while (DateTime.UtcNow < deadline && _modifiers.Any(IsDown))
        {
            await Task.Delay(_poll, cancellationToken);
        }

        foreach (var key in _modifiers.Where(IsDown))
        {
            Send(Key(key, KeyUp));
        }
    }

    private static bool IsDown(ushort key) => (NativeMethods.GetAsyncKeyState(key) & KeyDownBit) != 0;

    private static void SendCopy() => Send(
        Key(ControlKey, 0),
        Key(InsertKey, ExtendedKey),
        Key(InsertKey, ExtendedKey | KeyUp),
        Key(ControlKey, KeyUp));

    private static NativeMethods.Input Key(ushort key, uint flags) => new()
    {
        Type = KeyboardInputType,
        Keyboard = new NativeMethods.KeyboardInput { Key = key, Flags = flags },
    };

    private static void Send(params NativeMethods.Input[] inputs) =>
        NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<NativeMethods.Input>());
}
