using System.Reactive.Disposables;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The menu flyout that a navigation control opens for an item with child entries: it shows the entries of
/// <see cref="OwnerNode" /> as cascading menu items with the navigation look, marks the selected node and its
/// ancestors from <see cref="Selection" />, and raises <see cref="ItemInvoked" /> when a leaf is invoked. It never
/// writes the selection and never runs the command of a node; the owning control does both.
/// </summary>
internal sealed class NavFlyout : MenuFlyout
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<NavFlyout, bool>(nameof(IsDarkStyle));

    public static readonly StyledProperty<double> PresenterMinWidthProperty =
        AvaloniaProperty.Register<NavFlyout, double>(nameof(PresenterMinWidth));

    /// <summary>
    /// The node whose entries the flyout shows, or <see langword="null" /> for an empty flyout.
    /// </summary>
    /// <remarks>
    /// The items show the icons of the nodes, and a <c>PathIcon</c> has one visual parent at a time: the owner must
    /// have released the icons of the entries of the node before the flyout opens. The menu items use the same resource scope
    /// as inline items for the duration of their visual attachment. A <see langword="null" /> owner, or an owner
    /// without entries, opens an empty popup; the owner is expected not to open the flyout then.
    /// </remarks>
    public INavNode? OwnerNode
    {
        get => _ownerNode;
        set
        {
            _ownerNode = value;
            ItemsSource = value?.Entries;
        }
    }

    /// <summary>
    /// The selection state of the owning control that the items read <c>:nav-selected</c> and <c>:selected-path</c>
    /// from. The flyout reads it only.
    /// </summary>
    /// <remarks>
    /// Set it once, before the first opening, and back to <see langword="null" /> when the flyout is released. Realized
    /// containers keep the state instance they were prepared with, so a different instance assigned later does not
    /// reach them. A change of the selection inside the instance is applied to every realized item at once, open or
    /// closed: an open flyout shows the new selection while it closes, and a closed one opens with the current marks
    /// and runs no state transition from the earlier selection.
    /// </remarks>
    public NavSelectionState? Selection
    {
        get => _selection;
        set
        {
            if (ReferenceEquals(_selection, value))
            {
                return;
            }

            if (_selection is not null)
            {
                _selection.Changed -= HandleSelectionChanged;
            }

            _selection = value;
            if (_selection is not null)
            {
                _selection.Changed += HandleSelectionChanged;
            }

            if (_navPresenter is not null)
            {
                _navPresenter.NavSelection = value;
            }
        }
    }

    /// <summary>
    /// Whether the popups and the items take the dark navigation colors.
    /// </summary>
    public bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    /// <summary>
    /// The least width of the popup, on top of the minimum width that the presenter theme gives it. A top navigation
    /// sets the width of its item, so that the popup below the item is never narrower than the item.
    /// </summary>
    public double PresenterMinWidth
    {
        get => GetValue(PresenterMinWidthProperty);
        set => SetValue(PresenterMinWidthProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when a leaf item of the flyout is invoked, with the node of the item. A node with child entries opens
    /// its submenu and does not raise it.
    /// </summary>
    /// <remarks>
    /// The flyout may still be open when the event is raised: the menu family does not close it for an item inside a
    /// group. The owner closes the flyout after it has handled the event.
    /// </remarks>
    public event EventHandler<NavFlyoutItemInvokedEventArgs>? ItemInvoked;

    #endregion

    #region 内部协作 API

    /// <summary>
    /// The presenter of the current or last opening, or <see langword="null" /> before the first opening. The owner
    /// reads it to move the keyboard focus into the menu.
    /// </summary>
    internal NavFlyoutPresenter? NavPresenter => _navPresenter;

    internal void ReleasePresenter()
    {
        _presenterBindingDisposables?.Dispose();
        _presenterBindingDisposables = null;
        _navPresenter = null;
    }

    internal override (object PopupRoot, object OverlayHost) GetPopupShadowTokenResourceKeys() =>
        (NavFlyoutPresenterTokenKind.MenuPopupShadows, NavFlyoutPresenterTokenKind.MenuPopupShadows);

    #endregion

    private INavNode? _ownerNode;

    private NavSelectionState? _selection;

    private NavFlyoutPresenter? _navPresenter;

    private CompositeDisposable? _presenterBindingDisposables;

    protected override Control CreatePresenter()
    {
        // Releases the connections to a previous presenter.
        _presenterBindingDisposables?.Dispose();
        _presenterBindingDisposables = new CompositeDisposable(12);

        _navPresenter = new NavFlyoutPresenter
        {
            MenuFlyout   = this,
            NavSelection = _selection
        };
        Presenter = _navPresenter;

        _navPresenter.MenuItemClicked += HandleMenuItemClicked;
        _presenterBindingDisposables.Add(FlyoutItemsSource.Attach(_navPresenter, Items));
        // The presenter is created on demand outside the navigation template. Its bindings have to
        // follow this flyout until the presenter is replaced or the owning item releases it.
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, ItemTemplateProperty, _navPresenter, MenuFlyoutPresenter.ItemTemplateProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, ItemContainerThemeProperty, _navPresenter,
                MenuFlyoutPresenter.ItemContainerThemeProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, IsArrowVisibleEffectiveProperty, _navPresenter,
                MenuFlyoutPresenter.IsArrowVisibleProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, IsMotionEnabledProperty, _navPresenter,
                MenuFlyoutPresenter.IsMotionEnabledProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, IsScrollEnabledProperty, _navPresenter,
                MenuFlyoutPresenter.IsScrollEnabledProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, IsOverlayPopupEnabledProperty, _navPresenter,
                MenuFlyoutPresenter.IsOverlayPopupEnabledProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, ArrowPositionProperty, _navPresenter,
                MenuFlyoutPresenter.ArrowPositionProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, IsPopupPinnedOpenProperty, _navPresenter,
                MenuFlyoutPresenter.IsPopupPinnedOpenProperty));
        ConfigureArrowPosition();
        ConfigureShowArrowEffective();

        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, IsDarkStyleProperty, _navPresenter, NavFlyoutPresenter.IsDarkStyleProperty));
        _presenterBindingDisposables.Add(
            BindUtils.RelayBind(this, PresenterMinWidthProperty, _navPresenter, Layoutable.MinWidthProperty));
        _presenterBindingDisposables.Add(Disposable.Create(_navPresenter, presenter =>
            presenter.MenuItemClicked -= HandleMenuItemClicked));
        return _navPresenter;
    }

    private void HandleSelectionChanged(object? sender, EventArgs e)
    {
        if (_navPresenter is not null)
        {
            NavFlyoutItem.RefreshSelectionMarks(_navPresenter);
        }
    }

    private void HandleMenuItemClicked(object? sender, FlyoutMenuItemClickedEventArgs e)
    {
        if (e.Item is NavFlyoutItem { IsLeaf: true, IsEffectivelyEnabled: true, Node: { } node })
        {
            ItemInvoked?.Invoke(this, new NavFlyoutItemInvokedEventArgs(node));
        }
    }
}

/// <summary>
/// The arguments of <see cref="NavFlyout.ItemInvoked" />: the node of the invoked leaf item.
/// </summary>
internal sealed class NavFlyoutItemInvokedEventArgs : EventArgs
{
    public NavFlyoutItemInvokedEventArgs(INavNode node)
    {
        Node = node;
    }

    public INavNode Node { get; }
}
