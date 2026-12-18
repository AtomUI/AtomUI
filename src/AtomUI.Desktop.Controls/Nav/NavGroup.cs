using System.Runtime.ExceptionServices;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A titled group of entries in a <see cref="SideNav" /> or a <see cref="TopNav" />. A group is an entry itself, so
/// it can sit in the navigation, in the children of a node or in another group. Its own entries are nodes, groups
/// and dividers. An instance can be owned by only one parent at a time.
/// </summary>
[GenerateScopedResourceHost]
public partial class NavGroup : AvaloniaObject, INavEntry
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Header" /> property.
    /// </summary>
    public static readonly DirectProperty<NavGroup, object?> HeaderProperty =
        AvaloniaProperty.RegisterDirect<NavGroup, object?>(
            nameof(Header),
            group => group.Header,
            (group, value) => group.Header = value);

    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly DirectProperty<NavGroup, IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.RegisterDirect<NavGroup, IDataTemplate?>(
            nameof(HeaderTemplate),
            group => group.HeaderTemplate,
            (group, value) => group.HeaderTemplate = value);

    private object? _header;

    /// <summary>
    /// Gets or sets the content shown as the group title, or <see langword="null" /> to leave the title row empty.
    /// The row keeps its height and padding.
    /// </summary>
    public object? Header
    {
        get => _header;
        set => SetAndRaise(HeaderProperty, ref _header, value);
    }

    private IDataTemplate? _headerTemplate;

    /// <summary>
    /// Gets or sets the template used to display <see cref="Header" />, or <see langword="null" /> to let the
    /// title presenter choose a template for the content.
    /// </summary>
    public IDataTemplate? HeaderTemplate
    {
        get => _headerTemplate;
        set => SetAndRaise(HeaderTemplateProperty, ref _headerTemplate, value);
    }

    /// <summary>
    /// Gets the entries of the group in display order: nodes, nested groups and dividers. The list can be
    /// changed at runtime. It is the XAML content property; a value assigned in an object initializer is
    /// appended to it. A node or group instance can belong to only one parent in an entry tree; inserting
    /// it a second time throws an <see cref="InvalidOperationException" />.
    /// </summary>
    [Content]
    public IList<INavEntry> Entries
    {
        get => _entries;
        init => _entries.AddRange(value);
    }

    #endregion

    #region 内部协作 API

    internal INavNode? SemanticParentNode { get; private set; }

    internal void UpdateSemanticParentNode(INavNode? parentNode)
    {
        var previous = SemanticParentNode;
        SemanticParentNode = parentNode;
        List<Exception>? callbackExceptions = null;
        foreach (var entry in _entries)
        {
            try
            {
                if (parentNode is null)
                {
                    DetachEntry(entry, previous);
                }
                else
                {
                    AttachEntry(entry);
                }
            }
            catch (Exception exception)
            {
                // The group has already changed parent. Complete every descendant projection,
                // including nested groups, before propagating custom node callback failures.
                (callbackExceptions ??= []).Add(exception);
            }
        }

        if (callbackExceptions is { Count: 1 })
        {
            ExceptionDispatchInfo.Capture(callbackExceptions[0]).Throw();
        }
        else if (callbackExceptions is not null)
        {
            throw new AggregateException(callbackExceptions);
        }
    }

    internal bool IsStructurallyOwnedBy(object owner)
    {
        return TryGetStructuralOwner(out var currentOwner) &&
               ReferenceEquals(currentOwner, owner);
    }

    internal bool TryGetStructuralOwner(out object? owner)
    {
        if (_structuralOwnerReference is not null &&
            _structuralOwnerReference.TryGetTarget(out var currentOwner))
        {
            owner = currentOwner;
            return true;
        }

        _structuralOwnerReference = null;
        owner = null;
        return false;
    }

    internal void EnsureCanAttachStructuralOwner(object owner)
    {
        if (!TryGetStructuralOwner(out var currentOwner))
        {
            return;
        }

        throw NavEntryOwnership.CreateAlreadyAttachedException(this, owner, currentOwner!);
    }

    internal void AttachStructuralOwner(object owner)
    {
        _structuralOwnerReference = new WeakReference<object>(owner);
    }

    internal void DetachStructuralOwner(object owner)
    {
        if (IsStructurallyOwnedBy(owner))
        {
            _structuralOwnerReference = null;
        }
    }

    #endregion

    private readonly NavEntryCollection _entries;

    private WeakReference<object>? _structuralOwnerReference;

    /// <summary>
    /// Creates an empty group.
    /// </summary>
    public NavGroup()
    {
        _entries = new NavEntryCollection(this, AttachEntry, DetachEntry);
    }

    private void AttachEntry(INavEntry entry)
    {
        switch (entry)
        {
            case INavNode node:
                node.SetParentNode(SemanticParentNode);
                break;

            case NavGroup group:
                group.UpdateSemanticParentNode(SemanticParentNode);
                break;
        }
    }

    private void DetachEntry(INavEntry entry) => DetachEntry(entry, SemanticParentNode);

    private static void DetachEntry(INavEntry entry, INavNode? previous)
    {
        switch (entry)
        {
            case INavNode node when ReferenceEquals(node.ParentNode, previous):
                node.SetParentNode(null);
                break;

            case NavGroup group when ReferenceEquals(group.SemanticParentNode, previous):
                group.UpdateSemanticParentNode(null);
                break;
        }
    }
}
