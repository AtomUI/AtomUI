using System.Runtime.CompilerServices;
using AtomUI.Controls;
using Avalonia;

namespace AtomUI.Desktop.Controls;

public partial class TreeView
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="AsyncLoadTimeout" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> AsyncLoadTimeoutProperty =
        AvaloniaProperty.Register<TreeView, TimeSpan>(nameof(AsyncLoadTimeout),
            TimeSpan.FromSeconds(30));

    /// <summary>
    /// Maximum time a <see cref="DataLoader" /> call for the children of a node may take. Defaults to 30 seconds.
    /// The value is read each time a node load starts. A load that takes longer ends with a
    /// <see cref="TreeItemLoaded" /> result whose status is <see cref="RpcStatusCode.Timeout" />, and no children
    /// are added.
    /// </summary>
    public TimeSpan AsyncLoadTimeout
    {
        get => GetValue(AsyncLoadTimeoutProperty);
        set => SetValue(AsyncLoadTimeoutProperty, value);
    }
    #endregion

    #region 内部属性定义
    internal static readonly DirectProperty<TreeView, bool> HasTreeItemDataLoaderProperty =
        AvaloniaProperty.RegisterDirect<TreeView, bool>(nameof(HasTreeItemDataLoader),
            o => o.HasTreeItemDataLoader,
            (o, v) => o.HasTreeItemDataLoader = v);

    private bool _hasTreeItemDataLoader;

    internal bool HasTreeItemDataLoader
    {
        get => _hasTreeItemDataLoader;
        set => SetAndRaise(HasTreeItemDataLoaderProperty, ref _hasTreeItemDataLoader, value);
    }
    #endregion

    private sealed class PendingNodeLoad
    {
        public CancellationTokenSource Request { get; } = new();
        public TaskCompletionSource<Task> Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public bool IsExpansionRequested { get; set; }
    }

    private readonly Dictionary<ITreeItemNode, PendingNodeLoad> _pendingNodeLoads =
        new(ReferenceEqualityComparer.Instance);
    // Completed loads survive recycling and reattachment to the same source. Nodes removed while the tree is
    // detached must still be collectible even though the tree is no longer observing their collection.
    private readonly ConditionalWeakTable<ITreeItemNode, object> _loadedNodes = new();
    private static readonly object LoadedMarker = new();

    #region 内部协作 API

    internal void ProjectNodeLoadState(ITreeItemNode node, TreeViewItem container)
    {
        container.SetNodeLoadState(_pendingNodeLoads.ContainsKey(node), _loadedNodes.TryGetValue(node, out _));
    }

    #endregion

    // Keep the realized container out of the async state machine. It may be discarded while the loader
    // is still running for its data node.
    private void ProjectCurrentNodeLoadState(ITreeItemNode node)
    {
        if (FindRealizedNodeContainer(node) is { } container)
        {
            ProjectNodeLoadState(node, container);
        }
    }

    private void HandleNodeLoadRequest(TreeViewItem viewItem)
    {
        if (DataLoader is not { } loader || !_treeDataController.HasCurrentRoot)
        {
            return;
        }
        if (ItemsSource is null)
        {
            throw new InvalidOperationException("A tree with a DataLoader requires an ItemsSource.");
        }
        if (TreeItemFromContainer(viewItem) is ITreeItemNode node && _treeDataController.Contains(node) &&
            !_loadedNodes.TryGetValue(node, out _))
        {
            StartNodeLoad(node, loader, expandOnCompletion: true);
        }
    }

    private Task StartNodeLoad(ITreeItemNode node, ITreeItemNodeLoader loader, bool expandOnCompletion)
    {
        if (!_pendingNodeLoads.TryGetValue(node, out var pending))
        {
            pending = new PendingNodeLoad { IsExpansionRequested = expandOnCompletion };
            _pendingNodeLoads.Add(node, pending);
            // A loader can synchronously start another navigation before returning its task. Both callers
            // must wait for that same task, including the final UI-thread insertion of the children.
            pending.Started.SetResult(LoadNodeDataAsync(node, loader, pending.Request));
        }
        else if (expandOnCompletion)
        {
            pending.IsExpansionRequested = true;
        }
        return pending.Started.Task.Unwrap();
    }

    private void ForgetNodeLoad(ITreeItemNode node)
    {
        _loadedNodes.Remove(node);
        if (_pendingNodeLoads.Remove(node, out var pending))
        {
            pending.Request.Cancel();
        }
    }

    private void CancelPendingNodeLoads()
    {
        if (_pendingNodeLoads.Count == 0)
        {
            return;
        }
        var pending = _pendingNodeLoads.Values.ToArray();
        _pendingNodeLoads.Clear();
        foreach (var request in pending)
        {
            request.Request.Cancel();
        }
    }

    private async Task LoadNodeDataAsync(ITreeItemNode node, ITreeItemNodeLoader loader, CancellationTokenSource request)
    {
        using (request)
        {
            TreeItemLoadResult result;
            try
            {
                if (AsyncLoadTimeout > TimeSpan.Zero)
                {
                    request.CancelAfter(AsyncLoadTimeout);
                }
                ProjectCurrentNodeLoadState(node);
                var token = request.Token;
                token.ThrowIfCancellationRequested();
                result = await loader.LoadAsync(node, token).WaitAsync(token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                result = new TreeItemLoadResult
                {
                    IsSuccess = false,
                    StatusCode = request.IsCancellationRequested ? RpcStatusCode.Timeout : RpcStatusCode.Cancelled
                };
            }
            catch (Exception error)
            {
                result = new TreeItemLoadResult { IsSuccess = false, UserFriendlyMessage = error.Message };
            }

            await Dispatcher.InvokeAsync(() =>
            {
                try
                {
                    CompleteNodeLoad(node, request, result);
                }
                finally
                {
                    // A collection observer may throw during insertion. Release only this request so a
                    // reentrant retry from the completion event keeps its own cancellation source.
                    if (OwnsNodeLoad(node, request))
                    {
                        _pendingNodeLoads.Remove(node);
                        ProjectCurrentNodeLoadState(node);
                    }
                }
            });
        }
    }

    private bool OwnsNodeLoad(ITreeItemNode node, CancellationTokenSource request) =>
        _pendingNodeLoads.TryGetValue(node, out var current) && ReferenceEquals(current.Request, request);

    private void CompleteNodeLoad(ITreeItemNode node, CancellationTokenSource request, TreeItemLoadResult result)
    {
        if (!_treeDataController.Contains(node) || !OwnsNodeLoad(node, request))
        {
            return;
        }

        if (result.IsSuccess && result.Data is { Count: > 0 } children)
        {
            if (!_treeDataController.TryAppendChildren(node, children, () => OwnsNodeLoad(node, request)))
            {
                result = new TreeItemLoadResult { IsSuccess = false, StatusCode = RpcStatusCode.InvalidRequest };
            }
            if (!OwnsNodeLoad(node, request))
            {
                return;
            }
            // Navigation shares the data load but reveals the branch only after the entire path resolves.
            if (result.IsSuccess && _pendingNodeLoads[node].IsExpansionRequested)
            {
                node.IsExpanded = true;
                if (OwnsNodeLoad(node, request) && FindRealizedNodeContainer(node) is { } container)
                {
                    container.SetCurrentValue(TreeViewItem.IsExpandedProperty, true);
                }
            }
        }

        if (!OwnsNodeLoad(node, request))
        {
            return;
        }
        if (result.IsSuccess)
        {
            _loadedNodes.AddOrUpdate(node, LoadedMarker);
        }
        var target = FindRealizedNodeContainer(node);
        target?.SetNodeLoadState(false, result.IsSuccess);
        if (OwnsNodeLoad(node, request))
        {
            _pendingNodeLoads.Remove(node);
            TreeItemLoaded?.Invoke(this, new TreeViewItemLoadedEventArgs(node, FindRealizedNodeContainer(node), result));
        }
    }
}
