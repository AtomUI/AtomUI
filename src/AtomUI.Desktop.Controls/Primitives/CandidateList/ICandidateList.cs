using System.Collections;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Contract of a candidate list that a host control drives by keyboard. The list keeps the committed selection
/// (<see cref="SelectedItem" /> and <see cref="SelectedItems" />) apart from the highlighted candidate
/// (<see cref="ActiveItem" />) that a commit acts on.
/// </summary>
public interface ICandidateList
{
    /// <summary>
    /// Raised after the selection of the list changed.
    /// </summary>
    event EventHandler<SelectionChangedEventArgs>? SelectionChanged;
    /// <summary>
    /// Gets or sets the selected item. In single selection mode a commit stores the confirmed candidate here before
    /// <see cref="Committed" /> is raised.
    /// Setting an item selects it; setting <see langword="null" /> clears the selection.
    /// </summary>
    object? SelectedItem { get; set; }
    /// <summary>
    /// Gets or sets the selected items in multiple selection mode.
    /// Setting the property selects exactly the listed items; setting <see langword="null" /> clears the selection.
    /// </summary>
    IList? SelectedItems { get; set; }
    /// <summary>
    /// Gets or sets the candidate: the item the highlight currently points at, kept apart from the committed
    /// selection. Up and Down move it among the available items; Enter commits it in single selection mode and
    /// toggles its selection in multiple selection mode.
    /// Setting an item that is not in the list or not available clears the candidate. Setting
    /// <see langword="null" /> clears it as well.
    /// </summary>
    object? ActiveItem { get; set; }
    /// <summary>
    /// The active item's index in the source, or -1 while no candidate is active.
    /// </summary>
    int ActiveIndex { get; set; }
    /// <summary>
    /// Activates an available item by reference or equality. Failure leaves the active candidate unchanged.
    /// </summary>
    bool TrySetActiveItem(object item);
    /// <summary>
    /// Activates an available source index. Failure leaves the active candidate unchanged.
    /// </summary>
    bool TrySetActiveIndex(int index);
    /// <summary>
    /// Gets or sets the items offered as candidates.
    /// </summary>
    IEnumerable? ItemsSource { get; set; }
    /// <summary>
    /// Raised for a valid single-selection confirmation by Enter or click. The event records the item and
    /// source index even when another handler has already changed the selection or replaced the source.
    /// </summary>
    event EventHandler<CandidateEventArgs>? Committed;
    /// <summary>
    /// Raised when Escape cancels navigation. The host retains committed values, including multiple selections.
    /// </summary>
    event EventHandler<CandidateEventArgs>? Canceled;
    /// <summary>
    /// Lets the host operate the list from its own key handling: Enter commits the candidate, Up and Down move it
    /// and Escape cancels.
    /// </summary>
    /// <param name="e">
    /// Enter and Escape are handled even without a candidate. Up and Down are handled when navigation is
    /// enabled. Other keys are left to the host.
    /// </param>
    void ProcessKeyDown(KeyEventArgs e);
}
