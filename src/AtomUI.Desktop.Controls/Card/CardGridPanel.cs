using System.Collections.Specialized;
using AtomUI.Theme;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

[TokenOwnerTransparent]
internal sealed class CardGridPanel : Grid
{
    #region 公共属性定义

    public static readonly StyledProperty<double> LineWidthProperty =
        AvaloniaProperty.Register<CardGridPanel, double>(nameof(LineWidth));

    public double LineWidth
    {
        get => GetValue(LineWidthProperty);
        set => SetValue(LineWidthProperty, value);
    }

    #endregion

    #region 内部协作 API

    // Grid keeps the first-measure flag on its definition lists. Sharing a measured list with
    // a new panel would skip its layout initialization. Keep the lists local and share only the definitions.
    internal void SetColumns(ColumnDefinitions? columns)
    {
        _columnChanges?.Dispose();
        _columnChanges = columns?.WeakSubscribe(HandleColumnsChanged);
        CopyColumns(columns);
    }

    internal void SetRows(RowDefinitions? rows)
    {
        _rowChanges?.Dispose();
        _rowChanges = rows?.WeakSubscribe(HandleRowsChanged);
        CopyRows(rows);
    }

    #endregion

    private IDisposable? _columnChanges;
    private IDisposable? _rowChanges;

    // The separators depend only on the arranged cells, so an arrange that leaves them unchanged reuses the geometry.
    private readonly List<Rect> _arrangedCells = [];
    private readonly List<Rect> _cellScratch = [];
    private Size _arrangedSize;
    private double _arrangedLineWidth = double.NaN;
    private Geometry? _separators;

    static CardGridPanel()
    {
        AffectsArrange<CardGridPanel>(LineWidthProperty);
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        if (TemplatedParent is CardGridContent owner)
        {
            SetColumns(owner.ColumnDefinitions);
            SetRows(owner.RowDefinitions);
        }
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        SetColumns(null);
        SetRows(null);
        base.OnDetachedFromLogicalTree(e);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var arrangedSize = base.ArrangeOverride(finalSize);
        var bounds = new Rect(arrangedSize);
        var lineWidth = BorderUtils.BuildRenderScaleAwareThickness(this, LineWidth);

        _cellScratch.Clear();
        foreach (var child in Children)
        {
            if (child is not CardGridItem { IsVisible: true } item)
            {
                continue;
            }

            var cell = item.Bounds;
            // A recycled container has its clip cleared, so the clip is refreshed on every arrange.
            item.SetGridHoverClip(new Rect(-cell.X, -cell.Y, bounds.Width, bounds.Height));
            _cellScratch.Add(cell);
        }

        if (arrangedSize != _arrangedSize ||
            !lineWidth.Equals(_arrangedLineWidth) ||
            !_cellScratch.SequenceEqual(_arrangedCells))
        {
            _arrangedSize      = arrangedSize;
            _arrangedLineWidth = lineWidth;
            _arrangedCells.Clear();
            _arrangedCells.AddRange(_cellScratch);
            _separators = BuildSeparators(bounds, lineWidth);
        }

        // ItemsPresenter.Panel isn't observable, and the items panel has its own template namescope.
        // Publish the finished geometry to the CardGridContent template overlay.
        if (TemplatedParent is CardGridContent owner)
        {
            owner.SeparatorGeometry = _separators;
        }

        return arrangedSize;
    }

    private void HandleColumnsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        CopyColumns((ColumnDefinitions?)sender);
    }

    private void HandleRowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        CopyRows((RowDefinitions?)sender);
    }

    private void CopyColumns(ColumnDefinitions? columns)
    {
        ColumnDefinitions.Clear();
        if (columns is not null)
        {
            ColumnDefinitions.AddRange(columns);
        }
        InvalidateCellPlacement();
    }

    private void CopyRows(RowDefinitions? rows)
    {
        RowDefinitions.Clear();
        if (rows is not null)
        {
            RowDefinitions.AddRange(rows);
        }
        InvalidateCellPlacement();
    }

    // Grid caches the clamped positions and spans separately from measured sizes.
    // A definition edit changes the cells occupied by the existing children. Route an empty
    // replacement through Grid's protected invalidation path so it recalculates those cells
    // without detaching containers, publishing a collection edit or rewriting bound spans.
    private static readonly NotifyCollectionChangedEventArgs s_cellPlacementChanged = new(
        NotifyCollectionChangedAction.Replace, Array.Empty<Control>(), Array.Empty<Control>(), 0);

    private void InvalidateCellPlacement() => base.ChildrenChanged(Children, s_cellPlacementChanged);

    private Geometry? BuildSeparators(Rect bounds, double lineWidth)
    {
        if (lineWidth <= 0 || _arrangedCells.Count == 0)
        {
            return null;
        }

        // Adjacent cells can contribute the same edge. A single nonzero path fills their union once.
        var separators = new StreamGeometry();
        using var context = separators.Open();
        context.SetFillRule(FillRule.NonZero);
        foreach (var arrangedCell in _arrangedCells)
        {
            var cell = arrangedCell.Intersect(bounds);
            if (cell.Width <= 0 || cell.Height <= 0)
            {
                continue;
            }

            AddVerticalSeparator(cell.Left);
            AddVerticalSeparator(cell.Right);
            AddHorizontalSeparator(cell.Top);
            AddHorizontalSeparator(cell.Bottom);

            void AddVerticalSeparator(double x)
            {
                if (x > 0 && x < bounds.Right)
                {
                    AddStrip(x, cell.Top, Math.Min(x + lineWidth, bounds.Right), cell.Bottom);
                }
            }

            void AddHorizontalSeparator(double y)
            {
                if (y > 0 && y < bounds.Bottom)
                {
                    AddStrip(cell.Left, y, cell.Right, Math.Min(y + lineWidth, bounds.Bottom));
                }
            }
        }

        return separators;

        void AddStrip(double left, double top, double right, double bottom)
        {
            context.BeginFigure(new Point(left, top), isFilled: true);
            context.LineTo(new Point(right, top));
            context.LineTo(new Point(right, bottom));
            context.LineTo(new Point(left, bottom));
            context.EndFigure(isClosed: true);
        }
    }
}
