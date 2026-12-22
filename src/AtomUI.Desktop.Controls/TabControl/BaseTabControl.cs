using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Base class of the desktop tab controls <see cref="TabControl" /> and <see cref="CardTabControl" />. It
/// presents the items as tabs in a tab strip above, below or beside the content of the selected tab, draws
/// the separator line along the tab strip, and provides tab closing, drag reordering and the overflow list
/// of the tabs that do not fit in the tab strip.
/// </summary>
/// <remarks>
/// One tab stays selected as long as there are items, and every item is presented by a <see cref="TabItem" />.
/// </remarks>
public class BaseTabControl : AbstractTabControl, IMotionAwareControl, ITabOverflowOwner, ITabMenuHost
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="TabStripPlacement" /> property.
    /// </summary>
    public new static readonly StyledProperty<Dock> TabStripPlacementProperty =
        AbstractTabControl.TabStripPlacementProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="BorderDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> BorderDashArrayProperty =
        AvaloniaProperty.Register<BaseTabControl, IReadOnlyList<double>?>(nameof(BorderDashArray));

    /// <summary>
    /// Identifies the <see cref="BorderDashOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<double> BorderDashOffsetProperty =
        AvaloniaProperty.Register<BaseTabControl, double>(nameof(BorderDashOffset));

    /// <summary>
    /// Identifies the <see cref="HorizontalContentAlignment" /> property.
    /// </summary>
    public static readonly StyledProperty<HorizontalAlignment> HorizontalContentAlignmentProperty =
        ContentControl.HorizontalContentAlignmentProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="VerticalContentAlignment" /> property.
    /// </summary>
    public static readonly StyledProperty<VerticalAlignment> VerticalContentAlignmentProperty =
        ContentControl.VerticalContentAlignmentProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="ContentTemplate" /> property.
    /// </summary>
    public new static readonly StyledProperty<IDataTemplate?> ContentTemplateProperty =
        AbstractTabControl.ContentTemplateProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="OverflowPopupTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OverflowPopupTemplateProperty =
        AvaloniaProperty.Register<BaseTabControl, IDataTemplate?>(nameof(OverflowPopupTemplate));

    /// <summary>
    /// Identifies the <see cref="SelectedContent" /> property.
    /// </summary>
    public new static readonly DirectProperty<BaseTabControl, object?> SelectedContentProperty =
        AbstractTabControl.SelectedContentProperty.AddOwner<BaseTabControl>(owner => owner.SelectedContent);

    /// <summary>
    /// Identifies the <see cref="SelectedContentTemplate" /> property.
    /// </summary>
    public new static readonly DirectProperty<BaseTabControl, IDataTemplate?> SelectedContentTemplateProperty =
        AbstractTabControl.SelectedContentTemplateProperty.AddOwner<BaseTabControl>(owner => owner.SelectedContentTemplate);

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="TabStripAlignment" /> property.
    /// </summary>
    public static readonly StyledProperty<TabStripAlignment> TabStripAlignmentProperty =
        AvaloniaProperty.Register<BaseTabControl, TabStripAlignment>(nameof(TabStripAlignment), TabStripAlignment.Start);

    /// <summary>
    /// Identifies the <see cref="IsTabReorderEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabReorderEnabledProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(IsTabReorderEnabled));

    /// <summary>
    /// Identifies the <see cref="TabActivationTrigger" /> property.
    /// </summary>
    public static readonly StyledProperty<TabActivationTrigger> TabActivationTriggerProperty =
        AvaloniaProperty.Register<BaseTabControl, TabActivationTrigger>(
            nameof(TabActivationTrigger),
            TabActivationTrigger.PointerReleased);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public new static readonly StyledProperty<bool> IsMotionEnabledProperty =
        AbstractTabControl.IsMotionEnabledProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="HeaderStartEdgePadding" /> property.
    /// </summary>
    public static readonly StyledProperty<double> HeaderStartEdgePaddingProperty =
        AvaloniaProperty.Register<BaseTabControl, double>(nameof (HeaderStartEdgePadding));

    /// <summary>
    /// Identifies the <see cref="HeaderEndEdgePadding" /> property.
    /// </summary>
    public static readonly StyledProperty<double> HeaderEndEdgePaddingProperty =
        AvaloniaProperty.Register<BaseTabControl, double>(nameof (HeaderEndEdgePadding));

    /// <summary>
    /// Identifies the <see cref="ContentPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<BaseTabControl, Thickness>(nameof (ContentPadding));

    /// <summary>
    /// Identifies the <see cref="TabAndContentGutter" /> property.
    /// </summary>
    public static readonly StyledProperty<double> TabAndContentGutterProperty =
        AvaloniaProperty.Register<BaseTabControl, double>(nameof(TabAndContentGutter));

    /// <summary>
    /// Identifies the <see cref="HeaderStartExtraContent" /> property.
    /// </summary>
    public new static readonly StyledProperty<object?> HeaderStartExtraContentProperty =
        AbstractTabControl.HeaderStartExtraContentProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="HeaderStartExtraContentTemplate" /> property.
    /// </summary>
    public new static readonly StyledProperty<IDataTemplate?> HeaderStartExtraContentTemplateProperty =
        AbstractTabControl.HeaderStartExtraContentTemplateProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="HeaderEndExtraContent" /> property.
    /// </summary>
    public new static readonly StyledProperty<object?> HeaderEndExtraContentProperty =
        AbstractTabControl.HeaderEndExtraContentProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="HeaderEndExtraContentTemplate" /> property.
    /// </summary>
    public new static readonly StyledProperty<IDataTemplate?> HeaderEndExtraContentTemplateProperty =
        AbstractTabControl.HeaderEndExtraContentTemplateProperty.AddOwner<BaseTabControl>();

    /// <summary>
    /// Identifies the <see cref="IsTabContextMenuEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabContextMenuEnabledProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(IsTabContextMenuEnabled));

    /// <summary>
    /// Identifies the <see cref="IsSelectOnRightClick" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSelectOnRightClickProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(IsSelectOnRightClick));

    /// <summary>
    /// Identifies the <see cref="TabContextMenu" /> property.
    /// </summary>
    public static readonly StyledProperty<TabContextMenu?> TabContextMenuProperty =
        AvaloniaProperty.Register<BaseTabControl, TabContextMenu?>(nameof(TabContextMenu));

    /// <summary>
    /// Identifies the <see cref="IsTabClosable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabClosableProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(IsTabClosable));

    /// <summary>
    /// Identifies the <see cref="IsTabAutoHideCloseButton" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTabAutoHideCloseButtonProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(IsTabAutoHideCloseButton));

    /// <summary>
    /// Identifies the <see cref="TabStripMargin" /> property.
    /// </summary>
    public static readonly DirectProperty<BaseTabControl, Thickness> TabStripMarginProperty =
        AvaloniaProperty.RegisterDirect<BaseTabControl, Thickness>(nameof(TabStripMargin),
            o => o.TabStripMargin,
            (o, v) => o.TabStripMargin = v);

    /// <summary>
    /// Edge of the control that holds the tab strip; the content of the selected tab takes the remaining space.
    /// The default is <see cref="Dock.Top" />.
    /// </summary>
    /// <remarks>
    /// The value is copied to every <see cref="TabItem" />, it places <see cref="TabAndContentGutter" /> between
    /// the tab strip and the content, and it decides which edges <see cref="HeaderStartEdgePadding" /> and
    /// <see cref="HeaderEndEdgePadding" /> pad. The separator line runs along the side of the tab strip that
    /// faces the content.
    /// </remarks>
    public new Dock TabStripPlacement
    {
        get => GetValue(TabStripPlacementProperty);
        set => SetValue(TabStripPlacementProperty, value);
    }

    /// <summary>
    /// Dash pattern of the frame border around the whole control, given as alternating dash and gap lengths of
    /// the <c>BorderBrush</c> stroke. <see langword="null" />, the default, draws a solid border.
    /// </summary>
    /// <remarks>
    /// The separator line along the tab strip is drawn by <see cref="Render" /> and stays solid.
    /// </remarks>
    public IReadOnlyList<double>? BorderDashArray
    {
        get => GetValue(BorderDashArrayProperty);
        set => SetValue(BorderDashArrayProperty, value);
    }

    /// <summary>
    /// Position within the dash pattern of <see cref="BorderDashArray" /> where the frame border stroke starts.
    /// The default is 0, the start of the first dash.
    /// </summary>
    public double BorderDashOffset
    {
        get => GetValue(BorderDashOffsetProperty);
        set => SetValue(BorderDashOffsetProperty, value);
    }

    /// <summary>
    /// Horizontal alignment of the content of the selected tab inside the content area, which is inset by
    /// <see cref="ContentPadding" />.
    /// </summary>
    public HorizontalAlignment HorizontalContentAlignment
    {
        get => GetValue(HorizontalContentAlignmentProperty);
        set => SetValue(HorizontalContentAlignmentProperty, value);
    }

    /// <summary>
    /// Vertical alignment of the content of the selected tab inside the content area, which is inset by
    /// <see cref="ContentPadding" />.
    /// </summary>
    public VerticalAlignment VerticalContentAlignment
    {
        get => GetValue(VerticalContentAlignmentProperty);
        set => SetValue(VerticalContentAlignmentProperty, value);
    }

    /// <summary>
    /// Template used to present the content of the selected tab when the tab item has no
    /// <c>ContentTemplate</c> of its own. The default is <see langword="null" />, which leaves the choice to the
    /// content presenter.
    /// </summary>
    public new IDataTemplate? ContentTemplate
    {
        get => GetValue(ContentTemplateProperty);
        set => SetValue(ContentTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used to present tabs that are not fully visible in the tab viewport.
    /// The template data item is a <see cref="TabOverflowPopupContext" />.
    /// </summary>
    public IDataTemplate? OverflowPopupTemplate
    {
        get => GetValue(OverflowPopupTemplateProperty);
        set => SetValue(OverflowPopupTemplateProperty, value);
    }

    /// <summary>
    /// Content of the selected tab, presented in the content area with <see cref="SelectedContentTemplate" />.
    /// The control updates the value when the selection or the items change; it is <see langword="null" /> when no
    /// tab is selected.
    /// </summary>
    public new object? SelectedContent
    {
        get => base.SelectedContent;
        internal set => base.SelectedContent = value;
    }

    /// <summary>
    /// Template used to present <see cref="SelectedContent" />: the <c>ContentTemplate</c> of the selected tab
    /// item, or <see cref="ContentTemplate" /> when the tab item has none. It is <see langword="null" /> when no
    /// tab is selected.
    /// </summary>
    public new IDataTemplate? SelectedContentTemplate
    {
        get => base.SelectedContentTemplate;
        internal set => base.SelectedContentTemplate = value;
    }

    /// <summary>
    /// Size grade of the tabs (<c>Large</c>, <c>Middle</c> or <c>Small</c>). The value is copied to every
    /// <see cref="TabItem" />.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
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
    /// Enables reordering the tabs by dragging them with the left mouse button. The default is
    /// <see langword="false" />.
    /// </summary>
    /// <remarks>
    /// A drag starts only while the control and the pressed tab are enabled, the control has more than one tab
    /// and the press did not start on a button inside the tab, such as its close button. The move is committed
    /// when the button is released and reports <see cref="TabReordering" /> and <see cref="TabReordered" />.
    /// </remarks>
    public bool IsTabReorderEnabled
    {
        get => GetValue(IsTabReorderEnabledProperty);
        set => SetValue(IsTabReorderEnabledProperty, value);
    }

    /// <summary>
    /// Pointer event that selects a tab: pressing the left button on it (<c>PointerPressed</c>) or releasing it
    /// over the tab (<c>PointerReleased</c>, the default).
    /// </summary>
    /// <remarks>
    /// With <c>PointerReleased</c>, the release must belong to the press that started on the same tab, must end
    /// inside the tab, and neither the control nor the tab may be disabled.
    /// </remarks>
    public TabActivationTrigger TabActivationTrigger
    {
        get => GetValue(TabActivationTriggerProperty);
        set => SetValue(TabActivationTriggerProperty, value);
    }

    /// <summary>
    /// Controls whether the selection indicator and the scroll that centers the selected tab
    /// (<c>IsSelectedItemCentered</c>) animate when the selection changes. When <see langword="false" />, both
    /// take their new position at once.
    /// </summary>
    /// <remarks>
    /// The control theme sets the value from the <c>EnableMotion</c> token, so clearing a local value falls back
    /// to that token. The value is also passed to every <see cref="TabItem" /> and to the tab scroll viewer.
    /// </remarks>
    public new bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Empty space between the start of the control and the tab strip header, which holds the extra contents and
    /// the tabs. It pads the left edge for <see cref="Dock.Top" /> and <see cref="Dock.Bottom" />, and the top
    /// edge for <see cref="Dock.Left" /> and <see cref="Dock.Right" />. The default is 0.
    /// </summary>
    public double HeaderStartEdgePadding
    {
        get => GetValue(HeaderStartEdgePaddingProperty);
        set => SetValue(HeaderStartEdgePaddingProperty, value);
    }

    /// <summary>
    /// Empty space between the tab strip header, which holds the extra contents and the tabs, and the end of the
    /// control. It pads the right edge for <see cref="Dock.Top" /> and <see cref="Dock.Bottom" />, and the bottom
    /// edge for <see cref="Dock.Left" /> and <see cref="Dock.Right" />. The default is 0.
    /// </summary>
    public double HeaderEndEdgePadding
    {
        get => GetValue(HeaderEndEdgePaddingProperty);
        set => SetValue(HeaderEndEdgePaddingProperty, value);
    }

    /// <summary>
    /// Empty space between the frame of the control and the content of the selected tab. It does not pad the tab
    /// strip. The default is 0.
    /// </summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>
    /// Gap between the tab strip and the content of the selected tab, placed on the side of the tab strip that
    /// faces the content. The default is 0; the <see cref="TabControl" /> and <see cref="CardTabControl" /> themes
    /// set it from their token of the same name.
    /// </summary>
    public double TabAndContentGutter
    {
        get => GetValue(TabAndContentGutterProperty);
        set => SetValue(TabAndContentGutterProperty, value);
    }

    /// <summary>
    /// Extra content placed at the start of the tab strip header, in front of the tab items: on the left of a
    /// horizontal tab strip and at the top of a vertical one. The default is <see langword="null" />, which shows
    /// nothing.
    /// </summary>
    [DependsOn(nameof(HeaderStartExtraContentTemplate))]
    public new object? HeaderStartExtraContent
    {
        get => GetValue(HeaderStartExtraContentProperty);
        set => SetValue(HeaderStartExtraContentProperty, value);
    }

    /// <summary>
    /// Template used to build <see cref="HeaderStartExtraContent" />. The default is <see langword="null" />,
    /// which leaves the choice of a template to the content presenter.
    /// </summary>
    public new IDataTemplate? HeaderStartExtraContentTemplate
    {
        get => GetValue(HeaderStartExtraContentTemplateProperty);
        set => SetValue(HeaderStartExtraContentTemplateProperty, value);
    }

    /// <summary>
    /// Extra content placed at the end of the tab strip header, behind the tab items: on the right of a
    /// horizontal tab strip and at the bottom of a vertical one. The default is <see langword="null" />, which
    /// shows nothing.
    /// </summary>
    [DependsOn(nameof(HeaderEndExtraContentTemplate))]
    public new object? HeaderEndExtraContent
    {
        get => GetValue(HeaderEndExtraContentProperty);
        set => SetValue(HeaderEndExtraContentProperty, value);
    }

    /// <summary>
    /// Template used to build <see cref="HeaderEndExtraContent" />. The default is <see langword="null" />,
    /// which leaves the choice of a template to the content presenter.
    /// </summary>
    public new IDataTemplate? HeaderEndExtraContentTemplate
    {
        get => GetValue(HeaderEndExtraContentTemplateProperty);
        set => SetValue(HeaderEndExtraContentTemplateProperty, value);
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
    /// Writes <see cref="TabItem.IsAutoHideCloseButton" /> onto every tab: while <see langword="true" />, the
    /// close button of a closable tab stays transparent until the pointer is over the tab. The default is
    /// <see langword="false" />.
    /// </summary>
    /// <remarks>
    /// The value is written at template priority, so a value set on the tab or supplied by an
    /// <see cref="ITabItemData" /> item wins. It has no effect on tabs that are not closable.
    /// </remarks>
    public bool IsTabAutoHideCloseButton
    {
        get => GetValue(IsTabAutoHideCloseButtonProperty);
        set => SetValue(IsTabAutoHideCloseButtonProperty, value);
    }

    private Thickness _tabStripMargin;

    /// <summary>
    /// Margin applied around the tab strip header container based on <see cref="TabControl.TabStripPlacement" />.
    /// </summary>
    public Thickness TabStripMargin
    {
        get => _tabStripMargin;
        internal set => SetAndRaise(TabStripMarginProperty, ref _tabStripMargin, value);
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
    public static readonly RoutedEvent<TabClosingEventArgs> ClosingEvent =
        RoutedEvent.Register<BaseTabControl, TabClosingEventArgs>(nameof(Closing), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="Closed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<TabClosedEventArgs> ClosedEvent =
        RoutedEvent.Register<BaseTabControl, TabClosedEventArgs>(nameof(Closed), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised before a tab is closed by <see cref="CloseTab" />, while its item is still in the items list.
    /// </summary>
    /// <remarks>
    /// A handler sets <see cref="TabClosingEventArgs.Cancel" /> to <see langword="true" /> to keep the tab: the
    /// item then stays in the list and <see cref="Closed" /> is not raised.
    /// </remarks>
    public event EventHandler<TabClosingEventArgs>? Closing
    {
        add => AddHandler(ClosingEvent, value);
        remove => RemoveHandler(ClosingEvent, value);
    }

    /// <summary>
    /// Raised after a tab was closed by <see cref="CloseTab" /> and its item was removed from the items list,
    /// after the selection was updated.
    /// </summary>
    public event EventHandler<TabClosedEventArgs>? Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>
    /// Raised before a drag reorder moves a tab to another index, at the end of the drag.
    /// </summary>
    /// <remarks>
    /// A handler sets <see cref="TabReorderingEventArgs.Cancel" /> to <see langword="true" /> to keep the original
    /// order: the item is not moved and <see cref="TabReordered" /> is not raised.
    /// </remarks>
    public event EventHandler<TabReorderingEventArgs>? TabReordering
    {
        add => AddHandler(TabReorderingEvent, value);
        remove => RemoveHandler(TabReorderingEvent, value);
    }

    /// <summary>
    /// Raised after a drag reorder moved a tab to another index and the selection was updated.
    /// </summary>
    /// <remarks>
    /// Not raised when the drop leaves the tab at its index or when <see cref="TabReordering" /> was canceled.
    /// </remarks>
    public event EventHandler<TabReorderedEventArgs>? TabReordered
    {
        add => AddHandler(TabReorderedEvent, value);
        remove => RemoveHandler(TabReorderedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> UseSeparatorTokenResourcesProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(UseSeparatorTokenResources));

    internal static readonly StyledProperty<bool> UseCardRadiusTokenResourcesProperty =
        AvaloniaProperty.Register<BaseTabControl, bool>(nameof(UseCardRadiusTokenResources));

    internal static readonly DirectProperty<BaseTabControl, Thickness> EffectiveHeaderPaddingProperty =
        AvaloniaProperty.RegisterDirect<BaseTabControl, Thickness>(nameof(EffectiveHeaderPadding),
            o => o.EffectiveHeaderPadding,
            (o, v) => o.EffectiveHeaderPadding = v);

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Flyout.IsPopupPinnedOpenProperty.AddOwner<BaseTabControl>();

    internal bool UseSeparatorTokenResources
    {
        get => GetValue(UseSeparatorTokenResourcesProperty);
        set => SetValue(UseSeparatorTokenResourcesProperty, value);
    }

    internal bool UseCardRadiusTokenResources
    {
        get => GetValue(UseCardRadiusTokenResourcesProperty);
        set => SetValue(UseCardRadiusTokenResourcesProperty, value);
    }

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
        RoutedEvent.Register<BaseTabControl, TabReorderingEventArgs>(nameof(TabReordering), RoutingStrategies.Bubble);

    internal static readonly RoutedEvent<TabReorderedEventArgs> TabReorderedEvent =
        RoutedEvent.Register<BaseTabControl, TabReorderedEventArgs>(nameof(TabReordered), RoutingStrategies.Bubble);

    #endregion

    #region 内部协作 API

    internal IBrush? SeparatorBorderBrush { get; private set; }

    internal Thickness SeparatorBorderThickness { get; private set; }

    internal TabScrollViewer? HeaderScrollViewer => _headerScrollViewer;

    internal TabInteraction Interaction => _interaction ??= new TabInteraction(this);

    internal void RefreshReorderedContent() => UpdateSelectedContent();

    internal ItemsPresenter? ItemsPresenterPart { get; private set; }

    internal void NotifyTabItemIconStateChanged()
    {
        UpdateIconSlotReservation();
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel =
        new(() => new StackPanel());

    private const int SeparatorResourceCount = 2;
    private OwnerTokenSet? _chromeTokens;
    private Panel? _alignWrapper;
    private Point _tabStripBorderStartPoint;
    private Point _tabStripBorderEndPoint;
    private Pen? _tabStripBorderPen;
    private IBrush? _tabStripBorderPenBrush;
    private double _tabStripBorderPenThickness;
    private TabScrollViewer? _headerScrollViewer;
    private EventHandler? _overflowSelectionChanged;
    private TabInteraction? _interaction;
    private bool _reserveIconSlot;

    static BaseTabControl()
    {
        ContextRequestedEvent.AddClassHandler<BaseTabControl>(static (owner, e) =>
            owner.HandleTabContextRequested(e), RoutingStrategies.Bubble);
        SelectionModeProperty.OverrideDefaultValue<BaseTabControl>(SelectionMode.AlwaysSelected);
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<BaseTabControl>(false);
        ItemsPanelProperty.OverrideDefaultValue<BaseTabControl>(DefaultPanel);
        AffectsRender<BaseTabControl>(UseLayoutRoundingProperty);
        AffectsMeasure<BaseTabControl>(TabStripMarginProperty, TabAndContentGutterProperty, TabStripPlacementProperty);
    }

    /// <summary>
    /// Always <see langword="true" />: the base class binds no selection indicator when the template is
    /// applied and selects no tab on a left button release. A control that shows an indicator binds its own
    /// template parts itself through <c>SetCustomIndicatorParts</c>, and <see cref="TabItem" /> updates the
    /// selection from the release.
    /// </summary>
    private protected override bool UsesCustomIndicatorTransition => true;

    /// <summary>
    /// The corner radius of the control, read from the token resource that <c>CardRadiusKeys</c> gives for
    /// the current <c>SizeType</c>, or the default while <c>UseCardRadiusTokenResources</c> is
    /// <see langword="false" /> or no keys are given. It changes only through the chrome style refresh, which
    /// then calls <c>OnCardRadiusChanged</c>.
    /// </summary>
    private protected CornerRadius CardRadius { get; private set; }

    /// <summary>
    /// The resource keys of the border-radius tokens watched while <c>UseCardRadiusTokenResources</c> is
    /// <see langword="true" />, one for each size type in the order small, middle and large. The base property
    /// returns <see langword="null" />, which keeps <c>CardRadius</c> at its default.
    /// </summary>
    private protected virtual object[]? CardRadiusKeys => null;

    private protected TabInteraction? ActiveInteraction => _interaction;

    /// <summary>
    /// Closes a tab by removing its item from the items list. <see cref="Closing" /> is raised first, and a
    /// handler cancels the close by setting <see cref="TabClosingEventArgs.Cancel" />; <see cref="Closed" /> is
    /// raised after the item was removed.
    /// </summary>
    /// <param name="tabItem">
    /// The tab container to close.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the item was removed; <see langword="false" /> when the tab is not closable,
    /// its item is not found in the items list, the list cannot be changed or the close was canceled.
    /// </returns>
    /// <remarks>
    /// When the closed tab was selected, the tab before it is selected instead, or the tab after it when the
    /// first tab is closed. Nothing is selected when the last tab is closed.
    /// </remarks>
    public bool CloseTab(TabItem tabItem)
    {
        if (!tabItem.IsClosable)
        {
            return false;
        }

        if (!TabReorderHelper.TryResolveItemsList(this, out var list) ||
            !TabReorderHelper.CanMoveItems(list))
        {
            return false;
        }

        var index = TabReorderHelper.FindContainerIndex(this, list, tabItem);
        if (!TabReorderHelper.IsValidIndex(index, list.Count))
        {
            return false;
        }

        var item = list[index];
        var closingArgs = new TabClosingEventArgs(ClosingEvent, tabItem);
        RaiseEvent(closingArgs);

        if (closingArgs.Cancel || !tabItem.IsClosable ||
            !TabReorderHelper.TryGetCurrentItemIndex(this, list, tabItem, item, out index))
        {
            return false;
        }

        if (!TabReorderHelper.RemoveTab(this, list, tabItem, item, index))
        {
            return false;
        }

        var closedArgs = new TabClosedEventArgs(ClosedEvent, tabItem);
        RaiseEvent(closedArgs);

        return true;
    }

    /// <summary>
    /// Closes enabled, closable tabs except the specified tab. Canceling one close keeps that tab.
    /// </summary>
    /// <returns>
    /// The number removed, or zero when the operation is unavailable.
    /// </returns>
    public int CloseOtherTabs(TabItem tabItem) =>
        TabCloseOperations.Execute(this, tabItem, TabMenuAction.CloseOthers);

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
    public int CloseTabsBefore(TabItem tabItem) =>
        TabCloseOperations.Execute(this, tabItem, TabMenuAction.CloseBefore);

    /// <summary>
    /// Closes enabled, closable tabs after the specified tab in collection order. Canceling one close keeps that tab.
    /// </summary>
    /// <returns>
    /// The number removed, or zero when the operation is unavailable.
    /// </returns>
    public int CloseTabsAfter(TabItem tabItem) =>
        TabCloseOperations.Execute(this, tabItem, TabMenuAction.CloseAfter);

    /// <summary>
    /// Resolves the template parts when the template is applied: the items presenter, the tab scroll viewer,
    /// which then takes this control as its overflow owner, and the alignment wrapper that positions the
    /// separator line. It then copies <see cref="TabStripPlacement" /> to the tabs and updates the tab strip
    /// margin and the header padding. A pending tab activation and a running drag reorder are canceled first.
    /// </summary>
    /// <remarks>
    /// An override must call the base method, and should do so before it looks up its own parts.
    /// </remarks>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _interaction?.Cancel();
        DetachTabScrollViewer();
        base.OnApplyTemplate(e);

        ItemsPresenterPart = e.NameScope.Find<ItemsPresenter>("PART_ItemsPresenter");
        ItemsPresenterPart?.ApplyTemplate();
        _headerScrollViewer = TabReorderHelper.FindTabScrollViewer(e.NameScope);
        _headerScrollViewer?.AttachOverflowOwner(this);

        UpdateIconSlotReservation();

        // Set TabNavigation to Once on the panel if not already set and
        // forward the TabOnceActiveElement to the panel.
        if (ItemsPresenterPart?.Panel is { } panel)
        {
            if (!panel.IsSet(KeyboardNavigation.TabNavigationProperty))
            {
                panel.SetCurrentValue(
                    KeyboardNavigation.TabNavigationProperty,
                    KeyboardNavigationMode.Once);
            }
            KeyboardNavigation.SetTabOnceActiveElement(
                panel,
                KeyboardNavigation.GetTabOnceActiveElement(this));
        }

        _alignWrapper = e.NameScope.Find<Panel>("PART_AlignWrapper");
        HandlePlacementChanged();
    }

    /// <summary>
    /// Refreshes the subscription to the separator and card radius tokens and registers this control as the
    /// overflow owner of its tab scroll viewer. The base method runs first.
    /// </summary>
    /// <remarks>
    /// An override must call the base method.
    /// </remarks>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateChromeTokenSubscription();
        _headerScrollViewer?.AttachOverflowOwner(this);
    }

    /// <summary>
    /// Disposes the token subscription, unregisters this control from its tab scroll viewer, and cancels a
    /// pending tab activation and a running drag reorder without committing it. The base method runs last.
    /// </summary>
    /// <remarks>
    /// An override must call the base method.
    /// </remarks>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _chromeTokens?.Dispose();
        _chromeTokens = null;
        _headerScrollViewer?.DetachOverflowOwner(this);
        _interaction?.Cancel();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Decides whether a left button press or release on a tab selects the tab, following
    /// <see cref="TabActivationTrigger" />.
    /// </summary>
    /// <param name="selectable">
    /// The tab that received the pointer event.
    /// </param>
    /// <param name="eventArgs">
    /// The pointer event.
    /// </param>
    /// <returns>
    /// For a release: <see langword="true" /> only when the trigger is <c>PointerReleased</c>, the control and the
    /// tab are enabled, and the release ends the press that started on the same tab inside its bounds. For a
    /// press: the result of the base method when the trigger is <c>PointerPressed</c>, otherwise
    /// <see langword="false" />.
    /// </returns>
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

    /// <summary>
    /// Updates the selection for an input event on a tab container. A focus change that was not caused by
    /// directional keys never selects the tab.
    /// </summary>
    /// <param name="container">
    /// The tab container that raised the event.
    /// </param>
    /// <param name="eventArgs">
    /// The input event.
    /// </param>
    /// <returns>
    /// <see langword="false" /> for a <see cref="FocusChangedEventArgs" /> whose navigation method is not
    /// <see cref="NavigationMethod.Directional" />; otherwise the result of the base method.
    /// </returns>
    public override bool UpdateSelectionFromEvent(Control container, RoutedEventArgs eventArgs)
    {
        if (eventArgs is FocusChangedEventArgs { NavigationMethod: not NavigationMethod.Directional })
        {
            return false;
        }

        return base.UpdateSelectionFromEvent(container, eventArgs);
    }

    /// <summary>
    /// Creates the container for an item: always a new <see cref="TabItem" />.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new TabItem();
    }

    /// <summary>
    /// Decides whether an item needs a container: an item that is not a <see cref="TabItem" /> does, an item that
    /// already is one is its own container.
    /// </summary>
    /// <param name="item">
    /// The item to present.
    /// </param>
    /// <param name="index">
    /// The index of the item.
    /// </param>
    /// <param name="recycleKey">
    /// Receives the key that a recycled container must match for this item.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the item needs a container, otherwise <see langword="false" />.
    /// </returns>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<TabItem>(item, out recycleKey);
    }

    /// <summary>
    /// Prepares the tab from its data. An item template receives the original item, while
    /// the default label uses the header supplied by the data. Explicit tabs keep their content.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is not TabItem tabItem)
        {
            throw new ArgumentException("Expected a TabItem container.", nameof(container));
        }

        tabItem.TabStripPlacement = TabStripPlacement;
        if (item is not null and not Visual)
        {
            if (!tabItem.IsSet(ContentControl.ContentProperty))
            {
                tabItem.SetCurrentValue(ContentControl.ContentProperty, item);
            }
            if (!tabItem.IsSet(TabItem.HeaderProperty))
            {
                var header = ItemTemplate is null && item is IHeadered headered ? headered.Header : item;
                tabItem.SetCurrentValue(TabItem.HeaderProperty, header);
            }
            if (ItemTemplate is not null && !tabItem.IsSet(TabItem.HeaderTemplateProperty))
            {
                tabItem.SetCurrentValue(TabItem.HeaderTemplateProperty, ItemTemplate);
            }
            if (item is ITabItemData tabItemData)
            {
                if (!tabItem.IsSet(TabItem.IconProperty))
                {
                    tabItem.SetCurrentValue(TabItem.IconProperty, tabItemData.Icon);
                }
                if (!tabItem.IsSet(TabItem.CloseIconProperty))
                {
                    tabItem.SetCurrentValue(TabItem.CloseIconProperty, tabItemData.CloseIcon);
                }
                if (!tabItem.IsSet(TabItem.IsEnabledProperty))
                {
                    tabItem.SetCurrentValue(TabItem.IsEnabledProperty, tabItemData.IsEnabled);
                }
                if (!tabItem.IsSet(TabItem.IsAutoHideCloseButtonProperty))
                {
                    tabItem.SetCurrentValue(TabItem.IsAutoHideCloseButtonProperty, tabItemData.IsAutoHideCloseButton);
                }
            }
        }

        PrepareTabItem(tabItem, item, index);
        ConfigureTabItem(tabItem, item);
        tabItem.IsIconSlotReserved = _reserveIconSlot;
        if (index == SelectedIndex)
        {
            UpdateSelectedContent(container);
        }
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        if (!_reserveIconSlot && container is TabItem { HasIcon: true })
        {
            UpdateIconSlotReservation();
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control element)
    {
        base.ClearContainerForItemOverride(element);
        if (element is TabItem tabItem)
        {
            tabItem.IsIconSlotReserved = false;
            if (tabItem.HasIcon)
            {
                UpdateIconSlotReservation();
            }
        }
        UpdateSelectedContent();
    }

    /// <summary>
    /// Called after the item values are applied and before the owner supplies close button defaults.
    /// </summary>
    protected virtual void PrepareTabItem(TabItem tabItem, object? item, int index)
    {
    }

    /// <summary>
    /// Reacts to property changes after the base method: it refreshes the token subscription, copies
    /// <see cref="TabStripPlacement" /> to the tabs, updates the tab strip margin and the header padding,
    /// forwards <c>TabOnceActiveElement</c> to the items panel, rewrites <see cref="IsTabClosable" /> and
    /// <see cref="IsTabAutoHideCloseButton" /> on the tabs, and tells the overflow popup about selection changes.
    /// </summary>
    /// <remarks>
    /// An override must call the base method.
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
        if ((change.Property == UseSeparatorTokenResourcesProperty || change.Property == UseCardRadiusTokenResourcesProperty) &&
            this.IsAttachedToVisualTree())
        {
            UpdateChromeTokenSubscription();
        }
        else if (change.Property == SizeTypeProperty && _chromeTokens is not null)
        {
            RefreshChromeStyle();
        }
        if (change.Property == SelectedIndexProperty)
        {
            _overflowSelectionChanged?.Invoke(this, EventArgs.Empty);
        }
        if (change.Property == TabStripPlacementProperty)
        {
            UpdateIconSlotReservation();
        }
        else if (change.Property == KeyboardNavigation.TabOnceActiveElementProperty &&
                 ItemsPresenterPart?.Panel is { } panel)
        {
            // Forward TabOnceActiveElement to the panel.
            KeyboardNavigation.SetTabOnceActiveElement(
                panel,
                change.GetNewValue<IInputElement?>());
        }
        if (change.Property == TabStripPlacementProperty || change.Property == TabAndContentGutterProperty)
        {
            UpdatePseudoClasses();
            HandlePlacementChanged();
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
                    if ((ContainerFromIndex(i) ?? Items[i]) is TabItem tabItem)
                    {
                        ConfigureTabItem(tabItem, ItemsView[i]);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Called right after <c>CardRadius</c> received a different corner radius. That happens when the chrome
    /// style refreshes while <c>UseCardRadiusTokenResources</c> is <see langword="true" /> and
    /// <c>CardRadiusKeys</c> is not <see langword="null" />: on a change of <c>SizeType</c>, when the token
    /// subscription is rebuilt, and when a watched radius resource changes. The base method is empty.
    /// </summary>
    private protected virtual void OnCardRadiusChanged()
    {
    }

    /// <summary>
    /// Draws the separator line along the side of the tab strip that faces the content, with the separator brush
    /// and thickness read from the theme tokens. Nothing is drawn while the control has no items.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        if (Items.Count > 0)
        {
            SetupTabStripBorderPoints();
            var borderThickness = SeparatorBorderThickness.Left;
            using var optionState = context.PushRenderOptions(new RenderOptions
            {
                EdgeMode = EdgeMode.Aliased
            });
            context.DrawLine(GetTabStripBorderPen(borderThickness), _tabStripBorderStartPoint, _tabStripBorderEndPoint);
        }
    }

    #region 实现 ITabMenuHost 接口

    TabMenuSession? ITabMenuHost.ActiveTabMenu { get; set; }

    void ITabMenuHost.NotifyTabContextMenuOpening(TabContextMenuOpeningEventArgs args) =>
        TabContextMenuOpening?.Invoke(this, args);

    bool ITabMenuHost.TryCloseTab(Control container) => container is TabItem tab && CloseTab(tab);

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
        if (container is not TabItem tabItem)
        {
            throw new ArgumentException("TabControl overflow containers must be TabItem instances.", nameof(container));
        }

        return new TabOverflowItem(
            logicalItem,
            tabItem.Header,
            tabItem.HeaderTemplate,
            tabItem.IsEffectivelyEnabled,
            index == SelectedIndex,
            tabItem.IsClosable);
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
               container is TabItem tabItem &&
               CloseTab(tabItem);
    }

    #endregion

    private void DetachTabScrollViewer()
    {
        if (_headerScrollViewer is { } scrollViewer)
        {
            scrollViewer.DetachOverflowOwner(this);
        }
        _headerScrollViewer = null;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(TabPseudoClass.Top, TabStripPlacement == Dock.Top);
        PseudoClasses.Set(TabPseudoClass.Right, TabStripPlacement == Dock.Right);
        PseudoClasses.Set(TabPseudoClass.Bottom, TabStripPlacement == Dock.Bottom);
        PseudoClasses.Set(TabPseudoClass.Left, TabStripPlacement == Dock.Left);
    }

    private void UpdateChromeTokenSubscription()
    {
        _chromeTokens?.Dispose();
        _chromeTokens = null;
        var radiusKeys = UseCardRadiusTokenResources ? CardRadiusKeys : null;
        if (UseSeparatorTokenResources || radiusKeys is not null)
        {
            _chromeTokens = new OwnerTokenSet(this, SeparatorResourceCount + (radiusKeys?.Length ?? 0), RefreshChromeStyle);
            if (UseSeparatorTokenResources)
            {
                _chromeTokens.SetKind(0, SharedTokenKey.ColorBorderSecondary);
                _chromeTokens.SetKind(1, SharedTokenKey.BorderThickness);
            }
            if (radiusKeys is not null)
            {
                for (var index = 0; index < radiusKeys.Length; ++index)
                {
                    _chromeTokens.SetResourceKey(SeparatorResourceCount + index, radiusKeys[index]);
                }
            }
        }
        RefreshChromeStyle();
    }

    private void RefreshChromeStyle()
    {
        var rawBrush = _chromeTokens?.GetValue(0);
        var rawThickness = _chromeTokens?.GetValue(1);
        var brush = ReferenceEquals(rawBrush, BindingOperations.DoNothing) ? SeparatorBorderBrush : rawBrush as IBrush;
        var thickness = ReferenceEquals(rawThickness, BindingOperations.DoNothing)
            ? SeparatorBorderThickness
            : rawThickness is Thickness value ? value : default;
        if (!Equals(SeparatorBorderBrush, brush) || SeparatorBorderThickness != thickness)
        {
            SeparatorBorderBrush = brush;
            SeparatorBorderThickness = thickness;
            InvalidateVisual();
        }

        var radius = UseCardRadiusTokenResources && CardRadiusKeys is not null
            ? TabCardRadiusResources.Read(_chromeTokens, SeparatorResourceCount, SizeType, CardRadius)
            : default;
        if (CardRadius != radius)
        {
            CardRadius = radius;
            OnCardRadiusChanged();
        }
    }

    private void HandlePlacementChanged()
    {
        if (TabStripPlacement == Dock.Top)
        {
            SetCurrentValue(TabStripMarginProperty, new Thickness(0, 0, 0, TabAndContentGutter));
        }
        else if (TabStripPlacement == Dock.Right)
        {
            SetCurrentValue(TabStripMarginProperty, new Thickness(TabAndContentGutter, 0, 0, 0));
        }
        else if (TabStripPlacement == Dock.Bottom)
        {
            SetCurrentValue(TabStripMarginProperty, new Thickness(0, TabAndContentGutter, 0, 0));
        }
        else
        {
            SetCurrentValue(TabStripMarginProperty, new Thickness(0, 0, TabAndContentGutter, 0));
        }

        ConfigureEffectiveHeaderPadding();
    }

    private void ConfigureEffectiveHeaderPadding()
    {
        EffectiveHeaderPadding = TabStripPlacement is Dock.Top or Dock.Bottom
            ? new Thickness(HeaderStartEdgePadding, 0, HeaderEndEdgePadding, 0)
            : new Thickness(0, HeaderStartEdgePadding, 0, HeaderEndEdgePadding);
    }

    private void SetupTabStripBorderPoints()
    {
        if (_alignWrapper is not null)
        {
            var offset          = _alignWrapper.TranslatePoint(new Point(0, 0), this) ?? default;
            var size            = _alignWrapper.Bounds.Size;
            var borderThickness = BorderUtils.BuildRenderScaleAwareThickness(this, SeparatorBorderThickness.Left);
            var offsetDelta     = borderThickness / 2;
            if (TabStripPlacement == Dock.Top)
            {
                _tabStripBorderStartPoint = new Point(0, size.Height - offsetDelta);
                _tabStripBorderEndPoint   = new Point(size.Width, size.Height - offsetDelta);
            }
            else if (TabStripPlacement == Dock.Right)
            {
                _tabStripBorderStartPoint = new Point(offsetDelta, 0);
                _tabStripBorderEndPoint   = new Point(offsetDelta, size.Height);
            }
            else if (TabStripPlacement == Dock.Bottom)
            {
                _tabStripBorderStartPoint = new Point(0, offsetDelta);
                _tabStripBorderEndPoint   = new Point(size.Width, offsetDelta);
            }
            else
            {
                _tabStripBorderStartPoint = new Point(size.Width - offsetDelta, 0);
                _tabStripBorderEndPoint   = new Point(size.Width - offsetDelta, size.Height);
            }

            _tabStripBorderStartPoint += offset;
            _tabStripBorderEndPoint   += offset;
        }
    }

    private Pen GetTabStripBorderPen(double borderThickness)
    {
        if (_tabStripBorderPen is null ||
            !ReferenceEquals(_tabStripBorderPenBrush, SeparatorBorderBrush) ||
            !double.Equals(_tabStripBorderPenThickness, borderThickness))
        {
            _tabStripBorderPenBrush     = SeparatorBorderBrush;
            _tabStripBorderPenThickness = borderThickness;
            _tabStripBorderPen          = new Pen(SeparatorBorderBrush, borderThickness);
        }

        return _tabStripBorderPen!;
    }

    private void HandleTabContextRequested(ContextRequestedEventArgs e)
    {
        if ((!IsTabContextMenuEnabled && TabContextMenu is null) || e.Handled ||
            GetContainerFromEventSource(e.Source) is not TabItem target)
        {
            return;
        }

        TabMenuSession.Request(this, target, e);
    }

    private void ConfigureTabItem(TabItem tabItem, object? item)
    {
        tabItem.SetValue(TabItem.IsClosableProperty,
            TabCloseOperations.ResolveIsClosable(item, IsTabClosable), BindingPriority.Template);
        tabItem.SetValue(TabItem.IsAutoHideCloseButtonProperty, IsTabAutoHideCloseButton, BindingPriority.Template);
    }

    private void UpdateIconSlotReservation()
    {
        var shouldReserve = (TabStripPlacement is Dock.Left or Dock.Right) && HasAnyTabItemIcon();
        if (_reserveIconSlot == shouldReserve)
        {
            return;
        }
        _reserveIconSlot = shouldReserve;

        foreach (var child in LogicalChildren)
        {
            if (child is TabItem tab)
            {
                tab.IsIconSlotReserved = shouldReserve;
            }
        }
    }

    private bool HasAnyTabItemIcon()
    {
        // A removal updates logical children before ItemCount and the presenter agree.
        // Read the same set of children that will receive the reservation.
        foreach (var child in LogicalChildren)
        {
            if (child is TabItem { HasIcon: true })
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
/// Carries the data of the <see cref="BaseTabControl.Closing" /> event.
/// </summary>
public class TabClosingEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the event data for a tab that is about to be closed.
    /// </summary>
    /// <param name="routedEvent">
    /// The routed event to raise.
    /// </param>
    /// <param name="tabItem">
    /// The tab that is about to be closed.
    /// </param>
    public TabClosingEventArgs(RoutedEvent routedEvent, TabItem tabItem)
        : base(routedEvent)
    {
        TabItem = tabItem;
    }

    /// <summary>
    /// The tab that is about to be closed.
    /// </summary>
    public TabItem TabItem { get; }
    /// <summary>
    /// Set to <see langword="true" /> to cancel the close and keep the tab. The default is
    /// <see langword="false" />.
    /// </summary>
    public bool Cancel { get; set; }
}

/// <summary>
/// Carries the data of the <see cref="BaseTabControl.Closed" /> event.
/// </summary>
public class TabClosedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the event data for a tab that was closed.
    /// </summary>
    /// <param name="routedEvent">
    /// The routed event to raise.
    /// </param>
    /// <param name="tabItem">
    /// The tab that was closed.
    /// </param>
    public TabClosedEventArgs(RoutedEvent routedEvent, TabItem tabItem)
        : base(routedEvent)
    {
        TabItem = tabItem;
    }

    /// <summary>
    /// The tab that was closed.
    /// </summary>
    public TabItem TabItem { get; }
}
