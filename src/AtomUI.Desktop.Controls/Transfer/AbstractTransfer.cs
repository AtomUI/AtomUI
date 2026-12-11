using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Data;
using AtomUI.Icons.AntDesign;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Metadata;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Base class of the controls that move items between a source panel and a target panel.
/// The class splits <see cref="ItemsSource" /> into the item sources of the two panels from
/// <see cref="TargetKeys" /> and the filter text, keeps <see cref="SelectedKeys" /> and
/// <see cref="TargetKeys" /> synchronized with the panels, and moves items by adding keys to or
/// removing keys from <see cref="TargetKeys" />. <see cref="ListTransfer" /> and
/// <see cref="TreeTransfer" /> provide the panel views and the themes with the operation buttons.
/// </summary>
public abstract partial class AbstractTransfer: TemplatedControl,
                                        IMotionAwareControl,
                                        IInputControlStatusAware,
                                        ICustomizableSizeTypeAware
{
    #region 公共属性定义
    
    /// <summary>
    /// Identifies the <see cref="ItemsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<IItemKey>?> ItemsSourceProperty =
        AvaloniaProperty.Register<AbstractTransfer, IEnumerable<IItemKey>?>(nameof(ItemsSource));
    
    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<AbstractTransfer>();
    
    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractTransfer>();
    
    /// <summary>
    /// Identifies the <see cref="ListWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ListWidthProperty =
        AvaloniaProperty.Register<AbstractTransfer, double>(nameof(ListWidth), double.NaN);
    
    /// <summary>
    /// Identifies the <see cref="ListHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ListHeightProperty =
        AvaloniaProperty.Register<AbstractTransfer, double>(nameof(ListHeight), double.NaN);
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractTransfer>();
    
    /// <summary>
    /// Identifies the <see cref="SourceViewFooter" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SourceViewFooterProperty =
        AvaloniaProperty.Register<AbstractTransfer, object?>(nameof(SourceViewFooter));
    
    /// <summary>
    /// Identifies the <see cref="SourceViewFooterTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SourceViewFooterTemplateProperty =
        AvaloniaProperty.Register<AbstractTransfer, IDataTemplate?>(nameof(SourceViewFooterTemplate));
    
    /// <summary>
    /// Identifies the <see cref="TargetViewFooter" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TargetViewFooterProperty =
        AvaloniaProperty.Register<AbstractTransfer, object?>(nameof(TargetViewFooter));
    
    /// <summary>
    /// Identifies the <see cref="TargetViewFooterTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TargetViewFooterTemplateProperty =
        AvaloniaProperty.Register<AbstractTransfer, IDataTemplate?>(nameof(TargetViewFooterTemplate));
    
    /// <summary>
    /// Identifies the <see cref="SelectionsIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> SelectionsIconProperty =
        AvaloniaProperty.Register<AbstractTransfer, IIconTemplate?>(nameof(SelectionsIcon));
    
    /// <summary>
    /// Identifies the <see cref="ToSourceTransferIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ToSourceTransferIconProperty =
        AvaloniaProperty.Register<AbstractTransfer, PathIcon?>(nameof(ToSourceTransferIcon));
    
    /// <summary>
    /// Identifies the <see cref="ToTargetTransferIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ToTargetTransferIconProperty =
        AvaloniaProperty.Register<AbstractTransfer, PathIcon?>(nameof(ToTargetTransferIcon));
    
    /// <summary>
    /// Identifies the <see cref="SourceTitle" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SourceTitleProperty =
        AvaloniaProperty.Register<AbstractTransfer, object?>(nameof(SourceTitle));
    
    /// <summary>
    /// Identifies the <see cref="SourceTitleTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SourceTitleTemplateProperty =
        AvaloniaProperty.Register<AbstractTransfer, IDataTemplate?>(nameof(SourceTitleTemplate));
    
    /// <summary>
    /// Identifies the <see cref="TargetTitle" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TargetTitleProperty =
        AvaloniaProperty.Register<AbstractTransfer, object?>(nameof(TargetTitle));
    
    /// <summary>
    /// Identifies the <see cref="TargetTitleTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TargetTitleTemplateProperty =
        AvaloniaProperty.Register<AbstractTransfer, IDataTemplate?>(nameof(TargetTitleTemplate));
    
    /// <summary>
    /// Identifies the <see cref="IsOneWay" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOneWayProperty =
        AvaloniaProperty.Register<AbstractTransfer, bool>(nameof(IsOneWay));
    
    /// <summary>
    /// Identifies the <see cref="SelectedKeys" /> property.
    /// </summary>
    public static readonly StyledProperty<IList<EntityKey>?> SelectedKeysProperty =
        AvaloniaProperty.Register<AbstractTransfer, IList<EntityKey>?>(
            nameof(SelectedKeys),
            defaultBindingMode: BindingMode.TwoWay);
    
    /// <summary>
    /// Identifies the <see cref="TargetKeys" /> property.
    /// </summary>
    public static readonly StyledProperty<IList<EntityKey>?> TargetKeysProperty =
        AvaloniaProperty.Register<AbstractTransfer, IList<EntityKey>?>(
            nameof(TargetKeys),
            defaultBindingMode: BindingMode.TwoWay);
    
    /// <summary>
    /// Identifies the <see cref="IsFilterEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsFilterEnabledProperty =
        AvaloniaProperty.Register<AbstractTransfer, bool>(nameof(IsFilterEnabled), false);
    
    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<AbstractTransfer, IValueFilter?>(nameof(Filter), ValueFilterFactory.BuildFilter(ValueFilterMode.Contains));
    
    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<AbstractTransfer, DefaultFilterValueSelector?>(
            nameof(FilterValueSelector));
    
    /// <summary>
    /// Identifies the <see cref="FilterPlaceholderText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> FilterPlaceholderTextProperty =
        AvaloniaProperty.Register<AbstractTransfer, string?>(nameof(FilterPlaceholderText));
    
    /// <summary>
    /// Identifies the <see cref="ToSourceButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ToSourceButtonTextProperty =
        AvaloniaProperty.Register<AbstractTransfer, string?>(nameof(ToSourceButtonText));
    
    /// <summary>
    /// Identifies the <see cref="ToTargetButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ToTargetButtonTextProperty =
        AvaloniaProperty.Register<AbstractTransfer, string?>(nameof(ToTargetButtonText));
    
    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        ItemsControl.ItemTemplateProperty.AddOwner<AbstractTransfer>();
    
    /// <summary>
    /// Identifies the <see cref="IsStretchView" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsStretchViewProperty =
        AvaloniaProperty.Register<AbstractTransfer, bool>(nameof(IsStretchView));
    
    
    /// <summary>
    /// All items the two panels are built from. The source panel lists the items whose key is not in
    /// <see cref="TargetKeys" />, the target panel the items whose key is, and each panel only the
    /// items that match its filter text. The panel item sources are snapshots of this collection, which
    /// is not observed: a change made to it shows the next time the panel items are rebuilt, for example
    /// when the filter text or <see cref="TargetKeys" /> changes. The default is <see langword="null" />,
    /// which leaves both panels empty.
    /// </summary>
    public IEnumerable<IItemKey>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }
    
    /// <summary>
    /// Validation status of both panels. While the control is enabled, <c>Error</c> paints the border of
    /// both panels in the error color and <c>Warning</c> in the warning color.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
    
    /// <summary>
    /// Size of both panels, passed to the panel views. The operation buttons between them stay small,
    /// and the width and the height of a panel follow <see cref="ListWidth" /> and
    /// <see cref="ListHeight" />.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    
    /// <summary>
    /// Width of each panel; <see cref="double.NaN" /> lets a panel take the width of its content. The
    /// theme sets the value from the control's <c>ListWidth</c> token while <see cref="IsStretchView" />
    /// is <see langword="false" /> and to <c>NaN</c> while it is <see langword="true" />, so that both
    /// panels share the available width.
    /// </summary>
    public double ListWidth
    {
        get => GetValue(ListWidthProperty);
        set => SetValue(ListWidthProperty, value);
    }
    
    /// <summary>
    /// Height of the list inside each panel; the header, the search box and the footer take additional
    /// space. The theme sets the value from the control's <c>ListHeight</c> token. An explicit
    /// <see cref="double.NaN" /> lets the list grow with its items.
    /// </summary>
    public double ListHeight
    {
        get => GetValue(ListHeightProperty);
        set => SetValue(ListHeightProperty, value);
    }
    
    /// <summary>
    /// Content of the footer area at the bottom of the source panel. The footer area is visible only
    /// while this value is not <see langword="null" />; the default is <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(SourceViewFooterTemplate))]
    public object? SourceViewFooter
    {
        get => GetValue(SourceViewFooterProperty);
        set => SetValue(SourceViewFooterProperty, value);
    }
    
    /// <summary>
    /// Template used to display <see cref="SourceViewFooter" /> in the footer of the source panel. When
    /// it is <see langword="null" />, the footer is displayed without a template.
    /// </summary>
    public IDataTemplate? SourceViewFooterTemplate
    {
        get => GetValue(SourceViewFooterTemplateProperty);
        set => SetValue(SourceViewFooterTemplateProperty, value);
    }
    
    /// <summary>
    /// Content of the footer area at the bottom of the target panel. The footer area is visible only
    /// while this value is not <see langword="null" />; the default is <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(TargetViewFooterTemplate))]
    public object? TargetViewFooter
    {
        get => GetValue(TargetViewFooterProperty);
        set => SetValue(TargetViewFooterProperty, value);
    }
    
    /// <summary>
    /// Template used to display <see cref="TargetViewFooter" /> in the footer of the target panel. When
    /// it is <see langword="null" />, the footer is displayed without a template.
    /// </summary>
    public IDataTemplate? TargetViewFooterTemplate
    {
        get => GetValue(TargetViewFooterTemplateProperty);
        set => SetValue(TargetViewFooterTemplateProperty, value);
    }
    
    /// <summary>
    /// Controls whether the selection dropdown and the panel views play their motion. The theme sets the
    /// value from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    /// <summary>
    /// Icon of the selection dropdown button in the header of each panel; the dropdown selects the
    /// items of the panel in bulk. The theme supplies a down arrow, which both panels use unless a value
    /// is set here.
    /// </summary>
    public IIconTemplate? SelectionsIcon
    {
        get => GetValue(SelectionsIconProperty);
        set => SetValue(SelectionsIconProperty, value);
    }
    
    /// <summary>
    /// Icon of the button that moves the items checked in the target panel back to the source panel.
    /// When the value is <see langword="null" /> at the time the template is applied, the control sets a
    /// <see cref="LeftOutlined" /> icon instead.
    /// </summary>
    public PathIcon? ToSourceTransferIcon
    {
        get => GetValue(ToSourceTransferIconProperty);
        set => SetValue(ToSourceTransferIconProperty, value);
    }
    
    /// <summary>
    /// Icon of the button that moves the items checked in the source panel to the target panel. When
    /// the value is <see langword="null" /> at the time the template is applied, the control sets a
    /// <see cref="RightOutlined" /> icon instead.
    /// </summary>
    public PathIcon? ToTargetTransferIcon
    {
        get => GetValue(ToTargetTransferIconProperty);
        set => SetValue(ToTargetTransferIconProperty, value);
    }
    
    /// <summary>
    /// Title shown in the header of the source panel, aligned to its right edge. The default is
    /// <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(SourceTitleTemplate))]
    public object? SourceTitle
    {
        get => GetValue(SourceTitleProperty);
        set => SetValue(SourceTitleProperty, value);
    }
    
    /// <summary>
    /// Template used to display <see cref="SourceTitle" /> in the header of the source panel.
    /// </summary>
    public IDataTemplate? SourceTitleTemplate
    {
        get => GetValue(SourceTitleTemplateProperty);
        set => SetValue(SourceTitleTemplateProperty, value);
    }

    /// <summary>
    /// Title shown in the header of the target panel, aligned to its right edge. The default is
    /// <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(TargetTitleTemplate))]
    public object? TargetTitle
    {
        get => GetValue(TargetTitleProperty);
        set => SetValue(TargetTitleProperty, value);
    }
    
    /// <summary>
    /// Template used to display <see cref="TargetTitle" /> in the header of the target panel.
    /// </summary>
    public IDataTemplate? TargetTitleTemplate
    {
        get => GetValue(TargetTitleTemplateProperty);
        set => SetValue(TargetTitleTemplateProperty, value);
    }
    
    /// <summary>
    /// Makes the transfer one-way, from the source panel to the target panel. When it is
    /// <see langword="true" />, the button that moves items back to the source panel is hidden and the
    /// target panel shows no select-all checkbox.
    /// </summary>
    public bool IsOneWay
    {
        get => GetValue(IsOneWayProperty);
        set => SetValue(IsOneWayProperty, value);
    }
    
    /// <summary>
    /// Keys of the items checked in either panel: a key that is in <see cref="TargetKeys" /> refers to
    /// the item in the target panel, any other key to the item in the source panel. The control keeps
    /// the value in step with the panels: it updates the current list in place when the list is
    /// mutable, and otherwise sets a new list, which is <see langword="null" /> when nothing is
    /// checked. When the value implements <see cref="INotifyCollectionChanged" />, changes made to the
    /// collection are applied to the panels. The property binds two-way by default.
    /// </summary>
    public IList<EntityKey>? SelectedKeys
    {
        get => GetValue(SelectedKeysProperty);
        set => SetValue(SelectedKeysProperty, value);
    }
    
    /// <summary>
    /// Keys of the items shown in the target panel. The target panel lists these items in the order of
    /// <see cref="ItemsSource" /> and the source panel omits them; <see langword="null" /> or an empty
    /// list leaves the target panel empty. Moving items adds keys to or removes keys from the current
    /// list in place when the list is mutable, and otherwise sets a new list. When the value implements
    /// <see cref="INotifyCollectionChanged" />, changes made to the collection update both panels. The
    /// property binds two-way by default.
    /// </summary>
    public IList<EntityKey>? TargetKeys
    {
        get => GetValue(TargetKeysProperty);
        set => SetValue(TargetKeysProperty, value);
    }

    /// <summary>
    /// Shows a search box in each panel and limits the panel to the items that match the text typed
    /// into it. The default is <see langword="false" />, which hides the search boxes and lists all
    /// items.
    /// </summary>
    public bool IsFilterEnabled
    {
        get => GetValue(IsFilterEnabledProperty);
        set => SetValue(IsFilterEnabledProperty, value);
    }
    
    /// <summary>
    /// Matches the value supplied by <see cref="FilterValueSelector" /> against a panel's query.
    /// The default is a contains filter, including when filtering is enabled after initialization.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }
    
    /// <summary>
    /// Selects the value tested by <see cref="Filter" />. By default the list uses row content and the tree
    /// uses the node header.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }
    
    /// <summary>
    /// Placeholder text of the search box of both panels. It is used only while
    /// <see cref="IsFilterEnabled" /> is <see langword="true" />.
    /// </summary>
    public string? FilterPlaceholderText
    {
        get => GetValue(FilterPlaceholderTextProperty);
        set => SetValue(FilterPlaceholderTextProperty, value);
    }
    
    /// <summary>
    /// Text of the button that moves the items checked in the target panel back to the source panel.
    /// When it is <see langword="null" />, the button shows no text.
    /// </summary>
    public string? ToSourceButtonText
    {
        get => GetValue(ToSourceButtonTextProperty);
        set => SetValue(ToSourceButtonTextProperty, value);
    }
    
    /// <summary>
    /// Text of the button that moves the items checked in the source panel to the target panel. When
    /// it is <see langword="null" />, the button shows no text.
    /// </summary>
    public string? ToTargetButtonText
    {
        get => GetValue(ToTargetButtonTextProperty);
        set => SetValue(ToTargetButtonTextProperty, value);
    }
    
    /// <summary>
    /// Template that displays an item of <see cref="ItemsSource" /> in both panels. The theme's default
    /// template shows the <c>Content</c> of an <c>IListItemData</c> item as text; set a template for
    /// items of another type.
    /// </summary>
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }
    
    /// <summary>
    /// Lets both panels share the width of the control instead of taking a fixed width. When it is
    /// <see langword="true" />, each panel gets an equal share of the width left next to the operation
    /// buttons and the theme sets <see cref="ListWidth" /> to <c>NaN</c>. The default is
    /// <see langword="false" />, which lets the panels take the width from the theme.
    /// </summary>
    public bool IsStretchView
    {
        get => GetValue(IsStretchViewProperty);
        set => SetValue(IsStretchViewProperty, value);
    }
    
    #endregion

    #region 公共事件定义
    /// <summary>
    /// Raised once after the effective checked keys of either panel change. Both lists in the event
    /// describe the final selection, including checked items hidden by a filter or another page.
    /// </summary>
    public event EventHandler<TransferSelectionChangedEventArgs>? SelectionChanged;
    #endregion

    #region 内部属性定义
    
    internal static readonly StyledProperty<IEnumerable<IItemKey>?> SourceViewSourceProperty =
        AvaloniaProperty.Register<AbstractTransfer, IEnumerable<IItemKey>?>(nameof(SourceViewSource));
    
    internal static readonly StyledProperty<IEnumerable<IItemKey>?> TargetViewSourceProperty =
        AvaloniaProperty.Register<AbstractTransfer, IEnumerable<IItemKey>?>(nameof(TargetViewSource));
    
    internal static readonly DirectProperty<AbstractTransfer, string?> SourceFilterValueProperty =
        AvaloniaProperty.RegisterDirect<AbstractTransfer, string?>(nameof(SourceFilterValue),
            o => o.SourceFilterValue,
            (o, v) => o.SourceFilterValue = v);
    
    internal static readonly DirectProperty<AbstractTransfer, string?> TargetFilterValueProperty =
        AvaloniaProperty.RegisterDirect<AbstractTransfer, string?>(nameof(TargetFilterValue),
            o => o.TargetFilterValue,
            (o, v) => o.TargetFilterValue = v);
    
    internal static readonly StyledProperty<bool> IsPaginationEnabledProperty =
        AvaloniaProperty.Register<AbstractTransfer, bool>(nameof(IsPaginationEnabled));

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<AbstractTransfer>();
    
    internal IEnumerable<IItemKey>? SourceViewSource
    {
        get => GetValue(SourceViewSourceProperty);
        set => SetValue(SourceViewSourceProperty, value);
    }
    
    internal IEnumerable<IItemKey>? TargetViewSource
    {
        get => GetValue(TargetViewSourceProperty);
        set => SetValue(TargetViewSourceProperty, value);
    }
    
    private string? _sourceFilterValue;
    internal string? SourceFilterValue
    {
        get => _sourceFilterValue;
        set => SetAndRaise(SourceFilterValueProperty, ref _sourceFilterValue, value);
    }
    
    private string? _targetFilterValue;
    internal string? TargetFilterValue
    {
        get => _targetFilterValue;
        set => SetAndRaise(TargetFilterValueProperty, ref _targetFilterValue, value);
    }
    
    internal bool IsPaginationEnabled
    {
        get => GetValue(IsPaginationEnabledProperty);
        set => SetValue(IsPaginationEnabledProperty, value);
    }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }
    
    #endregion

    #region 内部事件定义

    /// <summary>
    /// Lets transfer initialization register its handler independently of dropdown initialization.
    /// </summary>
    internal static readonly RoutedEvent<TransferSelectActionEventArgs> SelectActionRequestEvent =
        RoutedEvent.Register<TransferSelectDropdown, TransferSelectActionEventArgs>(
            nameof(TransferSelectDropdown.SelectActionRequest),
            RoutingStrategies.Bubble);

    #endregion

    private TransferItemDecorator? _sourceViewDecorator;
    private TransferItemDecorator? _targetViewDecorator;
    private ITransferView? _sourceView;
    private ITransferView? _targetView;
    private Grid? _rootLayout;
    private IDisposable? _popupPinnedOpenBinding;
    private TransferSelectDropdown? _pinnedOpenDropdown;
    private int _pinnedOpenGeneration;
    private INotifyCollectionChanged? _selectedKeysCollectionChangedSource;
    private INotifyCollectionChanged? _targetKeysCollectionChangedSource;
    private bool _isVisualTreeAttached;
    
    static AbstractTransfer()
    {
        IconButton.ClickEvent.AddClassHandler<AbstractTransfer>((transfer, args) => transfer.HandleTransferRequest(args));
        SelectActionRequestEvent.AddClassHandler<AbstractTransfer>((transfer, args) => transfer.HandleSelectActionRequest(args));
    }
    
    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is not null)
        {
            ReleasePinnedOpenDropdown();
            ReleaseDecorator(_sourceViewDecorator);
            ReleaseDecorator(_targetViewDecorator);
            _sourceViewDecorator = null;
            _targetViewDecorator = null;
            _rootLayout = null;
            foreach (var part in this.GetVisualDescendants().OfType<Control>()
                         .Where(part => ReferenceEquals(part.TemplatedParent, this)).ToArray())
            {
                // The public icon can be reused by the next template. Unparent it from the retired button.
                if (part is Button button && button.Icon is { } icon && ReferenceEquals(icon.TemplatedParent, button))
                {
                    button.Icon = null;
                    icon.SetTemplatedParent(null);
                }
                part.ReleaseTemplatedParentTheme();
            }
        }
        base.OnTemplateChanged(change);
    }

    /// <summary>
    /// Connects this class to the template: it finds the source and target panel decorators and the
    /// root layout grid, detaches from the panels of the previously applied template, arranges the grid
    /// columns for <see cref="IsStretchView" />, and replaces unset transfer icons with built-in ones.
    /// Overrides must call the base method, otherwise the panels are not connected.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ReleasePinnedOpenDropdown();
        if (ToSourceTransferIcon == null)
        {
            SetCurrentValue(ToSourceTransferIconProperty, new LeftOutlined());
        }

        if (ToTargetTransferIcon == null)
        {
            SetCurrentValue(ToTargetTransferIconProperty, new RightOutlined());
        }

        ReleaseDecorator(_sourceViewDecorator);
        ReleaseDecorator(_targetViewDecorator);
        _sourceViewDecorator = e.NameScope.Find<TransferItemDecorator>("SourceDecoratorView");
        _targetViewDecorator = e.NameScope.Find<TransferItemDecorator>("TargetDecoratorView");
        _rootLayout = e.NameScope.Find<Grid>("RootLayout");
        ConfigureRootLayout();
        AttachDecorator(_sourceViewDecorator);
        AttachDecorator(_targetViewDecorator);

        if (_isVisualTreeAttached && IsPopupPinnedOpen)
        {
            QueuePinnedOpenDropdownRegistration();
        }
    }

    /// <summary>
    /// Starts observing collection changes of <see cref="SelectedKeys" /> and <see cref="TargetKeys" />,
    /// builds the items of both panels and applies the selected keys to them. Overrides must call the
    /// base method, otherwise the panels are not synchronized with the properties.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isVisualTreeAttached = true;
        ObserveSelectedKeys(SelectedKeys);
        ObserveTargetKeys(TargetKeys);
        ObserveItemsSource();
        RequestUpdate(UpdateKind.Panels);
        if (IsPopupPinnedOpen)
        {
            QueuePinnedOpenDropdownRegistration();
        }
    }

    /// <summary>
    /// Releases the pinned-open selection dropdown and stops observing collection changes of
    /// <see cref="SelectedKeys" /> and <see cref="TargetKeys" />. Overrides must call the base method;
    /// this implementation calls it last.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isVisualTreeAttached = false;
        ReleasePinnedOpenDropdown();
        ObserveSelectedKeys(null);
        ObserveTargetKeys(null);
        ReleaseItemsSource();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Keeps the panels in step with property changes: a change of the filter text,
    /// <see cref="ItemsSource" />, a filter setting or <see cref="TargetKeys" /> rebuilds the items of
    /// the affected panels, a change of <see cref="SelectedKeys" /> or <see cref="TargetKeys" />
    /// switches the observed collection, and a change of <see cref="IsStretchView" /> rearranges the
    /// layout columns. Overrides must call the base method first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
 
        if (change.Property == ItemsSourceProperty)
        {
            ObserveItemsSource();
            RequestUpdate(UpdateKind.Panels);
        }
        else if (change.Property == SourceFilterValueProperty || change.Property == TargetFilterValueProperty ||
                 change.Property == FilterValueSelectorProperty || change.Property == FilterProperty ||
                 change.Property == IsFilterEnabledProperty)
        {
            RequestUpdate(UpdateKind.Panels);
        }
        else if (change.Property == SelectedKeysProperty)
        {
            ObserveSelectedKeys(SelectedKeys);
            RequestUpdate(UpdateKind.Selection);
        }
        else if (change.Property == TargetKeysProperty)
        {
            ObserveTargetKeys(TargetKeys);
            RequestUpdate(UpdateKind.Panels);
        }
        else if (change.Property == IsStretchViewProperty)
        {
            ConfigureRootLayout();
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            if (change.GetNewValue<bool>() &&
                _isVisualTreeAttached &&
                _pinnedOpenDropdown is null)
            {
                QueuePinnedOpenDropdownRegistration();
            }
            else if (!change.GetNewValue<bool>())
            {
                UnpinPinnedOpenDropdown();
            }
        }
    }

    private void QueuePinnedOpenDropdownRegistration()
    {
        var generation = ++_pinnedOpenGeneration;
        Dispatcher.UIThread.Post(() =>
        {
            if (generation != _pinnedOpenGeneration ||
                !IsPopupPinnedOpen ||
                !_isVisualTreeAttached)
            {
                return;
            }

            var dropdowns = this.GetVisualDescendants()
                                .OfType<TransferSelectDropdown>()
                                .ToArray();
            var dropdown = dropdowns.FirstOrDefault(candidate => candidate.ViewType == TransferViewType.Source)
                           ?? dropdowns.FirstOrDefault();
            RegisterPinnedOpenDropdown(dropdown);
        }, DispatcherPriority.Loaded);
    }

    private void RegisterPinnedOpenDropdown(TransferSelectDropdown? dropdown)
    {
        if (dropdown is null || ReferenceEquals(dropdown, _pinnedOpenDropdown))
        {
            return;
        }

        ReleasePinnedOpenDropdown();
        _pinnedOpenDropdown      = dropdown;
        _popupPinnedOpenBinding = BindUtils.RelayBind(
            this,
            IsPopupPinnedOpenProperty,
            dropdown,
            TransferSelectDropdown.IsPopupPinnedOpenProperty);
    }

    private void ReleasePinnedOpenDropdown()
    {
        ++_pinnedOpenGeneration;
        _pinnedOpenDropdown?.CloseForLifecycle();
        ClearPinnedOpenDropdownRegistration();
    }

    private void UnpinPinnedOpenDropdown()
    {
        ++_pinnedOpenGeneration;
        ClearPinnedOpenDropdownRegistration();
    }

    private void ClearPinnedOpenDropdownRegistration()
    {
        _popupPinnedOpenBinding?.Dispose();
        _popupPinnedOpenBinding = null;
        _pinnedOpenDropdown?.SetCurrentValue(TransferSelectDropdown.IsPopupPinnedOpenProperty, false);
        _pinnedOpenDropdown = null;
    }

    /// <summary>
    /// Moves all eligible checked keys on the sending side, including keys hidden by a filter or page.
    /// The receiving side keeps its existing selection.
    /// </summary>
    /// <param name="transferDirection">
    /// The direction of the move.
    /// </param>
    protected virtual void TransferItems(TransferDirection transferDirection)
    {
        var keys = transferDirection == TransferDirection.ToTarget ? _sourceSelection : _targetSelection;
        MoveKeys(transferDirection, keys);
    }

    private void HandleTransferRequest(RoutedEventArgs args)
    {
        if (args.Source is Button button && button.Tag is TransferDirection transferDirection)
        {
            TransferItems(transferDirection);
        }
        args.Handled = true;
    }

    private void HandleSelectActionRequest(TransferSelectActionEventArgs args)
    {
        if (args.Action == TransferSelectAction.RemoveAll)
        {
            MoveKeys(TransferDirection.ToSource, _eligibleKeys.Where(_targetKeySet.Contains).ToArray());
        }
    }

    private void ConfigureRootLayout()
    {
        if (_rootLayout != null)
        {
            _rootLayout.ColumnDefinitions.Clear();
            if (IsStretchView)
            {
                _rootLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                _rootLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                _rootLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            }
            else
            {
                _rootLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                _rootLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                _rootLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            }
        }
    }

    private void ObserveSelectedKeys(IList<EntityKey>? keys)
    {
        TransferKeys.Observe(ref _selectedKeysCollectionChangedSource, _isVisualTreeAttached ? keys : null, HandleSelectedKeysCollectionChanged);
    }

    private void HandleSelectedKeysCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!ReferenceEquals(sender, _selectedKeysCollectionChangedSource))
        {
            return;
        }

        RequestUpdate(UpdateKind.Selection);
    }

    private void ObserveTargetKeys(IList<EntityKey>? keys)
    {
        TransferKeys.Observe(ref _targetKeysCollectionChangedSource, _isVisualTreeAttached ? keys : null, HandleTargetKeysCollectionChanged);
    }

    private void HandleTargetKeysCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!ReferenceEquals(sender, _targetKeysCollectionChangedSource))
        {
            return;
        }

        RequestUpdate(UpdateKind.Panels);
    }

}
