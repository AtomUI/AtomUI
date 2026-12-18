using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Scrolls desktop content with optional overlay scroll bars and a viewport-scoped floating layer.
/// </summary>
public class ScrollViewer : AbstractScrollViewer
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsLiteMode" /> property.
    /// </summary>
    public static readonly AttachedProperty<bool> IsLiteModeProperty =
        AvaloniaProperty.RegisterAttached<ScrollViewer, Control, bool>(
            nameof(IsLiteMode));

    /// <summary>
    /// Selects lite mode. The content extends under the bars and each thumb takes the normal thickness on hover
    /// or press. With <see cref="AllowAutoHide" /> enabled, entering the viewer shows both bars immediately.
    /// After the pointer leaves, the bars remain visible until both have collapsed and any thumb drag has ended.
    /// Disabling auto-hide keeps the bars visible in both modes and reserves space only in normal mode.
    /// The default is <see langword="false" />.
    /// </summary>
    /// <remarks>
    /// The value is not inherited. The template of this control forwards it to its two <c>ScrollBar</c> elements
    /// and the template of a scroll bar forwards it to its thumb. Another control can carry the value as an
    /// attached property, but it reaches the scroll viewer inside that control only through a binding in the
    /// control's theme.
    /// </remarks>
    public bool IsLiteMode
    {
        get => GetValue(IsLiteModeProperty);
        set => SetValue(IsLiteModeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ScrollBarsSeparatorOpacityProperty =
        AvaloniaProperty.Register<ScrollViewer, double>(nameof(ScrollBarsSeparatorOpacity));

    internal double ScrollBarsSeparatorOpacity
    {
        get => GetValue(ScrollBarsSeparatorOpacityProperty);
        set => SetValue(ScrollBarsSeparatorOpacityProperty, value);
    }

    #endregion

    /// <summary>
    /// Gets the value of the attached <see cref="IsLiteMode" /> property from an element.
    /// </summary>
    public static bool GetIsLiteMode(Control control)
    {
        return control.GetValue(IsLiteModeProperty);
    }

    /// <summary>
    /// Sets the attached <see cref="IsLiteMode" /> property on an element. On a scroll viewer, a scroll bar or a
    /// thumb the value selects the lite mode of that element. On any other control it takes effect only when the
    /// theme of that control forwards it to the scroll viewer inside.
    /// </summary>
    public static void SetIsLiteMode(Control control, bool value)
    {
        control.SetValue(IsLiteModeProperty, value);
    }
}
