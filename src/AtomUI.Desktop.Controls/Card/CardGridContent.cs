using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

// A Token-owner transparent container: the grid content has no Own Tokens and no Token reads of its own, so its grid items
// (themselves transparent) keep the Card as owner and Controls[Card] reaches their reads and transitions.
/// <summary>
/// Grid content of a <see cref="Card" />: every item is shown in a <see cref="CardGridItem" /> on the grid
/// defined by <see cref="ColumnDefinitions" /> and <see cref="RowDefinitions" />, with separator lines
/// between the cells. Set it as the <see cref="ContentControl.Content" /> of a card to use the grid layout.
/// </summary>
[TokenOwnerTransparent]
public class CardGridContent : ItemsControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ColumnDefinitions" /> property.
    /// </summary>
    public static readonly StyledProperty<ColumnDefinitions> ColumnDefinitionsProperty =
        AvaloniaProperty.Register<CardGridContent, ColumnDefinitions>(nameof(ColumnDefinitions));
    
    /// <summary>
    /// Identifies the <see cref="RowDefinitions" /> property.
    /// </summary>
    public static readonly StyledProperty<RowDefinitions> RowDefinitionsProperty =
        AvaloniaProperty.Register<CardGridContent, RowDefinitions>(nameof(RowDefinitions));
    
    /// <summary>
    /// Identifies the <see cref="IsHoverable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHoverableProperty = 
        AvaloniaProperty.Register<CardGridContent, bool>(nameof (IsHoverable), true);

    /// <summary>
    /// Column definitions of the grid that lays out the items, for example <c>*, *, *, *</c>. The value is copied
    /// into the items panel of the template when the template is applied and whenever it changes. The initial
    /// value is an empty collection.
    /// </summary>
    public ColumnDefinitions ColumnDefinitions
    {
        get => GetValue(ColumnDefinitionsProperty);
        set => SetValue(ColumnDefinitionsProperty, value);
    }

    /// <summary>
    /// Row definitions of the grid that lays out the items, for example <c>Auto, Auto</c>. The value is copied
    /// into the items panel of the template when the template is applied and whenever it changes. The initial
    /// value is an empty collection.
    /// </summary>
    public RowDefinitions RowDefinitions
    {
        get => GetValue(RowDefinitionsProperty);
        set => SetValue(RowDefinitionsProperty, value);
    }
    
    /// <summary>
    /// Enables hover feedback for the grid by default. Turning it off hides every highlight without
    /// changing the <see cref="CardGridItem.IsHoverable" /> value of any cell.
    /// </summary>
    public bool IsHoverable
    {
        get => GetValue(IsHoverableProperty);
        set => SetValue(IsHoverableProperty, value);
    }

    /// <summary>
    /// Default padding preset of the cells. Inherits the hosting card's size as a default,
    /// or <c>Middle</c> outside a card. Individual items can set their own size.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    #endregion
    
    #region 内部属性定义
    
    internal static readonly StyledProperty<SizeType> SizeTypeProperty = 
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<CardGridContent>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CardGridContent>();

    internal static readonly DirectProperty<CardGridContent, Geometry?> SeparatorGeometryProperty =
        AvaloniaProperty.RegisterDirect<CardGridContent, Geometry?>(nameof(SeparatorGeometry), content => content.SeparatorGeometry);

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private Geometry? _separatorGeometry;

    internal Geometry? SeparatorGeometry
    {
        get => _separatorGeometry;
        set => SetAndRaise(SeparatorGeometryProperty, ref _separatorGeometry, value);
    }
    
    #endregion

    public CardGridContent()
    {
        SetCurrentValue(ColumnDefinitionsProperty, new ColumnDefinitions());
        SetCurrentValue(RowDefinitionsProperty, new RowDefinitions());
    }

    /// <summary>
    /// Creates a new <see cref="CardGridItem" /> as the container of an item.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new CardGridItem();
    }
    
    /// <summary>
    /// Returns whether an item needs a container: an item that already is a <see cref="CardGridItem" /> is used as
    /// it is, any other item gets one.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<CardGridItem>(item, out recycleKey);
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        var cell = (CardGridItem)container;
        var state = cell.PrepareGridState();
        // Preparation precedes logical parenting. A template ancestor binding cannot provide these
        // defaults to the preparation hook or restrict them to containers prepared by this owner.
        state.Add(cell.Bind(SizeTypeProperty, this.GetObservable(SizeTypeProperty), BindingPriority.Template));
        state.Add(cell.Bind(IsMotionEnabledProperty, this.GetObservable(IsMotionEnabledProperty), BindingPriority.Template));
        if (ReferenceEquals(cell, item) && ItemTemplate is not null)
        {
            state.Add(cell.Bind(ContentControl.ContentTemplateProperty, this.GetObservable(ItemTemplateProperty), BindingPriority.Template));
        }
        PrepareCardGridItem(cell, item, index, state);
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        ((CardGridItem)container).ReleaseGridState();
        base.ClearContainerForItemOverride(container);
    }

    /// <summary>
    /// Called from <see cref="PrepareContainerForItemOverride" /> once the content, template and relay bindings of
    /// a <see cref="CardGridItem" /> are set; override it to bind further per-item state. Add every subscription to
    /// <c>compositeDisposable</c>, which is disposed when the container is prepared again or cleared. The base
    /// member does nothing and need not be called.
    /// </summary>
    protected virtual void PrepareCardGridItem(CardGridItem cardGridItem, object? item, int index, CompositeDisposable compositeDisposable)
    {
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == ColumnDefinitionsProperty || change.Property == RowDefinitionsProperty) &&
            ItemsPanelRoot is CardGridPanel panel && ((Avalonia.LogicalTree.ILogical)panel).IsAttachedToLogicalTree)
        {
            if (change.Property == ColumnDefinitionsProperty)
            {
                panel.SetColumns(ColumnDefinitions);
            }
            else
            {
                panel.SetRows(RowDefinitions);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        SeparatorGeometry = null;
    }
}
