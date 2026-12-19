using System.Collections;
using System.Collections.Specialized;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using ItemCollection = AtomUI.Collections.ItemCollection;
using AvaloniaTreeView = Avalonia.Controls.TreeView;

/// <summary>
/// A select control whose drop-down shows a tree. In single selection the selection box shows the header of
/// <see cref="SelectedItem" /> as text; with <see cref="IsMultiple" /> it shows the nodes of
/// <see cref="SelectedItems" /> as tags.
/// </summary>
public partial class TreeSelect : AbstractSelect
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsFilterEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsFilterEnabledProperty =
        AvaloniaProperty.Register<TreeSelect, bool>(nameof(IsFilterEnabled));

    /// <summary>
    /// Identifies the <see cref="ShowCheckedStrategy" /> property.
    /// </summary>
    public static readonly StyledProperty<TreeSelectCheckedStrategy> ShowCheckedStrategyProperty =
        AvaloniaProperty.Register<TreeSelect, TreeSelectCheckedStrategy>(
            nameof(ShowCheckedStrategy), TreeSelectCheckedStrategy.All);

    /// <summary>
    /// Identifies the <see cref="AutoScrollToSelectedItem" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> AutoScrollToSelectedItemProperty =
        SelectingItemsControl.AutoScrollToSelectedItemProperty.AddOwner<TreeSelect>();

    /// <summary>
    /// Identifies the <see cref="IsShowIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowIconProperty =
        TreeView.IsShowIconProperty.AddOwner<TreeSelect>();

    /// <summary>
    /// Identifies the <see cref="IsShowLeafIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowLeafIconProperty =
        TreeView.IsShowLeafIconProperty.AddOwner<TreeSelect>();

    /// <summary>
    /// Identifies the <see cref="IsShowLine" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowLineProperty =
        TreeView.IsShowLineProperty.AddOwner<TreeSelect>();

    /// <summary>
    /// Identifies the <see cref="IsTreeCheckable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTreeCheckableProperty =
        AvaloniaProperty.Register<TreeSelect, bool>(
            nameof(IsTreeCheckable));

    /// <summary>
    /// Identifies the <see cref="IsMultiple" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMultipleProperty =
        AvaloniaProperty.Register<TreeSelect, bool>(
            nameof(IsMultiple));

    /// <summary>
    /// Identifies the <see cref="IsDefaultExpandAll" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDefaultExpandAllProperty =
        AvaloniaProperty.Register<TreeSelect, bool>(
            nameof(IsDefaultExpandAll));

    /// <summary>
    /// Identifies the <see cref="IsShowTreeLine" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowTreeLineProperty =
        AvaloniaProperty.Register<TreeSelect, bool>(
            nameof(IsShowTreeLine));

    /// <summary>
    /// Identifies the <see cref="IsSwitcherRotation" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSwitcherRotationProperty =
        TreeView.IsSwitcherRotationProperty.AddOwner<TreeSelect>();

    /// <summary>
    /// Identifies the <see cref="IsTreeCheckStrictly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTreeCheckStrictlyProperty =
        AvaloniaProperty.Register<TreeSelect, bool>(nameof(IsTreeCheckStrictly), false);

    /// <summary>
    /// Identifies the <see cref="DefaultExpandedPaths" /> property.
    /// </summary>
    public static readonly DirectProperty<TreeSelect, IList<TreeNodePath>?> DefaultExpandedPathsProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, IList<TreeNodePath>?>(
            nameof(DefaultExpandedPaths),
            o => o.DefaultExpandedPaths,
            (o, v) => o.DefaultExpandedPaths = v);

    /// <summary>
    /// Identifies the <see cref="ItemsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<ITreeItemNode>?> ItemsSourceProperty =
        AvaloniaProperty.Register<TreeSelect, IEnumerable<ITreeItemNode>?>(nameof(ItemsSource));

    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<TreeSelect, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>
    /// Identifies the <see cref="DataLoader" /> property.
    /// </summary>
    public static readonly StyledProperty<ITreeItemNodeLoader?> DataLoaderProperty =
        AvaloniaProperty.Register<TreeSelect, ITreeItemNodeLoader?>(
            nameof(DataLoader));

    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<TreeSelect, IValueFilter?>(
            nameof(Filter));

    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<TreeSelect, DefaultFilterValueSelector?>(nameof(FilterValueSelector));

    /// <summary>
    /// Identifies the <see cref="FilterStrategy" /> property.
    /// </summary>
    public static readonly DirectProperty<TreeSelect, TreeFilterStrategy> FilterStrategyProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, TreeFilterStrategy>(
            nameof(FilterStrategy),
            o => o.FilterStrategy,
            (o, v) => o.FilterStrategy = v);

    /// <summary>
    /// Identifies the <see cref="FilterHighlightForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> FilterHighlightForegroundProperty =
        AvaloniaProperty.Register<TreeSelect, IBrush?>(nameof(FilterHighlightForeground));

    /// <summary>
    /// Identifies the <see cref="SelectedItem" /> property.
    /// </summary>
    public static readonly DirectProperty<TreeSelect, ITreeItemNode?> SelectedItemProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, ITreeItemNode?>(
            nameof(SelectedItem),
            o => o.SelectedItem,
            (o, v) => o.SelectedItem = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="SelectedItems" /> property.
    /// </summary>
    public static readonly DirectProperty<TreeSelect, IList<ITreeItemNode>?> SelectedItemsProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, IList<ITreeItemNode>?>(
            nameof(SelectedItems),
            o => o.SelectedItems,
            (o, v) => o.SelectedItems = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Enables the search input in the open dropdown. The default is false.
    /// </summary>
    public bool IsFilterEnabled
    {
        get => GetValue(IsFilterEnabledProperty);
        set => SetValue(IsFilterEnabledProperty, value);
    }

    /// <summary>
    /// Chooses which of the <see cref="SelectedItems" /> are listed as tags in the selection box while
    /// <see cref="IsMultiple" /> is <see langword="true" />. <see cref="TreeSelectCheckedStrategy.All" /> lists
    /// every selected node, <see cref="TreeSelectCheckedStrategy.ShowParent" /> lists the topmost node of a fully
    /// selected subtree in place of the nodes below it, and
    /// <see cref="TreeSelectCheckedStrategy.ShowChild" /> lists only the selected nodes that have no children.
    /// The flags can be combined; the default is <see cref="TreeSelectCheckedStrategy.All" />.
    /// </summary>
    public TreeSelectCheckedStrategy ShowCheckedStrategy
    {
        get => GetValue(ShowCheckedStrategyProperty);
        set => SetValue(ShowCheckedStrategyProperty, value);
    }

    /// <summary>
    /// Whether the drop-down tree scrolls its selected node into view when the selection changes. The value is
    /// passed on to that tree view only.
    /// </summary>
    public bool AutoScrollToSelectedItem
    {
        get => GetValue(AutoScrollToSelectedItemProperty);
        set => SetValue(AutoScrollToSelectedItemProperty, value);
    }

    /// <summary>
    /// Whether the nodes of the drop-down tree show their icon. The value is passed on to that tree view only.
    /// The default is <see langword="false" />.
    /// </summary>
    public bool IsShowIcon
    {
        get => GetValue(IsShowIconProperty);
        set => SetValue(IsShowIconProperty, value);
    }

    /// <summary>
    /// Whether nodes without children show their icon in the drop-down tree. The value is passed on to that tree
    /// view only. The default is <see langword="false" />.
    /// </summary>
    public bool IsShowLeafIcon
    {
        get => GetValue(IsShowLeafIconProperty);
        set => SetValue(IsShowLeafIconProperty, value);
    }

    /// <summary>
    /// Whether the drop-down tree draws lines that connect a node to its children. The value is passed on to that
    /// tree view only. The default is <see langword="false" />.
    /// </summary>
    public bool IsShowLine
    {
        get => GetValue(IsShowLineProperty);
        set => SetValue(IsShowLineProperty, value);
    }

    /// <summary>
    /// Whether every node of the drop-down tree shows a check box and nodes are selected by checking them instead
    /// of by highlighting them. Changing this property also sets <see cref="IsMultiple" /> to
    /// <see langword="true" />, switches the drop-down tree to check boxes and clears the selection of a tree view
    /// that already exists. The default is <see langword="false" />.
    /// </summary>
    public bool IsTreeCheckable
    {
        get => GetValue(IsTreeCheckableProperty);
        set => SetValue(IsTreeCheckableProperty, value);
    }

    /// <summary>
    /// Whether more than one node can be selected. When <see langword="true" />, the nodes of
    /// <see cref="SelectedItems" /> are shown as tags in the selection box. When <see langword="false" />, the
    /// header of <see cref="SelectedItem" /> is shown there as text, and that text box accepts typed filter text
    /// while the drop-down is open and <c>IsFilterEnabled</c> is set. The default is <see langword="false" />.
    /// </summary>
    public bool IsMultiple
    {
        get => GetValue(IsMultipleProperty);
        set => SetValue(IsMultipleProperty, value);
    }

    /// <summary>
    /// Whether all nodes of the drop-down tree are expanded by default. The value is passed on to that tree view
    /// only. The default is <see langword="false" />.
    /// </summary>
    public bool IsDefaultExpandAll
    {
        get => GetValue(IsDefaultExpandAllProperty);
        set => SetValue(IsDefaultExpandAllProperty, value);
    }

    /// <summary>
    /// Not read by the current implementation: the value is stored and its changes are raised, but neither the
    /// control nor its themes use it. <see cref="IsShowLine" /> is the property that is passed on to the
    /// drop-down tree. The default is <see langword="false" />.
    /// </summary>
    public bool IsShowTreeLine
    {
        get => GetValue(IsShowTreeLineProperty);
        set => SetValue(IsShowTreeLineProperty, value);
    }

    /// <summary>
    /// Whether the switcher of a node rotates when that node is expanded or collapsed in the drop-down tree. The
    /// value is passed on to that tree view only. The default is <see langword="true" />.
    /// </summary>
    public bool IsSwitcherRotation
    {
        get => GetValue(IsSwitcherRotationProperty);
        set => SetValue(IsSwitcherRotationProperty, value);
    }

    /// <summary>
    /// Whether the check box of a node works independently of its parent and children while
    /// <see cref="IsTreeCheckable" /> is set. Otherwise checking a node also changes the check state of its parent
    /// and children. The value is passed on to the drop-down tree only. The default is <see langword="false" />.
    /// </summary>
    public bool IsTreeCheckStrictly
    {
        get => GetValue(IsTreeCheckStrictlyProperty);
        set => SetValue(IsTreeCheckStrictlyProperty, value);
    }

    private IList<TreeNodePath>? _defaultExpandedPaths;

    /// <summary>
    /// Paths to expand in the drop-down tree, including the ancestors of each matching node. The default is
    /// <see langword="null" />. <see cref="IsDefaultExpandAll" /> takes precedence.
    /// </summary>
    public IList<TreeNodePath>? DefaultExpandedPaths
    {
        get => _defaultExpandedPaths;
        set => SetAndRaise(DefaultExpandedPathsProperty, ref _defaultExpandedPaths, value);
    }

    /// <summary>
    /// The root nodes of the drop-down tree. When it is replaced, the selection is carried over to the nodes of the
    /// new source that have the same <c>ItemKey</c> or <c>Value</c> along their ancestor path; a selected node that
    /// cannot be matched this way is dropped from the selection. <see langword="null" /> leaves only the nodes of
    /// <see cref="Items" />.
    /// </summary>
    public IEnumerable<ITreeItemNode>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// The template that renders a node of the drop-down tree; its data context is the node. The value is passed on
    /// to that tree view. When it is not set, the theme supplies a tree template that shows the <c>Header</c> of a
    /// node as text and takes its children from its <c>Children</c> collection.
    /// </summary>
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// The loader that supplies the children of a node of the drop-down tree when that node is expanded, for trees
    /// whose nodes are loaded on demand. The value is passed on to that tree view. When it is
    /// <see langword="null" />, nothing is loaded and a node shows only the children it already holds.
    /// </summary>
    public ITreeItemNodeLoader? DataLoader
    {
        get => GetValue(DataLoaderProperty);
        set => SetValue(DataLoaderProperty, value);
    }

    /// <summary>
    /// The filter that decides which nodes of the drop-down tree match the filter text typed into the selection
    /// box. The value is passed on to that tree view. When it is still <see langword="null" /> when the control is
    /// initialized, a <see cref="ValueFilterMode.Contains" /> filter is set as the current value. While it is
    /// <see langword="null" />, typed text does not filter the tree.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    /// <summary>
    /// Extracts the value to match from each candidate <see cref="TreeViewItem" />. Changing the selector
    /// reapplies the current filter. The default selector uses the header text.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }

    private TreeFilterStrategy _filterStrategy = TreeFilterStrategy.HighlightedWhole |
                                                 TreeFilterStrategy.BoldedMatch |
                                                 TreeFilterStrategy.ExpandPath |
                                                 TreeFilterStrategy.HideUnMatched;

    /// <summary>
    /// How the drop-down tree presents the result of filtering. The flags choose whether a matching node is
    /// highlighted as a whole (<see cref="TreeFilterStrategy.HighlightedWhole" />), whether the match is shown bold
    /// (<see cref="TreeFilterStrategy.BoldedMatch" />), whether the ancestors of a matching node are expanded
    /// (<see cref="TreeFilterStrategy.ExpandPath" />) and whether nodes without a match are hidden
    /// (<see cref="TreeFilterStrategy.HideUnMatched" />). The value is passed on to that tree view. The default
    /// combines all four flags.
    /// </summary>
    public TreeFilterStrategy FilterStrategy
    {
        get => _filterStrategy;
        set => SetAndRaise(FilterStrategyProperty, ref _filterStrategy, value);
    }

    /// <summary>
    /// The foreground of the highlighted match in the header of a node of the drop-down tree. The value is passed on
    /// to that tree view. When it is not set, the theme supplies <c>TreeSelectToken.FilterHighlightColor</c>.
    /// </summary>
    public IBrush? FilterHighlightForeground
    {
        get => GetValue(FilterHighlightForegroundProperty);
        set => SetValue(FilterHighlightForegroundProperty, value);
    }

    private ITreeItemNode? _selectedItem;

    /// <summary>
    /// The selected node while <see cref="IsMultiple" /> is <see langword="false" />; its header is shown in the
    /// selection box. Setting it selects the node in the drop-down tree, and selecting a node there updates this
    /// property. The binding is two-way by default. The drop-down tree does not update it in multiple selection.
    /// </summary>
    public ITreeItemNode? SelectedItem
    {
        get => _selectedItem;
        set
        {
            VerifyAccess();
            if (!ReferenceEquals(_selectedItem, value))
            {
                var previous = _selectedItem;
                _selectedItem = value;
                RaisePropertyChanged(SelectedItemProperty, previous, value);
            }
        }
    }

    private IList<ITreeItemNode>? _selectedItems;

    /// <summary>
    /// The selected nodes while <see cref="IsMultiple" /> is <see langword="true" />; they are shown as tags in the
    /// selection box, limited to the nodes chosen by <see cref="ShowCheckedStrategy" />. Selecting or checking
    /// nodes in the drop-down tree replaces the list with a new one, and closing a tag removes that node and its
    /// descendants. When the assigned list notifies collection changes, adding or removing a node in place is
    /// applied to the tags and the drop-down tree as well. The binding is two-way by default.
    /// <see langword="null" /> means that nothing is selected.
    /// </summary>
    public IList<ITreeItemNode>? SelectedItems
    {
        get => _selectedItems;
        set
        {
            VerifyAccess();
            if (!ReferenceEquals(_selectedItems, value))
            {
                var previous = _selectedItems;
                _selectedItems = value;
                RaisePropertyChanged(SelectedItemsProperty, previous, value);
            }
        }
    }

    /// <summary>
    /// A view of <see cref="Items" /> for enumerating the root nodes of the drop-down tree and for observing changes
    /// of that collection.
    /// </summary>
    public ItemsSourceView ItemsView => ItemsSourceView.GetOrCreate(_items);

    /// <summary>
    /// The root nodes of the drop-down tree. This collection holds directly declared nodes, or exposes the
    /// entries of <see cref="ItemsSource" /> while a source is assigned.
    /// </summary>
    [Content]
    public ItemCollection Items => _items;
    #endregion

    #region 内部属性定义

    /// <summary>
    /// Lower bound of the drop-down width, resolved from <c>TreeSelectToken.MinPopupWidth</c> by the theme; the
    /// effective popup width is the larger of it and the matched select width.
    /// </summary>
    internal static readonly StyledProperty<double> MinPopupWidthProperty =
        AvaloniaProperty.Register<TreeSelect, double>(nameof(MinPopupWidth));

    internal double MinPopupWidth
    {
        get => GetValue(MinPopupWidthProperty);
        set => SetValue(MinPopupWidthProperty, value);
    }

    internal static readonly StyledProperty<SelectionMode> TreeViewSelectionModeProperty =
        AvaloniaProperty.Register<TreeSelect, SelectionMode>(nameof (TreeViewSelectionMode));

    internal static readonly DirectProperty<TreeSelect, ItemToggleType> TreeViewToggleTypeProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, ItemToggleType>(
            nameof(TreeViewToggleType),
            o => o.TreeViewToggleType,
            (o, v) => o.TreeViewToggleType = v);

    internal static readonly DirectProperty<TreeSelect, bool> IsTreeViewSelectableProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, bool>(
            nameof(IsTreeViewSelectable),
            o => o.IsTreeViewSelectable,
            (o, v) => o.IsTreeViewSelectable = v);

    internal static readonly DirectProperty<TreeSelect, bool> IsMaxSelectReachedProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, bool>(nameof(IsMaxSelectReached),
            o => o.IsMaxSelectReached,
            (o, v) => o.IsMaxSelectReached = v);

    internal static readonly DirectProperty<TreeSelect, IList<ITreeItemNode>?> EffectiveSelectedItemsProperty =
        AvaloniaProperty.RegisterDirect<TreeSelect, IList<ITreeItemNode>?>(
            nameof(EffectiveSelectedItems),
            o => o.EffectiveSelectedItems,
            (o, v) => o.EffectiveSelectedItems = v);

    internal SelectionMode TreeViewSelectionMode
    {
        get => GetValue(TreeViewSelectionModeProperty);
        set => SetValue(TreeViewSelectionModeProperty, value);
    }

    private ItemToggleType _treeViewToggleType = ItemToggleType.None;

    internal ItemToggleType TreeViewToggleType
    {
        get => _treeViewToggleType;
        set => SetAndRaise(TreeViewToggleTypeProperty, ref _treeViewToggleType, value);
    }

    private bool _isTreeViewSelectable = true;

    internal bool IsTreeViewSelectable
    {
        get => _isTreeViewSelectable;
        set => SetAndRaise(IsTreeViewSelectableProperty, ref _isTreeViewSelectable, value);
    }

    private bool _isMaxSelectReached;

    internal bool IsMaxSelectReached
    {
        get => _isMaxSelectReached;
        set => SetAndRaise(IsMaxSelectReachedProperty, ref _isMaxSelectReached, value);
    }

    private IList<ITreeItemNode>? _effectiveSelectedItems;

    internal IList<ITreeItemNode>? EffectiveSelectedItems
    {
        get => _effectiveSelectedItems;
        set => SetAndRaise(EffectiveSelectedItemsProperty, ref _effectiveSelectedItems, value);
    }

    #endregion

    private SelectFilterTextBox? _singleFilterInput;
    private TreeView? _treeView;
    private TreeSelectNodeCollection? _rootView;
    private CompositeDisposable? _popupBindings;
    private INotifyCollectionChanged? _selectedItemsCollectionChangedSource;
    private SelectionProjection _selectionProjection;
    private int _selectionRevision;
    private readonly TreeSelectBranchViews _branchViews = new();
    private readonly HashSet<TreeSelectNodeCollection> _selectionBranches = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<BindableTreeItemNode> _selectionParents = new(ReferenceEqualityComparer.Instance);

    private enum SelectionProjection
    {
        Idle,
        Applying,
        Requested
    }

    private bool _syncingSingleFilterInputText;
    private readonly ItemCollection _items = new();

    static TreeSelect()
    {
        FocusableProperty.OverrideDefaultValue<TreeSelect>(true);
        SelectHandle.ClearRequestedEvent.AddClassHandler<TreeSelect>((target, args) => target.HandleClearRequest());
        TreeViewItem.ClickEvent.AddClassHandler<TreeSelect>((treeSelect, args) =>
        {
            if (args.Source is TreeViewItem item)
            {
                treeSelect.HandleTreeViewItemClicked(item);
            }
        });
        SelectFilterTextBox.TextChangedEvent.AddClassHandler<TreeSelect>((view, e) => view.HandleSearchInputTextChanged(e));
        SelectTag.ClosedEvent.AddClassHandler<TreeSelect>((view, e) => view.HandleTagCloseRequest(e));
        ConfigureKeyboardNavigation();
        ItemsSourceProperty.Changed.AddClassHandler<TreeSelect>((view, args) => view.HandleItemsSourceChanged(args));
    }

    /// <summary>
    /// Clears the selection by setting <see cref="SelectedItem" /> and <see cref="SelectedItems" /> to
    /// <see langword="null" />. The nodes of <see cref="Items" /> are not affected. The clear button of the
    /// selection box calls this method.
    /// </summary>
    public void Clear()
    {
        SelectedItems = null;
        SelectedItem  = null;
    }

    /// <summary>
    /// Calls the base method, then sets a <see cref="ValueFilterMode.Contains" /> filter as the current value of
    /// <see cref="Filter" /> when no filter is set, and recomputes whether <c>MaxCount</c> is reached.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Filter == null)
        {
            SetCurrentValue(FilterProperty, ValueFilterFactory.BuildFilter(ValueFilterMode.Contains));
        }
        ConfigureMaxSelectReached();
    }

    /// <summary>
    /// Calls the base method, then starts observing collection changes of <see cref="SelectedItems" /> and refreshes
    /// the state that depends on the selection: placeholder, tags, selected count and the selection of the
    /// drop-down tree.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConfigureSelectedItemsCollectionChangedSource(SelectedItems);
        RefreshSelectionState();
    }

    /// <summary>
    /// Calls the base method, then updates the text, placeholder and read-only state of the text box in the
    /// selection box from the selection mode, the drop-down state and the filter settings.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ConfigureSingleFilterTextBox();
    }

    /// <summary>
    /// Stops observing collection changes of <see cref="SelectedItems" />, discards the tree view created for
    /// the drop-down, and then calls the base method.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseSelectedItemsCollectionChangedSource();
        ReleaseSelectionBranches();
        ReleaseRootView();
        ClearPopupContent();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Sets the effective width of the drop-down to the larger of <paramref name="selectWidth" /> and
    /// <c>MinPopupWidth</c>, or to <c>MinPopupWidth</c> alone when <c>IsPopupMatchSelectWidth</c> is
    /// <see langword="false" />. The base class calls it with the width of the control; this class calls it
    /// when <c>IsPopupMatchSelectWidth</c> or <c>MinPopupWidth</c> changes. An override that does not call this
    /// method must set <c>EffectivePopupWidth</c> itself.
    /// </summary>
    /// <param name="selectWidth">
    /// The width of the select control.
    /// </param>
    protected override void ConfigurePopupMinWith(double selectWidth)
    {
        var matchedWidth = IsPopupMatchSelectWidth ? selectWidth : 0.0;
        SetCurrentValue(EffectivePopupWidthProperty, Math.Max(matchedWidth, MinPopupWidth));
    }

    /// <summary>
    /// Calls the base method, then keeps the selection box and the drop-down tree in step with the changed property.
    /// A change of the drop-down state, the selection, <see cref="IsMultiple" />, <c>FilterValue</c>,
    /// <c>PlaceholderText</c> or <c>IsFilterEnabled</c> updates the text, placeholder, tags and read-only state of
    /// the selection box; <see cref="IsMultiple" /> and <see cref="IsTreeCheckable" /> also set the selection mode
    /// of that tree. <c>StyleVariant</c> and <c>Status</c> update the pseudo classes, and the popup width settings
    /// update the effective popup width. An override must call this method for this state to stay in step.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TemplateProperty)
        {
            // An empty replacement has no template root and therefore no subsequent OnApplyTemplate callback.
            ClearPopupContent();
            _singleFilterInput = null;
            ReleasePopupTemplateParts();
            SubscriptionsOnOpen.Clear();
            PopupHasOpened = false;
        }
        else if (change.Property == IsDropDownOpenProperty)
        {
            ConfigureSingleFilterTextBox();
        }
        else if (change.Property == StyleVariantProperty ||
                 change.Property == StatusProperty)
        {
            UpdatePseudoClasses();
        }
        else if (change.Property == IsPopupMatchSelectWidthProperty ||
                 change.Property == MinPopupWidthProperty)
        {
            ConfigurePopupMinWith(DesiredSize.Width);
        }
        else if (change.Property == SelectedItemsProperty || change.Property == SelectedItemProperty)
        {
            ConfigureSelectedItemsCollectionChangedSource(SelectedItems);
            if (change.Property == (IsMultiple ? (AvaloniaProperty)SelectedItemsProperty : SelectedItemProperty))
            {
                CommitSelectionValue();
            }
            else
            {
                RefreshSelectionState();
            }
        }
        else if (change.Property == IsMultipleProperty)
        {
            ConfigureTreeSelectionMode();
            RefreshSelectionState();
        }
        else if (change.Property == FilterValueProperty)
        {
            ConfigurePlaceholderVisible();
            if (!IsDropDownOpen)
            {
                ConfigureSingleFilterTextBox();
            }
        }
        else if (change.Property == PlaceholderTextProperty)
        {
            ConfigureSingleFilterTextBox();
        }
        else if (change.Property == IsFilterEnabledProperty)
        {
            ConfigureSingleFilterTextBox();
        }
        else if (change.Property == IsTreeCheckableProperty)
        {
            SetCurrentValue(IsMultipleProperty, true);
            ConfigureTreeSelectionMode();
            RefreshSelectionState();
        }
        else if (change.Property == MaxCountProperty)
        {
            ConfigureMaxSelectReached();
        }
        else if (change.Property == ShowCheckedStrategyProperty)
        {
            BuildEffectiveSelectedItems();
        }
    }

    /// <summary>
    /// Discards the tree view of the previous template, calls the base method, then finds the filter text box and
    /// the box that receives pointer input through the overlay. Restores the selection box and creates the
    /// content of the drop-down when it is open.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ClearPopupContent();
        base.OnApplyTemplate(e);

        _singleFilterInput = e.NameScope.Find<SelectFilterTextBox>("PART_SingleFilterInput");
        if (Popup != null)
        {
            Popup.OverlayInputPassThroughElement =
                e.NameScope.Find<AddOnDecoratedBox>(AddOnDecoratedBox.AddOnDecoratedBoxPart);
        }

        ConfigureSelectionIsEmpty();
        UpdatePseudoClasses();
        ConfigureSingleFilterTextBox();
        ConfigurePlaceholderVisible();
        if (IsDropDownOpen)
        {
            EnsurePopupContent();
        }
    }

    /// <summary>
    /// Creates the tree view of the drop-down on the first call and puts it into the frame of the popup; later calls
    /// only make sure that the frame holds that tree view. The tree view reads the selection, filter, node and
    /// loading settings of this control through bindings, so it is created once. Nothing happens when the template
    /// has no popup part.
    /// </summary>
    protected override void EnsurePopupContent()
    {
        if (Popup == null)
        {
            return;
        }

        if (_treeView == null)
        {
            var treeView = new TreeSelectTreeView(_branchViews)
            {
                Name                = "PART_TreeView",
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment   = VerticalAlignment.Stretch,
                NodeHoverMode       = TreeItemHoverMode.Block,
                ItemsSource         = GetRootView(),
                // Focus stays in TreeSelect; keys are forwarded and only Enter / Space commit.
                Focusable                      = false,
                IsKeyboardMoveSelectionEnabled = false
            };
            treeView.Classes.Add(TreeSelectSemanticParts.PopupListClass);
            treeView.SetTemplatedParent(this);
            // The lazily created popup tree can be retired while its owner stays alive. Its local bindings must
            // also work with a custom popup template and end with this specific tree.
            var bindings = new CompositeDisposable();
            try
            {
                bindings.Add(treeView.Bind(SelectingItemsControl.AutoScrollToSelectedItemProperty, this[!AutoScrollToSelectedItemProperty]));
                bindings.Add(treeView.Bind(TreeView.ToggleTypeProperty, this[!TreeViewToggleTypeProperty]));
                bindings.Add(treeView.Bind(TreeView.IsDefaultExpandAllProperty, this[!IsDefaultExpandAllProperty]));
                bindings.Add(treeView.Bind(TreeView.DefaultExpandedPathsProperty, this[!DefaultExpandedPathsProperty]));
                bindings.Add(treeView.Bind(TreeView.FilterValueProperty, this[!FilterValueProperty]));
                bindings.Add(treeView.Bind(TreeView.FilterProperty, this[!FilterProperty]));
                bindings.Add(treeView.Bind(TreeView.FilterValueSelectorProperty, this[!FilterValueSelectorProperty]));
                bindings.Add(treeView.Bind(TreeView.FilterStrategyProperty, this[!FilterStrategyProperty]));
                bindings.Add(treeView.Bind(ItemsControl.ItemTemplateProperty, this[!ItemTemplateProperty]));
                bindings.Add(treeView.Bind(TreeView.DataLoaderProperty, this[!DataLoaderProperty]));
                bindings.Add(treeView.Bind(TreeView.FilterHighlightForegroundProperty, this[!FilterHighlightForegroundProperty]));
                bindings.Add(treeView.Bind(AvaloniaTreeView.SelectionModeProperty, this[!TreeViewSelectionModeProperty]));
                bindings.Add(treeView.Bind(TreeView.IsSelectableProperty, this[!IsTreeViewSelectableProperty]));
                bindings.Add(treeView.Bind(TreeView.IsCheckStrictlyProperty, this[!IsTreeCheckStrictlyProperty]));
                bindings.Add(treeView.Bind(TreeView.IsShowIconProperty, this[!IsShowIconProperty]));
                bindings.Add(treeView.Bind(TreeView.IsShowLeafIconProperty, this[!IsShowLeafIconProperty]));
                bindings.Add(treeView.Bind(TreeView.IsShowLineProperty, this[!IsShowLineProperty]));
                bindings.Add(treeView.Bind(TreeView.IsShowEmptyIndicatorProperty, this[!IsShowEmptyIndicatorProperty]));
                bindings.Add(treeView.Bind(TreeView.IsSwitcherRotationProperty, this[!IsSwitcherRotationProperty]));
                bindings.Add(treeView.Bind(TreeSelectTreeView.IsMaxSelectReachedProperty, this[!IsMaxSelectReachedProperty]));
            }
            catch
            {
                bindings.Dispose();
                treeView.SetTemplatedParent(null);
                throw;
            }
            _popupBindings = bindings;
            treeView.SelectionChanged    += HandleTreeViewSelectionChanged;
            treeView.CheckedItemsChanged += HandleTreeViewItemsCheckedChanged;
            treeView.CheckedItemsSyncCompleted += HandleTreeViewItemsCheckedChanged;
            _treeView = treeView;
            ProjectSelectionToTree();
        }

        // The popup frame is a static Border in the TreeSelectTheme template (Popup.Child). It is taken from
        // Popup.Child on every call, so that no cached field points at a stale instance after a template re-apply.
        if (Popup.Child is Border popupFrame && !ReferenceEquals(popupFrame.Child, _treeView))
        {
            popupFrame.Child = _treeView;
        }
    }

    /// <summary>
    /// Calls the base method, then clears the keyboard-active node of the drop-down tree and, in single selection,
    /// clears the filter text and brings the text box of the selection box in line with that.
    /// </summary>
    protected override void PopupClosed(object? sender, EventArgs e)
    {
        base.PopupClosed(sender, e);
        _treeView?.ClearKeyboardActiveItem();
        if (!IsMultiple)
        {
            FilterValue = null;
            ConfigureSingleFilterTextBox();
        }
    }

    /// <summary>
    /// Projects the current selection into the opened tree. In single selection, focus moves to the filter
    /// input when filtering is enabled.
    /// </summary>
    protected override void PopupOpened(object? sender, EventArgs e)
    {
        base.PopupOpened(sender, e);
        ProjectSelectionToTree();
        if (!IsMultiple && IsFilterEnabled)
        {
            _singleFilterInput?.Focus();
        }
    }

    /// <summary>
    /// Calls the base method, then keeps the drop-down open for a press inside the drop-down. While the drop-down is
    /// open, a press on this control outside the filter text box and outside the close button of a tag closes it.
    /// While it is closed, the press marks the control as pressed so that the matching release opens it.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if(!e.Handled && e.Source is Visual source)
        {
            if (Popup?.IsInsidePopup(source) == true)
            {
                e.Handled = true;
                return;
            }
        }

        if (IsDropDownOpen)
        {
            // When a drop-down is open with OverlayDismissEventPassThrough enabled and the control
            // is pressed, close the drop-down
            if (e.Source is Control sourceControl)
            {
                var filterTextBox = sourceControl.FindAncestorOfType<SelectFilterTextBox>(includeSelf: true);
                if (filterTextBox != null)
                {
                    return;
                }

                if (SelectTag.IsCloseButtonSource(sourceControl))
                {
                    e.Handled = true;
                    return;
                }
            }

            SetCurrentValue(IsDropDownOpenProperty, false);
            e.Handled = true;
        }
        else
        {
            PseudoClasses.Set(StdPseudoClass.Pressed, true);
        }
    }

    /// <summary>
    /// Marks a release inside the drop-down as handled so that it does not toggle the drop-down. A release on this
    /// control that follows a press on it toggles the drop-down, unless it lands on the close button of a tag; that
    /// release is marked as handled as well. The pressed state is cleared and the base method is called last.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (!e.Handled && e.Source is Visual source)
        {
            if (Popup?.IsInsidePopup(source) == true)
            {
                e.Handled = true;
            }
            else if (PseudoClasses.Contains(StdPseudoClass.Pressed))
            {
                var clickInTagCloseButton = false;
                if (e.Source is Control sourceControl)
                {
                    clickInTagCloseButton = SelectTag.IsCloseButtonSource(sourceControl);
                }

                if (!clickInTagCloseButton)
                {
                    SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
                }
                e.Handled = true;
            }
        }

        PseudoClasses.Set(StdPseudoClass.Pressed, false);
        base.OnPointerReleased(e);
    }

    #region 实现 FormItem 接口

    /// <summary>
    /// Assigns the value that a form pushes to this control: an <c>ITreeItemNode</c> becomes
    /// <see cref="SelectedItem" /> in single selection, an <c>IList&lt;ITreeItemNode&gt;</c> becomes
    /// <see cref="SelectedItems" /> in multiple selection, and a value of any other type clears the selection.
    /// </summary>
    protected override void NotifySetFormValue(object? value)
    {
        if (!IsMultiple)
        {
            SelectedItem = value as ITreeItemNode;
        }
        else
        {
            SelectedItems = value as IList<ITreeItemNode>;
        }
    }

    /// <summary>
    /// Returns the value that a form reads from this control: <see cref="SelectedItem" /> in single selection and
    /// <see cref="SelectedItems" /> in multiple selection, either of which is <see langword="null" /> when
    /// nothing is selected.
    /// </summary>
    protected override object? NotifyGetFormValue()
    {
        if (!IsMultiple)
        {
            return SelectedItem;
        }
        return SelectedItems;
    }

    /// <summary>
    /// Clears the selection when a form resets this control: <see cref="SelectedItem" /> is set to
    /// <see langword="null" /> in single selection and <see cref="SelectedItems" /> in multiple selection.
    /// </summary>
    protected override void NotifyClearFormValue()
    {
        if (!IsMultiple)
        {
            SelectedItem = null;
        }
        else
        {
            SelectedItems = null;
        }
    }
    #endregion

    private void HandleItemsSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        var source = args.GetNewValue<IEnumerable<ITreeItemNode>?>();
        var revision = _selectionRevision;
        var multiple = IsMultiple;
        _treeView?.DisconnectNodeSource();
        if (!ReferenceEquals(ItemsSource, source))
        {
            return;
        }
        var selectedItemPath = multiple ? null : TreeView.BuildNodeIdentityPath(SelectedItem);
        var selectedItemPaths = multiple ? BuildSelectedNodeIdentityPaths(SelectedItems) : null;

        ReleaseSelectionBranches();
        ReleaseRootView();
        _items.SetItemsSource(source);
        if (!ReferenceEquals(ItemsSource, source))
        {
            return;
        }
        if (_treeView is { } tree)
        {
            tree.ItemsSource = GetRootView();
        }

        // A source or selection observer may install a newer value synchronously during the swap.
        if (!ReferenceEquals(ItemsSource, source))
        {
            return;
        }
        if (revision == _selectionRevision && !multiple && !IsMultiple)
        {
            SelectedItem = selectedItemPath is null ? null : FindNodeByPath(selectedItemPath);
        }
        else if (revision == _selectionRevision && multiple && IsMultiple && selectedItemPaths is not null)
        {
            var remappedItems = new List<ITreeItemNode>(selectedItemPaths.Count);
            foreach (var path in selectedItemPaths)
            {
                if (FindNodeByPath(path) is { } node)
                {
                    remappedItems.Add(node);
                }
            }
            if (SelectedItems is { } current && !current.SequenceEqual(remappedItems, ReferenceEqualityComparer.Instance))
            {
                SelectedItems = remappedItems.Count > 0 ? remappedItems : null;
            }
        }

        // The popup tree may still be replaying its source. Its owner selection is authoritative
        // after the remap, even if checked items were synchronized one node at a time.
        ProjectSelectionToTree();
        ObserveSelectionBranches();
        _treeView?.CaptureOwnerSelectionForItemsSourceReplay();
    }

    private void ConfigureSelectedItemsCollectionChangedSource(IList<ITreeItemNode>? selectedItems)
    {
        if (!this.IsAttachedToVisualTree())
        {
            ReleaseSelectedItemsCollectionChangedSource();
            return;
        }

        if (ReferenceEquals(_selectedItemsCollectionChangedSource, selectedItems))
        {
            return;
        }

        ReleaseSelectedItemsCollectionChangedSource();

        _selectedItemsCollectionChangedSource = selectedItems as INotifyCollectionChanged;
        if (_selectedItemsCollectionChangedSource != null)
        {
            _selectedItemsCollectionChangedSource.CollectionChanged += HandleSelectedItemsCollectionChanged;
        }
    }

    private void ReleaseSelectedItemsCollectionChangedSource()
    {
        if (_selectedItemsCollectionChangedSource != null)
        {
            _selectedItemsCollectionChangedSource.CollectionChanged -= HandleSelectedItemsCollectionChanged;
            _selectedItemsCollectionChangedSource = null;
        }
    }

    private void HandleSelectedItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!ReferenceEquals(sender, _selectedItemsCollectionChangedSource))
        {
            return;
        }

        if (IsMultiple)
        {
            CommitSelectionValue();
        }
        else
        {
            RefreshSelectionState();
        }
    }

    private void CommitSelectionValue()
    {
        var revision = ++_selectionRevision;
        RefreshSelectionState();
        if (revision == _selectionRevision)
        {
            NotifyFormValueChanged(IsMultiple ? SelectedItems : SelectedItem);
        }
    }

    private void RefreshSelectionState()
    {
        ConfigurePlaceholderVisible();
        ConfigureSelectionIsEmpty();
        if (IsMultiple)
        {
            SetCurrentValue(SelectedCountProperty, SelectedItems?.Count ?? 0);
        }
        else
        {
            SetCurrentValue(SelectedCountProperty, SelectedItem != null ? 1 : 0);
        }
        ConfigureSingleFilterTextBox();
        ObserveSelectionBranches();
        ProjectSelectionToTree();
        BuildEffectiveSelectedItems();
        ConfigureMaxSelectReached();
    }

    private TreeSelectNodeCollection GetRootView()
    {
        if (_rootView is null || !ReferenceEquals(_rootView.Nodes, _items.Source))
        {
            ReleaseRootView();
            _rootView = new TreeSelectNodeCollection(_items.Source);
            _rootView.RemovalCompleted += HandleRemovalCompleted;
        }
        return _rootView;
    }

    private void ReleaseRootView()
    {
        if (_rootView is { } view)
        {
            view.RemovalCompleted -= HandleRemovalCompleted;
            _rootView = null;
        }
    }

    private void HandleRemovalCompleted(object? sender, NotifyCollectionChangedEventArgs change)
    {
        if (sender is not TreeSelectNodeCollection view ||
            (!ReferenceEquals(view, _rootView) && !_selectionBranches.Contains(view)))
        {
            return;
        }

        ReconcileSelectionAfterRemoval(change.OldItems);
    }

    private void ReconcileSelectionAfterRemoval(IEnumerable? oldItems)
    {
        var revision = _selectionRevision;
        PruneRemovedSelection(oldItems);
        if (revision == _selectionRevision)
        {
            // A reset can discard the popup's selection even when every selected data reference survived.
            ProjectSelectionToTree();
        }
    }

    private void ObserveSelectionBranches()
    {
        ReleaseSelectionBranches();
        if (!this.IsAttachedToVisualTree() ||
            (IsMultiple ? SelectedItems is not { Count: > 0 } : SelectedItem is null))
        {
            return;
        }

        GetRootView();
        var ancestors = new HashSet<ITreeItemNode>(ReferenceEqualityComparer.Instance);
        void ObserveAncestors(ITreeItemNode node)
        {
            for (var parent = node.ParentNode as ITreeItemNode; parent is not null && ancestors.Add(parent);
                 parent = parent.ParentNode as ITreeItemNode)
            {
                ObserveSelectionBranch(parent.Children);
                if (parent is BindableTreeItemNode bindable && _selectionParents.Add(bindable))
                {
                    bindable.PropertyChanged += HandleSelectionParentChanged;
                }
            }
        }

        if (IsMultiple)
        {
            foreach (var node in SelectedItems!)
            {
                ObserveAncestors(node);
            }
        }
        else
        {
            ObserveAncestors(SelectedItem!);
        }
    }

    private void ObserveSelectionBranch(IEnumerable branch)
    {
        if (branch is INotifyCollectionChanged)
        {
            var view = _branchViews.Get(branch);
            if (_selectionBranches.Add(view))
            {
                view.RemovalCompleted += HandleRemovalCompleted;
            }
        }
    }

    private void ReleaseSelectionBranches()
    {
        foreach (var branch in _selectionBranches)
        {
            branch.RemovalCompleted -= HandleRemovalCompleted;
        }
        _selectionBranches.Clear();
        foreach (var node in _selectionParents)
        {
            node.PropertyChanged -= HandleSelectionParentChanged;
        }
        _selectionParents.Clear();
    }

    private void HandleSelectionParentChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == BindableTreeItemNode.ChildrenProperty && sender is BindableTreeItemNode parent &&
            _selectionParents.Contains(parent) && ReferenceEquals(parent.Children, change.NewValue))
        {
            PruneRemovedSelection(change.GetOldValue<IList<ITreeItemNode>>());
            ObserveSelectionBranches();
        }
    }

    private void PruneRemovedSelection(IEnumerable? oldItems)
    {
        var removed = oldItems is null ? null : CollectSubtreeNodes(oldItems.OfType<ITreeItemNode>());
        bool HasLeft(ITreeItemNode node) => (removed is null || removed.Contains(node)) && !IsInCurrentTree(node);
        if (IsMultiple && SelectedItems is { } selected)
        {
            var kept = selected.Where(node => !HasLeft(node)).ToList();
            if (kept.Count != selected.Count)
            {
                SelectedItems = kept;
            }
        }
        else if (!IsMultiple && SelectedItem is { } item && HasLeft(item))
        {
            SelectedItem = null;
        }
    }

    private static HashSet<ITreeItemNode> CollectSubtreeNodes(IEnumerable<ITreeItemNode> roots)
    {
        var nodes = new HashSet<ITreeItemNode>(ReferenceEqualityComparer.Instance);
        var pending = new Stack<ITreeItemNode>(roots);
        while (pending.TryPop(out var node))
        {
            if (nodes.Add(node))
            {
                foreach (var child in node.Children)
                {
                    pending.Push(child);
                }
            }
        }
        return nodes;
    }

    private bool IsInCurrentTree(ITreeItemNode node)
    {
        while (node.ParentNode is ITreeItemNode parent)
        {
            if (!parent.Children.Contains(node, ReferenceEqualityComparer.Instance))
            {
                return false;
            }
            node = parent;
        }
        return TreeView.IndexOfReference(_items.Source, node) >= 0;
    }

    private void HandleClearRequest()
    {
        Clear();
    }

    private void ConfigurePlaceholderVisible()
    {
        SetCurrentValue(IsPlaceholderTextVisibleProperty,
            IsMultiple &&
            SelectedItem == null &&
            (SelectedItems == null || SelectedItems?.Count == 0) &&
            string.IsNullOrEmpty(FilterValue?.ToString()));
    }

    private void ClearPopupContent()
    {
        if (_treeView is not { } tree)
        {
            return;
        }

        var frame = Popup?.Child as Border;
        var bindings = _popupBindings;
        _treeView = null;
        _popupBindings = null;
        tree.SelectionChanged -= HandleTreeViewSelectionChanged;
        tree.CheckedItemsChanged -= HandleTreeViewItemsCheckedChanged;
        tree.CheckedItemsSyncCompleted -= HandleTreeViewItemsCheckedChanged;
        bindings?.Dispose();
        tree.ItemsSource = null;
        tree.SetTemplatedParent(null);
        if (frame is not null && ReferenceEquals(frame.Child, tree))
        {
            frame.Child = null;
        }
    }

    private void HandleTreeViewSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (IsTreeCheckable || sender is not TreeView tree || !AcceptsPopupSelection(tree))
        {
            return;
        }

        if (IsMultiple)
        {
            CommitPopupSelection(tree.SelectedItems);
        }
        else
        {
            SelectedItem = tree.SelectedItem as ITreeItemNode;
        }
    }

    private void HandleTreeViewItemsCheckedChanged(object? sender, EventArgs e)
    {
        if (IsTreeCheckable && sender is TreeView { SyncingCheckedItems: false } tree && AcceptsPopupSelection(tree))
        {
            CommitPopupSelection(tree.CheckedItems);
        }
    }

    private bool AcceptsPopupSelection(TreeView tree) =>
        tree.IsLoaded && ReferenceEquals(_treeView, tree) && _selectionProjection == SelectionProjection.Idle &&
        _rootView is not { IsRemovingItems: true } && !_selectionBranches.Any(branch => branch.IsRemovingItems) &&
        !_branchViews.DeferRowSelection(ReconcileSelectionAfterRemoval);

    private void CommitPopupSelection(IList items)
    {
        if (SelectedItems is { } current && current.Count == items.Count &&
            new HashSet<ITreeItemNode>(current, ReferenceEqualityComparer.Instance).SetEquals(items.Cast<ITreeItemNode>()))
        {
            return;
        }
        SelectedItems = items.Cast<ITreeItemNode>().ToList();
    }

    private void ConfigureSelectionIsEmpty()
    {
        SetCurrentValue(IsSelectionEmptyProperty, SelectedItem == null && (SelectedItems == null || SelectedItems?.Count == 0));
    }

    private void ConfigureSingleFilterTextBox()
    {
        if (_singleFilterInput == null)
        {
            return;
        }

        _singleFilterInput.Width = double.NaN;

        if (IsMultiple)
        {
            _singleFilterInput.Focusable            = false;
            _singleFilterInput.IsCaretLockedToStart = true;
            _singleFilterInput.IsReadOnly           = true;
            _singleFilterInput.PlaceholderText      = null;
            SetSingleFilterInputText(null);
            ResetSingleFilterInputCaret();
            return;
        }

        var selectedText = SelectedItem?.Header?.ToString();
        var isEditableSearch = IsDropDownOpen && IsFilterEnabled;
        _singleFilterInput.Focusable            = IsFilterEnabled;
        _singleFilterInput.IsCaretLockedToStart = !isEditableSearch;
        if (isEditableSearch)
        {
            _singleFilterInput.IsReadOnly           = false;
            _singleFilterInput.PlaceholderText      = selectedText ?? PlaceholderText;
            SetSingleFilterInputText(string.Empty);
            ResetSingleFilterInputCaret();
        }
        else
        {
            _singleFilterInput.IsReadOnly           = true;
            _singleFilterInput.PlaceholderText      = PlaceholderText;
            SetSingleFilterInputText(selectedText ?? string.Empty);
            ResetSingleFilterInputCaret();
        }
    }

    private void SetSingleFilterInputText(string? text)
    {
        if (_singleFilterInput == null || _singleFilterInput.Text == text)
        {
            return;
        }

        _syncingSingleFilterInputText = true;
        try
        {
            _singleFilterInput.Text = text;
        }
        finally
        {
            _syncingSingleFilterInputText = false;
        }
    }

    private void ResetSingleFilterInputCaret()
    {
        if (_singleFilterInput == null)
        {
            return;
        }

        _singleFilterInput.ResetCaretToStart();
    }

    private void HandleTreeViewItemClicked(TreeViewItem viewItem)
    {
        if (!IsMultiple)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
        }
    }

    private void HandleSearchInputTextChanged(TextChangedEventArgs e)
    {
        if (Filter != null)
        {
            if (e.Source is AbstractTextInput textInput)
            {
                if (ReferenceEquals(textInput, _singleFilterInput) &&
                    !IsMultiple &&
                    (_syncingSingleFilterInputText || !IsDropDownOpen || !IsFilterEnabled))
                {
                    e.Handled = true;
                    return;
                }

                var searchText = textInput.Text?.Trim();
                FilterValue = string.IsNullOrEmpty(searchText) ? null : searchText;
            }
            ConfigurePlaceholderVisible();
        }

        e.Handled = true;
    }

    private void ConfigureTreeSelectionMode()
    {
        if (!IsTreeCheckable)
        {
            if (IsMultiple)
            {
                TreeViewSelectionMode = SelectionMode.Multiple | SelectionMode.Toggle;
            }
            else
            {
                TreeViewSelectionMode = SelectionMode.Single;
            }

            TreeViewToggleType   = ItemToggleType.None;
            IsTreeViewSelectable = true;
        }
        else
        {
            TreeViewSelectionMode = SelectionMode.Toggle;
            TreeViewToggleType    = ItemToggleType.CheckBox;
            IsTreeViewSelectable  = false;
        }
    }

    private void ConfigureMaxSelectReached()
    {
        if (IsMultiple)
        {
            IsMaxSelectReached = MaxCount <= SelectedItems?.Count;
        }
        else
        {
            IsMaxSelectReached = false;
        }
    }

    private void HandleTagCloseRequest(RoutedEventArgs e)
    {
        if (!IsMultiple)
        {
            return;
        }
        if (e.Source is SelectTag { Item: ITreeItemNode node } && SelectedItems is { } selected)
        {
            var removed = CollectSubtreeNodes(new[] { node });
            SelectedItems = selected.Where(item => !removed.Contains(item)).ToList();
        }
        e.Handled = true;
    }

    private void ProjectSelectionToTree()
    {
        if (_treeView is null)
        {
            return;
        }
        if (_selectionProjection != SelectionProjection.Idle)
        {
            _selectionProjection = SelectionProjection.Requested;
            return;
        }

        // Popup events raised by a projection are intermediate. An owner edit made in a synchronous callback
        // gets its own pass once the current projection unwinds.
        try
        {
            do
            {
                _selectionProjection = SelectionProjection.Applying;
                if (_treeView is { } tree)
                {
                    if (!IsTreeCheckable && tree.CheckedItems.Count > 0)
                    {
                        tree.CheckedItems.Clear();
                    }
                    if (IsMultiple)
                    {
                        ProjectMultipleSelection(tree);
                    }
                    else if (!ReferenceEquals(tree.SelectedItem, SelectedItem) || tree.SelectedItems.Count > 1)
                    {
                        tree.SelectedItem = SelectedItem;
                    }
                }
            }
            while (_selectionProjection == SelectionProjection.Requested);
        }
        finally
        {
            _selectionProjection = SelectionProjection.Idle;
        }
    }

    private void ProjectMultipleSelection(TreeView tree)
    {
        var checkable = IsTreeCheckable;
        var target = checkable ? tree.CheckedItems : tree.SelectedItems;
        var selected = SelectedItems;
        if (selected is null || (!checkable && selected.Count == 0))
        {
            if (target.Count > 0)
            {
                target.Clear();
            }
            return;
        }

        var desired = new HashSet<ITreeItemNode>(selected, ReferenceEqualityComparer.Instance);
        // Remove from the end. A cascade can also remove other entries, so recheck the index before use.
        var previous = target.Cast<ITreeItemNode>().ToArray();
        for (var i = previous.Length - 1; i >= 0; --i)
        {
            var node = previous[i];
            if (desired.Contains(node))
            {
                continue;
            }
            var index = i < target.Count && ReferenceEquals(target[i], node) ? i : TreeView.IndexOfReference(target, node);
            if (index >= 0)
            {
                if (checkable && !IsInCurrentTree(node))
                {
                    // Removing data retires checked membership without unchecking the application-owned node.
                    using (tree.BeginCheckedItemsSync())
                    {
                        target.RemoveAt(index);
                    }
                }
                else
                {
                    target.RemoveAt(index);
                }
            }
        }
        if (selected.Count == 0 || _selectionProjection == SelectionProjection.Requested)
        {
            return;
        }
        var present = checkable ? null :
            new HashSet<ITreeItemNode>(target.Cast<ITreeItemNode>(), ReferenceEqualityComparer.Instance);
        foreach (var node in selected.ToArray())
        {
            if (present is null)
            {
                // An earlier addition can already have checked this node through a cascade.
                tree.AddCheckedItemCore(node);
            }
            else if (present.Add(node))
            {
                target.Add(node);
            }
            if (_selectionProjection == SelectionProjection.Requested)
            {
                break;
            }
        }
    }

    private void BuildEffectiveSelectedItems()
    {
        if (SelectedItems != null)
        {
            if (SelectedItems.Count == 0 || ShowCheckedStrategy == TreeSelectCheckedStrategy.All)
            {
                EffectiveSelectedItems = new List<ITreeItemNode>(SelectedItems);
            }
            else
            {
                var effectiveSelectedItems = new List<ITreeItemNode>(SelectedItems.Count);
                var showCheckedStrategy    = ShowCheckedStrategy;
                if ((showCheckedStrategy & TreeSelectCheckedStrategy.ShowParent) == TreeSelectCheckedStrategy.ShowParent)
                {
                    var selectedSet          = new HashSet<ITreeItemNode>(SelectedItems, ReferenceEqualityComparer.Instance);
                    var fullySelectedParents = new HashSet<ITreeItemNode>(SelectedItems.Count,
                        ReferenceEqualityComparer.Instance);
                    foreach (var node in SelectedItems)
                    {
                        if (AreAllChildrenSelected(node.Children, selectedSet))
                        {
                            fullySelectedParents.Add(node);
                        }
                    }
                    foreach (var node in SelectedItems)
                    {
                        if (!HasSelectedAncestor(node, fullySelectedParents))
                        {
                            effectiveSelectedItems.Add(node);
                        }
                    }
                }
                if ((showCheckedStrategy & TreeSelectCheckedStrategy.ShowChild) == TreeSelectCheckedStrategy.ShowChild)
                {
                    foreach (var node in SelectedItems)
                    {
                        if (!HasChildren(node.Children))
                        {
                            effectiveSelectedItems.Add(node);
                        }
                    }
                }
                EffectiveSelectedItems = effectiveSelectedItems;
            }
        }
        else
        {
            EffectiveSelectedItems = null;
        }
    }

    private static List<TreeNodePath>? BuildSelectedNodeIdentityPaths(ICollection<ITreeItemNode>? nodes)
    {
        if (nodes == null)
        {
            return null;
        }

        var paths = new List<TreeNodePath>(nodes.Count);
        foreach (var node in nodes)
        {
            var path = TreeView.BuildNodeIdentityPath(node);
            if (path != null)
            {
                paths.Add(path);
            }
        }
        return paths;
    }

    private ITreeItemNode? FindNodeByPath(TreeNodePath path)
    {
        IEnumerable siblings = Items;
        ITreeItemNode? match = null;
        foreach (var segment in path.Segments)
        {
            match = null;
            foreach (ITreeItemNode node in siblings)
            {
                if (segment == node.ItemKey || segment == node.Value?.ToString())
                {
                    match = node;
                    break;
                }
            }
            if (match is null)
            {
                return null;
            }
            siblings = match.Children;
        }
        return match;
    }

    private static bool AreAllChildrenSelected(
        IEnumerable<ITreeItemNode> children,
        ISet<ITreeItemNode> selected)
    {
        foreach (var child in children)
        {
            if (!selected.Contains(child))
            {
                return false;
            }
        }
        return true;
    }

    private static bool HasChildren(IEnumerable<ITreeItemNode> children)
    {
        if (children is ICollection<ITreeItemNode> collection)
        {
            return collection.Count > 0;
        }

        if (children is IReadOnlyCollection<ITreeItemNode> readOnlyCollection)
        {
            return readOnlyCollection.Count > 0;
        }

        foreach (var _ in children)
        {
            return true;
        }
        return false;
    }

    private static bool HasSelectedAncestor(ITreeItemNode node, ISet<ITreeItemNode> selectedAncestors)
    {
        var current = node.ParentNode as ITreeItemNode;
        while (current != null)
        {
            if (selectedAncestors.Contains(current))
            {
                return true;
            }
            current = current.ParentNode as ITreeItemNode;
        }
        return false;
    }
}
