using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

using AvaloniaWindow = Avalonia.Controls.Window;

namespace AtomUI.Desktop.Controls;

internal enum DialogSessionState
{
    Created,
    Opening,
    Open,
    ClosePending,
    Closing,
    Closed
}

internal readonly record struct DialogCloseRequest(
    object? Value,
    DialogCloseReason Reason,
    DialogButton? SourceButton,
    bool IsForced = false,
    bool IsUserInitiated = false)
{
    // Result and static show methods retain the status code when the caller supplied no business value.
    internal object? Result => Value ?? DialogResult.GetCode(Reason);
}

internal sealed class DialogSession : IAsyncDisposable
{
    private readonly Dialog _dialog;
    private readonly Predicate<object>? _acceptsResult;
    private readonly IDialogPresenter _presenter;
    private readonly CancellationToken _cancellationToken;
    private readonly CancellationTokenSource _lifetimeCancellationSource;
    private readonly Control? _placementTarget;
    private readonly AvaloniaWindow? _ownerWindow;
    private readonly TaskCompletionSource<DialogResult> _completionSource =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private CancellationTokenSource? _pendingCloseCancellationSource;
    private IInputElement? _previousFocus;

    internal DialogSessionState State { get; private set; } = DialogSessionState.Created;

    internal Task<DialogResult> Completion => _completionSource.Task;

    internal IDialogPresenter Presenter => _presenter;

    internal DialogSession(
        Dialog dialog,
        IDialogPresenter presenter,
        CancellationToken cancellationToken,
        Control? placementTarget = null,
        AvaloniaWindow? ownerWindow = null,
        Predicate<object>? acceptsResult = null)
    {
        _acceptsResult     = acceptsResult;
        _dialog            = dialog;
        _presenter         = presenter;
        _cancellationToken = cancellationToken;
        _placementTarget   = placementTarget;
        _ownerWindow       = ownerWindow;
        _lifetimeCancellationSource = cancellationToken.CanBeCanceled
            ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
            : new CancellationTokenSource();
        _presenter.CloseRequested += HandlePresenterCloseRequested;
        if (_placementTarget is not null)
        {
            _placementTarget.DetachedFromVisualTree += HandlePlacementTargetDetached;
        }

        if (_ownerWindow is not null)
        {
            _ownerWindow.Closed += HandleOwnerClosed;
        }
    }

    internal async Task<DialogResult> RunAsync()
    {
        if (State != DialogSessionState.Created)
        {
            throw new InvalidOperationException("A dialog session can only be run once.");
        }

        _previousFocus = _ownerWindow?.FocusManager.GetFocusedElement() ??
                         (_placementTarget is null
                             ? null
                             : _placementTarget.GetOwningTopLevel()?.FocusManager.GetFocusedElement());
        State = DialogSessionState.Opening;
        try
        {
            await _presenter.ShowAsync(_lifetimeCancellationSource.Token);
            if (State == DialogSessionState.Opening)
            {
                _presenter.FocusScope.Focus();
            }
        }
        catch (OperationCanceledException) when (State is DialogSessionState.Closing or DialogSessionState.Closed)
        {
            return await Completion;
        }
        catch (OperationCanceledException) when (_cancellationToken.IsCancellationRequested)
        {
            await ForceCloseCoreAsync(AbortedRequest, canceledToken: _cancellationToken);
            return await Completion;
        }
        catch (Exception ex)
        {
            await ForceCloseCoreAsync(AbortedRequest, ex);
            return await Completion;
        }

        if (State != DialogSessionState.Opening)
        {
            return await Completion;
        }

        State = DialogSessionState.Open;
        try
        {
            _dialog.NotifySessionOpened();
        }
        catch (Exception ex)
        {
            await ForceCloseCoreAsync(AbortedRequest, ex);
            return await Completion;
        }

        try
        {
            return await Completion.WaitAsync(_cancellationToken);
        }
        catch (OperationCanceledException) when (_cancellationToken.IsCancellationRequested && !Completion.IsCompleted)
        {
            await ForceCloseCoreAsync(AbortedRequest, canceledToken: _cancellationToken);
        }

        return await Completion;
    }

    internal bool AcceptsResult(object? value) => value is null || _acceptsResult is null || _acceptsResult(value);

    internal async ValueTask RequestCloseAsync(DialogCloseRequest request)
    {
        if (request.IsForced)
        {
            await ForceCloseCoreAsync(request);
            return;
        }

        if (request.IsUserInitiated && _dialog.IsConfirmLoading)
        {
            return;
        }

        if (State != DialogSessionState.Open)
        {
            return;
        }

        // Host close and IsOpen changes reuse Result, which can still contain a previous
        // session's value. Only carry it forward when it is valid for the current session.
        if (!AcceptsResult(request.Value))
        {
            request = request with { Value = null };
        }

        using var closeCancellationSource =
            CancellationTokenSource.CreateLinkedTokenSource(_lifetimeCancellationSource.Token);
        _pendingCloseCancellationSource = closeCancellationSource;
        State = DialogSessionState.ClosePending;
        bool shouldClose;
        try
        {
            shouldClose = await _dialog.EvaluateSessionCloseAsync(request, closeCancellationSource.Token);
        }
        catch (OperationCanceledException) when (
            closeCancellationSource.IsCancellationRequested &&
            !ReferenceEquals(_pendingCloseCancellationSource, closeCancellationSource))
        {
            return;
        }
        catch
        {
            if (ReferenceEquals(_pendingCloseCancellationSource, closeCancellationSource))
            {
                _pendingCloseCancellationSource = null;
                State                           = DialogSessionState.Open;
                _dialog.NotifySessionCloseVetoed();
            }

            throw;
        }

        if (!ReferenceEquals(_pendingCloseCancellationSource, closeCancellationSource))
        {
            return;
        }

        _pendingCloseCancellationSource = null;
        if (!shouldClose)
        {
            State = DialogSessionState.Open;
            _dialog.NotifySessionCloseVetoed();
            return;
        }

        await CompleteCloseAsync(request, BeginClosing());
    }

    private static DialogCloseRequest AbortedRequest =>
        new(null, DialogCloseReason.Programmatic, null, IsForced: true);

    private async ValueTask ForceCloseCoreAsync(
        DialogCloseRequest request,
        Exception? failure = null,
        CancellationToken? canceledToken = null)
    {
        // A cancellation during Finished or the exit motion cannot replace a committed result.
        if (State is DialogSessionState.Closing or DialogSessionState.Closed)
        {
            await Completion;
            return;
        }

        var closingException = BeginClosing();
        failure ??= closingException;
        try
        {
            await _dialog.EvaluateSessionCloseAsync(request, _lifetimeCancellationSource.Token);
        }
        catch (Exception ex)
        {
            failure ??= ex;
        }

        await CompleteCloseAsync(request, failure, canceledToken);
    }

    private Exception? BeginClosing()
    {
        var pendingCloseCancellationSource = _pendingCloseCancellationSource;
        _pendingCloseCancellationSource = null;
        State = DialogSessionState.Closing;
        Exception? firstException = null;
        try
        {
            pendingCloseCancellationSource?.Cancel();
        }
        catch (Exception ex)
        {
            firstException = ex;
        }

        try
        {
            _lifetimeCancellationSource.Cancel();
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        _presenter.CloseRequested -= HandlePresenterCloseRequested;
        if (_placementTarget is not null)
        {
            _placementTarget.DetachedFromVisualTree -= HandlePlacementTargetDetached;
        }

        if (_ownerWindow is not null)
        {
            _ownerWindow.Closed -= HandleOwnerClosed;
        }

        return firstException;
    }

    private async ValueTask CompleteCloseAsync(
        DialogCloseRequest request,
        Exception? lifecycleException,
        CancellationToken? canceledToken = null)
    {
        try
        {
            _dialog.SetCurrentValue(Dialog.ResultProperty, request.Result);
        }
        catch (Exception ex)
        {
            lifecycleException ??= ex;
        }

        try
        {
            _dialog.NotifySessionCloseCommitted(request);
        }
        catch (Exception ex)
        {
            lifecycleException ??= ex;
        }

        var closeException = await ClosePresenterAsync();
        lifecycleException ??= closeException;
        try
        {
            _dialog.NotifySessionClosed();
        }
        catch (Exception) when (lifecycleException is not null)
        {
        }
        catch (Exception ex)
        {
            lifecycleException = ex;
        }

        if (lifecycleException is not null)
        {
            _completionSource.TrySetException(lifecycleException);
            return;
        }

        if (canceledToken is { } cancellationToken)
        {
            _completionSource.TrySetCanceled(cancellationToken);
        }
        else
        {
            _completionSource.TrySetResult(new DialogResult(request.Reason, request.Value));
        }
    }

    private async ValueTask<Exception?> ClosePresenterAsync()
    {
        Exception? closeException = null;
        try
        {
            await _presenter.CloseAsync();
        }
        catch (Exception ex)
        {
            closeException = ex;
        }

        try
        {
            await _presenter.DisposeAsync();
        }
        catch (Exception) when (closeException is not null)
        {
            // Preserve the first failure after completing all teardown.
        }
        catch (Exception ex)
        {
            closeException = ex;
        }

        try
        {
            RestoreFocus();
        }
        catch (Exception) when (closeException is not null)
        {
            // Preserve the first failure after completing all teardown.
        }
        catch (Exception ex)
        {
            closeException = ex;
        }

        State = DialogSessionState.Closed;
        _lifetimeCancellationSource.Dispose();
        return closeException;
    }

    private void RestoreFocus()
    {
        var previousFocus = _previousFocus;
        _previousFocus = null;
        if (CanRestoreFocus(previousFocus) && previousFocus!.Focus())
        {
            return;
        }

        if (CanRestoreFocus(_placementTarget))
        {
            _placementTarget!.Focus();
        }
    }

    private static bool CanRestoreFocus(IInputElement? element)
    {
        return element is { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } &&
               (element is not Visual visual || visual.IsAttachedToVisualTree());
    }

    private async void HandlePresenterCloseRequested(
        object? sender,
        DialogPresenterCloseRequestedEventArgs e)
    {
        try
        {
            await RequestCloseAsync(new DialogCloseRequest(
                e.Result,
                e.Reason,
                e.SourceButton,
                IsUserInitiated: true));
        }
        catch (Exception ex)
        {
            if (!Completion.IsCompleted)
            {
                Dialog.ReportUnhandledException(ex);
            }
        }
    }

    private async void HandlePlacementTargetDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        await ForceCloseFromLifetimeEventAsync(DialogCloseReason.PlacementTargetDetached);
    }

    private async void HandleOwnerClosed(object? sender, EventArgs e)
    {
        await ForceCloseFromLifetimeEventAsync(DialogCloseReason.OwnerClosed);
    }

    private async ValueTask ForceCloseFromLifetimeEventAsync(DialogCloseReason reason)
    {
        try
        {
            await ForceCloseAsync(reason);
        }
        catch when (Completion.IsCompleted)
        {
            // The caller awaiting the session observes teardown failures.
        }
    }

    internal ValueTask ForceCloseAsync(DialogCloseReason reason)
    {
        return RequestCloseAsync(new DialogCloseRequest(null, reason, null, true));
    }

    internal void CancelPendingClose()
    {
        if (State == DialogSessionState.ClosePending)
        {
            var pendingCloseCancellationSource = _pendingCloseCancellationSource;
            _pendingCloseCancellationSource = null;
            State                           = DialogSessionState.Open;
            pendingCloseCancellationSource?.Cancel();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (State != DialogSessionState.Closed)
        {
            await ForceCloseAsync(DialogCloseReason.OwnerClosed);
        }
    }
}
