using System.Collections;
using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Metadata;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A flyout that shows a menu in a <see cref="MenuFlyoutPresenter" />, built from <see cref="Items" /> or
/// <see cref="ItemsSource" />, for example the drop-down of a <c>DropdownButton</c>. A click on a menu item is
/// reported through <see cref="MenuItemClicked" />.
/// </summary>
public class MenuFlyout : Flyout, IScrollAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<MenuFlyout, IEnumerable?>(nameof(ItemsSource));

    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<MenuFlyout, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>
    /// The theme of the <c>MenuItem</c> containers that the presenter generates for the items. Set it on the flyout;
    /// the value is relayed one-way to the item container theme of the presenter.
    /// </summary>
    public static readonly StyledProperty<ControlTheme?> ItemContainerThemeProperty =
        ItemsControl.ItemContainerThemeProperty.AddOwner<MenuFlyout>();

    /// <summary>
    /// Identifies the <see cref="FlyoutPresenterTheme" /> property.
    /// </summary>
    public static readonly StyledProperty<ControlTheme?> FlyoutPresenterThemeProperty =
        AvaloniaProperty.Register<MenuFlyout, ControlTheme?>(nameof(FlyoutPresenterTheme));

    /// <summary>
    /// Identifies the <see cref="MaxVisibleRows" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxVisibleRowsProperty =
        Menu.MaxVisibleRowsProperty.AddOwner<MenuFlyout>();

    /// <summary>
    /// Identifies the <see cref="MaxPopupHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> MaxPopupHeightProperty =
        Menu.MaxPopupHeightProperty.AddOwner<MenuFlyout>();

    /// <summary>
    /// Identifies the <see cref="IsScrollEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollEnabledProperty =
        ScrollAwareControlProperty.IsScrollEnabledProperty.AddOwner<MenuFlyout>();

    /// <summary>
    /// The source of the items shown in the menu. A change is applied to <see cref="Items" />, which then shows the
    /// items of the source and becomes read-only; <see langword="null" /> returns it to an empty collection that
    /// stores its own items. Setting a source while <see cref="Items" /> holds items added directly throws
    /// <see cref="InvalidOperationException" />.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// The template that builds the header of each <c>MenuItem</c> generated from <see cref="Items" />. It is
    /// relayed one-way to the presenter; <see langword="null" /> applies no template.
    /// </summary>
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Default theme for compatible direct and generated rows, including groups and submenus.
    /// A row's own theme wins. A branch can override the default for its children.
    /// </summary>
    public ControlTheme? ItemContainerTheme
    {
        get => GetValue(ItemContainerThemeProperty);
        set => SetValue(ItemContainerThemeProperty, value);
    }

    /// <summary>
    /// Theme for the <see cref="MenuFlyoutPresenter" />. Changes apply while open.
    /// Clearing the value restores theme lookup on the presenter.
    /// </summary>
    public ControlTheme? FlyoutPresenterTheme
    {
        get => GetValue(FlyoutPresenterThemeProperty);
        set => SetValue(FlyoutPresenterThemeProperty, value);
    }

    /// <summary>
    /// Controls scrolling in a menu that is taller than one display page. With <see langword="true" /> the height of
    /// the popup is limited to <c>MaxVisibleRows</c> item rows plus the padding of the presenter, and the items
    /// scroll inside it. With <see langword="false" /> the height is unlimited and no scroll viewer is used.
    /// </summary>
    public bool IsScrollEnabled
    {
        get => GetValue(IsScrollEnabledProperty);
        set => SetValue(IsScrollEnabledProperty, value);
    }

    /// <summary>
    /// Positive number of standard rows used to limit the popup while scrolling is enabled.
    /// The default is 10. A branch can override this value.
    /// </summary>
    public int MaxVisibleRows
    {
        get => GetValue(MaxVisibleRowsProperty);
        set => SetValue(MaxVisibleRowsProperty, value);
    }

    /// <summary>
    /// Optional positive, finite height limit in device-independent pixels, including popup padding.
    /// Scrolling uses the smaller of this limit and the height calculated from <see cref="MaxVisibleRows" />.
    /// The default is <see langword="null" />. Disabling scrolling suspends both limits.
    /// </summary>
    public double? MaxPopupHeight
    {
        get => GetValue(MaxPopupHeightProperty);
        set => SetValue(MaxPopupHeightProperty, value);
    }

    /// <summary>
    /// The items shown in the menu. They can be added in XAML content or through the collection itself, and are
    /// the source of items for the presenter. While <see cref="ItemsSource" /> is set, the collection shows
    /// that source instead and is read-only.
    /// </summary>
    [Content]
    public ItemCollection Items { get; }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when a menu item of the flyout is clicked. <c>Item</c> of the event arguments is the clicked
    /// <c>MenuItem</c>; the sender and the arguments come from the routed <c>MenuItemClicked</c> event of the
    /// presenter.
    /// </summary>
    public event EventHandler<FlyoutMenuItemClickedEventArgs>? MenuItemClicked;

    #endregion

    #region 运行时字段

    private protected MenuFlyoutPresenter? Presenter;

    private CompositeDisposable? _presenterBindingDisposables;

    #endregion

    #region 构造函数

    static MenuFlyout()
    {
        PopupHostModeProperty.OverrideDefaultValue<MenuFlyout>(PopupHostMode.Overlay);
    }

    public MenuFlyout()
    {
        Items = ItemCollectionReflectionExtensions.Create();
        BindPointerPlacementOffsets(FlyoutHostTokenKey.HorizontalOffset, FlyoutHostTokenKey.VerticalOffset);
    }

    #endregion

    #region 内部协作 API

    internal override (object PopupRoot, object OverlayHost) GetPopupShadowTokenResourceKeys() =>
        (MenuFlyoutPresenterTokenKey.MenuPopupShadows, MenuFlyoutPresenterTokenKey.MenuPopupShadows);

    /// <summary>
    /// Returns the drop-down open motion as the default <see cref="Flyout.OpenMotion" /> of the menu, where other
    /// flyouts start with the popover open motion.
    /// </summary>
    internal override AbstractMotion GetDefaultOpenMotion() => PopupMotionDefaults.DropdownOpen;
    internal override MotionSlot OpenMotionSlot => MotionSlot.DropdownOpen;

    /// <summary>
    /// Returns the drop-down close motion as the default <see cref="Flyout.CloseMotion" /> of the menu, where other
    /// flyouts start with the popover close motion.
    /// </summary>
    internal override AbstractMotion GetDefaultCloseMotion() => PopupMotionDefaults.DropdownClose;
    internal override MotionSlot CloseMotionSlot => MotionSlot.DropdownClose;

    #endregion

    #region 控件 API

    /// <summary>
    /// Creates the <see cref="MenuFlyoutPresenter" /> that the popup hosts, connects it to <see cref="Items" />,
    /// forwards the presenter's <c>MenuItemClicked</c> event to <see cref="MenuItemClicked" />, and relays
    /// the item template, the item container theme, the effective arrow visibility, the motion switch,
    /// <see cref="IsScrollEnabled" />, the overlay popup switch, the arrow position and the pinned-open state to it
    /// one-way. The connections to a previous presenter are released first.
    /// </summary>
    protected override Control CreatePresenter()
    {
        _presenterBindingDisposables?.Dispose();
        _presenterBindingDisposables = new CompositeDisposable(14);

        if (Presenter != null)
        {
            Presenter.MenuItemClicked -= HandleMenuItemClicked;
        }

        Presenter = new MenuFlyoutPresenter
        {
            MenuFlyout = this
        };

        Presenter.MenuItemClicked += HandleMenuItemClicked;
        BindMenuPresenter(Presenter, _presenterBindingDisposables);
        return Presenter;
    }

    /// <summary>
    /// Applies any explicit presenter theme before raising the opening event.
    /// </summary>
    protected override void OnOpening(CancelEventArgs args)
    {
        if (FlyoutPresenterTheme is { } theme)
        {
            ApplyPresenterTheme(theme);
        }
        base.OnOpening(args);
    }

    /// <summary>
    /// Calls the base implementation, then updates the item source or the current presenter theme.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsSourceProperty)
        {
            Items.SetItemsSource(change.GetNewValue<IEnumerable?>());
        }
        else if (change.Property == FlyoutPresenterThemeProperty)
        {
            ApplyPresenterTheme(FlyoutPresenterTheme);
        }
    }

    #endregion

    private protected void BindMenuPresenter(MenuFlyoutPresenter presenter, CompositeDisposable bindings)
    {
        BindItemsPresenter(presenter, Items, ItemTemplateProperty, bindings);
        // These menu-specific options follow the same runtime presenter as the shared item bindings.
        BindScrollSetting(IsScrollEnabledProperty);
        BindScrollSetting(MaxVisibleRowsProperty);
        BindScrollSetting(MaxPopupHeightProperty);
        bindings.Add(BindUtils.RelayBind(this, PopupHostModeProperty, presenter,
            MenuFlyoutPresenter.PopupHostModeProperty));

        void BindScrollSetting<T>(StyledProperty<T> property)
        {
            // A flyout creates its presenter outside a control template. Relay explicit settings
            // at template priority, leaving local overrides and the presenter's theme intact.
            // An unset binding at template priority would still mask a theme setter with the
            // registered default. Remove the value entry itself when the owner clears its value.
            var setting = new SerialDisposable();
            bindings.Add(setting);
            bindings.Add(this.GetObservable(property).Subscribe(value =>
            {
                setting.Disposable = IsSet(property)
                    ? presenter.SetValue(property, value, BindingPriority.Template)
                    : null;
            }));
        }
    }

    #region 内部实现

    private void HandleMenuItemClicked(object? sender, FlyoutMenuItemClickedEventArgs e)
    {
        MenuItemClicked?.Invoke(sender, e);
    }

    #endregion
}
