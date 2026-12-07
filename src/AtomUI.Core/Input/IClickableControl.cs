using Avalonia.Interactivity;

namespace AtomUI.Input;

/// <summary>
/// A control whose <c>Click</c> can be raised by shared interaction code through <c>RaiseClick</c>.
/// </summary>
internal interface IClickableControl
{
    event EventHandler<RoutedEventArgs> Click;
    
    void RaiseClick();
    
    /// <summary>
    /// Gets a value indicating whether this control and all its parents are enabled.
    /// </summary>
    bool IsEffectivelyEnabled { get; }
}