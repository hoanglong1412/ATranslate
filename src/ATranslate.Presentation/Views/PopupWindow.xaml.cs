using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.Services;
using ATranslate.ViewModels;
using Forms = System.Windows.Forms;

namespace ATranslate.Views;

/// <summary>Window behaviour of the popup: position, dragging and hiding to the tray.</summary>
public partial class PopupWindow : Window
{
    /// <summary>Gap between the popup and the edges of the screen at its default position.</summary>
    // The window already has a transparent margin for its shadow.
    private const int DefaultMargin = 0;

    private const int EnterSizeMove = 0x0231;  // WM_ENTERSIZEMOVE: the user starts to move or resize.
    private const int ExitSizeMove = 0x0232;   // WM_EXITSIZEMOVE: the user has finished.

    private readonly SettingsSession _settings;
    private bool _placed;
    private PixelRect? _boundsBeforeMove;

    public PopupWindow(PopupViewModel viewModel, SettingsSession settings)
    {
        InitializeComponent();
        _settings = settings;
        DataContext = viewModel;
        TitleBar.MouseLeftButtonDown += OnDrag;
        CloseButton.Click += (_, _) => Hide();
        TypeAheadKeys.Attach(SourceCombo);
        TypeAheadKeys.Attach(TargetCombo);
    }

    /// <summary>Set when the app exits, so that closing really closes.</summary>
    public bool IsExiting { get; set; }

    /// <summary>Shows the popup in front of other windows.</summary>
    public void Reveal()
    {
        if (!_placed)
        {
            Place();
        }

        Show();
        WindowState = WindowState.Normal;
        if (_placed && !Topmost)
        {
            // Raises the window even when Windows refuses to give it the focus.
            // SetCurrentValue keeps the binding to the pin button; assigning Topmost would remove it.
            SetCurrentValue(TopmostProperty, true);
            SetCurrentValue(TopmostProperty, false);
        }

        Activate();
        NativeWindow.BringToFront(this);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        HwndSource.FromHwnd(NativeWindow.Handle(this)).AddHook(OnWindowMessage);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (!IsExiting)
        {
            e.Cancel = true;
            Hide();
        }
    }

    private void Place()
    {
        var areas = Forms.Screen.AllScreens.Select(s => ToRect(s.WorkingArea)).ToList();
        var bounds = NativeWindow.Bounds(this);
        var saved = _settings.Current.PopupPosition;
        if (saved is null || !PopupPlacement.IsReachable(saved, bounds.Width, areas))
        {
            var primary = ToRect((Forms.Screen.PrimaryScreen ?? Forms.Screen.AllScreens[0]).WorkingArea);
            saved = PopupPlacement.BottomRight(primary, bounds.Width, bounds.Height, DefaultMargin);
        }

        NativeWindow.Move(this, saved);
        _placed = true;
    }

    private static PixelRect ToRect(System.Drawing.Rectangle r) => new(r.X, r.Y, r.Width, r.Height);

    private void OnDrag(object sender, MouseButtonEventArgs e)
    {
        // A window that cannot be resized is not snapped or maximized by Windows while it is dragged.
        ResizeMode = ResizeMode.NoResize;
        DragMove();  // Returns when the mouse button is released.
        ResizeMode = ResizeMode.CanResize;
    }

    /// <summary>Saves the position after a move, and after a resize that moved the top-left corner.</summary>
    private IntPtr OnWindowMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == EnterSizeMove)
        {
            _boundsBeforeMove = NativeWindow.Bounds(this);
        }
        else if (message == ExitSizeMove && _boundsBeforeMove is { } before)
        {
            var after = NativeWindow.Bounds(this);
            if (after.X != before.X || after.Y != before.Y)
            {
                _settings.Update(s => s with { PopupPosition = new ScreenPoint(after.X, after.Y) });
            }
        }

        return IntPtr.Zero;
    }
}
