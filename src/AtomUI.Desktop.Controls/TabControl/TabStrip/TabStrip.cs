using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A tab strip whose tabs are line items, with an indicator bar that marks the selected tab.
/// The bar is positioned in code from the bounds of the selected tab's container, so it follows
/// arrangement, scrolling and the offset of a tab reorder preview.
/// </summary>
public partial class TabStrip : BaseTabStrip, ITransitionInitializationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SelectedIndicatorRenderTransform" /> property.
    /// </summary>
    public static readonly StyledProperty<ITransform?> SelectedIndicatorRenderTransformProperty =
        AvaloniaProperty.Register<TabStrip, ITransform?>(nameof(SelectedIndicatorRenderTransform));

    /// <summary>
    /// Transform applied to the selected-tab indicator bar to align it with the active tab item.
    /// </summary>
    public ITransform? SelectedIndicatorRenderTransform
    {
        get => GetValue(SelectedIndicatorRenderTransformProperty);
        set => SetValue(SelectedIndicatorRenderTransformProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> SelectedIndicatorThicknessProperty =
        AvaloniaProperty.Register<TabStrip, double>(nameof(SelectedIndicatorThickness));

    internal double SelectedIndicatorThickness
    {
        get => GetValue(SelectedIndicatorThicknessProperty);
        set => SetValue(SelectedIndicatorThicknessProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void NotifyTabReorderPreviewChanged()
    {
        SetupSelectedIndicator();
    }

    #endregion

    private readonly TabLineIndicator _line;

    public TabStrip()
    {
        _line = new TabLineIndicator(this, SelectedIndicatorRenderTransformProperty);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        SetupSelectedIndicator();
        return size;
    }

    /// <summary>
    /// Creates a line-shaped <see cref="TabStripItem" /> and adds <c>TabStripSemanticParts.ItemClass</c> to its
    /// classes. The item, its index and the recycle key do not affect the container.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var tabStripItem = new TabStripItem
        {
            Shape = TabSharp.Line
        };
        tabStripItem.Classes.Add(TabStripSemanticParts.ItemClass);
        return tabStripItem;
    }

    /// <summary>
    /// Calls the base implementation, then keeps a <see cref="TabStripItem" /> container line-shaped and adds
    /// <c>TabStripSemanticParts.ItemClass</c> to its classes.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is TabStripItem tabStripItem)
        {
            tabStripItem.Shape = TabSharp.Line;
            tabStripItem.Classes.Add(TabStripSemanticParts.ItemClass);
        }
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _line?.Detach();
        base.OnTemplateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _line.Apply(e.NameScope);
        ConfigureCustomIndicator();
        SetupSelectedIndicator();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConfigureCustomIndicator();
        SetupSelectedIndicator();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _line.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_line is null)
        {
            return;
        }
        if (change.Property == IsIndicatorLengthAnimatedProperty || change.Property == IsSelectedItemCenteredProperty ||
            change.Property == IndicatorMotionModeProperty || change.Property == TabStripPlacementProperty)
        {
            ConfigureCustomIndicator();
            InvalidateArrange();
        }
        if (change.Property == SelectedIndexProperty || change.Property == IndicatorModeProperty ||
            change.Property == IndicatorFixedLengthProperty || change.Property == SelectedIndicatorThicknessProperty)
        {
            SetupSelectedIndicator();
        }
    }

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        SetupSelectedIndicator();
    }

    #region 实现 ITransitionInitializationOwner 接口

    TransitionInitializationSession ITransitionInitializationOwner.TransitionInitialization => _line.Initialization;

    #endregion

    private bool UsesComposedIndicator => IsIndicatorLengthAnimated || IndicatorMotionMode == IndicatorMotionMode.Stretch;

    private void ConfigureCustomIndicator()
    {
        if (UsesComposedIndicator || IsSelectedItemCentered)
        {
            SetCustomIndicatorParts(UsesComposedIndicator ? _line.Indicator : null,
                IsSelectedItemCentered ? _line.Scroll : null, _line.Items);
        }
        else
        {
            ResetCustomIndicatorParts();
        }
    }

    private void SetupSelectedIndicator()
    {
        if (UsesComposedIndicator)
        {
            _line.SetComposedThickness(SelectedIndicatorThickness);
        }
        else
        {
            _line.Arrange(SelectedIndicatorThickness, ActiveInteraction);
        }
    }
}
