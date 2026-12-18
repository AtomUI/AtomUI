using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Selection;

namespace AtomUI.Controls;

/// <summary>
/// Presents a panel for each item. Selection determines which panels are expanded.
/// </summary>
public abstract class AbstractCollapse : SelectingItemsControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsAccordion" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAccordionProperty =
        AvaloniaProperty.Register<AbstractCollapse, bool>(nameof(IsAccordion));

    /// <summary>
    /// Whether at most one panel may be open. Enabling this keeps the first expanded panel in display
    /// order. The open panel can still be closed. The default allows multiple open panels.
    /// </summary>
    public bool IsAccordion
    {
        get => GetValue(IsAccordionProperty);
        set => SetValue(IsAccordionProperty, value);
    }

    #endregion

    static AbstractCollapse()
    {
        SelectionModeProperty.OverrideDefaultValue<AbstractCollapse>(SelectionMode.Multiple | SelectionMode.Toggle);
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<AbstractCollapse>(false);
    }

    protected AbstractCollapse()
    {
        Selection = new CollapseSelectionModel(this) { SingleSelect = IsAccordion };
    }

    /// <summary>
    /// Creates the panel for an entry supplied as data.
    /// </summary>
    protected abstract AbstractCollapseItem CreateCollapseItem();

    /// <summary>
    /// Determines initial expansion when data enters the collection. Recreating a container preserves
    /// the selection made since the item was added.
    /// </summary>
    protected virtual bool IsItemInitiallyExpanded(object? item) => item is ICollapseItemData { IsSelected: true };

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        CreateCollapseItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<AbstractCollapseItem>(item, out recycleKey);

    /// <summary>
    /// Maps data to the title and body. An item supplied as a panel keeps its own content and bindings.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is not AbstractCollapseItem panel || ReferenceEquals(container, item))
        {
            return;
        }

        // ItemsControl applies ItemTemplate to the header of a HeaderedContentControl. Here it renders
        // the body, and the title comes from the data contract even when DataContext was assigned first.
        if (!panel.IsSet(ContentControl.ContentProperty))
        {
            panel.SetCurrentValue(ContentControl.ContentProperty, item);
        }
        if (!panel.IsSet(HeaderedContentControl.HeaderProperty))
        {
            var title = item switch
            {
                ICollapseItemData data => data.Header,
                IHeadered headered => headered.Header,
                IReadOnlyHeadered headered => headered.Header,
                Visual => null,
                _ => item
            };
            panel.SetCurrentValue(HeaderedContentControl.HeaderProperty, title);
        }
        if (item is ICollapseItemData dataItem)
        {
            if (!panel.IsSet(IsEnabledProperty))
            {
                panel.SetCurrentValue(IsEnabledProperty, dataItem.IsEnabled);
            }
            if (!panel.IsSet(AbstractCollapseItem.IsExpandIconVisibleProperty))
            {
                panel.SetCurrentValue(AbstractCollapseItem.IsExpandIconVisibleProperty, dataItem.IsExpandIconVisible);
            }
        }
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        // Resolve competing inline declarations before the base class publishes a selection change.
        if (IsAccordion && Selection.SelectedIndex is >= 0 and var current && current < index &&
            container.GetValue(IsSelectedProperty))
        {
            container.SetCurrentValue(IsSelectedProperty, false);
        }
        base.ContainerForItemPreparedOverride(container, item, index);
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (!ReferenceEquals(container, ItemFromContainer(container)))
        {
            base.ClearContainerForItemOverride(container);
            container.ClearValue(IsEnabledProperty);
            container.ClearValue(AbstractCollapseItem.IsExpandIconVisibleProperty);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsAccordionProperty)
        {
            // SingleSelect keeps SelectedIndex, which can differ from the first expanded panel in display order.
            if (IsAccordion && Selection.Count > 1)
            {
                Selection.SelectedIndex = Selection.SelectedIndexes.Min();
            }
            SelectionMode = IsAccordion
                ? SelectionMode.Single | SelectionMode.Toggle
                : SelectionMode.Multiple | SelectionMode.Toggle;
        }
    }

    // Container preparation repeats on template changes. Only a source change can introduce new
    // initial selections. A move preserves the expanded positions even for equal-valued entries.
    private sealed class CollapseSelectionModel(AbstractCollapse owner) : SelectionModel<object?>, ISelectionModel
    {
        IEnumerable? ISelectionModel.Source
        {
            get => Source;
            set
            {
                if (ReferenceEquals(Source, value))
                {
                    return;
                }
                Source = value;
                SelectInitialItems(0, ItemsView?.Count ?? 0);
            }
        }

        protected override void OnSourceCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Move && e.OldItems is { } moved &&
                e.OldStartingIndex >= 0 && e.NewStartingIndex >= 0)
            {
                var selected = SelectedIndexes.Where(i => i >= e.OldStartingIndex &&
                    i < e.OldStartingIndex + moved.Count).ToArray();
                base.OnSourceCollectionChanged(e);
                foreach (var index in selected)
                {
                    Select(e.NewStartingIndex + index - e.OldStartingIndex);
                }
                return;
            }

            base.OnSourceCollectionChanged(e);
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                SelectInitialItems(0, ItemsView?.Count ?? 0);
            }
            else if (e.NewStartingIndex >= 0 && e.NewItems is { } added)
            {
                SelectInitialItems(e.NewStartingIndex, added.Count);
            }
        }

        private void SelectInitialItems(int start, int count)
        {
            for (var i = start; i < start + count; ++i)
            {
                if (SingleSelect && SelectedIndex >= 0)
                {
                    return;
                }
                if (owner.IsItemInitiallyExpanded(ItemsView![i]))
                {
                    Select(i);
                    if (SingleSelect)
                    {
                        return;
                    }
                }
            }
        }
    }
}
