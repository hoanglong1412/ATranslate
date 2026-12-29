using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using ATranslate.Domain;

namespace ATranslate.Services;

/// <summary>Window functions that WPF does not offer.</summary>
internal static class NativeWindow
{
    private const uint NoSize = 0x0001;            // SWP_NOSIZE
    private const uint NoZOrder = 0x0004;          // SWP_NOZORDER
    private const uint NoActivate = 0x0010;        // SWP_NOACTIVATE
    private const uint ExcludeFromCapture = 0x11;  // WDA_EXCLUDEFROMCAPTURE
    private const uint CaptureNormally = 0x0;      // WDA_NONE
    private const int AnyProcess = -1;             // ASFW_ANY

    public static IntPtr Handle(Window window) => new WindowInteropHelper(window).EnsureHandle();

    public static PixelRect Bounds(Window window)
    {
        GetWindowRect(Handle(window), out var r);
        return new PixelRect(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
    }

    public static void Move(Window window, ScreenPoint position) =>
        SetWindowPos(Handle(window), IntPtr.Zero, position.X, position.Y, 0, 0, NoSize | NoZOrder | NoActivate);

    public static void Cover(Window window, PixelRect area) =>
        SetWindowPos(Handle(window), IntPtr.Zero, area.X, area.Y, area.Width, area.Height, NoZOrder);

    public static void BringToFront(Window window) => SetForegroundWindow(Handle(window));

    public static void SetExcludedFromCapture(Window window, bool excluded) =>
        SetWindowDisplayAffinity(Handle(window), excluded ? ExcludeFromCapture : CaptureNormally);

    /// <summary>Waits until the desktop has drawn the latest window changes.</summary>
    public static void WaitForDesktop() => _ = DwmFlush();

    public static void AllowOtherProcessToTakeFocus() => AllowSetForegroundWindow(AnyProcess);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr window, out Rect rect);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr window);

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int processId);

    [DllImport("user32.dll")]
    private static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);

    [DllImport("dwmapi.dll")]
    private static extern int DwmFlush();

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
