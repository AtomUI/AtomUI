using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

// A Token-owner transparent part: a CardGridItem lives in the grid content of a Card and has no Own Tokens, so its theme
// reads the Card TokenResource and its Token-declared transitions resolve to the Card; Controls[Card] reaches the items.
/// <summary>
/// One cell of the grid content of a <see cref="Card" />, used directly as an item of
/// <see cref="CardGridContent" /> or created by it as the container of an item. The cell shows its content and
/// uses the standard <c>Grid.Row</c>, <c>Grid.Column</c>, <c>Grid.RowSpan</c> and <c>Grid.ColumnSpan</c>
/// attached properties for placement. Each span defaults to one.
/// </summary>
[TokenOwnerTransparent]
public class CardGridItem : ContentControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies <see cref="Row" /> and shares its value with <see cref="Grid.RowProperty" />.
    /// </summary>
    public static readonly StyledProperty<int> RowProperty =
        Grid.RowProperty.AddOwner<CardGridItem>();

    /// <summary>
    /// Identifies <see cref="Column" /> and shares its value with <see cref="Grid.ColumnProperty" />.
    /// </summary>
    public static readonly StyledProperty<int> ColumnProperty =
        Grid.ColumnProperty.AddOwner<CardGridItem>();

    /// <summary>
    /// Identifies <see cref="RowSpan" /> and shares its value with <see cref="Grid.RowSpanProperty" />.
    /// </summary>
    public static readonly StyledProperty<int> RowSpanProperty =
        Grid.RowSpanProperty.AddOwner<CardGridItem>();

    /// <summary>
    /// Identifies <see cref="ColumnSpan" /> and shares its value with <see cref="Grid.ColumnSpanProperty" />.
    /// </summary>
    public static readonly StyledProperty<int> ColumnSpanProperty =
        Grid.ColumnSpanProperty.AddOwner<CardGridItem>();

    /// <summary>
    /// Identifies the <see cref="BoxShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<CardGridItem>();

    /// <summary>
    /// Identifies the <see cref="IsHoverable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHoverableProperty =
        AvaloniaProperty.Register<CardGridItem, bool>(nameof (IsHoverable), true);

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<CardGridItem>();

    /// <summary>
    /// Zero-based row index. Defaults to zero.
    /// </summary>
    public int Row
    {
        get => GetValue(RowProperty);
        set => SetValue(RowProperty, value);
    }

    /// <summary>
    /// Zero-based column index. Defaults to zero.
    /// </summary>
    public int Column
    {
        get => GetValue(ColumnProperty);
        set => SetValue(ColumnProperty, value);
    }

    /// <summary>
    /// Number of rows requested by this item. Defaults to one.
    /// </summary>
    public int RowSpan
    {
        get => GetValue(RowSpanProperty);
        set => SetValue(RowSpanProperty, value);
    }

    /// <summary>
    /// Number of columns requested by this item. Defaults to one.
    /// </summary>
    public int ColumnSpan
    {
        get => GetValue(ColumnSpanProperty);
        set => SetValue(ColumnSpanProperty, value);
    }

    /// <summary>
    /// Resting shadow of the frame around the cell content. The theme sets it to the
    /// <c>CardGridItemShadows</c> token of the card; clearing a local value returns to that token. A change fades
    /// while motion is enabled. The shadow shown while the pointer is over the cell is not affected.
    /// </summary>
    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    /// <summary>
    /// Enables the cell hover fill and shadow by default. Both this switch and
    /// <see cref="CardGridContent.IsHoverable" /> must be on for a cell to highlight.
    /// </summary>
    public bool IsHoverable
    {
        get => GetValue(IsHoverableProperty);
        set => SetValue(IsHoverableProperty, value);
    }

    /// <summary>
    /// Padding preset of the cell. Defaults to the owning grid's size, or <c>Middle</c> outside a grid.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CardGridItem>();

    internal static readonly StyledProperty<bool> IsHoverFeedbackEnabledProperty =
        AvaloniaProperty.Register<CardGridItem, bool>(nameof(IsHoverFeedbackEnabled));

    internal static readonly StyledProperty<double> HoverOpacityProperty =
        AvaloniaProperty.Register<CardGridItem, double>(nameof(HoverOpacity));

    internal static readonly DirectProperty<CardGridItem, RectangleGeometry?> GridHoverClipProperty =
        AvaloniaProperty.RegisterDirect<CardGridItem, RectangleGeometry?>(nameof(GridHoverClip), item => item.GridHoverClip);

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal bool IsHoverFeedbackEnabled
    {
        get => GetValue(IsHoverFeedbackEnabledProperty);
        set => SetValue(IsHoverFeedbackEnabledProperty, value);
    }

    internal double HoverOpacity
    {
        get => GetValue(HoverOpacityProperty);
        set => SetValue(HoverOpacityProperty, value);
    }

    private RectangleGeometry? _gridHoverClip;

    internal RectangleGeometry? GridHoverClip => _gridHoverClip;

    #endregion

    #region 内部协作 API

    internal CompositeDisposable PrepareGridState()
    {
        ReleaseGridState();
        return _gridState = new CompositeDisposable(2);
    }

    internal void ReleaseGridState()
    {
        _gridState?.Dispose();
        _gridState = null;
        SetGridHoverClip(null);
    }

    internal void SetGridHoverClip(Rect? bounds)
    {
        if (bounds is null)
        {
            SetAndRaise(GridHoverClipProperty, ref _gridHoverClip, null);
        }
        else if (_gridHoverClip is { } clip)
        {
            clip.Rect = bounds.Value;
        }
        else
        {
            SetAndRaise(GridHoverClipProperty, ref _gridHoverClip, new RectangleGeometry(bounds.Value));
        }
    }

    #endregion

    private CompositeDisposable? _gridState;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        // Items supplied as their own containers skip ClearContainerForItemOverride.
        if (change.Property == ParentProperty && change.OldValue is CardGridContent)
        {
            ReleaseGridState();
        }
    }
}
