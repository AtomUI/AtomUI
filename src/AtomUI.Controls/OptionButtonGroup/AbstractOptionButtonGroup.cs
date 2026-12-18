using System.Collections.Specialized;
using AtomUI.Controls.Utils;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Selection;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of a control that presents mutually exclusive options as one joined block. An item is an
/// <see cref="AbstractOptionButton" /> or data such as <see cref="OptionButtonData" />; a derived class
/// creates the option buttons in <c>CreateContainerForItemOverride</c>, and they must derive from
/// <see cref="AbstractOptionButton" />. The checked option is the one at
/// <see cref="SelectingItemsControl.SelectedIndex" />.
/// </summary>
[TemplatePart("PART_GroupChrome", typeof(OptionButtonGroupChrome))]
public abstract class AbstractOptionButtonGroup : SelectingItemsControl,
                                                  ICustomizableSizeTypeAware,
                                                  IInteractionEffectAwareControl,
                                                  IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractOptionButtonGroup>();

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<AbstractOptionButtonGroup>();

    /// <summary>
    /// Identifies the <see cref="ButtonStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<OptionButtonStyle> ButtonStyleProperty =
        AvaloniaProperty.Register<AbstractOptionButtonGroup, OptionButtonStyle>(nameof(ButtonStyle), inherits: true);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractOptionButtonGroup>();

    /// <summary>
    /// Identifies the <see cref="IsVisualFeedbackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractOptionButtonGroup>();

    /// <summary>
    /// Identifies the <see cref="EffectiveBorderThickness" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractOptionButtonGroup, Thickness> EffectiveBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<AbstractOptionButtonGroup, Thickness>(nameof(EffectiveBorderThickness),
            o => o.EffectiveBorderThickness,
            (o, v) => o.EffectiveBorderThickness = v);

    /// <summary>
    /// Identifies the <see cref="SelectedOptionBorderColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SelectedOptionBorderColorProperty =
        AvaloniaProperty.Register<AbstractOptionButtonGroup, IBrush?>(nameof(SelectedOptionBorderColor));

    /// <summary>
    /// Size preset of the group, <see cref="CustomizableSizeType.Middle" /> by default.
    /// The theme uses this preset for options without their own size.
    /// It drives the height, the corner radius, the font size, the padding and the icon size.
    /// <see cref="CustomizableSizeType.Custom" /> has no preset of its own here and renders like
    /// <see cref="CustomizableSizeType.Middle" />.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Direction in which the options are lined up,
    /// <see cref="Avalonia.Layout.Orientation.Horizontal" /> by default. It also decides which corners of
    /// an option are rounded and the direction of the separators.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Visual variant of the options, <see cref="OptionButtonStyle.Outline" /> by default.
    /// Options inherit the group value unless they provide their own style.
    /// </summary>
    public OptionButtonStyle ButtonStyle
    {
        get => GetValue(ButtonStyleProperty);
        set => SetValue(ButtonStyleProperty, value);
    }

    /// <summary>
    /// Whether the options animate their foreground, background and border colors when their state changes.
    /// The theme sets it from the shared <c>EnableMotion</c> token, and every option follows the value set
    /// on the group.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether an option plays interaction feedback when a press on it ends. Feedback also requires
    /// <see cref="IsMotionEnabled" /> to be <see langword="true" />. The theme sets it from the shared
    /// <c>EnableInteractionEffect</c> token, and every option follows the value set on the group.
    /// </summary>
    /// <remarks>
    /// Only extra visual effects are affected. Hover and focus cues remain available.
    /// </remarks>
    public bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    private Thickness _effectiveBorderThickness;

    /// <summary>
    /// Border thickness that the theme applies to the outer template frame of the group.
    /// The default value is zero while <c>PART_GroupChrome</c> paints the joined outer border using
    /// <see cref="TemplatedControl.BorderThickness" />.
    /// </summary>
    public Thickness EffectiveBorderThickness
    {
        get => _effectiveBorderThickness;
        set => SetAndRaise(EffectiveBorderThicknessProperty, ref _effectiveBorderThickness, value);
    }

    /// <summary>
    /// Border brush of the highlight border that <c>PART_GroupChrome</c> draws around the selected option in the
    /// <see cref="OptionButtonStyle.Outline" /> style; <see langword="null" /> draws no border.
    /// </summary>
    public IBrush? SelectedOptionBorderColor
    {
        get => GetValue(SelectedOptionBorderColorProperty);
        set => SetValue(SelectedOptionBorderColorProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="OptionChecked" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<OptionCheckedEventArgs> OptionCheckedEvent =
        RoutedEvent.Register<AbstractOptionButtonGroup, OptionCheckedEventArgs>(
            nameof(OptionChecked),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when selection moves to an option, including the initial choice. If the container
    /// is not available yet, the event waits for its preparation. Clearing selection or applying
    /// the template again does not raise this event.
    /// </summary>
    public event EventHandler<OptionCheckedEventArgs>? OptionChecked
    {
        add => AddHandler(OptionCheckedEvent, value);
        remove => RemoveHandler(OptionCheckedEvent, value);
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel =
        new(() => new StackPanel { Orientation = Orientation.Horizontal });

    private readonly BorderRenderHelper _borderRenderHelper = new();
    private OptionButtonGroupChrome? _groupChrome;
    private IPen? _separatorPen;
    private EventHandler? _formValueChanged;
    private bool _checkedNotificationPending;

    static AbstractOptionButtonGroup()
    {
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<AbstractOptionButtonGroup>(false);
        ItemsPanelProperty.OverrideDefaultValue<AbstractOptionButtonGroup>(DefaultPanel);
        OrientationProperty.OverrideDefaultValue<AbstractOptionButtonGroup>(Orientation.Horizontal);
        AffectsMeasure<AbstractOptionButtonGroup>(SizeTypeProperty, OrientationProperty);
        AbstractOptionButton.IsCheckedChangedEvent.AddClassHandler<AbstractOptionButtonGroup>(
            static (group, args) => group.HandleCheckedChanged(args), handledEventsToo: true);
        SelectionChangedEvent.AddClassHandler<AbstractOptionButtonGroup>(
            static (group, args) => group.HandleSelectionChanged(args));
    }

    /// <summary>
    /// Creates a single-selection group. A collection move preserves the selected occurrence.
    /// </summary>
    protected AbstractOptionButtonGroup()
    {
        Selection = new OptionSelectionModel();
    }

    /// <summary>
    /// Releases the previous template's drawing surface. Overrides must call the base method.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _groupChrome = null;
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Resolves the optional group drawing surface. Overrides must call the base method.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _groupChrome = e.NameScope.Find<OptionButtonGroupChrome>("PART_GroupChrome");
    }

    /// <summary>
    /// Invalidates the separators and selected outline after the items move. Overrides must call the base method.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arranged = base.ArrangeOverride(finalSize);
        InvalidateGroupChrome();
        return arranged;
    }

    /// <summary>
    /// Updates the realized options and the drawing surface when group state changes.
    /// Overrides must call the base method.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SelectedItemProperty)
        {
            NotifyFormValueChanged(change.NewValue);
        }
        else if (change.Property == OrientationProperty)
        {
            foreach (var container in GetRealizedContainers())
            {
                if (container is AbstractOptionButton button)
                {
                    button.GroupOrientation = Orientation;
                }
            }
        }
        else if (change.Property == ItemCountProperty)
        {
            // A change at the end leaves the previous or the new last item at the same index.
            var (oldCount, newCount) = change.GetOldAndNewValue<int>();
            var index = Math.Min(oldCount, newCount) - 1;
            if (index >= 0 && ContainerFromIndex(index) is AbstractOptionButton button)
            {
                button.NotifyGroupPositionChanged(GetGroupPosition(index, newCount));
            }
        }

        if (change.Property == OrientationProperty ||
            change.Property == SelectedOptionBorderColorProperty ||
            change.Property == ButtonStyleProperty ||
            change.Property == SelectedIndexProperty ||
            change.Property == ItemCountProperty ||
            change.Property == BackgroundProperty ||
            change.Property == BorderBrushProperty ||
            change.Property == BorderThicknessProperty ||
            change.Property == CornerRadiusProperty ||
            change.Property == IsEffectivelyEnabledProperty ||
            change.Property == UseLayoutRoundingProperty)
        {
            InvalidateGroupChrome();
        }
    }

    /// <summary>
    /// Selects a direct option when directional focus enters it. Overrides must call the base method.
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (e.NavigationMethod == NavigationMethod.Directional &&
            e.Source is AbstractOptionButton button && button.Parent == this)
        {
            e.Handled = UpdateSelectionFromEvent(button, e);
        }
    }

    /// <summary>
    /// Moves focus and selection along the group axis, following the physical order of mirrored rows.
    /// Overrides must call the base method.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && e.Source is AbstractOptionButton button && button.Parent == this)
        {
            var rtl = FlowDirection == FlowDirection.RightToLeft;
            var direction = (Orientation, e.Key) switch
            {
                (Orientation.Horizontal, Key.Left) => rtl ? NavigationDirection.Next : NavigationDirection.Previous,
                (Orientation.Horizontal, Key.Right) => rtl ? NavigationDirection.Previous : NavigationDirection.Next,
                (Orientation.Vertical, Key.Up) => NavigationDirection.Previous,
                (Orientation.Vertical, Key.Down) => NavigationDirection.Next,
                _ => (NavigationDirection?)null
            };
            if (direction is { } value)
            {
                e.Handled = MoveSelection(button, value, wrap: true);
            }
        }
        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<AbstractOptionButton>(item, out recycleKey);
    }

    /// <summary>
    /// Prepares the content and position before calling <see cref="PrepareOptionButton" />.
    /// An explicit item template or display binding receives the original item. Overrides must call the base method.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is not AbstractOptionButton button)
        {
            throw new ArgumentOutOfRangeException(nameof(container), "Expected an option button container.");
        }

        base.PrepareContainerForItemOverride(container, item, index);
        if (item is OptionButtonData data)
        {
            if (ItemTemplate is null && DisplayMemberBinding is null)
            {
                button.SetCurrentValue(AbstractOptionButton.ContentProperty, data.Header);
            }
            button.SetCurrentValue(AbstractOptionButton.IconProperty, data.Icon);
            button.SetCurrentValue(IsEnabledProperty, data.IsEnabled);
        }
        button.GroupOrientation = Orientation;
        button.NotifyGroupPositionChanged(GetGroupPosition(index, ItemCount));
        PrepareOptionButton(button, item, index);
    }

    /// <summary>
    /// Lets a derived group configure an option after content preparation and before selection is resolved.
    /// </summary>
    protected virtual void PrepareOptionButton(AbstractOptionButton optionButton, object? item, int index)
    {
    }

    /// <summary>
    /// Resolves initial selection once, giving a group binding or selection precedence over a checked option.
    /// Overrides must call the base method.
    /// </summary>
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        var button = (AbstractOptionButton)container;
        var preselected = button.IsChecked == true;
        if (button.IsSet(IsSelectedProperty))
        {
            button.SetCurrentValue(IsSelectedProperty, index == SelectedIndex);
        }
        base.ContainerForItemPreparedOverride(container, item, index);

        if ((preselected || index == ItemCount - 1) &&
            Selection is OptionSelectionModel { IsSelectionExplicit: false } &&
            SelectedIndex < 0 && !HasSelectionBinding())
        {
            SetCurrentValue(SelectedIndexProperty, preselected ? index : FirstAvailableIndex());
        }

        button.SetChecked(index == SelectedIndex);
        if (_checkedNotificationPending && index == SelectedIndex)
        {
            RaiseOptionChecked(button, index);
        }
    }

    /// <summary>
    /// Keeps selection and rounded corners aligned with a moved option. Overrides must call the base method.
    /// </summary>
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        if (container is AbstractOptionButton button)
        {
            button.NotifyGroupPositionChanged(GetGroupPosition(newIndex, ItemCount));
        }
    }

    /// <summary>
    /// Clears the data and state supplied to a generated option. Overrides must call the base method.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control container)
    {
        base.ClearContainerForItemOverride(container);
        container.ClearValue(ToggleButton.IsCheckedProperty);
        container.ClearValue(AbstractOptionButton.IconProperty);
        container.ClearValue(IsEnabledProperty);
        container.ClearValue(DataContextProperty);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new OptionGroupAutomationPeer(this);

    #region 实现 FormItem 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Notifies the form item that the value of the group changed. The base method raises the
    /// <see cref="IFormItemAware.ValueChanged" /> event.
    /// </summary>
    /// <param name="value">
    /// The new selected item.
    /// </param>
    protected virtual void NotifyFormValueChanged(object? value)
    {
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Applies a value that the form item assigns to the group. The base method makes it the
    /// <see cref="SelectingItemsControl.SelectedItem" />.
    /// </summary>
    /// <param name="value">
    /// The item to select.
    /// </param>
    protected virtual void NotifySetFormValue(object? value)
    {
        SetCurrentValue(SelectedItemProperty, value);
    }

    /// <summary>
    /// Returns the value of the group for the form item. The base method returns
    /// <see cref="SelectingItemsControl.SelectedItem" />.
    /// </summary>
    /// <returns>
    /// The selected item, or <see langword="null" /> when nothing is selected.
    /// </returns>
    protected virtual object? NotifyGetFormValue()
    {
        return SelectedItem;
    }

    /// <summary>
    /// Clears selection, including when the data contains a Boolean false value.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(SelectedIndexProperty, -1);
    }

    /// <summary>
    /// Passes the validation status that the form item reports. The base method does nothing.
    /// </summary>
    /// <param name="status">
    /// The validation status of the form item.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    #region 内部协作 API

    internal void InvalidateGroupChrome()
    {
        _groupChrome?.InvalidateVisual();
    }

    internal void RenderGroupChrome(DrawingContext context, Control chrome)
    {
        var renderBorderThickness = BorderUtils.BuildRenderScaleAwareThickness(this, BorderThickness);
        var renderSize = Orientation == Orientation.Horizontal
            ? DesiredSize
            : chrome.Bounds.Size;
        _borderRenderHelper.Render(context,
            renderSize,
            renderBorderThickness,
            CornerRadius,
            BackgroundSizing.CenterBorder,
            Background,
            BorderBrush);

        if (chrome.Bounds.Width <= 0 || chrome.Bounds.Height <= 0 || ItemCount <= 0)
        {
            return;
        }

        var selectedIndex = SelectedIndex;
        var selectedStyle = selectedIndex >= 0 && ContainerFromIndex(selectedIndex) is AbstractOptionButton selected
            ? selected.ButtonStyle
            : ButtonStyle;
        for (var i = 0; i < ItemCount; ++i)
        {
            if (ContainerFromIndex(i) is not AbstractOptionButton optionButton ||
                !TryGetChromeLocalBounds(optionButton, chrome, out var optionBounds))
            {
                continue;
            }

            if (i != ItemCount - 1)
            {
                var isAdjacentToSelection = i == selectedIndex || i + 1 == selectedIndex;
                if (selectedStyle != OptionButtonStyle.Solid || !isAdjacentToSelection)
                {
                    DrawSeparator(context, chrome.Bounds.Size, optionBounds, renderBorderThickness);
                }
            }

            if (selectedStyle == OptionButtonStyle.Outline &&
                i == selectedIndex &&
                optionButton.IsEffectivelyEnabled)
            {
                DrawSelectedOptionBorder(
                    context,
                    optionBounds,
                    i,
                    renderBorderThickness,
                    optionButton.OutlineCheckedFill);
            }
        }
    }

    #endregion

    private bool HasSelectionBinding()
    {
        return BindingOperations.GetBindingExpressionBase(this, SelectedIndexProperty) is not null ||
               BindingOperations.GetBindingExpressionBase(this, SelectedItemProperty) is not null ||
               BindingOperations.GetBindingExpressionBase(this, SelectedValueProperty) is not null;
    }

    private int FirstAvailableIndex()
    {
        for (var i = 0; i < ItemCount; i++)
        {
            if (ContainerFromIndex(i) is { IsVisible: true, IsEnabled: true })
            {
                return i;
            }
        }
        return -1;
    }

    private void HandleCheckedChanged(RoutedEventArgs args)
    {
        if (args.Source is not AbstractOptionButton button || button.Parent != this ||
            GetIsSelected(button) == (button.IsChecked == true))
        {
            return;
        }

        var index = IndexFromContainer(button);
        if (index < 0 || index >= ItemCount)
        {
            return;
        }

        if (button.IsChecked == true)
        {
            Selection.Select(index);
        }
        else if (index == SelectedIndex)
        {
            Selection.Clear();
        }
    }

    private void HandleSelectionChanged(SelectionChangedEventArgs args)
    {
        if (args.Source != this)
        {
            return;
        }

        // A value can be committed before the corresponding container exists. The event carries that container.
        _checkedNotificationPending = args.AddedItems.Count > 0 && SelectedIndex >= 0;
        if (_checkedNotificationPending && ContainerFromIndex(SelectedIndex) is AbstractOptionButton button)
        {
            RaiseOptionChecked(button, SelectedIndex);
        }
    }

    private void RaiseOptionChecked(AbstractOptionButton button, int index)
    {
        _checkedNotificationPending = false;
        RaiseEvent(new OptionCheckedEventArgs(OptionCheckedEvent, button, index));
    }

    private static OptionButtonPosition GetGroupPosition(int index, int count)
    {
        if (count <= 1)
        {
            return OptionButtonPosition.Single;
        }

        if (index == 0)
        {
            return OptionButtonPosition.First;
        }

        return index == count - 1
            ? OptionButtonPosition.Last
            : OptionButtonPosition.Middle;
    }

    private static bool TryGetChromeLocalBounds(Control container, Control chrome, out Rect bounds)
    {
        if (container.TranslatePoint(default, chrome) is { } origin)
        {
            bounds = new Rect(origin, container.Bounds.Size);
            return true;
        }

        bounds = default;
        return false;
    }

    private void DrawSeparator(
        DrawingContext context,
        Size chromeSize,
        Rect optionBounds,
        Thickness renderBorderThickness)
    {
        Point startPoint;
        Point endPoint;
        double thickness;
        if (Orientation == Orientation.Horizontal)
        {
            thickness = renderBorderThickness.Left;
            var offset = optionBounds.Right - thickness / 2;
            startPoint = new Point(offset, 0);
            endPoint   = new Point(offset, chromeSize.Height);
        }
        else
        {
            thickness = renderBorderThickness.Top;
            var offset = optionBounds.Bottom - thickness / 2;
            startPoint = new Point(0, offset);
            endPoint   = new Point(chromeSize.Width, offset);
        }

        if (MathUtils.IsZero(thickness))
        {
            return;
        }

        PenUtils.TryModifyOrCreate(ref _separatorPen, BorderBrush, thickness);
        if (_separatorPen is null)
        {
            return;
        }

        using var optionState = context.PushRenderOptions(new RenderOptions
        {
            EdgeMode = EdgeMode.Aliased
        });
        context.DrawLine(_separatorPen, startPoint, endPoint);
    }

    private void DrawSelectedOptionBorder(
        DrawingContext context,
        Rect optionBounds,
        int selectedIndex,
        Thickness renderBorderThickness,
        IBrush? fill)
    {
        var selectedBounds = optionBounds;
        if (selectedIndex > 0)
        {
            selectedBounds = Orientation == Orientation.Horizontal
                ? new Rect(
                    selectedBounds.X - renderBorderThickness.Left,
                    selectedBounds.Y,
                    selectedBounds.Width + renderBorderThickness.Left,
                    selectedBounds.Height)
                : new Rect(
                    selectedBounds.X,
                    selectedBounds.Y - renderBorderThickness.Top,
                    selectedBounds.Width,
                    selectedBounds.Height + renderBorderThickness.Top);
        }

        using var state = context.PushTransform(
            Matrix.CreateTranslation(selectedBounds.X, selectedBounds.Y));
        _borderRenderHelper.Render(context,
            selectedBounds.Size,
            renderBorderThickness,
            AbstractOptionButton.BuildEffectiveCornerRadius(GetGroupPosition(selectedIndex, ItemCount), Orientation, CornerRadius),
            BackgroundSizing.InnerBorderEdge,
            fill,
            SelectedOptionBorderColor);
    }

    private sealed class OptionGroupAutomationPeer(AbstractOptionButtonGroup owner) : SelectingItemsControlAutomationPeer(owner)
    {
    }

    // The default model processes a move as removal and insertion. A moved selection must follow
    // its position, including when several items have the same value.
    private sealed class OptionSelectionModel : SelectionModel<object?>, ISelectionModel
    {
        // An explicit -1 or null is a choice even when it does not change the default value.
        // Observable bindings also write through ISelectionModel without a binding expression.
        public bool IsSelectionExplicit { get; private set; }

        int ISelectionModel.SelectedIndex
        {
            get => SelectedIndex;
            set
            {
                IsSelectionExplicit = true;
                SelectedIndex = value;
            }
        }

        object? ISelectionModel.SelectedItem
        {
            get => SelectedItem;
            set
            {
                IsSelectionExplicit = true;
                if (value is null)
                {
                    SelectedIndex = -1;
                }
                else
                {
                    SelectedItem = value;
                }
            }
        }

        protected override void OnSourceCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Move &&
                e.OldStartingIndex >= 0 && e.NewStartingIndex >= 0 && e.OldItems is { } items &&
                SelectedIndex >= e.OldStartingIndex && SelectedIndex < e.OldStartingIndex + items.Count)
            {
                SelectedIndex = e.NewStartingIndex + (SelectedIndex - e.OldStartingIndex);
                return;
            }
            base.OnSourceCollectionChanged(e);
        }
    }
}
