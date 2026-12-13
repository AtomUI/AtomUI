using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls.Documents;

namespace AtomUI.Desktop.Controls;

// Run.Text changes invalidate Avalonia's layout but do not raise
// InlineCollection.Invalidated. Follow the current inline tree for derived
// text state, including edits inside a Span that keeps its identity.
internal sealed class InlineTextObserver(Action changed)
{
    internal void Replace(InlineCollection? previous, InlineCollection? current)
    {
        if (previous is not null)
        {
            previous.CollectionChanged -= HandleCollectionChanged;
            Unsubscribe(previous);
        }
        if (current is not null)
        {
            Subscribe(current);
            current.CollectionChanged += HandleCollectionChanged;
        }
    }

    private void Subscribe(IEnumerable items)
    {
        foreach (Inline inline in items)
        {
            inline.PropertyChanged += HandleInlineChanged;
            if (inline is Span span)
            {
                Replace(null, span.Inlines);
            }
        }
    }

    private void Unsubscribe(IEnumerable items)
    {
        foreach (Inline inline in items)
        {
            inline.PropertyChanged -= HandleInlineChanged;
            if (inline is Span span)
            {
                Replace(span.Inlines, null);
            }
        }
    }

    private void HandleCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // InlineCollection uses ResetBehavior.Remove, so Clear supplies the retired items.
        if (e.Action != NotifyCollectionChangedAction.Move)
        {
            if (e.OldItems is not null)
            {
                Unsubscribe(e.OldItems);
            }
            if (e.NewItems is not null)
            {
                Subscribe(e.NewItems);
            }
        }
        changed();
    }

    private void HandleInlineChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Run.TextProperty)
        {
            changed();
        }
        else if (e.Property == Span.InlinesProperty)
        {
            Replace(e.OldValue as InlineCollection, e.NewValue as InlineCollection);
            changed();
        }
    }
}
