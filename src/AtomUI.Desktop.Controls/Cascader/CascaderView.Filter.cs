using System.Collections.Specialized;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

public partial class CascaderView
{
    #region 内部属性定义

    internal static readonly DirectProperty<CascaderView, bool> IsFilteringProperty =
        AvaloniaProperty.RegisterDirect<CascaderView, bool>(nameof(IsFiltering),
            o => o.IsFiltering,
            (o, v) => o.IsFiltering = v);
    
    internal static readonly DirectProperty<CascaderView, List<CascaderViewFilterListItemData>?> FilteredPathInfosProperty =
        AvaloniaProperty.RegisterDirect<CascaderView, List<CascaderViewFilterListItemData>?>(nameof(FilteredPathInfos),
            o => o.FilteredPathInfos,
            (o, v) => o.FilteredPathInfos = v);
    
    private bool _isFiltering;

    internal bool IsFiltering
    {
        get => _isFiltering;
        set => SetAndRaise(IsFilteringProperty, ref _isFiltering, value);
    }
    
    private List<CascaderViewFilterListItemData>? _filteredPathInfos;

    internal List<CascaderViewFilterListItemData>? FilteredPathInfos
    {
        get => _filteredPathInfos;
        set => SetAndRaise(FilteredPathInfosProperty, ref _filteredPathInfos, value);
    }
    
    #endregion

    private List<CascaderViewFilterListItemData>? _allPathInfos;
    private CascaderViewFilterList? _filterList;
    private List<INotifyCollectionChanged>? _filterBranches;
    private List<BindableCascaderOption>? _filterNodes;
    
    /// <summary>
    /// Runs the candidate option paths through <see cref="Filter" /> with the current <see cref="FilterValue" /> and
    /// sets the matching paths as the filter result, with <see cref="FilterResultCount" /> as their number.
    /// Calls <see cref="ClearFilter" /> instead when <see cref="Filter" /> is <see langword="null" />, when the value
    /// is <see langword="null" /> or blank. A query supplied before loading is applied on load.
    /// </summary>
    /// <remarks>
    /// A path is the chain of headers from a root option down to an option, joined with "/". Only leaves are
    /// candidates; when <see cref="IsAllowSelectParent" /> or <see cref="IsCheckable" /> is set, every option is.
    /// The view reuses the candidate paths across queries and rebuilds them when the observable tree changes.
    /// </remarks>
    public void FilterItems()
    {
        if (!IsLoaded)
        {
            // Drop references to the previous options, but keep the query for OnLoaded.
            ClearFilterResults();
            return;
        }

        var hasFilterValue = FilterValue switch
        {
            null        => false,
            string text => !string.IsNullOrWhiteSpace(text),
            _           => true
        };
        if (Filter != null && hasFilterValue)
        {
            if (_allPathInfos == null)
            {
                var result = new List<CascaderViewFilterListItemData>(_options.Count);
                foreach (var item in _options)
                {
                    if (item is ICascaderOption viewOption)
                    {
                        CollectPaths(viewOption, result);
                    }
                }
                result.Sort((lhs, rhs) =>
                {
                    var lhsStr = lhs.Content?.ToString() ?? string.Empty;
                    var rhsStr = rhs.Content?.ToString() ?? string.Empty;
                    return string.Compare(lhsStr, rhsStr, StringComparison.OrdinalIgnoreCase);
                });
                _allPathInfos = result;
            }
            
            var selector = FilterValueSelector ?? DefaultCascaderFilterValueSelector;
            var filteredPathInfos = new List<CascaderViewFilterListItemData>(_allPathInfos.Count);
            foreach (var pathInfo in _allPathInfos)
            {
                if (Filter.Filter(selector(pathInfo), FilterValue))
                {
                    filteredPathInfos.Add(pathInfo);
                }
            }
            var previousCandidate = _filterList?.CandidateSelectedItem as CascaderViewFilterListItemData;
            SetKeyboardCandidateOption(null);
            _filterList?.ClearCandidate();
            FilteredPathInfos = filteredPathInfos;
            IsFiltering       = true;
            FilterResultCount = FilteredPathInfos.Count;
            _filterList?.RestoreCandidate(previousCandidate);
        }
        else
        {
            ClearFilter();
        }
    }

    private CascaderViewFilterListItemData GetFullPath(ICascaderOption option)
    {
        var pathDepth   = CountPathDepth(option);
        var pathHeaders = new string[pathDepth];
        var current     = option;
        var pathNodes   = new ICascaderOption[pathDepth];
        var isEnabled   = true;
        for (var i = pathDepth - 1; current != null; i--)
        {
            pathNodes[i]   = current;
            pathHeaders[i] = current.Header?.ToString() ?? string.Empty;
            isEnabled     &= current.IsEnabled;
            current        = current.ParentNode as ICascaderOption;
        }

        return new CascaderViewFilterListItemData()
        {
            Content     = string.Join('/', pathHeaders),
            ExpandItems = pathNodes,
            IsEnabled   = isEnabled
        };
    }

    private void CollectPaths(ICascaderOption option, List<CascaderViewFilterListItemData> result)
    {
        Debug.Assert(Filter != null);
        if (option.Children is INotifyCollectionChanged branch)
        {
            (_filterBranches ??= []).Add(branch);
            branch.CollectionChanged += HandleFilterBranchChanged;
        }
        if (option is BindableCascaderOption bindable)
        {
            (_filterNodes ??= []).Add(bindable);
            bindable.PropertyChanged += HandleFilterNodeChanged;
        }
        if (IsSelectableLeaf(option) || IsAllowSelectParent || IsCheckable)
        {
            result.Add(GetFullPath(option));
        }
        foreach (var childItem in option.Children)
        {
            CollectPaths(childItem, result);
        }
    }
    
    /// <summary>
    /// Ends filtering and clears the filter: sets <see cref="FilterValue" /> to <see langword="null" />,
    /// <see cref="FilterResultCount" /> to 0, and drops the result list and the collected option paths.
    /// </summary>
    /// <remarks>
    /// <see cref="FilterValue" /> is set with <c>SetCurrentValue</c>, so a binding on the property is kept.
    /// </remarks>
    public void ClearFilter()
    {
        ClearFilterResults();
        SetCurrentValue(FilterValueProperty, null);
    }

    #region 内部协作 API

    internal bool TryMoveFilterCandidate(int delta)
    {
        if (!IsFiltering || _filterList == null)
        {
            return false;
        }

        return _filterList.TryMoveCandidate(delta);
    }

    internal bool TryCommitFilterCandidate()
    {
        if (!IsFiltering || _filterList == null)
        {
            return false;
        }

        var itemData = _filterList.CandidateSelectedItem as CascaderViewFilterListItemData;
        return itemData != null && TrySelectFilterResult(itemData);
    }

    #endregion

    private void HandleFilterListSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_filterList?.SelectedItem is CascaderViewFilterListItemData itemData)
        {
            TrySelectFilterResult(itemData);
        }
    }

    private bool TrySelectFilterResult(CascaderViewFilterListItemData itemData)
    {
        var paths = itemData.ExpandItems;
        if (!itemData.IsEnabled || paths == null || paths.Count == 0)
        {
            return false;
        }
        var target = paths[^1];
        if (!IsOptionInSource(target) || !IsOptionEnabled(target))
        {
            return false;
        }
        if (IsCheckable)
        {
            if (!TryCommitOption(target))
            {
                return false;
            }
            ClearFilter();
            SetKeyboardCandidateOption(target);
            return true;
        }
        if (!IsSelectableLeaf(target) && !IsAllowSelectParent)
        {
            return false;
        }
        ClearFilter();
        if (!TryCommitOption(target))
        {
            return false;
        }
        CloseRequested?.Invoke(this, EventArgs.Empty);
        return true;
    }

    private void HandleFilterNodeChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == BindableCascaderOption.HeaderProperty ||
            change.Property == BindableCascaderOption.IsEnabledProperty ||
            change.Property == BindableCascaderOption.IsLeafProperty ||
            change.Property == BindableCascaderOption.ChildrenProperty)
        {
            InvalidateFilterPaths();
            FilterItems();
        }
    }

    private void HandleFilterBranchChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        InvalidateFilterPaths();
        FilterItems();
    }

    private void InvalidateFilterPaths()
    {
        if (_filterBranches != null)
        {
            foreach (var branch in _filterBranches)
            {
                branch.CollectionChanged -= HandleFilterBranchChanged;
            }
            _filterBranches.Clear();
        }
        if (_filterNodes != null)
        {
            foreach (var node in _filterNodes)
            {
                node.PropertyChanged -= HandleFilterNodeChanged;
            }
            _filterNodes.Clear();
        }
        _allPathInfos = null;
    }

    private void ClearFilterResults()
    {
        _filterList?.ClearCandidate();
        IsFiltering       = false;
        FilterResultCount = 0;
        FilteredPathInfos = null;
        InvalidateFilterPaths();
    }
}
