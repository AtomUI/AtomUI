using Avalonia;

namespace AtomUI.Controls.Commons;

using AvaloniaScrollViewer = Avalonia.Controls.ScrollViewer;

/// <summary>
/// Base class for viewers that share motion settings and drag visibility across both scroll bars.
/// </summary>
public abstract class AbstractScrollViewer : AvaloniaScrollViewer, IMotionAwareControl
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractScrollViewer>();

    /// <summary>
    /// Enables the transitions of the scroll bars. The theme then animates the opacity of the bars and of the
    /// corner between them, and the template passes the value to the bars, which pass it to their thumbs for their
    /// own transitions. Set it on the scroll viewer; when the value is not set, the theme supplies it from the
    /// <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ScrollBarOpacityProperty =
        AvaloniaProperty.Register<AbstractScrollViewer, double>(nameof(ScrollBarOpacity));

    internal static readonly StyledProperty<bool> IsScrollBarDraggingProperty =
        AvaloniaProperty.Register<AbstractScrollViewer, bool>(nameof(IsScrollBarDragging));

    /// <summary>
    /// The opacity of the scroll bars, from 0 (invisible) to 1. The themes bind the opacity of the bars to it. The
    /// theme of the scroll viewer animates it with a transition while motion is enabled, and sets it to 1 outside
    /// lite mode and, in lite mode, while the pointer is over the viewer or a bar is dragged, and to 0 otherwise.
    /// This class only stores the value.
    /// </summary>
    internal double ScrollBarOpacity
    {
        get => GetValue(ScrollBarOpacityProperty);
        set => SetValue(ScrollBarOpacityProperty, value);
    }

    internal bool IsScrollBarDragging => GetValue(IsScrollBarDraggingProperty);

    #endregion
}
