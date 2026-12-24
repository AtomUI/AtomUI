using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Animations;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal partial class DrawerContainer : ContentControl
{
    #region 内部属性定义

    internal static readonly DirectProperty<DrawerContainer, DrawerPlacement> PlacementProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, DrawerPlacement>(nameof(Placement),
            o => o.Placement,
            (o, v) => o.Placement = v);

    internal static readonly StyledProperty<bool> IsResizableProperty =
        global::AtomUI.Desktop.Controls.Drawer.IsResizableProperty.AddOwner<DrawerContainer>();

    internal bool IsResizable => GetValue(IsResizableProperty);

    internal static readonly StyledProperty<bool> IsDragToCloseEnabledProperty =
        global::AtomUI.Desktop.Controls.Drawer.IsDragToCloseEnabledProperty.AddOwner<DrawerContainer>();

    internal static readonly StyledProperty<double> DragOffsetProperty =
        AvaloniaProperty.Register<DrawerContainer, double>(nameof(DragOffset));

    internal static readonly DirectProperty<DrawerContainer, TranslateTransform?> DragTransformProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, TranslateTransform?>(nameof(DragTransform), o => o.DragTransform);

    internal static readonly DirectProperty<DrawerContainer, bool> IsCloseButtonVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, bool>(nameof(IsCloseButtonVisible),
            o => o.IsCloseButtonVisible,
            (o, v) => o.IsCloseButtonVisible = v);

    internal static readonly DirectProperty<DrawerContainer, bool> IsMaskVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, bool>(nameof(IsMaskVisible),
            o => o.IsMaskVisible,
            (o, v) => o.IsMaskVisible = v);

    internal static readonly DirectProperty<DrawerContainer, string> TitleProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, string>(nameof(Title),
            o => o.Title,
            (o, v) => o.Title = v);

    internal static readonly DirectProperty<DrawerContainer, object?> FooterProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, object?>(nameof(Footer),
            o => o.Footer,
            (o, v) => o.Footer = v);

    internal static readonly DirectProperty<DrawerContainer, IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, IDataTemplate?>(nameof(FooterTemplate),
            o => o.FooterTemplate,
            (o, v) => o.FooterTemplate = v);

    internal static readonly DirectProperty<DrawerContainer, Thickness> ContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, Thickness>(nameof(ContentPadding),
            o => o.ContentPadding,
            (o, v) => o.ContentPadding = v);

    internal static readonly DirectProperty<DrawerContainer, object?> ExtraProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, object?>(nameof(Extra),
            o => o.Extra,
            (o, v) => o.Extra = v);

    internal static readonly DirectProperty<DrawerContainer, IDataTemplate?> ExtraTemplateProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, IDataTemplate?>(nameof(ExtraTemplate),
            o => o.ExtraTemplate,
            (o, v) => o.ExtraTemplate = v);

    internal static readonly DirectProperty<DrawerContainer, double> DialogSizeProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, double>(nameof(DialogSize),
            o => o.DialogSize,
            (o, v) => o.DialogSize = v);

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<DrawerContainer>();

    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<DrawerContainer>();
    
    internal static readonly DirectProperty<DrawerContainer, Dimension> PushDistanceProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, Dimension>(nameof(PushDistance),
            o => o.PushDistance,
            (o, v) => o.PushDistance = v);

    internal static readonly StyledProperty<IBrush?> EdgeBorderColorProperty =
        AvaloniaProperty.Register<DrawerContainer, IBrush?>(nameof(EdgeBorderColor));

    internal static readonly StyledProperty<double> EdgeBorderThicknessProperty =
        AvaloniaProperty.Register<DrawerContainer, double>(nameof(EdgeBorderThickness));

    internal static readonly DirectProperty<DrawerContainer, ITransform?> PushTransformProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, ITransform?>(nameof(PushTransform), o => o.PushTransform);

    private DrawerPlacement _placement = DrawerPlacement.Right;

    internal DrawerPlacement Placement
    {
        get => _placement;
        set
        {
            if (SetAndRaise(PlacementProperty, ref _placement, value))
            {
                RefreshActiveChildDrawerPushTransform();
                ApplyEdgeBorder();
            }
        }
    }

    internal bool IsDragToCloseEnabled => GetValue(IsDragToCloseEnabledProperty);

    internal double DragOffset
    {
        get => GetValue(DragOffsetProperty);
        private set => SetCurrentValue(DragOffsetProperty, value);
    }

    private TranslateTransform? _dragTransform;

    internal TranslateTransform? DragTransform
    {
        get => _dragTransform;
        private set => SetAndRaise(DragTransformProperty, ref _dragTransform, value);
    }

    private bool _isCloseButtonVisible = true;

    internal bool IsCloseButtonVisible
    {
        get => _isCloseButtonVisible;
        set => SetAndRaise(IsCloseButtonVisibleProperty, ref _isCloseButtonVisible, value);
    }

    private bool _isMaskVisible;

    internal bool IsMaskVisible
    {
        get => _isMaskVisible;
        set => SetAndRaise(IsMaskVisibleProperty, ref _isMaskVisible, value);
    }

    private string _title = string.Empty;

    internal string Title
    {
        get => _title;
        set => SetAndRaise(TitleProperty, ref _title, value);
    }

    private object? _footer;

    internal object? Footer
    {
        get => _footer;
        set => SetAndRaise(FooterProperty, ref _footer, value);
    }

    private IDataTemplate? _footerTemplate;

    internal IDataTemplate? FooterTemplate
    {
        get => _footerTemplate;
        set => SetAndRaise(FooterTemplateProperty, ref _footerTemplate, value);
    }

    private Thickness _contentPadding;

    internal Thickness ContentPadding
    {
        get => _contentPadding;
        set => SetAndRaise(ContentPaddingProperty, ref _contentPadding, value);
    }

    private object? _extra;

    internal object? Extra
    {
        get => _extra;
        set => SetAndRaise(ExtraProperty, ref _extra, value);
    }

    private IDataTemplate? _extraTemplate;

    internal IDataTemplate? ExtraTemplate
    {
        get => _extraTemplate;
        set => SetAndRaise(ExtraTemplateProperty, ref _extraTemplate, value);
    }

    private double _dialogSize;

    internal double DialogSize
    {
        get => _dialogSize;
        set => SetAndRaise(DialogSizeProperty, ref _dialogSize, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    private Dimension _pushDistance;

    internal Dimension PushDistance
    {
        get => _pushDistance;
        set
        {
            if (SetAndRaise(PushDistanceProperty, ref _pushDistance, value))
            {
                RefreshActiveChildDrawerPushTransform();
            }
        }
    }

    internal IBrush? EdgeBorderColor
    {
        get => GetValue(EdgeBorderColorProperty);
        set => SetValue(EdgeBorderColorProperty, value);
    }

    internal double EdgeBorderThickness
    {
        get => GetValue(EdgeBorderThicknessProperty);
        set => SetValue(EdgeBorderThicknessProperty, value);
    }

    private ITransform? _pushTransform;

    internal ITransform? PushTransform
    {
        get => _pushTransform;
        private set => SetAndRaise(PushTransformProperty, ref _pushTransform, value);
    }

    #endregion

    #region 内部协作 API

    internal Drawer? Owner => _owner is not null && _owner.TryGetTarget(out var drawer) ? drawer : null;
    internal bool IsClosing => _presentation == Presentation.Closing;
    internal bool IsSuspended { get; private set; }
    internal bool IsChildBranchPinned => _openChildren?.Exists(static child => child.IsOpen && child.IsBranchPinned) == true;

    #endregion
    
    private WeakReference<Drawer>? _owner;
    private Border? _surface;
    private Border? _mask;
    private CompositeDisposable? _entryPreparation;
    private DrawerInfoContainer? _infoContainer;
    private List<Drawer>? _openChildren;
    private IPointer? _maskPress;
    private Presentation _presentation;
    private int _lifecycleVersion;
    private int _pushTransformVersion;
    private ThemeContextResourceBridge? _resourceBridge;
    private CompositeDisposable? _drawerBindingDisposables;
    private IDisposable? _hostMarginSubscription;
    private IDisposable? _drawnChromeOverlaySuppression;

    private enum Presentation
    {
        Settled,
        Opening,
        Closing
    }

    internal DrawerContainer()
    {
        // A release over the content is handled inside the panel. End the mask press before it bubbles.
        AddHandler(PointerReleasedEvent, HandleMaskRelease, RoutingStrategies.Tunnel);
    }

    #region 内部协作 API

    internal void BindToDrawer(Drawer drawer)
    {
        // The runtime overlay binds its Drawer before attachment, independently of the layer and template.
        // A template binding cannot reach the Drawer owner at this point.
        _owner = new WeakReference<Drawer>(drawer);
        _drawerBindingDisposables = new CompositeDisposable
        {
            Bind(DataContextProperty, drawer[!DataContextProperty]),
            Bind(ContentProperty, drawer[!AtomUI.Desktop.Controls.Drawer.ContentProperty]),
            Bind(ContentTemplateProperty, drawer[!AtomUI.Desktop.Controls.Drawer.ContentTemplateProperty]),
            Bind(ContentPaddingProperty, drawer[!AtomUI.Desktop.Controls.Drawer.ContentPaddingProperty]),
            Bind(FooterProperty, drawer[!AtomUI.Desktop.Controls.Drawer.FooterProperty]),
            Bind(FooterTemplateProperty, drawer[!AtomUI.Desktop.Controls.Drawer.FooterTemplateProperty]),
            Bind(ExtraProperty, drawer[!AtomUI.Desktop.Controls.Drawer.ExtraProperty]),
            Bind(ExtraTemplateProperty, drawer[!AtomUI.Desktop.Controls.Drawer.ExtraTemplateProperty]),
            Bind(DialogSizeProperty, drawer[!AtomUI.Desktop.Controls.Drawer.EffectiveDialogSizeProperty]),
            Bind(PlacementProperty, drawer[!AtomUI.Desktop.Controls.Drawer.PlacementProperty]),
            Bind(TitleProperty, drawer[!AtomUI.Desktop.Controls.Drawer.TitleProperty]),
            Bind(IsMaskVisibleProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsMaskVisibleProperty]),
            Bind(IsCloseButtonVisibleProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsCloseButtonVisibleProperty]),
            Bind(IsMotionEnabledProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsMotionEnabledProperty]),
            // The adorner host creates this container outside the drawer's template tree.
            Bind(IsResizableProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsResizableProperty]),
            Bind(IsDragToCloseEnabledProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsDragToCloseEnabledProperty]),
            Bind(PushDistanceProperty, drawer[!AtomUI.Desktop.Controls.Drawer.PushDistanceProperty]),
            Bind(EdgeBorderColorProperty, drawer[!AtomUI.Desktop.Controls.Drawer.EdgeBorderColorProperty]),
            Bind(EdgeBorderThicknessProperty, drawer[!AtomUI.Desktop.Controls.Drawer.EdgeBorderThicknessProperty]),
            Bind(ThemeVariantScope.ActualThemeVariantProperty,
                drawer.GetBindingObservable(ThemeVariantScope.ActualThemeVariantProperty))
        };
    }

    internal void Open(ScopeAwareAdornerLayer layer)
    {
        if (Owner is not { } drawer)
        {
            return;
        }
        var initialize = !this.IsAttachedToVisualTree();
        if (initialize)
        {
            RememberFocusBeforeOpen(drawer);
        }
        var version = ++_lifecycleVersion;
        _presentation = Presentation.Opening;
        if (initialize)
        {
            PrepareOpenVisualState(drawer.IsMotionEnabled);
        }
        AttachHost(drawer, layer);
        ApplyTemplate();
        if (initialize)
        {
            PrepareOpenVisualState(drawer.IsMotionEnabled);
        }
        SchedulePresentation(version, drawer, layer, true);
    }

    internal void UpdateHost(Drawer drawer, ScopeAwareAdornerLayer layer)
    {
        var opening = _presentation == Presentation.Opening;
        var version = ++_lifecycleVersion;
        CancelInput();
        _focusBeforeOpen = null;
        IsSuspended = false;
        ClearEntryPreparation();
        ResetPresentation();
        AttachHost(drawer, layer);
        if (opening)
        {
            SchedulePresentation(version, drawer, layer, true);
        }
    }

    internal bool SuspendHost()
    {
        if (IsSuspended || this.GetVisualParent() is not ScopeAwareAdornerLayer layer)
        {
            return false;
        }

        ++_lifecycleVersion;
        IsSuspended = true;
        CancelInput();
        _focusBeforeOpen = null;
        ClearEntryPreparation();
        ResetPresentation();
        DetachFromLayer(layer);
        return true;
    }

    internal bool CloseSuspendedHost()
    {
        if (!IsSuspended)
        {
            return false;
        }
        IsSuspended = false;
        _presentation = Presentation.Settled;
        return true;
    }

    internal void Close(ScopeAwareAdornerLayer layer)
    {
        if (Owner is not { } drawer || IsClosing)
        {
            return;
        }
        var version = ++_lifecycleVersion;
        _presentation = Presentation.Closing;
        _maskPress = null;
        var offset = DragOffset;
        StopDrag();
        DragOffset = offset;
        ClearEntryPreparation();
        SchedulePresentation(version, drawer, layer, false);
    }

    #endregion

    private void PrepareOpenVisualState(bool isMotionEnabled)
    {
        ClearValue(BackgroundProperty);
        if (!isMotionEnabled)
        {
            ClearEntryPreparation();
            ResetPresentation();
            return;
        }
        if (_surface is null || _entryPreparation is not null)
        {
            return;
        }
        _entryPreparation = new CompositeDisposable
        {
            _surface.SetValue(OpacityProperty, 0, Avalonia.Data.BindingPriority.Animation) ?? Disposable.Empty
        };
        if (_mask is { } mask)
        {
            _entryPreparation.Add(mask.SetValue(OpacityProperty, 0, Avalonia.Data.BindingPriority.Animation) ?? Disposable.Empty);
        }
    }

    private void SchedulePresentation(int version, Drawer drawer, ScopeAwareAdornerLayer layer, bool opening)
    {
        if (version != _lifecycleVersion)
        {
            return;
        }
        var surface = _surface;
        var mask = _mask;
        Dispatcher.Post(() => _ = PlayPresentationAsync(version, surface, mask, drawer, layer, opening),
            Avalonia.Threading.DispatcherPriority.Loaded);
    }

    private async Task PlayPresentationAsync(int version, Border? surface, Border? mask,
        Drawer drawer, ScopeAwareAdornerLayer layer, bool opening)
    {
        if (!IsCurrentPresentation(version, surface, drawer, opening))
        {
            return;
        }
        try
        {
            if (surface is not null && IsMotionEnabled)
            {
                UpdateLayout();
                // The sliding panel and the mask repaint the window content they pass over on every frame; composite
                // a cached copy of that content instead while the presentation plays.
                using var contentCache = TopLevel.GetTopLevel(this) is Window window ? window.AcquireContentCache(this) : null;
                Task<MotionResult>? surfacePlayback = null;
                Task<MotionResult>? maskPlayback = null;
                var preparation = _entryPreparation;
                _entryPreparation = null;
                try
                {
                    var slot = opening ? MotionSlot.DrawerOpen : MotionSlot.DrawerClose;
                    var property = opening ? global::AtomUI.Desktop.Controls.Drawer.OpenMotionProperty :
                        global::AtomUI.Desktop.Controls.Drawer.CloseMotionProperty;
                    var direction = Placement switch
                    {
                        DrawerPlacement.Left => PlacementMode.Left,
                        DrawerPlacement.Top => PlacementMode.Top,
                        DrawerPlacement.Bottom => PlacementMode.Bottom,
                        _ => PlacementMode.Right
                    };
                    var geometry = new PlacementMotionContext(direction, false, false, surface.FlowDirection,
                        new Rect(surface.Bounds.Size), default, false, surface.CornerRadius.TopLeft);
                    var definition = ComponentMotionSelection.Resolve(drawer, property, slot);
                    surfacePlayback = PlaySurfaceMotion(definition, surface, geometry, opening);
                    if (mask is not null && IsMaskVisible && IsCurrentPresentation(version, surface, drawer, opening))
                    {
                        var maskSlot = opening ? MotionSlot.OverlayMaskOpen : MotionSlot.OverlayMaskClose;
                        if (!ScopedMotionSelection.TryResolve(drawer, maskSlot, out var maskMotion))
                        {
                            maskMotion = DefaultComponentMotions.Create(maskSlot)!;
                            maskMotion.Easing = MotionCurves.Ease;
                        }
                        maskPlayback = ComponentMotionSelection.Play(maskMotion, mask, default, MotionDuration);
                    }
                }
                finally
                {
                    preparation?.Dispose();
                }
                if (maskPlayback is not null)
                {
                    await (surfacePlayback is null ? (Task)maskPlayback : Task.WhenAll(surfacePlayback, maskPlayback));
                }
                var surfaceResult = surfacePlayback is not null ? await surfacePlayback : (MotionResult?)null;
                var maskResult = maskPlayback is not null ? await maskPlayback : (MotionResult?)null;
                if (!IsCurrentPresentation(version, surface, drawer, opening) ||
                    (surfaceResult is { } motionResult && !CanComplete(surface, motionResult)) ||
                    (maskResult is { } result && !CanComplete(mask!, result)))
                {
                    return;
                }
                if (surfaceResult?.Outcome == MotionOutcome.NotReady || maskResult?.Outcome == MotionOutcome.NotReady)
                {
                    ResetPresentation();
                }
            }
            else
            {
                ClearEntryPreparation();
                ResetPresentation();
            }
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?.Log(
                this, "Drawer motion failed: {Exception}", exception);
            if (!IsCurrentPresentation(version, surface, drawer, opening))
            {
                return;
            }
            ClearEntryPreparation();
            ResetPresentation();
        }
        if (!IsCurrentPresentation(version, surface, drawer, opening))
        {
            return;
        }
        CompletePresentation(drawer, layer, opening);
    }

    private void CompletePresentation(Drawer drawer, ScopeAwareAdornerLayer layer, bool opening)
    {
        _presentation = Presentation.Settled;
        if (opening)
        {
            drawer.NotifyOpened();
        }
        else
        {
            var focus = GetFocusToRestore();
            DetachFromLayer(layer);
            RestoreOpenFocus(focus);
            drawer.NotifyClosed();
        }
    }

    private bool IsCurrentPresentation(int version, Border? surface, Drawer drawer, bool opening) =>
        version == _lifecycleVersion && ReferenceEquals(surface, _surface) &&
        ReferenceEquals(Owner, drawer) &&
        drawer.IsOpen == opening && this.IsAttachedToVisualTree();

    private static bool CanComplete(Control target, MotionResult result) =>
        result.Outcome == MotionOutcome.NotReady || (result.IsCompleted && Motion.IsCurrent(target, result));

    private void ClearEntryPreparation()
    {
        var preparation = _entryPreparation;
        _entryPreparation = null;
        preparation?.Dispose();
    }

    private void ResetPresentation()
    {
        var version = _lifecycleVersion;
        var surface = _surface;
        var mask = _mask;
        List<Exception>? failures = null;
        if (surface is not null)
        {
            TryCleanup(() => MotionPlayback.CancelAndReset(surface), ref failures);
        }
        if (mask is not null && version == _lifecycleVersion)
        {
            TryCleanup(() => MotionPlayback.CancelAndReset(mask), ref failures);
        }
        if (failures is not null)
        {
            throw new AggregateException("Drawer presentation cleanup failed.", failures);
        }
    }

    #region 内部协作 API

    internal void Release()
    {
        ++_lifecycleVersion;
        ++_pushTransformVersion;
        _presentation = Presentation.Settled;
        var preparation = _entryPreparation;
        var surface = _surface;
        var mask = _mask;
        var bindings = _drawerBindingDisposables;
        var infoContainer = _infoContainer;
        _entryPreparation = null;
        _surface = null;
        _mask = null;
        _drawerBindingDisposables = null;
        _infoContainer = null;
        _openChildren = null;
        _maskPress = null;
        _owner = null;

        List<Exception>? failures = null;
        TryCleanup(() => ObserveDragHandle(null), ref failures);
        DisposeOwned(preparation, ref failures);
        if (surface is not null)
        {
            TryCleanup(() => MotionPlayback.CancelAndReset(surface), ref failures);
        }
        if (mask is not null)
        {
            TryCleanup(() => MotionPlayback.CancelAndReset(mask), ref failures);
        }
        DisposeOwned(bindings, ref failures);
        TryCleanup(() => DetachFromLayer(null), ref failures);
        if (infoContainer is not null)
        {
            TryCleanup(() => infoContainer.CloseRequested -= HandleCloseRequested, ref failures);
            TryCleanup(() => infoContainer.TemplateApplied -= HandleInfoTemplateApplied, ref failures);
        }
        ReleaseTemplateContent(infoContainer, ref failures);
        if (failures is not null)
        {
            throw new AggregateException("Drawer release cleanup failed.", failures);
        }
    }

    #endregion

    private void ReleaseTemplateContent(DrawerInfoContainer? infoContainer, ref List<Exception>? failures)
    {
        TryCleanup(() => ClearValue(DataContextProperty), ref failures);
        TryCleanup(() => ClearValue(ContentProperty), ref failures);
        TryCleanup(() => ClearValue(ContentTemplateProperty), ref failures);
        TryCleanup(() => ClearValue(ContentPaddingProperty), ref failures);
        TryCleanup(() => ClearValue(FooterProperty), ref failures);
        TryCleanup(() => ClearValue(FooterTemplateProperty), ref failures);
        TryCleanup(() => ClearValue(ExtraProperty), ref failures);
        TryCleanup(() => ClearValue(ExtraTemplateProperty), ref failures);
        TryCleanup(() => ClearValue(DialogSizeProperty), ref failures);
        TryCleanup(() => ClearValue(PlacementProperty), ref failures);
        TryCleanup(() => ClearValue(TitleProperty), ref failures);
        TryCleanup(() => ClearValue(IsMaskVisibleProperty), ref failures);
        TryCleanup(() => ClearValue(IsCloseButtonVisibleProperty), ref failures);
        TryCleanup(() => ClearValue(IsMotionEnabledProperty), ref failures);
        TryCleanup(() => ClearValue(IsResizableProperty), ref failures);
        TryCleanup(() => ClearValue(IsDragToCloseEnabledProperty), ref failures);
        TryCleanup(() => ClearValue(PushDistanceProperty), ref failures);

        if (infoContainer == null)
        {
            return;
        }

        TryCleanup(() => infoContainer.Content         = null, ref failures);
        TryCleanup(() => infoContainer.ContentTemplate = null, ref failures);
        TryCleanup(() => infoContainer.Footer          = null, ref failures);
        TryCleanup(() => infoContainer.FooterTemplate  = null, ref failures);
        TryCleanup(() => infoContainer.Extra           = null, ref failures);
        TryCleanup(() => infoContainer.ExtraTemplate   = null, ref failures);
    }

    private void ConfigureThemeResources(Drawer drawer)
    {
        var context = ThemeScope.ResolveContext(drawer) ??
                      throw new InvalidOperationException("An attached Drawer requires a theme context.");
        if (_resourceBridge is not null && ReferenceEquals(_resourceBridge.OwnerContext, context))
        {
            return;
        }
        ReleaseThemeResources();
        var bridge = new ThemeContextResourceBridge(context);
        try
        {
            Resources.MergedDictionaries.Add(bridge);
            _resourceBridge = bridge;
        }
        catch
        {
            bridge.Dispose();
            throw;
        }
    }

    private void ReleaseThemeResources()
    {
        var bridge = _resourceBridge;
        _resourceBridge = null;
        if (bridge is not null)
        {
            try
            {
                Resources.MergedDictionaries.Remove(bridge);
            }
            finally
            {
                bridge.Dispose();
            }
        }
    }

    private void AttachHost(Drawer drawer, ScopeAwareAdornerLayer layer)
    {
        // The layer inherits from its host. A moved drawer can acquire a different local theme
        // even if both hosts share the same layer.
        ConfigureThemeResources(drawer);
        ScopeAwareAdornerLayer.SetAdornedElement(this, drawer.EffectiveHost);
        ConfigureHostMargin(drawer.EffectiveHost);
        if (this.GetVisualParent() is Panel currentParent)
        {
            if (ReferenceEquals(currentParent, layer))
            {
                return;
            }

            currentParent.Children.Remove(this);
        }

        // Semantic part contract: the container must be attached logically under the Drawer owner, so that the
        // generated Semantic Styles nested under the owner can reach the container subtree. Set the parent
        // before Children.Add: when the Panel collects a child it leaves a logical parent that was set
        // explicitly in place (same approach as the OverlayHost of ImagePreviewer).
        ((ISetLogicalParent)this).SetParent(drawer);

        if (!layer.Children.Contains(this))
        {
            layer.Children.Add(this);
        }
    }

    private void DetachFromLayer(ScopeAwareAdornerLayer? layer)
    {
        List<Exception>? failures = null;
        if (this.GetVisualParent() is Panel currentParent)
        {
            TryCleanup(() => currentParent.Children.Remove(this), ref failures);
        }
        else
        {
            TryCleanup(() => layer?.Children.Remove(this), ref failures);
        }

        TryCleanup(ReleaseThemeResources, ref failures);
        TryCleanup(() => ((ISetLogicalParent)this).SetParent(null), ref failures);
        TryCleanup(() => ScopeAwareAdornerLayer.SetAdornedElement(this, null), ref failures);
        TryCleanup(ClearHostMargin, ref failures);
        TryCleanup(ResetDrag, ref failures);
        if (failures is not null)
        {
            throw new AggregateException("Drawer host detachment failed.", failures);
        }
    }

    private void ConfigureHostMargin(Control? host)
    {
        _hostMarginSubscription?.Dispose();
        _drawnChromeOverlaySuppression?.Dispose();
        _drawnChromeOverlaySuppression = host is Window window
            ? window.SuppressDrawnChromeOverlay()
            : null;
        _hostMarginSubscription = host is null
            ? null
            : TopLevelMarginBinder.BindWindowFrameGeometry(
                host,
                ApplyHostGeometry);

        if (host is null)
        {
            ApplyHostGeometry(default, default);
        }
    }

    private void ApplyHostGeometry(
        Thickness margin,
        CornerRadius cornerRadius)
    {
        SetCurrentValue(MarginProperty, margin);
        SetCurrentValue(CornerRadiusProperty, cornerRadius);
    }

    private void ClearHostMargin()
    {
        var subscription = _hostMarginSubscription;
        var suppression = _drawnChromeOverlaySuppression;
        _hostMarginSubscription = null;
        _drawnChromeOverlaySuppression = null;
        List<Exception>? failures = null;
        TryCleanup(() => subscription?.Dispose(), ref failures);
        TryCleanup(() => suppression?.Dispose(), ref failures);
        TryCleanup(() => SetCurrentValue(MarginProperty, default(Thickness)), ref failures);
        TryCleanup(() => SetCurrentValue(CornerRadiusProperty, default(CornerRadius)), ref failures);
        if (failures is not null)
        {
            throw new AggregateException("Drawer host geometry cleanup failed.", failures);
        }
    }

    private static void DisposeOwned(CompositeDisposable? subscriptions, ref List<Exception>? failures)
    {
        if (subscriptions is null)
        {
            return;
        }
        foreach (var subscription in subscriptions.ToArray())
        {
            // Remove retires the handle before invoking it; one throwing binding
            // must not prevent the remaining owned bindings from being released.
            TryCleanup(() => subscriptions.Remove(subscription), ref failures);
        }
        TryCleanup(subscriptions.Dispose, ref failures);
    }

    private static void TryCleanup(Action cleanup, ref List<Exception>? failures)
    {
        try
        {
            cleanup();
        }
        catch (Exception exception)
        {
            (failures ??= []).Add(exception);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Pointer.IsPrimary && e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed &&
            IsDismissibleMaskHit(e))
        {
            _maskPress = e.Pointer;
        }
    }

    private bool IsDismissibleMaskHit(PointerEventArgs e)
    {
        // Capture can keep the mask as the event source even after a child or another layer covers it.
        return IsMaskVisible && IsEffectivelyEnabled && !IsClosing && ActiveChild is null &&
               Owner is { IsOpen: true, IsMaskDismissEnabled: true, IsPinnedOpen: false, IsEffectivelyEnabled: true,
                   IsOnActiveBranch: true } &&
               _mask is { IsEffectivelyVisible: true } && ReferenceEquals(e.Source, _mask) &&
               TopLevel.GetTopLevel(this) is { } root &&
               ReferenceEquals(root.InputHitTest(e.GetPosition(root)), _mask);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (ReferenceEquals(_maskPress, e.Pointer))
        {
            _maskPress = null;
        }
    }

    private void HandleMaskRelease(object? sender, PointerReleasedEventArgs e)
    {
        if (!ReferenceEquals(_maskPress, e.Pointer))
        {
            return;
        }

        _maskPress = null;
        if (e.InitialPressMouseButton == MouseButton.Left && IsDismissibleMaskHit(e))
        {
            Owner?.RequestUserClose();
        }
    }

    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _maskPress = null;
        // Detaching a captured handle transfers capture to the nearest surviving input element.
        // End the gesture while the handle still owns it.
        if (_dragGesture is not null)
        {
            ResetDrag();
        }
        base.OnTemplateChanged(e);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _maskPress = null;
        var previousSurface = _surface;
        var previousMask = _mask;
        ObserveDragHandle(null);
        base.OnApplyTemplate(e);
        _surface = e.NameScope.Find<Border>("PART_Surface");
        _mask = e.NameScope.Find<Border>("PART_Mask");
        
        if (_infoContainer != null)
        {
            _infoContainer.CloseRequested -= HandleCloseRequested;
            _infoContainer.TemplateApplied -= HandleInfoTemplateApplied;
        }

        _infoContainer = e.NameScope.Find<DrawerInfoContainer>("PART_InfoContainer");
        if (_infoContainer != null)
        {
            _infoContainer.CloseRequested += HandleCloseRequested;
            _infoContainer.TemplateApplied += HandleInfoTemplateApplied;
            ObserveDragHandle(_infoContainer.DragHandle);
        }
        RefreshActiveChildDrawerPushTransform();
        ApplyEdgeBorder();

        if (previousSurface is not null && !ReferenceEquals(previousSurface, _surface))
        {
            var version = ++_lifecycleVersion;
            ClearEntryPreparation();
            MotionPlayback.CancelAndReset(previousSurface);
            if (previousMask is not null)
            {
                MotionPlayback.CancelAndReset(previousMask);
            }
            if (version == _lifecycleVersion && _presentation != Presentation.Settled && this.IsAttachedToVisualTree() &&
                Owner is { } drawer &&
                this.GetVisualParent() is ScopeAwareAdornerLayer layer)
            {
                if (drawer.IsOpen)
                {
                    PrepareOpenVisualState(IsMotionEnabled);
                }
                SchedulePresentation(version, drawer, layer, drawer.IsOpen);
            }
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsResizableProperty || change.Property == PlacementProperty ||
            change.Property == IsEffectivelyEnabledProperty)
        {
            _infoContainer?.CancelResize();
        }
        if (change.Property == IsMaskVisibleProperty)
        {
            _maskPress = null;
        }
        else if (change.Property == DragOffsetProperty)
        {
            ApplyDragOffset();
        }
        else if (change.Property == PlacementProperty || change.Property == DialogSizeProperty ||
                 change.Property == IsDragToCloseEnabledProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            ResetDrag();
        }
        else if (change.Property == IsMotionEnabledProperty && !IsMotionEnabled && _dragGesture is null && !IsClosing)
        {
            ResetDrag();
        }
        if (change.Property == FlowDirectionProperty || change.Property == EdgeBorderThicknessProperty)
        {
            ApplyEdgeBorder();
        }

        if (change.Property == IsMotionEnabledProperty && !IsMotionEnabled && _presentation != Presentation.Settled &&
            this.IsAttachedToVisualTree() && Owner is { } drawer &&
            this.GetVisualParent() is ScopeAwareAdornerLayer layer)
        {
            var version = ++_lifecycleVersion;
            var surface = _surface;
            var opening = drawer.IsOpen;
            ClearEntryPreparation();
            ResetPresentation();
            if (IsCurrentPresentation(version, surface, drawer, opening))
            {
                CompletePresentation(drawer, layer, opening);
            }
        }
    }

    private void HandleCloseRequested(object? sender, EventArgs e)
    {
        if (IsCloseButtonVisible && IsEffectivelyEnabled && ReferenceEquals(sender, _infoContainer))
        {
            Owner?.RequestUserClose();
        }
    }

    #region 内部协作 API

    internal void CancelInput()
    {
        _maskPress = null;
        ResetDrag();
        _infoContainer?.CancelResize();
        ActiveChild?.CancelBranchInput();
    }

    internal bool IsActiveChild(Drawer child)
    {
        return ReferenceEquals(ActiveChild, child) && Owner?.IsOnActiveBranch == true;
    }

    internal void RefreshChildState()
    {
        CancelInput();
        RefreshActiveChildDrawerPushTransform();
    }

    internal void AddChildDrawer(Drawer child)
    {
        CancelInput();
        (_openChildren ??= []).Add(child);
        RefreshActiveChildDrawerPushTransform();
    }

    internal void RemoveChildDrawer(Drawer child)
    {
        if (_openChildren?.Remove(child) == true)
        {
            RefreshChildState();
        }
    }

    internal void CloseChildDrawers()
    {
        if (_openChildren is not { Count: > 0 } children)
        {
            return;
        }

        // Each close unregisters the child synchronously and can run user code.
        var snapshot = children.ToArray();
        for (var i = snapshot.Length - 1; i >= 0; --i)
        {
            snapshot[i].SetCurrentValue(global::AtomUI.Desktop.Controls.Drawer.IsOpenProperty, false);
        }
    }

    internal void NotifyChildDrawerPlacementChanged(Drawer child)
    {
        if (ReferenceEquals(ActiveChild, child))
        {
            RefreshActiveChildDrawerPushTransform();
        }
    }

    #endregion

    internal Drawer? ActiveChild => _openChildren?.FindLast(static child => child.IsPresented);

    // A theme setter cannot compose a one-sided Thickness from a scalar token, placement and flow direction.
    private void ApplyEdgeBorder()
    {
        if (_infoContainer is null)
        {
            return;
        }

        var isRtl = FlowDirection == FlowDirection.RightToLeft;
        _infoContainer.SetCurrentValue(BorderThicknessProperty, Placement switch
        {
            DrawerPlacement.Left   => isRtl ? new Thickness(EdgeBorderThickness, 0, 0, 0) : new Thickness(0, 0, EdgeBorderThickness, 0),
            DrawerPlacement.Right  => isRtl ? new Thickness(0, 0, EdgeBorderThickness, 0) : new Thickness(EdgeBorderThickness, 0, 0, 0),
            DrawerPlacement.Top    => new Thickness(0, 0, 0, EdgeBorderThickness),
            _                      => new Thickness(0, EdgeBorderThickness, 0, 0)
        });
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (ActiveChild is not null)
        {
            RefreshActiveChildDrawerPushTransform();
        }
        return size;
    }

    private void RefreshActiveChildDrawerPushTransform()
    {
        var version = ++_pushTransformVersion;
        if (ActiveChild is not { } child || _surface is null)
        {
            PushTransform = null;
            return;
        }

        if (Placement != child.Placement)
        {
            // Parent and child bindings can publish in either order. Keep the current offset for this turn.
            if (PushTransform is not null)
            {
                Dispatcher.Post(() =>
                {
                    if (version == _pushTransformVersion)
                    {
                        PushTransform = null;
                    }
                });
            }
            return;
        }

        var size = _surface.Bounds.Size;
        var offset = Placement switch
        {
            DrawerPlacement.Left => new Vector(PushDistance.Resolve(size.Width), 0),
            DrawerPlacement.Right => new Vector(-PushDistance.Resolve(size.Width), 0),
            DrawerPlacement.Top => new Vector(0, PushDistance.Resolve(size.Height)),
            _ => new Vector(0, -PushDistance.Resolve(size.Height))
        };
        if (offset == default)
        {
            PushTransform = null;
        }
        else if (PushTransform?.Value is not { } current || current.M31 != offset.X || current.M32 != offset.Y)
        {
            var builder = new TransformOperations.Builder(1);
            builder.AppendTranslate(offset.X, offset.Y);
            PushTransform = builder.Build();
        }
    }
}
