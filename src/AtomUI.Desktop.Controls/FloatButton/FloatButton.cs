using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Controls.Commons;
using Avalonia.Controls;
using Avalonia.LogicalTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A float button for desktop applications: an icon button that can carry a description, a badge and a tooltip. An
/// embedded button is laid out by its parent. <see cref="FloatButtonHost" /> creates its own button and floats it in
/// the scoped overlay layer. The description, set through <see cref="Avalonia.Controls.ContentControl" />, is shown
/// only in the Square shape.
/// </summary>
public partial class FloatButton : AbstractFloatButton
{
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
