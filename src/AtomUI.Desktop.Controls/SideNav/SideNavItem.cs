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
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The container of one node of a <see cref="SideNav" />. It shows the header of the node and, below it, the child
/// entries of the node in a viewport that expands in place. Its <c>DataContext</c> is the node.
/// </summary>
[PseudoClasses(SideNavPseudoClass.Expanded, SideNavPseudoClass.TopLevel, SideNavPseudoClass.Selected,
    SideNavPseudoClass.SelectedPath, SideNavPseudoClass.KeyboardActive)]
internal sealed class SideNavItem : HeaderedItemsControl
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

    public TimeSpan ExpandMotionDuration
    {
        get => GetValue(ExpandMotionDurationProperty);
        set => SetValue(ExpandMotionDurationProperty, value);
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

    #endregion

    #region 内部协作 API

    internal SideNav? OwnerNav { get; private set; }
    internal SideNavItem? ParentItem { get; private set; }
    internal bool IsTopLevel { get; private set; }
    internal INavNode? Node => DataContext as INavNode;
    internal Control? HeaderPart => _header;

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
    }

    /// <summary>
    /// Releases what the container borrowed from its entry. The owner is dropped first, so that resetting
    /// <see cref="IsExpanded" /> is not written back to the expansion state.
    /// </summary>
    internal void ClearEntryContext()
    {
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
        ClearValue(IsDangerProperty);
        ClearValue(IsEnabledProperty);
        ClearValue(IsDarkStyleProperty);
        ClearValue(IsItemBackgroundEnabledProperty);
        ClearValue(IsMotionEnabledProperty);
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

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() => new StackPanel());

    private CompositeDisposable? _entryBindings;
    private ICommand? _subscribedCommand;
    private EventHandler? _canExecuteChangedHandler;
    private DispatcherOperation? _pendingCanExecuteUpdate;
    private bool _commandCanExecute = true;
    // IsAttachedToVisualTree() still reports true inside OnDetachedFromVisualTree, so attachment is tracked here.
    private bool _isAttachedToVisualTree;
    private Control? _header;
    private ContentViewport? _childItemsViewport;

    static SideNavItem()
    {
        ItemsPanelProperty.OverrideDefaultValue<SideNavItem>(DefaultPanel);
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
        _header             = e.NameScope.Find<Control>("PART_Header");
        _childItemsViewport = e.NameScope.Find<ContentViewport>("PART_ChildItemsViewport");
        SnapChildItemsViewport();
    }

    protected override bool IsEnabledCore => base.IsEnabledCore && _commandCanExecute;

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
        else if (change.Property == CommandProperty)
        {
            UpdateCommandSubscription();
        }
        else if (change.Property == CommandParameterProperty)
        {
            UpdateCanExecute();
        }
        else if (change.Property == ItemCountProperty)
        {
            HasChildren = ItemCount > 0;
        }
        else if (change.Property == IsMotionEnabledProperty && !change.GetNewValue<bool>())
        {
            SnapChildItemsViewport();
        }
    }

    // The command holds the item through CanExecuteChanged only while the item is attached and bound to a node of a
    // navigation, so a detached or recycled container is never kept alive by the command. Every change of those
    // conditions or of the command comes through here: Command changes, attachment, detachment, and the entry
    // context update that ClearEntryContext makes.
    private void UpdateCommandSubscription()
    {
        var command = OwnerNav is not null && _isAttachedToVisualTree ? Command : null;
        if (!ReferenceEquals(command, _subscribedCommand))
        {
            _canExecuteChangedHandler ??= HandleCanExecuteChanged;
            if (_subscribedCommand is not null)
            {
                _subscribedCommand.CanExecuteChanged -= _canExecuteChangedHandler;
            }

            _subscribedCommand = command;
            if (command is not null)
            {
                command.CanExecuteChanged += _canExecuteChangedHandler;
            }
        }

        if (_subscribedCommand is null)
        {
            _pendingCanExecuteUpdate?.Abort();
            _pendingCanExecuteUpdate = null;
        }

        UpdateCanExecute();
    }

    // A command can raise CanExecuteChanged from any thread and many times in a row; the evaluation is queued once on
    // the UI thread.
    private void HandleCanExecuteChanged(object? sender, EventArgs e)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.Post(QueueCanExecuteUpdate, DispatcherPriority.Input);
            return;
        }

        QueueCanExecuteUpdate();
    }

    private void QueueCanExecuteUpdate()
    {
        if (_subscribedCommand is null || _pendingCanExecuteUpdate is not null)
        {
            return;
        }

        _pendingCanExecuteUpdate = Dispatcher.InvokeAsync(() =>
        {
            _pendingCanExecuteUpdate = null;
            UpdateCanExecute();
        }, DispatcherPriority.Input);
    }

    private void UpdateCanExecute()
    {
        var canExecute = _subscribedCommand?.CanExecute(CommandParameter) ?? true;
        if (canExecute != _commandCanExecute)
        {
            _commandCanExecute = canExecute;
            UpdateIsEffectivelyEnabled();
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
