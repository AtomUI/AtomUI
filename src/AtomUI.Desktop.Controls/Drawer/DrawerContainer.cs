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

    internal static readonly StyledProperty<bool> IsDragToCloseEnabledProperty =
        global::AtomUI.Desktop.Controls.Drawer.IsDragToCloseEnabledProperty.AddOwner<DrawerContainer>();

    internal static readonly StyledProperty<double> DragOffsetProperty =
        AvaloniaProperty.Register<DrawerContainer, double>(nameof(DragOffset));

    internal static readonly DirectProperty<DrawerContainer, TranslateTransform?> DragTransformProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, TranslateTransform?>(nameof(DragTransform), o => o.DragTransform);

    internal static readonly DirectProperty<DrawerContainer, bool> IsShowCloseButtonProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, bool>(nameof(IsShowCloseButton),
            o => o.IsShowCloseButton,
            (o, v) => o.IsShowCloseButton = v);

    internal static readonly DirectProperty<DrawerContainer, bool> IsShowMaskProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, bool>(nameof(IsShowMask),
            o => o.IsShowMask,
            (o, v) => o.IsShowMask = v);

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

    internal static readonly DirectProperty<DrawerContainer, bool> IsCloseOnMaskClickProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, bool>(nameof(IsCloseOnMaskClick),
            o => o.IsCloseOnMaskClick,
            (o, v) => o.IsCloseOnMaskClick = v);
    
    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<DrawerContainer>();
    
    internal static readonly DirectProperty<DrawerContainer, double> PushOffsetPercentProperty =
        AvaloniaProperty.RegisterDirect<DrawerContainer, double>(nameof(PushOffsetPercent),
            o => o.PushOffsetPercent,
            (o, v) => o.PushOffsetPercent = v);

    // The anchored-side border of the drawer surface, relayed from the Drawer's EdgeBorderColor /
    // EdgeBorderThickness tokens. The thickness is composed per placement in code: a scalar token cannot express
    // one side of a Thickness in a ControlTheme setter binding.
    internal static readonly StyledProperty<IBrush?> EdgeBorderColorProperty =
        AvaloniaProperty.Register<DrawerContainer, IBrush?>(nameof(EdgeBorderColor));

    internal static readonly StyledProperty<double> EdgeBorderThicknessProperty =
        AvaloniaProperty.Register<DrawerContainer, double>(nameof(EdgeBorderThickness));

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

    private bool _isShowMask;

    internal bool IsShowMask
    {
        get => _isShowMask;
        set => SetAndRaise(IsShowMaskProperty, ref _isShowMask, value);
    }

    private bool _isShowCloseButton = true;

    internal bool IsShowCloseButton
    {
        get => _isShowCloseButton;
        set => SetAndRaise(IsShowCloseButtonProperty, ref _isShowCloseButton, value);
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
    
    private bool _closeWhenClickOnMask;

    internal bool IsCloseOnMaskClick
    {
        get => _closeWhenClickOnMask;
        set => SetAndRaise(IsCloseOnMaskClickProperty, ref _closeWhenClickOnMask, value);
    }
    
    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    private double _pushOffsetPercent;

    internal double PushOffsetPercent
    {
        get => _pushOffsetPercent;
        set
        {
            if (SetAndRaise(PushOffsetPercentProperty, ref _pushOffsetPercent, value))
            {
                RefreshActiveChildDrawerPushTransform();
            }
        }
    }

    #endregion

    internal WeakReference<Drawer>? Drawer { get; set; }
    
    private Border? _surface;
    private Border? _mask;
    private CompositeDisposable? _entryPreparation;
    private DrawerInfoContainer? _infoContainer;
    private ITransform? _originInfoContainerTransform;
    private WeakReference<Drawer>? _activeChildDrawer;
    private bool _isChildDrawerPushed;
    private bool _closeAnimating;
    private bool _presentationPending;
    private int _lifecycleVersion;
    private int _pushTransformVersion;
    private ThemeContextResourceBridge? _resourceBridge;
    private CompositeDisposable? _drawerBindingDisposables;
    private CompositeDisposable? _edgeBorderBindings;
    private IDisposable? _hostMarginSubscription;
    private IDisposable? _drawnChromeOverlaySuppression;

    internal void BindToDrawer(Drawer drawer)
    {
        // The runtime overlay binds its Drawer before attachment, independently of the layer and template.
        // A template binding cannot reach the Drawer owner at this point.
        _drawerBindingDisposables?.Dispose();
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
            Bind(IsShowMaskProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsShowMaskProperty]),
            Bind(IsShowCloseButtonProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsShowCloseButtonProperty]),
            Bind(IsMotionEnabledProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsMotionEnabledProperty]),
            Bind(IsCloseOnMaskClickProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsCloseOnMaskClickProperty]),
            Bind(IsDragToCloseEnabledProperty, drawer[!AtomUI.Desktop.Controls.Drawer.IsDragToCloseEnabledProperty]),
            Bind(PushOffsetPercentProperty, drawer[!AtomUI.Desktop.Controls.Drawer.PushOffsetPercentProperty]),
            Bind(EdgeBorderColorProperty, drawer[!AtomUI.Desktop.Controls.Drawer.EdgeBorderColorProperty]),
            Bind(EdgeBorderThicknessProperty, drawer[!AtomUI.Desktop.Controls.Drawer.EdgeBorderThicknessProperty]),
            Bind(ThemeVariantScope.ActualThemeVariantProperty,
                drawer.GetBindingObservable(ThemeVariantScope.ActualThemeVariantProperty))
        };
    }

    internal void Open(ScopeAwareAdornerLayer layer)
    {
        if (Drawer is null || !Drawer.TryGetTarget(out var drawer))
        {
            return;
        }
        var initialize = !this.IsAttachedToVisualTree();
        if (initialize)
        {
            RememberFocusBeforeOpen(drawer);
        }
        var version = ++_lifecycleVersion;
        _closeAnimating = false;
        if (initialize)
        {
            PrepareOpenVisualState(drawer.IsMotionEnabled);
        }
        // The overlay's visual inheritance chain reaches the layer host, outside the Drawer provider. Bridge the
        // originating context at this boundary so AXAML resources and subsequent local publishes follow the Drawer.
        ConfigureThemeResources(drawer);
        ScopeAwareAdornerLayer.SetAdornedElement(this, drawer.OpenOn);
        ConfigureHostMargin(drawer.OpenOn);
        AttachToLayer(layer);
        ApplyTemplate();
        ObserveDragHandle(_infoContainer?.DragHandle);
        if (initialize)
        {
            PrepareOpenVisualState(drawer.IsMotionEnabled);
        }
        SchedulePresentation(version, drawer, layer, true);
    }

    internal void UpdateOpenOn(Control? openOn, ScopeAwareAdornerLayer? layer)
    {
        ResetDrag();
        _focusBeforeOpen = null;
        ScopeAwareAdornerLayer.SetAdornedElement(this, openOn);
        ConfigureHostMargin(openOn);
        if (layer is not null)
        {
            AttachToLayer(layer);
        }
    }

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

    internal void Close(ScopeAwareAdornerLayer layer)
    {
        if (Drawer is null || !Drawer.TryGetTarget(out var drawer) || _closeAnimating)
        {
            return;
        }
        var version = ++_lifecycleVersion;
        _closeAnimating = true;
        ResetDrag(keepOffset: true);
        ClearEntryPreparation();
        SchedulePresentation(version, drawer, layer, false);
    }

    private void SchedulePresentation(int version, Drawer drawer, ScopeAwareAdornerLayer layer, bool opening)
    {
        if (version != _lifecycleVersion)
        {
            return;
        }
        _presentationPending = true;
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
                    if (mask is not null && IsShowMask && IsCurrentPresentation(version, surface, drawer, opening))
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
        _presentationPending = false;
        if (opening)
        {
            drawer.NotifyOpened();
        }
        else
        {
            _closeAnimating = false;
            var focus = GetFocusToRestore();
            DetachFromLayer(layer);
            RestoreOpenFocus(focus);
            drawer.NotifyClosed();
        }
    }

    private bool IsCurrentPresentation(int version, Border? surface, Drawer drawer, bool opening) =>
        version == _lifecycleVersion && ReferenceEquals(surface, _surface) &&
        Drawer is not null && Drawer.TryGetTarget(out var currentDrawer) && ReferenceEquals(currentDrawer, drawer) &&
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

    internal void Release()
    {
        ++_lifecycleVersion;
        ++_pushTransformVersion;
        _closeAnimating = false;
        _presentationPending = false;
        var preparation = _entryPreparation;
        var surface = _surface;
        var mask = _mask;
        var bindings = _drawerBindingDisposables;
        var hostMargin = _hostMarginSubscription;
        var overlaySuppression = _drawnChromeOverlaySuppression;
        var infoContainer = _infoContainer;
        var edgeBorderBindings = _edgeBorderBindings;
        _entryPreparation = null;
        _surface = null;
        _mask = null;
        _drawerBindingDisposables = null;
        _edgeBorderBindings = null;
        _hostMarginSubscription = null;
        _drawnChromeOverlaySuppression = null;
        _infoContainer = null;
        _originInfoContainerTransform = null;
        _activeChildDrawer            = null;
        _isChildDrawerPushed          = false;
        Drawer                        = null;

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
        DisposeOwned(edgeBorderBindings, ref failures);
        TryCleanup(() => hostMargin?.Dispose(), ref failures);
        TryCleanup(() => overlaySuppression?.Dispose(), ref failures);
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
        TryCleanup(() => ClearValue(IsShowMaskProperty), ref failures);
        TryCleanup(() => ClearValue(IsShowCloseButtonProperty), ref failures);
        TryCleanup(() => ClearValue(IsMotionEnabledProperty), ref failures);
        TryCleanup(() => ClearValue(IsCloseOnMaskClickProperty), ref failures);
        TryCleanup(() => ClearValue(IsDragToCloseEnabledProperty), ref failures);
        TryCleanup(() => ClearValue(PushOffsetPercentProperty), ref failures);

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

    private void AttachToLayer(ScopeAwareAdornerLayer layer)
    {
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
        if (Drawer is not null && Drawer.TryGetTarget(out var drawer))
        {
            ((ISetLogicalParent)this).SetParent(drawer);
        }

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
        TryCleanup(() => ResetDrag(), ref failures);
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

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (IsCloseOnMaskClick && e.InitialPressMouseButton == MouseButton.Left)
        {
            if (Drawer != null && Drawer.TryGetTarget(out var drawer))
            {
                drawer.RequestUserClose();
            }
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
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
        SetupEdgeBorder();

        if (previousSurface is not null && !ReferenceEquals(previousSurface, _surface))
        {
            var version = ++_lifecycleVersion;
            ClearEntryPreparation();
            MotionPlayback.CancelAndReset(previousSurface);
            if (previousMask is not null)
            {
                MotionPlayback.CancelAndReset(previousMask);
            }
            if (version == _lifecycleVersion && _presentationPending && this.IsAttachedToVisualTree() &&
                Drawer is not null && Drawer.TryGetTarget(out var drawer) &&
                this.GetVisualParent() is ScopeAwareAdornerLayer layer)
            {
                _closeAnimating = !drawer.IsOpen;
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
        if (change.Property == DragOffsetProperty)
        {
            ApplyDragOffset();
        }
        else if (change.Property == PlacementProperty || change.Property == DialogSizeProperty ||
                 change.Property == IsDragToCloseEnabledProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            ResetDrag();
        }
        else if (change.Property == IsMotionEnabledProperty && !IsMotionEnabled && _dragGesture is null && !_closeAnimating)
        {
            ResetDrag();
        }
        if (change.Property == FlowDirectionProperty)
        {
            ApplyEdgeBorder();
        }

        if (change.Property == IsMotionEnabledProperty && !IsMotionEnabled && _presentationPending &&
            this.IsAttachedToVisualTree() && Drawer is not null && Drawer.TryGetTarget(out var drawer) &&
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
        if (Drawer != null && Drawer.TryGetTarget(out var drawer))
        {
            drawer.RequestUserClose();
        }
    }

    internal void NotifyChildDrawerAboutToOpen(Drawer childDrawer)
    {
        ResetDrag();
        _activeChildDrawer = new WeakReference<Drawer>(childDrawer);
        RefreshActiveChildDrawerPushTransform();
    }

    internal void CloseActiveChildDrawer()
    {
        if (_activeChildDrawer == null)
        {
            return;
        }

        if (!_activeChildDrawer.TryGetTarget(out var childDrawer) || !childDrawer.IsOpen)
        {
            _activeChildDrawer = null;
            RestoreChildDrawerPushTransform();
            return;
        }

        childDrawer.IsOpen = false;
        if (IsActiveChildDrawer(childDrawer))
        {
            _activeChildDrawer = null;
            RestoreChildDrawerPushTransform();
        }
    }

    internal void NotifyChildDrawerAboutToClose(Drawer childDrawer)
    {
        if (IsActiveChildDrawer(childDrawer))
        {
            _activeChildDrawer = null;
            RestoreChildDrawerPushTransform();
        }
    }

    internal void NotifyChildDrawerPlacementChanged(Drawer childDrawer)
    {
        if (IsActiveChildDrawer(childDrawer))
        {
            RefreshActiveChildDrawerPushTransform();
        }
    }

    private bool IsActiveChildDrawer(Drawer childDrawer)
    {
        return _activeChildDrawer != null &&
               _activeChildDrawer.TryGetTarget(out var activeChildDrawer) &&
               ReferenceEquals(activeChildDrawer, childDrawer);
    }

    private void SetupEdgeBorder()
    {
        _edgeBorderBindings?.Dispose();
        _edgeBorderBindings = new CompositeDisposable(
            this.GetPropertyChangedObservable(EdgeBorderColorProperty).Subscribe(_ => ApplyEdgeBorder()),
            this.GetPropertyChangedObservable(EdgeBorderThicknessProperty).Subscribe(_ => ApplyEdgeBorder()));
        ApplyEdgeBorder();
    }

    // The border sits on the side facing the content (a left drawer gets a right border, as the shadcn sheet).
    // It is drawn by the info container's Frame (the visible surface with the shadows); the outer PART_Surface is
    // only a layout shell. The per-side Thickness is a runtime composition of the scalar token and the placement,
    // which a ControlTheme setter cannot express.
    private void ApplyEdgeBorder()
    {
        if (_infoContainer is null)
        {
            return;
        }

        // Template parts keep their LocalValue free for users and themes; the composed border is a current value.
        _infoContainer.SetCurrentValue(BorderBrushProperty, EdgeBorderColor);
        var isRtl = FlowDirection == FlowDirection.RightToLeft;
        _infoContainer.SetCurrentValue(BorderThicknessProperty, Placement switch
        {
            DrawerPlacement.Left   => isRtl ? new Thickness(EdgeBorderThickness, 0, 0, 0) : new Thickness(0, 0, EdgeBorderThickness, 0),
            DrawerPlacement.Right  => isRtl ? new Thickness(0, 0, EdgeBorderThickness, 0) : new Thickness(EdgeBorderThickness, 0, 0, 0),
            DrawerPlacement.Top    => new Thickness(0, 0, 0, EdgeBorderThickness),
            _                      => new Thickness(0, EdgeBorderThickness, 0, 0)
        });
    }

    private void RefreshActiveChildDrawerPushTransform()
    {
        if (_activeChildDrawer == null || !_activeChildDrawer.TryGetTarget(out var childDrawer))
        {
            _activeChildDrawer = null;
            RestoreChildDrawerPushTransform();
            return;
        }

        if (_infoContainer == null)
        {
            return;
        }

        if (Placement != childDrawer.Placement)
        {
            // Parent and child Placement bindings can settle in separate notifications.
            // Keep the current push for this dispatcher turn so no zero-offset frame is shown.
            ScheduleChildDrawerPushRestore(childDrawer);
            return;
        }

        ++_pushTransformVersion;
        if (!_isChildDrawerPushed)
        {
            _originInfoContainerTransform = _infoContainer.RenderTransform;
            _isChildDrawerPushed          = true;
        }

        double offsetX = 0d;
        double offsetY = 0d;

        if (Placement == DrawerPlacement.Left)
        {
            offsetX = DesiredSize.Width * PushOffsetPercent;
        }
        else if (Placement == DrawerPlacement.Right)
        {
            offsetX = -DesiredSize.Width * PushOffsetPercent;
        }
        else if (Placement == DrawerPlacement.Top)
        {
            offsetY = DesiredSize.Height * PushOffsetPercent;
        }
        else
        {
            offsetY = -DesiredSize.Height * PushOffsetPercent;
        }

        var builder = new TransformOperations.Builder(1);
        builder.AppendTranslate(offsetX, offsetY);
        _infoContainer.RenderTransform = builder.Build();
    }

    private void ScheduleChildDrawerPushRestore(Drawer childDrawer)
    {
        var pushTransformVersion = ++_pushTransformVersion;
        Dispatcher.Post(() =>
        {
            if (pushTransformVersion != _pushTransformVersion ||
                _infoContainer == null ||
                !IsActiveChildDrawer(childDrawer) ||
                Placement == childDrawer.Placement)
            {
                return;
            }

            RestoreChildDrawerPushTransform();
        });
    }

    private void RestoreChildDrawerPushTransform()
    {
        ++_pushTransformVersion;
        if (_infoContainer != null && _isChildDrawerPushed)
        {
            _infoContainer.RenderTransform = _originInfoContainerTransform;
        }

        _originInfoContainerTransform = null;
        _isChildDrawerPushed          = false;
    }
}
