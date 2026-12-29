using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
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
    private const int DefaultMargin = 12;

    private readonly SettingsSession _settings;
    private bool _placed;

    public PopupWindow(PopupViewModel viewModel, SettingsSession settings)
    {
        InitializeComponent();
        _settings = settings;
        DataContext = viewModel;
        TitleBar.MouseLeftButtonDown += OnDrag;
        CloseButton.Click += (_, _) => Hide();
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
        NativeWindow.EnableBlur(this);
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
        var before = NativeWindow.Bounds(this);
        DragMove();  // Returns when the mouse button is released.
        var after = NativeWindow.Bounds(this);
        if (after != before)
        {
            _settings.Update(s => s with { PopupPosition = new ScreenPoint(after.X, after.Y) });
        }
    }
}
