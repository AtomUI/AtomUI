using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Desktop.Controls;

// The default row has a single-line label and a trailing mark. Moving the mark should
// not shape the same text again when the label already fits beside it.
internal sealed class ListViewItemPanel : DockPanel
{
    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> ItemForegroundProperty =
        AvaloniaProperty.Register<ListViewItemPanel, IBrush?>(nameof(ItemForeground));

    internal static readonly DirectProperty<ListViewItemPanel, IBrush?> LabelForegroundProperty =
        AvaloniaProperty.RegisterDirect<ListViewItemPanel, IBrush?>(nameof(LabelForeground), panel => panel.LabelForeground);

    internal IBrush? ItemForeground
    {
        get => GetValue(ItemForegroundProperty);
        set => SetValue(ItemForegroundProperty, value);
    }

    private IBrush? _labelForeground;

    internal IBrush? LabelForeground
    {
        get => _labelForeground;
        private set => SetAndRaise(LabelForegroundProperty, ref _labelForeground, value);
    }

    #endregion

    private SolidColorBrush? _labelBrush;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemForegroundProperty)
        {
            // A different foreground object invalidates text shaping. Only copy immutable
            // palette colors so application brushes retain their mutation and transform semantics.
            if (change.NewValue is ImmutableSolidColorBrush { Transform: null } brush)
            {
                _labelBrush ??= new SolidColorBrush();
                _labelBrush.Color = brush.Color;
                _labelBrush.Opacity = brush.Opacity;
                LabelForeground = _labelBrush;
            }
            else
            {
                LabelForeground = change.GetNewValue<IBrush?>();
            }
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 2 && Children[0] is { IsVisible: true } mark &&
            Children[1] is ContentPresenter { IsMeasureValid: true, Child: TextBlock { TextWrapping: TextWrapping.NoWrap } } content)
        {
            mark.Measure(availableSize);
            var width = mark.DesiredSize.Width + content.DesiredSize.Width;
            if (width < availableSize.Width)
            {
                content.Measure(availableSize);
                width = mark.DesiredSize.Width + content.DesiredSize.Width;
                if (width < availableSize.Width)
                {
                    return new Size(width, Math.Max(mark.DesiredSize.Height, content.DesiredSize.Height));
                }
            }
        }

        return base.MeasureOverride(availableSize);
    }
}
