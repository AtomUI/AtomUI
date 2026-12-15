using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal abstract class AbstractDotBadgeAdorner : BadgeAdorner
{
    #region 公共属性定义

    public static readonly StyledProperty<IBrush?> BadgeDotColorProperty =
        AvaloniaProperty.Register<AbstractDotBadgeAdorner, IBrush?>(nameof(BadgeDotColor));

    public static readonly DirectProperty<AbstractDotBadgeAdorner, DotBadgeStatus?> StatusProperty =
        AvaloniaProperty.RegisterDirect<AbstractDotBadgeAdorner, DotBadgeStatus?>(nameof(Status), o => o.Status);

    public static readonly DirectProperty<AbstractDotBadgeAdorner, string?> TextProperty =
        AvaloniaProperty.RegisterDirect<AbstractDotBadgeAdorner, string?>(nameof(Text), o => o.Text);

    public IBrush? BadgeDotColor
    {
        get => GetValue(BadgeDotColorProperty);
        set => SetValue(BadgeDotColorProperty, value);
    }

    private DotBadgeStatus? _status;

    public DotBadgeStatus? Status
    {
        get => _status;
        set => SetAndRaise(StatusProperty, ref _status, value);
    }

    private string? _text;

    public string? Text
    {
        get => _text;
        set => SetAndRaise(TextProperty, ref _text, value);
    }

    #endregion

    protected override bool IsShowMotionSupported => IsAdornerMode;

    protected override Rect GetSurfaceRect(Control surface, Size finalSize)
    {
        var size = surface.Bounds.Size;
        return new Rect(Offset.X + size.Width / 3, Offset.Y - size.Height / 3, size.Width, size.Height);
    }
}
