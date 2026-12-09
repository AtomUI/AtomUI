using System.Reactive.Disposables;
using System.Windows.Input;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The container of one node of a <see cref="SideNav" />. It shows the header of the node and, below it, the child
/// entries of the node in a viewport that expands in place. Its <c>DataContext</c> is the node.
/// </summary>
[PseudoClasses(SideNavPseudoClass.Expanded, SideNavPseudoClass.TopLevel, SideNavPseudoClass.Selected,
    SideNavPseudoClass.SelectedPath, SideNavPseudoClass.KeyboardActive)]
internal sealed class SideNavItem : HeaderedItemsControl, INavActivationTarget, INavFlyoutItem, INavKeyboardItem
{
    #region 内部属性定义

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsExpanded));

    public static readonly DirectProperty<SideNavItem, int> LevelProperty =
        AvaloniaProperty.RegisterDirect<SideNavItem, int>(nameof(Level), o => o.Level);

    public static readonly DirectProperty<SideNavItem, bool> HasChildrenProperty =
        AvaloniaProperty.RegisterDirect<SideNavItem, bool>(nameof(HasChildren), o => o.HasChildren);

    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<SideNavItem, PathIcon?>(nameof(Icon));

    public static readonly StyledProperty<bool> IsDangerProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsDanger));

    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsDarkStyle));

    public static readonly StyledProperty<bool> IsItemBackgroundEnabledProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsItemBackgroundEnabled), true);

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SideNavItem>();

    public static readonly StyledProperty<double> ItemSpacingProperty =
        SideNav.ItemSpacingProperty.AddOwner<SideNavItem>();

    public static readonly StyledProperty<TimeSpan> ExpandMotionDurationProperty =
        AvaloniaProperty.Register<SideNavItem, TimeSpan>(nameof(ExpandMotionDuration));

    /// <summary>
    /// Identifies the <see cref="SubMenuOpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> SubMenuOpenMotionProperty =
        SideNav.SubMenuOpenMotionProperty.AddOwner<SideNavItem>();

    /// <summary>
    /// Identifies the <see cref="SubMenuCloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> SubMenuCloseMotionProperty =
        SideNav.SubMenuCloseMotionProperty.AddOwner<SideNavItem>();

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsSelected));

    public static readonly StyledProperty<bool> IsInSelectedPathProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsInSelectedPath));

    public static readonly StyledProperty<bool> IsPointerHoldProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsPointerHold));

    public static readonly StyledProperty<bool> IsKeyboardActiveProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsKeyboardActive));

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<SideNavItem, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<SideNavItem, object?>(nameof(CommandParameter));

    public static readonly StyledProperty<bool> IsNavCollapsedProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsNavCollapsed));

    public static readonly DirectProperty<SideNavItem, PathIcon?> EffectiveIconProperty =
        AvaloniaProperty.RegisterDirect<SideNavItem, PathIcon?>(nameof(EffectiveIcon), o => o.EffectiveIcon);

    /// <summary>
    /// Identifies the <see cref="IsChildItemsShown" /> property.
    /// </summary>
    public static readonly DirectProperty<SideNavItem, bool> IsChildItemsShownProperty =
        AvaloniaProperty.RegisterDirect<SideNavItem, bool>(nameof(IsChildItemsShown), o => o.IsChildItemsShown);

    public static readonly StyledProperty<object?> NodeHeaderProperty =
        AvaloniaProperty.Register<SideNavItem, object?>(nameof(NodeHeader));

    public static readonly StyledProperty<object?> TooltipProperty =
        AvaloniaProperty.Register<SideNavItem, object?>(nameof(Tooltip));

    public static readonly StyledProperty<bool> IsTooltipEnabledProperty =
        AvaloniaProperty.Register<SideNavItem, bool>(nameof(IsTooltipEnabled), true);

    public static readonly StyledProperty<bool> IsCollapsedTooltipEnabledProperty =
        SideNav.IsCollapsedTooltipEnabledProperty.AddOwner<SideNavItem>();

    public static readonly StyledProperty<PlacementMode> CollapsedTooltipPlacementProperty =
        AvaloniaProperty.Register<SideNavItem, PlacementMode>(nameof(CollapsedTooltipPlacement), PlacementMode.Right);

    public static readonly StyledProperty<int> CollapsedTooltipShowDelayProperty =
        AvaloniaProperty.Register<SideNavItem, int>(nameof(CollapsedTooltipShowDelay), 400);

    public static readonly StyledProperty<int> CollapsedTooltipBetweenShowDelayProperty =
        AvaloniaProperty.Register<SideNavItem, int>(nameof(CollapsedTooltipBetweenShowDelay), 100);

    public static readonly DirectProperty<SideNavItem, object?> EffectiveCollapsedTooltipProperty =
        AvaloniaProperty.RegisterDirect<SideNavItem, object?>(nameof(EffectiveCollapsedTooltip),
            o => o.EffectiveCollapsedTooltip);

    /// <summary>
    /// Whether the child entries of the node are shown below the header. The owning <see cref="SideNav" /> sets it
    /// from its expansion state when the container is prepared; a change made on the item is written back to that
    /// state.
    /// </summary>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    private int _level;

    /// <summary>
    /// The nesting depth of the node: 0 for an entry of the first level, also inside a top-level group.
    /// </summary>
    public int Level
    {
        get => _level;
        private set => SetAndRaise(LevelProperty, ref _level, value);
    }

    private bool _hasChildren;

    public bool HasChildren
    {
        get => _hasChildren;
        private set => SetAndRaise(HasChildrenProperty, ref _hasChildren, value);
    }

    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IsDanger
    {
        get => GetValue(IsDangerProperty);
        set => SetValue(IsDangerProperty, value);
    }

    public bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    public bool IsItemBackgroundEnabled
    {
        get => GetValue(IsItemBackgroundEnabledProperty);
        set => SetValue(IsItemBackgroundEnabledProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// A duration that replaces the duration of the motions of the child items. Zero, the default, keeps the duration
    /// that the motions themselves give, which comes from the design language.
    /// </summary>
    public TimeSpan ExpandMotionDuration
    {
        get => GetValue(ExpandMotionDurationProperty);
        set => SetValue(ExpandMotionDurationProperty, value);
    }

    /// <summary>
    /// The motion that shows the child items, relayed from <see cref="SideNav.SubMenuOpenMotion" />.
    /// </summary>
    public AbstractMotion? SubMenuOpenMotion
    {
        get => GetValue(SubMenuOpenMotionProperty);
        set => SetValue(SubMenuOpenMotionProperty, value);
    }

    /// <summary>
    /// The motion that hides the child items, relayed from <see cref="SideNav.SubMenuCloseMotion" />.
    /// </summary>
    public AbstractMotion? SubMenuCloseMotion
    {
        get => GetValue(SubMenuCloseMotionProperty);
        set => SetValue(SubMenuCloseMotionProperty, value);
    }

    /// <summary>
    /// Whether the node is the selected node of the owning <see cref="SideNav" />. The owner sets it from its
    /// selection state.
    /// </summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>
    /// Whether the node is an ancestor of the selected node of the owning <see cref="SideNav" />.
    /// </summary>
    public bool IsInSelectedPath
    {
        get => GetValue(IsInSelectedPathProperty);
        set => SetValue(IsInSelectedPathProperty, value);
    }

    /// <summary>
    /// Whether a pending pointer activation of this item is held over its header. It drives the pressed background of
    /// the header and never changes the selection.
    /// </summary>
    public bool IsPointerHold
    {
        get => GetValue(IsPointerHoldProperty);
        set => SetValue(IsPointerHoldProperty, value);
    }

    /// <summary>
    /// Whether the item is the keyboard active item of the owning <see cref="SideNav" /> while the keyboard focus is
    /// visible. The keyboard navigation of the owner sets it.
    /// </summary>
    public bool IsKeyboardActive
    {
        get => GetValue(IsKeyboardActiveProperty);
        set => SetValue(IsKeyboardActiveProperty, value);
    }

    /// <summary>
    /// The command of the node. While it cannot execute with <see cref="CommandParameter" />, the item is disabled.
    /// The item does not run it; activation runs the command of the node.
    /// </summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// Whether the owning <see cref="SideNav" /> shows its icon rail. It is relayed from <c>SideNav.IsCollapsed</c>.
    /// </summary>
    public bool IsNavCollapsed
    {
        get => GetValue(IsNavCollapsedProperty);
        set => SetValue(IsNavCollapsedProperty, value);
    }

    private PathIcon? _effectiveIcon;

    /// <summary>
    /// The icon that the header shows. It is <see cref="Icon" />, except for an item below the top level while the
    /// navigation is collapsed: such an item is hidden and gives the icon up, because a <c>PathIcon</c> has one
    /// visual parent and the flyout of the top-level item shows it.
    /// </summary>
    public PathIcon? EffectiveIcon
    {
        get => _effectiveIcon;
        private set => SetAndRaise(EffectiveIconProperty, ref _effectiveIcon, value);
    }

    private bool _isChildItemsShown;

    /// <summary>
    /// Whether the child items are shown inline below the header: the item is expanded and, for a top-level item,
    /// the navigation is not collapsed. A change plays the expand or collapse motion of the child items, so collapsing
    /// the navigation folds an open list and expanding it unfolds the list again, like the inline submenus of an antd
    /// menu whose <c>inlineCollapsed</c> changes.
    /// </summary>
    public bool IsChildItemsShown
    {
        get => _isChildItemsShown;
        private set => SetAndRaise(IsChildItemsShownProperty, ref _isChildItemsShown, value);
    }

    /// <summary>
    /// The <c>Header</c> of the node, relayed for a top-level item, for the collapsed tooltip.
    /// </summary>
    public object? NodeHeader
    {
        get => GetValue(NodeHeaderProperty);
        set => SetValue(NodeHeaderProperty, value);
    }

    public object? Tooltip
    {
        get => GetValue(TooltipProperty);
        set => SetValue(TooltipProperty, value);
    }

    public bool IsTooltipEnabled
    {
        get => GetValue(IsTooltipEnabledProperty);
        set => SetValue(IsTooltipEnabledProperty, value);
    }

    public bool IsCollapsedTooltipEnabled
    {
        get => GetValue(IsCollapsedTooltipEnabledProperty);
        set => SetValue(IsCollapsedTooltipEnabledProperty, value);
    }

    /// <summary>
    /// The placement of the collapsed tooltip: <c>ToolTip.Placement</c> of the owning <see cref="SideNav" /> when it
    /// is set there, otherwise <see cref="PlacementMode.Right" />.
    /// </summary>
    public PlacementMode CollapsedTooltipPlacement
    {
        get => GetValue(CollapsedTooltipPlacementProperty);
        set => SetValue(CollapsedTooltipPlacementProperty, value);
    }

    /// <summary>
    /// The show delay of the collapsed tooltip in milliseconds: <c>ToolTip.ShowDelay</c> of the owning
    /// <see cref="SideNav" /> when it is set there, otherwise 400.
    /// </summary>
    public int CollapsedTooltipShowDelay
    {
        get => GetValue(CollapsedTooltipShowDelayProperty);
        set => SetValue(CollapsedTooltipShowDelayProperty, value);
    }

    /// <summary>
    /// The window in milliseconds within which the collapsed tooltip of the next item opens without the show delay:
    /// <c>ToolTip.BetweenShowDelay</c> of the owning <see cref="SideNav" /> when it is set there, otherwise 100.
    /// </summary>
    public int CollapsedTooltipBetweenShowDelay
    {
        get => GetValue(CollapsedTooltipBetweenShowDelayProperty);
        set => SetValue(CollapsedTooltipBetweenShowDelayProperty, value);
    }

    private object? _effectiveCollapsedTooltip;

    /// <summary>
    /// The tooltip of the header: on a top-level item without child items while the navigation is collapsed, the
    /// <see cref="Tooltip" /> of the node or else its header, unless the navigation or the node turned it off.
    /// </summary>
    public object? EffectiveCollapsedTooltip
    {
        get => _effectiveCollapsedTooltip;
        private set => SetAndRaise(EffectiveCollapsedTooltipProperty, ref _effectiveCollapsedTooltip, value);
    }

    #endregion

    #region 内部协作 API

    internal SideNav? OwnerNav { get; private set; }
    internal SideNavItem? ParentItem { get; private set; }
    internal bool IsTopLevel { get; private set; }
    internal INavNode? Node => DataContext as INavNode;
    internal Control? HeaderPart => _header;
    internal FlyoutHost? FlyoutHostPart => _flyoutHost;
    internal NavItemFlyout? ItemFlyout => _itemFlyout;

    Control? INavActivationTarget.HeaderPart => _header;
    INavNode? INavActivationTarget.Node => Node;
    Control? INavKeyboardItem.HeaderPart => _header;

    bool INavKeyboardItem.IsKeyboardActive
    {
        get => IsKeyboardActive;
        set => SetCurrentValue(IsKeyboardActiveProperty, value);
    }

    INavNode? INavFlyoutItem.Node => Node;
    bool INavFlyoutItem.CanOpenFlyout => SideNavItemFlyout.CanOpen(this);
    NavItemFlyout? INavFlyoutItem.ItemFlyout => _itemFlyout;
    NavItemFlyout? INavFlyoutItem.EnsureFlyout() => EnsureFlyout();
    void INavFlyoutItem.ReleaseFlyout() => ReleaseFlyout();

    bool INavActivationTarget.IsPointerHold
    {
        get => IsPointerHold;
        set => SetCurrentValue(IsPointerHoldProperty, value);
    }

    internal CompositeDisposable ResetEntryBindings()
    {
        _entryBindings?.Dispose();
        _entryBindings = new CompositeDisposable();
        return _entryBindings;
    }

    internal void UpdateEntryContext(SideNav? ownerNav, SideNavItem? parentItem, int level, bool isTopLevel)
    {
        OwnerNav   = ownerNav;
        ParentItem = parentItem;
        Level      = level;
        IsTopLevel = isTopLevel;
        PseudoClasses.Set(SideNavPseudoClass.TopLevel, isTopLevel);
        UpdateCommandSubscription();
        UpdateChildItemsShown();
        UpdateEffectiveIcon();
        UpdateEffectiveCollapsedTooltip();
    }

    /// <summary>
    /// Releases what the container borrowed from its entry. The owner is dropped first, so that resetting
    /// <see cref="IsExpanded" /> is not written back to the expansion state.
    /// </summary>
    internal void ClearEntryContext()
    {
        ReleaseFlyout();
        _entryBindings?.Dispose();
        _entryBindings = null;
        SnapChildItemsViewport();
        UpdateEntryContext(null, null, 0, false);
        ClearValue(IsExpandedProperty);
        ClearValue(IsSelectedProperty);
        ClearValue(IsInSelectedPathProperty);
        ClearValue(IsPointerHoldProperty);
        ClearValue(IsKeyboardActiveProperty);
        ClearValue(CommandProperty);
        ClearValue(CommandParameterProperty);
        ClearValue(IconProperty);
        ClearValue(IsNavCollapsedProperty);
        ClearValue(NodeHeaderProperty);
        ClearValue(TooltipProperty);
        ClearValue(IsTooltipEnabledProperty);
        ClearValue(IsCollapsedTooltipEnabledProperty);
        ClearValue(CollapsedTooltipPlacementProperty);
        ClearValue(CollapsedTooltipShowDelayProperty);
        ClearValue(CollapsedTooltipBetweenShowDelayProperty);
        ClearValue(IsDangerProperty);
        ClearValue(IsEnabledProperty);
        ClearValue(IsDarkStyleProperty);
        ClearValue(IsItemBackgroundEnabledProperty);
        ClearValue(IsMotionEnabledProperty);
        ClearValue(SubMenuOpenMotionProperty);
        ClearValue(SubMenuCloseMotionProperty);
        ClearValue(HeaderProperty);
        ClearValue(HeaderTemplateProperty);
        ClearValue(ItemsSourceProperty);
    }

    internal void ApplySelection(bool isSelected, bool isInSelectedPath)
    {
        SetCurrentValue(IsSelectedProperty, isSelected);
        SetCurrentValue(IsInSelectedPathProperty, isInSelectedPath);
    }

    /// <summary>
    /// Applies an expansion state decided by the owner. With <paramref name="animate" /> set to
    /// <see langword="false" /> the child viewport takes its final state at once.
    /// </summary>
    internal void ApplyExpanded(bool isExpanded, bool animate)
    {
        SetCurrentValue(IsExpandedProperty, isExpanded);
        if (!animate)
        {
            SnapChildItemsViewport();
        }
    }

    /// <summary>
    /// Opens the flyout of the item, creating it on the first opening, and moves the keyboard focus into the menu when
    /// <paramref name="focusMenu" /> is set. Returns <see langword="false" /> when the item cannot open a flyout: it is
    /// not a top-level item with child items of a collapsed navigation.
    /// </summary>
    internal bool OpenFlyout(bool focusMenu)
    {
        if (EnsureFlyout() is not { } itemFlyout)
        {
            return false;
        }

        itemFlyout.Open(focusMenu);
        return true;
    }

    internal NavItemFlyout? EnsureFlyout()
    {
        if (_itemFlyout is null && _flyoutHost is { } host && SideNavItemFlyout.CanOpen(this))
        {
            // The flyout shows the icons that the folding list still holds: the fold ends first.
            if (_isFoldingToRail)
            {
                ++_railFoldVersion;
                SnapChildItemsViewport();
                EndRailFold();
            }

            _itemFlyout = SideNavItemFlyout.Create(this, host);
        }

        return _itemFlyout;
    }

    /// <summary>
    /// Closes and drops the flyout of the item, if it was created. The next opening creates a new one.
    /// </summary>
    internal void ReleaseFlyout()
    {
        var itemFlyout = _itemFlyout;
        _itemFlyout = null;
        itemFlyout?.Release();
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() => new StackPanel());

    private CompositeDisposable? _entryBindings;
    private readonly NavCommandState _commandState;
    // IsAttachedToVisualTree() still reports true inside OnDetachedFromVisualTree, so attachment is tracked here.
    private bool _isAttachedToVisualTree;
    private Control? _header;
    private FlyoutHost? _flyoutHost;
    private NavItemFlyout? _itemFlyout;
    private ContentViewport? _childItemsViewport;
    // Set on a top-level item while its open list folds away because the navigation collapsed: the items of the list
    // keep their icons until the fold ends, then give them up for the flyout. The version drops a fold that a later
    // change replaced.
    private bool _isFoldingToRail;
    private long _railFoldVersion;

    static SideNavItem()
    {
        ItemsPanelProperty.OverrideDefaultValue<SideNavItem>(DefaultPanel);
    }

    public SideNavItem()
    {
        _commandState = new NavCommandState(UpdateIsEffectivelyEnabled);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return SideNavEntryContainers.NeedsEntryContainer(this, item, index, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return SideNavEntryContainers.CreateEntryContainer(item, index, recycleKey);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        SideNavEntryContainers.PrepareEntryContainer(this, container, item, index);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        SideNavEntryContainers.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        // A flyout belongs to the host of the previous template.
        ReleaseFlyout();
        if (_header is not null)
        {
            _header.PointerEntered -= HandleHeaderPointerEntered;
        }

        _header             = e.NameScope.Find<Control>("PART_Header");
        _flyoutHost         = e.NameScope.Find<FlyoutHost>("PART_FlyoutHost");
        _childItemsViewport = e.NameScope.Find<ContentViewport>("PART_ChildItemsViewport");
        if (_header is not null && _flyoutHost is not null)
        {
            _header.PointerEntered += HandleHeaderPointerEntered;
        }

        SnapChildItemsViewport();
        if (OwnerNav is { } ownerNav)
        {
            // The focus outline of the keyboard active item adorns the header part, which a new template replaces.
            // The outline leaves the old header at once; a new header inside the FlyoutHost joins the visual tree
            // only when the host applies its own template, and takes the outline then.
            if (ReferenceEquals(ownerNav.KeyboardNavigator.ActiveItem, this))
            {
                ownerNav.KeyboardNavigator.UpdateFocusOutline();
                if (_header is { } header && !header.IsAttachedToVisualTree())
                {
                    header.AttachedToVisualTree += HandleHeaderAttachedToVisualTree;
                }
            }

            if (IsTopLevel && ownerNav.IsPopupPinnedOpen)
            {
                SideNavItemFlyout.ReconcilePinned(ownerNav);
            }
        }
    }

    private void HandleHeaderAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ((Control)sender!).AttachedToVisualTree -= HandleHeaderAttachedToVisualTree;
        if (ReferenceEquals(sender, _header) && OwnerNav is { } ownerNav &&
            ReferenceEquals(ownerNav.KeyboardNavigator.ActiveItem, this))
        {
            ownerNav.KeyboardNavigator.UpdateFocusOutline();
        }
    }

    protected override bool IsEnabledCore => base.IsEnabledCore && _commandState.CanExecute;

    protected override AutomationPeer OnCreateAutomationPeer() => new SideNavItemAutomationPeer(this);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttachedToVisualTree = true;
        SnapChildItemsViewport();
        UpdateCommandSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        SnapChildItemsViewport();
        ReleaseFlyout();
        base.OnDetachedFromVisualTree(e);
        _isAttachedToVisualTree = false;
        UpdateCommandSubscription();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsExpandedProperty)
        {
            var isExpanded = change.GetNewValue<bool>();
            PseudoClasses.Set(SideNavPseudoClass.Expanded, isExpanded);
            UpdateChildItemsShown();
            if (OwnerNav is { } ownerNav && Node is { } node)
            {
                ownerNav.SetNodeExpanded(node, isExpanded);
            }
        }
        else if (change.Property == IsSelectedProperty)
        {
            PseudoClasses.Set(SideNavPseudoClass.Selected, change.GetNewValue<bool>());
        }
        else if (change.Property == IsInSelectedPathProperty)
        {
            PseudoClasses.Set(SideNavPseudoClass.SelectedPath, change.GetNewValue<bool>());
        }
        else if (change.Property == IsKeyboardActiveProperty)
        {
            PseudoClasses.Set(SideNavPseudoClass.KeyboardActive, change.GetNewValue<bool>());
        }
        else if (change.Property == CommandProperty || change.Property == CommandParameterProperty)
        {
            UpdateCommandSubscription();
        }
        else if (change.Property == ItemCountProperty)
        {
            HasChildren = ItemCount > 0;
            if (!HasChildren)
            {
                ReleaseFlyout();
            }

            UpdateEffectiveCollapsedTooltip();
        }
        else if (change.Property == IsNavCollapsedProperty)
        {
            var isNavCollapsed = change.GetNewValue<bool>();
            if (!isNavCollapsed)
            {
                ReleaseFlyout();
            }

            // A top-level item whose list is open folds it away with the collapse motion before its items give their
            // icons up, like rc-menu, which closes the inline submenus with their motion when the menu collapses. The
            // rail motion of the navigation decides whether the lists fold or are hidden and shown at once.
            var animatesLists = AnimatesListsWithRail(isNavCollapsed);
            var folds = animatesLists && isNavCollapsed && IsTopLevel && IsChildItemsShown;
            UpdateChildItemsShown();
            if (IsTopLevel && !animatesLists)
            {
                SnapChildItemsViewport();
            }

            if (folds)
            {
                BeginRailFold();
            }
            else if (_isFoldingToRail)
            {
                ++_railFoldVersion;
                EndRailFold();
            }

            UpdateEffectiveIcon();
            UpdateEffectiveCollapsedTooltip();
            // The navigation applies a pin before its items follow IsCollapsed, so a rail item that turns collapsed
            // takes it up here.
            if (IsTopLevel && OwnerNav is { IsPopupPinnedOpen: true } ownerNav)
            {
                SideNavItemFlyout.ReconcilePinned(ownerNav);
            }
        }
        else if (change.Property == IconProperty)
        {
            UpdateEffectiveIcon();
        }
        else if (change.Property == NodeHeaderProperty ||
                 change.Property == TooltipProperty ||
                 change.Property == IsTooltipEnabledProperty ||
                 change.Property == IsCollapsedTooltipEnabledProperty)
        {
            UpdateEffectiveCollapsedTooltip();
        }
        else if (change.Property == IsMotionEnabledProperty && !change.GetNewValue<bool>())
        {
            SnapChildItemsViewport();
        }
    }

    // The command holds the item through CanExecuteChanged only while the item is attached and bound to a node of a
    // navigation, so a detached or recycled container is never kept alive by the command. Every change of those
    // conditions, of the command or of its parameter comes through here: Command and CommandParameter changes,
    // attachment, detachment, and the entry context update that ClearEntryContext makes.
    private void UpdateCommandSubscription()
    {
        _commandState.Update(Command, CommandParameter, OwnerNav is not null && _isAttachedToVisualTree);
    }

    private void UpdateEffectiveIcon()
    {
        EffectiveIcon = IsNavCollapsed && !IsTopLevel && !IsInFoldingList() ? null : Icon;
    }

    // The lists take part in the change of the rail with their motion unless the rail motion is turned off or says
    // they do not.
    private bool AnimatesListsWithRail(bool isNavCollapsed)
    {
        var railMotion = isNavCollapsed ? OwnerNav?.CollapseMotion : OwnerNav?.ExpandMotion;
        return railMotion is not null and not NavigationRailMotion { FoldsOpenLists: false };
    }

    private void UpdateChildItemsShown()
    {
        IsChildItemsShown = IsExpanded && !(IsTopLevel && IsNavCollapsed);
    }

    // Whether the item sits in the list of a top-level item that is still folding away.
    private bool IsInFoldingList()
    {
        var item = ParentItem;
        while (item is { IsTopLevel: false })
        {
            item = item.ParentItem;
        }

        return item is { _isFoldingToRail: true };
    }

    private void BeginRailFold()
    {
        _isFoldingToRail = true;
        var version = ++_railFoldVersion;
        UpdateListIcons();
        if (_childItemsViewport is { } viewport)
        {
            _ = EndRailFoldAfterMotionAsync(viewport, version);
        }
        else
        {
            EndRailFold();
        }
    }

    private async Task EndRailFoldAfterMotionAsync(ContentViewport viewport, long version)
    {
        try
        {
            await Motion.GetVisibilityTask(viewport);
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?
                .Log(this, "SideNav fold motion failed: {Exception}", exception);
        }

        if (version == _railFoldVersion)
        {
            EndRailFold();
        }
    }

    private void EndRailFold()
    {
        _isFoldingToRail = false;
        UpdateListIcons();
    }

    // The realized items of the list take up or give up their icons after the fold state changed.
    private void UpdateListIcons()
    {
        foreach (var item in this.GetVisualDescendants().OfType<SideNavItem>())
        {
            item.UpdateEffectiveIcon();
        }
    }

    private void UpdateEffectiveCollapsedTooltip()
    {
        EffectiveCollapsedTooltip = IsNavCollapsed && IsTopLevel && !HasChildren && IsCollapsedTooltipEnabled &&
                                    IsTooltipEnabled
            ? Tooltip ?? NodeHeader
            : null;
    }

    // FlyoutHost runs the hover trigger. Before the first opening it has no flyout and ignores the pointer, so the
    // first hover supplies the flyout and asks the host to open it after its own enter delay.
    private void HandleHeaderPointerEntered(object? sender, PointerEventArgs e)
    {
        if (_itemFlyout is null && EnsureFlyout() is not null)
        {
            _flyoutHost?.ShowFlyout(immediately: false);
        }
    }

    private void SnapChildItemsViewport()
    {
        if (_childItemsViewport is { } viewport)
        {
            Motion.SnapVisibility(viewport);
        }
    }
}
