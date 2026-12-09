using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using AtomUI.Utils;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The items panel of the picture-card and picture-circle lists. It lays its children out in rows from left to right,
/// wrapping at the available width, and places <see cref="TrailingContent" /> after the last visible child in the same
/// flow. The trailing content is not an item: the panel hosts it in its own presenter, outside <c>Children</c>, so the
/// item container generator never sees it.
/// </summary>
/// <remarks>
/// The presenter is the last visual child for the whole life of the panel. <c>Panel</c> inserts a new child at the
/// index of its position in <c>Children</c>, which never exceeds the presenter's index, and removes children by
/// reference, so the presenter stays last. The presenter lets go of the trailing content while the panel is detached,
/// so that a replaced template can host the same content elsewhere at once.
/// </remarks>
internal sealed class UploadPictureWrapPanel : Panel
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemSpacingProperty =
        WrapPanel.ItemSpacingProperty.AddOwner<UploadPictureWrapPanel>();

    /// <summary>
    /// Identifies the <see cref="LineSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineSpacingProperty =
        WrapPanel.LineSpacingProperty.AddOwner<UploadPictureWrapPanel>();

    /// <summary>
    /// Identifies the <see cref="TrailingContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TrailingContentProperty =
        AvaloniaProperty.Register<UploadPictureWrapPanel, object?>(nameof(TrailingContent));

    /// <summary>
    /// Identifies the <see cref="TrailingContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TrailingContentTemplateProperty =
        AvaloniaProperty.Register<UploadPictureWrapPanel, IDataTemplate?>(nameof(TrailingContentTemplate));

    /// <summary>
    /// Gets or sets the horizontal space between two neighbours in a row.
    /// </summary>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the vertical space between two rows.
    /// </summary>
    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the content placed after the last child, such as the trigger of the upload.
    /// </summary>
    public object? TrailingContent
    {
        get => GetValue(TrailingContentProperty);
        set => SetValue(TrailingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the template of <see cref="TrailingContent" />.
    /// </summary>
    public IDataTemplate? TrailingContentTemplate
    {
        get => GetValue(TrailingContentTemplateProperty);
        set => SetValue(TrailingContentTemplateProperty, value);
    }

    #endregion

    private bool _isAttached;

    // The panel arranges the presenter at its desired size, so the presenter needs no content alignment; a card-form
    // UploadTrigger centers its own content.
    private readonly ContentPresenter _trailingPresenter = new();

    static UploadPictureWrapPanel()
    {
        AffectsMeasure<UploadPictureWrapPanel>(ItemSpacingProperty, LineSpacingProperty);
    }

    /// <summary>
    /// Creates the panel with its trailing presenter as the last visual and logical child.
    /// </summary>
    public UploadPictureWrapPanel()
    {
        LogicalChildren.Add(_trailingPresenter);
        VisualChildren.Add(_trailingPresenter);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        UpdateTrailingPresenter();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _isAttached = false;
        UpdateTrailingPresenter();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TrailingContentProperty || change.Property == TrailingContentTemplateProperty)
        {
            UpdateTrailingPresenter();
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var childConstraint = new Size(availableSize.Width, double.PositiveInfinity);
        var flow            = new RowFlow(availableSize.Width, ItemSpacing, LineSpacing);
        foreach (var child in EnumerateFlow())
        {
            child.Measure(childConstraint);
            flow.Add(child.DesiredSize);
        }

        return flow.Extent;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var flow = new RowFlow(finalSize.Width, ItemSpacing, LineSpacing);
        foreach (var child in EnumerateFlow())
        {
            child.Arrange(flow.Add(child.DesiredSize));
        }

        return finalSize;
    }

    private IEnumerable<Control> EnumerateFlow()
    {
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                yield return child;
            }
        }

        if (_trailingPresenter.IsVisible)
        {
            yield return _trailingPresenter;
        }
    }

    // The presenter shows the trailing content only while the panel is in a visual tree. A content change takes
    // effect at once in the presenter, whether or not it is logically attached, so clearing the content on detach lets
    // the trigger go before another presenter takes it. The template comes first, so that the content is built once.
    private void UpdateTrailingPresenter()
    {
        var isAttached = _isAttached;
        _trailingPresenter.ContentTemplate = isAttached ? TrailingContentTemplate : null;
        _trailingPresenter.Content         = isAttached ? TrailingContent : null;
        _trailingPresenter.IsVisible       = isAttached && TrailingContent is not null;
    }

    // Places boxes left to right and wraps to a new row when the next box does not fit.
    private struct RowFlow
    {
        private readonly double _width;
        private readonly double _itemSpacing;
        private readonly double _lineSpacing;
        private double _x;
        private double _rowTop;
        private double _rowHeight;
        private double _maxWidth;
        private bool _hasRow;

        public RowFlow(double width, double itemSpacing, double lineSpacing)
        {
            _width       = width;
            _itemSpacing = itemSpacing;
            _lineSpacing = lineSpacing;
        }

        public readonly Size Extent => new(_maxWidth, _hasRow ? _rowTop + _rowHeight : 0);

        public Rect Add(Size size)
        {
            if (!_hasRow)
            {
                _hasRow = true;
            }
            else if (MathUtils.GreaterThan(_x + _itemSpacing + size.Width, _width))
            {
                _rowTop    += _rowHeight + _lineSpacing;
                _x         =  0;
                _rowHeight =  0;
            }
            else
            {
                _x += _itemSpacing;
            }

            var rect = new Rect(new Point(_x, _rowTop), size);
            _x         += size.Width;
            _rowHeight =  Math.Max(_rowHeight, size.Height);
            _maxWidth  =  Math.Max(_maxWidth, _x);
            return rect;
        }
    }
}
