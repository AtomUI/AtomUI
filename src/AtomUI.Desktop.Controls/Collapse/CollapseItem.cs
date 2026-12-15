using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Reflection;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A panel whose header or arrow toggles its selection in a <see cref="Collapse" />.
/// </summary>
[TokenOwnerTransparent]
[TemplatePart("PART_HeaderDecorator", typeof(Control))]
[TemplatePart("PART_ExpandButton", typeof(IconButton))]
[TemplatePart("PART_ContentViewport", typeof(ContentViewport))]
[TemplatePart("PART_ContentFrame", typeof(PixelAlignedBorder))]
[PseudoClasses(StdPseudoClass.Pressed, StdPseudoClass.Selected, ":custom-header-padding", ":custom-content-padding")]
public class CollapseItem : AbstractCollapseItem
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="HeaderPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> HeaderPaddingProperty =
        AvaloniaProperty.Register<CollapseItem, Thickness?>(nameof(HeaderPadding));

    /// <summary>
    /// Identifies the <see cref="ContentPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> ContentPaddingProperty =
        AvaloniaProperty.Register<CollapseItem, Thickness?>(nameof(ContentPadding));

    /// <summary>
    /// Padding inside this panel's header. A null value uses <see cref="Collapse.ItemHeaderPadding" />
    /// and then the active theme. Zero removes the padding.
    /// </summary>
    public Thickness? HeaderPadding
    {
        get => GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    /// <summary>
    /// Padding inside this panel's content. A null value uses <see cref="Collapse.ItemContentPadding" />
    /// and then the active theme. Zero removes the padding.
    /// </summary>
    public Thickness? ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<CollapseItem, CustomizableSizeType> SizeTypeProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, CustomizableSizeType>(nameof(SizeType), o => o.SizeType);

    internal static readonly DirectProperty<CollapseItem, CollapseStyleVariant> StyleVariantProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, CollapseStyleVariant>(nameof(StyleVariant), o => o.StyleVariant);

    internal static readonly DirectProperty<CollapseItem, CollapseTriggerType> TriggerTypeProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, CollapseTriggerType>(nameof(TriggerType), o => o.TriggerType);

    internal static readonly DirectProperty<CollapseItem, CollapseExpandIconPosition> ExpandIconPositionProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, CollapseExpandIconPosition>(nameof(ExpandIconPosition), o => o.ExpandIconPosition);

    internal static readonly DirectProperty<CollapseItem, Thickness> EffectiveHeaderPaddingProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, Thickness>(nameof(EffectiveHeaderPadding), o => o.EffectiveHeaderPadding);

    internal static readonly DirectProperty<CollapseItem, Thickness> EffectiveContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, Thickness>(nameof(EffectiveContentPadding), o => o.EffectiveContentPadding);

    internal static readonly DirectProperty<CollapseItem, Thickness> ItemBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, Thickness>(nameof(ItemBorderThickness), o => o.ItemBorderThickness);

    internal static readonly DirectProperty<CollapseItem, Thickness> ContentBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, Thickness>(nameof(ContentBorderThickness), o => o.ContentBorderThickness);

    internal static readonly DirectProperty<CollapseItem, CornerRadius> HeaderCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, CornerRadius>(nameof(HeaderCornerRadius), o => o.HeaderCornerRadius);

    internal static readonly DirectProperty<CollapseItem, CornerRadius> ContentCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<CollapseItem, CornerRadius>(nameof(ContentCornerRadius), o => o.ContentCornerRadius);

    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<CollapseItem>(
            new StyledPropertyMetadata<TimeSpan>(TimeSpan.Zero));

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CollapseItem>();

    private CustomizableSizeType _sizeType = CustomizableSizeType.Middle;

    internal CustomizableSizeType SizeType
    {
        get => _sizeType;
        private set => SetAndRaise(SizeTypeProperty, ref _sizeType, value);
    }

    private CollapseStyleVariant _styleVariant;

    internal CollapseStyleVariant StyleVariant
    {
        get => _styleVariant;
        set => SetAndRaise(StyleVariantProperty, ref _styleVariant, value);
    }

    private CollapseTriggerType _triggerType;

    internal CollapseTriggerType TriggerType
    {
        get => _triggerType;
        private set => SetAndRaise(TriggerTypeProperty, ref _triggerType, value);
    }

    private CollapseExpandIconPosition _expandIconPosition;

    internal CollapseExpandIconPosition ExpandIconPosition
    {
        get => _expandIconPosition;
        private set => SetAndRaise(ExpandIconPositionProperty, ref _expandIconPosition, value);
    }

    private Thickness _effectiveHeaderPadding;

    internal Thickness EffectiveHeaderPadding
    {
        get => _effectiveHeaderPadding;
        private set => SetAndRaise(EffectiveHeaderPaddingProperty, ref _effectiveHeaderPadding, value);
    }

    private Thickness _effectiveContentPadding;

    internal Thickness EffectiveContentPadding
    {
        get => _effectiveContentPadding;
        private set => SetAndRaise(EffectiveContentPaddingProperty, ref _effectiveContentPadding, value);
    }

    private Thickness _itemBorderThickness;

    internal Thickness ItemBorderThickness
    {
        get => _itemBorderThickness;
        set => SetAndRaise(ItemBorderThicknessProperty, ref _itemBorderThickness, value);
    }

    private Thickness _contentBorderThickness;

    internal Thickness ContentBorderThickness
    {
        get => _contentBorderThickness;
        set => SetAndRaise(ContentBorderThicknessProperty, ref _contentBorderThickness, value);
    }

    private CornerRadius _headerCornerRadius;

    internal CornerRadius HeaderCornerRadius
    {
        get => _headerCornerRadius;
        set => SetAndRaise(HeaderCornerRadiusProperty, ref _headerCornerRadius, value);
    }

    private CornerRadius _contentCornerRadius;

    internal CornerRadius ContentCornerRadius
    {
        get => _contentCornerRadius;
        set => SetAndRaise(ContentCornerRadiusProperty, ref _contentCornerRadius, value);
    }

    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void ApplyItemTemplate(IDataTemplate? template)
    {
        // ItemTemplate belongs to the runtime container owner outside the item template. Keep
        // the caller's ContentTemplate at local priority and release only the owner's default.
        _itemTemplate?.Dispose();
        _itemTemplate = template is null ? null : SetValue(ContentTemplateProperty, template, BindingPriority.Template);
    }

    internal void ApplyOwnerSettings(Collapse owner)
    {
        SizeType = owner.SizeType;
        TriggerType = owner.TriggerType;
        ExpandIconPosition = owner.ExpandIconPosition;
        IsMotionEnabled = owner.IsMotionEnabled;
        UpdatePaddings(owner);
    }

    #endregion

    private INameScope? _parts;
    private bool _isContentFocus;
    private IDisposable? _itemTemplate;

    static CollapseItem()
    {
        PressedMixin.Attach<CollapseItem>();
        IconButton.ClickEvent.AddClassHandler<CollapseItem>(static (panel, e) => panel.HandleExpandClick(e));
        PointerPressedEvent.AddClassHandler<CollapseItem>(static (panel, e) => panel.TrackPointerFocus(e),
            RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new PanelAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _parts = e.NameScope;
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ParentProperty && change.OldValue is Collapse)
        {
            // Inline panels can leave the collection without a container clearing callback.
            _itemTemplate?.Dispose();
            _itemTemplate = null;
            Classes.Set("semantic-scope-item", false);
            SizeType = CustomizableSizeType.Middle;
            StyleVariant = CollapseStyleVariant.Outlined;
            TriggerType = CollapseTriggerType.Header;
            ExpandIconPosition = CollapseExpandIconPosition.Start;
            ClearValue(IsMotionEnabledProperty);
            ItemBorderThickness = default;
            ContentBorderThickness = default;
            HeaderCornerRadius = default;
            ContentCornerRadius = default;
            UpdatePaddings(null);
        }
        else if (change.Property == HeaderPaddingProperty || change.Property == ContentPaddingProperty)
        {
            UpdatePaddings(Parent as Collapse);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.Handled && TriggerType == CollapseTriggerType.Header && e.Pointer.Type == PointerType.Mouse &&
            e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed &&
            IsHeaderSource(e.Source))
        {
            Toggle(e);
        }
    }

    /// <inheritdoc />
    protected override void OnTapped(TappedEventArgs e)
    {
        base.OnTapped(e);
        if (!e.Handled && TriggerType == CollapseTriggerType.Header && e.Pointer.Type != PointerType.Mouse &&
            IsHeaderSource(e.Source))
        {
            Toggle(e);
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this) && e.NavigationMethod != NavigationMethod.Pointer)
        {
            _isContentFocus = false;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled && !_isContentFocus && ReferenceEquals(e.Source, this) &&
            TriggerType == CollapseTriggerType.Header && e.KeyModifiers == KeyModifiers.None &&
            e.Key is Key.Enter or Key.Space)
        {
            Toggle(e);
        }
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // A temporary detach can reuse the entire template. Release its selectors only when
        // Avalonia actually removes the root, including when there is no replacement template.
        if (e.Action != NotifyCollectionChangedAction.Remove || _parts is null)
        {
            return;
        }
        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        _parts.Find<Control>("PART_HeaderDecorator")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_HeaderPresenter")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_AddOnContentPresenter")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_ExpandButton")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_ContentViewport")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_ContentFrame")?.ReleaseTemplatedParentTheme();

        // HeaderedContentControl keeps its latest presenters until new ones register.
        if (HeaderPresenter is { } title && _parts.Find<Panel>("PART_HeaderLayout") is { } layout)
        {
            layout.Children.Remove(title);
        }
        if (_parts.Find<PixelAlignedBorder>("PART_ContentFrame") is { } body &&
            ReferenceEquals(body.Child, Presenter))
        {
            body.Child = null;
        }
        _parts = null;
    }

    private void HandleExpandClick(RoutedEventArgs e)
    {
        if (e.Source is IconButton { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } button &&
            ReferenceEquals(button, _parts?.Find<IconButton>("PART_ExpandButton")))
        {
            Toggle(e);
        }
    }

    private void TrackPointerFocus(PointerPressedEventArgs e)
    {
        // A body press can leave focus on the same panel without another GotFocus.
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _isContentFocus = !IsHeaderSource(e.Source);
        }
    }

    private bool IsHeaderSource(object? source)
    {
        // A button or checkbox can leave gaps between its painted children. The transparent
        // presenter catches those gaps so they cannot activate the header behind the action.
        if (source is ContentPresenter { Child: InputElement { Focusable: true } } presenter &&
            ReferenceEquals(presenter, _parts?.Find<ContentPresenter>("PART_AddOnContentPresenter")))
        {
            return false;
        }

        var header = _parts?.Find<Control>("PART_HeaderDecorator");
        for (var current = source as Visual; current is not null && current != this; current = current.GetVisualParent())
        {
            if (current == header)
            {
                return true;
            }
            if (current is InputElement { Focusable: true } or IconButton)
            {
                return false;
            }
        }
        return false;
    }

    private void Toggle(RoutedEventArgs e)
    {
        if (IsEffectivelyEnabled)
        {
            SetCurrentValue(IsSelectedProperty, !IsSelected);
            e.Handled = true;
        }
    }

    private void UpdatePaddings(Collapse? owner)
    {
        var header = HeaderPadding ?? owner?.ItemHeaderPadding;
        var content = ContentPadding ?? owner?.ItemContentPadding;
        EffectiveHeaderPadding = header.GetValueOrDefault();
        EffectiveContentPadding = content.GetValueOrDefault();
        PseudoClasses.Set(":custom-header-padding", header.HasValue);
        PseudoClasses.Set(":custom-content-padding", content.HasValue);
    }

    private sealed class PanelAutomationPeer : ListItemAutomationPeer, IExpandCollapseProvider
    {
        public PanelAutomationPeer(CollapseItem owner) : base(owner)
        {
            owner.PropertyChanged += HandlePanelChanged;
        }

        public ExpandCollapseState ExpandCollapseState => State(IsSelected);
        bool IExpandCollapseProvider.ShowsMenu => false;

        public void Expand()
        {
            EnsureEnabled();
            Owner.SetCurrentValue(IsSelectedProperty, true);
        }

        public void Collapse()
        {
            EnsureEnabled();
            Owner.SetCurrentValue(IsSelectedProperty, false);
        }

        protected override string? GetNameCore()
        {
            if (string.IsNullOrWhiteSpace(AutomationProperties.GetName(Owner)) && GetLabeledBy() is null &&
                Owner is CollapseItem { Header: string title })
            {
                return title;
            }
            return base.GetNameCore();
        }

        private void HandlePanelChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == IsSelectedProperty)
            {
                RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
                    State(e.GetOldValue<bool>()), State(e.GetNewValue<bool>()));
            }
        }

        private static ExpandCollapseState State(bool selected) =>
            selected ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;
    }
}
