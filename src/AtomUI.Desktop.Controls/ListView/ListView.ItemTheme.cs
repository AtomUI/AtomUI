using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

// The row theme reads the effective values of its host, including overrides from TransferListView.
public partial class ListView
{
    #region 内部属性定义

    internal static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<ListView, Thickness>(nameof(ContentPadding));

    internal static readonly StyledProperty<IBrush?> ItemColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemColor));

    internal static readonly StyledProperty<IBrush?> ItemHoverColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemHoverColor));

    internal static readonly StyledProperty<IBrush?> ItemSelectedColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemSelectedColor));

    internal static readonly StyledProperty<IBrush?> ItemSelectedIndicatorColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemSelectedIndicatorColor));

    internal static readonly StyledProperty<IBrush?> ItemDisabledColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemDisabledColor));

    internal static readonly StyledProperty<IBrush?> ItemBgColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemBgColor));

    internal static readonly StyledProperty<IBrush?> ItemHoverBgColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemHoverBgColor));

    internal static readonly StyledProperty<IBrush?> ItemSelectedBgColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(ItemSelectedBgColor));

    internal static readonly StyledProperty<Thickness> ItemPaddingProperty =
        AvaloniaProperty.Register<ListView, Thickness>(nameof(ItemPadding));

    internal static readonly StyledProperty<Thickness> ItemMarginProperty =
        AvaloniaProperty.Register<ListView, Thickness>(nameof(ItemMargin));

    internal static readonly StyledProperty<IBrush?> GroupHeaderColorProperty =
        AvaloniaProperty.Register<ListView, IBrush?>(nameof(GroupHeaderColor));

    internal static readonly StyledProperty<Thickness> GroupHeaderPaddingProperty =
        AvaloniaProperty.Register<ListView, Thickness>(nameof(GroupHeaderPadding));

    internal static readonly StyledProperty<Thickness> SelectedIndicatorMarginProperty =
        AvaloniaProperty.Register<ListView, Thickness>(nameof(SelectedIndicatorMargin));

    internal Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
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

    internal IBrush? ItemSelectedColor
    {
        get => GetValue(ItemSelectedColorProperty);
        set => SetValue(ItemSelectedColorProperty, value);
    }

    internal IBrush? ItemSelectedIndicatorColor
    {
        get => GetValue(ItemSelectedIndicatorColorProperty);
        set => SetValue(ItemSelectedIndicatorColorProperty, value);
    }

    internal IBrush? ItemDisabledColor
    {
        get => GetValue(ItemDisabledColorProperty);
        set => SetValue(ItemDisabledColorProperty, value);
    }

    internal IBrush? ItemBgColor
    {
        get => GetValue(ItemBgColorProperty);
        set => SetValue(ItemBgColorProperty, value);
    }

    internal IBrush? ItemHoverBgColor
    {
        get => GetValue(ItemHoverBgColorProperty);
        set => SetValue(ItemHoverBgColorProperty, value);
    }

    internal IBrush? ItemSelectedBgColor
    {
        get => GetValue(ItemSelectedBgColorProperty);
        set => SetValue(ItemSelectedBgColorProperty, value);
    }

    internal Thickness ItemPadding
    {
        get => GetValue(ItemPaddingProperty);
        set => SetValue(ItemPaddingProperty, value);
    }

    internal Thickness ItemMargin
    {
        get => GetValue(ItemMarginProperty);
        set => SetValue(ItemMarginProperty, value);
    }

    internal IBrush? GroupHeaderColor
    {
        get => GetValue(GroupHeaderColorProperty);
        set => SetValue(GroupHeaderColorProperty, value);
    }

    internal Thickness GroupHeaderPadding
    {
        get => GetValue(GroupHeaderPaddingProperty);
        set => SetValue(GroupHeaderPaddingProperty, value);
    }

    internal Thickness SelectedIndicatorMargin
    {
        get => GetValue(SelectedIndicatorMarginProperty);
        set => SetValue(SelectedIndicatorMarginProperty, value);
    }

    #endregion

    private static bool IsRowThemeProperty(AvaloniaProperty property) =>
        property == SizeTypeProperty || property == IsMotionEnabledProperty ||
        property == IsShowSelectedIndicatorProperty || property == SelectedIndicatorProperty ||
        property == ItemPaddingProperty || property == ItemMarginProperty ||
        property == ItemColorProperty || property == ItemBgColorProperty ||
        property == ItemSelectedColorProperty || property == ItemSelectedBgProperty ||
        property == ItemHoverColorProperty || property == ItemHoverBgProperty ||
        property == ItemDisabledColorProperty || property == SelectedIndicatorMarginProperty ||
        property == ItemSelectedIndicatorColorProperty;

    // The list owns the token and application bindings. Recreating parent bindings in the row
    // theme on recycling or selection measurably increases scrolling and selection latency.
    // Project only their effective inputs. The ControlTheme owns state selectors and transitions.
    private void ApplyRowTheme(ListViewItem row)
    {
        row.SizeType                   = SizeType;
        row.IsMotionEnabled            = IsMotionEnabled;
        row.ItemPadding                = ItemPadding;
        row.ItemMargin                 = ItemMargin;
        row.ItemColor                  = ItemColor;
        row.ItemBgColor                = ItemBgColor;
        row.ItemHoverColor             = ItemHoverColor;
        row.ItemHoverBg                = ItemHoverBg;
        row.ItemSelectedColor          = ItemSelectedColor;
        row.ItemSelectedBg             = ItemSelectedBg;
        row.ItemDisabledColor          = ItemDisabledColor;
        row.ItemSelectedIndicatorColor = ItemSelectedIndicatorColor;
        row.SelectedIndicatorMargin    = SelectedIndicatorMargin;
        row.IsShowSelectedIndicator    = IsShowSelectedIndicator;
        row.SelectedIndicator          = IsShowSelectedIndicator ? SelectedIndicator : null;
    }
}
