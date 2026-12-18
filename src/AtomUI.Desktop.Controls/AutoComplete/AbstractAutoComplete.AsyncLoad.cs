using AtomUI.Controls;
using AtomUI.Controls.AsyncLoad;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public abstract partial class AbstractAutoComplete
{
    private enum QueryOrigin
    {
        None,
        Value,
        Edit,
        Complete,
        Open
    }

    private long _queryId;
    private bool _hasSubmittedOptions;
    private QueryOrigin _queryOrigin;
    private DispatcherTimer? _delayTimer;
    private AsyncSearchLoadCoordinator<string?, CompleteOptionsLoadResult>? _asyncLoadCoordinator;

    private static bool IsValidDelay(TimeSpan value) => value >= TimeSpan.Zero && value.TotalMilliseconds <= uint.MaxValue - 1;

    private void CancelQuery()
    {
        _queryId++;
        _queryOrigin = QueryOrigin.None;
        _hasSubmittedOptions = false;
        if (_delayTimer != null)
        {
            _delayTimer.Stop();
            _delayTimer.Tick -= HandleDebounce;
            _delayTimer = null;
        }
        _asyncLoadCoordinator?.Cancel();
        IsLoading = false;
    }

    private void StartQuery(QueryOrigin origin, string? value)
    {
        CancelQuery();
        var request = _queryId;
        if (!CanOpen() || !this.IsAttachedToVisualTree() || InputBox is AbstractTextInput { IsComposing: true } ||
            (value?.Length ?? 0) < MinQueryLength)
        {
            FilterValue = string.Empty;
            ClearView();
            ApplyPopupRequest(false);
            return;
        }
        _queryOrigin = origin;
        FilterValue = value ?? string.Empty;
        if (request != _queryId)
        {
            return;
        }
        IsLoading = true;
        if (request != _queryId)
        {
            return;
        }
        if (QueryDelay > TimeSpan.Zero)
        {
            _delayTimer = new DispatcherTimer { Interval = QueryDelay };
            _delayTimer.Tick += HandleDebounce;
            _delayTimer.Start();
        }
        else
        {
            Populate(request);
        }
    }

    private void HandleDebounce(object? sender, EventArgs e)
    {
        if (_delayTimer != null && ReferenceEquals(sender, _delayTimer))
        {
            _delayTimer.Stop();
            _delayTimer.Tick -= HandleDebounce;
            _delayTimer = null;
            Populate(_queryId);
        }
    }

    private void Populate(long request)
    {
        if (OptionsAsyncLoader is { } loader)
        {
            _ = PopulateAsync(request, FilterValue,
                (text, token) => loader.LoadAsync(text, token).WaitAsync(token));
            return;
        }
        var pending = false;
        try
        {
            var args = new CompletePopulatingEventArgs(FilterValue);
            NotifyPopulating(args);
            if (request != _queryId)
            {
                return;
            }
            if (args.Options is { } options)
            {
                _hasSubmittedOptions = true;
                PublishView(request, options);
                return;
            }
            if (args.PendingOptions is { } task)
            {
                _hasSubmittedOptions = true;
                pending = true;
                _ = PopulateAsync(request, FilterValue, async (_, token) =>
                    new CompleteOptionsLoadResult { Data = await task.WaitAsync(token) });
                return;
            }
            if (args.Cancel)
            {
                CancelQuery();
                ClearView();
                ApplyPopupRequest(false);
                return;
            }
            PublishLocal(request);
        }
        finally
        {
            if (!pending && request == _queryId)
            {
                IsLoading = false;
            }
        }
    }

    private async Task PopulateAsync(long request, string? query,
                                    Func<string?, CancellationToken, Task<CompleteOptionsLoadResult>> load)
    {
        _asyncLoadCoordinator ??= new();
        _asyncLoadCoordinator.Timeout = QueryTimeout;
        var outcome = await _asyncLoadCoordinator.LoadAsync(query, load);
        if (request != _queryId || outcome.IsSkipped)
        {
            return;
        }
        var result = outcome.Result ?? new CompleteOptionsLoadResult
        {
            StatusCode = outcome.Status switch
            {
                AsyncLoadStatus.TimedOut => RpcStatusCode.Timeout,
                AsyncLoadStatus.Cancelled => RpcStatusCode.Cancelled,
                _ => RpcStatusCode.Unknown
            },
            UserFriendlyMessage = outcome.Error?.Message
        };
        IsLoading = false;
        if (request != _queryId)
        {
            return;
        }
        OptionsLoaded?.Invoke(this, new CompleteOptionsLoadedEventArgs(query, result));
        if (request != _queryId)
        {
            return;
        }
        if (!result.IsSuccess)
        {
            ClearView();
            ApplyPopupRequest(false);
            return;
        }

        // The service owns matching and ranking. A local header filter would discard valid results.
        var rows = result.Data;
        if (rows == null || rows.Count == 0)
        {
            PublishView(request, Array.Empty<IAutoCompleteOption>());
        }
        else if (_view != null && _view.SequenceEqual(rows, ReferenceEqualityComparer.Instance))
        {
            PublishView(request, _view);
        }
        else
        {
            PublishView(request, Array.AsReadOnly(rows.ToArray()));
        }
    }
}
