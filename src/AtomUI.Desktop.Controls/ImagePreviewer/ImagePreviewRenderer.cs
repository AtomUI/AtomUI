using AtomUI.Controls.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class ImagePreviewRenderer : Image
{
    #region 公共属性定义

    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    #endregion

    #region 内部属性定义

    // Semantic styles use Border.CornerRadius so XAML can reference the public declaring type.
    internal static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner<ImagePreviewRenderer>();

    #endregion

    private IDisposable? _roundedClip;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CornerRadiusProperty ||
            (change.Property == BoundsProperty && change.GetOldValue<Rect>().Size != Bounds.Size))
        {
            UpdateClip();
        }
    }

    private void UpdateClip()
    {
        _roundedClip?.Dispose();
        _roundedClip = null;
        if (CornerRadius == default || Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            return;
        }

        // The path depends on the actual arranged size and the semantic corner radius.
        // Keep the same geometry across frame changes and respect an explicit Clip.
        var points = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            new Rect(Bounds.Size), default, CornerRadius, BackgroundSizing.InnerBorderEdge);
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            RoundRectGeometryBuilder.DrawRoundedCornersRectangle(path, ref points);
        }
        _roundedClip = SetValue(ClipProperty, geometry, BindingPriority.Template);
    }
}
