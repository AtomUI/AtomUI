using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Desktop tab strip and base class of <c>TabStrip</c> and <c>CardTabStrip</c>. On top of
/// <see cref="AbstractTabStrip" /> it adds tabs that can be closed and dragged to another
/// position, extra content before and after the tabs, a preset tab size, and an overflow list for
/// the tabs that do not fit in the viewport.
/// </summary>
public abstract class BaseTabStrip : AbstractTabStrip,
                                     ISizeTypeAware,
                                     IMotionAwareControl,
                                     ITabOverflowOwner,
                                     ITabMenuHost
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="TabStripPlacement" /> property.
    /// </summary>
    public new static readonly StyledProperty<Dock> TabStripPlacementProperty =
        AbstractTabStrip.TabStripPlacementProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="TabStripAlignment" /> property.
    /// </summary>
    public static readonly StyledProperty<TabStripAlignment> TabStripAlignmentProperty =
        BaseTabControl.TabStripAlignmentProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="IsTabReorderEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabReorderEnabledProperty =
        AvaloniaProperty.Register<BaseTabStrip, bool>(nameof(IsTabReorderEnabled));

    /// <summary>
    /// Identifies the <see cref="TabActivationTrigger" /> property.
    /// </summary>
    public static readonly StyledProperty<TabActivationTrigger> TabActivationTriggerProperty =
        AvaloniaProperty.Register<BaseTabStrip, TabActivationTrigger>(
            nameof(TabActivationTrigger),
            TabActivationTrigger.PointerReleased);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public new static readonly StyledProperty<bool> IsMotionEnabledProperty =
        AbstractTabStrip.IsMotionEnabledProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="HeaderStartEdgePadding" /> property.
    /// </summary>
    public static readonly StyledProperty<double> HeaderStartEdgePaddingProperty =
        AvaloniaProperty.Register<BaseTabStrip, double>(nameof (HeaderStartEdgePadding));

    /// <summary>
    /// Identifies the <see cref="HeaderEndEdgePadding" /> property.
    /// </summary>
    public static readonly StyledProperty<double> HeaderEndEdgePaddingProperty =
        AvaloniaProperty.Register<BaseTabStrip, double>(nameof (HeaderEndEdgePadding));

    /// <summary>
    /// Identifies the <see cref="HeaderStartExtraContent" /> property.
    /// </summary>
    public new static readonly StyledProperty<object?> HeaderStartExtraContentProperty =
        AbstractTabStrip.HeaderStartExtraContentProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="HeaderStartExtraContentTemplate" /> property.
    /// </summary>
    public new static readonly StyledProperty<IDataTemplate?> HeaderStartExtraContentTemplateProperty =
        AbstractTabStrip.HeaderStartExtraContentTemplateProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="HeaderEndExtraContent" /> property.
    /// </summary>
    public new static readonly StyledProperty<object?> HeaderEndExtraContentProperty =
        AbstractTabStrip.HeaderEndExtraContentProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="HeaderEndExtraContentTemplate" /> property.
    /// </summary>
    public new static readonly StyledProperty<IDataTemplate?> HeaderEndExtraContentTemplateProperty =
        AbstractTabStrip.HeaderEndExtraContentTemplateProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="OverflowPopupTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OverflowPopupTemplateProperty =
        BaseTabControl.OverflowPopupTemplateProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="IsTabContextMenuEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabContextMenuEnabledProperty =
        BaseTabControl.IsTabContextMenuEnabledProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="IsSelectOnRightClick" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSelectOnRightClickProperty =
        BaseTabControl.IsSelectOnRightClickProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="TabContextMenu" /> property.
    /// </summary>
    public static readonly StyledProperty<TabContextMenu?> TabContextMenuProperty =
        BaseTabControl.TabContextMenuProperty.AddOwner<BaseTabStrip>();

    /// <summary>
    /// Identifies the <see cref="IsTabClosable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabClosableProperty =
        AvaloniaProperty.Register<BaseTabStrip, bool>(nameof(IsTabClosable));

    /// <summary>
    /// Identifies the <see cref="IsTabAutoHideCloseButton" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabAutoHideCloseButtonProperty =
        AvaloniaProperty.Register<BaseTabStrip, bool>(nameof(IsTabAutoHideCloseButton));

    /// <summary>
    /// Preset size of the tabs. The strip binds the size of every tab to this value, and the tab theme
    /// selects the padding, font size and icon size of the tab by it. Set it on the strip, not on a tab.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Placement of the strip; <see cref="AbstractTabStrip.TabStripPlacement" /> describes how the
    /// selection indicator follows it. The desktop strip also copies the value onto every tab, which
    /// picks horizontal or vertical margins and padding from it, updates the placement pseudo-classes
    /// of the strip, draws its baseline along the edge that faces the content, and maps
    /// <see cref="HeaderStartEdgePadding" /> and <see cref="HeaderEndEdgePadding" /> to the left and
    /// right edges or to the top and bottom edges.
    /// </summary>
    public new Dock TabStripPlacement
    {
        get => GetValue(TabStripPlacementProperty);
        set => SetValue(TabStripPlacementProperty, value);
    }

    /// <summary>
    /// Aligns the tabs along the strip between the extra header contents. Defaults to
    /// <see cref="TabStripAlignment.Start" />. The separate <see cref="IsSelectedItemCentered" />
    /// property controls scrolling the selected tab into the center of the viewport.
    /// </summary>
    public TabStripAlignment TabStripAlignment
    {
        get => GetValue(TabStripAlignmentProperty);
        set => SetValue(TabStripAlignmentProperty, value);
    }

    /// <summary>
    /// When <see langword="true" />, the user can drag a tab with the left mouse button to another
    /// position of the strip. A drag starts only while the strip and the pressed tab are enabled, the
    /// strip has at least two items and the press is not on a button inside the tab. While dragging,
    /// the other tabs preview the new position and the viewport scrolls when the pointer reaches one
    /// of its edges. On release the item is moved in the items list, which must be one the strip can
    /// modify: <see cref="TabReordering" /> is raised before the move and <see cref="TabReordered" />
    /// after it. The default is <see langword="false" />.
    /// </summary>
    public bool IsTabReorderEnabled
    {
        get => GetValue(IsTabReorderEnabledProperty);
        set => SetValue(IsTabReorderEnabledProperty, value);
    }

    /// <summary>
    /// Pointer event that selects a tab. The default is <c>PointerReleased</c>: a tab is selected when
    /// the left mouse button is released over the same tab on which it was pressed, while strip and
    /// tab are enabled. <c>PointerPressed</c> selects a tab when the button is pressed on it. With
    /// <c>PointerReleased</c>, the pending selection is dropped when the press comes from a button
    /// inside the tab, such as its close button, or when the tab is dragged to reorder it.
    /// </summary>
    public TabActivationTrigger TabActivationTrigger
    {
        get => GetValue(TabActivationTriggerProperty);
        set => SetValue(TabActivationTriggerProperty, value);
    }

    /// <summary>
    /// Motion switch of the strip and of its tabs. The strip binds the value onto every tab and onto
    /// the tabs container of its template; <see cref="AbstractTabStrip.IsMotionEnabled" /> describes
    /// how the value controls the selection indicator and the centering scroll.
    /// </summary>
    /// <remarks>
    /// The strip theme binds the value to the <c>EnableMotion</c> token; clearing a local value falls
    /// back to that binding.
    /// </remarks>
    public new bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Space between the start edge of the strip and its header layout, which holds the extra content
    /// and the tabs, in device-independent pixels. The start edge is the left edge for a strip placed
    /// at the top or bottom and the top edge for one placed at the left or right. The default is
    /// <c>0</c>.
    /// </summary>
    public double HeaderStartEdgePadding
    {
        get => GetValue(HeaderStartEdgePaddingProperty);
        set => SetValue(HeaderStartEdgePaddingProperty, value);
    }

    /// <summary>
    /// Space between the end edge of the strip and its header layout, which holds the extra content
    /// and the tabs, in device-independent pixels. The end edge is the right edge for a strip placed
    /// at the top or bottom and the bottom edge for one placed at the left or right. The default is
    /// <c>0</c>.
    /// </summary>
    public double HeaderEndEdgePadding
    {
        get => GetValue(HeaderEndEdgePaddingProperty);
        set => SetValue(HeaderEndEdgePaddingProperty, value);
    }

    /// <summary>
    /// Extra content shown at the start of the strip, in front of the tabs and inside the header edge
    /// paddings. The default is <see langword="null" />, which shows nothing.
    /// </summary>
    [DependsOn(nameof(HeaderStartExtraContentTemplate))]
    public new object? HeaderStartExtraContent
    {
        get => GetValue(HeaderStartExtraContentProperty);
        set => SetValue(HeaderStartExtraContentProperty, value);
    }

    /// <summary>
    /// Template used to build <see cref="HeaderStartExtraContent" />. The default is
    /// <see langword="null" />, which leaves the choice of a template to the content presenter.
    /// </summary>
    public new IDataTemplate? HeaderStartExtraContentTemplate
    {
        get => GetValue(HeaderStartExtraContentTemplateProperty);
        set => SetValue(HeaderStartExtraContentTemplateProperty, value);
    }

    /// <summary>
    /// Extra content shown at the end of the strip, after the tabs and inside the header edge
    /// paddings. The default is <see langword="null" />, which shows nothing.
    /// </summary>
    [DependsOn(nameof(HeaderEndExtraContentTemplate))]
    public new object? HeaderEndExtraContent
    {
        get => GetValue(HeaderEndExtraContentProperty);
        set => SetValue(HeaderEndExtraContentProperty, value);
    }

    /// <summary>
    /// Template used to build <see cref="HeaderEndExtraContent" />. The default is
    /// <see langword="null" />, which leaves the choice of a template to the content presenter.
    /// </summary>
    public new IDataTemplate? HeaderEndExtraContentTemplate
    {
        get => GetValue(HeaderEndExtraContentTemplateProperty);
        set => SetValue(HeaderEndExtraContentTemplateProperty, value);
    }

    /// <summary>
    /// Template used to present tabs that are not fully visible in the tab viewport. The template data item is a
    /// <see cref="TabOverflowPopupContext" />.
    /// </summary>
    public IDataTemplate? OverflowPopupTemplate
    {
        get => GetValue(OverflowPopupTemplateProperty);
        set => SetValue(OverflowPopupTemplateProperty, value);
    }

    /// <summary>
    /// Shows the standard menu on tab headers when no custom tab menu is supplied. The default is false.
    /// </summary>
    public bool IsTabContextMenuEnabled
    {
        get => GetValue(IsTabContextMenuEnabledProperty);
        set => SetValue(IsTabContextMenuEnabledProperty, value);
    }

    /// <summary>
    /// Selects the target of a pointer request before opening the tab menu. The default keeps the selection.
    /// </summary>
    public bool IsSelectOnRightClick
    {
        get => GetValue(IsSelectOnRightClickProperty);
        set => SetValue(IsSelectOnRightClickProperty, value);
    }

    /// <summary>
    /// The menu declared for this host. A non-null value enables it independently of IsTabContextMenuEnabled.
    /// </summary>
    public TabContextMenu? TabContextMenu
    {
        get => GetValue(TabContextMenuProperty);
        set => SetValue(TabContextMenuProperty, value);
    }

    /// <summary>
    /// Allows tabs to be closed by default, including through the close button. The default is false.
    /// An explicit value on the tab or its data item takes precedence.
    /// </summary>
    public bool IsTabClosable
    {
        get => GetValue(IsTabClosableProperty);
        set => SetValue(IsTabClosableProperty, value);
    }

    /// <summary>
    /// When <see langword="true" />, the close button of a closable tab stays transparent until the
    /// pointer is over the tab, while still taking its place and receiving clicks. It changes nothing
    /// on a tab that is not closable. The strip writes the value onto each tab at template priority,
    /// so a value set on the tab itself wins. The default is <see langword="false" />.
    /// </summary>
    public bool IsTabAutoHideCloseButton
    {
        get => GetValue(IsTabAutoHideCloseButtonProperty);
        set => SetValue(IsTabAutoHideCloseButtonProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised after the tab menu entries have been expanded. Modify the list for this request or set
    /// <c>Cancel</c> to prevent the menu from opening.
    /// </summary>
    public event EventHandler<TabContextMenuOpeningEventArgs>? TabContextMenuOpening;

    /// <summary>
    /// Identifies the <see cref="Closing" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<TabStripClosingEventArgs> ClosingEvent =
        RoutedEvent.Register<BaseTabStrip, TabStripClosingEventArgs>(nameof(Closing), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="Closed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<TabStripClosedEventArgs> ClosedEvent =
        RoutedEvent.Register<BaseTabStrip, TabStripClosedEventArgs>(nameof(Closed), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised by <see cref="CloseTab" /> before a tab is closed, while its item is still in the strip.
    /// This happens when the user clicks the close button of the tab or closes the tab from the
    /// overflow list. A handler sets <see cref="TabStripClosingEventArgs.Cancel" /> to keep the tab
    /// open; the item then stays in the strip and <see cref="Closed" /> is not raised.
    /// </summary>
    public event EventHandler<TabStripClosingEventArgs>? Closing
    {
        add => AddHandler(ClosingEvent, value);
        remove => RemoveHandler(ClosingEvent, value);
    }

    /// <summary>
    /// Raised after a tab was closed by <see cref="CloseTab" /> and its item was removed from the items
    /// of the strip. The event cannot be canceled.
    /// </summary>
    public event EventHandler<TabStripClosedEventArgs>? Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>
    /// Raised before a tab that was dragged to another position is moved in the items list, while the
    /// old order is still in place. Cancelling the event keeps the original order: the item then stays
    /// where it was and <see cref="TabReordered" /> is not raised.
    /// </summary>
    public event EventHandler<TabReorderingEventArgs>? TabReordering
    {
        add => AddHandler(TabReorderingEvent, value);
        remove => RemoveHandler(TabReorderingEvent, value);
    }

    /// <summary>
    /// Raised after a tab was moved to another position in the items list by dragging, with the
    /// selection restored to the item that was selected before the drag.
    /// </summary>
    public event EventHandler<TabReorderedEventArgs>? TabReordered
    {
        add => AddHandler(TabReorderedEvent, value);
        remove => RemoveHandler(TabReorderedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<BaseTabStrip, Thickness> EffectiveHeaderPaddingProperty =
        AvaloniaProperty.RegisterDirect<BaseTabStrip, Thickness>(nameof(EffectiveHeaderPadding),
            o => o.EffectiveHeaderPadding,
            (o, v) => o.EffectiveHeaderPadding = v);

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Flyout.IsPopupPinnedOpenProperty.AddOwner<BaseTabStrip>();

    private Thickness _effectiveHeaderPadding;

    internal Thickness EffectiveHeaderPadding
    {
        get => _effectiveHeaderPadding;
        set => SetAndRaise(EffectiveHeaderPaddingProperty, ref _effectiveHeaderPadding, value);
    }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 内部事件定义

    internal static readonly RoutedEvent<TabReorderingEventArgs> TabReorderingEvent =
        RoutedEvent.Register<BaseTabStrip, TabReorderingEventArgs>(nameof(TabReordering), RoutingStrategies.Bubble);

    internal static readonly RoutedEvent<TabReorderedEventArgs> TabReorderedEvent =
        RoutedEvent.Register<BaseTabStrip, TabReorderedEventArgs>(nameof(TabReordered), RoutingStrategies.Bubble);

    #endregion

    #region 内部协作 API

    internal TabScrollViewer? HeaderScrollViewer => _headerScrollViewer;

    internal TabInteraction Interaction => _interaction ??= new TabInteraction(this);

    internal void NotifyTabStripItemIconStateChanged()
    {
        UpdateIconSlotReservation();
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel =
        new(() => new StackPanel());

    private Pen? _tabStripBorderPen;
    private IBrush? _tabStripBorderPenBrush;
    private double _tabStripBorderPenThickness;
    private TabScrollViewer? _headerScrollViewer;
    private EventHandler? _overflowSelectionChanged;
    private TabInteraction? _interaction;
    private bool _reserveIconSlot;

    static BaseTabStrip()
    {
        ContextRequestedEvent.AddClassHandler<BaseTabStrip>(static (owner, e) =>
            owner.HandleTabContextRequested(e), RoutingStrategies.Bubble);
        ItemsPanelProperty.OverrideDefaultValue<BaseTabStrip>(DefaultPanel);
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<BaseTabStrip>(false);
        AffectsRender<BaseTabStrip>(TabStripPlacementProperty, BorderBrushProperty, BorderThicknessProperty, UseLayoutRoundingProperty);
        AffectsMeasure<BaseTabStrip>(TabStripPlacementProperty);
    }

    /// <summary>
    /// Always <see langword="true" />: the base class binds no selection indicator when the template is
    /// applied. A strip that shows an indicator binds its own template parts itself through
    /// <c>SetCustomIndicatorParts</c>.
    /// </summary>
    private protected override bool UsesCustomIndicatorTransition => true;

    private protected TabInteraction? ActiveInteraction => _interaction;

    /// <summary>
    /// Closes a tab: raises <see cref="Closing" />, moves the selection off the tab when it is
    /// selected, removes its item from the items of the strip and raises <see cref="Closed" />.
    /// </summary>
    /// <param name="tabStripItem">
    /// The tab to close. It must be a closable container of this strip.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the item was removed. <see langword="false" /> when the tab is not
    /// closable, is not a container of this strip, the items of the strip are not in a list the strip
    /// can modify, or a handler of <see cref="Closing" /> set
    /// <see cref="TabStripClosingEventArgs.Cancel" />. The item then stays in the strip.
    /// </returns>
    /// <remarks>
    /// When the closed tab is selected, the selection moves to the previous tab, or to the next tab
    /// when the closed tab is the first one, and is cleared when the tab was the only item.
    /// </remarks>
    public bool CloseTab(TabStripItem tabStripItem)
    {
        if (!tabStripItem.IsClosable)
        {
            return false;
        }

        if (!TabReorderHelper.TryResolveItemsList(this, out var list) ||
            !TabReorderHelper.CanMoveItems(list))
        {
            return false;
        }

        var index = TabReorderHelper.FindContainerIndex(this, list, tabStripItem);
        if (!TabReorderHelper.IsValidIndex(index, list.Count))
        {
            return false;
        }

        var item = list[index];
        var closingArgs = new TabStripClosingEventArgs(ClosingEvent, tabStripItem);
        RaiseEvent(closingArgs);

        if (closingArgs.Cancel || !tabStripItem.IsClosable ||
            !TabReorderHelper.TryGetCurrentItemIndex(this, list, tabStripItem, item, out index))
        {
            return false;
        }

        if (!TabReorderHelper.RemoveTab(this, list, tabStripItem, item, index))
        {
            return false;
        }

        var closedArgs = new TabStripClosedEventArgs(ClosedEvent, tabStripItem);
        RaiseEvent(closedArgs);

        return true;
    }

    /// <summary>
    /// Closes enabled, closable tabs except the specified tab. Canceling one close keeps that tab.
    /// </summary>
    /// <returns>
    /// The number removed, or zero when the operation is unavailable.
    /// </returns>
    public int CloseOtherTabs(TabStripItem tabStripItem) =>
        TabCloseOperations.Execute(this, tabStripItem, TabMenuAction.CloseOthers);

    /// <summary>
    /// Closes enabled, closable tabs in this control. Canceling one close keeps that tab.
    /// </summary>
    /// <returns>
    /// The number removed, or zero when the operation is unavailable.
    /// </returns>
    public int CloseAllTabs() =>
        TabCloseOperations.Execute(this, null, TabMenuAction.CloseAll);

    /// <summary>
    /// Closes enabled, closable tabs before the specified tab in collection order. Canceling one close keeps that tab.
    /// </summary>
    /// <returns>
    /// The number removed, or zero when the operation is unavailable.
    /// </returns>
    public int CloseTabsBefore(TabStripItem tabStripItem) =>
        TabCloseOperations.Execute(this, tabStripItem, TabMenuAction.CloseBefore);

    /// <summary>
    /// Closes enabled, closable tabs after the specified tab in collection order. Canceling one close keeps that tab.
    /// </summary>
    /// <returns>
    /// The number removed, or zero when the operation is unavailable.
    /// </returns>
    public int CloseTabsAfter(TabStripItem tabStripItem) =>
        TabCloseOperations.Execute(this, tabStripItem, TabMenuAction.CloseAfter);

    /// <summary>
    /// Prepares the tab from its data. An item template receives the original item, while
    /// the default label uses the header supplied by the data. Explicit tabs keep their content.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is not TabStripItem tabStripItem)
        {
            throw new ArgumentException("Expected a TabStripItem container.", nameof(container));
        }

        tabStripItem.TabStripPlacement = TabStripPlacement;
        if (item is not null and not Visual)
        {
            if (item is ITabItemData data && ItemTemplate is null)
            {
                tabStripItem.SetCurrentValue(ContentControl.ContentProperty, data.Header);
            }
            if (item is ITabItemData tabItemData)
            {
                if (!tabStripItem.IsSet(TabStripItem.IconProperty))
                {
                    tabStripItem.SetCurrentValue(TabStripItem.IconProperty, tabItemData.Icon);
                }
                if (!tabStripItem.IsSet(TabStripItem.CloseIconProperty))
                {
                    tabStripItem.SetCurrentValue(TabStripItem.CloseIconProperty, tabItemData.CloseIcon);
                }
                if (!tabStripItem.IsSet(TabStripItem.IsEnabledProperty))
                {
                    tabStripItem.SetCurrentValue(TabStripItem.IsEnabledProperty, tabItemData.IsEnabled);
                }
                if (!tabStripItem.IsSet(TabStripItem.IsAutoHideCloseButtonProperty))
                {
                    tabStripItem.SetCurrentValue(TabStripItem.IsAutoHideCloseButtonProperty, tabItemData.IsAutoHideCloseButton);
                }
            }
        }

        PrepareTabStripItem(tabStripItem, item, index);
        ConfigureTabStripItem(tabStripItem, item);
        tabStripItem.IsIconSlotReserved = _reserveIconSlot;
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        if (!_reserveIconSlot && container is TabStripItem { HasIcon: true })
        {
            UpdateIconSlotReservation();
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control element)
    {
        base.ClearContainerForItemOverride(element);
        if (element is TabStripItem tabStripItem)
        {
            tabStripItem.IsIconSlotReserved = false;
            if (tabStripItem.HasIcon)
            {
                UpdateIconSlotReservation();
            }
        }
    }

    /// <summary>
    /// Called after the item values are applied and before the owner supplies close button defaults.
    /// </summary>
    protected virtual void PrepareTabStripItem(TabStripItem tabStripItem, object? item, int index)
    {
    }

    /// <summary>
    /// Keeps the tabs, the header padding and the overflow list in step with property changes of the
    /// strip. The base member is called first.
    /// </summary>
    /// <remarks>
    /// A change of <see cref="TabStripPlacement" /> updates the placement pseudo-classes, the placement
    /// of every tab, the header padding and the icon slot reservation. A change of
    /// <see cref="HeaderStartEdgePadding" /> or <see cref="HeaderEndEdgePadding" /> updates the header
    /// padding. A change of <see cref="IsTabClosable" /> or <see cref="IsTabAutoHideCloseButton" />
    /// writes the new value onto every tab. A change of the selected index notifies the overflow list.
    /// </remarks>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TabStripPlacementProperty || change.Property == IsTabReorderEnabledProperty ||
            change.Property == TabActivationTriggerProperty || change.Property == ItemsSourceProperty ||
            (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled))
        {
            _interaction?.Cancel();
        }
        if (change.Property == SelectedIndexProperty)
        {
            _overflowSelectionChanged?.Invoke(this, EventArgs.Empty);
        }
        if (change.Property == TabStripPlacementProperty)
        {
            UpdatePseudoClasses();
            for (var i = 0; i < ItemCount; ++i)
            {
                var itemContainer = ContainerFromIndex(i);
                if (itemContainer is TabStripItem tabStripItem)
                {
                    tabStripItem.TabStripPlacement = TabStripPlacement;
                }
            }

            ConfigureEffectiveHeaderPadding();
            UpdateIconSlotReservation();
        }
        else if (change.Property == HeaderStartEdgePaddingProperty || change.Property == HeaderEndEdgePaddingProperty)
        {
            ConfigureEffectiveHeaderPadding();
        }
        if (change.Property == IsTabAutoHideCloseButtonProperty ||
            change.Property == IsTabClosableProperty)
        {
            if (Items.Count > 0)
            {
                for (int i = 0; i < ItemCount; i++)
                {
                    if ((ContainerFromIndex(i) ?? Items[i]) is TabStripItem tabStripItem)
                    {
                        ConfigureTabStripItem(tabStripItem, ItemsView[i]);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Draws the baseline of the strip along the edge that faces the content: the bottom edge for a
    /// strip placed at the top, the top edge for one placed at the bottom, the right edge for one placed
    /// at the left and the left edge for one placed at the right. The line uses <c>BorderBrush</c> and
    /// the left value of <c>BorderThickness</c>, made render-scale aware, and is drawn only while the
    /// strip has items. A derived override calls the base member to keep the line.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        if (Items.Count > 0)
        {
            Point startPoint      = default;
            Point endPoint        = default;
            var   borderThickness = BorderUtils.BuildRenderScaleAwareThickness(this, BorderThickness.Left);
            var   offsetDelta     = borderThickness / 2;
            if (TabStripPlacement == Dock.Top)
            {
                startPoint = new Point(0, Bounds.Height - offsetDelta);
                endPoint   = new Point(Bounds.Width, Bounds.Height - offsetDelta);
            }
            else if (TabStripPlacement == Dock.Right)
            {
                startPoint = new Point(offsetDelta, 0);
                endPoint   = new Point(offsetDelta, Bounds.Height);
            }
            else if (TabStripPlacement == Dock.Bottom)
            {
                startPoint = new Point(0, offsetDelta);
                endPoint   = new Point(Bounds.Width, offsetDelta);
            }
            else
            {
                startPoint = new Point(Bounds.Width - offsetDelta, 0);
                endPoint   = new Point(Bounds.Width - offsetDelta, Bounds.Height);
            }

            using var optionState = context.PushRenderOptions(new RenderOptions
            {
                EdgeMode = EdgeMode.Aliased
            });
            context.DrawLine(GetTabStripBorderPen(borderThickness), startPoint, endPoint);
        }
    }

    /// <summary>
    /// Drops a pending tab activation and a running tab reorder, detaches the strip from the tabs
    /// container of the old template and attaches it to the tabs container of the new template as its
    /// overflow owner, then refreshes the header padding and the icon slot reservation.
    /// </summary>
    /// <remarks>
    /// The base member is called between the detach and the attach step. A derived override calls it
    /// to keep both.
    /// </remarks>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _interaction?.Cancel();
        DetachTabScrollViewer();
        base.OnApplyTemplate(e);
        _headerScrollViewer = TabReorderHelper.FindTabScrollViewer(e.NameScope);
        _headerScrollViewer?.AttachOverflowOwner(this);
        ConfigureEffectiveHeaderPadding();
        UpdateIconSlotReservation();
    }

    /// <summary>
    /// Attaches the strip as the overflow owner of its tabs container, so that the overflow list follows
    /// the strip again after it was detached from a visual tree. The base member is called first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _headerScrollViewer?.AttachOverflowOwner(this);
    }

    /// <summary>
    /// Detaches the strip from its tabs container, so that the overflow list no longer follows it, and
    /// drops a pending tab activation and a running tab reorder. The base member is called last.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _headerScrollViewer?.DetachOverflowOwner(this);
        _interaction?.Cancel();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Decides whether a pointer event on a tab selects the tab. It follows
    /// <see cref="TabActivationTrigger" />: with <c>PointerReleased</c>, a tab is selected by the release of
    /// the left mouse button over the same tab on which it was pressed, while strip and tab are enabled; with
    /// <c>PointerPressed</c>, the press of the left mouse button selects the tab as the base member decides.
    /// A derived override calls the base member to keep this decision.
    /// </summary>
    protected override bool ShouldTriggerSelection(Visual selectable, PointerEventArgs eventArgs)
    {
        if (eventArgs.Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonReleased)
        {
            return TabActivationTrigger == TabActivationTrigger.PointerReleased &&
                   IsEffectivelyEnabled &&
                   selectable is Control { IsEffectivelyEnabled: true } &&
                   _interaction?.IsPendingRelease(selectable, eventArgs) == true;
        }

        return eventArgs.Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed &&
               TabActivationTrigger == TabActivationTrigger.PointerPressed &&
               base.ShouldTriggerSelection(selectable, eventArgs);
    }

    #region 实现 ITabMenuHost 接口

    TabMenuSession? ITabMenuHost.ActiveTabMenu { get; set; }

    void ITabMenuHost.NotifyTabContextMenuOpening(TabContextMenuOpeningEventArgs args) =>
        TabContextMenuOpening?.Invoke(this, args);

    bool ITabMenuHost.TryCloseTab(Control container) => container is TabStripItem tab && CloseTab(tab);

    #endregion

    #region 实现 ITabOverflowOwner 接口

    int ITabOverflowOwner.OverflowItemCount => ItemCount;

    int ITabOverflowOwner.OverflowSelectedIndex => SelectedIndex;

    INotifyCollectionChanged ITabOverflowOwner.OverflowItems => ItemsView;

    event EventHandler? ITabOverflowOwner.OverflowSelectionChanged
    {
        add => _overflowSelectionChanged += value;
        remove => _overflowSelectionChanged -= value;
    }

    Control? ITabOverflowOwner.GetOverflowContainer(int index) => ContainerFromIndex(index);

    object? ITabOverflowOwner.GetOverflowLogicalItem(int index) =>
        index >= 0 && index < ItemsView.Count ? ItemsView[index] : null;

    TabOverflowItem ITabOverflowOwner.CreateOverflowItem(int index, object? logicalItem, Control container)
    {
        if (container is not TabStripItem tabStripItem)
        {
            throw new ArgumentException("TabStrip overflow containers must be TabStripItem instances.", nameof(container));
        }

        return new TabOverflowItem(
            logicalItem,
            tabStripItem.Content,
            tabStripItem.ContentTemplate,
            tabStripItem.IsEffectivelyEnabled,
            index == SelectedIndex,
            tabStripItem.IsClosable);
    }

    bool ITabOverflowOwner.TryActivateOverflowItem(int index, object? logicalItem, Control container)
    {
        if (!IsCurrentOverflowEntry(index, logicalItem, container) || !container.IsEffectivelyEnabled)
        {
            return false;
        }

        container.BringIntoView();
        SelectedIndex = index;
        return true;
    }

    bool ITabOverflowOwner.TryCloseOverflowItem(int index, object? logicalItem, Control container)
    {
        return IsCurrentOverflowEntry(index, logicalItem, container) &&
               container is TabStripItem tabStripItem &&
               CloseTab(tabStripItem);
    }

    #endregion

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(TabPseudoClass.Top, TabStripPlacement == Dock.Top);
        PseudoClasses.Set(TabPseudoClass.Right, TabStripPlacement == Dock.Right);
        PseudoClasses.Set(TabPseudoClass.Bottom, TabStripPlacement == Dock.Bottom);
        PseudoClasses.Set(TabPseudoClass.Left, TabStripPlacement == Dock.Left);
    }

    private Pen GetTabStripBorderPen(double borderThickness)
    {
        if (_tabStripBorderPen is null ||
            !ReferenceEquals(_tabStripBorderPenBrush, BorderBrush) ||
            !double.Equals(_tabStripBorderPenThickness, borderThickness))
        {
            _tabStripBorderPenBrush     = BorderBrush;
            _tabStripBorderPenThickness = borderThickness;
            _tabStripBorderPen          = new Pen(BorderBrush, borderThickness);
        }

        return _tabStripBorderPen!;
    }

    private void ConfigureEffectiveHeaderPadding()
    {
        EffectiveHeaderPadding = TabStripPlacement is Dock.Top or Dock.Bottom
            ? new Thickness(HeaderStartEdgePadding, 0, HeaderEndEdgePadding, 0)
            : new Thickness(0, HeaderStartEdgePadding, 0, HeaderEndEdgePadding);
    }

    private void DetachTabScrollViewer()
    {
        if (_headerScrollViewer is { } scrollViewer)
        {
            scrollViewer.DetachOverflowOwner(this);
        }
        _headerScrollViewer = null;
    }

    private void HandleTabContextRequested(ContextRequestedEventArgs e)
    {
        if ((!IsTabContextMenuEnabled && TabContextMenu is null) || e.Handled ||
            GetContainerFromEventSource(e.Source) is not TabStripItem target)
        {
            return;
        }

        TabMenuSession.Request(this, target, e);
    }

    private void ConfigureTabStripItem(TabStripItem tabItem, object? item)
    {
        tabItem.SetValue(TabStripItem.IsClosableProperty,
            TabCloseOperations.ResolveIsClosable(item, IsTabClosable), BindingPriority.Template);
        tabItem.SetValue(TabStripItem.IsAutoHideCloseButtonProperty, IsTabAutoHideCloseButton, BindingPriority.Template);
    }

    private void UpdateIconSlotReservation()
    {
        var shouldReserve = (TabStripPlacement is Dock.Left or Dock.Right) && HasAnyTabStripItemIcon();
        if (_reserveIconSlot == shouldReserve)
        {
            return;
        }
        _reserveIconSlot = shouldReserve;

        foreach (var child in LogicalChildren)
        {
            if (child is TabStripItem tab)
            {
                tab.IsIconSlotReserved = shouldReserve;
            }
        }
    }

    private bool HasAnyTabStripItemIcon()
    {
        // A removal updates logical children before ItemCount and the presenter agree.
        // Read the same set of children that will receive the reservation.
        foreach (var child in LogicalChildren)
        {
            if (child is TabStripItem { HasIcon: true })
            {
                return true;
            }
        }
        return false;
    }

    private bool IsCurrentOverflowEntry(int index, object? logicalItem, Control container)
    {
        return index >= 0 &&
               index < ItemsView.Count &&
               ReferenceEquals(ContainerFromIndex(index), container) &&
               Equals(ItemsView[index], logicalItem);
    }
}

/// <summary>
/// Carries the data of the <see cref="BaseTabStrip.Closing" /> event.
/// </summary>
public class TabStripClosingEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the arguments of a <see cref="BaseTabStrip.Closing" /> event for the tab that is about
    /// to be closed.
    /// </summary>
    public TabStripClosingEventArgs(RoutedEvent routedEvent, TabStripItem tabStripItem)
        : base(routedEvent)
    {
        TabStripItem = tabStripItem;
    }

    /// <summary>
    /// The tab that is about to be closed.
    /// </summary>
    public TabStripItem TabStripItem { get; }
    /// <summary>
    /// Set to <see langword="true" /> to keep the tab open: the strip then leaves its item in place and
    /// does not raise <see cref="BaseTabStrip.Closed" />.
    /// </summary>
    public bool Cancel { get; set; }
}

/// <summary>
/// Carries the data of the <see cref="BaseTabStrip.Closed" /> event.
/// </summary>
public class TabStripClosedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the arguments of a <see cref="BaseTabStrip.Closed" /> event for the tab that was closed.
    /// </summary>
    public TabStripClosedEventArgs(RoutedEvent routedEvent, TabStripItem tabStripItem)
        : base(routedEvent)
    {
        TabStripItem = tabStripItem;
    }

    /// <summary>
    /// The tab that was closed.
    /// </summary>
    public TabStripItem TabStripItem { get; }
}
