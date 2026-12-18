using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Data;
using Avalonia;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    #region 公共属性定义
    
    /// <summary>
    /// Identifies the <see cref="PageIndex" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, int> PageIndexProperty =
        AvaloniaProperty.RegisterDirect<ListView, int>(nameof(PageIndex), list => list.PageIndex, unsetValue: -1);

    /// <summary>
    /// Identifies the <see cref="PageSize" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PageSizeProperty =
        AvaloniaProperty.Register<ListView, int>(
            nameof(PageSize), 0, validate: static size => size >= 0);
    
    private int _pageIndex = -1;

    /// <summary>
    /// Gets the zero-based page index, or -1 when the view has no current page.
    /// </summary>
    public int PageIndex => _pageIndex;

    /// <summary>
    /// Number of items per page. The default is <c>0</c>, which turns paging off; a value greater than zero
    /// turns paging on and is handed to both pagers as well.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The value is passed to the data view whenever it changes. When the data view changes its page size on
    /// its own, this property follows.
    /// </para>
    /// </remarks>
    public int PageSize
    {
        get => GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }
    
    #endregion
    
    private IDisposable? _viewPageSize;
    private bool _syncingPagination;
    private CompositeDisposable? _topPaginationDisposables;
    private CompositeDisposable? _bottomPaginationDisposables;

    private void HandlePropertyChangedForPagination(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == PageSizeProperty && !_syncingPagination && _collectionView is { } view)
        {
            view.PageSize = PageSize;
            SyncPaginationState();
        }
        else if (change.Property == TopPaginationProperty)
        {
            ReplacePagination(change, TopPaginationAlignProperty, ref _topPaginationDisposables);
        }
        else if (change.Property == BottomPaginationProperty)
        {
            ReplacePagination(change, BottomPaginationAlignProperty, ref _bottomPaginationDisposables);
        }
        else if (change.Property == PaginationVisibilityProperty)
        {
            HandlePaginationVisibility();
        }
    }

    private void ReplacePagination(AvaloniaPropertyChangedEventArgs change, StyledProperty<PaginationAlign> align,
                                   ref CompositeDisposable? bindings)
    {
        if (change.OldValue is AbstractPagination previous)
        {
            previous.CurrentPageChanged -= HandlePageChangeRequest;
            bindings?.Dispose();
            bindings = null;
        }
        if (change.NewValue is AbstractPagination pager)
        {
            // These pagers are supplied by the caller and can also be used outside the list template.
            bindings = new CompositeDisposable(
                BindUtils.RelayBind(this, align, pager, AbstractPagination.AlignProperty),
                BindUtils.RelayBind(this, IsHideOnSinglePageProperty, pager, AbstractPagination.IsHideOnSinglePageProperty),
                BindUtils.RelayBind(this, IsEnabledProperty, pager, AbstractPagination.IsEnabledProperty),
                BindUtils.RelayBind(this, IsMotionEnabledProperty, pager, AbstractPagination.IsMotionEnabledProperty));
            pager.CurrentPageChanged += HandlePageChangeRequest;
            SyncPaginationState();
            HandlePaginationVisibility();
        }
    }

    private void HandlePaginationVisibility()
    {
        TopPagination?.IsVisible = PaginationVisibility is ListPaginationVisibility.Top or ListPaginationVisibility.Both;
        BottomPagination?.IsVisible = PaginationVisibility is ListPaginationVisibility.Bottom or ListPaginationVisibility.Both;
    }

    private void HandlePageChangeRequest(object? sender, PageChangedEventArgs args)
    {
        if (_syncingPagination || _collectionView is not { } view)
        {
            return;
        }
        if (view.PageSize != args.PageSize)
        {
            SetCurrentValue(PageSizeProperty, args.PageSize);
        }
        if (view.PageSize > 0 && view.TotalItemCount > 0)
        {
            view.MoveToPage(args.PageIndex - 1);
        }
    }

    private void ClearViewPageSize()
    {
        _syncingPagination = true;
        try
        {
            _viewPageSize?.Dispose();
            _viewPageSize = null;
        }
        finally
        {
            _syncingPagination = false;
        }
    }

    private void SyncPaginationState()
    {
        if (_syncingPagination)
        {
            return;
        }
        _syncingPagination = true;
        try
        {
            if (_collectionView is { } view && PageSize != view.PageSize)
            {
                _viewPageSize?.Dispose();
                _viewPageSize = null;
                if (IsSet(PageSizeProperty))
                {
                    SetCurrentValue(PageSizeProperty, view.PageSize);
                }
                else
                {
                    // The borrowed view supplies a default only for the lifetime of this source.
                    _viewPageSize = SetValue(PageSizeProperty, view.PageSize, BindingPriority.Style);
                }
            }
            var index = _collectionView is { TotalItemCount: > 0 } current ? current.PageIndex : -1;
            SetAndRaise(PageIndexProperty, ref _pageIndex, index);
            SyncPager(TopPagination);
            SyncPager(BottomPagination);
        }
        finally
        {
            _syncingPagination = false;
        }
    }

    private void SyncPager(AbstractPagination? pager)
    {
        if (pager is not null)
        {
            pager.SetCurrentValue(AbstractPagination.TotalProperty, _collectionView?.TotalItemCount ?? 0);
            pager.SetCurrentValue(AbstractPagination.PageSizeProperty, PageSize);
            pager.SetCurrentValue(AbstractPagination.CurrentPageProperty,
                PageIndex < 0 ? AbstractPagination.DefaultCurrentPage : PageIndex + 1);
        }
    }
}
