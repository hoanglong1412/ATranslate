using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.Views;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace ATranslate.Services;

/// <summary>
/// Freezes the screens, lets the user drag a rectangle over the frozen picture and reads it with OCR.
/// The picture is only ever held in memory.
/// </summary>
public sealed class ScreenRegionReader(IOcrEngine ocr) : IScreenTextReader
{
    private TaskCompletionSource<PixelRect?>? _selection;

    /// <summary>The popup, which is kept out of the picture and hidden while the user selects.</summary>
    public Window? Popup { get; set; }

    public bool IsSelecting { get; private set; }

    public async Task<TextCapture> ReadAsync(CancellationToken cancellationToken)
    {
        IsSelecting = true;
        var popup = Popup;
        var wasVisible = popup?.IsVisible == true;
        try
        {
            HidePopup(popup, wasVisible, out var screens, out var picture);
            var area = await SelectAsync(screens, picture);
            if (area is not { } selected)
            {
                if (wasVisible && popup is not null)
                {
                    popup.Show();
                }

                return TextCapture.Cancelled;
            }

            var origin = PixelRect.Union(screens);
            var part = selected.Intersect(origin).Offset(-origin.X, -origin.Y);
            var cropped = new CroppedBitmap(picture, new Int32Rect(part.X, part.Y, part.Width, part.Height));
            return await RecognizeAsync(cropped, cancellationToken);
        }
        catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException)
        {
            return TextCapture.Failed(AppError.ScreenCaptureFailed);
        }
        finally
        {
            IsSelecting = false;
        }
    }

    public void Cancel() => _selection?.TrySetResult(null);

    private async Task<TextCapture> RecognizeAsync(BitmapSource picture, CancellationToken cancellationToken)
    {
        try
        {
            return await ocr.RecognizeAsync(ToPixelImage(picture), cancellationToken);
        }
        catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException
            or TypeLoadException or NotSupportedException or InvalidCastException)
        {
            return TextCapture.Failed(AppError.TextRecognitionFailed);
        }
    }

    private static PixelImage ToPixelImage(BitmapSource picture)
    {
        var source = new FormatConvertedBitmap(picture, PixelFormats.Bgr32, null, 0);
        var stride = source.PixelWidth * PixelImage.BytesPerPixel;
        var pixels = new byte[stride * source.PixelHeight];
        source.CopyPixels(pixels, stride, 0);
        return new PixelImage(source.PixelWidth, source.PixelHeight, pixels);
    }

    private static void HidePopup(Window? popup, bool wasVisible, out List<PixelRect> screens, out BitmapSource picture)
    {
        if (popup is not null && wasVisible)
        {
            // Excluded before hiding, so that a fading window cannot end up in the picture.
            NativeWindow.SetExcludedFromCapture(popup, true);
            popup.Hide();
            NativeWindow.WaitForDesktop();
        }

        try
        {
            screens = Forms.Screen.AllScreens
                .Select(s => new PixelRect(s.Bounds.X, s.Bounds.Y, s.Bounds.Width, s.Bounds.Height))
                .ToList();
            picture = Capture(PixelRect.Union(screens));
        }
        finally
        {
            if (popup is not null && wasVisible)
            {
                NativeWindow.SetExcludedFromCapture(popup, false);
            }
        }
    }

    private static BitmapSource Capture(PixelRect area)
    {
        using var bitmap = new Drawing.Bitmap(area.Width, area.Height);
        using (var graphics = Drawing.Graphics.FromImage(bitmap))
        {
            graphics.CopyFromScreen(area.X, area.Y, 0, 0, new Drawing.Size(area.Width, area.Height));
        }

        var handle = bitmap.GetHbitmap();
        try
        {
            var source = Imaging.CreateBitmapSourceFromHBitmap(handle, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            source.Freeze();
            return source;
        }
        finally
        {
            DeleteObject(handle);
        }
    }

    private async Task<PixelRect?> SelectAsync(IReadOnlyList<PixelRect> screens, BitmapSource picture)
    {
        var selection = new TaskCompletionSource<PixelRect?>();
        _selection = selection;
        var origin = PixelRect.Union(screens);
        var overlays = new List<RegionOverlayWindow>();
        try
        {
            foreach (var screen in screens)
            {
                var part = screen.Offset(-origin.X, -origin.Y);
                var frozen = new CroppedBitmap(picture, new Int32Rect(part.X, part.Y, part.Width, part.Height));
                var overlay = new RegionOverlayWindow(screen, frozen);
                overlay.SelectionChanged += (_, area) => overlays.ForEach(o => o.Draw(area));
                overlay.Completed += (_, area) => selection.TrySetResult(area);
                overlays.Add(overlay);
            }

            overlays.ForEach(o => o.Open());
            NativeWindow.BringToFront(overlays[0]);
            overlays[0].Activate();
            return await selection.Task;
        }
        finally
        {
            _selection = null;
            overlays.ForEach(o => o.Close());
        }
    }

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr handle);
}
