using AtomUI.Animations;
using AtomUI.Controls;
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
    /// <remarks>
    /// <para>
    /// Motion is switched off on the container and selection changes reported by the container are ignored
    /// while the method runs.
    /// </para>
    /// <para>
    /// The container releases its row data and entry id before it returns to the recycling pool.
    /// </para>
    /// </remarks>
    protected sealed override void ClearContainerForItemOverride(Control element)
    {
        if (element is ITransitionInitializationOwner owner)
        {
            owner.TransitionInitialization.Reset();
        }

        var originMotionEnabled = false;
        try
        {
            _ignoreContainerSelectionChanged = true;
            if (element is IMotionAwareControl motionAwareControl)
            {
                originMotionEnabled = motionAwareControl.IsMotionEnabled;
                element.SetCurrentValue(IsMotionEnabledProperty, false);
            }
        
            element.ClearValue(IsSelectedProperty);
            if (element is ListViewItem listViewItem)
            {
                NotifyClearContainerForVirtualizingContext(listViewItem);
                listViewItem.EntryId = null;
            }
            base.ClearContainerForItemOverride(element);
        }
        finally
        {
            if (element is IMotionAwareControl)
            {
                element.SetCurrentValue(IsMotionEnabledProperty, originMotionEnabled);
            }
            _ignoreContainerSelectionChanged = false;
        }
    }
    
    /// <summary>
    /// Applies the values that come with the item data to a container: the data becomes <c>Content</c>, its
    /// <c>IsEnabled</c> is copied, and group data also marks the container as a group heading.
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
        item.SetCurrentValue(ListViewItem.ContentProperty, itemData);
        if (itemData is IGroupListItemData groupListItemData)
        {
            item.SetCurrentValue(ListViewItem.IsGroupItemProperty, groupListItemData.IsGroupItem);
        }
        item.SetCurrentValue(ListViewItem.IsEnabledProperty, itemData.IsEnabled);
    }

    /// <summary>
    /// Clears <c>Content</c>, <c>ContentTemplate</c>, <c>IsEnabled</c> and <c>IsGroupItem</c> from a container
    /// that is being recycled.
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
        item.ClearValue(ListViewItem.ContentProperty);
        item.ClearValue(ListViewItem.ContentTemplateProperty);
        item.ClearValue(ListViewItem.IsEnabledProperty);
        item.ClearValue(ListViewItem.IsGroupItemProperty);
    }

    #endregion
}
