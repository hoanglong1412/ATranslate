using System.Windows.Input;
using ATranslate.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ATranslate.ViewModels;

/// <summary>One button of the popup title bar.</summary>
public sealed partial class HeaderButton(string id, string iconKey, string toolTipKey, ICommand command) : ObservableObject
{
    /// <summary>Automation id of the button.</summary>
    public string Id { get; } = id;

    public string ToolTip { get; } = Strings.Get(toolTipKey);

    public ICommand Command { get; } = command;

    [ObservableProperty]
    private string _iconKey = iconKey;

    /// <summary>Highlights a button that is switched on.</summary>
    [ObservableProperty]
    private bool _isOn;
}
