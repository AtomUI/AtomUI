using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal class DataGridRowExpander : ToggleButton
{
    #region 内部属性定义

    internal static readonly DirectProperty<DataGridRowExpander, double> IndicatorThicknessProperty =
        AvaloniaProperty.RegisterDirect<DataGridRowExpander, double>(
            nameof(IndicatorThickness),
            o => o.IndicatorThickness,
            (o, v) => o.IndicatorThickness = v);

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<DataGridRowExpander>();

    internal static readonly StyledProperty<ITransform?> VerticalIndicatorRenderTransformProperty = 
        AvaloniaProperty.Register<DataGridRowExpander, ITransform?>(nameof (VerticalIndicatorRenderTransform));

    internal static readonly StyledProperty<ITransform?> HorizontalIndicatorRenderTransformProperty = 
        AvaloniaProperty.Register<DataGridRowExpander, ITransform?>(nameof (HorizontalIndicatorRenderTransform));

    internal static readonly StyledProperty<IBrush?> IndicatorFillProperty = 
        AvaloniaProperty.Register<DataGridRowExpander, IBrush?>(nameof (IndicatorFill));

    private double _indicatorThickness;

    internal double IndicatorThickness
    {
        get => _indicatorThickness;
        set => SetAndRaise(IndicatorThicknessProperty, ref _indicatorThickness, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal ITransform? VerticalIndicatorRenderTransform
    {
        get => GetValue(VerticalIndicatorRenderTransformProperty);
        set => SetValue(VerticalIndicatorRenderTransformProperty, value);
    }

    internal ITransform? HorizontalIndicatorRenderTransform
    {
        get => GetValue(HorizontalIndicatorRenderTransformProperty);
        set => SetValue(HorizontalIndicatorRenderTransformProperty, value);
    }

    internal IBrush? IndicatorFill
    {
        get => GetValue(IndicatorFillProperty);
        set => SetValue(IndicatorFillProperty, value);
    }

    #endregion

    private static readonly Func<bool, bool?> s_detailsVisibleToIsChecked = ConvertDetailsVisibleToIsChecked;

    internal DataGrid? PageOwner { get; set; }

    private DataGridRow? _owningRow;

    private Rectangle? _horizontalIndicator;
    private Rectangle? _verticalIndicator;
    private IDisposable? _detailsVisibilitySubscription;
    private IDisposable? _owningGridBinding;

    #region 内部协作 API

    // This part is created by its column outside the grid template. The owner releases the
    // binding when it discards the part and replaces it when ownership changes.
    internal void BindOwningGridProperties(DataGrid owningGrid)
    {
        _owningGridBinding?.Dispose();
        _owningGridBinding = Bind(IsMotionEnabledProperty, owningGrid[!DataGrid.IsMotionEnabledProperty]);
    }

    internal void ReleaseOwningGridBinding()
    {
        _owningGridBinding?.Dispose();
        _owningGridBinding = null;
    }

    internal void NotifyLoadingRow(DataGridRow row)
    {
        ReleaseDetailsVisibilitySubscription();
        _owningRow = row;
        // The owner row changes on reuse and is outside the expander template.
        _detailsVisibilitySubscription = this.Bind(
            IsCheckedProperty,
            row.GetObservable(DataGridRow.IsDetailsVisibleProperty, s_detailsVisibleToIsChecked));
    }

    internal void NotifyUnLoadingRow(DataGridRow row)
    {
        ReleaseDetailsVisibilitySubscription();
    }

    #endregion

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size  = base.ArrangeOverride(finalSize);
        var delta = IndicatorThickness;
        if (_verticalIndicator != null)
        {
            var indicatorSize = _verticalIndicator.DesiredSize;
            var x             = (finalSize.Width - indicatorSize.Width) / 2 - delta;
            var y             = (finalSize.Height - indicatorSize.Height) / 2 - delta;
            Canvas.SetLeft(_verticalIndicator, x);
            Canvas.SetTop(_verticalIndicator, y);
        }

        if (_horizontalIndicator != null)
        {
            var indicatorSize = _horizontalIndicator.DesiredSize;
            var x             = (finalSize.Width - indicatorSize.Width) / 2 - delta;
            var y             = (finalSize.Height - indicatorSize.Height) / 2 - delta;
            Canvas.SetLeft(_horizontalIndicator, x);
            Canvas.SetTop(_horizontalIndicator, y);
        }

        return size;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BorderThicknessProperty)
        {
            IndicatorThickness = BorderThickness.Left;
        }
    }

    protected override void Toggle()
    {
        if (PageOwner is { } grid)
        {
            grid.SetPageDetailsExpanded(grid.IsPageDetailsExpanded != true);
            return;
        }
        base.Toggle();
        if (_owningRow != null)
        {
            _owningRow.IsDetailsVisible = IsChecked == true;
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _verticalIndicator   = e.NameScope.Find<Rectangle>(DataGridRowExpanderThemeConstants.VerticalIndicatorPart);
        _horizontalIndicator = e.NameScope.Find<Rectangle>(DataGridRowExpanderThemeConstants.HorizontalIndicatorPart);
    }

    private void ReleaseDetailsVisibilitySubscription()
    {
        _owningRow = null;
        _detailsVisibilitySubscription?.Dispose();
        _detailsVisibilitySubscription = null;
    }

    private static bool? ConvertDetailsVisibleToIsChecked(bool isDetailsVisible)
    {
        return isDetailsVisible;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ReleaseDetailsVisibilitySubscription();
    }
}
