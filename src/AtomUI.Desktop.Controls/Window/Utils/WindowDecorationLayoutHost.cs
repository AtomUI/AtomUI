using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Lays out a drawn-decoration layer within the client area of its window without letting the layer size the window.
/// </summary>
/// <remarks>
/// Avalonia measures the layout root with an infinite constraint and resizes the native window to the largest desired
/// size among the window and its decoration layers. A title bar or frame layer that is naturally wider than the window
/// would therefore push the window back out on every resize. Dragging the left edge then moves the whole window.
/// Only the axes that <see cref="SizeToContent" /> sizes automatically take the natural size of the layer into account,
/// so that an auto-sized window still fits its title bar.
/// </remarks>
internal sealed class WindowDecorationLayoutHost : Decorator
{
    internal static readonly StyledProperty<Size> HostClientSizeProperty =
        AvaloniaProperty.Register<WindowDecorationLayoutHost, Size>(nameof(HostClientSize));

    internal static readonly StyledProperty<SizeToContent> SizeToContentProperty =
        AvaloniaProperty.Register<WindowDecorationLayoutHost, SizeToContent>(nameof(SizeToContent));

    /// <summary>
    /// Client size of the window that owns the layer.
    /// </summary>
    internal Size HostClientSize
    {
        get => GetValue(HostClientSizeProperty);
        set => SetValue(HostClientSizeProperty, value);
    }

    /// <summary>
    /// Axes on which the owning window follows its content, and on which the layer keeps its natural size.
    /// </summary>
    internal SizeToContent SizeToContent
    {
        get => GetValue(SizeToContentProperty);
        set => SetValue(SizeToContentProperty, value);
    }

    static WindowDecorationLayoutHost()
    {
        AffectsMeasure<WindowDecorationLayoutHost>(HostClientSizeProperty, SizeToContentProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var isAutoWidth  = SizeToContent.HasFlag(SizeToContent.Width);
        var isAutoHeight = SizeToContent.HasFlag(SizeToContent.Height);
        var desiredSize = base.MeasureOverride(new Size(
            isAutoWidth ? availableSize.Width : Math.Min(availableSize.Width, HostClientSize.Width),
            isAutoHeight ? availableSize.Height : Math.Min(availableSize.Height, HostClientSize.Height)));

        return new Size(
            isAutoWidth ? desiredSize.Width : 0,
            isAutoHeight ? desiredSize.Height : 0);
    }
}
