using AtomUI.Reflection;
using Avalonia.VisualTree;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using AtomUI.Theme;

namespace AtomUI.Desktop.Controls;

// Token-owner transparent part: a FormItem belongs to one Form and has no Own Tokens; its theme reads the Form
// TokenResource, so Controls[Form] reaches the items, their transitions and the identity-less parts inside them.
/// <summary>
/// A row of a <see cref="Form" />. It shows a label, the value control given as <see cref="Content" />, an
/// optional tooltip icon, extra content, and the help text and validation messages of the item, and it runs the
/// validators of the item for the form.
/// </summary>
[TokenOwnerTransparent]
public partial class FormItem : AbstractFormItem
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="LabelAlign" /> property.
    /// </summary>
    public static readonly StyledProperty<FormLabelAlign> LabelAlignProperty =
        Form.LabelAlignProperty.AddOwner<FormItem>();

    /// <summary>
    /// Identifies the <see cref="LabelWrapping" /> property.
    /// </summary>
    public static readonly StyledProperty<TextWrapping> LabelWrappingProperty =
        Form.LabelWrappingProperty.AddOwner<FormItem>();

    /// <summary>
    /// Identifies the <see cref="LabelColInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<MediaBreakGridLength?> LabelColInfoProperty =
        Form.LabelColInfoProperty.AddOwner<FormItem>();

    /// <summary>
    /// Identifies the <see cref="WrapperColInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<MediaBreakGridLength?> WrapperColInfoProperty =
        Form.WrapperColInfoProperty.AddOwner<FormItem>();

    /// <summary>
    /// Identifies the <see cref="Tooltip" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TooltipProperty =
        AvaloniaProperty.Register<FormItem, string?>(nameof(Tooltip));

    /// <summary>
    /// Identifies the <see cref="TooltipIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> TooltipIconProperty =
        AvaloniaProperty.Register<FormItem, PathIcon?>(nameof(TooltipIcon));

    /// <summary>
    /// Identifies the <see cref="ChildrenSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ChildrenSpacingProperty =
        AvaloniaProperty.Register<FormItem, double>(nameof(ChildrenSpacing));

    /// <summary>
    /// Identifies the <see cref="IsHideItemLabel" /> property.
    /// </summary>
    public static readonly DirectProperty<FormItem, bool> IsHideItemLabelProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsHideItemLabel),
            o => o.IsHideItemLabel,
            (o, v) => o.IsHideItemLabel = v);

    /// <summary>
    /// Alignment of the label in the horizontal layout; a vertical layout is styled like
    /// <see cref="FormLabelAlign.Left" />. <see cref="FormLabelAlign.Right" /> is the default. The owner form sets
    /// this value on the item, and a value set directly on the item overrides it.
    /// </summary>
    public FormLabelAlign LabelAlign
    {
        get => GetValue(LabelAlignProperty);
        set => SetValue(LabelAlignProperty, value);
    }

    /// <summary>
    /// How the label text wraps. <see cref="TextWrapping.NoWrap" />, the default, keeps it on one line.
    /// </summary>
    public TextWrapping LabelWrapping
    {
        get => GetValue(LabelWrappingProperty);
        set => SetValue(LabelWrappingProperty, value);
    }

    /// <summary>
    /// Width of the label column of the item, as a grid length per media breakpoint. It applies only in the
    /// horizontal layout. The item uses the length of the current breakpoint of the owning media query host, or the
    /// <see cref="MediaBreakPoint.Large" /> length when it has none. When it is <see langword="null" />, the default,
    /// the column is one star unit wide.
    /// </summary>
    public MediaBreakGridLength? LabelColInfo
    {
        get => GetValue(LabelColInfoProperty);
        set => SetValue(LabelColInfoProperty, value);
    }

    /// <summary>
    /// Width of the column that holds <see cref="Content" /> next to the label, as a grid length per media
    /// breakpoint. It applies only in the horizontal layout. The item uses the length of the current breakpoint of
    /// the owning media query host, or the <see cref="MediaBreakPoint.Large" /> length when it has none. When it is
    /// <see langword="null" />, the default, the column is three star units wide.
    /// </summary>
    public MediaBreakGridLength? WrapperColInfo
    {
        get => GetValue(WrapperColInfoProperty);
        set => SetValue(WrapperColInfoProperty, value);
    }

    /// <summary>
    /// Text of the tooltip that opens over <see cref="TooltipIcon" />. The icon is hidden while this value is
    /// <see langword="null" />, the default, so an item without a tooltip shows no icon.
    /// </summary>
    public string? Tooltip
    {
        get => GetValue(TooltipProperty);
        set => SetValue(TooltipProperty, value);
    }

    /// <summary>
    /// Icon that shows the <see cref="Tooltip" /> text in a tooltip. When a tooltip needs an icon, the item
    /// supplies a question-circle and releases it when the tooltip is cleared. The icon is shown only while <see cref="Tooltip" /> is
    /// not <see langword="null" />.
    /// </summary>
    public PathIcon? TooltipIcon
    {
        get => GetValue(TooltipIconProperty);
        set => SetValue(TooltipIconProperty, value);
    }

    /// <summary>
    /// Spacing between the children of the item. The default is <c>0</c>. Nothing reads this property at present, so
    /// setting it has no effect.
    /// </summary>
    public double ChildrenSpacing
    {
        get => GetValue(ChildrenSpacingProperty);
        set => SetValue(ChildrenSpacingProperty, value);
    }

    private bool _isHideItemLabel;

    /// <summary>
    /// Places <see cref="Content" /> across the full width of the item instead of in the column next to the label.
    /// While it is <see langword="true" />, <see cref="Layout" />, <see cref="LabelColInfo" /> and
    /// <see cref="WrapperColInfo" /> have no effect on the grid of the item.
    /// </summary>
    public bool IsHideItemLabel
    {
        get => _isHideItemLabel;
        set => SetAndRaise(IsHideItemLabelProperty, ref _isHideItemLabel, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<FormItem, Form?> OwnerFormProperty =
        AvaloniaProperty.RegisterDirect<FormItem, Form?>(nameof(OwnerForm), item => item.OwnerForm);

    internal static readonly StyledProperty<bool> IsShowColonProperty =
        Form.IsShowColonProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<FormItem>();

    internal static readonly DirectProperty<FormItem, bool> IsColonVisibleProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsColonVisible),
            o => o.IsColonVisible,
            (o, v) => o.IsColonVisible = v);

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<object?> CustomRequireMarkProperty =
        Form.CustomRequireMarkProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<IDataTemplate?> CustomRequireMarkTemplateProperty =
        Form.CustomRequireMarkTemplateProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<object?> CustomOptionalMarkProperty =
        Form.CustomOptionalMarkProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<IDataTemplate?> CustomOptionalMarkTemplateProperty =
        Form.CustomOptionalMarkTemplateProperty.AddOwner<FormItem>();

    internal static readonly DirectProperty<FormItem, bool> HasCustomRequireMarkProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(HasCustomRequireMark),
            o => o.HasCustomRequireMark,
            (o, v) => o.HasCustomRequireMark = v);

    internal static readonly DirectProperty<FormItem, bool> HasCustomOptionalMarkProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(HasCustomOptionalMark),
            o => o.HasCustomOptionalMark,
            (o, v) => o.HasCustomOptionalMark = v);

    internal static readonly DirectProperty<FormItem, double> LabelMaxWidthProperty =
        AvaloniaProperty.RegisterDirect<FormItem, double>(
            nameof(LabelMaxWidth),
            o => o.LabelMaxWidth,
            (o, v) => o.LabelMaxWidth = v);

    internal static readonly DirectProperty<FormItem, double> ContentPresenterMaxWidthProperty =
        AvaloniaProperty.RegisterDirect<FormItem, double>(
            nameof(ContentPresenterMaxWidth),
            o => o.ContentPresenterMaxWidth,
            (o, v) => o.ContentPresenterMaxWidth = v);

    internal static readonly DirectProperty<FormItem, bool> HasErrorOrWarningMsgProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(HasErrorOrWarningMsg),
            o => o.HasErrorOrWarningMsg,
            (o, v) => o.HasErrorOrWarningMsg = v);

    internal static readonly StyledProperty<IBrush?> ErrorMessageForegroundProperty =
        Form.ErrorMessageForegroundProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<IBrush?> WarningMessageForegroundProperty =
        Form.WarningMessageForegroundProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<IDataTemplate?> FeedbackTemplateProperty =
        Form.FeedbackTemplateProperty.AddOwner<FormItem>();

    internal static readonly DirectProperty<FormItem, bool> IsShowItemDeleteButtonProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsShowItemDeleteButton),
            o => o.IsShowItemDeleteButton,
            (o, v) => o.IsShowItemDeleteButton = v);

    internal static readonly StyledProperty<bool> IsEffectiveShowItemDeleteButtonProperty =
        AvaloniaProperty.Register<FormItem, bool>(nameof(IsEffectiveShowItemDeleteButton));

    internal static readonly DirectProperty<FormItem, PathIcon?> ItemDeleteButtonIconProperty =
        AvaloniaProperty.RegisterDirect<FormItem, PathIcon?>(
            nameof(ItemDeleteButtonIcon),
            o => o.ItemDeleteButtonIcon,
            (o, v) => o.ItemDeleteButtonIcon = v);

    internal static readonly DirectProperty<FormItem, IIconTemplate?> ItemDeleteButtonIconTemplateProperty =
        AvaloniaProperty.RegisterDirect<FormItem, IIconTemplate?>(
            nameof(ItemDeleteButtonIconTemplate),
            o => o.ItemDeleteButtonIconTemplate,
            (o, v) => o.ItemDeleteButtonIconTemplate = v);

    internal new Form? OwnerForm => base.OwnerForm as Form;

    internal bool IsShowColon
    {
        get => GetValue(IsShowColonProperty);
        set => SetValue(IsShowColonProperty, value);
    }

    internal CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    internal InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    private bool _isColonVisible;

    internal bool IsColonVisible
    {
        get => _isColonVisible;
        set => SetAndRaise(IsColonVisibleProperty, ref _isColonVisible, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal object? CustomRequireMark
    {
        get => GetValue(CustomRequireMarkProperty);
        set => SetValue(CustomRequireMarkProperty, value);
    }

    internal IDataTemplate? CustomRequireMarkTemplate
    {
        get => GetValue(CustomRequireMarkTemplateProperty);
        set => SetValue(CustomRequireMarkTemplateProperty, value);
    }

    [DependsOn(nameof(CustomOptionalMarkTemplate))]
    internal object? CustomOptionalMark
    {
        get => GetValue(CustomOptionalMarkProperty);
        set => SetValue(CustomOptionalMarkProperty, value);
    }

    internal IDataTemplate? CustomOptionalMarkTemplate
    {
        get => GetValue(CustomOptionalMarkTemplateProperty);
        set => SetValue(CustomOptionalMarkTemplateProperty, value);
    }

    private bool _hasCustomRequireMark;

    internal bool HasCustomRequireMark
    {
        get => _hasCustomRequireMark;
        set => SetAndRaise(HasCustomRequireMarkProperty, ref _hasCustomRequireMark, value);
    }

    private bool _hasCustomOptionalMark;

    internal bool HasCustomOptionalMark
    {
        get => _hasCustomOptionalMark;
        set => SetAndRaise(HasCustomOptionalMarkProperty, ref _hasCustomOptionalMark, value);
    }

    private double _labelMaxWidth = double.PositiveInfinity;

    internal double LabelMaxWidth
    {
        get => _labelMaxWidth;
        set => SetAndRaise(LabelMaxWidthProperty, ref _labelMaxWidth, value);
    }

    private double _contentPresenterMaxWidth = double.PositiveInfinity;

    internal double ContentPresenterMaxWidth
    {
        get => _contentPresenterMaxWidth;
        set => SetAndRaise(ContentPresenterMaxWidthProperty, ref _contentPresenterMaxWidth, value);
    }

    private bool _hasErrorOrWarningMsg;

    internal bool HasErrorOrWarningMsg
    {
        get => _hasErrorOrWarningMsg;
        set => SetAndRaise(HasErrorOrWarningMsgProperty, ref _hasErrorOrWarningMsg, value);
    }

    internal IBrush? ErrorMessageForeground
    {
        get => GetValue(ErrorMessageForegroundProperty);
        set => SetValue(ErrorMessageForegroundProperty, value);
    }

    internal IBrush? WarningMessageForeground
    {
        get => GetValue(WarningMessageForegroundProperty);
        set => SetValue(WarningMessageForegroundProperty, value);
    }

    internal IDataTemplate? FeedbackTemplate
    {
        get => GetValue(FeedbackTemplateProperty);
        set => SetValue(FeedbackTemplateProperty, value);
    }

    private bool _isShowItemDeleteButton;

    internal bool IsShowItemDeleteButton
    {
        get => _isShowItemDeleteButton;
        set => SetAndRaise(IsShowItemDeleteButtonProperty, ref _isShowItemDeleteButton, value);
    }

    internal bool IsEffectiveShowItemDeleteButton
    {
        get => GetValue(IsEffectiveShowItemDeleteButtonProperty);
        set => SetValue(IsEffectiveShowItemDeleteButtonProperty, value);
    }

    private PathIcon? _itemDeleteButtonIcon;

    internal PathIcon? ItemDeleteButtonIcon
    {
        get => _itemDeleteButtonIcon;
        set => SetAndRaise(ItemDeleteButtonIconProperty, ref _itemDeleteButtonIcon, value);
    }

    private IIconTemplate? _itemDeleteButtonIconTemplate;

    internal IIconTemplate? ItemDeleteButtonIconTemplate
    {
        get => _itemDeleteButtonIconTemplate;
        set => SetAndRaise(ItemDeleteButtonIconTemplateProperty, ref _itemDeleteButtonIconTemplate, value);
    }

    #endregion

    private Grid? _bodyLayout;

    private Panel? _contentLayout;

    private Panel? _labelLayout;

    private StackPanel? _extraInfoLayout;

    private Avalonia.Controls.TextBlock? _helpText;

    private readonly List<Avalonia.Controls.TextBlock> _messageItems = new();

    private MediaBreakPoint? _breakPoint;

    private CompositeDisposable? _disposables;

    private FormValidateFeedback? _feedback;

    private IDisposable? _feedbackDisposable;

    private PathIcon? _defaultTooltipIcon;

    private IMediaBreakAwareControl? _mediaOwner;

    static FormItem()
    {
        AffectsMeasure<FormItem>(SizeTypeProperty);
        IconButton.ClickEvent.AddClassHandler<FormItem>((formItem, args) => formItem.HandleDeleteButtonClicked(args));
    }

    public FormItem()
    {
        LayoutUpdated += HandleLayoutUpdated;
    }

    /// <summary>
    /// Uses <see cref="FormItem" /> as the style key, so the FormItem theme applies to subclasses as well.
    /// </summary>
    protected override Type StyleKeyOverride => typeof(FormItem);

    /// <summary>
    /// Supplies the default tooltip icon after the item's declared properties, including a custom icon, are initialized.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        UpdateTooltipIcon();
    }

    /// <summary>
    /// Connects the new <see cref="Content" /> to this item after the base member has processed the change.
    /// </summary>
    /// <param name="change">
    /// The change of the <see cref="Content" /> property.
    /// </param>
    /// <remarks>
    /// It replaces the relays to the previous content: the content follows the size type of the item, and also its
    /// motion flag and style variant when it implements <see cref="IMotionAwareControl" /> or
    /// <see cref="IInputControlStyleVariantAware" />. A content that implements <see cref="IFormItemFeedbackAware" />
    /// receives the validation feedback control of the item. An override must call the base member.
    /// </remarks>
    protected override void NotifyContentAdded(AvaloniaPropertyChangedEventArgs change)
    {
        base.NotifyContentAdded(change);
        BindContentAppearance();
        RefreshFeedback();
    }

    /// <summary>
    /// Updates the state that the item derives from its properties after the base member has handled the change.
    /// </summary>
    /// <param name="change">
    /// The change of the property that was set.
    /// </param>
    /// <remarks>
    /// Label and layout changes update the label colon and the grid of the item. A changed message foreground
    /// recreates the message items. A changed feedback template or feedback switch rebuilds the feedback control,
    /// a changed delete button icon template rebuilds its icon, and a changed <see cref="Help" /> text updates the
    /// message flag. An override must call the base member.
    /// </remarks>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TooltipProperty && IsInitialized)
        {
            UpdateTooltipIcon();
        }
        else if (change.Property == TooltipIconProperty && !ReferenceEquals(TooltipIcon, _defaultTooltipIcon))
        {
            _defaultTooltipIcon = null;
        }
        if (change.Property == IsShowColonProperty ||
            change.Property == LabelTextProperty ||
            change.Property == LayoutProperty)
        {
            ConfigureLabelColonVisible();
        }

        if (change.Property == LayoutProperty ||
            change.Property == LabelColInfoProperty ||
            change.Property == WrapperColInfoProperty ||
            change.Property == IsHideItemLabelProperty)
        {
            ConfigureLayout();
        }

        if (change.Property == CustomRequireMarkProperty)
        {
            HasCustomRequireMark = CustomRequireMark != null;
        }
        else if (change.Property == CustomOptionalMarkProperty)
        {
            HasCustomOptionalMark = CustomOptionalMark != null;
        }
        else if (change.Property == ErrorMessageForegroundProperty ||
                 change.Property == WarningMessageForegroundProperty)
        {
            BuildMessageItems();
        }

        if (change.Property == FeedbackTemplateProperty ||
            change.Property == IsValidateFeedbackEnabledProperty)
        {
            ReleaseFeedback();
            RefreshFeedback();
        }
        else if (change.Property == ItemDeleteButtonIconTemplateProperty)
        {
            if (ItemDeleteButtonIconTemplate == null)
            {
                ItemDeleteButtonIcon = null;
            }
            else
            {
                ItemDeleteButtonIcon = ItemDeleteButtonIconTemplate.Build();
            }
        }
        else if (change.Property == HelpProperty)
        {
            HasErrorOrWarningMsg = ValidateErrorMessages?.Count > 0 || ValidateWarningMessages?.Count > 0 || !string.IsNullOrWhiteSpace(Help);
        }
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is not null)
        {
            _messageItems.Clear();
            _bodyLayout = null;
            _labelLayout = null;
            _contentLayout = null;
            _extraInfoLayout = null;
            _helpText = null;
            // Retiring a template also ends its property selector subscriptions on this owner.
            foreach (var part in this.GetVisualDescendants().OfType<Control>()
                         .Where(part => ReferenceEquals(part.TemplatedParent, this)).ToArray())
            {
                part.ReleaseTemplatedParentTheme();
            }
        }
        base.OnTemplateChanged(change);
    }

    /// <summary>
    /// Captures the layout parts of the template, arranges the grid of the item, creates the message items and hands
    /// the validation feedback control to the content.
    /// </summary>
    /// <remarks>
    /// The content receives a feedback control only while <see cref="IsValidateFeedbackEnabled" /> is
    /// <see langword="true" /> and the content implements <see cref="IFormItemFeedbackAware" />. An override must call the base member.
    /// </remarks>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _bodyLayout      = e.NameScope.Find<Grid>("PART_BodyLayout");
        _labelLayout     = e.NameScope.Find<Panel>("PART_LabelLayout");
        _contentLayout   = e.NameScope.Find<Panel>("PART_ContentLayout");
        _extraInfoLayout = e.NameScope.Find<StackPanel>("ExtraInfoLayout");
        _helpText        = e.NameScope.Find<Avalonia.Controls.TextBlock>("HelpText");
        ConfigureLayout();
        BuildMessageItems();
        RefreshFeedback();
    }

    /// <summary>
    /// Subscribes to the media breakpoint of the owning media query host when the item enters the visual tree, so
    /// that the grid of the item follows breakpoint changes.
    /// </summary>
    /// <remarks>
    /// An override must call the base member.
    /// </remarks>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        PseudoClasses.Set(":detached", false);
        BindContentAppearance();
        RefreshFeedback();
        if (MediaQueryHost.FindOwner(this) is { } mediaOwner)
        {
            _mediaOwner = mediaOwner;
            _breakPoint = mediaOwner.MediaBreakPoint;
            mediaOwner.MediaBreakPointChanged += HandleMediaBreakChanged;
        }
    }

    /// <summary>
    /// Ends the subscription to the media breakpoint of the owner when the item leaves the visual tree.
    /// </summary>
    /// <remarks>
    /// An override must call the base member.
    /// </remarks>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        PseudoClasses.Set(":detached", true);
        _disposables?.Dispose();
        _disposables = null;
        ReleaseFeedback();
        base.OnDetachedFromVisualTree(e);
        if (_mediaOwner != null)
        {
            _mediaOwner.MediaBreakPointChanged -= HandleMediaBreakChanged;
        }

        _mediaOwner = null;
    }

    /// <summary>
    /// Recreates the message items of the item after the item refreshed its validation state.
    /// </summary>
    /// <remarks>
    /// It also updates the flag that says whether there is something to show: error or warning messages, or a
    /// non-blank <see cref="Help" /> text. The call is repeated on every refresh, even when no value changed.
    /// </remarks>
    protected override void OnValidationMessagesChanged()
    {
        HasErrorOrWarningMsg = ValidateErrorMessages?.Count > 0 || ValidateWarningMessages?.Count > 0 || !string.IsNullOrWhiteSpace(Help);
        BuildMessageItems();
    }

    #region 内部协作 API

    internal override void OnOwnerChanged(AbstractForm? oldOwner)
    {
        RaisePropertyChanged(OwnerFormProperty, oldOwner as Form, OwnerForm);
        ReleaseFeedback();
        RefreshFeedback();
    }

    #endregion

    private void UpdateTooltipIcon()
    {
        if (Tooltip is not null && TooltipIcon is null)
        {
            _defaultTooltipIcon = new QuestionCircleOutlined();
            SetCurrentValue(TooltipIconProperty, _defaultTooltipIcon);
        }
        else if (Tooltip is null && _defaultTooltipIcon is not null)
        {
            if (ReferenceEquals(TooltipIcon, _defaultTooltipIcon))
            {
                SetCurrentValue(TooltipIconProperty, null);
            }
            _defaultTooltipIcon = null;
        }
    }

    private void HandleDeleteButtonClicked(RoutedEventArgs args)
    {
        if (args.Source is ItemDeleteButton)
        {
            OwnerForm?.DeleteFormItem(this);
            args.Handled = true;
        }
    }

    private void BindContentAppearance()
    {
        _disposables?.Dispose();
        _disposables = null;
        if (Content is not { } content || !this.IsAttachedToVisualTree())
        {
            return;
        }
        // The user supplies this input outside the template. Its supported interfaces select the relay targets.
        _disposables = new CompositeDisposable { FormSizeTypeBindingHelper.RelaySizeType(this, SizeTypeProperty, content) };
        if (content is IMotionAwareControl)
        {
            _disposables.Add(BindUtils.RelayBind(this, IsMotionEnabledProperty, content, IsMotionEnabledProperty));
        }
        if (content is IInputControlStyleVariantAware)
        {
            _disposables.Add(BindUtils.RelayBind(this, StyleVariantProperty, content, StyleVariantProperty));
        }
    }

    private void RefreshFeedback()
    {
        if (Content is not IFormItemFeedbackAware target || OwnerForm is not { } owner ||
            !IsValidateFeedbackEnabled || !this.IsAttachedToVisualTree())
        {
            ReleaseFeedback();
            return;
        }
        if (_feedback is null && FeedbackTemplate?.Build(owner) is FormValidateFeedback feedback)
        {
            _feedback = feedback;
            feedback.DataContext = owner;
            // Feedback is created by the consumer's data template and handed to a separate input control.
            _feedbackDisposable = BindUtils.RelayBind(this, ValidateStatusProperty, feedback, FormValidateFeedback.ValidateStatusProperty);
        }
        target.SetFeedbackControl(_feedback);
    }

    private void HandleLayoutUpdated(object? sender, EventArgs e)
    {
        if (_contentLayout != null)
        {
            if (FormLayout != FormLayout.Inline)
            {
                ContentPresenterMaxWidth = _contentLayout.Bounds.Width;
            }
            else
            {
                ContentPresenterMaxWidth = double.PositiveInfinity;
            }

        }

        if (_labelLayout != null)
        {
            if (Layout == FormItemLayout.Horizontal)
            {
                LabelMaxWidth = _labelLayout.Bounds.Width;
            }
            else
            {
                LabelMaxWidth = double.PositiveInfinity;
            }
        }
    }

    private void HandleMediaBreakChanged(object? sender, MediaBreakPointChangedEventArgs args)
    {
        _breakPoint = args.MediaBreakPoint;
        if (_breakPoint != null)
        {
            if (Layout == FormItemLayout.Horizontal)
            {
                ConfigureLayout();
            }
        }
    }

    private void ConfigureLabelColonVisible()
    {
        IsColonVisible = !string.IsNullOrWhiteSpace(LabelText) && IsShowColon && Layout == FormItemLayout.Horizontal;
    }

    private void ConfigureLayout()
    {
        if (_bodyLayout == null || _labelLayout == null || _contentLayout == null)
        {
            return;
        }

        _bodyLayout.RowDefinitions.Clear();
        _bodyLayout.ColumnDefinitions.Clear();
        if (!IsHideItemLabel)
        {
            if (Layout == FormItemLayout.Horizontal)
            {
                _bodyLayout.ColumnDefinitions.Add(new ColumnDefinition(GetGridLengthForMediaBreak(_breakPoint ?? MediaBreakPoint.Large,
                    LabelColInfo ?? new MediaBreakGridLength(new GridLength(1, GridUnitType.Star)))));
                _bodyLayout.ColumnDefinitions.Add(new ColumnDefinition(GetGridLengthForMediaBreak(_breakPoint ?? MediaBreakPoint.Large,
                    WrapperColInfo ?? new MediaBreakGridLength(new GridLength(3, GridUnitType.Star)))));
                _bodyLayout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                Grid.SetRow(_labelLayout, 0);
                Grid.SetRow(_contentLayout, 0);
                Grid.SetColumn(_labelLayout, 0);
                Grid.SetColumn(_contentLayout, 1);
            }
            else if (Layout == FormItemLayout.Vertical)
            {
                _bodyLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                _bodyLayout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                _bodyLayout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                Grid.SetRow(_labelLayout, 0);
                Grid.SetRow(_contentLayout, 1);
                Grid.SetColumn(_labelLayout, 0);
                Grid.SetColumn(_contentLayout, 0);
            }
        }
        else
        {
            _bodyLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            _bodyLayout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(_contentLayout, 0);
            Grid.SetColumn(_contentLayout, 0);
        }

    }

    private static GridLength GetGridLengthForMediaBreak(MediaBreakPoint breakPoint, MediaBreakGridLength info) => breakPoint switch
    {
        MediaBreakPoint.ExtraSmall => info.ExtraSmall,
        MediaBreakPoint.Small => info.Small,
        MediaBreakPoint.Medium => info.Medium,
        MediaBreakPoint.Large => info.Large,
        MediaBreakPoint.ExtraLarge => info.ExtraLarge,
        MediaBreakPoint.ExtraExtraLarge or MediaBreakPoint.ExtraExtraExtraLarge => info.ExtraExtraLarge,
        _ => GridLength.Auto
    };

    private void BuildMessageItems()
    {
        if (_extraInfoLayout is not { } layout)
        {
            return;
        }

        var requiredCount = (ValidateErrorMessages?.Count ?? 0) + (ValidateWarningMessages?.Count ?? 0);
        for (var index = _messageItems.Count - 1; index >= requiredCount; index--)
        {
            layout.Children.Remove(_messageItems[index]);
            _messageItems.RemoveAt(index);
        }
        var position = 0;
        SynchronizeMessages(ValidateErrorMessages, ErrorMessageForeground, layout, ref position);
        SynchronizeMessages(ValidateWarningMessages, WarningMessageForeground, layout, ref position);
    }

    private void SynchronizeMessages(IList<string>? messages, IBrush? foreground, StackPanel layout, ref int position)
    {
        if (messages is null)
        {
            return;
        }
        foreach (var message in messages)
        {
            Avalonia.Controls.TextBlock item;
            if (position < _messageItems.Count && ReferenceEquals(_messageItems[position].Parent, layout))
            {
                item = _messageItems[position];
            }
            else
            {
                item = new Avalonia.Controls.TextBlock();
                item.Classes.Add(FormItemSemanticParts.HelpItemClass);
                var insertIndex = _helpText is not null ? layout.Children.IndexOf(_helpText) : -1;
                layout.Children.Insert(insertIndex < 0 ? layout.Children.Count : insertIndex, item);
                if (position < _messageItems.Count)
                {
                    _messageItems[position] = item;
                }
                else
                {
                    _messageItems.Add(item);
                }
            }

            item.Text = message;
            // Template priority: Semantic Part styles on the help item and user values keep precedence.
            item.SetValue(Avalonia.Controls.TextBlock.ForegroundProperty, foreground, BindingPriority.Template);
            position++;
        }
    }

    private void ReleaseFeedback()
    {
        if (_feedback is not null)
        {
            (Content as IFormItemFeedbackAware)?.SetFeedbackControl(null);
            _feedback.DataContext = null;
        }
        _feedbackDisposable?.Dispose();
        _feedbackDisposable = null;
        _feedback           = null;
    }
}

/// <summary>
/// A <see cref="FormItem" /> that holds the action buttons of a form, such as submit and reset.
/// It accepts any content without an <see cref="IFormItemAware" /> implementation, and it is no value item by
/// default, so the owner form does not judge its validity.
/// </summary>
public class FormActionsItem : FormItem
{
    static FormActionsItem()
    {
        IsValidateContentTypeProperty.OverrideDefaultValue<FormActionsItem>(false);
        IsValueItemProperty.OverrideDefaultValue<FormActionsItem>(false);
    }

}
