using System.Reactive.Disposables;
using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Metadata;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Determines when a deferred template first builds its control on the UI thread.
/// </summary>
public enum DeferredLoadMode
{
    /// <summary>
    /// Build synchronously when attached, even if the control is hidden.
    /// </summary>
    Immediate,

    /// <summary>
    /// Build at background dispatcher priority once the control and its ancestors are visible.
    /// </summary>
    OnVisible,

    /// <summary>
    /// Wait for effective visibility and an intersection with the layout viewport before scheduling the build.
    /// </summary>
    OnViewport
}

/// <summary>
/// Determines how long an instance built from a deferred template remains available.
/// </summary>
public enum DeferredContentRetention
{
    /// <summary>
    /// Release the instance on detach. Hiding or scrolling out of view preserves it.
    /// </summary>
    WhileAttached,

    /// <summary>
    /// Release the instance on detach or when the host or an ancestor becomes hidden.
    /// Even immediate loading waits for visibility with this policy.
    /// </summary>
    WhileVisible,

    /// <summary>
    /// Keep the instance across detach and reattachment until the template is replaced or cleared.
    /// </summary>
    UntilTemplateChanges
}

/// <summary>
/// Hosts one template-created control and defers its construction until the requested loading condition.
/// The host disposes the root of its template if it implements <see cref="IDisposable" /> when released.
/// </summary>
/// <remarks>
/// Reserve space with a size or minimum size when using a scrolling layout. Before loading, an auto-sized
/// axis can be empty and its origin determines viewport entry. Leaving the viewport never unloads content.
/// </remarks>
public sealed class DeferredContentControl : Control
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<ITemplate<Control>?> ContentTemplateProperty =
        AvaloniaProperty.Register<DeferredContentControl, ITemplate<Control>?>(nameof(ContentTemplate));

    /// <summary>
    /// Identifies the <see cref="LoadMode" /> property.
    /// </summary>
    public static readonly StyledProperty<DeferredLoadMode> LoadModeProperty =
        AvaloniaProperty.Register<DeferredContentControl, DeferredLoadMode>(nameof(LoadMode),
            DeferredLoadMode.OnViewport, validate: static mode => Enum.IsDefined(mode));

    /// <summary>
    /// Identifies the <see cref="Retention" /> property.
    /// </summary>
    public static readonly StyledProperty<DeferredContentRetention> RetentionProperty =
        AvaloniaProperty.Register<DeferredContentControl, DeferredContentRetention>(nameof(Retention),
            DeferredContentRetention.WhileAttached, validate: static policy => Enum.IsDefined(policy));

    /// <summary>
    /// Identifies the read-only <see cref="Content" /> property.
    /// </summary>
    public static readonly DirectProperty<DeferredContentControl, Control?> ContentProperty =
        AvaloniaProperty.RegisterDirect<DeferredContentControl, Control?>(nameof(Content), host => host.Content);

    /// <summary>
    /// The template that creates a new, unparented control on each build. Defaults to <see langword="null" />.
    /// Changing or clearing the template releases its previous instance and invalidates measurement.
    /// </summary>
    [Content]
    public ITemplate<Control>? ContentTemplate
    {
        get => GetValue(ContentTemplateProperty);
        set => SetValue(ContentTemplateProperty, value);
    }

    /// <summary>
    /// When to build missing content. Defaults to <see cref="DeferredLoadMode.OnViewport" />.
    /// Changing the mode preserves an existing instance.
    /// </summary>
    public DeferredLoadMode LoadMode
    {
        get => GetValue(LoadModeProperty);
        set => SetValue(LoadModeProperty, value);
    }

    /// <summary>
    /// When to release the built control. Defaults to <see cref="DeferredContentRetention.WhileAttached" />.
    /// </summary>
    public DeferredContentRetention Retention
    {
        get => GetValue(RetentionProperty);
        set => SetValue(RetentionProperty, value);
    }

    private Control? _content;

    /// <summary>
    /// The current template root, or <see langword="null" /> before creation and after release.
    /// </summary>
    public Control? Content => _content;

    #endregion

    private ViewportObserver? _viewport;
    private CompositeDisposable? _visibility;
    private DispatcherOperation? _pendingBuild;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveLoadCondition();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopObserving();
        if (Retention != DeferredContentRetention.UntilTemplateChanges)
        {
            ReleaseContent();
        }
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentTemplateProperty || change.Property == LoadModeProperty ||
            change.Property == RetentionProperty)
        {
            StopObserving();
            if (change.Property == ContentTemplateProperty ||
                (!this.IsAttachedToVisualTree() && Retention != DeferredContentRetention.UntilTemplateChanges))
            {
                ReleaseContent();
            }
            ObserveLoadCondition();
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        _viewport?.Update();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _content?.Measure(availableSize);
        return _content?.DesiredSize ?? default;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        _content?.Arrange(new Rect(finalSize));
        return finalSize;
    }

    private void ObserveLoadCondition()
    {
        if (ContentTemplate is null || !this.IsAttachedToVisualTree())
        {
            return;
        }

        // The viewport observer already tracks ancestor visibility. A retained instance only
        // needs a visibility subscription if hiding it must release the content.
        if (_content is null && LoadMode == DeferredLoadMode.OnViewport)
        {
            _viewport ??= new ViewportObserver(this, ViewportObserver.Intersects, HandleViewportChanged);
        }
        else if (Retention == DeferredContentRetention.WhileVisible ||
                 (_content is null && LoadMode == DeferredLoadMode.OnVisible))
        {
            if (_visibility is null)
            {
                _visibility = new CompositeDisposable();
                this.TrackEffectiveVisibility(HandleVisibilityChanged, _visibility);
            }
        }
        else if (_content is null)
        {
            BuildContent();
        }
    }

    private void HandleVisibilityChanged(bool visible)
    {
        if (!visible)
        {
            CancelBuild();
            if (_content is not null)
            {
                StopObserving();
                ReleaseContent();
                ObserveLoadCondition();
            }
        }
        else if (_content is null)
        {
            if (LoadMode == DeferredLoadMode.Immediate)
            {
                BuildContent();
            }
            else
            {
                ScheduleBuild();
            }
        }
    }

    private void HandleViewportChanged(bool visible)
    {
        if (visible)
        {
            ScheduleBuild();
        }
        else
        {
            CancelBuild();
        }
    }

    private void ScheduleBuild()
    {
        _pendingBuild ??= Dispatcher.InvokeAsync(BuildContent, DispatcherPriority.Background);
    }

    private void CancelBuild()
    {
        _pendingBuild?.Abort();
        _pendingBuild = null;
    }

    private void StopObserving()
    {
        CancelBuild();
        _viewport?.Dispose();
        _viewport = null;
        _visibility?.Dispose();
        _visibility = null;
    }

    private bool CanBuild(ITemplate<Control> template)
    {
        if (!ReferenceEquals(template, ContentTemplate) || _content is not null || !this.IsAttachedToVisualTree())
        {
            return false;
        }
        return LoadMode switch
        {
            DeferredLoadMode.Immediate => Retention != DeferredContentRetention.WhileVisible || IsEffectivelyVisible,
            DeferredLoadMode.OnVisible => IsEffectivelyVisible,
            DeferredLoadMode.OnViewport => IsEffectivelyVisible && _viewport is { IsInViewport: true },
            _ => false
        };
    }

    private void BuildContent()
    {
        _pendingBuild = null;
        if (ContentTemplate is not { } template || !CanBuild(template))
        {
            return;
        }

        var child = template.Build();
        if (child is null || child.Parent is not null || child.GetVisualParent() is not null || ReferenceEquals(child, this))
        {
            throw new InvalidOperationException("A deferred template must create a new, unparented control.");
        }

        // Both the factory and the child's attachment handlers can replace the template synchronously.
        // Publish only the root that still belongs to this request.
        if (!CanBuild(template))
        {
            (child as IDisposable)?.Dispose();
            return;
        }
        LogicalChildren.Add(child);
        VisualChildren.Add(child);
        if (!CanBuild(template))
        {
            VisualChildren.Remove(child);
            LogicalChildren.Remove(child);
            (child as IDisposable)?.Dispose();
            return;
        }

        StopObserving();
        SetAndRaise(ContentProperty, ref _content, child);
        InvalidateMeasure();
        ObserveLoadCondition();
    }

    private void ReleaseContent()
    {
        if (_content is not { } child)
        {
            return;
        }

        _content = null;
        VisualChildren.Remove(child);
        LogicalChildren.Remove(child);
        InvalidateMeasure();
        if (_content is null)
        {
            RaisePropertyChanged(ContentProperty, child, null);
        }
        (child as IDisposable)?.Dispose();
    }
}
