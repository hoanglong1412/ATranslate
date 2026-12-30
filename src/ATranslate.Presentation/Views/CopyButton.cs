using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Threading;
using ATranslate.Services;

namespace ATranslate.Views;

public enum CopyState
{
    Idle,
    Done,
    Failed,
}

/// <summary>Copies <see cref="Text"/> to the clipboard and says for a moment whether that worked.</summary>
public sealed class CopyButton : System.Windows.Controls.Button
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(CopyButton),
        new PropertyMetadata("", (sender, _) => ((CopyButton)sender).OnTextChanged()));

    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State), typeof(CopyState), typeof(CopyButton), new PropertyMetadata(CopyState.Idle));

    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message), typeof(string), typeof(CopyButton), new PropertyMetadata(""));

    /// <summary>How long the check mark and the note stay.</summary>
    private static readonly TimeSpan _noteTime = TimeSpan.FromSeconds(1.5);

    private readonly DispatcherTimer _timer = new() { Interval = _noteTime };

    public CopyButton()
    {
        _timer.Tick += (_, _) => Show(CopyState.Idle, "");
        OnTextChanged();
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public CopyState State => (CopyState)GetValue(StateProperty);

    public string Message => (string)GetValue(MessageProperty);

    protected override void OnClick()
    {
        base.OnClick();
        try
        {
            System.Windows.Clipboard.SetText(Text);
            Show(CopyState.Done, Strings.Get("Copied"));
        }
        catch (ExternalException)
        {
            // Another program is holding the clipboard.
            Show(CopyState.Failed, Strings.Get("CopyFailed"));
        }
    }

    private void Show(CopyState state, string message)
    {
        _timer.Stop();
        SetValue(StateProperty, state);
        SetValue(MessageProperty, message);
        AutomationProperties.SetHelpText(this, message);
        if (state != CopyState.Idle)
        {
            _timer.Start();
        }
    }

    private void OnTextChanged() => IsEnabled = !string.IsNullOrWhiteSpace(Text);
}
