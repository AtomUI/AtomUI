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
/// A tab control with line tabs. The selected tab is marked by an ink bar, each item is hosted in a line-shaped
/// <see cref="TabItem" />, and the content area shows the content of the selected tab.
/// </summary>
public partial class TabControl : BaseTabControl, ITransitionInitializationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SelectedIndicatorRenderTransform" /> property.
    /// </summary>
    public static readonly StyledProperty<ITransform?> SelectedIndicatorRenderTransformProperty =
        AvaloniaProperty.Register<TabControl, ITransform?>(nameof(SelectedIndicatorRenderTransform));

    /// <summary>
    /// Transform applied to the selected-tab ink bar to align it with the active tab item.
    /// </summary>
    public ITransform? SelectedIndicatorRenderTransform
    {
        get => GetValue(SelectedIndicatorRenderTransformProperty);
        set => SetValue(SelectedIndicatorRenderTransformProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> SelectedIndicatorThicknessProperty =
        AvaloniaProperty.Register<TabControl, double>(nameof(SelectedIndicatorThickness));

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

    public TabControl()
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
    /// Creates the container for an item that is not a <see cref="TabItem" /> already: a new line-shaped tab that
    /// carries the semantic item class.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var tabItem = new TabItem
        {
            Shape = TabSharp.Line
        };
        tabItem.Classes.Add(TabControlSemanticParts.ItemClass);
        return tabItem;
    }

    /// <summary>
    /// Calls the base member and then gives a <see cref="TabItem" /> container the line shape and the semantic item
    /// class. This also covers the tabs that the app supplied as items.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is TabItem tabItem)
        {
            tabItem.Shape = TabSharp.Line;
            tabItem.Classes.Add(TabControlSemanticParts.ItemClass);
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
