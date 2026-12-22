using System.Reactive.Linq;
using AtomUI.Theme;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One tab of a <see cref="TabControl" /> or a <see cref="CardTabControl" />. It shows the header, an
/// optional leading icon and an optional close button, and it reports focus and pointer input to the
/// owning tab control, which updates the selection and drives tab activation and drag reordering.
/// </summary>
[PseudoClasses(StdPseudoClass.Pressed, StdPseudoClass.Selected)]
[TokenOwnerTransparent]
public partial class TabItem : AbstractTabItem, ISelectable
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="TabStripPlacement" /> property.
    /// </summary>
    public new static readonly DirectProperty<TabItem, Dock?> TabStripPlacementProperty =
        AbstractTabItem.TabStripPlacementProperty.AddOwner<TabItem>(owner => owner.TabStripPlacement);

    /// <summary>
    /// Identifies the <see cref="IsSelected" /> property.
    /// </summary>
    public new static readonly StyledProperty<bool> IsSelectedProperty =
        AbstractTabItem.IsSelectedProperty.AddOwner<TabItem>();

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<TabItem, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="CloseIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> CloseIconProperty =
        AvaloniaProperty.Register<TabItem, PathIcon?>(nameof(CloseIcon));

    /// <summary>
    /// Identifies the <see cref="IsClosable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClosableProperty =
        AvaloniaProperty.Register<TabItem, bool>(nameof(IsClosable));

    /// <summary>
    /// Identifies the <see cref="IsAutoHideCloseButton" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoHideCloseButtonProperty =
        AvaloniaProperty.Register<TabItem, bool>(nameof(IsAutoHideCloseButton));

    /// <summary>
    /// Identifies the <see cref="CloseButtonOpacity" /> property.
    /// </summary>
    public static readonly StyledProperty<double> CloseButtonOpacityProperty =
        AvaloniaProperty.Register<TabItem, double>(nameof(CloseButtonOpacity));

    /// <summary>
    /// Identifies the <see cref="LineMaskMargin" /> property.
    /// </summary>
    public static readonly DirectProperty<TabItem, Thickness> LineMaskMarginProperty =
        AvaloniaProperty.RegisterDirect<TabItem, Thickness>(
            nameof(LineMaskMargin),
            o => o.LineMaskMargin,
            (o, v) => o.LineMaskMargin = v);

    /// <summary>
    /// Edge of the tab strip the tab belongs to, with the contract of
    /// <see cref="AbstractTabItem.TabStripPlacement" />. The owning tab control copies its own placement here when
    /// it prepares the tab and when that placement changes; the value is <see langword="null" /> until then. The
    /// tab theme uses it to lay the tab out for a horizontal or vertical strip. The setter is internal.
    /// </summary>
    public new Dock? TabStripPlacement
    {
        get => base.TabStripPlacement;
        internal set => base.TabStripPlacement = value;
    }

    /// <summary>
    /// Whether the tab is the selected one, with the contract of <see cref="AbstractTabItem.IsSelected" />. The
    /// owning tab control maintains the value together with its own selection; <see langword="true" /> also sets
    /// the <c>:selected</c> pseudo-class.
    /// </summary>
    public new bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>
    /// Icon shown at the start of the tab, before the header; <see langword="null" /> shows no icon. Setting or
    /// clearing the icon notifies the owning tab control, which then decides whether the tabs without an icon
    /// keep an empty icon slot.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Custom close icon. A null value uses the default glyph without changing the bound value.
    /// While the tab is closable, <see langword="null" /> falls back to the default <c>CloseOutlined</c> icon.
    /// </summary>
    public PathIcon? CloseIcon
    {
        get => GetValue(CloseIconProperty);
        set => SetValue(CloseIconProperty, value);
    }

    /// <summary>
    /// Whether the tab shows a close button at the end of its header. Clicking the button asks the owning
    /// <see cref="BaseTabControl" /> to close the tab. The default is <see langword="false" />.
    /// </summary>
    public bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>
    /// Whether the close button of a closable tab stays transparent until the pointer is over the tab; while
    /// transparent it still takes its place and receives clicks. It has no effect while
    /// <see cref="IsClosable" /> is <see langword="false" />. The default is <see langword="false" />, which
    /// paints the button as soon as the tab is closable.
    /// </summary>
    public bool IsAutoHideCloseButton
    {
        get => GetValue(IsAutoHideCloseButtonProperty);
        set => SetValue(IsAutoHideCloseButtonProperty, value);
    }

    /// <summary>
    /// Opacity applied to the tab close button in the template, driven by <see cref="IsAutoHideCloseButton" /> and
    /// pointer-over state.
    /// </summary>
    public double CloseButtonOpacity
    {
        get => GetValue(CloseButtonOpacityProperty);
        set => SetValue(CloseButtonOpacityProperty, value);
    }

    // Card only
    private Thickness _lineMaskMargin;

    /// <summary>
    /// Margin of the border-masking strip in a card tab template that covers the shared separator line along the
    /// active tab edge.
    /// </summary>
    public Thickness LineMaskMargin
    {
        get => _lineMaskMargin;
        internal set => SetAndRaise(LineMaskMarginProperty, ref _lineMaskMargin, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<SizeType> EffectiveSizeTypeProperty =
        AvaloniaProperty.Register<TabItem, SizeType>(nameof(EffectiveSizeType), SizeType.Middle);

    internal static readonly StyledProperty<bool> IsTabReorderDraggingProperty =
        AvaloniaProperty.Register<TabItem, bool>(nameof(IsTabReorderDragging));

    internal static readonly StyledProperty<TabSharp> ShapeProperty =
        AvaloniaProperty.Register<TabItem, TabSharp>(nameof(Shape));

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TabItem>();

    internal static readonly StyledProperty<bool> HasIconProperty =
        AvaloniaProperty.Register<TabItem, bool>(nameof(HasIcon));

    internal static readonly DirectProperty<TabItem, PathIcon?> EffectiveCloseIconProperty =
        AvaloniaProperty.RegisterDirect<TabItem, PathIcon?>(nameof(EffectiveCloseIcon), item => item.EffectiveCloseIcon);

    internal static readonly StyledProperty<bool> IsIconSlotReservedProperty =
        AvaloniaProperty.Register<TabItem, bool>(nameof(IsIconSlotReserved));

    internal SizeType EffectiveSizeType
    {
        get => GetValue(EffectiveSizeTypeProperty);
        set => SetValue(EffectiveSizeTypeProperty, value);
    }

    internal bool IsTabReorderDragging
    {
        get => GetValue(IsTabReorderDraggingProperty);
        set => SetValue(IsTabReorderDraggingProperty, value);
    }

    internal TabSharp Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal bool HasIcon
    {
        get => GetValue(HasIconProperty);
        set => SetValue(HasIconProperty, value);
    }

    private PathIcon? _effectiveCloseIcon;

    internal PathIcon? EffectiveCloseIcon
    {
        get => _effectiveCloseIcon;
        private set => SetAndRaise(EffectiveCloseIconProperty, ref _effectiveCloseIcon, value);
    }

    internal bool IsIconSlotReserved
    {
        get => GetValue(IsIconSlotReservedProperty);
        set => SetValue(IsIconSlotReservedProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void SetTabReorderDragging(bool isDragging)
    {
        IsTabReorderDragging = isDragging;
        PseudoClasses.Set(StdPseudoClass.Pressed, isDragging);
    }

    #endregion

    private PathIcon? _defaultCloseIcon;
    private readonly TransitionInitializationSession _transitionInitialization;
    private IDisposable? _shapeThemeBinding;

    static TabItem()
    {
        PressedMixin.Attach<TabItem>();
        // A detached tab can reuse its existing template. Route the live button's click
        // through the item so a transient null template cannot lose the subscription.
        Avalonia.Controls.Button.ClickEvent.AddClassHandler<TabItem>(static (item, args) =>
        {
            if (args.Source is IconButton { Name: "PART_ItemCloseButton" } button &&
                ReferenceEquals(button.TemplatedParent, item) && item.Parent is BaseTabControl owner)
            {
                owner.CloseTab(item);
            }
        });
    }

    public TabItem()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    /// <summary>
    /// Resets the transition initialization session when the tab leaves the visual tree;
    /// <see cref="OnApplyTemplate" /> and <see cref="OnLoaded" /> complete it again after a re-attach. Calls
    /// the base member after the reset; an override must call it.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Resets the transition initialization session when the template of the tab is replaced;
    /// <see cref="OnApplyTemplate" /> completes it again for the new template. Calls the base member after the
    /// reset; an override must call it.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Resolves the shape theme in the current logical scope and synchronizes the icon state.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        UpdateShapeThemeBinding();
        ConfigureHasIcon();
    }

    /// <summary>
    /// Releases the shape theme subscription. Removing an individual tab also releases its icon slot.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _shapeThemeBinding?.Dispose();
        _shapeThemeBinding = null;
        base.OnDetachedFromLogicalTree(e);
        if (ReferenceEquals(e.Source, this))
        {
            IsIconSlotReserved = false;
            if (HasIcon && e.Parent is BaseTabControl owner)
            {
                owner.NotifyTabItemIconStateChanged();
            }
        }
    }

    /// <summary>
    /// Resolves the header presenter and completes transition initialization.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _transitionInitialization.CompleteInitialization();
    }

    /// <summary>
    /// Besides the base behavior, keeps the tab in step with its own state: a changed <c>Shape</c> re-applies the
    /// shape theme while the tab is attached to the logical tree, a changed <see cref="CloseIcon" /> or
    /// <see cref="IsClosable" /> re-evaluates the default close icon, a changed <see cref="Icon" /> updates
    /// <c>HasIcon</c>, and a changed <see cref="TabStripPlacement" /> updates the margin of the line mask.
    /// An override must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == IsClosableProperty || change.Property == IsEffectivelyEnabledProperty) &&
            Parent is ITabMenuHost host)
        {
            host.ActiveTabMenu?.NotifyTabAvailabilityChanged();
        }
        if (this.IsAttachedToLogicalTree())
        {
            if (change.Property == ShapeProperty)
            {
                UpdateShapeThemeBinding();
            }
        }

        if (change.Property == CloseIconProperty || change.Property == IsClosableProperty)
        {
            UpdateCloseIcon();
        }
        else if (change.Property == IconProperty)
        {
            ConfigureHasIcon();
        }
        else if (change.Property == TabStripPlacementProperty)
        {
            HandleTabStripPlacementChanged();
        }
    }

    /// <summary>
    /// Calls the base member, then lets the owning tab control update its selection from the focus event. An
    /// override must call the base member.
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        UpdateSelectionFromEvent(e);
    }

    /// <summary>
    /// Tells the owning tab control that a tab activation and a tab reorder press started on this tab, calls the
    /// base member, lets the tab control update its selection from the event and finally reports that the reorder
    /// press completed. An override must call the base member.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var tabControl = ItemsControl.ItemsControlFromItemContainer(this) as BaseTabControl;
        tabControl?.Interaction.Press(this, e, tabControl.TabActivationTrigger, tabControl.IsTabReorderEnabled);

        base.OnPointerPressed(e);
        UpdateSelectionFromEvent(e);

        tabControl?.Interaction.CaptureForReorder(this, e);
    }

    /// <summary>
    /// Completes a pending activation after the host has handled any drag in the tunnel phase.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        var tabControl = ItemsControl.ItemsControlFromItemContainer(this) as BaseTabControl;
        UpdateSelectionFromEvent(e);
        base.OnPointerReleased(e);
        tabControl?.Interaction.EndActivation(e.Pointer);
    }

    /// <summary>
    /// Forwards an input event that should select this tab to the owning selecting items control.
    /// </summary>
    /// <param name="e">
    /// The routed event that targets this tab.
    /// </param>
    /// <returns>
    /// The value returned by the owning control, or <see langword="false" /> when the tab has no owning selecting
    /// items control.
    /// </returns>
    protected bool UpdateSelectionFromEvent(RoutedEventArgs e) =>
        SelectingItemsControl.ItemsControlFromItemContainer(this)?.UpdateSelectionFromEvent(this, e) ?? false;

    /// <summary>
    /// Called when the access key of the tab is invoked. Focuses the tab, selects it with <c>SetCurrentValue</c>
    /// so that a binding on <see cref="IsSelected" /> is kept, and marks the event handled. This member does not
    /// call the base member.
    /// </summary>
    protected override void OnAccessKey(RoutedEventArgs e)
    {
        Focus();
        SetCurrentValue(IsSelectedProperty, true);
        e.Handled = true;
    }

    /// <summary>
    /// Calls the base member, then completes the transition initialization of the tab. An override must call the
    /// base member.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _transitionInitialization.CompleteInitialization();
    }

    private void ConfigureHasIcon()
    {
        var hasIcon = Icon is not null;
        if (HasIcon == hasIcon)
        {
            return;
        }

        HasIcon = hasIcon;
        NotifyIconSlotOwner();
    }

    private void NotifyIconSlotOwner()
    {
        var tabControl = ItemsControl.ItemsControlFromItemContainer(this) as BaseTabControl ??
                         Parent as BaseTabControl;
        tabControl?.NotifyTabItemIconStateChanged();
    }

    private void UpdateCloseIcon()
    {
        EffectiveCloseIcon = IsClosable ? CloseIcon ?? (_defaultCloseIcon ??= new CloseOutlined()) : null;
    }

    private void UpdateShapeThemeBinding()
    {
        _shapeThemeBinding?.Dispose();
        // A ControlTheme cannot choose its own Theme. Keep this named shape fallback at Style priority,
        // scoped by Avalonia's resource observable so that an application Theme or binding remains effective.
        var key = Shape == TabSharp.Line ? "TabItemTheme" : "CardTabItemTheme";
        _shapeThemeBinding = this.Bind(ThemeProperty,
            this.GetResourceObservable(key).Select(static value => value is ControlTheme theme
                ? new BindingValue<ControlTheme?>(theme)
                : BindingValue<ControlTheme?>.Unset), BindingPriority.Style);
    }

    private void HandleTabStripPlacementChanged()
    {
        if (TabStripPlacement == Dock.Top || TabStripPlacement == Dock.Bottom)
        {
            SetCurrentValue(LineMaskMarginProperty, new Thickness(1, 0, 1, 0));
        }
        else
        {
            SetCurrentValue(LineMaskMarginProperty, new Thickness(0, 1, 0, 1));
        }
    }
}
