using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATranslate.Domain;
using ATranslate.Services;
using Forms = System.Windows.Forms;

namespace ATranslate.Views;

/// <summary>The frozen picture of one screen. All overlays share one selection in physical pixels.</summary>
public partial class RegionOverlayWindow : Window
{
    private readonly PixelRect _screen;
    private (int X, int Y)? _start;

    public RegionOverlayWindow(PixelRect screen, BitmapSource picture)
    {
        InitializeComponent();
        _screen = screen;
        Picture.Source = picture;
        SizeChanged += (_, _) => Draw(default);
    }

    public event EventHandler<PixelRect>? SelectionChanged;

    /// <summary>Raised with the selected area, or null when the user cancels.</summary>
    public event EventHandler<PixelRect?>? Completed;

    public void Open()
    {
        NativeWindow.Cover(this, _screen);
        Show();

        // Showing on a screen with another scaling can resize the window, so place it again.
        NativeWindow.Cover(this, _screen);
    }

    public void Draw(PixelRect selection)
    {
        var all = new RectangleGeometry(new Rect(0, 0, ActualWidth, ActualHeight));
        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerInchX;
        var (x, y, width, height) = ScreenMapping.ToScreenUnits(selection, _screen, dpi);
        if (width <= 0 || height <= 0)
        {
            Shade.Data = all;
            Frame.Visibility = Visibility.Collapsed;
            return;
        }

        var hole = new RectangleGeometry(new Rect(x, y, width, height));
        Shade.Data = new CombinedGeometry(GeometryCombineMode.Exclude, all, hole);
        System.Windows.Controls.Canvas.SetLeft(Frame, x);
        System.Windows.Controls.Canvas.SetTop(Frame, y);
        Frame.Width = width;
        Frame.Height = height;
        Frame.Visibility = Visibility.Visible;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape)
        {
            Completed?.Invoke(this, null);
        }
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        var cursor = Forms.Cursor.Position;
        _start = (cursor.X, cursor.Y);
        CaptureMouse();
    }

    protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_start is not null)
        {
            SelectionChanged?.Invoke(this, Current());
        }
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (_start is null)
        {
            return;
        }

        var area = Current();
        _start = null;
        ReleaseMouseCapture();
        var dragged = area.Width >= ScreenMapping.MinimumDragPixels && area.Height >= ScreenMapping.MinimumDragPixels;
        Completed?.Invoke(this, dragged ? area : null);
    }

    protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseRightButtonUp(e);
        Completed?.Invoke(this, null);
    }

    private PixelRect Current()
    {
        var cursor = Forms.Cursor.Position;
        var (x, y) = _start ?? (cursor.X, cursor.Y);
        return PixelRect.FromCorners(x, y, cursor.X, cursor.Y);
    }
}
