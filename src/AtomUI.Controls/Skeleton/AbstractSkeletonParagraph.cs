using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base of a skeleton paragraph: a stack of <see cref="Rows" /> line controls, created by the derived class,
/// whose widths and corner style follow this control. The template supplies the panel the lines are added to.
/// </summary>
public abstract class AbstractSkeletonParagraph : AbstractSkeleton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="LastLineWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<Dimension> LastLineWidthProperty =
        AvaloniaProperty.Register<AbstractSkeletonParagraph, Dimension>(nameof(LastLineWidth), new Dimension(100.0, DimensionUnitType.Percentage),
            validate: AbstractSkeletonLine.IsValidLineWidth);

    /// <summary>
    /// Identifies the <see cref="LineWidths" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<Dimension>?> LineWidthsProperty =
        AvaloniaProperty.Register<AbstractSkeletonParagraph, IReadOnlyList<Dimension>?>(nameof(LineWidths));

    /// <summary>
    /// Identifies the <see cref="Rows" /> property.
    /// </summary>
    public static readonly StyledProperty<int> RowsProperty =
        AvaloniaProperty.Register<AbstractSkeletonParagraph, int>(nameof(Rows), 2, validate: i => i >= 1);

    /// <summary>
    /// Identifies the <see cref="IsRound" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRoundProperty =
        AbstractSkeletonLine.IsRoundProperty.AddOwner<AbstractSkeletonParagraph>();

    /// <summary>
    /// Width of the last row when <see cref="LineWidths" /> has no valid entry for it. A percentage
    /// uses the available width. A fixed length in DIPs is capped at that width.
    /// </summary>
    public Dimension LastLineWidth
    {
        get => GetValue(LastLineWidthProperty);
        set => SetValue(LastLineWidthProperty, value);
    }

    /// <summary>
    /// Row widths in top-down order, as percentages or finite, nonnegative lengths in DIPs.
    /// Missing or invalid entries use <see cref="LastLineWidth" /> for the last row and the default
    /// width for other rows. Use a collection with change notifications to edit widths in place.
    /// </summary>
    public IReadOnlyList<Dimension>? LineWidths
    {
        get => GetValue(LineWidthsProperty);
        set => SetValue(LineWidthsProperty, value);
    }

    /// <summary>
    /// The default theme uses the number of supplied widths or two for an empty list.
    /// Explicitly sets the line count; values below 1 are rejected. Changing it adds or removes trailing lines.
    /// </summary>
    public int Rows
    {
        get => GetValue(RowsProperty);
        set => SetValue(RowsProperty, value);
    }

    /// <summary>
    /// Corner style passed to every line: true gives rounded ends, false gives the block corner radius.
    /// </summary>
    public bool IsRound
    {
        get => GetValue(IsRoundProperty);
        set => SetValue(IsRoundProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal static readonly DirectProperty<AbstractSkeletonParagraph, int> DefaultRowsProperty =
        AvaloniaProperty.RegisterDirect<AbstractSkeletonParagraph, int>(nameof(DefaultRows), o => o.DefaultRows);

    private int _defaultRows = 2;
    internal int DefaultRows => _defaultRows;

    internal const string LineLayoutPart = "PART_LineLayout";

    internal override void ClearTemplateParts()
    {
        base.ClearTemplateParts();
        _linesLayout = null;
    }

    #endregion

    private Panel? _linesLayout;

    /// <summary>
    /// Creates one row when the paragraph is first built or grows.
    /// </summary>
    /// <returns>
    /// A new control that becomes one line; its width and state are applied afterwards.
    /// </returns>
    protected abstract Control CreateLine();

    /// <summary>
    /// Gives a line the width resolved for its row; <see langword="null" /> means the line keeps its default width.
    /// </summary>
    /// <param name="line">
    /// A line created by <see cref="CreateLine" />.
    /// </param>
    /// <param name="width">
    /// The width of the line's row, or <see langword="null" /> for the default width.
    /// </param>
    protected abstract void ApplyLineWidth(Control line, Dimension? width);

    /// <summary>
    /// Passes the state of the paragraph to a line, such as <see cref="AbstractSkeleton.IsShimmerEnabled" /> and <see
    /// cref="IsRound" />. It is called for every new line and again whenever one of these properties
    /// changes. The default implementation does nothing.
    /// </summary>
    /// <param name="line">
    /// A line created by <see cref="CreateLine" />.
    /// </param>
    protected virtual void ApplyLineState(Control line)
    {
    }

    /// <summary>
    /// Adjusts the number of lines when <see cref="Rows" /> changes, reapplies the widths when <see cref="LineWidths" /> or
    /// <see cref="LastLineWidth" /> changes, and reapplies the state when <see cref="AbstractSkeleton.IsShimmerEnabled" />
    /// or <see cref="IsRound" /> changes. Nothing happens before the line panel of the template is
    /// found. Overrides must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LineWidthsProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                ObserveWidths(change.GetOldValue<IReadOnlyList<Dimension>?>(), change.GetNewValue<IReadOnlyList<Dimension>?>());
            }
            UpdateLineWidths();
        }
        else if (change.Property == RowsProperty)
        {
            AdjustLineCount();
        }
        else if (change.Property == LastLineWidthProperty)
        {
            UpdateLastLineWidth();
        }
        else if (change.Property == IsShimmerEnabledProperty ||
                 change.Property == IsRoundProperty)
        {
            UpdateLineStates();
        }
    }

    /// <summary>
    /// Locates the line panel of the template and fills it with <see cref="Rows" /> lines. Overrides must call the
    /// base member.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _linesLayout = e.NameScope.Find<Panel>(LineLayoutPart);
        AdjustLineCount();
    }

    /// <summary>
    /// Observes in-place edits and catches up on changes made while detached. Overrides must call the base member.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveWidths(null, LineWidths);
        UpdateLineWidths();
    }

    /// <summary>
    /// Releases the collection subscription. Overrides must call the base member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveWidths(LineWidths, null);
        base.OnDetachedFromVisualTree(e);
    }

    private void ObserveWidths(IReadOnlyList<Dimension>? previous, IReadOnlyList<Dimension>? current)
    {
        if (previous is INotifyCollectionChanged oldSource)
        {
            oldSource.CollectionChanged -= HandleLineWidthsChanged;
        }
        if (current is INotifyCollectionChanged newSource)
        {
            newSource.CollectionChanged += HandleLineWidthsChanged;
        }
    }

    private void HandleLineWidthsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateLineWidths();
    }

    private void AdjustLineCount()
    {
        if (_linesLayout is null)
        {
            return;
        }

        var lines = _linesLayout.Children;
        var rows  = Rows;
        if (lines.Count > rows)
        {
            lines.RemoveRange(rows, lines.Count - rows);
            UpdateLastLineWidth();
            return;
        }

        // When growing, the old last line loses its fallback width. Other retained lines keep their widths.
        if (lines.Count > 0 && lines.Count < rows)
        {
            UpdateLastLineWidth();
        }
        while (lines.Count < rows)
        {
            var line = CreateLine();
            ApplyLineState(line);
            ApplyLineWidth(line, ResolveLineWidth(lines.Count));
            lines.Add(line);
        }
    }

    private void UpdateLastLineWidth()
    {
        if (_linesLayout is null || _linesLayout.Children.Count == 0)
        {
            return;
        }

        var lastIndex = _linesLayout.Children.Count - 1;
        ApplyLineWidth(_linesLayout.Children[lastIndex], ResolveLineWidth(lastIndex));
    }

    private void UpdateLineWidths()
    {
        SetAndRaise(DefaultRowsProperty, ref _defaultRows, LineWidths is { Count: > 0 } widths ? widths.Count : 2);
        if (_linesLayout is null)
        {
            return;
        }

        var count = Math.Min(Rows, _linesLayout.Children.Count);
        for (var i = 0; i < count; i++)
        {
            ApplyLineWidth(_linesLayout.Children[i], ResolveLineWidth(i));
        }
    }

    private void UpdateLineStates()
    {
        if (_linesLayout is null)
        {
            return;
        }

        foreach (var line in _linesLayout.Children)
        {
            ApplyLineState(line);
        }
    }

    private Dimension? ResolveLineWidth(int index)
    {
        var lineWidths = LineWidths;
        if (lineWidths is not null && index < lineWidths.Count)
        {
            var width = lineWidths[index];
            if (AbstractSkeletonLine.IsValidLineWidth(width))
            {
                return width;
            }
        }

        if (index == Rows - 1)
        {
            return LastLineWidth;
        }

        return null;
    }
}
