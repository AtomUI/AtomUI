using System.Reactive.Disposables;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The menu item group that a <see cref="NavFlyout" /> shows for a <see cref="NavGroup" />. It maps the entries of
/// the group as the flyout does, so that a node inside the group becomes a <see cref="NavFlyoutItem" />, and reads
/// the header and header template from the group while it is in a visual tree.
/// </summary>
internal sealed class NavFlyoutItemGroup : MenuItemGroup
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsDarkStyleProperty =
        NavFlyoutPresenter.IsDarkStyleProperty.AddOwner<NavFlyoutItemGroup>();

    internal bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void PrepareGroup(NavGroup group, NavSelectionState? selection)
    {
        _group     = group;
        _selection = selection;
        SetCurrentValue(ItemsSourceProperty, group.Entries);
        if (this.IsAttachedToVisualTree())
        {
            BindGroupValues();
        }
    }

    internal void ClearGroup()
    {
        ReleaseGroupBindings();
        _group     = null;
        _selection = null;
        ClearValue(ItemsSourceProperty);
    }

    #endregion

    private NavGroup? _group;

    private NavSelectionState? _selection;

    private CompositeDisposable? _groupBindings;

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NavFlyoutItem.NeedsEntryContainer(item, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return NavFlyoutItem.CreateEntryContainer(item);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is MenuItemGroup nestedGroup)
        {
            // MenuItemGroup rejects a group container, but a group inside a group is valid navigation data: the
            // nested group takes the semantic level of this group, which is all the base would give it.
            nestedGroup.SemanticLevel = SemanticLevel;
        }
        else
        {
            base.PrepareContainerForItemOverride(container, item, index);
        }

        NavFlyoutItem.PrepareEntryContainer(container, item, _selection);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        NavFlyoutItem.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        BindGroupValues();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ReleaseGroupBindings();
    }

    private void BindGroupValues()
    {
        ReleaseGroupBindings();
        if (_group is not { } group)
        {
            return;
        }

        // Group headers belong to the runtime entry model across the popup boundary. Release the model
        // and its navigation resource scope together when this container detaches or is recycled.
        var scope = _groupBindings = new CompositeDisposable(3)
        {
            BindUtils.RelayBind(group, NavGroup.HeaderProperty, this, HeaderProperty),
            BindUtils.RelayBind(group, NavGroup.HeaderTemplateProperty, this, HeaderTemplateProperty)
        };
        if (_selection is { } selection)
        {
            scope.Add(group.AttachResourceHost(selection.Owner));
        }
    }

    private void ReleaseGroupBindings()
    {
        _groupBindings?.Dispose();
        _groupBindings = null;
    }
}
