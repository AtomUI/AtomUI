using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Identifies the target of a tab menu at the time of the opening event.
/// </summary>
public sealed class TabContextMenuContext
{
    internal TabContextMenuContext(SelectingItemsControl owner, Control container, int index)
    {
        Owner = owner;
        Container = container;
        Index = index;
        Item = owner.ItemsView[index];
        IsSelected = index == owner.SelectedIndex;
        IsClosable = TabCloseOperations.IsClosable(container);
    }

    /// <summary>
    /// The tab control or strip that owns the target.
    /// </summary>
    public SelectingItemsControl Owner { get; }

    /// <summary>
    /// The header container, a <see cref="TabItem" /> or <see cref="TabStripItem" />.
    /// </summary>
    public Control Container { get; }

    /// <summary>
    /// The original data item, or the container itself for an explicitly declared tab.
    /// </summary>
    public object? Item { get; }

    /// <summary>
    /// The zero-based position in the owner's items at opening time.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// Whether the target was selected after applying the right-click selection policy.
    /// </summary>
    public bool IsSelected { get; }

    /// <summary>
    /// Whether the target allows closing. The collection must also support removal.
    /// </summary>
    public bool IsClosable { get; }
}

/// <summary>
/// Provides the expanded entries for one tab menu request. Set <c>Cancel</c> to suppress the popup.
/// </summary>
public sealed class TabContextMenuOpeningEventArgs : CancelEventArgs
{
    internal TabContextMenuOpeningEventArgs(TabContextMenuContext context, IList<Control> items)
    {
        Context = context;
        Items = items;
    }

    /// <summary>
    /// The tab for which the menu was requested.
    /// </summary>
    public TabContextMenuContext Context { get; }

    /// <summary>
    /// The target data item, equivalent to <see cref="TabContextMenuContext.Item" /> on <see cref="Context" />.
    /// </summary>
    public object? Item => Context.Item;

    /// <summary>
    /// Add, remove or reorder top-level entries here for this opening only. Application-supplied controls
    /// are reused, so changes to their own properties persist across requests.
    /// </summary>
    public IList<Control> Items { get; }

    /// <summary>
    /// Removes every top-level entry for the specified built-in action from this request.
    /// </summary>
    public void Remove(TabMenuAction action)
    {
        for (var i = Items.Count - 1; i >= 0; i--)
        {
            if (Items[i] is TabMenuItem entry && entry.Action == action)
            {
                Items.RemoveAt(i);
            }
        }
    }
}
