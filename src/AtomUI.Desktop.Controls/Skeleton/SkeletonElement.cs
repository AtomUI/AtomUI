using AtomUI.Controls;
using AtomUI.Data;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Base class of the block placeholders that stand in for a single control such as a button or an input. The
/// block is as tall as the control height of <see cref="SizeType" />.
/// </summary>
public abstract class SkeletonElement : AbstractSkeleton, ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<SkeletonElement>();

    /// <summary>
    /// Identifies the <see cref="IsBlock" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBlockProperty =
        AvaloniaProperty.Register<SkeletonElement, bool>(nameof(IsBlock));

    /// <summary>
    /// Size step of the placeholder: the theme sets its height to the control height of the step
    /// (<c>ControlHeightLG</c>, <c>ControlHeight</c> or <c>ControlHeightSM</c>). The default is <c>Middle</c>.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Stretches the placeholder to its parent's available width unless an explicit width is set.
    /// A circular button keeps its diameter. The default is false, which uses the natural width.
    /// </summary>
    public bool IsBlock
    {
        get => GetValue(IsBlockProperty);
        set => SetValue(IsBlockProperty, value);
    }

    #endregion

    private IDisposable? _widthValue;

    /// <summary>
    /// Width requested by a block in an unconstrained horizontal layout. A derived element
    /// can use the same intrinsic width when it switches back to inline mode.
    /// </summary>
    private protected virtual double NaturalWidth => double.NaN;

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var measured = base.MeasureOverride(availableSize);
        // A horizontal stack has no finite width to stretch into. Keep the intrinsic size
        // without imposing a minimum that would overflow a narrow grid.
        if (IsBlock && double.IsNaN(Width) && double.IsFinite(NaturalWidth))
        {
            return measured.WithWidth(Math.Max(measured.Width, Math.Min(NaturalWidth, availableSize.Width)));
        }
        return measured;
    }

    // The natural width is a multiple of the effective height. AXAML has no arithmetic in
    // TemplateBinding. Release the derived width when the parent supplies the block width.
    private protected void SetNaturalWidth(double width)
    {
        if (double.IsNaN(width))
        {
            HeldValueExtensions.ReleaseHeldValue(ref _widthValue);
        }
        else
        {
            this.SetHeldValue(WidthProperty, width, ref _widthValue);
        }
    }
}
