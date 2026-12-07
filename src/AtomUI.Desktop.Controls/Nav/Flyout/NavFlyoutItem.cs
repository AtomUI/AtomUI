using System.Reactive.Disposables;
using System.Windows.Input;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The menu item that a <see cref="NavFlyout" /> shows for an <see cref="INavNode" />. Its <c>DataContext</c> is the
/// node; header, header template, icon, enabled state and danger flag are read from the node while the item is in
/// a visual tree, and the child entries of the node become its submenu. <c>:nav-selected</c> marks the selected
/// node and <c>:selected-path</c> its ancestors, both read from the selection state of the owning navigation control.
/// <c>:selected</c> keeps the meaning Avalonia gives it: the item highlighted by the pointer or the keyboard.
/// </summary>
[PseudoClasses(NavSelectedPseudoClass, SelectedPathPseudoClass)]
internal sealed class NavFlyoutItem : MenuItem
{
    internal const string NavSelectedPseudoClass = ":nav-selected";
    internal const string SelectedPathPseudoClass = ":selected-path";

    internal static readonly StyledProperty<bool> IsDarkStyleProperty =
        NavFlyoutPresenter.IsDarkStyleProperty.AddOwner<NavFlyoutItem>();

    private static readonly object NodeRecycleKey = new();
    private static readonly object GroupRecycleKey = new();
    private static readonly object DividerRecycleKey = new();

    private CompositeDisposable? _nodeBindings;
    private ICommand? _subscribedCommand;
    private EventHandler? _canExecuteChangedHandler;
    private DispatcherOperation? _pendingCanExecuteUpdate;
    private bool _commandCanExecute = true;
    // IsAttachedToVisualTree() still reports true inside OnDetachedFromVisualTree, so attachment is tracked here.
    private bool _isAttachedToVisualTree;

    internal bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    /// <summary>
    /// The node that the item shows, or <see langword="null" /> while the item is not prepared for a node.
    /// </summary>
    internal INavNode? Node { get; private set; }

    internal NavSelectionState? NavSelection { get; private set; }

    internal bool IsLeaf => ItemCount == 0;

    internal void PrepareNode(INavNode node, NavSelectionState? selection)
    {
        Node         = node;
        NavSelection = selection;
        SetCurrentValue(ItemsSourceProperty, node.Entries);
        ApplySelectionMarks();
        if (_isAttachedToVisualTree)
        {
            BindNodeValues();
        }

        UpdateCommandSubscription();
    }

    internal void ClearNode()
    {
        ReleaseNodeBindings();
        Node         = null;
        NavSelection = null;
        ClearValue(ItemsSourceProperty);
        ApplySelectionMarks();
        UpdateCommandSubscription();
    }

    // The item reads the command state of the node so that it looks and behaves as the expanded navigation item; it
    // never executes the command.
    protected override bool IsEnabledCore => base.IsEnabledCore && _commandCanExecute;

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsEntryContainer(item, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return CreateEntryContainer(item);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        PrepareEntryContainer(container, item, NavSelection);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttachedToVisualTree = true;
        // The flyout keeps its containers between openings, and the owner commits the selection while the popup is
        // closed, so the marks are read again on every opening.
        ApplySelectionMarks();
        BindNodeValues();
        UpdateCommandSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _isAttachedToVisualTree = false;
        // A closed popup releases the node: no subscription keeps the item alive, and the node icon gets no parent.
        ReleaseNodeBindings();
        UpdateCommandSubscription();
    }

    // The command holds the item through CanExecuteChanged only while the item is attached and bound to a node, so a
    // closed popup or a recycled container is never kept alive by the command.
    private void UpdateCommandSubscription()
    {
        var command = _isAttachedToVisualTree ? Node?.Command : null;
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
        var canExecute = _subscribedCommand?.CanExecute(Node?.CommandParameter) ?? true;
        if (canExecute != _commandCanExecute)
        {
            _commandCanExecute = canExecute;
            UpdateIsEffectivelyEnabled();
        }
    }

    private void BindNodeValues()
    {
        ReleaseNodeBindings();
        if (Node is not { } node)
        {
            return;
        }

        _nodeBindings = new CompositeDisposable(5)
        {
            BindUtils.RelayBind(node, nameof(INavNode.Header), n => n.Header, this, HeaderProperty),
            BindUtils.RelayBind(node, nameof(INavNode.Icon), n => n.Icon, this, IconProperty),
            BindUtils.RelayBind(node, nameof(INavNode.IsEnabled), n => n.IsEnabled, this, IsEnabledProperty),
            BindUtils.RelayBind(node, nameof(INavNode.IsDanger), n => n.IsDanger, this, IsDangerProperty)
        };
        // A node without a template keeps the item template that the owner of the container relays.
        if (node.HeaderTemplate is not null)
        {
            _nodeBindings.Add(BindUtils.RelayBind(node, nameof(INavNode.HeaderTemplate), n => n.HeaderTemplate, this,
                HeaderTemplateProperty));
        }
    }

    private void ReleaseNodeBindings()
    {
        _nodeBindings?.Dispose();
        _nodeBindings = null;
    }

    private void ApplySelectionMarks()
    {
        var node = Node;
        PseudoClasses.Set(NavSelectedPseudoClass, node is not null && NavSelection?.IsSelected(node) == true);
        PseudoClasses.Set(SelectedPathPseudoClass, node is not null && NavSelection?.IsInSelectedPath(node) == true);
    }

    internal static bool NeedsEntryContainer(object? item, out object? recycleKey)
    {
        recycleKey = item switch
        {
            INavNode => NodeRecycleKey,
            NavGroup => GroupRecycleKey,
            NavDivider => DividerRecycleKey,
            _ => throw new InvalidOperationException(
                $"Unsupported navigation flyout entry type {item?.GetType().Name ?? "<null>"}.")
        };
        return true;
    }

    internal static Control CreateEntryContainer(object? item)
    {
        return item switch
        {
            INavNode => new NavFlyoutItem(),
            NavGroup => new NavFlyoutItemGroup(),
            NavDivider => new NavFlyoutSeparator(),
            _ => throw new InvalidOperationException(
                $"Unsupported navigation flyout entry type {item?.GetType().Name ?? "<null>"}.")
        };
    }

    internal static void PrepareEntryContainer(Control container, object? item, NavSelectionState? selection)
    {
        switch (container, item)
        {
            case (NavFlyoutItem navItem, INavNode node):
                navItem.PrepareNode(node, selection);
                break;

            case (NavFlyoutItemGroup groupItem, NavGroup group):
                groupItem.PrepareGroup(group, selection);
                break;

            case (MenuSeparator separator, NavDivider):
                separator.Orientation = Orientation.Horizontal;
                break;

            default:
                throw new InvalidOperationException(
                    $"Navigation flyout container {container.GetType().Name} is incompatible with entry " +
                    $"{item?.GetType().Name ?? "<null>"}.");
        }
    }

    internal static void ClearEntryContainer(Control container)
    {
        switch (container)
        {
            case NavFlyoutItem navItem:
                navItem.ClearNode();
                break;

            case NavFlyoutItemGroup groupItem:
                groupItem.ClearGroup();
                break;
        }
    }
}
