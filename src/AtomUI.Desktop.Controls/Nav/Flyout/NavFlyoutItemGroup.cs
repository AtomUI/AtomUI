using System.Reactive.Disposables;
using AtomUI.Data;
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
    internal static readonly StyledProperty<bool> IsDarkStyleProperty =
        NavFlyoutPresenter.IsDarkStyleProperty.AddOwner<NavFlyoutItemGroup>();

    private NavGroup? _group;
    private NavSelectionState? _selection;
    private CompositeDisposable? _groupBindings;

    internal bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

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

        _groupBindings = new CompositeDisposable(2)
        {
            BindUtils.RelayBind(group, NavGroup.HeaderProperty, this, HeaderProperty),
            BindUtils.RelayBind(group, NavGroup.HeaderTemplateProperty, this, HeaderTemplateProperty)
        };
    }

    private void ReleaseGroupBindings()
    {
        _groupBindings?.Dispose();
        _groupBindings = null;
    }
}
