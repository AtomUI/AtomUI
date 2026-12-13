using System.Globalization;
using AtomUI.Animations;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The header of a <see cref="SideNavItem" />: the icon, the title content and the arrow of an item that has child
/// items, indented by the nesting depth of the item. The item template forwards the item state to it; the header
/// only mirrors that state for its theme. While the navigation is collapsed it shows only the icon, or the first
/// character of the title when there is no icon.
/// </summary>
[PseudoClasses(SideNavPseudoClass.Icon)]
internal sealed class SideNavItemHeader : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<object?> HeaderProperty =
        HeaderedContentControl.HeaderProperty.AddOwner<SideNavItemHeader>();

    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        HeaderedItemsControl.HeaderTemplateProperty.AddOwner<SideNavItemHeader>();

    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<SideNavItemHeader, PathIcon?>(nameof(Icon));

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SideNavItemHeader>();

    public static readonly StyledProperty<int> LevelProperty =
        AvaloniaProperty.Register<SideNavItemHeader, int>(nameof(Level));

    public static readonly StyledProperty<double> IndentUnitProperty =
        AvaloniaProperty.Register<SideNavItemHeader, double>(nameof(IndentUnit));

    public static readonly StyledProperty<ITransform?> IndicatorRenderTransformProperty =
        AvaloniaProperty.Register<SideNavItemHeader, ITransform?>(nameof(IndicatorRenderTransform));

    public static readonly StyledProperty<bool> HasChildrenProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(HasChildren));

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsExpanded));

    public static readonly StyledProperty<bool> IsDangerProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsDanger));

    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsDarkStyle));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsSelected));

    public static readonly StyledProperty<bool> IsInSelectedPathProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsInSelectedPath));

    public static readonly StyledProperty<bool> IsKeyboardActiveProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsKeyboardActive));

    public static readonly StyledProperty<bool> IsPointerHoldProperty =
        AvaloniaProperty.Register<SideNavItemHeader, bool>(nameof(IsPointerHold));

    public static readonly StyledProperty<bool> IsNavCollapsedProperty =
        SideNavItem.IsNavCollapsedProperty.AddOwner<SideNavItemHeader>();

    public static readonly StyledProperty<object?> NodeHeaderProperty =
        SideNavItem.NodeHeaderProperty.AddOwner<SideNavItemHeader>();

    public static readonly DirectProperty<SideNavItemHeader, Thickness> ContentIndentProperty =
        AvaloniaProperty.RegisterDirect<SideNavItemHeader, Thickness>(nameof(ContentIndent), o => o.ContentIndent);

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

    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// The nesting depth of the item; the content is indented by <see cref="Level" /> times <see cref="IndentUnit" />.
    /// </summary>
    public int Level
    {
        get => GetValue(LevelProperty);
        set => SetValue(LevelProperty, value);
    }

    /// <summary>
    /// The width of one nesting level. The theme sets it from the <c>InlineItemIndentUnit</c> token.
    /// </summary>
    public double IndentUnit
    {
        get => GetValue(IndentUnitProperty);
        set => SetValue(IndentUnitProperty, value);
    }

    /// <summary>
    /// The render transform of the frame around the arrow. The theme rotates the arrow down for a collapsed item and
    /// up for an expanded one.
    /// </summary>
    public ITransform? IndicatorRenderTransform
    {
        get => GetValue(IndicatorRenderTransformProperty);
        set => SetValue(IndicatorRenderTransformProperty, value);
    }

    public bool HasChildren
    {
        get => GetValue(HasChildrenProperty);
        set => SetValue(HasChildrenProperty, value);
    }

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public bool IsDanger
    {
        get => GetValue(IsDangerProperty);
        set => SetValue(IsDangerProperty, value);
    }

    public bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>
    /// Whether the item is an ancestor of the selected item without being selected itself.
    /// </summary>
    public bool IsInSelectedPath
    {
        get => GetValue(IsInSelectedPathProperty);
        set => SetValue(IsInSelectedPathProperty, value);
    }

    public bool IsKeyboardActive
    {
        get => GetValue(IsKeyboardActiveProperty);
        set => SetValue(IsKeyboardActiveProperty, value);
    }

    public bool IsPointerHold
    {
        get => GetValue(IsPointerHoldProperty);
        set => SetValue(IsPointerHoldProperty, value);
    }

    public bool IsNavCollapsed
    {
        get => GetValue(IsNavCollapsedProperty);
        set => SetValue(IsNavCollapsedProperty, value);
    }

    /// <summary>
    /// The <c>Header</c> of the node of a top-level item, which the collapsed header abbreviates when the item has no
    /// icon. The item relays it from the node, so a later change of the header is followed.
    /// </summary>
    public object? NodeHeader
    {
        get => GetValue(NodeHeaderProperty);
        set => SetValue(NodeHeaderProperty, value);
    }

    private Thickness _contentIndent;

    /// <summary>
    /// The left indent of the header content, computed from <see cref="Level" /> and <see cref="IndentUnit" />.
    /// </summary>
    public Thickness ContentIndent
    {
        get => _contentIndent;
        private set => SetAndRaise(ContentIndentProperty, ref _contentIndent, value);
    }

    #endregion

    #region 内部协作 API

    /// <summary>
    /// Plays <paramref name="motion" /> on the title and the arrow, as the navigation does when it widens back from
    /// its rail.
    /// </summary>
    internal void PlayTitleMotion(AbstractMotion motion)
    {
        if (_titlePart is not null)
        {
            _ = PlayTitleMotionAsync(motion, _titlePart);
        }

        if (_indicatorPart is not null)
        {
            _ = PlayTitleMotionAsync(motion, _indicatorPart);
        }
    }

    #endregion

    /// <summary>
    /// Converts the header of a node to the first text element of its text, so that a character outside the Basic
    /// Multilingual Plane or a combined character is not split. The collapsed header shows it in place of a missing
    /// icon.
    /// </summary>
    public static readonly IValueConverter CollapsedTitleConverter = new FuncValueConverter<object?, string?>(value =>
    {
        var text = value?.ToString()?.Trim();
        return string.IsNullOrEmpty(text) ? null : text[..StringInfo.GetNextTextElementLength(text)];
    });

    private Control? _titlePart;

    private Control? _indicatorPart;

    /// <summary>
    /// Calls the base method, then takes the title and the arrow, on which the title motion of the navigation plays.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _titlePart     = e.NameScope.Find<Control>("ItemTextPresenter");
        _indicatorPart = e.NameScope.Find<Control>("MenuIndicatorIconFrame");
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IconProperty)
        {
            PseudoClasses.Set(SideNavPseudoClass.Icon, Icon is not null);
        }
        else if (change.Property == LevelProperty || change.Property == IndentUnitProperty)
        {
            ContentIndent = new Thickness(Level * IndentUnit, 0, 0, 0);
        }
    }

    private async Task PlayTitleMotionAsync(AbstractMotion motion, Control part)
    {
        try
        {
            await motion.PlayAsync(part);
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?
                .Log(this, "SideNav title motion failed: {Exception}", exception);
        }
    }
}
