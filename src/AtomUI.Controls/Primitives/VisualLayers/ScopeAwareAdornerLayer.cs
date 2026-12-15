using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// T3 content overlay layer: a canvas that draws adorners above the content of one scope. An adorner is
/// bound to its target by the attached <c>Adorner</c> property; the layer places it over the bounds of the
/// target and clips it to them. <see cref="GetLayer" /> returns the layer of a scope and injects one into
/// the scope host when the host has none.
/// </summary>
public class ScopeAwareAdornerLayer : Canvas
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <c>AdornedElement</c> attached property, which an adorner carries for the element it
    /// adorns. See <see cref="SetAdornedElement" />.
    /// </summary>
    public static readonly AttachedProperty<Visual?> AdornedElementProperty =
        AvaloniaProperty.RegisterAttached<ScopeAwareAdornerLayer, Visual, Visual?>("AdornedElement");

    /// <summary>
    /// Identifies the <c>Adorner</c> attached property, which an adorned element carries for its adorner.
    /// See <see cref="SetAdorner" />.
    /// </summary>
    public static readonly AttachedProperty<Control?> AdornerProperty =
        AvaloniaProperty.RegisterAttached<ScopeAwareAdornerLayer, Visual, Control?>("Adorner");

    /// <summary>
    /// Identifies the <see cref="LayerHost" /> property.
    /// </summary>
    public static readonly StyledProperty<Visual?> LayerHostProperty = AvaloniaProperty
        .Register<ScopeAwareAdornerLayer, Visual?>(nameof(LayerHost));

    /// <summary>
    /// The visual that owns the scope of this layer: a <c>ScrollContentPresenter</c>, a <c>ContentControl</c>
    /// (a <c>TopLevel</c> included) or a <c>VisualLayerManager</c>. The layer itself, or the wrapping panel
    /// that holds it, is attached under this visual. The layer injection and the creators of derived layers
    /// assign it; until then it is <see langword="null" />.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Scroll presenters keep this host even when their content or data template changes.
    /// </para>
    /// </remarks>
    public Visual? LayerHost
    {
        get => GetValue(LayerHostProperty);
        set => SetValue(LayerHostProperty, value);
    }

    #endregion

    #region 内部属性定义

    private static readonly AttachedProperty<AdornedElementInfo?> AdornedElementInfoProperty =
        AvaloniaProperty.RegisterAttached<ScopeAwareAdornerLayer, Visual, AdornedElementInfo?>("AdornedElementInfo");

    private static readonly AttachedProperty<ScopeAwareAdornerLayer?> CachedLayerProperty =
        AvaloniaProperty.RegisterAttached<ScopeAwareAdornerLayer, Visual, ScopeAwareAdornerLayer?>("CachedLayer");

    #endregion

    #region 内部协作 API

    internal static ScopeAwareAdornerLayer? GetOrInjectLayer(Layoutable layerHost)
    {
        if (layerHost.GetValue(CachedLayerProperty) is { } cached &&
            cached.GetVisualParent() is { } parent &&
            (ReferenceEquals(parent, layerHost) ||
             (layerHost is LayeredScrollContentPresenter && ReferenceEquals(parent.GetVisualParent(), layerHost))))
        {
            return cached;
        }

        var layer = FindAdornerLayer(layerHost) ?? InjectLayer(layerHost);
        // Only stable hosts keep a cache. A replaceable Content panel may outlive its visual root.
        if (layer is not null && layerHost is VisualLayerManager or LayeredScrollContentPresenter)
        {
            layerHost.SetValue(CachedLayerProperty, layer);
        }
        return layer;
    }

    #endregion

    static ScopeAwareAdornerLayer()
    {
        AdornedElementProperty.Changed.AddClassHandler<Visual>(HandleAdornedElementChanged);
        AdornerProperty.Changed.AddClassHandler<Visual>(HandleAdornerChanged);
    }

    /// <summary>
    /// Returns the element that the adorner <paramref name="control" /> adorns, or <see langword="null" /> when
    /// none is set.
    /// </summary>
    /// <param name="control">
    /// The adorner.
    /// </param>
    public static Visual? GetAdornedElement(Visual control)
    {
        return control.GetValue(AdornedElementProperty);
    }

    /// <summary>
    /// Sets the element that the adorner <paramref name="control" /> adorns.
    /// </summary>
    /// <param name="control">
    /// The adorner. The value is stored on it and does not propagate to its children.
    /// </param>
    /// <param name="adorned">
    /// The adorned element, or <see langword="null" /> to stop tracking the current one.
    /// </param>
    /// <remarks>
    /// <para>
    /// The layer sets the value when it adds an adorner and clears it when it removes the adorner. Setting it
    /// on an adorner that is already a child of a layer makes that layer track the new element: the adorner
    /// follows the bounds of the element and is clipped to them.
    /// </para>
    /// </remarks>
    public static void SetAdornedElement(Visual control, Visual? adorned)
    {
        control.SetValue(AdornedElementProperty, adorned);
    }

    /// <summary>
    /// Returns the content overlay layer of the scope that contains <paramref name="visual" />, and injects
    /// one into the scope host when the host has none.
    /// </summary>
    /// <param name="visual">
    /// A visual of the scope, usually the adorned element.
    /// </param>
    /// <returns>
    /// The layer of the scope, or <see langword="null" /> when no scope host can be resolved, for example
    /// because <paramref name="visual" /> is not attached to a visual tree.
    /// </returns>
    /// <remarks>
    /// <para>
    /// The nearest applicable scroll presenter or surface host wins. Otherwise an existing content overlay,
    /// a visual layer manager or the top level supplies the layer. Presentation layers are never shared
    /// with content adorners.
    /// </para>
    /// <para>
    /// Built-in scroll presenters leave the content and its template intact. Other scroll presenters and
    /// top levels without a layer manager may wrap the content to provide a host.
    /// </para>
    /// </remarks>
    public static ScopeAwareAdornerLayer? GetLayer(Visual visual)
    {
        var adorned = GetAdornedElement(visual);
        VisualLayerManager? manager = null;
        ScopeAwareAdornerLayer? containing = null;
        for (Visual? current = visual; current != null; current = current.GetVisualParent())
        {
            if (current is ScrollContentPresenter presenter &&
                (adorned is null || presenter.IsVisualAncestorOf(adorned)))
            {
                return GetOrInjectLayer(presenter);
            }

            if (current is VisualLayerManager candidate && !ReferenceEquals(current, visual))
            {
                manager ??= candidate;
                if (LayerLadder.GetIsSurfaceHost(candidate) &&
                    (adorned is null || candidate.IsVisualAncestorOf(adorned)))
                {
                    return GetOrInjectLayer(candidate);
                }
            }
            else if (current is ScopeAwareAdornerLayer layer)
            {
                containing ??= layer;
            }
        }

        // Presentation layers also derive from this class. Reusing one would put a watermark over a drawer.
        if (containing is not null && IsContentOverlayLayer(containing))
        {
            return containing;
        }

        Layoutable? host = manager ?? LayerLadder.FindContentLayerManager(visual);
        host ??= TopLevel.GetTopLevel(visual);
        return host is null ? null : GetOrInjectLayer(host);
    }

    /// <summary>
    /// Returns the adorner that <see cref="SetAdorner" /> set on <paramref name="visual" />, or
    /// <see langword="null" /> when it has none.
    /// </summary>
    /// <param name="visual">
    /// The adorned element.
    /// </param>
    public static Control? GetAdorner(Visual visual)
    {
        return visual.GetValue(AdornerProperty);
    }

    /// <summary>
    /// Sets the adorner that the content overlay layer of the scope draws over <paramref name="visual" />.
    /// </summary>
    /// <param name="visual">
    /// The adorned element. The value is stored on it and does not propagate to its children.
    /// </param>
    /// <param name="adorner">
    /// The adorner to show, or <see langword="null" /> to remove the current one. An element has one adorner,
    /// so setting another removes the previous one.
    /// </param>
    /// <remarks>
    /// <para>
    /// While <paramref name="visual" /> is attached to the visual tree, the adorner is a child of the layer
    /// that <see cref="GetLayer" /> resolves for it and a logical child of <paramref name="visual" />. The
    /// layer places the adorner over the bounds of the element and clips it to them.
    /// </para>
    /// <para>
    /// The adorner is added when the value is set on an attached element and each time the element attaches
    /// to the visual tree. It is removed when the value is replaced or cleared and each time the element
    /// detaches. Nothing is added while <see cref="GetLayer" /> finds no scope host for the element.
    /// </para>
    /// </remarks>
    public static void SetAdorner(Visual visual, Control? adorner)
    {
        visual.SetValue(AdornerProperty, adorner);
    }

    /// <summary>
    /// Measures every adorner with the size of the bounds snapshot of its adorned element, or with
    /// <paramref name="availableSize" /> while it has no snapshot. Returns a size of zero, so the layer adds
    /// no size to its host. An override must call this implementation, or the adorners are not measured.
    /// </summary>
    /// <param name="availableSize">
    /// The size available to the layer.
    /// </param>
    /// <returns>
    /// A size of zero.
    /// </returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var child in Children)
        {
            var tracking = child.GetValue(AdornedElementInfoProperty);
            child.Measure(tracking?.Bounds.Size ?? availableSize);
        }

        return default;
    }

    /// <summary>
    /// Places each adorner at the bounds of its target in layer coordinates. Children without a target
    /// use normal canvas positioning. Derived layers must call this implementation.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var child in Children)
        {
            if (child.GetValue(AdornedElementInfoProperty) is { } tracking)
            {
                tracking.Arrange(child);
            }
            else
            {
                ArrangeChild(child, finalSize);
            }
        }

        return finalSize;
    }

    /// <inheritdoc />
    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace)
        {
            foreach (Control child in e.OldItems!)
            {
                UpdateAdornedElement(child, null);
            }
        }

        base.ChildrenChanged(sender, e);
        if (e.Action is NotifyCollectionChangedAction.Add or NotifyCollectionChangedAction.Replace)
        {
            foreach (Control child in e.NewItems!)
            {
                if (ReferenceEquals(child.GetVisualParent(), this))
                {
                    UpdateAdornedElement(child, GetAdornedElement(child));
                }
            }
        }
    }

    private void UpdateAdornedElement(Visual adorner, Visual? adorned)
    {
        if (adorner.GetValue(AdornedElementInfoProperty) is { } previous)
        {
            if (ReferenceEquals(previous.Target, adorned))
            {
                return;
            }

            adorner.ClearValue(AdornedElementInfoProperty);
            previous.Dispose();
        }

        if (adorned is not null)
        {
            adorner.SetValue(AdornedElementInfoProperty, new AdornedElementInfo(this, adorned));
        }

        InvalidateMeasure();
    }

    private static void HandleAdornedElementChanged(Visual sender, AvaloniaPropertyChangedEventArgs e)
    {
        sender.GetVisualParent<ScopeAwareAdornerLayer>()?.UpdateAdornedElement(sender, e.NewValue as Visual);
    }

    private static void HandleAdornerChanged(Visual visual, AvaloniaPropertyChangedEventArgs e)
    {
        var oldAdorner = e.OldValue as Control;
        var newAdorner = e.NewValue as Control;

        if (Equals(oldAdorner, newAdorner))
        {
            return;
        }

        if (oldAdorner is { })
        {
            visual.AttachedToVisualTree   -= VisualOnAttachedToVisualTree;
            visual.DetachedFromVisualTree -= VisualOnDetachedFromVisualTree;
            Detach(visual, oldAdorner);
        }

        // Detach may synchronously lead the user to replace the adorner; only the instance that the property
        // points to now may enter the layer.
        if (!ReferenceEquals(GetAdorner(visual), newAdorner))
        {
            return;
        }

        if (newAdorner is { })
        {
            visual.AttachedToVisualTree   += VisualOnAttachedToVisualTree;
            visual.DetachedFromVisualTree += VisualOnDetachedFromVisualTree;
            Attach(visual, newAdorner);
        }
    }

    private static void Attach(Visual visual, Control adorner)
    {
        if (!visual.IsAttachedToVisualTree() || GetLayer(visual) is not { } layer ||
            !ReferenceEquals(GetAdorner(visual), adorner) || ReferenceEquals(adorner.GetVisualParent(), layer))
        {
            return;
        }

        // Both the attached property and the logical parent can synchronously replace this adorner.
        SetAdornedElement(adorner, visual);
        if (ReferenceEquals(GetAdorner(visual), adorner) && visual.IsAttachedToVisualTree())
        {
            adorner.SetLogicalParent(visual);
            if (ReferenceEquals(GetAdorner(visual), adorner) && visual.IsAttachedToVisualTree())
            {
                layer.Children.Add(adorner);
            }
        }
    }

    private static void Detach(Visual visual, Control adorner)
    {
        var layer = adorner.GetVisualParent<ScopeAwareAdornerLayer>();
        if (ReferenceEquals(GetAdornedElement(adorner), visual))
        {
            SetAdornedElement(adorner, null);
        }
        layer?.Children.Remove(adorner);
        if (ReferenceEquals(adorner.Parent, visual))
        {
            adorner.SetLogicalParent(null);
        }
    }

    private static void VisualOnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Visual visual)
        {
            var adorner = GetAdorner(visual);
            if (adorner is { })
            {
                Attach(visual, adorner);
            }
        }
    }

    private static void VisualOnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Visual visual)
        {
            var adorner = GetAdorner(visual);
            if (adorner is { })
            {
                Detach(visual, adorner);
            }
        }
    }

    private static ScopeAwareAdornerLayer CreateLayer(Layoutable host)
    {
        return new ScopeAwareAdornerLayer
        {
            LayerHost = host,
            ZIndex = LayerLadder.ContentOverlay
        };
    }

    private static ScopeAwareAdornerLayer? InjectLayer(Layoutable host)
    {
        if (host is VisualLayerManager manager)
        {
            var layer = CreateLayer(manager);
            LayerLadder.AddLayer(manager, layer, LayerLadder.ContentOverlay);
            return layer;
        }

        if (host is LayeredScrollContentPresenter presenter)
        {
            var panel = presenter.GetOrCreateLayerHost();
            var layer = CreateLayer(host);
            panel.Children.Add(layer);
            return layer;
        }

        if (host is ScrollContentPresenter scroll)
        {
            // A custom presenter has no separate layer slot. Retain the original template in the
            // closure and give each realization its own layer, never the previous panel's child.
            if (scroll.ContentTemplate is { } template)
            {
                scroll.SetCurrentValue(ContentPresenter.ContentTemplateProperty,
                    new FuncDataTemplate<object?>((value, _) =>
                    {
                        var wrapper = new Panel();
                        if (template.Build(value) is { } child)
                        {
                            wrapper.Children.Add(child);
                        }
                        wrapper.Children.Add(CreateLayer(scroll));
                        return wrapper;
                    }));
                return FindAdornerLayer(scroll);
            }
            if (scroll.Content is not Control content)
            {
                return null;
            }

            var offset = scroll.Offset;
            scroll.SetCurrentValue(ContentPresenter.ContentProperty, null);
            scroll.UpdateChild();
            var layer = CreateLayer(host);
            scroll.SetCurrentValue(ContentPresenter.ContentProperty, new Panel { Children = { content, layer } });
            if (scroll.FindAncestorOfType<ScrollViewer>() is { } viewer)
            {
                viewer.SetCurrentValue(ScrollViewer.OffsetProperty, offset);
            }
            return layer;
        }

        if (host is ContentControl owner)
        {
            var content = owner.Content;
            var template = owner.ContentTemplate;
            owner.SetCurrentValue(ContentControl.ContentProperty, null);
            owner.SetCurrentValue(ContentControl.ContentTemplateProperty, null);
            var panel = new Panel();
            if (content is Control control && template is null)
            {
                panel.Children.Add(control);
            }
            else if (content != null)
            {
                panel.Children.Add(new ContentPresenter { Content = content, ContentTemplate = template });
            }

            var layer = CreateLayer(host);
            panel.Children.Add(layer);
            owner.SetCurrentValue(ContentControl.ContentProperty, panel);
            return layer;
        }

        return null;
    }

    private static ScopeAwareAdornerLayer? FindAdornerLayer(Layoutable host)
    {
        var parent = host switch
        {
            VisualLayerManager manager => (Visual)manager,
            LayeredScrollContentPresenter presenter => presenter.GetOrCreateLayerHost(),
            ScrollContentPresenter scroll => scroll.Child,
            ContentControl owner => owner.Content as Control,
            _ => null
        };
        return parent is null ? null : FindContentOverlayChild(parent);
    }

    private static bool IsContentOverlayLayer(ScopeAwareAdornerLayer layer)
    {
        return layer.GetType() == typeof(ScopeAwareAdornerLayer);
    }

    /// <summary>
    /// Returns only T3 instances of the exact type: presentation layer subclasses (T5/T7) in the same host
    /// must not be reused as the content overlay layer.
    /// </summary>
    private static ScopeAwareAdornerLayer? FindContentOverlayChild(Visual parent)
    {
        foreach (var child in parent.GetVisualChildren())
        {
            if (child is ScopeAwareAdornerLayer layer && IsContentOverlayLayer(layer))
            {
                return layer;
            }
        }

        return null;
    }

    private sealed class AdornedElementInfo : IDisposable
    {
        private readonly ScopeAwareAdornerLayer _layer;
        private readonly List<Visual> _sources = new();
        private readonly EventHandler<AvaloniaPropertyChangedEventArgs> _geometryChanged;
        private RectangleGeometry? _clip;
        private IDisposable? _clipValue;

        public Visual Target { get; }
        public Rect Bounds { get; private set; }

        public AdornedElementInfo(ScopeAwareAdornerLayer layer, Visual target)
        {
            _layer = layer;
            Target = target;
            _geometryChanged = HandleGeometryChanged;
            ObservePaths();
            Bounds = GetBounds();
        }

        public void Arrange(Control child)
        {
            // The clip belongs to this attachment. An application clip keeps its own geometry and priority.
            if (_clip is null)
            {
                _clip = new RectangleGeometry();
                _clipValue = child.SetValue(ClipProperty, _clip, BindingPriority.Template);
            }

            var rect = new Rect(Bounds.Size);
            if (_clip.Rect != rect)
            {
                _clip.Rect = rect;
            }
            child.Arrange(Bounds);
        }

        public void Dispose()
        {
            Unsubscribe();
            _clipValue?.Dispose();
        }

        private void ObservePaths()
        {
            // A common scroll translation cancels out. Only the two paths below the common ancestor
            // can move the target relative to the layer.
            var common = Target.FindCommonVisualAncestor(_layer);
            Observe(Target);
            for (var current = Target; current != common && current.GetVisualParent() is { } parent && parent != common;
                 current = parent)
            {
                Observe(parent);
            }
            for (Visual? current = _layer; current != null && current != common; current = current.GetVisualParent())
            {
                Observe(current);
            }
        }

        private void Observe(Visual source)
        {
            _sources.Add(source);
            source.PropertyChanged += _geometryChanged;
            if (source.RenderTransform is IMutableTransform transform)
            {
                transform.Changed += HandleTransformChanged;
            }
        }

        private void Unsubscribe()
        {
            foreach (var source in _sources)
            {
                source.PropertyChanged -= _geometryChanged;
                if (source.RenderTransform is IMutableTransform transform)
                {
                    transform.Changed -= HandleTransformChanged;
                }
            }
            _sources.Clear();
        }

        private void HandleGeometryChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == VisualParentProperty)
            {
                Unsubscribe();
                ObservePaths();
            }
            else if (change.Property == RenderTransformProperty)
            {
                if (change.OldValue is IMutableTransform oldTransform)
                {
                    oldTransform.Changed -= HandleTransformChanged;
                }
                if (change.NewValue is IMutableTransform newTransform)
                {
                    newTransform.Changed += HandleTransformChanged;
                }
            }
            else if (change.Property != BoundsProperty && change.Property != RenderTransformOriginProperty &&
                     change.Property != HasMirrorTransformProperty)
            {
                return;
            }

            UpdateBounds();
        }

        private void HandleTransformChanged(object? sender, EventArgs e) => UpdateBounds();

        private Rect GetBounds()
        {
            if (Target.TransformToVisual(_layer) is not { } transform)
            {
                return default;
            }

            var size = Target.Bounds.Size;
            if (Target is Layoutable { IsArrangeValid: false } layoutable)
            {
                var measured = layoutable.DesiredSize.Deflate(layoutable.Margin);
                size = new Size(size.Width > 0 ? size.Width : measured.Width,
                    size.Height > 0 ? size.Height : measured.Height);
            }
            return new Rect(size).TransformToAABB(transform);
        }

        private void UpdateBounds()
        {
            var next = GetBounds();
            if (next == Bounds)
            {
                return;
            }

            var previous = Bounds;
            Bounds = next;
            if (previous.Size != next.Size)
            {
                _layer.InvalidateMeasure();
            }
            else
            {
                _layer.InvalidateArrange();
            }
        }
    }
}
