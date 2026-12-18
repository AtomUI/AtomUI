using System.Collections;
using System.Collections.ObjectModel;
using Avalonia.Interactivity;

namespace AtomUI.Controls;

/// <summary>
/// Reports one committed change to a checkable tag group. The ordered snapshots remain unchanged
/// even if a handler modifies the current selection.
/// </summary>
public class CheckableTagGroupCheckedChangedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates an event with a copy of each ordered selection.
    /// </summary>
    /// <param name="routedEvent">
    /// The routed event that carries the arguments.
    /// </param>
    /// <param name="isMultiple">
    /// Whether the resulting mode allows multiple selections.
    /// </param>
    /// <param name="isSelectionModeChanged">
    /// Whether the mode changed during this operation.
    /// </param>
    /// <param name="oldCheckedItems">
    /// The effective values before the change.
    /// </param>
    /// <param name="newCheckedItems">
    /// The effective values after the change.
    /// </param>
    public CheckableTagGroupCheckedChangedEventArgs(
        RoutedEvent routedEvent,
        bool isMultiple,
        bool isSelectionModeChanged,
        IReadOnlyList<object> oldCheckedItems,
        IReadOnlyList<object> newCheckedItems)
        : this(routedEvent, isMultiple, isSelectionModeChanged,
            Array.AsReadOnly(oldCheckedItems.ToArray()), Array.AsReadOnly(newCheckedItems.ToArray()))
    {
    }

    internal CheckableTagGroupCheckedChangedEventArgs(
        RoutedEvent routedEvent,
        bool isMultiple,
        bool isSelectionModeChanged,
        ReadOnlyCollection<object> oldCheckedItems,
        ReadOnlyCollection<object> newCheckedItems)
        : base(routedEvent)
    {
        IsMultiple             = isMultiple;
        IsSelectionModeChanged = isSelectionModeChanged;
        OldCheckedItems        = oldCheckedItems;
        NewCheckedItems        = newCheckedItems;
        AddedItems             = BuildDifference(newCheckedItems, oldCheckedItems);
        RemovedItems           = BuildDifference(oldCheckedItems, newCheckedItems);
    }

    /// <summary>
    /// Whether the group allows multiple selections after this change.
    /// </summary>
    public bool IsMultiple { get; }

    /// <summary>
    /// Whether this operation switched between single and multiple selection.
    /// </summary>
    public bool IsSelectionModeChanged { get; }

    /// <summary>
    /// The first previously checked value, or null if none or the resulting mode is multiple.
    /// </summary>
    public object? OldCheckedItem => IsMultiple ? null : OldCheckedItems.FirstOrDefault();

    /// <summary>
    /// The resulting checked value, or null if none or the resulting mode is multiple.
    /// </summary>
    public object? NewCheckedItem => IsMultiple ? null : NewCheckedItems.FirstOrDefault();

    /// <summary>
    /// The ordered, read-only selection before this change, in either mode.
    /// </summary>
    public IReadOnlyList<object> OldCheckedItems { get; }

    /// <summary>
    /// The ordered, read-only selection after this change, in either mode.
    /// </summary>
    public IReadOnlyList<object> NewCheckedItems { get; }

    /// <summary>
    /// Newly checked values in the order of the resulting selection.
    /// </summary>
    public IList AddedItems { get; }

    /// <summary>
    /// Removed values in the order of the previous selection.
    /// </summary>
    public IList RemovedItems { get; }

    private static IList BuildDifference(ReadOnlyCollection<object> values, ReadOnlyCollection<object> other)
    {
        if (other.Count == 0 || values.Count == 0)
        {
            return values;
        }
        var excluded = new HashSet<object>(other);
        return Array.AsReadOnly(values.Where(value => !excluded.Contains(value)).ToArray());
    }
}
