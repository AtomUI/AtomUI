using AtomUI.Controls;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class Select
{
    private sealed class OptionsRequest(ISelectOptionsAsyncLoader loader, object? context) : IDisposable
    {
        public ISelectOptionsAsyncLoader Loader { get; } = loader;
        public object? Context { get; } = context;
        public CancellationTokenSource Cancellation { get; } = new();
        public SelectOptionsLoadResult? Result { get; set; }

        public void Dispose() => Cancellation.Dispose();
    }

    private OptionsRequest? _optionsRequest;
    private bool _asyncOptionsLoaded;

    private bool IsOpeningAllowedAfterInitialLoad => Options.Count > 0 || IsEffectiveFilterEnabled || Populating is not null;

    private bool CoerceOpenRequest(bool requested)
    {
        if (!requested)
        {
            InvalidateOptionsRequest();
            return false;
        }
        if (OptionsProvider is not null || OptionsLoader is not { } loader)
        {
            return true;
        }
        if (!this.IsAttachedToVisualTree())
        {
            return false;
        }
        if (_asyncOptionsLoaded)
        {
            return IsOpeningAllowedAfterInitialLoad;
        }
        if (_optionsRequest is null)
        {
            var request = new OptionsRequest(loader, OptionsAsyncLoadContext);
            _optionsRequest = request;
            // Coercion retains the requested true value. Invoke user code after the property system has
            // stored it; only a successful current request may make the popup effectively open.
            Dispatcher.Post(() => _ = LoadOptionsAsync(request));
        }
        return false;
    }

    private bool IsCommittingOptions(object? source) =>
        _optionsRequest?.Result is { IsSuccess: true } result && ReferenceEquals(result.Data, source);

    private void CancelPendingOptionsLoad()
    {
        if (_optionsRequest is not null)
        {
            RestoreDropDownState(false);
        }
    }

    private void InvalidateOptionsRequest()
    {
        if (_optionsRequest is { } request)
        {
            _optionsRequest = null;
            try
            {
                IsLoading = false;
            }
            finally
            {
                request.Cancellation.Cancel();
            }
        }
    }

    private async Task LoadOptionsAsync(OptionsRequest request)
    {
        using (request)
        {
            if (!ReferenceEquals(_optionsRequest, request))
            {
                return;
            }
            var token = request.Cancellation.Token;
            SelectOptionsLoadResult result;
            try
            {
                if (QueryTimeout > TimeSpan.Zero)
                {
                    request.Cancellation.CancelAfter(QueryTimeout);
                }
                var loading = new SelectOptionsLoadingEventArgs(request.Context);
                NotifyOptionsLoading(loading);
                if (!ReferenceEquals(_optionsRequest, request))
                {
                    return;
                }
                if (loading.Cancel)
                {
                    CancelPendingOptionsLoad();
                    return;
                }
                token.ThrowIfCancellationRequested();
                result = await request.Loader.LoadAsync(request.Context, token).WaitAsync(token).ConfigureAwait(false)
                         ?? new SelectOptionsLoadResult { StatusCode = RpcStatusCode.Unknown };
                token.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException)
            {
                result = new SelectOptionsLoadResult
                {
                    StatusCode = token.IsCancellationRequested ? RpcStatusCode.Timeout : RpcStatusCode.Cancelled
                };
            }
            catch (Exception error)
            {
                result = new SelectOptionsLoadResult { StatusCode = RpcStatusCode.Unknown, UserFriendlyMessage = error.Message };
            }

            await Dispatcher.InvokeAsync(() => CompleteOptionsRequest(request, result));
        }
    }

    private void CompleteOptionsRequest(OptionsRequest request, SelectOptionsLoadResult result)
    {
        if (!ReferenceEquals(_optionsRequest, request))
        {
            return;
        }
        try
        {
            if (result.IsSuccess)
            {
                request.Result = result;
                SetCurrentValue(OptionsSourceProperty, result.Data);
                if (!ReferenceEquals(_optionsRequest, request))
                {
                    return;
                }
            }

            IsLoading = false;
            if (ReferenceEquals(_optionsRequest, request))
            {
                NotifyOptionsLoaded(new SelectOptionsLoadedEventArgs(request.Context, result));
            }
            if (!ReferenceEquals(_optionsRequest, request))
            {
                return;
            }

            _asyncOptionsLoaded = result.IsSuccess;
            _optionsRequest = null;
            if (result.IsSuccess && IsOpeningAllowedAfterInitialLoad)
            {
                CoerceValue(IsDropDownOpenProperty);
            }
            else
            {
                RestoreDropDownState(false);
            }
        }
        finally
        {
            if (ReferenceEquals(_optionsRequest, request))
            {
                CancelPendingOptionsLoad();
            }
        }
    }
}
