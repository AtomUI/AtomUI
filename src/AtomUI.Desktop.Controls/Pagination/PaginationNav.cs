using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal class PaginationNav : ItemsControl, ICustomizableSizeTypeAware
{
    #region 公共属性定义
    
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<PaginationNav>();

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<PaginationNav>();

    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<PaginationNav, double>(nameof(ItemSpacing));
    
    // The pager's item inputs, template-bound from the pager and forwarded to each item.
    internal static readonly StyledProperty<double> ItemSizeProperty =
        AbstractPagination.ItemSizeProperty.AddOwner<PaginationNav>();

    internal static readonly StyledProperty<IBrush?> ItemActiveColorDisabledProperty =
        AbstractPagination.ItemActiveColorDisabledProperty.AddOwner<PaginationNav>();

    internal static readonly StyledProperty<Thickness> ItemPaddingInlineProperty =
        AbstractPagination.ItemPaddingInlineProperty.AddOwner<PaginationNav>();

    internal static readonly StyledProperty<IBrush?> ItemColorProperty =
        AbstractPagination.ItemColorProperty.AddOwner<PaginationNav>();

    internal static readonly StyledProperty<IBrush?> ItemHoverColorProperty =
        AbstractPagination.ItemHoverColorProperty.AddOwner<PaginationNav>();

    internal static readonly StyledProperty<IBrush?> ItemHoverBgProperty =
        AbstractPagination.ItemHoverBgProperty.AddOwner<PaginationNav>();

    internal static readonly StyledProperty<CornerRadius> ItemBorderRadiusProperty =
        AbstractPagination.ItemBorderRadiusProperty.AddOwner<PaginationNav>();

    internal double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    internal double ItemSize
    {
        get => GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    internal IBrush? ItemActiveColorDisabled
    {
        get => GetValue(ItemActiveColorDisabledProperty);
        set => SetValue(ItemActiveColorDisabledProperty, value);
    }

    internal Thickness ItemPaddingInline
    {
        get => GetValue(ItemPaddingInlineProperty);
        set => SetValue(ItemPaddingInlineProperty, value);
    }

    internal IBrush? ItemColor
    {
        get => GetValue(ItemColorProperty);
        set => SetValue(ItemColorProperty, value);
    }

    internal IBrush? ItemHoverColor
    {
        get => GetValue(ItemHoverColorProperty);
        set => SetValue(ItemHoverColorProperty, value);
    }

    internal IBrush? ItemHoverBg
    {
        get => GetValue(ItemHoverBgProperty);
        set => SetValue(ItemHoverBgProperty, value);
    }

    internal CornerRadius ItemBorderRadius
    {
        get => GetValue(ItemBorderRadiusProperty);
        set => SetValue(ItemBorderRadiusProperty, value);
    }

    #endregion
    
    #region 内部协作 API

    internal PaginationNavItem GetItem(int index) => (PaginationNavItem)Items[index]!;

    #endregion

    private static readonly AvaloniaProperty[] ItemProperties =
    [
        SizeTypeProperty, IsMotionEnabledProperty, ItemSizeProperty, ItemActiveColorDisabledProperty,
        ItemPaddingInlineProperty, ItemColorProperty, ItemHoverColorProperty, ItemHoverBgProperty, ItemBorderRadiusProperty
    ];

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (ItemCount != 0)
        {
            return;
        }

        // The strip owns a fixed set of logical children. Wait for a visible strip to need its template.
        for (var index = 0; index < PaginationNavigationModel.MaxItems + 2; index++)
        {
            var item = new PaginationNavItem();
            foreach (var property in ItemProperties)
            {
                item.SetValue(property, GetValue(property));
            }
            Items.Add(item);
        }
        this.FindAncestorOfType<Pagination>()?.InitializeNavigation(this);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        // Generated items are outside the control template. Forward each effective input only when it changes.
        if (Array.IndexOf(ItemProperties, change.Property) >= 0)
        {
            for (var index = 0; index < ItemCount; index++)
            {
                GetItem(index).SetValue(change.Property, change.NewValue);
            }
        }
    }
}
