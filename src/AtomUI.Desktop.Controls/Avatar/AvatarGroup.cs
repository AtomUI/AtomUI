using System.Collections.Specialized;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using ControlList = Avalonia.Controls.Controls;

/// <summary>
/// Lays out the avatars in <see cref="Children" /> in one row, each one overlapping the previous one.
/// When <see cref="MaxVisibleCount" /> hides avatars, a "+N" avatar at the end opens them in a flyout.
/// The size, shape and motion settings of the group are passed down to every avatar in it.
/// </summary>
// Both the visible row and the popup retain the same logical group owner.
[SemanticPart("item", SelectorClass = "semantic-avatar-group-item", SelectorRoute = ">> .semantic-avatar-group-item",
    ContractType = typeof(Avatar), Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true, RuntimeCreated = true, Since = "6.4.0")]
// AvatarGroupOverflowStyle targets the count avatar inside the runtime flyout host.
[SemanticPart("overflow", SelectorClass = "semantic-overflow", SelectorRoute = ">> .semantic-overflow",
    ContractType = typeof(Avatar), Cardinality = SemanticPartCardinality.Optional, RuntimeCreated = true, Since = "6.3.5")]
// AvatarGroupPopupRootStyle follows the flyout presenter through its logical anchor across the popup root.
[SemanticPart("popup.root", SelectorClass = "semantic-popup-root", SelectorRoute = ">> .semantic-popup-root",
    ContractType = typeof(FlyoutPresenter), Cardinality = SemanticPartCardinality.Optional,
    CrossVisualRoot = true, RuntimeCreated = true, Since = "6.3.5")]
// AvatarGroupPopupListStyle styles the row of hidden avatars when the overflow popup is open. The row is the content
// of the flyout presenter, so the route takes one ">" step from popup.root.
[SemanticPart("popup.list", SelectorClass = "semantic-popup-list", SelectorRoute = ">> .semantic-popup-root > .semantic-popup-list",
    ContractType = typeof(StackPanel), Cardinality = SemanticPartCardinality.Optional,
    CrossVisualRoot = true, RuntimeCreated = true, Since = "6.3.5")]
public partial class AvatarGroup : TemplatedControl, IMotionAwareControl, ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OverflowBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> OverflowBackgroundProperty =
        AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(OverflowBackground));

    /// <summary>
    /// Identifies the <see cref="OverflowForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> OverflowForegroundProperty =
        AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(OverflowForeground));

    /// <summary>
    /// Identifies the <see cref="OverflowTrigger" /> property.
    /// </summary>
    public static readonly StyledProperty<FlyoutTriggerType> OverflowTriggerProperty =
        AvaloniaProperty.Register<AvatarGroup, FlyoutTriggerType>(nameof(OverflowTrigger), FlyoutTriggerType.Hover);

    /// <summary>
    /// Identifies the <see cref="MaxVisibleCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int?> MaxVisibleCountProperty =
        AvaloniaProperty.Register<AvatarGroup, int?>(nameof(MaxVisibleCount));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        Avatar.SizeTypeProperty.AddOwner<AvatarGroup>();

    /// <summary>
    /// Identifies the <see cref="Size" /> property.
    /// </summary>
    public static readonly StyledProperty<double> SizeProperty =
        Avatar.SizeProperty.AddOwner<AvatarGroup>();

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public static readonly StyledProperty<AvatarShape> ShapeProperty =
        Avatar.ShapeProperty.AddOwner<AvatarGroup>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AvatarGroup>();

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        FlyoutHost.IsPopupPinnedOpenProperty.AddOwner<AvatarGroup>();

    /// <summary>
    /// Background of the "+N" avatar that stands in for the avatars hidden by <see cref="MaxVisibleCount" />.
    /// The default theme sets it from a design token, which applies again when the value is cleared.
    /// <see langword="null" /> leaves the "+N" avatar without a background.
    /// </summary>
    public IBrush? OverflowBackground
    {
        get => GetValue(OverflowBackgroundProperty);
        set => SetValue(OverflowBackgroundProperty, value);
    }

    /// <summary>
    /// Foreground of the "+N" avatar that stands in for the avatars hidden by <see cref="MaxVisibleCount" />.
    /// By default or when cleared, the avatar chooses a readable foreground for its fill.
    /// </summary>
    public IBrush? OverflowForeground
    {
        get => GetValue(OverflowForegroundProperty);
        set => SetValue(OverflowForegroundProperty, value);
    }

    /// <summary>
    /// Interaction that opens the flyout of folded avatars; <see cref="FlyoutTriggerType.Hover" /> by default.
    /// With <see cref="FlyoutTriggerType.Click" /> the "+N" avatar shows a hand cursor, otherwise an arrow.
    /// </summary>
    public FlyoutTriggerType OverflowTrigger
    {
        get => GetValue(OverflowTriggerProperty);
        set => SetValue(OverflowTriggerProperty, value);
    }

    /// <summary>
    /// Maximum number of avatars shown in the row.
    /// When the group holds more, the rest move into a flyout and a "+N" avatar closes the row.
    /// A value of 0 or less hides every avatar. <see langword="null" />, the default, shows all avatars.
    /// </summary>
    public int? MaxVisibleCount
    {
        get => GetValue(MaxVisibleCountProperty);
        set => SetValue(MaxVisibleCountProperty, value);
    }

    /// <summary>
    /// Default preset for the row, the count and the popup. A local value on a child takes precedence.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Width and height, in DIPs, of every avatar in the group, including the "+N" avatar.
    /// A finite nonnegative value overrides the preset without changing the bound size type.
    /// <see cref="double.NaN" />, the default, leaves the size to <see cref="SizeType" />.
    /// </summary>
    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Shape of every avatar in the group, including the "+N" avatar: the value is bound to each avatar.
    /// The default is a circle.
    /// </summary>
    public AvatarShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>
    /// Whether the group and every avatar in it take part in motion.
    /// Children inherit the group setting unless they supply their own local value.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Keeps the overflow flyout open while the group is attached and has hidden items. The default is false.
    /// Clearing the flag permits normal dismissal. Removing the overflow or detaching always closes the flyout.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// The avatars to lay out, from left to right.
    /// Only items of type <see cref="Avatar" /> are sized and styled by the group.
    /// </summary>
    [Content]
    public ControlList Children { get; } = new();

    #endregion

    #region 内部属性定义

    /// <summary>
    /// The fold avatar fill the theme gives the group, projected onto <see cref="OverflowBackground" />; the fold
    /// avatar fits its text only to a fill the application supplies.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ThemeOverflowBackgroundProperty =
        AvaloniaProperty.Register<AvatarGroup, IBrush?>(nameof(ThemeOverflowBackground));

    internal static readonly StyledProperty<double> GroupSpaceProperty =
        AvaloniaProperty.Register<AvatarGroup, double>(nameof(GroupSpace));

    internal static readonly StyledProperty<double> GroupOverlappingProperty =
        AvaloniaProperty.Register<AvatarGroup, double>(nameof(GroupOverlapping));

    internal IBrush? ThemeOverflowBackground
    {
        get => GetValue(ThemeOverflowBackgroundProperty);
        set => SetValue(ThemeOverflowBackgroundProperty, value);
    }

    internal double GroupSpace
    {
        get => GetValue(GroupSpaceProperty);
        set => SetValue(GroupSpaceProperty, value);
    }

    internal double GroupOverlapping
    {
        get => GetValue(GroupOverlappingProperty);
        set => SetValue(GroupOverlappingProperty, value);
    }

    #endregion

    private static readonly Cursor HandCursor = new(StandardCursorType.Hand);
    private readonly Dictionary<Avatar, CompositeDisposable> _bindings = new(ReferenceEqualityComparer.Instance);
    private Avatar? _overflowAvatar;
    private FlyoutHost? _foldCountFlyout;
    private StackPanel? _overflowPanel;
    private CompositeDisposable? _overflowBindings;
    private IDisposable? _overflowForegroundBinding;

    static AvatarGroup()
    {
        AffectsMeasure<AvatarGroup>(GroupOverlappingProperty);
    }

    /// <summary>
    /// Creates an empty group. The group owns the collection for its entire lifetime.
    /// </summary>
    public AvatarGroup()
    {
        Children.CollectionChanged += ChildrenChanged;
    }

    /// <summary>
    /// Updates the affected portion of the row and popup. Overrides must call the base implementation.
    /// </summary>
    protected virtual void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            ClearPresentation();
        }
        else if (e.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace)
        {
            foreach (Control child in e.OldItems!)
            {
                RemoveChild(child);
                if (child is Avatar avatar && _bindings.Remove(avatar, out var bindings))
                {
                    bindings.Dispose();
                }
            }
        }

        // MoveRange may report the destination before removing the range. The collection itself
        // is authoritative for the final order, even when a move crosses the overflow boundary.
        var first = e.Action switch
        {
            NotifyCollectionChangedAction.Add => e.NewStartingIndex,
            NotifyCollectionChangedAction.Remove => e.OldStartingIndex,
            NotifyCollectionChangedAction.Replace => e.NewStartingIndex,
            _ => 0
        };
        UpdatePresentation(first);
    }

    /// <summary>
    /// Projects the current children on attachment. Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdatePresentation(0);
    }

    /// <summary>
    /// Closes the popup and releases group projections. Overrides must call the base implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClearPresentation();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Measures visible children at their individual widths. Overrides must preserve the row overlap.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = 0d;
        var height = 0d;
        var previous = 0d;
        foreach (Control child in VisualChildren)
        {
            if (!child.IsVisible)
            {
                continue;
            }
            child.Measure(availableSize);
            var size = child.DesiredSize;
            width += size.Width - Overlap(previous, size.Width);
            height = Math.Max(height, size.Height);
            previous = size.Width;
        }
        return new Size(width, height);
    }

    /// <summary>
    /// Arranges in collection order. Overrides must use the same overlap as measurement.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var right = 0d;
        var previous = 0d;
        foreach (Control child in VisualChildren)
        {
            if (!child.IsVisible)
            {
                continue;
            }
            var size = child.DesiredSize;
            var left = right - Overlap(previous, size.Width);
            child.Arrange(new Rect(left, 0, size.Width, size.Height));
            right = left + size.Width;
            previous = size.Width;
        }
        return finalSize;
    }

    /// <summary>
    /// Updates the overflow boundary and trigger. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MaxVisibleCountProperty && this.IsAttachedToVisualTree())
        {
            UpdatePresentation(0);
        }
        else if (change.Property == OverflowForegroundProperty)
        {
            UpdateOverflowForeground();
        }
        else if (change.Property == OverflowTriggerProperty)
        {
            UpdateOverflowInput();
        }
    }

    private double Overlap(double previous, double current) =>
        Math.Clamp(GroupOverlapping, 0, Math.Min(previous, current));

    private void UpdatePresentation(int first)
    {
        var count = Children.Count;
        var visible = Math.Clamp(MaxVisibleCount ?? count, 0, count);
        if (visible < count)
        {
            EnsureOverflow();
            _overflowAvatar!.Text = $"+{count - visible}";
        }

        for (var i = first; i < count; ++i)
        {
            var child = Children[i];
            if (child is Avatar avatar && !_bindings.ContainsKey(avatar))
            {
                var bindings = BindAvatar(avatar);
                avatar.Classes.Add(AvatarGroupSemanticParts.ItemClass);
                bindings.Add(Disposable.Create(() => avatar.Classes.Remove(AvatarGroupSemanticParts.ItemClass)));
                _bindings.Add(avatar, bindings);
            }
            if (i < visible)
            {
                PlaceInRow(child, i);
            }
            else
            {
                PlaceInPopup(child, i - visible);
            }
        }

        if (visible == count)
        {
            ReleaseOverflow();
        }
        InvalidateMeasure();
    }

    private void PlaceInRow(Control child, int index)
    {
        if (index < VisualChildren.Count && ReferenceEquals(VisualChildren[index], child))
        {
            return;
        }
        if (ReferenceEquals(child.GetVisualParent(), this))
        {
            var old = VisualChildren.IndexOf(child);
            LogicalChildren.Move(old, index);
            VisualChildren.Move(old, index);
            return;
        }
        _overflowPanel?.Children.Remove(child);
        LogicalChildren.Insert(index, child);
        VisualChildren.Insert(index, child);
    }

    private void PlaceInPopup(Control child, int index)
    {
        var items = _overflowPanel!.Children;
        if (index < items.Count && ReferenceEquals(items[index], child))
        {
            return;
        }
        if (ReferenceEquals(child.GetVisualParent(), _overflowPanel))
        {
            items.Move(items.IndexOf(child), index);
            return;
        }
        if (ReferenceEquals(child.GetVisualParent(), this))
        {
            RemoveChild(child);
        }
        items.Insert(index, child);
    }

    private void RemoveChild(Control child)
    {
        if (ReferenceEquals(child.GetVisualParent(), this))
        {
            VisualChildren.Remove(child);
            LogicalChildren.Remove(child);
        }
        else
        {
            _overflowPanel?.Children.Remove(child);
        }
    }

    private CompositeDisposable BindAvatar(Avatar avatar)
    {
        // Children are supplied at runtime and move between two logical parents outside the template.
        // Each projection ends on removal or detach, leaving local values and bindings intact.
        return new CompositeDisposable(
            avatar.Bind(BorderThicknessProperty, this.GetObservable(BorderThicknessProperty), BindingPriority.Template),
            avatar.Bind(ShapeProperty, this.GetObservable(ShapeProperty), BindingPriority.Template),
            avatar.Bind(SizeProperty, this.GetObservable(SizeProperty), BindingPriority.Template),
            avatar.Bind(SizeTypeProperty, this.GetObservable(SizeTypeProperty), BindingPriority.Template),
            avatar.Bind(IsMotionEnabledProperty, this.GetObservable(IsMotionEnabledProperty), BindingPriority.Template));
    }

    private void EnsureOverflow()
    {
        if (_foldCountFlyout is not null)
        {
            return;
        }
        var avatar = new Avatar();
        avatar.Classes.Add(AvatarGroupSemanticParts.OverflowClass);
        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Classes.Add(AvatarGroupSemanticParts.PopupListClass);
        var host = new FlyoutHost
        {
            Content = avatar,
            Flyout = new Flyout { Content = panel },
            PopupHostMode = PopupHostMode.Overlay,
            ZIndex = int.MaxValue
        };
        _overflowAvatar = avatar;
        _overflowPanel = panel;
        _foldCountFlyout = host;

        // These controls exist only while the group overflows. A ControlTheme selector cannot
        // project the group onto its runtime content and the flyout's separate visual root.
        _overflowBindings = BindAvatar(avatar);
        _overflowBindings.Add(avatar.Bind(AbstractAvatar.ThemeBackgroundProperty,
            this.GetObservable(ThemeOverflowBackgroundProperty), BindingPriority.StyleTrigger));
        _overflowBindings.Add(avatar.Bind(BackgroundProperty,
            this.GetObservable(OverflowBackgroundProperty), BindingPriority.Template));
        _overflowBindings.Add(panel.Bind(StackPanel.SpacingProperty,
            this.GetObservable(GroupSpaceProperty), BindingPriority.Template));
        _overflowBindings.Add(host.Bind(FlyoutHost.TriggerTypeProperty,
            this.GetObservable(OverflowTriggerProperty), BindingPriority.Template));
        _overflowBindings.Add(host.Bind(IsMotionEnabledProperty,
            this.GetObservable(IsMotionEnabledProperty), BindingPriority.Template));
        _overflowBindings.Add(BindUtils.RelayBind(this, IsPopupPinnedOpenProperty, host, FlyoutHost.IsPopupPinnedOpenProperty));
        UpdateOverflowForeground();
        UpdateOverflowInput();
        LogicalChildren.Add(host);
        VisualChildren.Add(host);
    }

    private void UpdateOverflowForeground()
    {
        _overflowForegroundBinding?.Dispose();
        _overflowForegroundBinding = null;
        if (_overflowAvatar is { } avatar && OverflowForeground is not null)
        {
            // The count avatar is created outside the template. Removing the projection restores
            // the avatar theme's contrast-aware foreground for the current background.
            _overflowForegroundBinding = avatar.SetValue(ForegroundProperty, OverflowForeground, BindingPriority.Template);
        }
    }

    private void UpdateOverflowInput()
    {
        if (_overflowAvatar is { } avatar)
        {
            // A standard popup transfers focus away from the trigger and immediately dismisses a focus flyout.
            if (_foldCountFlyout?.Flyout is { } flyout)
            {
                flyout.ShowMode = OverflowTrigger == FlyoutTriggerType.Focus
                    ? FlyoutShowMode.Transient
                    : FlyoutShowMode.Standard;
            }
            avatar.Focusable = OverflowTrigger is FlyoutTriggerType.Click or FlyoutTriggerType.Focus;
            avatar.Cursor = OverflowTrigger == FlyoutTriggerType.Click ? HandCursor : Cursor.Default;
        }
    }

    private void ReleaseOverflow()
    {
        if (_foldCountFlyout is not { } host)
        {
            return;
        }
        _overflowBindings?.Dispose();
        _overflowBindings = null;
        _overflowForegroundBinding?.Dispose();
        _overflowForegroundBinding = null;
        host.SetCurrentValue(FlyoutHost.IsPopupPinnedOpenProperty, false);
        host.Flyout?.CloseForLifecycle();
        _overflowPanel!.Children.Clear();
        VisualChildren.Remove(host);
        LogicalChildren.Remove(host);
        host.Flyout = null;
        host.Content = null;
        _foldCountFlyout = null;
        _overflowAvatar = null;
        _overflowPanel = null;
    }

    private void ClearPresentation()
    {
        ReleaseOverflow();
        VisualChildren.Clear();
        LogicalChildren.Clear();
        foreach (var bindings in _bindings.Values)
        {
            bindings.Dispose();
        }
        _bindings.Clear();
    }
}
