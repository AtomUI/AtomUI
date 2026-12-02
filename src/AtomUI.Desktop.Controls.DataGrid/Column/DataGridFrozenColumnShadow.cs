using AtomUI.Controls.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Paints the two frozen column boundaries across the header and body viewport.
/// </summary>
/// <remarks>
/// Drawn through <see cref="BoxShadowRenderHelper" />: Avalonia applies box shadow offsets in device pixels,
/// so the Ant Design shadow <c>inset ±10px 0 8px -8px</c> would lose its solid band and almost disappear at
/// 150% / 200% scaling.
/// </remarks>
internal sealed class DataGridFrozenColumnShadow : Control
{
    #region 内部属性定义

    internal static readonly StyledProperty<BoxShadows> LeftShadowProperty =
        AvaloniaProperty.Register<DataGridFrozenColumnShadow, BoxShadows>(nameof(LeftShadow));

    internal static readonly StyledProperty<BoxShadows> RightShadowProperty =
        AvaloniaProperty.Register<DataGridFrozenColumnShadow, BoxShadows>(nameof(RightShadow));

    internal BoxShadows LeftShadow
    {
        get => GetValue(LeftShadowProperty);
        set => SetValue(LeftShadowProperty, value);
    }

    internal BoxShadows RightShadow
    {
        get => GetValue(RightShadowProperty);
        set => SetValue(RightShadowProperty, value);
    }

    #endregion

    private const double StripWidth = 30;

    static DataGridFrozenColumnShadow()
    {
        AffectsRender<DataGridFrozenColumnShadow>(LeftShadowProperty, RightShadowProperty);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (TemplatedParent is not DataGrid grid)
        {
            return;
        }

        var (clip, leftEdge, rightEdge) = grid.GetFrozenColumnShadowGeometry(this);
        if (leftEdge is null && rightEdge is null)
        {
            return;
        }

        using var clipped = context.PushClip(clip);
        if (leftEdge is { } left)
        {
            BoxShadowRenderHelper.DrawRectangle(context, null, null,
                new RoundedRect(new Rect(left, clip.Top, StripWidth, clip.Height)), LeftShadow);
        }
        if (rightEdge is { } right)
        {
            BoxShadowRenderHelper.DrawRectangle(context, null, null,
                new RoundedRect(new Rect(right - StripWidth, clip.Top, StripWidth, clip.Height)), RightShadow);
        }
    }
}
