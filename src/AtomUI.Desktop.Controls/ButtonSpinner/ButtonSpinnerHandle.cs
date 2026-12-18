using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class ButtonSpinnerHandle : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ButtonSpinnerHandle>();

    public static readonly StyledProperty<ButtonSpinnerLocation> ButtonSpinnerLocationProperty =
        ButtonSpinner.ButtonSpinnerLocationProperty.AddOwner<ButtonSpinnerHandle>();

    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<ButtonSpinnerHandle>();

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    public ButtonSpinnerLocation ButtonSpinnerLocation
    {
        get => GetValue(ButtonSpinnerLocationProperty);
        set => SetValue(ButtonSpinnerLocationProperty, value);
    }

    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<ButtonSpinnerHandle, Thickness> SpinnerBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<ButtonSpinnerHandle, Thickness>(nameof(SpinnerBorderThickness),
            o => o.SpinnerBorderThickness,
            (o, v) => o.SpinnerBorderThickness = v);

    internal static readonly StyledProperty<double> AutoHandleWidthProperty =
        ButtonSpinner.AutoHandleWidthProperty.AddOwner<ButtonSpinnerHandle>();

    internal static readonly DirectProperty<ButtonSpinnerHandle, Thickness> HandleContentMarginProperty =
        AvaloniaProperty.RegisterDirect<ButtonSpinnerHandle, Thickness>(nameof(HandleContentMargin),
            o => o.HandleContentMargin);

    private Thickness _spinnerBorderThickness;

    internal Thickness SpinnerBorderThickness
    {
        get => _spinnerBorderThickness;
        set => SetAndRaise(SpinnerBorderThicknessProperty, ref _spinnerBorderThickness, value);
    }

    internal double AutoHandleWidth
    {
        get => GetValue(AutoHandleWidthProperty);
        set => SetValue(AutoHandleWidthProperty, value);
    }

    private Thickness _handleContentMargin;

    /// <summary>
    /// The inset of the two half-height buttons: the frame's border width on the outer edges, so their hover/pressed
    /// fill stays inside the input frame's outline (PrimeNG insets its stacked button group by 1px the same way).
    /// </summary>
    internal Thickness HandleContentMargin
    {
        get => _handleContentMargin;
        private set => SetAndRaise(HandleContentMarginProperty, ref _handleContentMargin, value);
    }

    #endregion

    #region 内部协作 API

    internal IconButton? IncreaseButton { get; private set; }
    internal IconButton? DecreaseButton { get; private set; }

    #endregion

    private readonly BorderRenderHelper _borderRenderHelper = new();
    private IPen? _handlePen;

    static ButtonSpinnerHandle()
    {
        AffectsMeasure<ButtonSpinnerHandle>(AutoHandleWidthProperty);
        AffectsRender<ButtonSpinnerHandle>(
            ButtonSpinnerLocationProperty,
            CornerRadiusProperty,
            BackgroundProperty,
            BorderBrushProperty,
            SpinnerBorderThicknessProperty,
            UseLayoutRoundingProperty);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        IncreaseButton = e.NameScope.Find<IconButton>("PART_IncreaseButton");
        DecreaseButton = e.NameScope.Find<IconButton>("PART_DecreaseButton");
        ConfigureHandleContentMargin();
        ConfigureHandleButtonRadii();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ButtonSpinnerLocationProperty || change.Property == SpinnerBorderThicknessProperty)
        {
            ConfigureHandleContentMargin();
        }
        if (change.Property == CornerRadiusProperty || change.Property == ButtonSpinnerLocationProperty ||
            change.Property == SpinnerBorderThicknessProperty || change.Property == BoundsProperty)
        {
            ConfigureHandleButtonRadii();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        return double.IsNaN(Width) ? size.WithWidth(Math.Max(size.Width, AutoHandleWidth)) : size;
    }

    public override void Render(DrawingContext context)
    {
        var spinnerBorderThickness = BorderUtils.BuildRenderScaleAwareThickness(this, SpinnerBorderThickness);
        var lineWidth = spinnerBorderThickness.Left;
        CornerRadius cornerRadius;
        if (ButtonSpinnerLocation == ButtonSpinnerLocation.Left)
        {
            cornerRadius = new CornerRadius(CornerRadius.TopLeft,
                0,
                0,
                CornerRadius.BottomLeft);
        }
        else
        {
            cornerRadius = new CornerRadius(0,
                CornerRadius.TopRight,
                CornerRadius.BottomRight,
                0);
        }

        {
            using var optionState = context.PushTransform(Matrix.CreateTranslation(lineWidth, lineWidth));
            _borderRenderHelper.Render(context, Bounds.Size.Deflate(new Thickness(lineWidth)),
                new Thickness(0),
                cornerRadius, BackgroundSizing.OuterBorderEdge,
                Background, null);
        }

        var handleOffsetY = Bounds.Height / 2;
        using var renderOptions = context.PushRenderOptions(new RenderOptions
        {
            EdgeMode = EdgeMode.Antialias
        });
        PenUtils.TryModifyOrCreate(ref _handlePen, BorderBrush, lineWidth);
        if (_handlePen is not null)
        {
            context.DrawLine(_handlePen,
                new Point(lineWidth, handleOffsetY),
                new Point(Bounds.Width - lineWidth, handleOffsetY));
        }
    }

    // The outer edges inset by the frame's border width; the inner edge (the side facing the text) stays flush so the
    // buttons keep meeting the divider.
    private void ConfigureHandleContentMargin()
    {
        var border = SpinnerBorderThickness;
        HandleContentMargin = ButtonSpinnerLocation == ButtonSpinnerLocation.Left
            ? new Thickness(border.Left, border.Top, 0, border.Bottom)
            : new Thickness(0, border.Top, border.Right, border.Bottom);
    }

    // The pressed/hover background of each half-height button draws with the IconButton's own CornerRadius, which
    // falls back to the (theme-wide, e.g. 26) global BorderRadius. Oversized for a half-height cell, Avalonia draws
    // it asymmetrically and rounds the middle divider edge; split the handle radius per side and clamp it to the
    // half cell (CSS border-radius semantics) so the outer corners follow the frame and the divider edge stays flat.
    private void ConfigureHandleButtonRadii()
    {
        if (IncreaseButton is null || DecreaseButton is null)
        {
            return;
        }
        var isRight = ButtonSpinnerLocation != ButtonSpinnerLocation.Left;
        var cells = Bounds.Size.Deflate(HandleContentMargin);
        // The two cells share the space left by the single DIP gap in PART_ButtonsLayout.
        var cellHeight = Math.Max(0, (cells.Height - 1) / 2);
        var cellWidth = cells.Width;
        CornerRadius increase;
        CornerRadius decrease;
        if (isRight)
        {
            increase = new CornerRadius(0, CornerRadius.TopRight, 0, 0);
            decrease = new CornerRadius(0, 0, CornerRadius.BottomRight, 0);
        }
        else
        {
            increase = new CornerRadius(CornerRadius.TopLeft, 0, 0, 0);
            decrease = new CornerRadius(0, 0, 0, CornerRadius.BottomLeft);
        }
        // Template parts keep their LocalValue free; the split radius is a runtime composition (ATOMUIGEN047).
        IncreaseButton.SetCurrentValue(CornerRadiusProperty,
            CornerRadiusUtils.ClampToSize(increase, cellWidth, cellHeight));
        DecreaseButton.SetCurrentValue(CornerRadiusProperty,
            CornerRadiusUtils.ClampToSize(decrease, cellWidth, cellHeight));
    }
}
