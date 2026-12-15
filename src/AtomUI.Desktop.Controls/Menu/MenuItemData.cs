using System.Collections.ObjectModel;
using System.Collections.Specialized;
using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes one entry of a menu that is built from data.
/// </summary>
/// <remarks>
/// When <see cref="Menu" />, <see cref="ContextMenu" />, <see cref="MenuItem" /> or <see cref="MenuItemGroup" />
/// generate a <see cref="MenuItem" /> for an item that implements this interface, the icon, key, enabled state,
/// input gesture and danger flag of the item are copied to the menu item. A value is copied only when the menu
/// item does not have one of its own.
/// </remarks>
public interface IMenuItemData : ITreeNode<IMenuItemData>
{
    /// <summary>
    /// The keyboard shortcut shown for the entry, such as <c>Ctrl+N</c>; <see langword="null" /> shows none.
    /// </summary>
    KeyGesture? InputGesture { get; }

    /// <summary>
    /// Whether the item is a danger (destructive) action, drawn with the menu's danger item colors.
    /// </summary>
    bool IsDanger => false;
}

/// <summary>
/// Describes one entry of a menu as data.
/// </summary>
/// <remarks>
/// A host that generates a container for the item copies the values to the menu item as described for
/// <see cref="IMenuItemData" />. <see cref="MenuItemGroupData" /> and <see cref="MenuSeparatorData" /> derive
/// from this class to describe a group or a separator.
/// </remarks>
public class MenuItemData : IMenuItemData
{
    /// <summary>
    /// The item that owns this item in its <see cref="Children" />, or <see langword="null" /> without a parent.
    /// </summary>
    /// <remarks>
    /// Membership in the parent's collection determines this value, including after replacement or removal.
    /// </remarks>
    public ITreeNode<IMenuItemData>? ParentNode { get; private set; }
    /// <summary>
    /// The key that identifies the entry, or <see langword="null" /> to leave it without a key.
    /// </summary>
    /// <remarks>
    /// Copied to <see cref="MenuItem.ItemKey" /> of the generated menu item, but only when that has no key yet.
    /// </remarks>
    public EntityKey? ItemKey { get; init; }
    /// <summary>
    /// The label of the entry, and the title of the group for a <see cref="MenuItemGroupData" />.
    /// </summary>
    /// <remarks>
    /// Without an item template this value is displayed directly. A template receives the entire entry.
    /// </remarks>
    public object? Header { get; init; }
    /// <summary>
    /// The icon shown for the entry; <see langword="null" />, the default, shows no icon.
    /// </summary>
    /// <remarks>
    /// Copied to <see cref="MenuItem.Icon" /> of the generated menu item unless an icon is already set there.
    /// </remarks>
    public PathIcon? Icon { get; init; }
    /// <summary>
    /// Whether the entry accepts interaction; <see langword="true" /> by default.
    /// </summary>
    /// <remarks>
    /// Copied to the <c>IsEnabled</c> of the generated menu item unless a value is already set there.
    /// </remarks>
    public bool IsEnabled { get; init; } = true;
    /// <summary>
    /// The keyboard shortcut shown for the entry, such as <c>Ctrl+N</c>.
    /// <see langword="null" />, the default, shows none.
    /// </summary>
    /// <remarks>
    /// Copied to the <c>InputGesture</c> of the generated menu item unless a gesture is already set there.
    /// </remarks>
    public KeyGesture? InputGesture { get; init; }
    /// <summary>
    /// Whether the entry is a danger (destructive) action, drawn with the menu's danger item colors.
    /// </summary>
    /// <remarks>
    /// <see langword="false" /> by default. Copied to <see cref="MenuItem.IsDanger" /> of the generated menu item
    /// unless a value is already set there.
    /// </remarks>
    public bool IsDanger { get; init; }

    private ChildCollection? _children;

    /// <summary>
    /// The live submenu entries. An initializer copies its entries into this collection. Modify the returned
    /// list to update an open menu. A <see cref="MenuItemData" /> can belong to only one parent at a time.
    /// </summary>
    public IList<IMenuItemData> Children
    {
        get => _children ??= new ChildCollection(this);
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            var children = new ChildCollection(this);
            try
            {
                foreach (var child in value)
                {
                    children.Add(child);
                }
            }
            catch
            {
                children.Clear();
                throw;
            }

            _children = children;
        }
    }

    IEnumerable<IMenuItemData> ITreeNode<IMenuItemData>.Children => Children;

    // Publish the new parent before observers process a collection change. Move preserves ownership.
    private sealed class ChildCollection(MenuItemData owner) : ObservableCollection<IMenuItemData>
    {
        protected override void InsertItem(int index, IMenuItemData item)
        {
            Validate(item);
            base.InsertItem(index, item);
        }

        protected override void SetItem(int index, IMenuItemData item)
        {
            if (!ReferenceEquals(this[index], item))
            {
                Validate(item);
                base.SetItem(index, item);
            }
        }

        protected override void ClearItems()
        {
            CheckReentrancy();
            foreach (var child in this)
            {
                if (child is MenuItemData node)
                {
                    node.ParentNode = null;
                }
            }
            base.ClearItems();
        }

        protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            if (e.Action != NotifyCollectionChangedAction.Move)
            {
                if (e.OldItems?[0] is MenuItemData removed)
                {
                    removed.ParentNode = null;
                }
                if (e.NewItems?[0] is MenuItemData added)
                {
                    added.ParentNode = owner;
                }
            }
            base.OnCollectionChanged(e);
        }

        private void Validate(IMenuItemData item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (item is MenuItemData { ParentNode: not null })
            {
                throw new InvalidOperationException("Remove the menu entry from its parent before adding it again.");
            }

            for (ITreeNode<IMenuItemData>? ancestor = owner; ancestor is not null; ancestor = ancestor.ParentNode)
            {
                if (ReferenceEquals(ancestor, item))
                {
                    throw new InvalidOperationException("A menu entry cannot contain itself or an ancestor.");
                }
            }
        }
    }
}
