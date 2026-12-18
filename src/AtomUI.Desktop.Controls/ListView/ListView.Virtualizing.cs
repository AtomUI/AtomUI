using AtomUI.Animations;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    #region 虚拟化上下文管理

    /// <summary>
    /// Prepares an item container for reuse after the items control detached it from its item.
    /// </summary>
    /// <param name="element">
    /// The container being released.
    /// </param>
    protected sealed override void ClearContainerForItemOverride(Control element)
    {
        if (element is ListViewItem row)
        {
            OnItemClearing(row);
            // Clear identity before selection so recycling cannot deselect the previous occurrence.
            row.EntryId = null;
            row.ClearValue(IsSelectedProperty);
            row.ClearValue(IsEnabledProperty);
            row.ClearValue(ListViewItem.IsGroupItemProperty);
        }
        if (element is ITransitionInitializationOwner owner)
        {
            owner.TransitionInitialization.Reset();
        }
        base.ClearContainerForItemOverride(element);
    }

    /// <summary>
    /// Called after the list has assigned the item, its row identity, enabled state and selection.
    /// Overrides may attach item-specific subscriptions here. Calling the base method is optional.
    /// </summary>
    /// <param name="container">
    /// The prepared container.
    /// </param>
    /// <param name="item">
    /// The item presented by the container.
    /// </param>
    /// <param name="viewIndex">
    /// The item's position in the current view.
    /// </param>
    protected virtual void OnItemPrepared(ListViewItem container, object? item, int viewIndex)
    {
    }

    /// <summary>
    /// Called before the list clears the old item and row state. Release item-specific subscriptions
    /// here. Calling the base method is optional.
    /// </summary>
    /// <param name="container">
    /// The container being released.
    /// </param>
    protected virtual void OnItemClearing(ListViewItem container)
    {
    }

    #endregion
}
