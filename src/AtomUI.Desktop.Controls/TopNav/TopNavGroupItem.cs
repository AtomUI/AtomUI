using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The container of a <see cref="NavGroup" /> at the root of a <see cref="TopNav" />. It shows no title: its entries
/// continue the row in place, as top-level items, dividers and the entries of nested groups.
/// </summary>
internal sealed class TopNavGroupItem : ItemsControl
{
    internal TopNav? OwnerNav { get; private set; }

    internal void UpdateEntryContext(TopNav? ownerNav)
    {
        OwnerNav = ownerNav;
    }

    private static readonly FuncTemplate<Panel?> DefaultPanel =
        new(() => new StackPanel { Orientation = Orientation.Horizontal });

    static TopNavGroupItem()
    {
        ItemsPanelProperty.OverrideDefaultValue<TopNavGroupItem>(DefaultPanel);
        FocusableProperty.OverrideDefaultValue<TopNavGroupItem>(false);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return TopNavEntryContainers.NeedsEntryContainer(this, item, index, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return TopNavEntryContainers.CreateEntryContainer(item, index, recycleKey);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        TopNavEntryContainers.PrepareEntryContainer(this, container, item, index);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        TopNavEntryContainers.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }
}
