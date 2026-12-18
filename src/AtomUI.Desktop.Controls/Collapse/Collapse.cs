using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects which part of a panel header toggles the panel: the whole header or only the expand icon.
/// </summary>
public enum CollapseTriggerType
{
    /// <summary>
    /// The header toggles the panel and takes keyboard focus. Interactive children handle their own input.
    /// </summary>
    Header,
    /// <summary>
    /// Only the expand icon toggles the panel: a click on the rest of the header does nothing, and keyboard focus
    /// lands on the expand icon.
    /// </summary>
    Icon
}

/// <summary>
/// Selects on which side of the title the expand icon of a panel is placed.
/// </summary>
public enum CollapseExpandIconPosition
{
    /// <summary>
    /// Before the title, at the start of the header.
    /// </summary>
    Start,
    /// <summary>
    /// After the title and the add-on content, at the end of the header.
    /// </summary>
    End
}

/// <summary>
/// A group of panels that expand independently or as an accordion. Each entry is a
/// <see cref="CollapseItem" /> or data displayed by a generated panel.
/// </summary>
[TemplatePart("PART_Frame", typeof(PixelAlignedBorder))]
[TemplatePart("PART_ItemsPresenter", typeof(ItemsPresenter))]
public partial class Collapse : AbstractCollapse, IMotionAwareControl, ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Collapse>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<FrameStyleVariant> StyleVariantProperty =
        AvaloniaProperty.Register<Collapse, FrameStyleVariant>(nameof(StyleVariant));

    /// <summary>
    /// Identifies the <see cref="TriggerType" /> property.
    /// </summary>
    public static readonly StyledProperty<CollapseTriggerType> TriggerTypeProperty =
        AvaloniaProperty.Register<Collapse, CollapseTriggerType>(nameof(TriggerType));

    /// <summary>
    /// Identifies the <see cref="ExpandIconPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<CollapseExpandIconPosition> ExpandIconPositionProperty =
        AvaloniaProperty.Register<Collapse, CollapseExpandIconPosition>(nameof(ExpandIconPosition));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Collapse>();

    /// <summary>
    /// Identifies the <see cref="ItemHeaderPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> ItemHeaderPaddingProperty =
        AvaloniaProperty.Register<Collapse, Thickness?>(nameof(ItemHeaderPadding));

    /// <summary>
    /// Identifies the <see cref="ItemContentPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> ItemContentPaddingProperty =
        AvaloniaProperty.Register<Collapse, Thickness?>(nameof(ItemContentPadding));

    /// <summary>
    /// Size preset for all panels. Custom leaves typography and spacing open to application styles.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Panel appearance. The default is <see cref="FrameStyleVariant.Outlined" />.
    /// </summary>
    public FrameStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// The header area that accepts user input. The default is the whole header.
    /// </summary>
    public CollapseTriggerType TriggerType
    {
        get => GetValue(TriggerTypeProperty);
        set => SetValue(TriggerTypeProperty, value);
    }

    /// <summary>
    /// Position of the arrow in reading order. The default is the start of the header.
    /// </summary>
    public CollapseExpandIconPosition ExpandIconPosition
    {
        get => GetValue(ExpandIconPositionProperty);
        set => SetValue(ExpandIconPositionProperty, value);
    }

    /// <summary>
    /// Whether changes to the expanded state animate. Clearing the value restores the theme setting.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Header padding for panels without a local override. A null value uses the size preset.
    /// </summary>
    public Thickness? ItemHeaderPadding
    {
        get => GetValue(ItemHeaderPaddingProperty);
        set => SetValue(ItemHeaderPaddingProperty, value);
    }

    /// <summary>
    /// Body padding for panels without a local override. A null value uses the size preset.
    /// </summary>
    public Thickness? ItemContentPadding
    {
        get => GetValue(ItemContentPaddingProperty);
        set => SetValue(ItemContentPaddingProperty, value);
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() =>
    {
        var panel = new StackPanel { Orientation = Orientation.Vertical };
        panel.Classes.Add("semantic-scope-panel");
        return panel;
    });

    static Collapse()
    {
        ItemsPanelProperty.OverrideDefaultValue<Collapse>(DefaultPanel);
    }

    /// <inheritdoc />
    protected override CollapseItem CreateCollapseItem() => new CollapseItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<CollapseItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        var panel = (CollapseItem)container;
        panel.Classes.Set("semantic-scope-item", true);
        panel.ApplyItemTemplate(ItemTemplate);
        panel.ApplyOwnerSettings(this);
        ApplyEdges(panel, index);
        OnCollapseItemPrepared(panel, item, index);
    }

    /// <summary>
    /// Runs once after the panel has its item, owner settings, template and edge configuration.
    /// An override can customize the panel without calling the base implementation.
    /// </summary>
    /// <param name="container">
    /// The generated or explicitly supplied panel.
    /// </param>
    /// <param name="item">
    /// The corresponding item in the collection.
    /// </param>
    /// <param name="index">
    /// The zero-based index of the item at preparation time.
    /// </param>
    protected virtual void OnCollapseItemPrepared(CollapseItem container, object? item, int index)
    {
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        ApplyEdges((CollapseItem)container, newIndex);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemCountProperty)
        {
            // Insertion and removal shift the following containers. Only an unchanged tail can gain
            // or lose a separator without also receiving an index change or a prepare callback.
            var tail = Math.Min(change.GetOldValue<int>(), ItemCount) - 1;
            if (tail >= 0 && ContainerFromIndex(tail) is CollapseItem panel)
            {
                ApplyEdges(panel, tail);
            }
        }
        else if (change.Property == StyleVariantProperty || change.Property == BorderThicknessProperty ||
                 change.Property == CornerRadiusProperty)
        {
            for (var index = 0; index < ItemCount; ++index)
            {
                if (ContainerFromIndex(index) is CollapseItem panel)
                {
                    ApplyEdges(panel, index);
                }
            }
        }
        else if (change.Property == SizeTypeProperty || change.Property == TriggerTypeProperty ||
                 change.Property == ExpandIconPositionProperty || change.Property == IsMotionEnabledProperty ||
                 change.Property == ItemHeaderPaddingProperty || change.Property == ItemContentPaddingProperty)
        {
            foreach (var container in GetRealizedContainers())
            {
                ((CollapseItem)container).ApplyOwnerSettings(this);
            }
        }
    }

    private void ApplyEdges(CollapseItem panel, int index)
    {
        var line = BorderThickness.Bottom;
        var first = index == 0;
        var last = index == ItemCount - 1;
        var radius = CornerRadius;

        panel.StyleVariant = StyleVariant;
        panel.ItemBorderThickness = !last && StyleVariant != FrameStyleVariant.Ghost
            ? new Thickness(0, 0, 0, line)
            : default;
        panel.ContentBorderThickness = StyleVariant == FrameStyleVariant.Outlined
            ? new Thickness(0, line, 0, 0)
            : default;
        panel.HeaderCornerRadius = new CornerRadius(
            first ? radius.TopLeft : 0,
            first ? radius.TopRight : 0,
            last ? radius.BottomRight : 0,
            last ? radius.BottomLeft : 0);
        panel.ContentCornerRadius = last
            ? new CornerRadius(0, 0, radius.BottomRight, radius.BottomLeft)
            : default;
    }
}
