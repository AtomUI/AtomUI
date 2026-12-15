using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal sealed class ButtonSpinnerDecoratedBox : AddOnDecoratedBox
{
    #region 公共属性定义

    public static readonly StyledProperty<ButtonSpinnerHandle?> SpinnerContentProperty =
        AvaloniaProperty.Register<ButtonSpinnerDecoratedBox, ButtonSpinnerHandle?>(nameof(SpinnerContent));

    public static readonly StyledProperty<bool> IsButtonSpinnerVisibleProperty =
        ButtonSpinner.IsButtonSpinnerVisibleProperty.AddOwner<ButtonSpinnerDecoratedBox>();

    public static readonly StyledProperty<bool> IsButtonSpinnerFloatableProperty =
        ButtonSpinner.IsButtonSpinnerFloatableProperty.AddOwner<ButtonSpinnerDecoratedBox>();

    public static readonly StyledProperty<ButtonSpinnerLocation> ButtonSpinnerLocationProperty =
        ButtonSpinner.ButtonSpinnerLocationProperty.AddOwner<ButtonSpinnerDecoratedBox>();

    public ButtonSpinnerHandle? SpinnerContent
    {
        get => GetValue(SpinnerContentProperty);
        set => SetValue(SpinnerContentProperty, value);
    }

    public bool IsButtonSpinnerVisible
    {
        get => GetValue(IsButtonSpinnerVisibleProperty);
        set => SetValue(IsButtonSpinnerVisibleProperty, value);
    }

    public bool IsButtonSpinnerFloatable
    {
        get => GetValue(IsButtonSpinnerFloatableProperty);
        set => SetValue(IsButtonSpinnerFloatableProperty, value);
    }

    public ButtonSpinnerLocation ButtonSpinnerLocation
    {
        get => GetValue(ButtonSpinnerLocationProperty);
        set => SetValue(ButtonSpinnerLocationProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> HandleOpacityProperty =
        AvaloniaProperty.Register<ButtonSpinnerDecoratedBox, double>(nameof(HandleOpacity));

    internal static readonly StyledProperty<double> HandleOffsetProperty =
        AvaloniaProperty.Register<ButtonSpinnerDecoratedBox, double>(nameof(HandleOffset));

    internal static readonly StyledProperty<double> ContentLeftShiftProperty =
        AvaloniaProperty.Register<ButtonSpinnerDecoratedBox, double>(nameof(ContentLeftShift));

    internal static readonly StyledProperty<double> ContentRightShiftProperty =
        AvaloniaProperty.Register<ButtonSpinnerDecoratedBox, double>(nameof(ContentRightShift));

    internal static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<ButtonSpinnerDecoratedBox, Thickness>(nameof(ContentPadding));

    internal static readonly StyledProperty<double> SpinnerHandleWidthProperty =
        ButtonSpinner.SpinnerHandleWidthProperty.AddOwner<ButtonSpinnerDecoratedBox>();

    internal static readonly DirectProperty<ButtonSpinnerDecoratedBox, Thickness> EffectiveContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<ButtonSpinnerDecoratedBox, Thickness>(nameof(EffectiveContentPadding),
            o => o.EffectiveContentPadding,
            (o, v) => o.EffectiveContentPadding = v);

    internal double HandleOpacity
    {
        get => GetValue(HandleOpacityProperty);
        set => SetValue(HandleOpacityProperty, value);
    }

    internal double HandleOffset
    {
        get => GetValue(HandleOffsetProperty);
        set => SetValue(HandleOffsetProperty, value);
    }

    internal double ContentLeftShift
    {
        get => GetValue(ContentLeftShiftProperty);
        set => SetValue(ContentLeftShiftProperty, value);
    }

    internal double ContentRightShift
    {
        get => GetValue(ContentRightShiftProperty);
        set => SetValue(ContentRightShiftProperty, value);
    }

    internal Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    internal double SpinnerHandleWidth
    {
        get => GetValue(SpinnerHandleWidthProperty);
        set => SetValue(SpinnerHandleWidthProperty, value);
    }

    private Thickness _effectiveContentPadding;

    internal Thickness EffectiveContentPadding
    {
        get => _effectiveContentPadding;
        set => SetAndRaise(EffectiveContentPaddingProperty, ref _effectiveContentPadding, value);
    }

    #endregion

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateHandleLayout();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == IsButtonSpinnerVisibleProperty || property == IsButtonSpinnerFloatableProperty ||
            property == SpinnerHandleWidthProperty || property == ButtonSpinnerLocationProperty ||
            property == ContentPaddingProperty)
        {
            UpdateHandleLayout();
        }
        else if (IsButtonSpinnerVisible && IsButtonSpinnerFloatable &&
                 (property == IsPointerOverProperty || property == IsEffectivelyEnabledProperty))
        {
            UpdateHandlePosition();
        }
    }

    private void UpdateHandleLayout()
    {
        var padding = ContentPadding;
        if (IsButtonSpinnerVisible && !IsButtonSpinnerFloatable)
        {
            padding += ButtonSpinnerLocation == ButtonSpinnerLocation.Left
                ? new Thickness(SpinnerHandleWidth, 0, 0, 0)
                : new Thickness(0, 0, SpinnerHandleWidth, 0);
        }
        EffectiveContentPadding = padding;
        UpdateHandlePosition();
    }

    private void UpdateHandlePosition()
    {
        var left = ButtonSpinnerLocation == ButtonSpinnerLocation.Left;
        var floating = IsButtonSpinnerFloatable && IsEffectivelyEnabled;
        var visible = IsButtonSpinnerVisible && (!floating || IsPointerOver);
        var width = SpinnerHandleWidth;

        HandleOpacity = visible ? 1 : 0;
        HandleOffset = visible ? 0 : (left ? -width : width);

        // Keep half the padding between a floating handle and the nearest content slot.
        // NumericUpDown arranges its editor against the same animated offsets.
        var shift = visible && floating
            ? Math.Max(0, width - (left ? ContentPadding.Left : ContentPadding.Right) / 2)
            : 0;
        ContentLeftShift = left ? shift : 0;
        ContentRightShift = left ? 0 : -shift;
    }
}
