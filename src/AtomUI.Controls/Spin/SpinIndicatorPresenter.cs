using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Reserves a square rotation area for the root icon without assigning its width or height.
/// </summary>
internal sealed class SpinIndicatorPresenter : ContentPresenter
{
    internal static readonly StyledProperty<double> IndicatorSizeProperty =
        AbstractSpinIndicator.IndicatorSizeProperty.AddOwner<SpinIndicatorPresenter>();

    internal double IndicatorSize
    {
        get => GetValue(IndicatorSizeProperty);
        set => SetValue(IndicatorSizeProperty, value);
    }

    private PathIcon? _icon;

    static SpinIndicatorPresenter()
    {
        AffectsMeasure<SpinIndicatorPresenter>(IndicatorSizeProperty);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveIcon(Child as PathIcon);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveIcon(null);
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ChildProperty && this.IsAttachedToVisualTree())
        {
            ObserveIcon(Child as PathIcon);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Child is not PathIcon icon)
        {
            return base.MeasureOverride(availableSize);
        }

        var size = GetIconSize(icon);
        icon.Measure(size);
        var side = Math.Max(PresetSize, Math.Max(size.Width, size.Height));
        return new Size(side, side).Constrain(availableSize);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Child is not PathIcon icon)
        {
            return base.ArrangeOverride(finalSize);
        }

        var size = GetIconSize(icon);
        icon.Arrange(new Rect((finalSize.Width - size.Width) / 2, (finalSize.Height - size.Height) / 2,
            size.Width, size.Height));
        return finalSize;
    }

    private double PresetSize => double.IsFinite(IndicatorSize) ? Math.Max(0, IndicatorSize) : 0;

    private Size GetIconSize(PathIcon icon)
    {
        var width = icon.Width;
        var height = icon.Height;
        if (double.IsNaN(width))
        {
            width = double.IsNaN(height) ? PresetSize : height;
        }
        return new Size(width, double.IsNaN(height) ? width : height);
    }

    private void ObserveIcon(PathIcon? icon)
    {
        if (ReferenceEquals(_icon, icon))
        {
            return;
        }
        if (_icon is not null)
        {
            _icon.PropertyChanged -= HandleIconSizeChanged;
        }
        _icon = icon;
        if (_icon is not null)
        {
            _icon.PropertyChanged += HandleIconSizeChanged;
        }
    }

    private void HandleIconSizeChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        // The icon can keep the same desired size while a newly specified axis changes the opposite axis.
        if (change.Property == WidthProperty || change.Property == HeightProperty)
        {
            InvalidateMeasure();
        }
    }
}
