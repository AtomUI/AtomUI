using AtomUI.Theme;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Reports the breakpoint of the host panel's available width without drawing or reserving space.
/// </summary>
public class MediaBreakPointIndicator : Control
{
    /// <summary>
    /// Name under which the host finds the indicator in its template name scope.
    /// </summary>
    public const string MediaQueryIndicatorName = "PART_MediaQueryIndicator";

    /// <summary>
    /// Identifies the <see cref="MediaBreakPoint" /> property.
    /// </summary>
    public static readonly StyledProperty<MediaBreakPoint> MediaBreakPointProperty =
        MediaBreakAwareControlProperty.MediaBreakPointProperty.AddOwner<MediaBreakPointIndicator>();

    /// <summary>
    /// Occurs after <see cref="MediaBreakPoint" /> changed; the arguments carry the new breakpoint. It is raised only
    /// for changes, not for the value that is current when a subscriber attaches.
    /// </summary>
    public event EventHandler<MediaBreakPointChangedEventArgs>? MediaBreakPointChanged;

    /// <summary>
    /// The breakpoint for the enclosing query container. Defaults to <see cref="MediaBreakPoint.Large" />.
    /// </summary>
    public MediaBreakPoint MediaBreakPoint
    {
        get => GetValue(MediaBreakPointProperty);
        set => SetValue(MediaBreakPointProperty, value);
    }

    private IDisposable? _breakPointValue;
    private MediaBreakPoint? _measuredBreakPoint;

    /// <summary>
    /// Initializes an indicator that also remeasures when the theme changes at a fixed width.
    /// </summary>
    public MediaBreakPointIndicator()
    {
        ResourcesChanged += HandleResourcesChanged;
    }

    private void HandleResourcesChanged(object? sender, ResourcesChangedEventArgs e)
    {
        InvalidateMeasure();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // The template panel passes its query width to this child. A ControlTheme ContainerQuery would
        // subscribe every template element to both dimensions for each range, even with a named selector.
        MediaBreakPoint? next = null;
        if (Name == MediaQueryIndicatorName && TemplatedParent is IMediaBreakAwareControl &&
            this.GetVisualParent() is Layoutable panel && Container.GetName(panel) == IMediaBreakAwareControl.GlobalQueryContainerName &&
            ThemeScope.ResolveContext(this)?.Snapshot is { } snapshot)
        {
            next = ResolveBreakPoint(availableSize.Width, snapshot.GlobalTokenValues);
        }

        if (_measuredBreakPoint != next)
        {
            _measuredBreakPoint = next;
            var previous = _breakPointValue;
            _breakPointValue = next is { } value
                ? SetValue(MediaBreakPointProperty, value, BindingPriority.StyleTrigger)
                : null;
            previous?.Dispose();
        }
        return base.MeasureOverride(availableSize);
    }

    private static MediaBreakPoint? ResolveBreakPoint(double width, TokenValueTable tokens)
    {
        // Preserve both inclusive endpoints and the precedence of the smaller range on overlaps.
        int Get(SharedTokenKey key) => tokens.Get<int>((int)key);
        if (width <= Get(SharedTokenKey.ScreenSMMin) - 1)
        {
            return MediaBreakPoint.ExtraSmall;
        }
        if (width >= Get(SharedTokenKey.ScreenSMMin) && width <= Get(SharedTokenKey.ScreenSMMax))
        {
            return MediaBreakPoint.Small;
        }
        if (width >= Get(SharedTokenKey.ScreenMDMin) && width <= Get(SharedTokenKey.ScreenMDMax))
        {
            return MediaBreakPoint.Medium;
        }
        if (width >= Get(SharedTokenKey.ScreenLGMin) && width <= Get(SharedTokenKey.ScreenLGMax))
        {
            return MediaBreakPoint.Large;
        }
        if (width >= Get(SharedTokenKey.ScreenXLMin) && width <= Get(SharedTokenKey.ScreenXLMax))
        {
            return MediaBreakPoint.ExtraLarge;
        }
        if (width >= Get(SharedTokenKey.ScreenXXLMin) && width <= Get(SharedTokenKey.ScreenXXLMax))
        {
            return MediaBreakPoint.ExtraExtraLarge;
        }
        return width >= Get(SharedTokenKey.ScreenXXXLMin) ? MediaBreakPoint.ExtraExtraExtraLarge : null;
    }

    /// <summary>
    /// Calls the base member, then raises <see cref="MediaBreakPointChanged" /> after
    /// <see cref="MediaBreakPoint" /> changed.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MediaBreakPointProperty)
        {
            MediaBreakPointChanged?.Invoke(this, new MediaBreakPointChangedEventArgs(MediaBreakPoint));
        }
    }
}
