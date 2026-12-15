using AtomUI.Animations;
using AtomUI.Controls.Commons;
using Avalonia.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.LogicalTree;

namespace AtomUI.Desktop.Controls;

internal static class BackTopRingResources
{
    public static BackTopProgressRingTokenResourceKeys ProgressRingTokenResourceKeys { get; } = new(
        ControlTokenResourceKey.Global(BackTopFloatButtonTokens.Identity, SharedTokenKind.LineWidthBold),
        ControlTokenResourceKey.Global(BackTopFloatButtonTokens.Identity, SharedTokenKind.ColorBorderSecondary),
        ControlTokenResourceKey.Global(BackTopFloatButtonTokens.Identity, SharedTokenKind.ColorPrimary));
}

/// <summary>
/// A back-to-top button for desktop applications: a float button that appears when <see cref="AbstractBackTopFloatButton.Target" /> is
/// scrolled down by <see cref="AbstractBackTopFloatButton.VisibilityHeight" /> and scrolls it back to the top when clicked.
/// <see cref="BackTopFloatButtonHost" /> creates its own button and floats it in the scoped overlay layer; an
/// embedded button is laid out by its parent. The description, set through <see cref="Avalonia.Controls.ContentControl" />, is shown
/// only in the Square shape.
/// </summary>
public partial class BackTopFloatButton : AbstractBackTopFloatButton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ShowMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> ShowMotionProperty =
        AvaloniaProperty.Register<BackTopFloatButton, AbstractMotion?>(nameof(ShowMotion));

    /// <summary>
    /// Identifies the <see cref="HideMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> HideMotionProperty =
        AvaloniaProperty.Register<BackTopFloatButton, AbstractMotion?>(nameof(HideMotion));

    /// <summary>
    /// Gets or sets the motion that shows the button when the target scrolls past <c>VisibilityHeight</c>, or
    /// <see langword="null" /> to show it at once. The theme sets the <c>BackTopShow</c> motion of the design language.
    /// </summary>
    public AbstractMotion? ShowMotion
    {
        get => GetValue(ShowMotionProperty);
        set => SetValue(ShowMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that hides the button, or <see langword="null" /> to hide it at once. The theme sets
    /// the <c>BackTopHide</c> motion of the design language.
    /// </summary>
    public AbstractMotion? HideMotion
    {
        get => GetValue(HideMotionProperty);
        set => SetValue(HideMotionProperty, value);
    }

    #endregion

    /// <summary>
    /// The label token of the count badge part, <c>TextColor</c> of the count badge, which the fill of an instance
    /// badge color is fitted for.
    /// </summary>
    private protected override object? BadgeLabelTokenKey => CountBadgeTokenKind.TextColor;

    private FloatButtonAppearanceBinding? _themeInputs;

    /// <summary>
    /// Called when the button is attached to a logical tree. It creates the binding that reads the outline tokens of
    /// the active theme and writes the resulting values to the attached properties of
    /// <c>FloatButtonAppearanceBinding</c>, which the theme of the button reads. Overrides must call the base
    /// implementation, otherwise the button ignores the outline look.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        _themeInputs = new FloatButtonAppearanceBinding(this);
    }

    /// <summary>
    /// Called when the button is detached from its logical tree. It disposes the binding created in
    /// <see cref="OnAttachedToLogicalTree" />, which stops the theme subscription and clears the attached values.
    /// Overrides must call the base implementation, otherwise the button stays subscribed to theme changes.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _themeInputs?.Dispose();
        _themeInputs = null;
        base.OnDetachedFromLogicalTree(e);
    }

    /// <inheritdoc />
    private protected override Control CreateBadge() =>
        IsDotBadge ? new DotBadgeAdorner() : new CountBadgeAdorner();
}
