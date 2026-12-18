using System.Collections.ObjectModel;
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
    private MenuItemData? _pendingParent;

    /// <summary>
    /// The live submenu entries. Use a collection initializer or edit this collection in place.
    /// A <see cref="MenuItemData" /> can belong to only one parent at a time.
    /// </summary>
    public ObservableCollection<IMenuItemData> Children => OwnedChildren;

    private ChildCollection OwnedChildren => _children ??= new ChildCollection(this);

    IEnumerable<IMenuItemData> ITreeNode<IMenuItemData>.Children => Children;

    /// <summary>
    /// Moves this entry and its subtree to another position or parent. A move within the same
    /// collection raises one move notification. Moving between parents raises a removal and an addition.
    /// </summary>
    /// <param name="newParent">
    /// The entry that will own this entry. It cannot be this entry or one of its descendants.
    /// </param>
    /// <param name="index">
    /// The final zero-based position. Omitting it moves the entry to the end.
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// This entry has no owning data parent, the move would form a cycle, or a participating
    /// collection is already notifying its observers of a change.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The requested final position is outside the destination collection.
    /// </exception>
    public void MoveTo(MenuItemData newParent, int? index = null)
    {
        ArgumentNullException.ThrowIfNull(newParent);
        if (ParentNode is not MenuItemData parent)
        {
            throw new InvalidOperationException("Only an entry owned by a menu data parent can be moved.");
        }

        var source = parent.OwnedChildren;
        var oldIndex = source.IndexOfReference(this);
        if (oldIndex < 0)
        {
            throw new InvalidOperationException("The parent does not own this menu entry.");
        }

        var target = newParent.OwnedChildren;
        if (source == target)
        {
            source.Move(oldIndex, index ?? source.Count - 1);
            return;
        }

        var position = index ?? target.Count;
        if (position < 0 || position > target.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        source.Transfer(this, oldIndex, target, position);
    }

    private sealed class ChildCollection(MenuItemData owner) : ObservableCollection<IMenuItemData>
    {
        private bool _isChanging;

        internal int IndexOfReference(MenuItemData node)
        {
            for (var i = 0; i < Count; ++i)
            {
                if (ReferenceEquals(this[i], node))
                {
                    return i;
                }
            }
            return -1;
        }

        internal void Transfer(MenuItemData entry, int oldIndex, ChildCollection target, int newIndex)
        {
            target.ValidateAncestry(entry);
            using var from = BeginChange();
            using var to = target.BeginChange();

            // Removal observers see no parent. Reserve the destination until both notifications
            // finish so another collection cannot take the entry or create an indirect cycle.
            entry._pendingParent = target.Owner;
            try
            {
                entry.ParentNode = null;
                try
                {
                    base.RemoveItem(oldIndex);
                }
                finally
                {
                    // An observer can throw after the removal has taken effect. Finish the move
                    // before propagating that exception so the branch is never left detached.
                    target.InsertOwned(newIndex, entry);
                }
            }
            finally
            {
                entry._pendingParent = null;
            }
        }

        private MenuItemData Owner => owner;

        protected override void InsertItem(int index, IMenuItemData item)
        {
            using var change = BeginChange();
            Validate(item);
            InsertOwned(index, item);
        }

        private void InsertOwned(int index, IMenuItemData item)
        {
            if (item is MenuItemData node)
            {
                node.ParentNode = owner;
            }
            base.InsertItem(index, item);
        }

        protected override void RemoveItem(int index)
        {
            using var change = BeginChange();
            if (this[index] is MenuItemData removed)
            {
                removed.ParentNode = null;
            }
            base.RemoveItem(index);
        }

        protected override void SetItem(int index, IMenuItemData item)
        {
            using var change = BeginChange();
            if (!ReferenceEquals(this[index], item))
            {
                Validate(item);
                if (this[index] is MenuItemData removed)
                {
                    removed.ParentNode = null;
                }
                if (item is MenuItemData added)
                {
                    added.ParentNode = owner;
                }
            }
            base.SetItem(index, item);
        }

        protected override void MoveItem(int oldIndex, int newIndex)
        {
            using var change = BeginChange();
            // ObservableCollection removes the old item before checking the destination.
            if ((uint)newIndex >= (uint)Count)
            {
                throw new ArgumentOutOfRangeException(nameof(newIndex));
            }
            base.MoveItem(oldIndex, newIndex);
        }

        protected override void ClearItems()
        {
            using var change = BeginChange();
            foreach (var child in this)
            {
                if (child is MenuItemData node)
                {
                    node.ParentNode = null;
                }
            }
            base.ClearItems();
        }

        private void Validate(IMenuItemData item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (item is MenuItemData node && (node.ParentNode is not null || node._pendingParent is not null))
            {
                throw new InvalidOperationException("Use MoveTo to transfer an entry already owned by another menu.");
            }
            ValidateAncestry(item);
        }

        private void ValidateAncestry(IMenuItemData item)
        {
            for (MenuItemData? ancestor = owner; ancestor is not null;
                 ancestor = ancestor._pendingParent ?? ancestor.ParentNode as MenuItemData)
            {
                if (ReferenceEquals(ancestor, item))
                {
                    throw new InvalidOperationException("A menu entry cannot contain itself or an ancestor.");
                }
            }
        }

        private ChangeScope BeginChange()
        {
            if (_isChanging)
            {
                throw new InvalidOperationException("The menu collection is already publishing a change.");
            }
            CheckReentrancy();
            _isChanging = true;
            return new ChangeScope(this);
        }

        private readonly struct ChangeScope(ChildCollection collection) : IDisposable
        {
            public void Dispose() => collection._isChanging = false;
        }
    }
}
