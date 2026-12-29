using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace ATranslate.E2ETests;

/// <summary>Another "app": a window in the test process with its own UI thread.</summary>
internal sealed class Helper : IDisposable
{
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _ready = new();
    private Forms.Form _form = null!;

    public Helper(Func<Forms.Form> create)
    {
        _thread = new Thread(() =>
        {
            _form = create();
            _form.Shown += (_, _) => _ready.Set();
            Forms.Application.Run(_form);
        });
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        _ready.Wait();
        Focus();
    }

    public T Run<T>(Func<Forms.Form, T> action) => (T)_form.Invoke(() => action(_form))!;

    public void Run(Action<Forms.Form> action) => _form.Invoke(() => action(_form));

    public void Focus()
    {
        Run(form =>
        {
            form.TopMost = true;
            form.TopMost = false;
            form.Activate();
            SetForegroundWindow(form.Handle);
        });
        Thread.Sleep(300);
    }

    /// <summary>Runs clipboard code on a thread that may use the clipboard.</summary>
    public static void OnClipboardThread(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                failure = e;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            ExceptionDispatchInfo.Throw(failure);
        }
    }

    public void Dispose()
    {
        _form.Invoke(_form.Close);
        _thread.Join();
        _ready.Dispose();
    }

    /// <summary>An editor whose selection UI Automation can read.</summary>
    public static Forms.Form Editor(string text)
    {
        var form = new Forms.Form
        {
            Text = "Helper editor",
            StartPosition = Forms.FormStartPosition.Manual,
            Bounds = new Drawing.Rectangle(20, 20, 500, 300),
        };
        var box = new Forms.TextBox { Multiline = true, Dock = Forms.DockStyle.Fill, Text = text };
        form.Controls.Add(box);
        form.Shown += (_, _) =>
        {
            box.Focus();
            box.SelectAll();
        };
        return form;
    }

    /// <summary>A window with large black text on white, to be read with OCR.</summary>
    public static Forms.Form Picture(params string[] lines)
    {
        var form = new Forms.Form
        {
            Text = "Helper picture",
            StartPosition = Forms.FormStartPosition.Manual,
            Bounds = new Drawing.Rectangle(20, 20, 700, 320),
            BackColor = Drawing.Color.White,
            TopMost = true,
        };
        var label = new Forms.Label
        {
            Dock = Forms.DockStyle.Fill,
            Font = new Drawing.Font("Segoe UI", 28),
            ForeColor = Drawing.Color.Black,
            Text = string.Join(Environment.NewLine, lines),
            TextAlign = Drawing.ContentAlignment.MiddleCenter,
        };
        form.Controls.Add(label);
        return form;
    }

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr window);
}

/// <summary>
/// A window without any text pattern, so the app has to use Ctrl+Insert. It records what it receives.
/// </summary>
internal sealed class CopyForm : Forms.Form
{
    public CopyForm()
    {
        Text = "Helper copy";
        StartPosition = Forms.FormStartPosition.Manual;
        Bounds = new Drawing.Rectangle(20, 20, 400, 200);
        KeyPreview = true;
    }

    /// <summary>What a copy command puts on the clipboard; null stands for "nothing is selected".</summary>
    public string? Selection { get; set; }

    public bool ReceivedControlC { get; private set; }

    public List<string> Received { get; } = [];

    protected override void OnKeyDown(Forms.KeyEventArgs e)
    {
        base.OnKeyDown(e);
        Received.Add(e.KeyData.ToString());
        ReceivedControlC |= e.Control && e.KeyCode == Forms.Keys.C;
        if (e.Control && e.KeyCode == Forms.Keys.Insert && Selection is not null)
        {
            Forms.Clipboard.SetText(Selection);
        }
    }
}
