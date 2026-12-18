using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A titled list of entries inside a menu, matching the item group of Ant Design (<c>ant-menu-item-group</c>).
/// The header is drawn as a title row that does not react to input, and the items are menu items or separators.
/// </summary>
/// <remarks>
/// <see cref="Menu" /> and <see cref="MenuItem" /> create a group for a <see cref="MenuItemGroupData" /> item.
/// </remarks>
public class MenuItemGroup : SelectingItemsControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Header" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<MenuItemGroup, object?>(nameof(Header));

    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<MenuItemGroup, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>
    /// The title of the group, shown as a row above the entries.
    /// </summary>
    /// <remarks>
    /// The title row is always laid out: with the default, <see langword="null" />, it has no content.
    /// </remarks>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// The template that presents <see cref="Header" /> in the title row.
    /// </summary>
    /// <remarks>
    /// The default, <see langword="null" />, leaves the choice to the title presenter: a control is shown as it is,
    /// and other content is shown through a matching data template, or as text when none matches.
    /// </remarks>
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    #endregion

    #region 内部协作 API

    // The semantic level of the group is handed down by its owner, a Menu or a MenuItem, when that owner prepares
    // the group. The menu items inside the group inherit it.
    private MenuSemanticLevel _semanticLevel;

    internal MenuSemanticLevel SemanticLevel
    {
        get => _semanticLevel;
        set
        {
            MenuSemanticLevelScope.ApplyGroupLevel(this, value);
            if (_semanticLevel != value)
            {
                _semanticLevel = value;
                MenuSemanticLevelScope.ApplyChildrenLevel(this, value);
            }
        }
    }

    #endregion

    private const string ItemTitleGroupClass = "semantic-item-title-group";

    static MenuItemGroup()
    {
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<MenuItemGroup>(false);
    }

    /// <summary>
    /// Creates a menu group with a non-interactive title and selectable entries.
    /// </summary>
    public MenuItemGroup()
    {
        // The itemTitle semantic part is anchored to the group title element. The group container itself
        // carries the marker class in the middle of the cross-visual-root route, matching the itemTitle
        // SelectorRoute declared in DropdownButton.SemanticParts.cs. The title element is marked when the
        // template is applied.
        Classes.Add(ItemTitleGroupClass);
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return MenuContainer.Create(item);
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = MenuContainer.RecycleKey(item);
        return recycleKey is not null;
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        MenuContainer.PrepareData(this, container, item);
        base.PrepareContainerForItemOverride(container, item, index);
        MenuContainer.Attach(this, container, item, SemanticLevel);
    }

    /// <summary>
    /// Calls the base member, then passes the parent of the group to
    /// <see cref="MenuPinnedOpenScope.ContainersChanged" />, so that the menu item or flyout presenter that owns the
    /// group reconciles its pinned-open items.
    /// </summary>
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        MenuPinnedOpenScope.ContainersChanged(Parent);
    }

    /// <summary>
    /// Resets <see cref="SemanticLevel" /> to <see cref="MenuSemanticLevel.None" /> when the group loses its parent.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ParentProperty && Parent is null)
        {
            SemanticLevel = MenuSemanticLevel.None;
            MenuContainer.ClearGroupSelection(this);
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        MenuContainer.Clear(container);
        base.ClearContainerForItemOverride(container);
    }
}
