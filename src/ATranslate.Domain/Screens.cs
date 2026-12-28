namespace ATranslate.Domain;

/// <summary>A rectangle in physical pixels of the virtual desktop. X and Y can be negative.</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height)
{
    public int Right => X + Width;

    public int Bottom => Y + Height;

    public bool IsEmpty => Width <= 0 || Height <= 0;

    public static PixelRect FromCorners(int x1, int y1, int x2, int y2) =>
        new(Math.Min(x1, x2), Math.Min(y1, y2), Math.Abs(x2 - x1), Math.Abs(y2 - y1));

    public static PixelRect Union(IEnumerable<PixelRect> rects)
    {
        var list = rects.ToList();
        var left = list.Min(r => r.X);
        var top = list.Min(r => r.Y);
        return new PixelRect(left, top, list.Max(r => r.Right) - left, list.Max(r => r.Bottom) - top);
    }

    public PixelRect Intersect(PixelRect other)
    {
        var left = Math.Max(X, other.X);
        var top = Math.Max(Y, other.Y);
        var width = Math.Min(Right, other.Right) - left;
        var height = Math.Min(Bottom, other.Bottom) - top;
        return width <= 0 || height <= 0 ? default : new PixelRect(left, top, width, height);
    }

    public PixelRect Offset(int dx, int dy) => new(X + dx, Y + dy, Width, Height);
}

/// <summary>Coordinate conversions for the per-screen selection overlays.</summary>
public static class ScreenMapping
{
    /// <summary>The DPI at which one device-independent unit is one pixel.</summary>
    public const double BaseDpi = 96.0;

    /// <summary>A selection smaller than this in either direction counts as a click.</summary>
    public const int MinimumDragPixels = 4;

    /// <summary>
    /// The part of a selection that lies on one screen, in that screen's device-independent units.
    /// </summary>
    public static (double X, double Y, double Width, double Height) ToScreenUnits(PixelRect selection, PixelRect screen, double dpi)
    {
        var part = selection.Intersect(screen);
        if (part.IsEmpty)
        {
            return default;
        }

        var scale = BaseDpi / dpi;
        return ((part.X - screen.X) * scale, (part.Y - screen.Y) * scale, part.Width * scale, part.Height * scale);
    }
}

public static class PopupPlacement
{
    /// <summary>Height of the strip at the top of the popup that the user drags it by.</summary>
    private const int TitleHeight = 32;

    /// <summary>How much of that strip must be on a screen for the popup to be reachable.</summary>
    private const int MinimumVisibleWidth = 64;

    private const int MinimumVisibleHeight = 16;

    /// <summary>True when the title bar at this position can still be grabbed on one of the screens.</summary>
    public static bool IsReachable(ScreenPoint position, int width, IEnumerable<PixelRect> workingAreas)
    {
        var title = new PixelRect(position.X, position.Y, width, TitleHeight);
        return workingAreas.Any(area =>
        {
            var visible = title.Intersect(area);
            return visible.Width >= MinimumVisibleWidth && visible.Height >= MinimumVisibleHeight;
        });
    }

    /// <summary>Bottom-right corner of a working area, which already excludes the taskbar.</summary>
    public static ScreenPoint BottomRight(PixelRect workingArea, int width, int height, int margin) =>
        new(workingArea.Right - width - margin, workingArea.Bottom - height - margin);
}
