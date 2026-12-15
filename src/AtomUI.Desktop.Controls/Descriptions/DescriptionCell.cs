using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal abstract class DescriptionCell : HeaderedContentControl
{
    #region 公共属性定义

    public static readonly StyledProperty<double> RelativeLineHeightProperty =
        AvaloniaProperty.Register<DescriptionCell, double>(nameof(RelativeLineHeight));

    public static readonly StyledProperty<double> LineHeightProperty =
        AvaloniaProperty.Register<DescriptionCell, double>(nameof(LineHeight));

    // The grid receives these three values once per template and scopes them to its generated cells.
    public static readonly AttachedProperty<SizeType> SizeTypeProperty =
        AvaloniaProperty.RegisterAttached<DescriptionCell, Grid, SizeType>(nameof(SizeType), inherits: true);

    public static readonly AttachedProperty<bool> IsColonVisibleProperty =
        AvaloniaProperty.RegisterAttached<DescriptionCell, Grid, bool>(nameof(IsColonVisible), inherits: true);

    public static readonly AttachedProperty<bool> IsBorderedProperty =
        AvaloniaProperty.RegisterAttached<DescriptionCell, Grid, bool>(nameof(IsBordered), inherits: true);

    public double RelativeLineHeight
    {
        get => GetValue(RelativeLineHeightProperty);
        set => SetValue(RelativeLineHeightProperty, value);
    }

    public double LineHeight
    {
        get => GetValue(LineHeightProperty);
        set => SetValue(LineHeightProperty, value);
    }

    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    public bool IsColonVisible
    {
        get => GetValue(IsColonVisibleProperty);
        set => SetValue(IsColonVisibleProperty, value);
    }

    public bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<DescriptionCell, bool> IsLastRowProperty =
        AvaloniaProperty.RegisterDirect<DescriptionCell, bool>(nameof(IsLastRow),
            o => o.IsLastRow,
            (o, v) => o.IsLastRow = v);

    internal static readonly DirectProperty<DescriptionCell, bool> IsLastColumnProperty =
        AvaloniaProperty.RegisterDirect<DescriptionCell, bool>(nameof(IsLastColumn),
            o => o.IsLastColumn,
            (o, v) => o.IsLastColumn = v);

    internal static readonly DirectProperty<DescriptionCell, Thickness> EffectiveBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<DescriptionCell, Thickness>(nameof(EffectiveBorderThickness),
            o => o.EffectiveBorderThickness,
            (o, v) => o.EffectiveBorderThickness = v);

    private bool _isLastRow;

    internal bool IsLastRow
    {
        get => _isLastRow;
        set => SetAndRaise(IsLastRowProperty, ref _isLastRow, value);
    }

    private bool _isLastColumn;

    internal bool IsLastColumn
    {
        get => _isLastColumn;
        set => SetAndRaise(IsLastColumnProperty, ref _isLastColumn, value);
    }

    private Thickness _effectiveBorderThickness;

    internal Thickness EffectiveBorderThickness
    {
        get => _effectiveBorderThickness;
        set => SetAndRaise(EffectiveBorderThicknessProperty, ref _effectiveBorderThickness, value);
    }

    #endregion

    protected DescriptionCell()
    {
        Classes.Add("semantic-scope-item");
    }

    public static SizeType GetSizeType(Grid target) => target.GetValue(SizeTypeProperty);
    public static void SetSizeType(Grid target, SizeType value) => target.SetValue(SizeTypeProperty, value);

    public static bool GetIsColonVisible(Grid target) => target.GetValue(IsColonVisibleProperty);
    public static void SetIsColonVisible(Grid target, bool value) => target.SetValue(IsColonVisibleProperty, value);

    public static bool GetIsBordered(Grid target) => target.GetValue(IsBorderedProperty);
    public static void SetIsBordered(Grid target, bool value) => target.SetValue(IsBorderedProperty, value);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == RelativeLineHeightProperty ||
            change.Property == FontSizeProperty)
        {
            SetCurrentValue(LineHeightProperty, RelativeLineHeight * FontSize);
        }
        else if (change.Property == BorderThicknessProperty ||
                 change.Property == IsLastRowProperty ||
                 change.Property == IsLastColumnProperty)
        {
            ConfigureEffectiveBorderThickness();
        }
    }

    private void ConfigureEffectiveBorderThickness()
    {
        EffectiveBorderThickness = new Thickness(0, 0,
            IsLastColumn ? 0 : BorderThickness.Right,
            IsLastRow ? 0 : BorderThickness.Bottom);
    }
}
