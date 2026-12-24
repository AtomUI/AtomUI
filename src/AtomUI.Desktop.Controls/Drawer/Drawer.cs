using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Media;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A panel that opens at an edge of the area given by <see cref="OpenOn" /> and shows a title, extra content,
/// body content and an optional footer. Set <see cref="IsOpen" /> to show or hide it.
/// The mask and the panel are drawn by a container that is created when the drawer opens and is hosted in a
/// presentation layer outside the visual tree of this control. The container takes its state from the properties
/// of this control.
/// </summary>
public partial class Drawer : Control,
                             IMotionAwareControl,
                             ICustomizableSizeTypeAware,
                             ISemanticPartCrossRootProvider
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Content" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<Drawer, object?>(nameof(Content));

    /// <summary>
    /// Identifies the <see cref="ContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ContentTemplateProperty =
        AvaloniaProperty.Register<Drawer, IDataTemplate?>(nameof(ContentTemplate));

    /// <summary>
    /// Identifies the <see cref="ContentPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<Drawer, Thickness>(nameof(ContentPadding));

    /// <summary>
    /// Identifies the <see cref="IsOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOpenProperty = 
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsOpen), false, false, BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<DrawerPlacement> PlacementProperty = 
        AvaloniaProperty.Register<Drawer, DrawerPlacement>(nameof(Placement), DrawerPlacement.Right);

    /// <summary>
    /// Identifies the <see cref="OpenOn" /> property.
    /// </summary>
    public static readonly StyledProperty<Control?> OpenOnProperty =
        AvaloniaProperty.Register<Drawer, Control?>(nameof(OpenOn));

    /// <summary>
    /// Identifies the <see cref="IsMaskVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMaskVisibleProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsMaskVisible), true);

    /// <summary>
    /// Identifies the <see cref="IsCloseButtonVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCloseButtonVisibleProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsCloseButtonVisible), true);

    /// <summary>
    /// Identifies the <see cref="IsMaskDismissEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMaskDismissEnabledProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsMaskDismissEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsResizable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsResizableProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsResizable));

    /// <summary>
    /// Identifies the <see cref="MinDialogSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MinDialogSizeProperty =
        AvaloniaProperty.Register<Drawer, double>(nameof(MinDialogSize),
            validate: static value => double.IsFinite(value) && value >= 0);

    /// <summary>
    /// Identifies the <see cref="MaxDialogSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MaxDialogSizeProperty =
        AvaloniaProperty.Register<Drawer, double>(nameof(MaxDialogSize),
            double.PositiveInfinity, validate: static value => !double.IsNaN(value) && value >= 0);

    /// <summary>
    /// Identifies the <see cref="IsDragToCloseEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDragToCloseEnabledProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsDragToCloseEnabled));

    /// <summary>
    /// Identifies the <see cref="IsPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPinnedOpenProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsPinnedOpen));

    /// <summary>
    /// Identifies the <see cref="Title" /> property.
    /// </summary>
    public static readonly StyledProperty<string> TitleProperty = 
        AvaloniaProperty.Register<Drawer, string>(nameof(Title));

    /// <summary>
    /// Identifies the <see cref="Footer" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<Drawer, object?>(nameof(Footer));

    /// <summary>
    /// Identifies the <see cref="FooterTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.Register<Drawer, IDataTemplate?>(nameof(FooterTemplate));

    /// <summary>
    /// Identifies the <see cref="Extra" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ExtraProperty =
        AvaloniaProperty.Register<Drawer, object?>(nameof(Extra));

    /// <summary>
    /// Identifies the <see cref="ExtraTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ExtraTemplateProperty =
        AvaloniaProperty.Register<Drawer, IDataTemplate?>(nameof(ExtraTemplate));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Drawer>();

    /// <summary>
    /// Identifies the <see cref="DialogSize" /> property.
    /// </summary>
    public static readonly StyledProperty<Dimension> DialogSizeProperty =
        AvaloniaProperty.Register<Drawer, Dimension>(nameof(DialogSize));

    /// <summary>
    /// Identifies the <see cref="PushDistance" /> property.
    /// </summary>
    public static readonly StyledProperty<Dimension> PushDistanceProperty =
        AvaloniaProperty.Register<Drawer, Dimension>(nameof(PushDistance),
            new Dimension(40, DimensionUnitType.Percentage),
            validate: static value => double.IsFinite(value.Value) && value.Value >= 0 &&
                                      (value.IsAbsolute || (value.IsPercentage && value.Value <= 100)));

    /// <summary>
    /// Identifies the <see cref="EdgeBorderColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> EdgeBorderColorProperty =
        AvaloniaProperty.Register<Drawer, IBrush?>(nameof(EdgeBorderColor));

    /// <summary>
    /// Identifies the <see cref="EdgeBorderThickness" /> property.
    /// </summary>
    public static readonly StyledProperty<double> EdgeBorderThicknessProperty =
        AvaloniaProperty.Register<Drawer, double>(nameof(EdgeBorderThickness));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Drawer>();

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        AvaloniaProperty.Register<Drawer, AbstractMotion?>(nameof(OpenMotion));

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        AvaloniaProperty.Register<Drawer, AbstractMotion?>(nameof(CloseMotion));
    
    /// <summary>
    /// The body content shown below the header. XAML children of the drawer become this value.
    /// Use <see cref="ContentTemplate" /> to build the visuals of a value that is not a control.
    /// </summary>
    [Content]
    [DependsOn(nameof(ContentTemplate))]
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="Content" />. When it is <see langword="null" />, the content
    /// presenter falls back to its default presentation of the value.
    /// </summary>
    public IDataTemplate? ContentTemplate
    {
        get => GetValue(ContentTemplateProperty);
        set => SetValue(ContentTemplateProperty, value);
    }

    /// <summary>
    /// Insets the body (<see cref="Content" />) from the inner edge of the panel. The header and the footer are
    /// not affected; they use their own tokens.
    /// The theme sets the value from <see cref="DrawerToken.ContentPadding" />; an explicit value replaces it.
    /// </summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>
    /// Whether the drawer is shown. Setting it opens or closes the drawer; the change takes effect when the control
    /// is attached, and a drawer that is set open beforehand opens on attachment.
    /// The property binds two-way by default, so a mask click or the close button that closes the drawer also updates
    /// the bound source.
    /// </summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>
    /// The edge of the host area the drawer opens at. A Left or Right drawer stretches over the full height and uses
    /// <see cref="DialogSize" /> as its width; a Top or Bottom drawer stretches over the full width and uses it as
    /// its height. The value can be changed while the drawer is open.
    /// </summary>
    public DrawerPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// The control whose area the drawer opens in. The presentation layer that hosts the mask and the panel is
    /// resolved from it, and a percentage <see cref="DialogSize" /> is resolved against its visible size.
    /// A <see cref="TopLevel" /> opens the drawer in that TopLevel's own presentation layer; another control scopes
    /// the drawer to that control. The value can be changed while the drawer is open.
    /// Without a value, a drawer nested in another drawer follows the parent drawer's value, and any other drawer
    /// opens on its nearest <see cref="TopLevel" /> ancestor.
    /// </summary>
    public Control? OpenOn
    {
        get => GetValue(OpenOnProperty);
        set => SetValue(OpenOnProperty, value);
    }

    /// <summary>
    /// Whether the mask that dims the host area is shown while the drawer is open.
    /// </summary>
    public bool IsMaskVisible
    {
        get => GetValue(IsMaskVisibleProperty);
        set => SetValue(IsMaskVisibleProperty, value);
    }

    /// <summary>
    /// Whether the close button is shown at the start of the header.
    /// </summary>
    public bool IsCloseButtonVisible
    {
        get => GetValue(IsCloseButtonVisibleProperty);
        set => SetValue(IsCloseButtonVisibleProperty, value);
    }

    /// <summary>
    /// Whether pressing and releasing the same pointer on the mask closes the drawer.
    /// Only the active drawer can dismiss itself. A pinned or disabled drawer ignores the request.
    /// </summary>
    public bool IsMaskDismissEnabled
    {
        get => GetValue(IsMaskDismissEnabledProperty);
        set => SetValue(IsMaskDismissEnabledProperty, value);
    }

    /// <summary>
    /// Whether dragging the inner edge or pressing arrow keys on it changes the drawer size. Defaults to false.
    /// </summary>
    public bool IsResizable
    {
        get => GetValue(IsResizableProperty);
        set => SetValue(IsResizableProperty, value);
    }

    /// <summary>
    /// Smallest resizable extent in device-independent units, limited by the host and the maximum. Defaults to zero.
    /// </summary>
    public double MinDialogSize
    {
        get => GetValue(MinDialogSizeProperty);
        set => SetValue(MinDialogSizeProperty, value);
    }

    /// <summary>
    /// Largest resizable extent in device-independent units. Defaults to positive infinity.
    /// </summary>
    public double MaxDialogSize
    {
        get => GetValue(MaxDialogSizeProperty);
        set => SetValue(MaxDialogSizeProperty, value);
    }

    /// <summary>
    /// Adds a handle that closes a bottom drawer when the user releases it at or beyond the drag threshold.
    /// Defaults to <see langword="false" />. Pinned drawers return to their open position.
    /// </summary>
    public bool IsDragToCloseEnabled
    {
        get => GetValue(IsDragToCloseEnabledProperty);
        set => SetValue(IsDragToCloseEnabledProperty, value);
    }

    /// <summary>
    /// Keeps the drawer open for as long as it is <see langword="true" />: the mask, close button and drag handle
    /// cannot change <see cref="IsOpen" /> to <see langword="false" />. Setting <see cref="IsOpen" /> to
    /// <see langword="false" /> from code still closes the drawer.
    /// It is meant for semantic previews, which need the drawer to stay open. This matches the always-open state of
    /// the drawers in the semantic demos of upstream Ant Design.
    /// </summary>
    public bool IsPinnedOpen
    {
        get => GetValue(IsPinnedOpenProperty);
        set => SetValue(IsPinnedOpenProperty, value);
    }

    /// <summary>
    /// The text shown in the header of the drawer.
    /// </summary>
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// The footer content shown at the bottom of the panel, below a separator. The footer and its separator are
    /// shown only while this value is set. Use <see cref="FooterTemplate" /> to build the visuals.
    /// </summary>
    [DependsOn(nameof(FooterTemplate))]
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="Footer" />.
    /// </summary>
    public IDataTemplate? FooterTemplate
    {
        get => GetValue(FooterTemplateProperty);
        set => SetValue(FooterTemplateProperty, value);
    }

    /// <summary>
    /// The extra content at the end of the header, shown only while this value is set. Use
    /// <see cref="ExtraTemplate" /> to build its visuals.
    /// </summary>
    [DependsOn(nameof(ExtraTemplate))]
    public object? Extra
    {
        get => GetValue(ExtraProperty);
        set => SetValue(ExtraProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="Extra" />.
    /// </summary>
    public IDataTemplate? ExtraTemplate
    {
        get => GetValue(ExtraTemplateProperty);
        set => SetValue(ExtraTemplateProperty, value);
    }

    /// <summary>
    /// The size preset that selects the drawer size token bound to <see cref="DialogSize" />. The default is
    /// <see cref="CustomizableSizeType.Small" />. With <see cref="CustomizableSizeType.Custom" /> the small token is
    /// still used, so set <see cref="DialogSize" /> explicitly for a custom size.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// The size of the panel measured from its anchored edge: the width of a Left or Right drawer, the height of a
    /// Top or Bottom one. An absolute value is used as it is. A percentage is resolved against the visible size of
    /// <see cref="OpenOn" /> and follows when <see cref="OpenOn" /> resizes; while <see cref="OpenOn" /> is
    /// <see langword="null" /> the percentage is not resolved and the previous size stays in use.
    /// The theme binds the value to the size token selected by <see cref="SizeType" />. A local value takes
    /// precedence over the binding.
    /// </summary>
    public Dimension DialogSize
    {
        get => GetValue(DialogSizeProperty);
        set => SetValue(DialogSizeProperty, value);
    }

    /// <summary>
    /// The distance this panel moves when its most recently opened direct child shares its placement.
    /// Use a nonnegative length in device-independent pixels or a percentage of this panel's arranged
    /// width or height. The default is 40 percent. Zero keeps the panel in place.
    /// The theme binds the value to <see cref="DrawerToken.PushDistance" />; a local value takes precedence.
    /// </summary>
    public Dimension PushDistance
    {
        get => GetValue(PushDistanceProperty);
        set => SetValue(PushDistanceProperty, value);
    }

    /// <summary>
    /// The color of the border facing the underlying content.
    /// The theme binds the value to <see cref="DrawerToken.EdgeBorderColor" />, which is transparent by default, so
    /// the Ant Design rendering draws no border. A local value takes precedence over the binding.
    /// </summary>
    public IBrush? EdgeBorderColor
    {
        get => GetValue(EdgeBorderColorProperty);
        set => SetValue(EdgeBorderColorProperty, value);
    }

    /// <summary>
    /// The thickness of the border facing the underlying content.
    /// The theme binds the value to <see cref="DrawerToken.EdgeBorderThickness" />, which is 0 by default, so no
    /// border is drawn. A local value takes precedence over the binding.
    /// </summary>
    public double EdgeBorderThickness
    {
        get => GetValue(EdgeBorderThicknessProperty);
        set => SetValue(EdgeBorderThicknessProperty, value);
    }

    /// <summary>
    /// Whether the mask and the panel animate when the drawer opens and closes.
    /// A drawer nested in another drawer follows the parent drawer's value unless it sets its own.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// The opening motion. An explicit null disables this direction.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// The closing motion. An explicit null disables this direction.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the drawer has finished opening, after the open motion has completed.
    /// </summary>
    public event EventHandler? Opened;

    /// <summary>
    /// Raised when the drawer has finished closing, after the close motion has completed and the drawer container
    /// has left its presentation layer. <see cref="IsOpen" /> is already <see langword="false" />,
    /// and <see cref="CrossRootsChanged" /> follows right after.
    /// </summary>
    public event EventHandler? Closed;

    /// <summary>
    /// Raised when the set of visuals returned by <see cref="GetCrossRoots" /> changes: once the drawer
    /// container has been opened, after the drawer is closed, and when the drawer container is about to be
    /// released.
    /// </summary>
    public event EventHandler? CrossRootsChanged;

    /// <summary>
    /// Raised after a completed drag or keyboard adjustment changes the size. Read <see cref="DialogSize" />
    /// for the resulting absolute size.
    /// </summary>
    public event EventHandler? ResizeCompleted;

    #endregion

    #region 内部属性定义
    
    internal static readonly DirectProperty<Drawer, double> EffectiveDialogSizeProperty =
        AvaloniaProperty.RegisterDirect<Drawer, double>(nameof(EffectiveDialogSize),
            o => o.EffectiveDialogSize,
            (o, v) => o.EffectiveDialogSize = v);
    
    private double _effectiveDialogSize;

    internal double EffectiveDialogSize
    {
        get => _effectiveDialogSize;
        set => SetAndRaise(EffectiveDialogSizeProperty, ref _effectiveDialogSize, value);
    }

    #endregion

    private DrawerContainer? _container;
    private DrawerContainer? _openParent;
    private CompositeDisposable? _relayBindingDisposables;
    private IDisposable? _motionBinding;
    private OwnerTokenPropertyBindings? _drawerTokens;
    private Drawer? _hostParent;
    private event Action? EffectiveHostChanged;
    private Control? _presentationHost;
    private Control? _pendingHost;
    private Control? _openOnSizeChangedTarget;
    private int _visualTreeVersion;
    
    static Drawer()
    {
        SizeTypeProperty.OverrideDefaultValue<Drawer>(CustomizableSizeType.Small);
    }

    /// <summary>
    /// Returns the drawer that owns the drawer container surrounding the given element.
    /// </summary>
    /// <param name="element">
    /// A visual inside a drawer, for example part of its content.
    /// </param>
    /// <returns>
    /// The owning drawer, or <see langword="null" /> when no ancestor of the element is a drawer container, or
    /// when the owning drawer has already been collected.
    /// </returns>
    public static Drawer? GetDrawer(Visual element)
    {
        return element.FindAncestorOfType<DrawerContainer>()?.Owner;
    }

    /// <summary>
    /// Returns the container that holds the mask and the panel while it is hosted in a presentation layer.
    /// The container lives outside the visual tree of this control.
    /// </summary>
    /// <returns>
    /// A list containing the drawer container, or an empty list when the drawer has no hosted container.
    /// </returns>
    public IReadOnlyList<Visual> GetCrossRoots()
    {
        if (_container is not null && _container.GetVisualParent() is not null)
        {
            return [_container];
        }

        return Array.Empty<Visual>();
    }

    private void RaiseCrossRootsChanged()
    {
        CrossRootsChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Called when the control is attached to the visual tree. Creates the motion binding and the token bindings,
    /// resolves the presentation host and follows the motion setting of any parent drawer. Opens the drawer when
    /// <see cref="IsOpen" /> is already <see langword="true" />. Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _motionBinding?.Dispose();
        _motionBinding = this.ConfigureMotionBindingStyle();
        UpdateDrawerTokenBindings();
        _visualTreeVersion++;
        _hostParent = FindParentContainer()?.Owner;
        _relayBindingDisposables?.Dispose();
        _relayBindingDisposables = null;
        if (_hostParent is { } parentDrawer)
        {
            parentDrawer.EffectiveHostChanged += HandleParentHostChanged;
            // The enclosing drawer belongs to a different presentation root. Template priority
            // lets a nested drawer override the inherited motion setting.
            _relayBindingDisposables = new CompositeDisposable
            {
                BindUtils.RelayBind(parentDrawer, IsMotionEnabledProperty, this, IsMotionEnabledProperty,
                    BindingMode.Default, BindingPriority.Template)
            };
        }

        ScopeAwareAdornerLayer.SetAdornedElement(this, EffectiveHost);
        if (IsOpen)
        {
            Open();
        }
        else if (_container is { IsClosing: false } hosted && hosted.IsAttachedToVisualTree())
        {
            Close();
        }
    }

    /// <summary>
    /// Called when the control is detached from the visual tree. Disposes the motion binding, the token bindings,
    /// the parent drawer and host subscriptions and the size subscription, then
    /// posts the release of the drawer container. The container is kept when the control is attached again before
    /// that callback runs. Overrides must call the base implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _motionBinding?.Dispose();
        _motionBinding = null;
        _drawerTokens?.Dispose();
        _drawerTokens = null;
        var visualTreeVersion = ++_visualTreeVersion;
        if (_hostParent is not null)
        {
            _hostParent.EffectiveHostChanged -= HandleParentHostChanged;
            _hostParent = null;
        }
        ScopeAwareAdornerLayer.SetAdornedElement(this, null);
        _container?.CancelInput();
        ClearPresentationHost();
        _relayBindingDisposables?.Dispose();
        _relayBindingDisposables = null;
        ClearPendingHost();
        DetachOpenOnSizeChanged();
        if (_container is not null)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                if (visualTreeVersion == _visualTreeVersion && !this.IsAttachedToVisualTree())
                {
                    ReleaseDrawerContainer();
                }
            });
        }
    }

    private DrawerContainer? FindParentContainer()
    {
        for (var current = Parent; current is not null and not ScopeAwareAdornerLayer; current = current.Parent)
        {
            if (current is DrawerContainer container)
            {
                return container;
            }
        }
        return null;
    }

    internal Control? EffectiveHost => OpenOn ?? _hostParent?.EffectiveHost ?? TopLevel.GetTopLevel(this);

    private void HandleParentHostChanged()
    {
        if (OpenOn is null)
        {
            UpdateHost();
        }
    }

    private void UpdateHost()
    {
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }

        ScopeAwareAdornerLayer.SetAdornedElement(this, EffectiveHost);
        if (IsOpen)
        {
            Open();
        }
        EffectiveHostChanged?.Invoke();
    }

    private ScopeAwareAdornerLayer? ResolvePresentationLayer(Control openOn)
    {
        if (openOn is TopLevel topLevel &&
            TopLevelPresentationLayer.GetLayer(topLevel) is { } topLevelLayer)
        {
            return topLevelLayer;
        }

        // When OpenOn lies inside this drawer's own container, resolving from the anchor lands in the container's own
        // surface host, and the container would be moved into a layer inside itself, which closes a cycle in the visual
        // tree. Resolve from outside the container instead: the scoped host the container is currently in.
        var anchor = openOn;
        if (_container is { } container && container.IsVisualAncestorOf(anchor))
        {
            anchor = container;
        }

        return ContentPresentationLayer.GetLayer(anchor);
    }

    /// <summary>
    /// Called when a property of the control changes. Opens or closes the drawer when <see cref="IsOpen" /> changes
    /// while the control is attached. Keeps the effective size, the size subscription and the size token in step
    /// with <see cref="OpenOn" />, <see cref="DialogSize" />, <see cref="Placement" /> and
    /// <see cref="SizeType" />, and moves an open drawer when <see cref="OpenOn" /> changes. Overrides must call
    /// the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty && (!IsOpen || this.IsAttachedToVisualTree()))
        {
            if (IsOpen)
            {
                Open();
            }
            else
            {
                Close();
            }
        }

        if (change.Property == DialogSizeProperty || change.Property == IsResizableProperty ||
            change.Property == MinDialogSizeProperty || change.Property == MaxDialogSizeProperty ||
            change.Property == PlacementProperty)
        {
            ConfigureEffectiveDialogSize();
            ConfigureOpenOnSizeChangedSubscription();
        }

        if (change.Property == PlacementProperty && IsOpen)
        {
            _openParent?.NotifyChildDrawerPlacementChanged(this);
        }

        if (change.Property == SizeTypeProperty)
        {
            UpdateDialogSizeTokenBinding();
        }
        
        if (change.Property == OpenOnProperty)
        {
            UpdateHost();
        }
        else if (change.Property == IsPinnedOpenProperty || change.Property == IsEffectivelyEnabledProperty ||
                 change.Property == IsMaskDismissEnabledProperty)
        {
            _container?.CancelInput();
        }
    }

    private void HandleOpenOnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        ConfigureEffectiveDialogSize();
    }

    #region 内部协作 API

    internal void NotifyResizeCompleted() => ResizeCompleted?.Invoke(this, EventArgs.Empty);

    internal double ConstrainDialogSize(double value)
    {
        var limit = Math.Min(MaxDialogSize, GetHostExtent());
        return Math.Clamp(value, Math.Min(limit, MinDialogSize), limit);
    }

    /// <summary>
    /// Requests a user close while preserving the binding on <see cref="IsOpen" />.
    /// </summary>
    internal void RequestUserClose()
    {
        if (IsOpen && !IsPinnedOpen && IsEffectivelyEnabled && _container?.IsChildBranchPinned != true)
        {
            SetCurrentValue(IsOpenProperty, false);
        }
    }

    #endregion

    internal bool IsOnActiveBranch => _openParent is null || _openParent.IsActiveChild(this);
    internal bool IsBranchPinned => IsPinnedOpen || _container?.IsChildBranchPinned == true;
    internal bool IsPresented => IsOpen && _container?.IsAttachedToVisualTree() == true;

    internal void CancelBranchInput()
    {
        _container?.CancelInput();
    }

    private void Open()
    {
        ClearPendingHost();
        // Injecting a scoped layer can synchronously reparent the content and reapply the IsOpen binding.
        // Only the attachment that survived resolution can start a presentation.
        var version = _visualTreeVersion;
        var host = EffectiveHost;
        if (host is null || !host.IsAttachedToVisualTree())
        {
            WaitForHost(host);
            return;
        }

        var layer = ResolvePresentationLayer(host);
        if (version != _visualTreeVersion || !IsOpen || !ReferenceEquals(host, EffectiveHost))
        {
            return;
        }

        if (layer is null)
        {
            WaitForHost(host);
            return;
        }

        if (!ReferenceEquals(_presentationHost, host))
        {
            ClearPresentationHost();
            _presentationHost = host;
            host.DetachedFromVisualTree += HandleHostDetached;
        }
        ConfigureEffectiveDialogSize();
        ConfigureOpenOnSizeChangedSubscription();
        if (_container is { IsClosing: false } hosted && (hosted.IsAttachedToVisualTree() || hosted.IsSuspended))
        {
            var suspended = hosted.IsSuspended;
            SetOpenParent(FindParentContainer());
            hosted.UpdateHost(this, layer);
            if (suspended)
            {
                RaiseCrossRootsChanged();
            }
            _openParent?.RefreshChildState();
            return;
        }

        NotifyBeforeOpen(layer);
        if (_container is null)
        {
            _container = new DrawerContainer();
            _container.BindToDrawer(this);
        }

        _container.Open(layer);
        _openParent?.RefreshChildState();
        RaiseCrossRootsChanged();
    }

    private void WaitForHost(Control? host)
    {
        ClearPresentationHost();
        ClearPendingHost();
        DetachOpenOnSizeChanged();
        if (host is not null)
        {
            _pendingHost = host;
            host.AttachedToVisualTree += HandleHostAttached;
        }
        SetOpenParent(FindParentContainer());
        if (_container?.SuspendHost() == true)
        {
            _openParent?.RefreshChildState();
            RaiseCrossRootsChanged();
        }
    }

    private void HandleHostDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (IsOpen && ReferenceEquals(sender, _presentationHost))
        {
            WaitForHost(_presentationHost);
        }
    }

    private void ClearPresentationHost()
    {
        if (_presentationHost is { } host)
        {
            _presentationHost = null;
            host.DetachedFromVisualTree -= HandleHostDetached;
        }
    }

    private void HandleHostAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (ReferenceEquals(sender, _pendingHost))
        {
            Open();
        }
    }

    private void ClearPendingHost()
    {
        if (_pendingHost is { } host)
        {
            _pendingHost = null;
            host.AttachedToVisualTree -= HandleHostAttached;
        }
    }

    private void Close()
    {
        ClearPendingHost();
        ClearPresentationHost();
        DetachOpenOnSizeChanged();
        _container?.CloseChildDrawers();
        if (_container?.GetVisualParent() is not ScopeAwareAdornerLayer layer)
        {
            SetOpenParent(null);
            if (_container?.CloseSuspendedHost() == true)
            {
                NotifyClosed();
            }
            return;
        }


        NotifyBeforeClose(layer);
        _container.Close(layer);
    }

    private void ReleaseDrawerContainer()
    {
        SetOpenParent(null);
        var container = _container;
        _container = null;
        Exception? notificationFailure = null;
        try
        {
            RaiseCrossRootsChanged();
        }
        catch (Exception exception)
        {
            notificationFailure = exception;
        }
        try
        {
            container?.Release();
        }
        catch (Exception releaseFailure) when (notificationFailure is not null)
        {
            throw new AggregateException(notificationFailure, releaseFailure);
        }
        if (notificationFailure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(notificationFailure).Throw();
        }
    }

    private void ConfigureOpenOnSizeChangedSubscription()
    {
        if (!IsOpen || (!DialogSize.IsPercentage && !IsResizable) || _presentationHost is null || !this.IsAttachedToVisualTree())
        {
            DetachOpenOnSizeChanged();
            return;
        }

        if (ReferenceEquals(_openOnSizeChangedTarget, _presentationHost))
        {
            return;
        }

        DetachOpenOnSizeChanged();
        _openOnSizeChangedTarget = _presentationHost;
        _openOnSizeChangedTarget.SizeChanged += HandleOpenOnSizeChanged;
    }

    private void DetachOpenOnSizeChanged()
    {
        if (_openOnSizeChangedTarget is null)
        {
            return;
        }

        _openOnSizeChangedTarget.SizeChanged -= HandleOpenOnSizeChanged;
        _openOnSizeChangedTarget = null;
    }

    /// <summary>
    /// Registers this drawer with its nearest containing panel before opening. The logical tree provides
    /// inherited data without replacing a local data context or binding. Overrides must call the base implementation.
    /// </summary>
    /// <param name="layer">
    /// The presentation layer that will host this drawer.
    /// </param>
    protected internal virtual void NotifyBeforeOpen(ScopeAwareAdornerLayer layer)
    {
        SetOpenParent(FindParentContainer());
    }

    /// <summary>
    /// Releases the parent panel's push before closing. Overrides must call the base implementation.
    /// </summary>
    /// <param name="layer">
    /// The presentation layer hosting this drawer.
    /// </param>
    protected virtual void NotifyBeforeClose(ScopeAwareAdornerLayer layer)
    {
        SetOpenParent(null);
    }

    private void SetOpenParent(DrawerContainer? parent)
    {
        if (ReferenceEquals(_openParent, parent))
        {
            return;
        }

        _openParent?.RemoveChildDrawer(this);
        _openParent = parent;
        parent?.AddChildDrawer(this);
    }

    /// <summary>
    /// Called by the drawer container when the drawer has finished opening. Raises <see cref="Opened" />. Call
    /// the base implementation to raise the event.
    /// </summary>
    protected internal virtual void NotifyOpened()
    {
        Opened?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Called by the drawer container when the drawer has finished closing and the container has left its
    /// presentation layer. Raises <see cref="Closed" /> and then <see cref="CrossRootsChanged" />. Call the
    /// base implementation to raise both events.
    /// </summary>
    protected internal virtual void NotifyClosed()
    {
        Closed?.Invoke(this, EventArgs.Empty);
        RaiseCrossRootsChanged();
    }
    
    private void UpdateDrawerTokenBindings()
    {
        _drawerTokens?.Dispose();
        // A theme setter on the owner has Style priority. The overlay needs the owner's scoped defaults
        // at Template priority, including when a size selector changes, so the four reads share one listener.
        var tokens = new OwnerTokenPropertyBindings(this, 4, BindingPriority.Template);
        _drawerTokens = tokens;
        var ownerType = GetType();
        try
        {
            tokens.Bind(0, PushDistanceProperty, ControlTokenResourceKey.Own(ownerType, DrawerTokenKey.PushDistance));
            tokens.Bind(1, EdgeBorderColorProperty, ControlTokenResourceKey.Own(ownerType, DrawerTokenKey.EdgeBorderColor));
            tokens.Bind(2, EdgeBorderThicknessProperty, ControlTokenResourceKey.Own(ownerType, DrawerTokenKey.EdgeBorderThickness));
            UpdateDialogSizeTokenBinding();
        }
        catch
        {
            _drawerTokens = null;
            tokens.Dispose();
            throw;
        }
    }

    private void UpdateDialogSizeTokenBinding()
    {
        var tokenKind = SizeType switch
        {
            CustomizableSizeType.Small  => DrawerTokenKey.SmallSize,
            CustomizableSizeType.Middle => DrawerTokenKey.MiddleSize,
            CustomizableSizeType.Large  => DrawerTokenKey.LargeSize,
            _                           => DrawerTokenKey.SmallSize
        };
        _drawerTokens?.Bind(3, DialogSizeProperty, ControlTokenResourceKey.Own(GetType(), tokenKind));
    }

    private double GetHostExtent()
    {
        if (EffectiveHost is not { } host)
        {
            return double.PositiveInfinity;
        }
        var size = TopLevelMarginBinder.GetVisibleFrameSize(host);
        return Placement is DrawerPlacement.Top or DrawerPlacement.Bottom ? size.Height : size.Width;
    }

    private void ConfigureEffectiveDialogSize()
    {
        if (DialogSize.IsPercentage && EffectiveHost == null)
        {
            return;
        }

        var size = DialogSize.IsPercentage ? DialogSize.Resolve(GetHostExtent()) : DialogSize.Value;
        SetCurrentValue(EffectiveDialogSizeProperty, IsResizable ? ConstrainDialogSize(size) : size);
    }
}
