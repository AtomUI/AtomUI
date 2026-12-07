using System.Reactive.Disposables;
using System.Windows.Input;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The container of one top-level node of a <see cref="TopNav" />: the icon and the title of the node in a row, with
/// the active bar along the bottom edge. A node with entries opens them below the item as a cascading menu flyout,
/// through the <see cref="FlyoutHost" /> of the template; the item realizes no container for them. Its
/// <c>DataContext</c> is the node.
/// </summary>
[PseudoClasses(TopNavPseudoClass.Selected, TopNavPseudoClass.SelectedPath, TopNavPseudoClass.KeyboardActive,
    TopNavPseudoClass.Open)]
internal sealed class TopNavItem : TemplatedControl, INavActivationTarget, INavFlyoutItem, INavKeyboardItem
{
    #region 内部属性定义

    public static readonly StyledProperty<object?> HeaderProperty =
        HeaderedContentControl.HeaderProperty.AddOwner<TopNavItem>();

    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        HeaderedContentControl.HeaderTemplateProperty.AddOwner<TopNavItem>();

    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<TopNavItem, PathIcon?>(nameof(Icon));

    public static readonly StyledProperty<bool> IsDangerProperty =
        AvaloniaProperty.Register<TopNavItem, bool>(nameof(IsDanger));

    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<TopNavItem, bool>(nameof(IsDarkStyle));

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TopNavItem>();

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<TopNavItem, bool>(nameof(IsSelected));

    public static readonly StyledProperty<bool> IsInSelectedPathProperty =
        AvaloniaProperty.Register<TopNavItem, bool>(nameof(IsInSelectedPath));

    public static readonly StyledProperty<bool> IsPointerHoldProperty =
        AvaloniaProperty.Register<TopNavItem, bool>(nameof(IsPointerHold));

    public static readonly StyledProperty<bool> IsKeyboardActiveProperty =
        AvaloniaProperty.Register<TopNavItem, bool>(nameof(IsKeyboardActive));

    public static readonly DirectProperty<TopNavItem, bool> IsFlyoutOpenProperty =
        AvaloniaProperty.RegisterDirect<TopNavItem, bool>(nameof(IsFlyoutOpen), o => o.IsFlyoutOpen);

    public static readonly DirectProperty<TopNavItem, bool> HasChildrenProperty =
        AvaloniaProperty.RegisterDirect<TopNavItem, bool>(nameof(HasChildren), o => o.HasChildren);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<TopNavItem, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<TopNavItem, object?>(nameof(CommandParameter));

    public static readonly StyledProperty<double> ActiveBarScaleXProperty =
        AvaloniaProperty.Register<TopNavItem, double>(nameof(ActiveBarScaleX), 0.5d,
            coerce: (_, value) => Math.Clamp(value, 0.0, 1.0));

    public static readonly StyledProperty<double> ActiveBarHeightProperty =
        AvaloniaProperty.Register<TopNavItem, double>(nameof(ActiveBarHeight));

    public static readonly StyledProperty<IBrush?> ActiveBarColorProperty =
        AvaloniaProperty.Register<TopNavItem, IBrush?>(nameof(ActiveBarColor));

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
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

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the node is the selected node of the owning <see cref="TopNav" />. The owner sets it from its selection
    /// state.
    /// </summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>
    /// Whether the node is an ancestor of the selected node of the owning <see cref="TopNav" />.
    /// </summary>
    public bool IsInSelectedPath
    {
        get => GetValue(IsInSelectedPathProperty);
        set => SetValue(IsInSelectedPathProperty, value);
    }

    /// <summary>
    /// Whether a pending pointer activation of this item is held over its header. It never changes the selection.
    /// </summary>
    public bool IsPointerHold
    {
        get => GetValue(IsPointerHoldProperty);
        set => SetValue(IsPointerHoldProperty, value);
    }

    /// <summary>
    /// Whether the item is the keyboard active item of the owning <see cref="TopNav" /> while the keyboard focus is
    /// visible. The keyboard navigation of the owner sets it.
    /// </summary>
    public bool IsKeyboardActive
    {
        get => GetValue(IsKeyboardActiveProperty);
        set => SetValue(IsKeyboardActiveProperty, value);
    }

    private bool _isFlyoutOpen;

    /// <summary>
    /// Whether the flyout with the entries of the node is open.
    /// </summary>
    public bool IsFlyoutOpen
    {
        get => _isFlyoutOpen;
        private set => SetAndRaise(IsFlyoutOpenProperty, ref _isFlyoutOpen, value);
    }

    private bool _hasChildren;

    /// <summary>
    /// Whether the node has entries, which the item opens in its flyout.
    /// </summary>
    public bool HasChildren
    {
        get => _hasChildren;
        private set => SetAndRaise(HasChildrenProperty, ref _hasChildren, value);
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
    /// The width of the active bar as a fraction of the header width, from 0 to 1. The bar is scaled about its
    /// center.
    /// </summary>
    public double ActiveBarScaleX
    {
        get => GetValue(ActiveBarScaleXProperty);
        set => SetValue(ActiveBarScaleXProperty, value);
    }

    /// <summary>
    /// The height of the active bar; 0 hides it.
    /// </summary>
    public double ActiveBarHeight
    {
        get => GetValue(ActiveBarHeightProperty);
        set => SetValue(ActiveBarHeightProperty, value);
    }

    public IBrush? ActiveBarColor
    {
        get => GetValue(ActiveBarColorProperty);
        set => SetValue(ActiveBarColorProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal TopNav? OwnerNav { get; private set; }
    internal INavNode? Node => DataContext as INavNode;
    internal Control? HeaderPart => _header;
    internal NavItemFlyout? ItemFlyout => _itemFlyout;

    Control? INavActivationTarget.HeaderPart => _header;
    INavNode? INavActivationTarget.Node => Node;
    Control? INavKeyboardItem.HeaderPart => _header;

    bool INavKeyboardItem.IsKeyboardActive
    {
        get => IsKeyboardActive;
        set => SetCurrentValue(IsKeyboardActiveProperty, value);
    }


    bool INavActivationTarget.IsPointerHold
    {
        get => IsPointerHold;
        set => SetCurrentValue(IsPointerHoldProperty, value);
    }

    INavNode? INavFlyoutItem.Node => Node;
    bool INavFlyoutItem.CanOpenFlyout => CanOpenFlyout;
    NavItemFlyout? INavFlyoutItem.ItemFlyout => _itemFlyout;
    NavItemFlyout? INavFlyoutItem.EnsureFlyout() => EnsureFlyout();
    void INavFlyoutItem.ReleaseFlyout() => ReleaseFlyout();

    internal CompositeDisposable ResetEntryBindings()
    {
        _entryBindings?.Dispose();
        _entryBindings = new CompositeDisposable();
        return _entryBindings;
    }

    internal void UpdateEntryContext(TopNav? ownerNav)
    {
        OwnerNav = ownerNav;
        UpdateHasChildren();
        UpdateCommandSubscription();
    }

    /// <summary>
    /// Releases what the container borrowed from its entry.
    /// </summary>
    internal void ClearEntryContext()
    {
        ReleaseFlyout();
        _entryBindings?.Dispose();
        _entryBindings = null;
        UpdateEntryContext(null);
        ClearValue(IsSelectedProperty);
        ClearValue(IsInSelectedPathProperty);
        ClearValue(IsPointerHoldProperty);
        ClearValue(IsKeyboardActiveProperty);
        ClearValue(CommandProperty);
        ClearValue(CommandParameterProperty);
        ClearValue(IconProperty);
        ClearValue(IsDangerProperty);
        ClearValue(IsEnabledProperty);
        ClearValue(IsDarkStyleProperty);
        ClearValue(IsMotionEnabledProperty);
        ClearValue(HeaderProperty);
        ClearValue(HeaderTemplateProperty);
    }

    internal void ApplySelection(bool isSelected, bool isInSelectedPath)
    {
        SetCurrentValue(IsSelectedProperty, isSelected);
        SetCurrentValue(IsInSelectedPathProperty, isInSelectedPath);
    }

    /// <summary>
    /// Reads again whether the node has entries, after a change of the entry tree.
    /// </summary>
    internal void UpdateHasChildren()
    {
        HasChildren = OwnerNav is not null && Node is { } node && node.Entries.Any();
        if (!HasChildren)
        {
            ReleaseFlyout();
        }
    }

    /// <summary>
    /// Opens the flyout of the item, creating it on the first opening, and moves the keyboard focus into the menu when
    /// <paramref name="focusMenu" /> is set. Returns <see langword="false" /> when the item cannot open a flyout.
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
        if (_itemFlyout is null && _flyoutHost is { } host && CanOpenFlyout && OwnerNav is { } nav && Node is { } node)
        {
            _itemFlyout = new NavItemFlyout(host, node, nav, nav.SelectionState, TopNav.IsDarkStyleProperty,
                nav.Activation.Commit, () => nav.KeyboardNavigator.ReturnFocus(node));
            _itemFlyout.IsOpenChanged            += HandleFlyoutIsOpenChanged;
            _itemFlyout.Flyout.PresenterMinWidth =  Bounds.Width;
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
        IsFlyoutOpen = false;
    }

    #endregion

    private CompositeDisposable? _entryBindings;
    private readonly NavCommandState _commandState;
    // IsAttachedToVisualTree() still reports true inside OnDetachedFromVisualTree, so attachment is tracked here.
    private bool _isAttachedToVisualTree;
    private Control? _header;
    private Rectangle? _activeIndicator;
    private FlyoutHost? _flyoutHost;
    private NavItemFlyout? _itemFlyout;

    public TopNavItem()
    {
        _commandState = new NavCommandState(UpdateIsEffectivelyEnabled);
    }

    // The item opens a flyout while it belongs to a navigation, its node has entries and its template has a host.
    private bool CanOpenFlyout => HasChildren && OwnerNav is not null && Node is not null && _flyoutHost is not null;

    protected override bool IsEnabledCore => base.IsEnabledCore && _commandState.CanExecute;

    protected override AutomationPeer OnCreateAutomationPeer() => new TopNavItemAutomationPeer(this);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        // A flyout belongs to the host of the previous template.
        ReleaseFlyout();
        if (_header is not null)
        {
            _header.PointerEntered -= HandleHeaderPointerEntered;
        }

        _header          = e.NameScope.Find<Control>("PART_Header");
        _flyoutHost      = e.NameScope.Find<FlyoutHost>("PART_FlyoutHost");
        _activeIndicator = e.NameScope.Find<Rectangle>("PART_ActiveIndicator");
        if (_header is not null && _flyoutHost is not null)
        {
            _header.PointerEntered += HandleHeaderPointerEntered;
        }

        ConfigureActiveIndicator();
        if (OwnerNav is { } ownerNav)
        {
            // The focus outline of the keyboard active item adorns the header part, which a new template replaces.
            if (ReferenceEquals(ownerNav.KeyboardNavigator.ActiveItem, this))
            {
                ownerNav.KeyboardNavigator.UpdateFocusOutline();
            }

            if (ownerNav.IsPopupPinnedOpen)
            {
                ownerNav.ReconcilePinned();
            }
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttachedToVisualTree = true;
        UpdateCommandSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseFlyout();
        base.OnDetachedFromVisualTree(e);
        _isAttachedToVisualTree = false;
        UpdateCommandSubscription();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsSelectedProperty)
        {
            PseudoClasses.Set(TopNavPseudoClass.Selected, change.GetNewValue<bool>());
        }
        else if (change.Property == IsInSelectedPathProperty)
        {
            PseudoClasses.Set(TopNavPseudoClass.SelectedPath, change.GetNewValue<bool>());
        }
        else if (change.Property == IsKeyboardActiveProperty)
        {
            PseudoClasses.Set(TopNavPseudoClass.KeyboardActive, change.GetNewValue<bool>());
        }
        else if (change.Property == IsFlyoutOpenProperty)
        {
            PseudoClasses.Set(TopNavPseudoClass.Open, change.GetNewValue<bool>());
        }
        else if (change.Property == CommandProperty || change.Property == CommandParameterProperty)
        {
            UpdateCommandSubscription();
        }
        else if (change.Property == ActiveBarScaleXProperty)
        {
            ConfigureActiveIndicator();
        }
        else if (change.Property == BoundsProperty && _itemFlyout is { } itemFlyout)
        {
            // The popup below the item is never narrower than the item.
            itemFlyout.Flyout.PresenterMinWidth = Bounds.Width;
        }
    }

    // The command holds the item through CanExecuteChanged only while the item is attached and bound to a node of a
    // navigation, so a detached or recycled container is never kept alive by the command.
    private void UpdateCommandSubscription()
    {
        _commandState.Update(Command, CommandParameter, OwnerNav is not null && _isAttachedToVisualTree);
    }

    private void HandleFlyoutIsOpenChanged(object? sender, EventArgs e)
    {
        IsFlyoutOpen = sender is NavItemFlyout { IsOpen: true } itemFlyout && ReferenceEquals(itemFlyout, _itemFlyout);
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

    private void ConfigureActiveIndicator()
    {
        if (_activeIndicator is null)
        {
            return;
        }

        if (_activeIndicator.RenderTransform is ScaleTransform scaleTransform)
        {
            scaleTransform.ScaleX = ActiveBarScaleX;
            scaleTransform.ScaleY = 1.0;
        }
        else
        {
            _activeIndicator.RenderTransform = new ScaleTransform(ActiveBarScaleX, 1.0);
        }

        _activeIndicator.RenderTransformOrigin = RelativePoint.Center;
    }
}
