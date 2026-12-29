using System.Runtime.InteropServices;
using ATranslate.Domain;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace ATranslate.Services;

/// <summary>The tray icon, its menu and its notifications.</summary>
public sealed class TrayIcon : IDisposable
{
    private const int IconSize = 32;
    private const int NotificationMilliseconds = 5000;

    private readonly Forms.NotifyIcon _icon = new();
    private readonly Drawing.Icon _active = Draw(Drawing.Color.FromArgb(0x2F, 0x81, 0xF7));
    private readonly Drawing.Icon _inactive = Draw(Drawing.Color.FromArgb(0x80, 0x80, 0x80));

    public TrayIcon()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(Strings.Get("TrayShow"), null, (_, _) => ShowRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Strings.Get("TrayExit"), null, (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty));
        _icon.ContextMenuStrip = menu;
        _icon.DoubleClick += (_, _) => ShowRequested?.Invoke(this, EventArgs.Empty);
        SetActive(true);
        _icon.Visible = true;
    }

    public event EventHandler? ShowRequested;

    public event EventHandler? ExitRequested;

    public void SetActive(bool active)
    {
        _icon.Icon = active ? _active : _inactive;
        _icon.Text = $"{Strings.Get("AppName")} - {Strings.Get(active ? "StateActive" : "StateInactive")}";
    }

    public void NotifyRegistrationFailed(IReadOnlyList<Hotkey> hotkeys) => _icon.ShowBalloonTip(
        NotificationMilliseconds,
        Strings.Get("AppName"),
        Strings.Format("NotificationHotkeyFailed", string.Join(", ", hotkeys)),
        Forms.ToolTipIcon.Warning);

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
        _active.Dispose();
        _inactive.Dispose();
    }

    /// <summary>A round badge with the letter A, in the colour of the state.</summary>
    internal static Drawing.Icon Draw(Drawing.Color colour)
    {
        using var bitmap = DrawBitmap(colour);
        var handle = bitmap.GetHicon();
        try
        {
            using var borrowed = Drawing.Icon.FromHandle(handle);
            return (Drawing.Icon)borrowed.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static Drawing.Bitmap DrawBitmap(Drawing.Color colour)
    {
        var bitmap = new Drawing.Bitmap(IconSize, IconSize);
        using var graphics = Drawing.Graphics.FromImage(bitmap);
        graphics.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using var fill = new Drawing.SolidBrush(colour);
        graphics.FillEllipse(fill, 1, 1, IconSize - 2, IconSize - 2);
        using var font = new Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Pixel);
        using var format = new Drawing.StringFormat
        {
            Alignment = Drawing.StringAlignment.Center,
            LineAlignment = Drawing.StringAlignment.Center,
        };
        graphics.DrawString("A", font, Drawing.Brushes.White, new Drawing.RectangleF(0, 0, IconSize, IconSize), format);
        return bitmap;
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);
}
