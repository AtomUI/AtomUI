using AtomUI.Controls.Commons;
using Avalonia.Interactivity;

namespace AtomUI.Controls;

/// <summary>
/// Describes the option that became checked in an option button group.
/// </summary>
public class OptionCheckedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the arguments for the <see cref="AbstractOptionButtonGroup.OptionChecked" /> event.
    /// </summary>
    /// <param name="routedEvent">
    /// The routed event to raise, <see cref="AbstractOptionButtonGroup.OptionCheckedEvent" />.
    /// </param>
    /// <param name="option">
    /// The option button that became checked.
    /// </param>
    /// <param name="index">
    /// The index of the option among the items of the group.
    /// </param>
    public OptionCheckedEventArgs(RoutedEvent routedEvent, AbstractOptionButton option, int index)
        : base(routedEvent)
    {
        Option = option;
        Index  = index;
    }

    /// <summary>
    /// The option button that became checked.
    /// </summary>
    public AbstractOptionButton Option { get; }
    /// <summary>
    /// The index of <see cref="Option" /> among the items of the group.
    /// </summary>
    public int Index { get; }
}