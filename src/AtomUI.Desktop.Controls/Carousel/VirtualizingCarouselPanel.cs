using System.Collections.Specialized;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Logging;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

// Page changes come from selection. A second scroll offset would allow layout and selection to disagree.
internal sealed class VirtualizingCarouselPanel : VirtualizingPanel
{
    private readonly record struct Page(Control Container, int Index, object? RecycleKey);

    private static readonly object OwnContainer = new();
    private Page? _current;
    private Page? _outgoing;
    private Page? _spare;
    private CancellationTokenSource? _transition;

    private bool? _pendingForward;
    private bool _transitionForward;

    internal void NotifySelectionChanged(bool? forward)
    {
        _pendingForward = forward;
        EndTransition();
    }

    internal void EndTransition()
    {
        var transition = _transition;
        _transition = null;
        transition?.Cancel();
        if (_outgoing is { } page)
        {
            _outgoing = null;
            Release(page);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _pendingForward = null;
        EndTransition();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnItemsControlChanged(ItemsControl? oldValue)
    {
        _pendingForward = null;
        if (oldValue is not null)
        {
            var transition = _transition;
            _transition = null;
            transition?.Cancel();
            ClearGenerated(oldValue, _outgoing);
            ClearGenerated(oldValue, _current);
            _current = _outgoing = _spare = null;
        }
        base.OnItemsControlChanged(oldValue);
    }

    protected override void OnItemsChanged(IReadOnlyList<object?> items, NotifyCollectionChangedEventArgs e)
    {
        _pendingForward = null;
        base.OnItemsChanged(items, e);
        EndTransition();
        if (_current is { } page)
        {
            var index = page.Index;
            var count = e.OldItems?.Count ?? 0;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add when e.NewStartingIndex <= index:
                    index += e.NewItems!.Count;
                    break;
                case NotifyCollectionChangedAction.Remove:
                case NotifyCollectionChangedAction.Replace:
                case NotifyCollectionChangedAction.Move:
                    if (e.OldStartingIndex < 0)
                    {
                        index = -1;
                    }
                    else if (index >= e.OldStartingIndex && index < e.OldStartingIndex + count)
                    {
                        index = e.Action == NotifyCollectionChangedAction.Move
                            ? e.NewStartingIndex + index - e.OldStartingIndex : -1;
                    }
                    else
                    {
                        if (index >= e.OldStartingIndex + count)
                        {
                            index -= count;
                        }
                        if (e.NewStartingIndex >= 0 && index >= e.NewStartingIndex)
                        {
                            index += e.NewItems!.Count;
                        }
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    index = -1;
                    break;
            }

            if (index < 0 || index >= items.Count)
            {
                _current = null;
                Release(page);
            }
            else if (index != page.Index)
            {
                _current = page with { Index = index };
                ItemContainerGenerator!.ItemContainerIndexChanged(page.Container, page.Index, index);
            }
        }
        InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (ItemsControl is not Carousel owner)
        {
            return default;
        }

        var index = owner.SelectedIndex;
        var forward = _pendingForward;
        _pendingForward = null;
        if (_current?.Index != index)
        {
            EndTransition();
            var hasTarget = index >= 0 && index < Items.Count;
            if (_current is { } current)
            {
                _current = null;
                if (hasTarget && owner.IsTransitionEnabled && this.IsAttachedToVisualTree())
                {
                    // Relative moves retain their direction across wraparound. Direct selections follow index order.
                    _transitionForward = forward ?? index > current.Index;
                    _outgoing = current;
                }
                else if (hasTarget && current.RecycleKey is not null &&
                         !ReferenceEquals(current.RecycleKey, OwnContainer) &&
                         ItemContainerGenerator!.NeedsContainer(Items[index], index, out var key) &&
                         Equals(current.RecycleKey, key))
                {
                    // Without an outgoing animation the same presentation surface can stay in its slot.
                    // Clear its previous item before preparing the new one, retaining the visual attachment.
                    ClearGenerated(owner, current);
                    Prepare(current.Container, Items[index], index, key);
                }
                else
                {
                    Release(current);
                }
            }

            if (hasTarget && _current is null)
            {
                Realize(index);
            }
        }

        if (_current is not { } page)
        {
            return default;
        }
        page.Container.Measure(availableSize);
        return page.Container.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var result = base.ArrangeOverride(finalSize);
        if (_transition is null && _outgoing is { } from && _current is { } to && ItemsControl is Carousel owner)
        {
            if (owner.GetPageTransition() is { } effect)
            {
                var transition = new CancellationTokenSource();
                _transition = transition;
                _ = RunTransitionAsync(transition, effect, from, to, _transitionForward);
            }
            else
            {
                EndTransition();
            }
        }
        return result;
    }

    protected override Control? ContainerFromIndex(int index) =>
        _current is { } page && page.Index == index ? page.Container : null;

    protected override int IndexFromContainer(Control container) =>
        _current is { } page && page.Container == container ? page.Index : -1;

    protected override IEnumerable<Control>? GetRealizedContainers() =>
        _current is { } page ? new[] { page.Container } : null;

    protected override Control? ScrollIntoView(int index) => ContainerFromIndex(index);

    protected override IInputElement? GetControl(NavigationDirection direction, IInputElement? from, bool wrap) => null;

    private void Realize(int index)
    {
        var generator = ItemContainerGenerator!;
        var item = Items[index];
        Control container;
        if (!generator.NeedsContainer(item, index, out var key))
        {
            container = (Control)item!;
            key = OwnContainer;
        }
        else if (key is not null && _spare is { } spare && Equals(spare.RecycleKey, key))
        {
            container = spare.Container;
            _spare = null;
        }
        else
        {
            container = generator.CreateContainer(item, index, key);
        }

        Prepare(container, item, index, key);
    }

    private void Prepare(Control container, object? item, int index, object? key)
    {
        var generator = ItemContainerGenerator!;
        generator.PrepareItemContainer(container, item, index);
        if (container.GetVisualParent() != this)
        {
            AddInternalChild(container);
        }
        _current = new Page(container, index, key);
        generator.ItemContainerPrepared(container, item, index);
    }

    private void Release(Page page)
    {
        if (ReferenceEquals(page.RecycleKey, OwnContainer))
        {
            // ItemsControl owns the logical child until removal from Items. Only retire its visual here.
            Children.Remove(page.Container);
            page.Container.ClearValue(Avalonia.Controls.Primitives.SelectingItemsControl.IsSelectedProperty);
        }
        else
        {
            ClearGenerated(ItemsControl!, page);
            RemoveInternalChild(page.Container);
            if (page.RecycleKey is not null)
            {
                page.Container.ClearValue(IsVisibleProperty);
                page.Container.ClearValue(RenderTransformProperty);
                page.Container.ClearValue(OpacityProperty);
                _spare = page;
            }
        }
    }

    private void ClearGenerated(ItemsControl owner, Page? page)
    {
        if (page is { } generated && !ReferenceEquals(generated.RecycleKey, OwnContainer))
        {
            owner.ItemContainerGenerator.ClearItemContainer(generated.Container);
            generated.Container.ClearValue(DataContextProperty);
            if (ItemsControl is null && owner is Carousel carousel)
            {
                carousel.RemoveRetiredContainer(generated.Container);
            }
        }
    }

    private async Task RunTransitionAsync(CancellationTokenSource transition, IPageTransition effect,
                                         Page from, Page to, bool forward)
    {
        try
        {
            await effect.Start(from.Container, to.Container, forward, transition.Token);
        }
        catch (OperationCanceledException) when (transition.IsCancellationRequested)
        {
            // A newer selection or a retired template already released this page.
        }
        catch (Exception error)
        {
            Logger.TryGet(LogEventLevel.Error, LogArea.Control)?.Log(this, "Carousel transition failed: {Error}", error);
        }
        finally
        {
            transition.Dispose();
            if (ReferenceEquals(_transition, transition))
            {
                _transition = null;
                EndTransition();
            }
        }
    }
}
