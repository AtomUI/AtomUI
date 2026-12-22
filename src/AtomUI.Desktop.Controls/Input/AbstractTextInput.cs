using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

using SharedTextInput = AtomUI.Controls.AbstractTextInput;
using AvaloniaButton = Avalonia.Controls.Button;

/// <summary>
/// Shared text-input logic for AtomUI desktop text controls.
/// </summary>
public abstract class AbstractTextInput : SharedTextInput,
                                           ICustomizableSizeTypeAware,
                                           ICompactSpaceAware,
                                           IInputControlStyleVariantAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractTextInput>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<AbstractTextInput>();

    /// <summary>
    /// Identifies the <see cref="IsCustomFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCustomFontSizeProperty =
        AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsCustomFontSize));

    /// <summary>
    /// Size preset of the input, <see cref="CustomizableSizeType.Middle" /> by default.
    /// <see cref="CustomizableSizeType.Large" />, <see cref="CustomizableSizeType.Middle" /> and
    /// <see cref="CustomizableSizeType.Small" /> make the theme take the content padding, the line height, the
    /// corner radius and the font size from the Tokens of that size.
    /// <see cref="CustomizableSizeType.Custom" /> lets the caller set the padding and font size.
    /// At a fixed height the input can reduce its default vertical padding to leave room for the text.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Style variant of the input frame, <see cref="InputControlStyleVariant.Outlined" /> by default.
    /// <see cref="InputControlStyleVariant.Filled" /> fills the background without a visible border,
    /// <see cref="InputControlStyleVariant.Borderless" /> draws no border and
    /// <see cref="InputControlStyleVariant.Underlined" /> draws a border on the bottom edge only.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> keeps the font size that the control has locally or inherits, so the
    /// <see cref="SizeType" /> preset sets no font size. The default, <see langword="false" />, lets the preset set
    /// the font size.
    /// </summary>
    public bool IsCustomFontSize
    {
        get => GetValue(IsCustomFontSizeProperty);
        set => SetValue(IsCustomFontSizeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<AbstractTextInput>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<AbstractTextInput>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<AbstractTextInput>();

    internal SpaceItemPosition? CompactSpaceItemPosition
    {
        get => GetValue(CompactSpaceItemPositionProperty);
        set => SetValue(CompactSpaceItemPositionProperty, value);
    }

    internal Orientation CompactSpaceOrientation
    {
        get => GetValue(CompactSpaceOrientationProperty);
        set => SetValue(CompactSpaceOrientationProperty, value);
    }

    internal bool IsUsedInCompactSpace
    {
        get => GetValue(IsUsedInCompactSpaceProperty);
        set => SetValue(IsUsedInCompactSpaceProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void NotifyTextViewportCreated(ScrollViewer? scrollViewer)
    {
        _textViewport = scrollViewer;
        UpdateViewportTracking();
    }

    internal void UpdateViewportTracking()
    {
        _textViewportSubscription?.Dispose();
        _textViewportSubscription = null;
        if (_textViewport is not null && OverflowTip.GetIsEnabled(this))
        {
            _textViewportSubscription = TextViewportMetrics.PublishViewportWidth(this, _textViewport, InputTextPresenter);
        }
        else if (TextViewportMetrics.GetViewportWidth(this).HasValue)
        {
            TextViewportMetrics.SetViewportWidth(this, null);
        }
    }

    internal override void ReleaseTemplateResources()
    {
        NotifyTextViewportCreated(null);
        base.ReleaseTemplateResources();
    }

    #endregion

    private ScrollViewer? _textViewport;
    private IDisposable? _textViewportSubscription;

    static AbstractTextInput()
    {
        AffectsArrange<AbstractTextInput>(CompactSpaceItemPositionProperty, CompactSpaceOrientationProperty);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        NotifyTextViewportCreated(e.NameScope.Find<ScrollViewer>("PART_ScrollViewer") ??
                                  e.NameScope.Find<ScrollViewer>("ScrollViewer"));
    }

    /// <inheritdoc />
    protected override NavigationMethod? GetClearButtonFocusReturnMethod(AvaloniaButton? button) =>
        (button as InputClearIconButton)?.GetFocusReturnMethod();

    /// <summary>
    /// Returns the border width that the control reports while it is an item of a compact <c>Space</c>, which reads
    /// it through <c>ICompactSpaceAware.GetBorderThickness</c>: the left width of <c>BorderThickness</c> while the
    /// space lays out horizontally and the top width while it lays out vertically. An override can return the width
    /// of another border without calling this implementation.
    /// </summary>
    protected virtual double GetBorderThicknessForCompactSpace()
    {
        return CompactSpaceOrientation == Orientation.Horizontal ? BorderThickness.Left : BorderThickness.Top;
    }

    #region 实现 ICompactSpaceAware 接口

    void ICompactSpaceAware.NotifyPositionChange(SpaceItemPosition? position)
    {
        SetCurrentValue(IsUsedInCompactSpaceProperty, position is not null);
        SetCurrentValue(CompactSpaceItemPositionProperty, position);
    }

    void ICompactSpaceAware.NotifyOrientationChange(Orientation orientation)
    {
        SetCurrentValue(CompactSpaceOrientationProperty, orientation);
    }

    double ICompactSpaceAware.GetBorderThickness() => GetBorderThicknessForCompactSpace();

    #endregion
}
