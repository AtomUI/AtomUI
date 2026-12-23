using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal partial class SelectTag : Tag
{
    #region 公共属性定义

    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<SelectTag>();

    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> CustomTagHeightProperty =
        AvaloniaProperty.Register<SelectTag, double>(nameof(CustomTagHeight), double.NaN);

    internal double CustomTagHeight
    {
        get => GetValue(CustomTagHeightProperty);
        set => SetValue(CustomTagHeightProperty, value);
    }
    #endregion

    public object? Item { get; set; }

    #region 内部协作 API

    internal static bool IsCloseButtonSource(Control sourceControl)
    {
        var closeButton = sourceControl.FindAncestorOfType<IconButton>(includeSelf: true);
        return closeButton?.FindAncestorOfType<SelectTag>() != null;
    }
    #endregion

    static SelectTag()
    {
        AffectsMeasure<SelectTag>(CustomTagHeightProperty, TagHeightProperty);
    }

    // SelectTagTheme draws the chip text with the owner's ColorText, not the standalone tag's text tokens.
    private protected override object DefaultLabelTokenKey(AtomUI.Controls.TagVariant variant) =>
        AtomUI.Theme.Resources.OwnerTokenBinding.GetResourceKey(AtomUI.Theme.ThemeScope.GetTokenOwner(this),
            AtomUI.Theme.Resources.SharedTokenKey.ColorText);

    protected override Size MeasureOverride(Size availableSize)
    {
        // The frame rounds its border and padding separately. Its remaining slot can be
        // smaller than the nominal tag height, which a fixed Height would force past the clip.
        var height = double.IsFinite(CustomTagHeight) ? CustomTagHeight : GetTagHeight(this);
        if (!double.IsFinite(height) || height < 0)
        {
            return base.MeasureOverride(availableSize);
        }

        height = Math.Min(height, availableSize.Height);
        return base.MeasureOverride(availableSize.WithHeight(height)).WithHeight(height);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (CloseButton != null)
        {
            CloseButton.IsPassthroughMouseEvent = true;
        }
    }
}

internal class SelectRemainInfoTag : SelectTag
{
    protected override Type StyleKeyOverride { get; } = typeof(SelectTag);

    internal string? Placeholder { get; set; }

    public void SetRemainText(int remainCount)
    {
        Text = Placeholder ?? $"+ {remainCount} ...";
    }
}
