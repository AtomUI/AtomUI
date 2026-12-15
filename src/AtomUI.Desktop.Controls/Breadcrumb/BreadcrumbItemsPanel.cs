using System.Collections.Specialized;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Arranges Breadcrumb item containers and their sibling separators in one horizontal flow:
/// container 0, separator 0, container 1, separator 1, ..., container N - 1.
/// Item containers stay in <see cref="Panel.Children" /> so the item generator keeps full
/// ownership of that collection; separator visuals are appended to the panel's visual
/// children so they render without polluting the generator's index mapping.
/// </summary>
internal sealed class BreadcrumbItemsPanel : Panel
{
    private Breadcrumb? _owner;
    private BreadcrumbItem? _lastItem;
    private OwnerTokenPropertyBindings? _separatorTokens;

    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        base.ChildrenChanged(sender, e);

        // The generator skips container clearing for direct items. The panel sees both kinds
        // after their indices have settled, including a removal that moves no other container.
        if (e.OldItems is not null && e.Action != NotifyCollectionChangedAction.Move)
        {
            foreach (BreadcrumbItem old in e.OldItems)
            {
                RemoveSeparator(old);
            }
        }

        var last = Children.Count == 0 ? null : (BreadcrumbItem)Children[^1];
        if (!ReferenceEquals(_lastItem, last))
        {
            if (_lastItem is { } previous)
            {
                previous.IsLast = false;
                if (ReferenceEquals(previous.GetVisualParent(), this))
                {
                    AddSeparator(previous);
                }
            }
            _lastItem = last;
            if (last is not null)
            {
                RemoveSeparator(last);
                last.IsLast = true;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (BreadcrumbItem item in e.NewItems)
            {
                if (!ReferenceEquals(item, last))
                {
                    AddSeparator(item);
                }
            }
        }

        if (Children.Count < 2)
        {
            ReleaseTokens();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _owner = TemplatedParent as Breadcrumb;
        for (var i = 0; i < Children.Count - 1; i++)
        {
            AddSeparator((BreadcrumbItem)Children[i]);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        foreach (BreadcrumbItem item in Children)
        {
            RemoveSeparator(item);
        }
        ReleaseTokens();
        _owner = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = new Size();
        for (var i = 0; i < Children.Count; i++)
        {
            var item = (BreadcrumbItem)Children[i];
            MeasureFlowChild(item, availableSize, ref desired);
            if (item.TrailingSeparator is { } separator)
            {
                MeasureFlowChild(separator.Presenter, availableSize, ref desired);
            }
        }

        return desired;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var offset = 0.0;
        for (var i = 0; i < Children.Count; i++)
        {
            var item = (BreadcrumbItem)Children[i];
            offset = ArrangeFlowChild(item, offset, finalSize);
            if (item.TrailingSeparator is { } separator)
            {
                offset = ArrangeFlowChild(separator.Presenter, offset, finalSize);
            }
        }

        return finalSize;
    }

    private void AddSeparator(BreadcrumbItem item)
    {
        if (_owner is null || item.TrailingSeparator is not null)
        {
            return;
        }

        // Each separator belongs to its preceding item. Its visual is outside both templates,
        // so the panel shares the owner's two resource observations across all such siblings.
        _separatorTokens ??= new OwnerTokenPropertyBindings(_owner, 2, BindingPriority.Template);
        var ownerType = _owner.GetType();
        var separator = new BreadcrumbSeparator(item,
            _separatorTokens.Observe(0, ControlTokenResourceKey.Own(ownerType, BreadcrumbTokenKind.SeparatorColor)),
            _separatorTokens.Observe(1, ControlTokenResourceKey.Own(ownerType, BreadcrumbTokenKind.SeparatorMargin)));
        item.TrailingSeparator = separator;
        _owner.AttachSeparatorLogicalChild(separator.Presenter);
        VisualChildren.Add(separator.Presenter);
    }

    private void RemoveSeparator(BreadcrumbItem item)
    {
        if (item.TrailingSeparator is not { } separator)
        {
            return;
        }

        item.TrailingSeparator = null;
        VisualChildren.Remove(separator.Presenter);
        _owner!.DetachSeparatorLogicalChild(separator.Presenter);
        separator.Dispose();
    }

    private void ReleaseTokens()
    {
        _separatorTokens?.Dispose();
        _separatorTokens = null;
    }

    private static void MeasureFlowChild(Control child, Size availableSize, ref Size desired)
    {
        child.Measure(availableSize);
        var childDesired = child.DesiredSize;
        // Layoutable.MeasureCore already includes Margin in DesiredSize. Add the
        // child's slot once; adding Margin again doubles semantic separator spacing.
        desired = new Size(
            desired.Width + childDesired.Width,
            Math.Max(desired.Height, childDesired.Height));
    }

    private static double ArrangeFlowChild(Control child, double offset, Size finalSize)
    {
        // Pass a layout slot that includes the child's DesiredSize (and therefore
        // its Margin). Layoutable.ArrangeCore applies Margin and cross-axis
        // alignment exactly once and produces the content Bounds inside that slot.
        var slotWidth = child.DesiredSize.Width;
        child.Arrange(new Rect(offset, 0, slotWidth, finalSize.Height));
        return offset + slotWidth;
    }
}
