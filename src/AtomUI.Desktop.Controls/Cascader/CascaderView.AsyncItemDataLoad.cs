using AtomUI.Controls;
using AtomUI.Controls.AsyncLoad;
using Avalonia;

namespace AtomUI.Desktop.Controls;

public partial class CascaderView
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="AsyncLoadTimeout" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> AsyncLoadTimeoutProperty =
        AvaloniaProperty.Register<CascaderView, TimeSpan>(nameof(AsyncLoadTimeout),
            TimeSpan.FromSeconds(30));

    /// <summary>
    /// Maximum time to wait for <see cref="DataLoader" /> to load the children of an option that is being expanded.
    /// The default is 30 seconds. When the time elapses, the token passed to the loader is canceled and
    /// <see cref="ItemAsyncLoaded" /> is raised for the item with a failed result whose <c>StatusCode</c> is
    /// <c>RpcStatusCode.Timeout</c>.
    /// </summary>
    public TimeSpan AsyncLoadTimeout
    {
        get => GetValue(AsyncLoadTimeoutProperty);
        set => SetValue(AsyncLoadTimeoutProperty, value);
    }
    #endregion
    #region 内部属性定义
    internal static readonly DirectProperty<CascaderView, bool> HasItemAsyncDataLoaderProperty =
        AvaloniaProperty.RegisterDirect<CascaderView, bool>(nameof(HasItemAsyncDataLoader),
            o => o.HasItemAsyncDataLoader,
            (o, v) => o.HasItemAsyncDataLoader = v);

    private bool _hasItemAsyncDataLoader;

    internal bool HasItemAsyncDataLoader
    {
        get => _hasItemAsyncDataLoader;
        set => SetAndRaise(HasItemAsyncDataLoaderProperty, ref _hasItemAsyncDataLoader, value);
    }
    #endregion

    #region 内部协作 API

    internal bool HasLoadedEmpty(ICascaderOption option)
    {
        return _loadedEmptyOptions?.Contains(option) == true;
    }

    #endregion

    private AsyncExpandLoadCoordinator<ICascaderOption, CascaderItemLoadResult>? _asyncLoadCoordinator;
    private HashSet<ICascaderOption>? _loadedEmptyOptions;

    private bool IsSelectableLeaf(ICascaderOption option)
    {
        return option.IsLeaf || (!option.HasChildren() && (DataLoader == null || HasLoadedEmpty(option)));
    }

    private void CancelPendingLoads()
    {
        var coordinator = _asyncLoadCoordinator;
        _asyncLoadCoordinator = null;
        if (coordinator != null)
        {
            coordinator.CancelAll();
            if (_itemsPanel != null)
            {
                foreach (var level in _itemsPanel.Children.OfType<CascaderViewLevelList>())
                {
                    foreach (var row in level.GetRealizedContainers().OfType<CascaderViewItem>())
                    {
                        if (row.IsLoading)
                        {
                            row.SetCurrentValue(CascaderViewItem.IsLoadingProperty, false);
                            row.SetCurrentValue(CascaderViewItem.IsExpandedProperty, false);
                        }
                    }
                }
            }
        }
    }

    private async Task LoadItemDataAsync(CascaderViewItem item)
    {
        if (DataLoader is not { } loader || item.AttachedOption is not { } option || item.IsLoading)
        {
            return;
        }

        var coordinator = _asyncLoadCoordinator ??= new(ReferenceEqualityComparer.Instance);
        coordinator.Timeout = AsyncLoadTimeout;
        item.SetCurrentValue(CascaderViewItem.IsLoadingProperty, true);
        var outcome = await coordinator.LoadOrJoinAsync(option, loader.LoadAsync);

        // A loader may ignore cancellation. Only its original source and row may consume the result.
        if (!ReferenceEquals(coordinator, _asyncLoadCoordinator) ||
            !ReferenceEquals(item.AttachedOption, option) || !IsOptionInSource(option))
        {
            return;
        }
        item.SetCurrentValue(CascaderViewItem.IsLoadingProperty, false);
        var result = outcome.Result ?? new CascaderItemLoadResult
        {
            IsSuccess = false,
            StatusCode = outcome.Status switch
            {
                AsyncLoadStatus.TimedOut  => RpcStatusCode.Timeout,
                AsyncLoadStatus.Cancelled => RpcStatusCode.Cancelled,
                _                         => RpcStatusCode.Unknown
            },
            UserFriendlyMessage = outcome.Error?.Message
        };
        if (result.IsSuccess && result.Data is { Count: > 0 } &&
            option.Children is not IList<ICascaderOption> { IsReadOnly: false })
        {
            result = new CascaderItemLoadResult
            {
                IsSuccess = false,
                UserFriendlyMessage = "Loading children requires a writable option list."
            };
        }
        ItemAsyncLoaded?.Invoke(this, new CascaderViewItemLoadedEventArgs(item, result));
        if (!ReferenceEquals(coordinator, _asyncLoadCoordinator) ||
            !ReferenceEquals(item.AttachedOption, option) || !IsOptionInSource(option))
        {
            return;
        }

        if (!result.IsSuccess)
        {
            item.SetCurrentValue(CascaderViewItem.IsExpandedProperty, false);
            return;
        }
        if (result.Data is { Count: > 0 } children && option.Children is IList<ICascaderOption> target)
        {
            foreach (var child in children)
            {
                target.Add(child);
                if (!ReferenceEquals(child.ParentNode, option))
                {
                    child.UpdateParentNode(option);
                }
            }
        }
        else
        {
            (_loadedEmptyOptions ??= new(ReferenceEqualityComparer.Instance)).Add(option);
        }
        item.ConfigureIsLeaf();
        if (IsFiltering)
        {
            InvalidateFilterPaths();
            FilterItems();
        }
    }
}
