using AtomUI.Animations;
using AtomUI.Controls.Data;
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
        if (element is ITransitionInitializationOwner owner)
        {
            owner.TransitionInitialization.Reset();
        }

        if (element is ListViewItem row)
        {
            // Clear identity before selection so recycling cannot deselect the previous occurrence.
            row.EntryId = null;
            row.ClearValue(IsSelectedProperty);
            NotifyClearContainerForVirtualizingContext(row);
        }
        base.ClearContainerForItemOverride(element);
    }

    /// <summary>
    /// Applies the enabled and group state after the base items control has supplied the item content.
    /// </summary>
    /// <param name="item">
    /// The container that receives the values.
    /// </param>
    /// <param name="itemData">
    /// The data of the item the container stands for.
    /// </param>
    /// <remarks>
    /// <para>
    /// The list applies these values whenever it prepares a container for the current row.
    /// </para>
    /// <para>
    /// An override that does not call the base method must set these values itself.
    /// </para>
    /// </remarks>
    protected virtual void NotifyRestoreDefaultContext(ListViewItem item, IListItemData itemData)
    {
        if (itemData is IGroupListItemData groupListItemData)
        {
            item.SetCurrentValue(ListViewItem.IsGroupItemProperty, groupListItemData.IsGroupItem);
        }
        item.SetCurrentValue(ListViewItem.IsEnabledProperty, itemData.IsEnabled);
    }

    /// <summary>
    /// Clears row state before the base items control releases the content and template.
    /// </summary>
    /// <param name="item">
    /// The container being recycled.
    /// </param>
    /// <remarks>
    /// <para>
    /// An override that owns additional container values must clear them here.
    /// </para>
    /// </remarks>
    protected virtual void NotifyClearContainerForVirtualizingContext(ListViewItem item)
    {
        item.ClearValue(ListViewItem.IsEnabledProperty);
        item.ClearValue(ListViewItem.IsGroupItemProperty);
    }

    #endregion
}
