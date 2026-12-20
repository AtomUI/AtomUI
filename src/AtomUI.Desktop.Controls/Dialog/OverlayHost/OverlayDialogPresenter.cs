using System.Globalization;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Controls;
using AtomUI.Animations;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal sealed class OverlayDialogPresenter : ContentControl,
                                               IDialogPresenter
{
    #region 公共属性定义

    public IInputElement FocusScope => _surface;

    #endregion

    #region 公共事件定义

    public event EventHandler<DialogPresenterCloseRequestedEventArgs>? CloseRequested;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsModalProperty =
        Dialog.IsModalProperty.AddOwner<OverlayDialogPresenter>();

    internal static readonly StyledProperty<bool> IsMaskClosableProperty =
        Dialog.IsMaskClosableProperty.AddOwner<OverlayDialogPresenter>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        Dialog.IsMotionEnabledProperty.AddOwner<OverlayDialogPresenter>();


    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        AvaloniaProperty.Register<OverlayDialogPresenter, TimeSpan>(nameof(MotionDuration), DefaultMotionDuration);

    internal static readonly StyledProperty<TimeSpan> OpeningMotionDurationProperty =
        AvaloniaProperty.Register<OverlayDialogPresenter, TimeSpan>(nameof(OpeningMotionDuration), DefaultOpeningDuration);

    internal static readonly StyledProperty<bool> UseOwnerMotionDurationTokenResourcesProperty =
        AvaloniaProperty.Register<OverlayDialogPresenter, bool>(nameof(UseOwnerMotionDurationTokenResources));

    internal bool IsModal
    {
        get => GetValue(IsModalProperty);
        set => SetValue(IsModalProperty, value);
    }

    internal bool IsMaskClosable
    {
        get => GetValue(IsMaskClosableProperty);
        set => SetValue(IsMaskClosableProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal TimeSpan MotionDuration
    {
        get => _motionTimingTokens is not null && !IsSet(MotionDurationProperty)
            ? _themeMotionDuration : GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    internal TimeSpan OpeningMotionDuration
    {
        get => _motionTimingTokens is not null && !IsSet(OpeningMotionDurationProperty)
            ? _themeOpeningDuration : GetValue(OpeningMotionDurationProperty);
        set => SetValue(OpeningMotionDurationProperty, value);
    }

    internal bool UseOwnerMotionDurationTokenResources
    {
        get => GetValue(UseOwnerMotionDurationTokenResourcesProperty);
        set => SetValue(UseOwnerMotionDurationTokenResourcesProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void UpdateLayerBounds(Size layerSize)
    {
        if (layerSize.Width <= 0 || layerSize.Height <= 0)
        {
            return;
        }

        var visibleFrameBounds = ResolveOwnerBounds(layerSize);
        ApplyMaskBounds(layerSize);
        if (_surface.IsDialogMaximized)
        {
            ApplyMaximizedBounds(ResolveDialogBodyOwnerBounds(visibleFrameBounds));
            return;
        }

        var ownerBounds = ResolveDialogBodyOwnerBounds(visibleFrameBounds);
        ApplyNormalSurfaceSizeConstraints(ownerBounds);
        UpdateSurfacePlacement(ownerBounds);
    }

    internal bool TryHandleShortcut(Key key)
    {
        return _surface.TryHandleShortcut(key);
    }

    #endregion

    private static TimeSpan DefaultMotionDuration => TimeSpan.FromMilliseconds(200);
    private static TimeSpan DefaultOpeningDuration => TimeSpan.FromMilliseconds(300);

    private OwnerTokenSet? _motionTimingTokens;
    private TimeSpan _themeMotionDuration = DefaultMotionDuration;
    private TimeSpan _themeOpeningDuration = DefaultOpeningDuration;
    private readonly Dialog _dialog;
    private readonly Control _placementTarget;
    private readonly DialogSurface _surface;
    private readonly MatrixTransform _surfacePositionTransform = new();
    private readonly CompositeDisposable _bindings = new();
    private DialogOverlayLayer? _dialogLayer;
    private Control? _resourceOwner;
    private Window? _ownerWindow;
    private IDisposable? _drawnChromeOverlaySuppression;
    private bool _ownerIsWayland;
    private Border? _surfaceMotionRoot;
    private CompositeDisposable? _entryPreparation;
    private RelativePoint? _motionOrigin;
    private bool _closeRequested;
    private bool _presentationStarted;
    private OverlayDialogMask? _dialogMask;
    // A touch or pen press that activated this Dialog; its target is focused on release.
    private IPointer? _activationPointer;
    private CancellationTokenSource? _openingMotionCancellationSource;
    private Task? _showTask;
    private Task? _closeTask;
    private Task? _disposeTask;
    private Point? _dragPointerOffset;
    private Point _surfacePosition;
    private DialogSizeConstraints _normalSizeConstraints;
    private Rect? _resizeOriginBounds;
    // Normal Width/Height own each axis' sizing intent: NaN stays natural until explicitly sized.
    // Maximization temporarily replaces those inputs, so retain them rather than actual bounds.
    private Size? _restoreSize;
    private bool _isInitialSizeResolved;

    internal OverlayDialogPresenter(Dialog dialog, Control placementTarget)
    {
        _dialog = dialog;
        _placementTarget = placementTarget;
        _surface = new DialogSurface(dialog)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            RenderTransform = _surfacePositionTransform
        };
        _surface.Classes.Add("overlay-hosted");
        Content = _surface;

        // The presenter lives in a separate layer. No template has access to its owning dialog.
        _bindings.Add(Bind(IsModalProperty, dialog.GetObservable(Dialog.IsModalProperty)));
        _bindings.Add(Bind(IsMaskClosableProperty, dialog.GetObservable(Dialog.IsMaskClosableProperty)));
        _bindings.Add(Bind(IsMotionEnabledProperty, dialog.GetObservable(Dialog.IsMotionEnabledProperty)));
        dialog.PropertyChanged += HandleDialogPropertyChanged;
        _surface.CloseRequested += HandleSurfaceCloseRequested;
        _surface.HostCloseRequested += HandleHostCloseRequested;
        _surface.MaximizeRequested += HandleMaximizeRequested;
        _surface.RestoreRequested += HandleRestoreRequested;
        _surface.ResizeStarted += HandleResizeStarted;
        _surface.ResizeRequested += HandleResizeRequested;
        _surface.ResizeCompleted += HandleResizeCompleted;
        _surface.StructuralMinimumChanged += HandleStructuralMinimumChanged;
        _surface.HeaderPointerPressed += HandleHeaderPointerPressed;
        _surface.HeaderPointerMoved += HandleHeaderPointerMoved;
        _surface.HeaderPointerReleased += HandleHeaderPointerReleased;
        _surface.SizeChanged += HandleSurfaceSizeChanged;
        AddHandler(PointerPressedEvent, HandlePresenterPointerPressed, RoutingStrategies.Tunnel, true);
        AddHandler(PointerReleasedEvent, HandlePresenterPointerReleased, RoutingStrategies.Tunnel, true);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _surfaceMotionRoot = e.NameScope.Find<Border>("PART_SurfaceMotionRoot");
        _dialogMask = e.NameScope.Find<OverlayDialogMask>("PART_DialogMask");
    }

    public ValueTask ShowAsync(CancellationToken cancellationToken)
    {
        if (_showTask is null)
        {
            var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _showTask = completion.Task;
            _ = CompleteOperationAsync(completion, () => ShowCoreAsync(cancellationToken));
        }
        return new ValueTask(_showTask);
    }

    private async Task ShowCoreAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_dialogLayer is not null)
        {
            return;
        }

        var hasDialogScope = ((ILogical)_dialog).IsAttachedToLogicalTree;
        _resourceOwner = hasDialogScope ? _dialog : _placementTarget;
        ((ISetInheritanceParent)this).SetParent(_resourceOwner);
        _dialogLayer = DialogOverlayLayer.GetOrCreate(_placementTarget, _dialog.OverlayScope);
        // With an explicit OverlayScope the host has no window frame contract: the owning Window is not resolved,
        // so the presenter takes no part in the inset within the window frame and does not request drawn chrome
        // suppression. Without an explicit scope the previous behavior is kept: the owner window is still resolved
        // from the TopLevel of the placement target, independently of how the host layer is resolved.
        _ownerWindow = _dialog.OverlayScope is null
            ? TopLevel.GetTopLevel(_placementTarget) as Window
            : null;
        _ownerIsWayland = OperatingSystem.IsLinux() &&
                          _ownerWindow is { } ownerWindow &&
                          AbstractLinuxWindowChromeManager.IsWayland(ownerWindow);
        UpdateDrawnChromeOverlaySuppression();
        // Semantic part contract: when the owner is attached to the logical tree, the presenter is parented
        // logically to the Dialog. Only then can the Semantic Styles generated for the owner scope reach the
        // presenter subtree along the chain of logical ancestors. This must happen before layer.Children.Add,
        // because Panel does not overwrite a logical parent that was set explicitly; DrawerContainer.AttachToLayer
        // proceeds the same way. When the owner is not attached, the layer keeps ownership: the owner scoped styles
        // cannot be active then anyway, and this also leaves the Parent semantics of the presenter unchanged.
        // The condition is the same as for the inheritance parent set above.
        if (hasDialogScope)
        {
            ((ISetLogicalParent)this).SetParent(_dialog);
        }

        _resourceOwner.DetachedFromVisualTree += HandleResourceOwnerDetached;
        _dialogLayer.Add(this);
        _dialog.NotifyCrossRootsChanged();
        AttachOwnerGeometryBindings();
        UpdateLayerBounds(_dialogLayer.AvailableSize);
        ApplyTemplate();
        _surface.ApplyTemplate();
        UpdateLayerBounds(_dialogLayer.AvailableSize);
        if (IsMotionEnabled)
        {
            PrepareEntry();
        }
        await Dispatcher.UIThread.InvokeAsync(
            () => UpdateLayerBounds(_dialogLayer?.AvailableSize ?? default),
            DispatcherPriority.Loaded);
        _isInitialSizeResolved = true;
        if (_closeRequested)
        {
            ReleaseEntryPreparation();
            return;
        }
        cancellationToken.ThrowIfCancellationRequested();
        _motionOrigin = ResolveMotionOrigin();
        if (IsMotionEnabled && _surfaceMotionRoot is { } target)
        {
            var cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _openingMotionCancellationSource = cancellation;
            var preparation = _entryPreparation;
            _entryPreparation = null;
            try
            {
                Task<MotionResult>? surfacePlayback;
                Task<MotionResult>? maskPlayback = null;
                using var contentCache = !_closeRequested && IsModal && _dialogMask is not null
                    ? _ownerWindow?.AcquireContentCache(this) : null;
                try
                {
                    surfacePlayback = PlaySurfaceMotion(true, target, cancellation.Token);
                    if (!_closeRequested && IsModal && _dialogMask is { } mask)
                    {
                        maskPlayback = PlayMaskMotion(true, mask, cancellation.Token);
                    }
                }
                finally
                {
                    preparation?.Dispose();
                }
                if (!_closeRequested)
                {
                    _presentationStarted = true;
                }
                else
                {
                    cancellation.Cancel();
                }
                if (maskPlayback is not null)
                {
                    await (surfacePlayback is null ? (Task)maskPlayback : Task.WhenAll(surfacePlayback, maskPlayback));
                }
                if (surfacePlayback is not null && (await surfacePlayback).Outcome == MotionOutcome.NotReady && !_closeRequested)
                {
                    ResetMotionTargets();
                }
                if (!_closeRequested)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }
            finally
            {
                if (ReferenceEquals(_openingMotionCancellationSource, cancellation))
                {
                    _openingMotionCancellationSource = null;
                }
                cancellation.Dispose();
            }
        }
        else
        {
            ReleaseEntryPreparation();
            ResetMotionTargets();
            _presentationStarted = true;
        }
    }

    public ValueTask CloseAsync()
    {
        if (_closeTask is null)
        {
            var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _closeTask = completion.Task;
            _ = CompleteOperationAsync(completion, CloseCoreAsync);
        }
        return new ValueTask(_closeTask);
    }

    private async Task CloseCoreAsync()
    {
        _closeRequested = true;
        if (!_presentationStarted)
        {
            _surfaceMotionRoot?.SetCurrentValue(IsVisibleProperty, false);
            _dialogMask?.SetCurrentValue(IsVisibleProperty, false);
        }
        // Start the replacement before cancelling the old request. Core samples
        // the presented scale/opacity while the opening request still owns it.
        var closing = _presentationStarted && IsMotionEnabled && _dialogLayer is not null
            ? RunClosingMotionsAsync() : Task.CompletedTask;
        _openingMotionCancellationSource?.Cancel();
        if (_showTask is not null)
        {
            try
            {
                await _showTask;
            }
            catch
            {
                // The session observes show failure; close still tears down its own host.
            }
        }
        try
        {
            await closing;
        }
        finally
        {
            ReleaseEntryPreparation();
            ResetMotionTargets();
            _surface.Dispose();
            RemoveFromDialogLayer();
        }
    }

    private async Task RunClosingMotionsAsync()
    {
        if (_surfaceMotionRoot is not { } target)
        {
            return;
        }
        var surface = PlaySurfaceMotion(false, target);
        if (IsModal && _dialogMask is { } mask)
        {
            // While the full-window mask fades, composite the cached window content instead of re-rendering it.
            using var contentCache = _ownerWindow?.AcquireContentCache(this);
            if (PlayMaskMotion(false, mask) is { } masking)
            {
                await (surface is null ? (Task)masking : Task.WhenAll(surface, masking));
            }
            else if (surface is not null)
            {
                await surface;
            }
        }
        else if (surface is not null)
        {
            await surface;
        }
    }

    private static async Task CompleteOperationAsync(TaskCompletionSource completion, Func<Task> operation)
    {
        try
        {
            await operation();
            completion.TrySetResult();
        }
        catch (OperationCanceledException exception)
        {
            completion.TrySetCanceled(exception.CancellationToken);
        }
        catch (Exception exception)
        {
            completion.TrySetException(exception);
        }
    }

    private void PrepareEntry()
    {
        ReleaseEntryPreparation();
        var preparation = new CompositeDisposable();
        _entryPreparation = preparation;
        if (_surfaceMotionRoot is { } target)
        {
            preparation.Add(target.SetValue(OpacityProperty, 0, Avalonia.Data.BindingPriority.Animation) ?? Disposable.Empty);
        }
        if (!_closeRequested && _dialogMask is { } mask)
        {
            preparation.Add(mask.SetValue(OpacityProperty, 0, Avalonia.Data.BindingPriority.Animation) ?? Disposable.Empty);
        }
    }

    private void ReleaseEntryPreparation()
    {
        var preparation = _entryPreparation;
        _entryPreparation = null;
        preparation?.Dispose();
    }

    private void ResetMotionTargets()
    {
        if (_surfaceMotionRoot is { } target)
        {
            MotionPlayback.CancelAndReset(target);
        }
        if (_dialogMask is { } mask)
        {
            MotionPlayback.CancelAndReset(mask);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsModalProperty)
        {
            UpdateDrawnChromeOverlaySuppression();
        }
        else if (change.Property == UseOwnerMotionDurationTokenResourcesProperty)
        {
            UpdateMotionDurationTokenSubscription();
        }
        else if (change.Property == IsMotionEnabledProperty && !IsMotionEnabled)
        {
            ReleaseEntryPreparation();
            ResetMotionTargets();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_motionTimingTokens is null && UseOwnerMotionDurationTokenResources)
        {
            UpdateMotionDurationTokenSubscription();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _motionTimingTokens?.Dispose();
        _motionTimingTokens = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void UpdateMotionDurationTokenSubscription()
    {
        _motionTimingTokens?.Dispose();
        _motionTimingTokens = null;
        if (UseOwnerMotionDurationTokenResources && this.IsAttachedToVisualTree())
        {
            _motionTimingTokens = new OwnerTokenSet(this, 2, RefreshMotionDurations);
            _motionTimingTokens.SetKind(0, SharedTokenKey.MotionDurationMid);
            _motionTimingTokens.SetKind(1, SharedTokenKey.MotionDurationSlow);
            RefreshMotionDurations();
        }
    }

    private void RefreshMotionDurations()
    {
        _themeMotionDuration = ReadDuration(_motionTimingTokens?.GetValue(0), _themeMotionDuration, DefaultMotionDuration);
        _themeOpeningDuration = ReadDuration(_motionTimingTokens?.GetValue(1), _themeOpeningDuration, DefaultOpeningDuration);
    }

    private static TimeSpan ReadDuration(object? value, TimeSpan previous, TimeSpan fallback) => value switch
    {
        TimeSpan duration => duration,
        string text when TimeSpan.TryParse(text, CultureInfo.CurrentCulture, out var parsed) => parsed,
        _ when ReferenceEquals(value, BindingOperations.DoNothing) => previous,
        _ => fallback
    };

    public ValueTask DisposeAsync()
    {
        if (_disposeTask is null)
        {
            var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _disposeTask = completion.Task;
            _ = CompleteOperationAsync(completion, DisposeCoreAsync);
        }
        return new ValueTask(_disposeTask);
    }

    private async Task DisposeCoreAsync()
    {
        Exception? firstException = null;
        try
        {
            await CloseAsync();
        }
        catch (Exception ex)
        {
            firstException = ex;
        }

        _dialog.PropertyChanged -= HandleDialogPropertyChanged;
        _surface.CloseRequested -= HandleSurfaceCloseRequested;
        _surface.HostCloseRequested -= HandleHostCloseRequested;
        _surface.MaximizeRequested -= HandleMaximizeRequested;
        _surface.RestoreRequested -= HandleRestoreRequested;
        _surface.ResizeStarted -= HandleResizeStarted;
        _surface.ResizeRequested -= HandleResizeRequested;
        _surface.ResizeCompleted -= HandleResizeCompleted;
        _surface.StructuralMinimumChanged -= HandleStructuralMinimumChanged;
        _surface.HeaderPointerPressed -= HandleHeaderPointerPressed;
        _surface.HeaderPointerMoved -= HandleHeaderPointerMoved;
        _surface.HeaderPointerReleased -= HandleHeaderPointerReleased;
        _surface.SizeChanged -= HandleSurfaceSizeChanged;
        RemoveHandler(PointerPressedEvent, HandlePresenterPointerPressed);
        RemoveHandler(PointerReleasedEvent, HandlePresenterPointerReleased);
        try
        {
            _bindings.Dispose();
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        _openingMotionCancellationSource?.Dispose();
        _openingMotionCancellationSource = null;
        try
        {
            _surface.Dispose();
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        try
        {
            RemoveFromDialogLayer();
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        _dialogMask = null;
        Content = null;
        _ownerWindow = null;
        _ownerIsWayland = false;
        _surfaceMotionRoot = null;
        try
        {
            ((ISetInheritanceParent)this).SetParent(null);
        }
        catch (Exception ex)
        {
            firstException ??= ex;
        }

        if (firstException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(firstException).Throw();
        }
    }

    private void HandleResourceOwnerDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        // The layer can outlive its resource owner. Stop layout immediately even if the session
        // is already awaiting its exit motion and cannot accept another close request.
        RemoveFromDialogLayer();
    }

    private void RemoveFromDialogLayer()
    {
        ReleaseDrawnChromeOverlaySuppression();
        if (_dialogLayer is not { } dialogLayer)
        {
            return;
        }

        if (_resourceOwner is { } owner)
        {
            owner.DetachedFromVisualTree -= HandleResourceOwnerDetached;
            _resourceOwner = null;
        }
        dialogLayer.Remove(this);
        _dialogLayer = null;
        // Clear only the owner logical parent that this presenter set up itself, so that the ownership established
        // by the layer is not cleared by mistake.
        if (ReferenceEquals(((ILogical)this).LogicalParent, _dialog))
        {
            ((ISetLogicalParent)this).SetParent(null);
        }

        _dialog.NotifyCrossRootsChanged();
    }

    private void UpdateDrawnChromeOverlaySuppression()
    {
        if (_dialogLayer is not null && IsModal && _ownerWindow is { } window)
        {
            _drawnChromeOverlaySuppression ??= window.SuppressDrawnChromeOverlay();
            return;
        }

        ReleaseDrawnChromeOverlaySuppression();
    }

    private void ReleaseDrawnChromeOverlaySuppression()
    {
        _drawnChromeOverlaySuppression?.Dispose();
        _drawnChromeOverlaySuppression = null;
    }

    private void ApplyNormalSurfaceSizeConstraints(Rect ownerBounds)
    {
        ResolveNormalSurfaceSizeConstraints(ownerBounds);
        if (!_isInitialSizeResolved)
        {
            _surface.Width = ClampExplicitSize(
                _dialog.HostWidth,
                _normalSizeConstraints.MinWidth,
                _normalSizeConstraints.MaxWidth);
            _surface.Height = ClampExplicitSize(
                _dialog.HostHeight,
                _normalSizeConstraints.MinHeight,
                _normalSizeConstraints.MaxHeight);
            return;
        }

        ClampActualSurfaceGeometry(ownerBounds);
    }

    private void ResolveNormalSurfaceSizeConstraints(Rect ownerBounds)
    {
        _normalSizeConstraints = DialogSizeConstraints.Resolve(
            _surface.MeasureStructuralMinimum(),
            new Size(_dialog.HostMinWidth, _dialog.HostMinHeight),
            new Size(_dialog.HostMaxWidth, _dialog.HostMaxHeight),
            ownerBounds.Size);

        _surface.MinWidth = _normalSizeConstraints.MinWidth;
        _surface.MinHeight = _normalSizeConstraints.MinHeight;
        _surface.MaxWidth = _normalSizeConstraints.MaxWidth;
        _surface.MaxHeight = _normalSizeConstraints.MaxHeight;
    }

    private void ClampActualSurfaceGeometry(Rect ownerBounds)
    {
        var actualSize = ResolveActualSurfaceSize();
        if (actualSize.Width <= 0 || actualSize.Height <= 0)
        {
            ClampPendingExplicitSize();
            return;
        }

        var clampedSize = _normalSizeConstraints.Clamp(actualSize);
        // Owner-driven bounds correction is transient; OffsetX/Y retain the requested placement.
        var clampedPosition = ConstrainAndRoundSurfacePosition(ownerBounds, clampedSize, _surfacePosition);
        if (clampedSize == actualSize)
        {
            SetSurfacePosition(clampedPosition);
            return;
        }

        if (double.IsFinite(_surface.Width) && !MathUtils.AreClose(clampedSize.Width, actualSize.Width))
        {
            _surface.Width = clampedSize.Width;
        }

        if (double.IsFinite(_surface.Height) && !MathUtils.AreClose(clampedSize.Height, actualSize.Height))
        {
            _surface.Height = clampedSize.Height;
        }

        SetSurfacePosition(clampedPosition);
    }

    private void ClampPendingExplicitSize()
    {
        if (double.IsFinite(_surface.Width))
        {
            _surface.Width = Math.Clamp(
                _surface.Width,
                _normalSizeConstraints.MinWidth,
                _normalSizeConstraints.MaxWidth);
        }

        if (double.IsFinite(_surface.Height))
        {
            _surface.Height = Math.Clamp(
                _surface.Height,
                _normalSizeConstraints.MinHeight,
                _normalSizeConstraints.MaxHeight);
        }
    }

    private void ApplyMaximizedBounds(Rect ownerBounds)
    {
        _surface.MinWidth = 0;
        _surface.MinHeight = 0;
        _surface.MaxWidth = double.PositiveInfinity;
        _surface.MaxHeight = double.PositiveInfinity;
        _surface.Width = ownerBounds.Width;
        _surface.Height = ownerBounds.Height;
        SetSurfacePosition(ownerBounds.Position);
        // The surface theme drops the corner radius while IsDialogMaximized is set.
    }

    private void HandleDialogPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Dialog.HostWidthProperty)
        {
            HandleHostWidthChanged(_dialog.HostWidth);
        }
        else if (e.Property == Dialog.HostHeightProperty)
        {
            HandleHostHeightChanged(_dialog.HostHeight);
        }
        else if (e.Property == Dialog.HostMinWidthProperty || e.Property == Dialog.HostMaxWidthProperty ||
                 e.Property == Dialog.HostMinHeightProperty || e.Property == Dialog.HostMaxHeightProperty)
        {
            UpdateCurrentLayerBounds();
        }
    }

    private void UpdateCurrentLayerBounds()
    {
        var layerSize = _dialogLayer?.AvailableSize ?? Bounds.Size;
        UpdateLayerBounds(layerSize);
    }

    private void AttachOwnerGeometryBindings()
    {
        if (_ownerWindow is not { } window)
        {
            return;
        }

        _bindings.Add(window.GetObservable(Window.FrameShadowThicknessProperty)
                            .CombineLatest(
                                window.GetObservable(Window.VisibleFrameBorderThicknessProperty),
                                static (frameShadowThickness, visibleFrameBorderThickness) =>
                                    (frameShadowThickness, visibleFrameBorderThickness))
                            .DistinctUntilChanged()
                            .Subscribe(_ => UpdateCurrentLayerBounds()));
    }

    private void UpdateSurfacePlacement(Rect ownerBounds)
    {
        if (_surface.IsDialogMaximized)
        {
            return;
        }

        _surface.Measure(ownerBounds.Size);
        var surfaceSize = _surface.DesiredSize;
        var offset = _dialog.CalculatePlacementOffset(surfaceSize, ownerBounds.Size);
        var position = ConstrainAndRoundSurfacePosition(
            ownerBounds,
            surfaceSize,
            new Point(ownerBounds.X + offset.X, ownerBounds.Y + offset.Y));
        SetSurfacePosition(position);
    }

    private Rect ResolveOwnerBounds(Size layerSize)
    {
        return _ownerWindow is { } window
            ? WindowVisualLayerClip.CalculateClipBounds(layerSize, window.FrameShadowThickness)
            : new Rect(default, layerSize);
    }

    private Rect ResolveDialogBodyOwnerBounds(Rect visibleFrameBounds)
    {
        return _ownerWindow is { } window
            ? visibleFrameBounds.Deflate(window.VisibleFrameBorderThickness)
            : visibleFrameBounds;
    }

    private void ApplyMaskBounds(Size layerSize)
    {
        if (_dialogMask is null)
        {
            return;
        }

        var maskSize = _ownerIsWayland
            ? WindowVisualLayerClip.CalculateWaylandMaskSize(
                layerSize,
                TopLevel.GetTopLevel(this)?.RenderScaling ?? 1)
            : layerSize;

        _dialogMask.HorizontalAlignment = HorizontalAlignment.Left;
        _dialogMask.VerticalAlignment = VerticalAlignment.Top;
        _dialogMask.Width = maskSize.Width;
        _dialogMask.Height = maskSize.Height;
        _dialogMask.SetCurrentValue(MarginProperty, default(Thickness));
    }

    private static Point ConstrainSurfacePosition(Rect ownerBounds, Size surfaceSize, Point position)
    {
        return new Point(
            Math.Clamp(
                position.X,
                ownerBounds.X,
                Math.Max(ownerBounds.X, ownerBounds.Right - surfaceSize.Width)),
            Math.Clamp(
                position.Y,
                ownerBounds.Y,
                Math.Max(ownerBounds.Y, ownerBounds.Bottom - surfaceSize.Height)));
    }

    private Point ConstrainAndRoundSurfacePosition(Rect ownerBounds, Size surfaceSize, Point position)
    {
        var constrained = ConstrainSurfacePosition(ownerBounds, surfaceSize, position);
        if (!_surface.UseLayoutRounding)
        {
            return constrained;
        }

        var scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        var rounded = LayoutHelper.RoundLayoutPoint(constrained, scaling);
        return ConstrainSurfacePosition(ownerBounds, surfaceSize, rounded);
    }

    private void SetSurfacePosition(Point position)
    {
        if (_surfacePosition == position)
        {
            return;
        }

        _surfacePosition = position;
        _surfacePositionTransform.Matrix = Matrix.CreateTranslation(position.X, position.Y);
    }

    private Size ResolveActualSurfaceSize()
    {
        var boundsSize = _surface.Bounds.Size;
        var width = double.IsFinite(_surface.Width)
            ? _surface.Width
            : boundsSize.Width > 0
                ? boundsSize.Width
                : _surface.DesiredSize.Width;
        var height = double.IsFinite(_surface.Height)
            ? _surface.Height
            : boundsSize.Height > 0
                ? boundsSize.Height
                : _surface.DesiredSize.Height;
        return new Size(width, height);
    }

    private Rect ResolveActualSurfaceBounds()
    {
        return new Rect(_surfacePosition, ResolveActualSurfaceSize());
    }

    private void ApplyNormalSurfacePlacement(Rect ownerBounds, Size size, Point position)
    {
        SynchronizeDialogOffsets(ownerBounds, size, position);
        SetSurfacePosition(position);
    }

    private void SynchronizeDialogOffsets(Rect ownerBounds, Size surfaceSize, Point position)
    {
        var currentPlacement = _dialog.CalculatePlacementOffset(surfaceSize, ownerBounds.Size);
        var baseOffset = new Point(
            currentPlacement.X - _dialog.OffsetX,
            currentPlacement.Y - _dialog.OffsetY);
        _dialog.SetCurrentValue(
            Dialog.OffsetXProperty,
            position.X - ownerBounds.X - baseOffset.X);
        _dialog.SetCurrentValue(
            Dialog.OffsetYProperty,
            position.Y - ownerBounds.Y - baseOffset.Y);
    }

    private void HandleHostWidthChanged(double value)
    {
        if (!double.IsFinite(value))
        {
            return;
        }

        if (_surface.IsDialogMaximized && _restoreSize is { } restoreSize)
        {
            _restoreSize = new Size(Math.Max(0, value), restoreSize.Height);
            return;
        }

        ApplyRequestedSize(new Size(value, _surface.Height));
    }

    private void HandleHostHeightChanged(double value)
    {
        if (!double.IsFinite(value))
        {
            return;
        }

        if (_surface.IsDialogMaximized && _restoreSize is { } restoreSize)
        {
            _restoreSize = new Size(restoreSize.Width, Math.Max(0, value));
            return;
        }

        ApplyRequestedSize(new Size(_surface.Width, value));
    }

    private void ApplyRequestedSize(Size requestedSize)
    {
        if (_dialogLayer is null || !_isInitialSizeResolved)
        {
            return;
        }

        var ownerBounds = ResolveCurrentDialogBodyOwnerBounds();
        ResolveNormalSurfaceSizeConstraints(ownerBounds);
        _surface.Width = ClampExplicitSize(
            requestedSize.Width, _normalSizeConstraints.MinWidth, _normalSizeConstraints.MaxWidth);
        _surface.Height = ClampExplicitSize(
            requestedSize.Height, _normalSizeConstraints.MinHeight, _normalSizeConstraints.MaxHeight);
        // An explicit request may reflow the other natural axis before placement is resolved.
        _surface.Measure(ownerBounds.Size);
        var surfaceSize = _surface.DesiredSize;
        var position = ConstrainAndRoundSurfacePosition(ownerBounds, surfaceSize, _surfacePosition);
        ApplyNormalSurfacePlacement(ownerBounds, surfaceSize, position);
    }

    private Rect ResolveCurrentDialogBodyOwnerBounds()
    {
        var visibleFrameBounds = ResolveOwnerBounds(_dialogLayer?.AvailableSize ?? Bounds.Size);
        return ResolveDialogBodyOwnerBounds(visibleFrameBounds);
    }

    private void HandleStructuralMinimumChanged(object? sender, EventArgs e)
    {
        if (_dialogLayer is null || _surface.IsDialogMaximized)
        {
            return;
        }

        var ownerBounds = ResolveCurrentDialogBodyOwnerBounds();
        if (ownerBounds.Width <= 0 || ownerBounds.Height <= 0)
        {
            return;
        }

        ApplyNormalSurfaceSizeConstraints(ownerBounds);
    }

    private static double ClampExplicitSize(double value, double min, double max)
    {
        return double.IsFinite(value) ? Math.Clamp(value, min, max) : double.NaN;
    }

    private Task<MotionResult>? PlaySurfaceMotion(bool isOpening, Control target, CancellationToken cancellationToken = default)
    {
        var origin = _motionOrigin ?? ResolveMotionOrigin();
        var property = isOpening ? Dialog.OpenMotionProperty : Dialog.CloseMotionProperty;
        var slot = isOpening ? MotionSlot.DialogOpen : MotionSlot.DialogClose;
        var geometry = new PlacementMotionContext(default, false, false, target.FlowDirection,
            new Rect(target.Bounds.Size), default, false, _surface.CornerRadius.TopLeft,
            TriggerOrigin: origin.ToPixels(target.Bounds.Size));
        return ComponentMotionSelection.Play(ComponentMotionSelection.Resolve(_dialog, property, slot, _placementTarget), target, geometry,
            isOpening ? OpeningMotionDuration : MotionDuration, cancellationToken, _motionOrigin);
    }

    private Task<MotionResult>? PlayMaskMotion(bool opening, Control target, CancellationToken cancellationToken = default)
    {
        var slot = opening ? MotionSlot.OverlayMaskOpen : MotionSlot.OverlayMaskClose;
        var motion = ComponentMotionSelection.ResolveScoped(_dialog, slot, _placementTarget);
        return ComponentMotionSelection.Play(motion, target, default, opening ? OpeningMotionDuration : MotionDuration,
            cancellationToken);
    }

    private RelativePoint ResolveMotionOrigin()
    {
        if (_surfaceMotionRoot is not { } target || !target.IsArrangeValid)
        {
            return new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
        }
        if (_dialog.UsesPlacementTargetAsMotionAnchor)
        {
            var anchorCenter = new Point(_placementTarget.Bounds.Width / 2, _placementTarget.Bounds.Height / 2);
            if (_placementTarget.TranslatePoint(anchorCenter, target) is { } anchor)
            {
                return new RelativePoint(anchor, RelativeUnit.Absolute);
            }
        }
        var center = new Point(_surface.Bounds.Width / 2, _surface.Bounds.Height / 2);
        return _surface.TranslatePoint(center, target) is { } surfaceCenter
            ? new RelativePoint(surfaceCenter, RelativeUnit.Absolute)
            : new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
    }

    private void HandleSurfaceCloseRequested(object? sender, DialogSurfaceCloseRequestedEventArgs e)
    {
        // Pinning the dialog open intercepts only the user initiated close entries. A close from outside through
        // IsOpen goes through presenter.CloseAsync and does not pass here.
        if (_dialog.IsPinnedOpen)
        {
            return;
        }

        CloseRequested?.Invoke(this,
            new DialogPresenterCloseRequestedEventArgs(e.Reason, e.Result, e.SourceButton));
    }

    private void HandleSurfaceSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var visibleFrameBounds = ResolveOwnerBounds(_dialogLayer?.AvailableSize ?? Bounds.Size);
        UpdateSurfacePlacement(ResolveDialogBodyOwnerBounds(visibleFrameBounds));
    }

    private void HandleHostCloseRequested(object? sender, EventArgs e)
    {
        // Both mask presses and host close requests honor the same pinned-open policy.
        if (_dialog.IsPinnedOpen)
        {
            return;
        }

        CloseRequested?.Invoke(this,
            new DialogPresenterCloseRequestedEventArgs(
                DialogCloseReason.HostCloseRequest,
                _dialog.Result));
    }

    private void HandleMaximizeRequested(object? sender, EventArgs e)
    {
        _restoreSize = new Size(_surface.Width, _surface.Height);
        _resizeOriginBounds = null;
        _surface.IsDialogMaximized = true;
        var visibleFrameBounds = ResolveOwnerBounds(_dialogLayer?.AvailableSize ?? Bounds.Size);
        ApplyMaximizedBounds(ResolveDialogBodyOwnerBounds(visibleFrameBounds));
    }

    private void HandleRestoreRequested(object? sender, EventArgs e)
    {
        _surface.IsDialogMaximized = false;
        var ownerBounds = ResolveCurrentDialogBodyOwnerBounds();
        ResolveNormalSurfaceSizeConstraints(ownerBounds);
        var restoreSize = _restoreSize ?? new Size(_surface.Width, _surface.Height);
        _surface.Width = ClampExplicitSize(
            restoreSize.Width, _normalSizeConstraints.MinWidth, _normalSizeConstraints.MaxWidth);
        _surface.Height = ClampExplicitSize(
            restoreSize.Height, _normalSizeConstraints.MinHeight, _normalSizeConstraints.MaxHeight);
        _restoreSize = null;
        UpdateSurfacePlacement(ownerBounds);
    }

    private void HandleResizeStarted(object? sender, OverlayDialogResizeEventArgs e)
    {
        if (_surface.IsDialogMaximized)
        {
            return;
        }

        _resizeOriginBounds = ResolveActualSurfaceBounds();
    }

    private void HandleResizeRequested(object? sender, OverlayDialogResizeEventArgs e)
    {
        if (_surface.IsDialogMaximized)
        {
            return;
        }

        var originBounds = _resizeOriginBounds ?? ResolveActualSurfaceBounds();
        _resizeOriginBounds ??= originBounds;
        var ownerBounds = ResolveCurrentDialogBodyOwnerBounds();
        var width = originBounds.Width;
        var height = originBounds.Height;
        var x = originBounds.X;
        var y = originBounds.Y;
        if ((e.Location & ResizeHandleLocation.East) != 0)
        {
            var availableWidth = Math.Max(0, ownerBounds.Right - originBounds.Left);
            width = Math.Clamp(
                originBounds.Width + e.DeltaOffsetX,
                _normalSizeConstraints.MinWidth,
                Math.Min(_normalSizeConstraints.MaxWidth, availableWidth));
        }
        else if ((e.Location & ResizeHandleLocation.West) != 0)
        {
            var availableWidth = Math.Max(0, originBounds.Right - ownerBounds.Left);
            width = Math.Clamp(
                originBounds.Width - e.DeltaOffsetX,
                _normalSizeConstraints.MinWidth,
                Math.Min(_normalSizeConstraints.MaxWidth, availableWidth));
            x = originBounds.Right - width;
        }

        if ((e.Location & ResizeHandleLocation.South) != 0)
        {
            var availableHeight = Math.Max(0, ownerBounds.Bottom - originBounds.Top);
            height = Math.Clamp(
                originBounds.Height + e.DeltaOffsetY,
                _normalSizeConstraints.MinHeight,
                Math.Min(_normalSizeConstraints.MaxHeight, availableHeight));
        }
        else if ((e.Location & ResizeHandleLocation.North) != 0)
        {
            var availableHeight = Math.Max(0, originBounds.Bottom - ownerBounds.Top);
            height = Math.Clamp(
                originBounds.Height - e.DeltaOffsetY,
                _normalSizeConstraints.MinHeight,
                Math.Min(_normalSizeConstraints.MaxHeight, availableHeight));
            y = originBounds.Bottom - height;
        }

        // Only a changed resize axis takes over natural sizing. An already fixed axis still
        // follows the cumulative drag back towards its origin; unrelated axes retain their input.
        var changesWidth = (e.Location & (ResizeHandleLocation.East | ResizeHandleLocation.West)) != 0;
        var changesHeight = (e.Location & (ResizeHandleLocation.North | ResizeHandleLocation.South)) != 0;
        if (changesWidth && (double.IsFinite(_surface.Width) || !MathUtils.AreClose(width, originBounds.Width)))
        {
            _surface.Width = width;
        }

        if (changesHeight && (double.IsFinite(_surface.Height) || !MathUtils.AreClose(height, originBounds.Height)))
        {
            _surface.Height = height;
        }

        var surfaceSize = new Size(width, height);
        var position = ConstrainAndRoundSurfacePosition(ownerBounds, surfaceSize, new Point(x, y));
        ApplyNormalSurfacePlacement(ownerBounds, surfaceSize, position);
    }

    private void HandleResizeCompleted(object? sender, OverlayDialogResizeEventArgs e)
    {
        _resizeOriginBounds = null;
    }

    private void HandleHeaderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!_dialog.IsDragMovable ||
            _surface.IsDialogMaximized ||
            !e.Properties.IsLeftButtonPressed ||
            e.Source is Visual source &&
            source.FindAncestorOfType<DialogCaptionButton>(true) is not null)
        {
            return;
        }

        _dragPointerOffset = e.GetPosition(_surface);
        e.Pointer.Capture(_surface.Header);
        e.PreventGestureRecognition();
        e.Handled = true;
    }

    private void HandleHeaderPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_dragPointerOffset is null || e.Pointer.Captured != _surface.Header || !e.Properties.IsLeftButtonPressed)
        {
            return;
        }

        MoveSurface(e.GetPosition(this));
        e.Handled = true;
    }

    private void MoveSurface(Point pointerPosition)
    {
        var surfaceSize = _surface.Bounds.Size == default
            ? new Size(_surface.Width, _surface.Height)
            : _surface.Bounds.Size;
        var pointerOffset = _dragPointerOffset!.Value;
        var visibleFrameBounds = ResolveOwnerBounds(_dialogLayer?.AvailableSize ?? Bounds.Size);
        var position = ConstrainAndRoundSurfacePosition(
            ResolveDialogBodyOwnerBounds(visibleFrameBounds),
            surfaceSize,
            pointerPosition - new Vector(pointerOffset.X, pointerOffset.Y));

        _dialog.SetCurrentValue(Dialog.OffsetXProperty, _dialog.OffsetX + position.X - _surfacePosition.X);
        _dialog.SetCurrentValue(Dialog.OffsetYProperty, _dialog.OffsetY + position.Y - _surfacePosition.Y);
        SetSurfacePosition(position);
    }

    private void HandleHeaderPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_dragPointerOffset is null || e.Pointer.Captured != _surface.Header)
        {
            return;
        }

        _dragPointerOffset = null;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    private bool IsDialogMaskSource(object? source) =>
        _dialogMask is { } mask && source is Visual visual &&
        (ReferenceEquals(visual, mask) || mask.IsVisualAncestorOf(visual));

    private void HandlePresenterPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (IsDialogMaskSource(e.Source))
        {
            if (!e.Handled && e.Properties.IsLeftButtonPressed && _dialogLayer?.IsTopmost(this) == true)
            {
                // Consume the mask input before pointer focus walks up to this presenter.
                e.Handled = true;
                if (IsMaskClosable)
                {
                    HandleHostCloseRequested(this, EventArgs.Empty);
                }
            }
            return;
        }

        _dialogLayer?.Activate(this);
        // Content popups route through their logical Dialog ancestors. Let the
        // framework focus the actual pointer target instead of interrupting it here.
        // Raising this Dialog makes it the one Escape and Enter act on, so keyboard focus has to follow. Avalonia only
        // focuses a focusable target pressed with the left button; once the press is done, focus still outside this
        // Dialog (a non-focusable spot, another button) moves to its surface.
        // Touch and pen focus their target on release instead, so the check waits for that release; checking after
        // the press would focus the surface first and the target right after.
        if (e.Pointer.Type == PointerType.Mouse)
        {
            _activationPointer = null;
            Dispatcher.UIThread.Post(EnsureFocusAfterActivation, DispatcherPriority.Input);
        }
        else
        {
            _activationPointer = e.Pointer;
        }
    }

    private void HandlePresenterPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton == MouseButton.Left && IsDialogMaskSource(e.Source) &&
            _dialogLayer?.IsTopmost(this) == true)
        {
            e.Handled = true;
            return;
        }

        if (_activationPointer is null || !ReferenceEquals(e.Pointer, _activationPointer))
        {
            return;
        }

        _activationPointer = null;
        Dispatcher.UIThread.Post(EnsureFocusAfterActivation, DispatcherPriority.Input);
    }

    private void EnsureFocusAfterActivation()
    {
        if (_dialogLayer?.IsTopmost(this) != true ||
            TopLevel.GetTopLevel(this)?.FocusManager is not { } focusManager ||
            IsFocusWithin(focusManager.GetFocusedElement()))
        {
            return;
        }

        FocusScope.Focus(NavigationMethod.Pointer);
    }

    // Content popups live under another visual root and belong to this Dialog through the logical tree.
    private bool IsFocusWithin(IInputElement? focused)
    {
        return focused is Visual visual &&
               (ReferenceEquals(visual, this) ||
                this.IsVisualAncestorOf(visual) ||
                (visual is ILogical logical && this.IsLogicalAncestorOf(logical)));
    }

}
