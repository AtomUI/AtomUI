using System.Reactive.Disposables;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The container of a <see cref="NavGroup" /> of a <see cref="SideNav" />: the group title above the entries of the
/// group. The entries keep the level of the group's owner.
/// </summary>
[PseudoClasses(SideNavPseudoClass.TopLevel)]
internal sealed class SideNavGroupItem : ItemsControl
{
    #region 公共属性定义

    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<SideNavGroupItem, object?>(nameof(Header));

    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<SideNavGroupItem, IDataTemplate?>(nameof(HeaderTemplate));

    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<SideNavGroupItem, bool>(nameof(IsDarkStyle));

    public static readonly StyledProperty<double> ItemSpacingProperty =
        SideNav.ItemSpacingProperty.AddOwner<SideNavGroupItem>();

    public static readonly StyledProperty<bool> IsNavCollapsedProperty =
        SideNavItem.IsNavCollapsedProperty.AddOwner<SideNavGroupItem>();

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    public bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Whether the owning <see cref="SideNav" /> shows its icon rail, where a top-level group hides its title. It is
    /// relayed from <c>SideNav.IsCollapsed</c>.
    /// </summary>
    public bool IsNavCollapsed
    {
        get => GetValue(IsNavCollapsedProperty);
        set => SetValue(IsNavCollapsedProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal SideNav? OwnerNav { get; private set; }

    internal SideNavItem? ParentItem { get; private set; }

    internal int Level { get; private set; }

    internal bool IsTopLevel { get; private set; }

    internal CompositeDisposable ResetEntryBindings()
    {
        _entryBindings?.Dispose();
        _entryBindings = new CompositeDisposable();
        return _entryBindings;
    }

    internal void UpdateEntryContext(SideNav? ownerNav, SideNavItem? parentItem, int level, bool isTopLevel)
    {
        OwnerNav   = ownerNav;
        ParentItem = parentItem;
        Level      = level;
        IsTopLevel = isTopLevel;
        PseudoClasses.Set(SideNavPseudoClass.TopLevel, isTopLevel);
    }

    internal void ClearEntryContext()
    {
        _entryBindings?.Dispose();
        _entryBindings = null;
        UpdateEntryContext(null, null, 0, false);
        ClearValue(HeaderProperty);
        ClearValue(HeaderTemplateProperty);
        ClearValue(IsDarkStyleProperty);
        ClearValue(IsNavCollapsedProperty);
        ClearValue(ItemTemplateProperty);
        ClearValue(ItemsSourceProperty);
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() => new StackPanel());

    private CompositeDisposable? _entryBindings;

    static SideNavGroupItem()
    {
        ItemsPanelProperty.OverrideDefaultValue<SideNavGroupItem>(DefaultPanel);
        FocusableProperty.OverrideDefaultValue<SideNavGroupItem>(false);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return SideNavEntryContainers.NeedsEntryContainer(this, item, index, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return SideNavEntryContainers.CreateEntryContainer(item, index, recycleKey);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        SideNavEntryContainers.PrepareEntryContainer(this, container, item, index);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        SideNavEntryContainers.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }
}
