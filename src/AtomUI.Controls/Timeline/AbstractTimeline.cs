using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Lists events along an axis. The optional pending event has its own container,
/// outside the collection and index space managed by the item generator.
/// </summary>
public abstract class AbstractTimeline : ItemsControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Mode" /> property.
    /// </summary>
    public static readonly StyledProperty<TimelineMode> ModeProperty =
        AvaloniaProperty.Register<AbstractTimeline, TimelineMode>(nameof(Mode), TimelineMode.Start);

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<AbstractTimeline>();

    /// <summary>
    /// Identifies the <see cref="IsReverse" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReverseProperty =
        AvaloniaProperty.Register<AbstractTimeline, bool>(nameof(IsReverse));

    /// <summary>
    /// Identifies the <see cref="Pending" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> PendingProperty =
        AvaloniaProperty.Register<AbstractTimeline, object?>(nameof(Pending));

    /// <summary>
    /// Identifies the <see cref="PendingTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> PendingTemplateProperty =
        AvaloniaProperty.Register<AbstractTimeline, IDataTemplate?>(nameof(PendingTemplate));

    /// <summary>
    /// Identifies the <see cref="PendingIconTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IconTemplate?> PendingIconTemplateProperty =
        AvaloniaProperty.Register<AbstractTimeline, IconTemplate?>(nameof(PendingIconTemplate));

    /// <summary>
    /// The side of the axis on which to place event content. Defaults to <see cref="TimelineMode.Start" />.
    /// Alternate starts at the first visible event in display order.
    /// </summary>
    public TimelineMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// Direction of the event axis. Defaults to vertical. Horizontal events receive equal shares of the available width.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// When true, shows the pending event first and the remaining events in reverse order.
    /// Defaults to false. Source indices and the collection itself stay unchanged.
    /// </summary>
    public bool IsReverse
    {
        get => GetValue(IsReverseProperty);
        set => SetValue(IsReverseProperty, value);
    }

    /// <summary>
    /// Content of an extra event after the last source item, or null to omit it.
    /// It also works with ItemsSource and never contributes to ItemCount.
    /// </summary>
    public object? Pending
    {
        get => GetValue(PendingProperty);
        set => SetValue(PendingProperty, value);
    }

    /// <summary>
    /// Template for <see cref="Pending" />. Null uses regular content presentation independently of ItemTemplate.
    /// </summary>
    public IDataTemplate? PendingTemplate
    {
        get => GetValue(PendingTemplateProperty);
        set => SetValue(PendingTemplateProperty, value);
    }

    /// <summary>
    /// Creates the pending icon. The desktop theme supplies a spinning icon by default.
    /// Custom templates own their animation. An explicit null shows a dot.
    /// </summary>
    public IconTemplate? PendingIconTemplate
    {
        get => GetValue(PendingIconTemplateProperty);
        set => SetValue(PendingIconTemplateProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void UpdatePending(TimelineStackPanel panel)
    {
        if (Pending is null)
        {
            ReleasePending(panel);
            return;
        }

        var item = panel.PendingItem;
        if (item is null)
        {
            item = CreatePendingItem();
            item.IsPending = true;
            LogicalChildren.Add(item);
            panel.SetPending(item);
        }
        item.ContentTemplate = PendingTemplate;
        item.Content = Pending;
        item.IndicatorIconTemplate = PendingIconTemplate;
    }

    internal void ReleasePending(TimelineStackPanel panel)
    {
        if (panel.PendingItem is { } item)
        {
            panel.SetPending(null);
            LogicalChildren.Remove(item);
            item.ClearValue(ContentControl.ContentTemplateProperty);
            item.ClearValue(ContentControl.ContentProperty);
            item.ClearValue(AbstractTimelineItem.IndicatorIconTemplateProperty);
            item.IsPending = false;
            item.ClearPosition();
        }
    }

    // Container generation can insert a whole batch before the next measure. Compute
    // positions once over the materialized children, including the independent pending node.
    internal void ProjectPositions(IReadOnlyList<Visual> items, int visibleCount, bool hasLabels, int firstChanged)
    {
        var reverse = IsReverse;
        var pendingLast = !reverse && items.Count > 0 &&
                          items[^1] is AbstractTimelineItem { IsPending: true, IsVisible: true };
        var index = visibleCount - 1;
        for (var i = reverse ? 0 : items.Count - 1; i >= 0 && i < items.Count; i += reverse ? 1 : -1)
        {
            var item = (AbstractTimelineItem)items[i];
            if (!item.IsVisible)
            {
                item.ClearPosition();
                continue;
            }

            item.SetPosition(Orientation, Mode, index, visibleCount, hasLabels, pendingLast && index == visibleCount - 2);
            // In source order only the preceding visible item can gain or lose
            // a last-item or pending-neighbor state. Reversal changes the entire prefix.
            if (!reverse && i < firstChanged)
            {
                break;
            }
            index--;
        }
    }

    #endregion

    static AbstractTimeline()
    {
        OrientationProperty.OverrideDefaultValue<AbstractTimeline>(Orientation.Vertical);
        AffectsMeasure<AbstractTimeline>(ModeProperty, OrientationProperty, IsReverseProperty);
    }

    /// <summary>
    /// Creates an empty, unparented container for the pending event. The timeline supplies
    /// content and templates and retires the container when the pending event ends.
    /// </summary>
    protected abstract AbstractTimelineItem CreatePendingItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<AbstractTimelineItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is AbstractTimelineItem item)
        {
            item.ClearPosition();
        }
        base.ClearContainerForItemOverride(container);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (ItemsPanelRoot is not TimelineStackPanel panel)
        {
            return;
        }
        if (change.Property == PendingProperty || change.Property == PendingTemplateProperty ||
            change.Property == PendingIconTemplateProperty)
        {
            if (panel.IsAttachedToVisualTree())
            {
                UpdatePending(panel);
            }
        }
        else if (change.Property == IsReverseProperty || change.Property == OrientationProperty || change.Property == ModeProperty)
        {
            panel.InvalidatePositions();
        }
    }
}
