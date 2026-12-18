using System.ComponentModel;
using System.Runtime.ExceptionServices;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

public partial class Dialog
{
    private volatile DialogSession? _session;
    private long _intentGeneration;

    static Dialog()
    {
        IsHitTestVisibleProperty.OverrideDefaultValue<Dialog>(false);
    }

    /// <summary>
    /// Creates a closed modal dialog.
    /// </summary>
    public Dialog()
    {
        SetCurrentValue(EffectiveMinimizableProperty, !IsModal && IsMinimizable);
    }

    internal async ValueTask<bool> EvaluateSessionCloseAsync(
        DialogCloseRequest request,
        CancellationToken cancellationToken)
    {
        var closingArgs = new CancelEventArgs();
        Closing?.Invoke(this, closingArgs);
        if (request.IsForced)
        {
            return true;
        }

        if (closingArgs.Cancel)
        {
            return false;
        }

        if (BeforeCloseAsync is null)
        {
            return true;
        }

        var context = new DialogClosingContext(
            this,
            request.Result,
            request.Reason,
            request.SourceButton,
            cancellationToken);
        return await BeforeCloseAsync(context);
    }

    /// <summary>
    /// Opens the dialog and completes when the dialog has closed, after the <see cref="Closed" /> event. The
    /// result of the close is then in <see cref="Result" /> and the dialog can be opened again. The method can be
    /// called from any thread. An exception thrown by an <see cref="Opened" />, <see cref="Accepted" />,
    /// <see cref="Rejected" />, <see cref="Finished" /> or <see cref="Closed" /> handler is thrown by the returned
    /// task, after the dialog has closed.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels the session: the dialog is closed as a forced close with a <see langword="null" /> result, and the
    /// returned task ends canceled.
    /// </param>
    /// <returns>
    /// The committed result of this session, even if a handler changes <see cref="Result" /> after the close.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// The dialog has an active session or the placement target cannot be resolved to a top level.
    /// In the latter case <see cref="IsOpen" /> is reset to <see langword="false" />.
    /// </exception>
    public Task<DialogResult> OpenAsync(CancellationToken cancellationToken = default)
    {
        return OpenCoreAsync(cancellationToken, null);
    }

    private async Task<DialogResult> OpenCoreAsync(CancellationToken cancellationToken, Predicate<object>? acceptsResult)
    {
        if (!Dispatcher.CheckAccess())
        {
            return await Dispatcher.InvokeAsync(() => OpenCoreAsync(cancellationToken, acceptsResult));
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (_session is { State: not DialogSessionState.Closed })
        {
            throw new InvalidOperationException("Dialog.OpenAsync cannot start a second active session.");
        }

        if (!IsOpen)
        {
            SetCurrentValue(IsOpenProperty, true);
        }

        if (!IsOpen || CreateSession(cancellationToken, acceptsResult) is not { } session)
        {
            SetCurrentValue(IsOpenProperty, false);
            throw new InvalidOperationException(
                "Dialog.OpenAsync requires an attached placement target or an attached Dialog control.");
        }

        return await RunSessionAsync(session);
    }

    /// <summary>
    /// Requests the dialog to close with <see cref="DialogCode.Accepted" /> as the result. The request raises
    /// <see cref="Closing" /> and then consults <see cref="BeforeCloseAsync" />; either can keep the dialog open.
    /// The request has no effect unless the dialog is open.
    /// </summary>
    public void Accept()
    {
        RequestClose(new DialogCloseRequest(null, DialogCloseReason.Accepted, null));
    }

    /// <summary>
    /// Requests the dialog to close with <see cref="DialogCode.Rejected" /> as the result. The request raises
    /// <see cref="Closing" /> and then consults <see cref="BeforeCloseAsync" />; either can keep the dialog open.
    /// The request has no effect unless the dialog is open.
    /// </summary>
    public void Reject()
    {
        RequestClose(new DialogCloseRequest(null, DialogCloseReason.Rejected, null));
    }

    /// <summary>
    /// Requests the dialog to close with <paramref name="dialogResult" /> as the result. The request raises
    /// <see cref="Closing" /> and then consults <see cref="BeforeCloseAsync" />; either can keep the dialog open.
    /// The request has no effect unless the dialog is open.
    /// </summary>
    /// <param name="dialogResult">
    /// The value the dialog closes with.
    /// </param>
    /// <exception cref="ArgumentException">
    /// The value is incompatible with the active typed session.
    /// </exception>
    public void Done(object? dialogResult)
    {
        RequestClose(new DialogCloseRequest(dialogResult, DialogCloseReason.Programmatic, null));
    }

    /// <summary>
    /// Requests the dialog to close with the current value of <see cref="Result" /> as the result. The request
    /// raises <see cref="Closing" /> and then consults <see cref="BeforeCloseAsync" />; either can keep the dialog
    /// open. When called from another thread, the result is read on the UI thread.
    /// </summary>
    public void Done()
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.Post(Done, DispatcherPriority.Normal);
            return;
        }

        Done(Result);
    }

    /// <summary>
    /// Opens a session and returns its committed close reason and typed value after the host has closed.
    /// </summary>
    /// <typeparam name="T">
    /// The expected type of a submitted value.
    /// </typeparam>
    /// <param name="cancellationToken">
    /// Cancels the session and the returned task.
    /// </param>
    /// <returns>
    /// The session outcome, with the default of <typeparamref name="T" /> for an absent value.
    /// </returns>
    public async Task<DialogResult<T>> OpenAsync<T>(CancellationToken cancellationToken = default)
    {
        var result = await OpenCoreAsync(cancellationToken, static value => value is T);
        return new DialogResult<T>(result.Reason, result.Value is null ? default : (T)result.Value);
    }

    /// <inheritdoc />
    public void AcceptWithResult<T>(T value)
    {
        RequestClose(new DialogCloseRequest(value, DialogCloseReason.Accepted, null));
    }

    /// <inheritdoc />
    public void RejectWithResult<T>(T value)
    {
        RequestClose(new DialogCloseRequest(value, DialogCloseReason.Rejected, null));
    }

    private void ScheduleOpenChange()
    {
        // A queued binding change belongs to the intent that posted it. In particular, the
        // IsOpen change made by OpenAsync must never cancel a close started from Opened.
        var generation = ++_intentGeneration;
        Dispatcher.Post(() => ApplyOpenChangeAsync(generation), DispatcherPriority.Normal);
    }

    private async void ApplyOpenChangeAsync(long generation)
    {
        if (generation != _intentGeneration)
        {
            return;
        }

        try
        {
            if (IsOpen)
            {
                if (_session is null && CreateSession(CancellationToken.None) is { } session)
                {
                    await RunSessionAsync(session);
                }
                else
                {
                    _session?.CancelPendingClose();
                }
            }
            else if (_session is { State: DialogSessionState.Opening } opening)
            {
                await opening.ForceCloseAsync(DialogCloseReason.Programmatic);
            }
            else if (_session is { State: DialogSessionState.Open } open)
            {
                await ObserveCloseRequestAsync(open,
                    new DialogCloseRequest(Result, DialogCloseReason.Programmatic, null));
            }
        }
        catch (Exception ex)
        {
            ReportUnhandledException(ex);
        }
    }

    private DialogSession? CreateSession(
        CancellationToken cancellationToken,
        Predicate<object>? acceptsResult = null)
    {
        var placementTarget = OverlayLayerResolver.TryResolvePlacementTarget(this, PlacementTarget);
        if (placementTarget is null || TopLevel.GetTopLevel(placementTarget) is not { } topLevel)
        {
            return null;
        }

        var hostType = ResolveDialogHostType(DialogHostType);
        IDialogPresenter presenter = hostType == DialogHostType.Window
            ? new WindowDialogPresenter(this, topLevel, placementTarget)
            : new OverlayDialogPresenter(this, placementTarget);
        return new DialogSession(
            this,
            presenter,
            cancellationToken,
            placementTarget,
            topLevel as Avalonia.Controls.Window,
            acceptsResult);
    }

    private async Task<DialogResult> RunSessionAsync(DialogSession session)
    {
        _session = session;
        var generation = ++_intentGeneration;
        try
        {
            return await session.RunAsync();
        }
        catch
        {
            if (_intentGeneration == generation && IsOpen)
            {
                SetCurrentValue(IsOpenProperty, false);
            }
            throw;
        }
        finally
        {
            // A Closed handler may already have started the next session.
            if (ReferenceEquals(_session, session))
            {
                _session = null;
                if (IsOpen)
                {
                    ScheduleOpenChange();
                }
            }
        }
    }

    private static DialogHostType ResolveDialogHostType(DialogHostType requestedHostType)
    {
        return requestedHostType == DialogHostType.Window && !RuntimePlatform.Features.SupportsNativeWindow
            ? DialogHostType.Overlay
            : requestedHostType;
    }

    private void RequestClose(DialogCloseRequest request)
    {
        var session = _session;
        if (session is null)
        {
            return;
        }

        if (!session.AcceptsResult(request.Value))
        {
            throw new ArgumentException("The submitted value does not match the active dialog result type.");
        }

        if (!Dispatcher.CheckAccess())
        {
            // A later session must not receive a submission posted for this one.
            Dispatcher.Post(() => _ = ObserveCloseRequestAsync(session, request), DispatcherPriority.Normal);
            return;
        }

        _ = ObserveCloseRequestAsync(session, request);
    }

    private static async Task ObserveCloseRequestAsync(DialogSession session, DialogCloseRequest request)
    {
        try
        {
            await session.RequestCloseAsync(request);
        }
        catch (Exception ex)
        {
            if (!session.Completion.IsCompleted)
            {
                ReportUnhandledException(ex);
            }
        }
    }

    internal static void ReportUnhandledException(Exception exception)
    {
        Dispatcher.UIThread.Post(() => ExceptionDispatchInfo.Capture(exception).Throw());
    }

    internal void NotifySessionOpened()
    {
        Opened?.Invoke(this, EventArgs.Empty);
    }

    internal void NotifySessionCloseVetoed()
    {
        if (!IsOpen)
        {
            SetCurrentValue(IsOpenProperty, true);
        }
    }

    internal void NotifySessionCloseCommitted(DialogCloseRequest request)
    {
        Exception? firstException = null;
        try
        {
            if (IsOpen)
            {
                SetCurrentValue(IsOpenProperty, false);
            }
        }
        catch (Exception ex)
        {
            firstException = ex;
        }

        try
        {
            if (request.Reason == DialogCloseReason.Accepted)
            {
                Accepted?.Invoke(this, EventArgs.Empty);
            }
            else if (request.Reason == DialogCloseReason.Rejected)
            {
                Rejected?.Invoke(this, EventArgs.Empty);
            }
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        try
        {
            Finished?.Invoke(this, new DialogFinishedEventArgs(request.Result));
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        if (firstException is not null)
        {
            ExceptionDispatchInfo.Capture(firstException).Throw();
        }
    }

    internal void NotifySessionClosed()
    {
        Exception? firstException = null;
        try
        {
            if (DataContext is IDialogAwareDataContext dialogAwareDataContext)
            {
                dialogAwareDataContext.NotifyClosed();
            }
        }
        catch (Exception ex)
        {
            firstException = ex;
        }

        try
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        if (firstException is not null)
        {
            ExceptionDispatchInfo.Capture(firstException).Throw();
        }
    }

    /// <summary>
    /// Schedules a change to <see cref="IsOpen" />. Recomputes <see cref="EffectiveMinimizable" /> when
    /// <see cref="IsModal" /> or <see cref="IsMinimizable" /> changes, and notifies the previous and the new data
    /// context, when they implement <see cref="IDialogAwareDataContext" />, when <c>DataContext</c> changes.
    /// Call the base member first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty)
        {
            ScheduleOpenChange();
        }
        else if (change.Property == IsModalProperty || change.Property == IsMinimizableProperty)
        {
            SetCurrentValue(EffectiveMinimizableProperty, !IsModal && IsMinimizable);
        }
        else if (change.Property == DataContextProperty)
        {
            if (change.OldValue is IDialogAwareDataContext oldDataContext)
            {
                oldDataContext.NotifyDetachedFromDialog();
            }

            if (change.NewValue is IDialogAwareDataContext newDataContext)
            {
                newDataContext.NotifyAttachedToDialog(this);
            }
        }
    }

    /// <summary>
    /// Called when the dialog is attached to a visual tree. When <see cref="IsOpen" /> is set and no session
    /// exists, it posts the reconciliation that starts the session, so that an open request made before the dialog
    /// was attached is carried out once the dialog is attached. Call the base member first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (IsOpen && _session is null)
        {
            ScheduleOpenChange();
        }
    }

    /// <summary>
    /// Called when the dialog is detached from a visual tree. When a session exists, it requests a forced close
    /// with a <see langword="null" /> result and the reason
    /// <see cref="DialogCloseReason.PlacementTargetDetached" />, which <see cref="Closing" /> handlers cannot veto.
    /// Call the base member first.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (_session is not null)
        {
            _ = ObserveCloseRequestAsync(
                _session,
                new DialogCloseRequest(
                    null,
                    DialogCloseReason.PlacementTargetDetached,
                    null,
                    IsForced: true));
        }
    }

    internal Point CalculatePlacementOffset(Size hostSize, Size ownerSize)
    {
        var x = CalculateHorizontalPlacementOffset(hostSize, ownerSize) + OffsetX;
        var y = CalculateVerticalPlacementOffset(hostSize, ownerSize) + OffsetY;
        return new Point(x, y);
    }

    private double CalculateHorizontalPlacementOffset(Size hostSize, Size ownerSize)
    {
        return HorizontalStartupLocation switch
        {
            DialogHorizontalAnchor.Left   => 0,
            DialogHorizontalAnchor.Center => Math.Max((ownerSize.Width - hostSize.Width) / 2, 0),
            DialogHorizontalAnchor.Right  => Math.Max(ownerSize.Width - hostSize.Width, 0),
            _                             => HorizontalOffset?.Resolve(ownerSize.Width) ?? 0
        };
    }

    private double CalculateVerticalPlacementOffset(Size hostSize, Size ownerSize)
    {
        return VerticalStartupLocation switch
        {
            DialogVerticalAnchor.Top    => 0,
            DialogVerticalAnchor.Center => Math.Max((ownerSize.Height - hostSize.Height) / 2, 0),
            DialogVerticalAnchor.Bottom => Math.Max(ownerSize.Height - hostSize.Height, 0),
            _                           => VerticalOffset?.Resolve(ownerSize.Height) ?? 0
        };
    }

    internal bool NotifySurfaceButtonClicked(DialogButton button)
    {
        var buttonClickedArgs = new DialogButtonClickedEventArgs(button);
        ButtonClicked?.Invoke(this, buttonClickedArgs);
        return !buttonClickedArgs.Handled;
    }

}
