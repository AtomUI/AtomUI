using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls.Primitives.Themes;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal enum AddOnStatusPalette
{
    Default,
    Warning,
    Error,
    Disabled
}

internal class AddOnDecoratedBox : InputControlFrame
{
    #region 公共属性定义

    public static readonly StyledProperty<object?> LeftAddOnProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, object?>(nameof(LeftAddOn));

    public static readonly StyledProperty<IDataTemplate?> LeftAddOnTemplateProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, IDataTemplate?>(nameof(LeftAddOnTemplate));

    public static readonly StyledProperty<object?> RightAddOnProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, object?>(nameof(RightAddOn));

    public static readonly StyledProperty<IDataTemplate?> RightAddOnTemplateProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, IDataTemplate?>(nameof(RightAddOnTemplate));

    public static readonly StyledProperty<object?> ContentLeftAddOnProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, object?>(nameof(ContentLeftAddOn));

    public static readonly StyledProperty<IDataTemplate?> ContentLeftAddOnTemplateProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, IDataTemplate?>(nameof(ContentLeftAddOnTemplate));

    public static readonly StyledProperty<object?> ContentRightAddOnProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, object?>(nameof(ContentRightAddOn));

    public static readonly StyledProperty<IDataTemplate?> ContentRightAddOnTemplateProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, IDataTemplate?>(nameof(ContentRightAddOnTemplate));

    [DependsOn(nameof(LeftAddOnTemplate))]
    public object? LeftAddOn
    {
        get => GetValue(LeftAddOnProperty);
        set => SetValue(LeftAddOnProperty, value);
    }

    public IDataTemplate? LeftAddOnTemplate
    {
        get => GetValue(LeftAddOnTemplateProperty);
        set => SetValue(LeftAddOnTemplateProperty, value);
    }

    [DependsOn(nameof(RightAddOnTemplate))]
    public object? RightAddOn
    {
        get => GetValue(RightAddOnProperty);
        set => SetValue(RightAddOnProperty, value);
    }

    public IDataTemplate? RightAddOnTemplate
    {
        get => GetValue(RightAddOnTemplateProperty);
        set => SetValue(RightAddOnTemplateProperty, value);
    }

    [DependsOn(nameof(ContentLeftAddOnTemplate))]
    public object? ContentLeftAddOn
    {
        get => GetValue(ContentLeftAddOnProperty);
        set => SetValue(ContentLeftAddOnProperty, value);
    }

    public IDataTemplate? ContentLeftAddOnTemplate
    {
        get => GetValue(ContentLeftAddOnTemplateProperty);
        set => SetValue(ContentLeftAddOnTemplateProperty, value);
    }

    [DependsOn(nameof(ContentRightAddOnTemplate))]
    public object? ContentRightAddOn
    {
        get => GetValue(ContentRightAddOnProperty);
        set => SetValue(ContentRightAddOnProperty, value);
    }

    public IDataTemplate? ContentRightAddOnTemplate
    {
        get => GetValue(ContentRightAddOnTemplateProperty);
        set => SetValue(ContentRightAddOnTemplateProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<AddOnStatusPalette> StatusPaletteProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, AddOnStatusPalette>(nameof(StatusPalette));

    internal static readonly DirectProperty<AddOnDecoratedBox, Thickness> InnerBoxBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, Thickness>(nameof(InnerBoxBorderThickness),
            o => o.InnerBoxBorderThickness);

    internal static readonly DirectProperty<AddOnDecoratedBox, CornerRadius> InnerBoxCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, CornerRadius>(nameof(InnerBoxCornerRadius),
            o => o.InnerBoxCornerRadius);

    internal static readonly DirectProperty<AddOnDecoratedBox, CornerRadius> LeftAddOnCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, CornerRadius>(nameof(LeftAddOnCornerRadius),
            o => o.LeftAddOnCornerRadius);

    internal static readonly DirectProperty<AddOnDecoratedBox, CornerRadius> RightAddOnCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, CornerRadius>(nameof(RightAddOnCornerRadius),
            o => o.RightAddOnCornerRadius);

    internal static readonly DirectProperty<AddOnDecoratedBox, Thickness> LeftAddOnBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, Thickness>(nameof(LeftAddOnBorderThickness),
            o => o.LeftAddOnBorderThickness);

    internal static readonly DirectProperty<AddOnDecoratedBox, Thickness> RightAddOnBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, Thickness>(nameof(RightAddOnBorderThickness),
            o => o.RightAddOnBorderThickness);

    internal static readonly StyledProperty<double> CustomControlHeightProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, double>(nameof(CustomControlHeight), double.NaN);

    internal static readonly StyledProperty<Thickness> ContentFramePaddingProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, Thickness>(nameof(ContentFramePadding));

    internal static readonly StyledProperty<Thickness> CompactContentFramePaddingProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, Thickness>(nameof(CompactContentFramePadding));

    internal static readonly StyledProperty<double> ContentMinHeightProperty =
        AvaloniaProperty.Register<AddOnDecoratedBox, double>(nameof(ContentMinHeight), double.NaN);

    internal static readonly DirectProperty<AddOnDecoratedBox, Thickness> EffectiveContentFramePaddingProperty =
        AvaloniaProperty.RegisterDirect<AddOnDecoratedBox, Thickness>(
            nameof(EffectiveContentFramePadding),
            o => o.EffectiveContentFramePadding);

    internal AddOnStatusPalette StatusPalette
    {
        get => GetValue(StatusPaletteProperty);
        set => SetValue(StatusPaletteProperty, value);
    }

    private Thickness _innerBoxBorderThickness;

    internal Thickness InnerBoxBorderThickness
    {
        get => _innerBoxBorderThickness;
        private set => SetAndRaise(InnerBoxBorderThicknessProperty, ref _innerBoxBorderThickness, value);
    }

    private CornerRadius _innerBoxCornerRadius;

    internal CornerRadius InnerBoxCornerRadius
    {
        get => _innerBoxCornerRadius;
        private set => SetAndRaise(InnerBoxCornerRadiusProperty, ref _innerBoxCornerRadius, value);
    }

    private CornerRadius _leftAddOnCornerRadius;

    internal CornerRadius LeftAddOnCornerRadius
    {
        get => _leftAddOnCornerRadius;
        private set => SetAndRaise(LeftAddOnCornerRadiusProperty, ref _leftAddOnCornerRadius, value);
    }

    private CornerRadius _rightAddOnCornerRadius;

    internal CornerRadius RightAddOnCornerRadius
    {
        get => _rightAddOnCornerRadius;
        private set => SetAndRaise(RightAddOnCornerRadiusProperty, ref _rightAddOnCornerRadius, value);
    }

    private Thickness _leftAddOnBorderThickness;

    internal Thickness LeftAddOnBorderThickness
    {
        get => _leftAddOnBorderThickness;
        private set => SetAndRaise(LeftAddOnBorderThicknessProperty, ref _leftAddOnBorderThickness, value);
    }

    private Thickness _rightAddOnBorderThickness;

    internal Thickness RightAddOnBorderThickness
    {
        get => _rightAddOnBorderThickness;
        private set => SetAndRaise(RightAddOnBorderThicknessProperty, ref _rightAddOnBorderThickness, value);
    }

    internal double CustomControlHeight
    {
        get => GetValue(CustomControlHeightProperty);
        set => SetValue(CustomControlHeightProperty, value);
    }

    internal Thickness ContentFramePadding
    {
        get => GetValue(ContentFramePaddingProperty);
        set => SetValue(ContentFramePaddingProperty, value);
    }

    internal Thickness CompactContentFramePadding
    {
        get => GetValue(CompactContentFramePaddingProperty);
        set => SetValue(CompactContentFramePaddingProperty, value);
    }

    internal double ContentMinHeight
    {
        get => GetValue(ContentMinHeightProperty);
        set => SetValue(ContentMinHeightProperty, value);
    }

    private Thickness _effectiveContentFramePadding;

    internal Thickness EffectiveContentFramePadding
    {
        get => _effectiveContentFramePadding;
        private set => SetAndRaise(EffectiveContentFramePaddingProperty, ref _effectiveContentFramePadding, value);
    }

    #endregion

    #region 内部协作 API

    public const string AddOnDecoratedBoxPart = "PART_AddOnDecoratedBox";

    internal AddOnDecoratedBoxContentFrame? ContentFrame { get; private set; }
    internal IBrush? AddOnStatusForeground { get; private set; }
    internal IBrush? AddOnStatusIconBrush { get; private set; }

    internal void OnAddOnVisibilityChanged(AddOnContentPresenter presenter)
    {
        if (presenter == _leftAddOn || presenter == _rightAddOn)
        {
            UpdateCornerRadii();
        }
    }

    #endregion

    private AddOnContentPresenter? _leftAddOn;
    private AddOnContentPresenter? _rightAddOn;
    private AddOnContentPresenter? _contentLeftAddOn;
    private AddOnContentPresenter? _contentRightAddOn;
    private Control? _rightAddOnPart;
    private OwnerTokenSet? _statusTokens;

    static AddOnDecoratedBox()
    {
        AffectsMeasure<AddOnDecoratedBox>(LeftAddOnProperty,
            LeftAddOnTemplateProperty,
            RightAddOnProperty,
            RightAddOnTemplateProperty,
            ContentLeftAddOnProperty,
            ContentLeftAddOnTemplateProperty,
            ContentRightAddOnProperty,
            ContentRightAddOnTemplateProperty,
            EffectiveContentFramePaddingProperty);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        var scope = e.NameScope;
        _leftAddOn = scope.Find<AddOnContentPresenter>(AddOnDecoratedBoxThemeConstants.LeftAddOnPresenterPart);
        _rightAddOn = scope.Find<AddOnContentPresenter>(AddOnDecoratedBoxThemeConstants.RightAddOnPresenterPart);
        _contentLeftAddOn = scope.Find<AddOnContentPresenter>(AddOnDecoratedBoxThemeConstants.ContentLeftAddOnPart);
        _contentRightAddOn = scope.Find<AddOnContentPresenter>(AddOnDecoratedBoxThemeConstants.ContentRightAddOnPart);
        // SearchEdit uses a button in place of the right presenter.
        _rightAddOnPart = _rightAddOn ?? scope.Find<Control>(AddOnDecoratedBoxThemeConstants.RightAddOnPart);
        ContentFrame = scope.Find<AddOnDecoratedBoxContentFrame>(AddOnDecoratedBoxThemeConstants.ContentFramePart);

        UpdateBorderThickness();
        UpdateCornerRadii();
        ApplyStatusColors();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        var property = change.Property;
        if (property == StyleVariantProperty || property == BorderThicknessProperty || property == FlowDirectionProperty)
        {
            UpdateBorderThickness();
        }

        if (property == CornerRadiusProperty || property == StyleVariantProperty || property == FlowDirectionProperty ||
            property == IsUsedInCompactSpaceProperty || property == CompactSpaceItemPositionProperty ||
            property == CompactSpaceOrientationProperty)
        {
            UpdateCornerRadii();
        }

        if (property == SizeTypeProperty || property == CustomControlHeightProperty ||
            property == ContentFramePaddingProperty || property == CompactContentFramePaddingProperty ||
            property == ContentMinHeightProperty || property == InnerBoxBorderThicknessProperty)
        {
            ConfigureEffectiveContentFramePadding();
        }

        if (property == StatusPaletteProperty && this.IsAttachedToVisualTree())
        {
            UpdateStatusPaletteTokenSubscription();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateStatusPaletteTokenSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseStatusTokens();
        base.OnDetachedFromVisualTree(e);
    }

    private void ReleaseStatusTokens()
    {
        _statusTokens?.Dispose();
        _statusTokens = null;
        AddOnStatusForeground = null;
        AddOnStatusIconBrush = null;
    }

    private void UpdateStatusPaletteTokenSubscription()
    {
        ReleaseStatusTokens();
        (SharedTokenKind? Foreground, SharedTokenKind? Icon) keys = StatusPalette switch
        {
            AddOnStatusPalette.Error => (SharedTokenKind.ColorErrorText, SharedTokenKind.ColorError),
            AddOnStatusPalette.Warning => (SharedTokenKind.ColorWarningText, SharedTokenKind.ColorWarning),
            AddOnStatusPalette.Disabled => (SharedTokenKind.ColorTextDisabled, null),
            _ => default
        };
        if (keys.Foreground is { } foreground)
        {
            _statusTokens = new OwnerTokenSet(this, keys.Icon.HasValue ? 2 : 1, RefreshStatusColors);
            _statusTokens.SetKind(0, foreground);
            if (keys.Icon is { } icon)
            {
                _statusTokens.SetKind(1, icon);
            }
        }
        RefreshStatusColors();
    }

    private void RefreshStatusColors()
    {
        var foreground = _statusTokens?.GetValue(0);
        var icon = StatusPalette == AddOnStatusPalette.Disabled ? foreground : _statusTokens?.GetValue(1);
        if (!ReferenceEquals(foreground, BindingOperations.DoNothing))
        {
            AddOnStatusForeground = foreground as IBrush;
        }
        if (!ReferenceEquals(icon, BindingOperations.DoNothing))
        {
            AddOnStatusIconBrush = icon as IBrush;
        }
        ApplyStatusColors();
    }

    private void ConfigureEffectiveContentFramePadding()
    {
        var effectivePadding = ContentFramePadding;
        if (CustomizableSizeLayoutHelper.ShouldUseCompactVerticalPadding(
                SizeType,
                CustomControlHeight,
                ContentFramePadding,
                InnerBoxBorderThickness,
                ContentMinHeight))
        {
            effectivePadding = new Thickness(
                ContentFramePadding.Left,
                CompactContentFramePadding.Top,
                ContentFramePadding.Right,
                CompactContentFramePadding.Bottom);
        }

        if (EffectiveContentFramePadding != effectivePadding)
        {
            EffectiveContentFramePadding = effectivePadding;
        }
    }

    private void ApplyStatusColors()
    {
        _contentLeftAddOn?.ApplyStatus(this);
        _contentRightAddOn?.ApplyStatus(this);
        _leftAddOn?.ApplyStatus(this);
        _rightAddOn?.ApplyStatus(this);
    }

    private void UpdateBorderThickness()
    {
        var border = BorderThickness;
        InnerBoxBorderThickness = StyleVariant switch
        {
            InputControlStyleVariant.Borderless => default,
            InputControlStyleVariant.Underlined => new Thickness(0, 0, 0, border.Bottom),
            _ => border
        };

        // The center owns both seams. Outer slots name physical edges, even in a mirrored layout.
        var outer = StyleVariant is InputControlStyleVariant.Outlined or InputControlStyleVariant.Filled
            ? border
            : default;
        var left = new Thickness(outer.Left, outer.Top, 0, outer.Bottom);
        var right = new Thickness(0, outer.Top, outer.Right, outer.Bottom);
        var rtl = FlowDirection == FlowDirection.RightToLeft;
        LeftAddOnBorderThickness = rtl ? right : left;
        RightAddOnBorderThickness = rtl ? left : right;
    }

    private void UpdateCornerRadii()
    {
        var corners = CompactSpace.CalculateEffectiveCornerRadius(
            CornerRadius, IsUsedInCompactSpace, CompactSpaceItemPosition, CompactSpaceOrientation);
        var left = new CornerRadius(corners.TopLeft, 0, 0, corners.BottomLeft);
        var right = new CornerRadius(0, corners.TopRight, corners.BottomRight, 0);
        var rtl = FlowDirection == FlowDirection.RightToLeft;
        LeftAddOnCornerRadius = rtl ? right : left;
        RightAddOnCornerRadius = rtl ? left : right;

        var cutLeft = (rtl ? _rightAddOnPart : _leftAddOn)?.IsVisible == true;
        var cutRight = (rtl ? _leftAddOn : _rightAddOnPart)?.IsVisible == true;
        InnerBoxCornerRadius = StyleVariant == InputControlStyleVariant.Underlined
            ? default
            : new CornerRadius(cutLeft ? 0 : corners.TopLeft, cutRight ? 0 : corners.TopRight,
                cutRight ? 0 : corners.BottomRight, cutLeft ? 0 : corners.BottomLeft);
    }
}

internal sealed class AddOnDecoratedBoxContentFrame : PixelAlignedBorder
{
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (TemplatedParent is InputControlFrame frame)
        {
            frame.SetInnerBoxHover(true);
        }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (TemplatedParent is InputControlFrame frame)
        {
            frame.SetInnerBoxHover(false);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (TemplatedParent is InputControlFrame frame)
        {
            frame.SetInnerBoxHover(true);
            frame.SetInnerBoxPressed(true);
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (TemplatedParent is InputControlFrame frame)
        {
            frame.SetInnerBoxPressed(false);
            frame.SetInnerBoxHover(true);
        }
    }
}

internal sealed class AddOnContentPresenter : ContentPresenter
{
    private Control? _observedChild;
    private CompositeDisposable? _statusValues;

    public AddOnContentPresenter()
    {
        SetCurrentValue(IsVisibleProperty, false);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (Child is null && (Content is not null || ContentTemplate is not null))
        {
            UpdateChild();
        }
        ObserveChild(Child);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveChild(null);
        _statusValues?.Dispose();
        _statusValues = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ChildProperty && this.IsAttachedToVisualTree())
        {
            ObserveChild(Child);
            // The inner presenter can replace its child without replacing the surrounding accessory panel.
            var slot = TemplatedParent is AddOnDecoratedBox ? this : this.FindAncestorOfType<AddOnContentPresenter>();
            if (slot?.TemplatedParent is AddOnDecoratedBox owner && owner.AddOnStatusForeground is not null)
            {
                slot.ApplyStatus(owner);
            }
        }
        else if (change.Property == IsVisibleProperty && TemplatedParent is AddOnDecoratedBox box)
        {
            box.OnAddOnVisibilityChanged(this);
        }
    }

    internal void ApplyStatus(AddOnDecoratedBox owner)
    {
        _statusValues?.Dispose();
        _statusValues = null;

        var foreground = owner.AddOnStatusForeground;
        var iconBrush = owner.AddOnStatusIconBrush;
        if (foreground is null && iconBrush is null)
        {
            return;
        }

        // Template priority leaves local values and semantic styles intact. Runtime content may belong to
        // the outer input's logical tree, beyond the reach of a selector in the decorated box theme.
        if (foreground is not null)
        {
            AddStatusValue(SetValue(ForegroundProperty, foreground, BindingPriority.Template));
        }
        if (iconBrush is not null && Child is { } child)
        {
            ApplyIconBrush(child, iconBrush);
        }
    }

    private void ApplyIconBrush(Visual target, IBrush brush)
    {
        if (target is Icon icon && !icon.Classes.Contains("skip-status"))
        {
            AddStatusValue(icon.SetValue(Icon.FillBrushProperty, brush, BindingPriority.Template));
            AddStatusValue(icon.SetValue(Icon.StrokeBrushProperty, brush, BindingPriority.Template));
            AddStatusValue(icon.SetValue(Icon.ForegroundProperty, brush, BindingPriority.Template));
        }

        // Child changes before the new visual joins the tree. Read the current child directly at this boundary.
        if (target is AddOnContentPresenter presenter)
        {
            if (presenter.Child is { } child)
            {
                ApplyIconBrush(child, brush);
            }
            return;
        }

        foreach (var descendant in target.GetVisualChildren())
        {
            ApplyIconBrush(descendant, brush);
        }
    }

    private void AddStatusValue(IDisposable? value)
    {
        if (value is not null)
        {
            (_statusValues ??= new CompositeDisposable()).Add(value);
        }
    }

    private void ObserveChild(Control? child)
    {
        if (ReferenceEquals(_observedChild, child))
        {
            return;
        }

        if (_observedChild is not null)
        {
            _observedChild.PropertyChanged -= HandleChildPropertyChanged;
        }
        _observedChild = child;
        if (child is not null)
        {
            child.PropertyChanged += HandleChildPropertyChanged;
        }
        UpdateVisibility();
    }

    private void HandleChildPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == IsVisibleProperty)
        {
            UpdateVisibility();
        }
    }

    private void UpdateVisibility()
    {
        var visible = _observedChild?.IsVisible == true;
        if (IsVisible != visible)
        {
            SetCurrentValue(IsVisibleProperty, visible);
        }
    }
}
