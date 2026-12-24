using AtomUI.Reflection;
using Avalonia.VisualTree;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Automation;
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
    /// Identifies the <see cref="IsLabelVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLabelVisibleProperty =
        Form.IsLabelVisibleProperty.AddOwner<FormItem>();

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
    /// Gets or sets whether to show the label. The default follows the form, or is <see langword="true" />
    /// without a form. A hidden, empty or whitespace-only label reserves no row or column.
    /// </summary>
    public bool IsLabelVisible
    {
        get => GetValue(IsLabelVisibleProperty);
        set => SetValue(IsLabelVisibleProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<FormItem, Form?> OwnerFormProperty =
        AvaloniaProperty.RegisterDirect<FormItem, Form?>(nameof(OwnerForm), item => item.OwnerForm);

    internal static readonly StyledProperty<bool> IsColonVisibleProperty =
        Form.IsColonVisibleProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<FormItem>();

    internal static readonly DirectProperty<FormItem, bool> IsEffectiveLabelVisibleProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsEffectiveLabelVisible), o => o.IsEffectiveLabelVisible);

    internal static readonly DirectProperty<FormItem, bool> IsEffectiveColonVisibleProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsEffectiveColonVisible),
            o => o.IsEffectiveColonVisible,
            (o, v) => o.IsEffectiveColonVisible = v);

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

    internal static readonly DirectProperty<FormItem, bool> IsCustomRequireMarkSetProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsCustomRequireMarkSet),
            o => o.IsCustomRequireMarkSet,
            (o, v) => o.IsCustomRequireMarkSet = v);

    internal static readonly DirectProperty<FormItem, bool> IsCustomOptionalMarkSetProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(
            nameof(IsCustomOptionalMarkSet),
            o => o.IsCustomOptionalMarkSet,
            (o, v) => o.IsCustomOptionalMarkSet = v);

    internal static readonly StyledProperty<IBrush?> ErrorMessageForegroundProperty =
        Form.ErrorMessageForegroundProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<IBrush?> WarningMessageForegroundProperty =
        Form.WarningMessageForegroundProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<IDataTemplate?> FeedbackTemplateProperty =
        Form.FeedbackTemplateProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<bool> IsDeleteButtonVisibleProperty =
        Form.IsDeleteButtonVisibleProperty.AddOwner<FormItem>();

    internal static readonly StyledProperty<bool> IsEffectiveDeleteButtonVisibleProperty =
        AvaloniaProperty.Register<FormItem, bool>(nameof(IsEffectiveDeleteButtonVisible));

    internal new Form? OwnerForm => base.OwnerForm as Form;

    internal bool IsColonVisible
    {
        get => GetValue(IsColonVisibleProperty);
        set => SetValue(IsColonVisibleProperty, value);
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

    private bool _isEffectiveLabelVisible;

    internal bool IsEffectiveLabelVisible
    {
        get => _isEffectiveLabelVisible;
        private set => SetAndRaise(IsEffectiveLabelVisibleProperty, ref _isEffectiveLabelVisible, value);
    }

    private bool _isEffectiveColonVisible;

    internal bool IsEffectiveColonVisible
    {
        get => _isEffectiveColonVisible;
        set => SetAndRaise(IsEffectiveColonVisibleProperty, ref _isEffectiveColonVisible, value);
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

    private bool _isCustomRequireMarkSet;

    internal bool IsCustomRequireMarkSet
    {
        get => _isCustomRequireMarkSet;
        set => SetAndRaise(IsCustomRequireMarkSetProperty, ref _isCustomRequireMarkSet, value);
    }

    private bool _isCustomOptionalMarkSet;

    internal bool IsCustomOptionalMarkSet
    {
        get => _isCustomOptionalMarkSet;
        set => SetAndRaise(IsCustomOptionalMarkSetProperty, ref _isCustomOptionalMarkSet, value);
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

    internal bool IsDeleteButtonVisible
    {
        get => GetValue(IsDeleteButtonVisibleProperty);
        set => SetValue(IsDeleteButtonVisibleProperty, value);
    }

    internal bool IsEffectiveDeleteButtonVisible
    {
        get => GetValue(IsEffectiveDeleteButtonVisibleProperty);
        set => SetValue(IsEffectiveDeleteButtonVisibleProperty, value);
    }

    #endregion

    private Grid? _bodyLayout;

    private Panel? _contentLayout;

    private StackPanel? _extraInfoLayout;

    private Avalonia.Controls.TextBlock? _helpText;

    private readonly List<Avalonia.Controls.TextBlock> _messageItems = new();

    private IDisposable? _contentBindings;
    private Control? _automationLabel;
    private IDisposable? _fieldLabel;
    private IDisposable? _fieldDescription;

    private FormValidateFeedback? _feedback;

    private IDisposable? _feedbackDisposable;

    private PathIcon? _defaultTooltipIcon;

    private IMediaBreakAwareControl? _mediaOwner;

    static FormItem()
    {
        AffectsMeasure<FormItem>(SizeTypeProperty);
        IconButton.ClickEvent.AddClassHandler<FormItem>((formItem, args) => formItem.HandleDeleteButtonClicked(args));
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
    /// The item supplies a default size for the new content while preserving its local size or size binding.
    /// It also relays its motion flag and style variant when the content implements <see cref="IMotionAwareControl" /> or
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
        if (change.Property == HelpProperty || change.Property == LabelTextProperty ||
            change.Property == IsLabelVisibleProperty || change.Property == IsValueItemProperty)
        {
            RefreshFieldAutomation();
        }
        if (change.Property == TooltipProperty && IsInitialized)
        {
            UpdateTooltipIcon();
        }
        else if (change.Property == TooltipIconProperty && !ReferenceEquals(TooltipIcon, _defaultTooltipIcon))
        {
            _defaultTooltipIcon = null;
        }
        if (change.Property == IsColonVisibleProperty ||
            change.Property == IsLabelVisibleProperty ||
            change.Property == LabelTextProperty ||
            change.Property == LayoutProperty)
        {
            UpdateLabelVisibility();
        }

        if (change.Property == LayoutProperty ||
            change.Property == LabelColInfoProperty ||
            change.Property == WrapperColInfoProperty ||
            change.Property == LabelTextProperty ||
            change.Property == IsLabelVisibleProperty)
        {
            ConfigureLayout();
        }

        if (change.Property == CustomRequireMarkProperty)
        {
            IsCustomRequireMarkSet = CustomRequireMark != null;
        }
        else if (change.Property == CustomOptionalMarkProperty)
        {
            IsCustomOptionalMarkSet = CustomOptionalMark != null;
        }
        else if (change.Property == ErrorMessageForegroundProperty ||
                 change.Property == WarningMessageForegroundProperty)
        {
            BuildMessageItems();
        }

        if (change.Property == FeedbackTemplateProperty ||
            change.Property == IsValueItemProperty ||
            change.Property == IsValidateFeedbackEnabledProperty)
        {
            ReleaseFeedback();
            RefreshFeedback();
        }
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is not null)
        {
            ReleaseFieldAutomation();
            _automationLabel = null;
            _messageItems.Clear();
            _bodyLayout = null;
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
        _automationLabel = e.NameScope.Find<Control>("PART_Label");
        RefreshFieldAutomation();
        _bodyLayout      = e.NameScope.Find<Grid>("PART_BodyLayout");
        _contentLayout   = e.NameScope.Find<Panel>("PART_ContentLayout");
        _extraInfoLayout = e.NameScope.Find<StackPanel>("ExtraInfoLayout");
        _helpText        = e.NameScope.Find<Avalonia.Controls.TextBlock>("HelpText");
        UpdateLabelVisibility();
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
            mediaOwner.MediaBreakPointChanged += HandleMediaBreakChanged;
        }
        ConfigureLayout();
    }

    /// <summary>
    /// Ends the subscription to the media breakpoint of the owner when the item leaves the visual tree.
    /// </summary>
    /// <remarks>
    /// An override must call the base member.
    /// </remarks>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseFieldAutomation();
        PseudoClasses.Set(":detached", true);
        _contentBindings?.Dispose();
        _contentBindings = null;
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
        RefreshFieldAutomation();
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

    private void ReleaseFieldAutomation()
    {
        _fieldLabel?.Dispose();
        _fieldLabel = null;
        _fieldDescription?.Dispose();
        _fieldDescription = null;
    }

    private void RefreshFieldAutomation()
    {
        ReleaseFieldAutomation();
        if (!IsValueItem || Content is not { } field || !this.IsAttachedToVisualTree())
        {
            return;
        }

        // The field is caller content outside the template. Scoped setters leave its own label
        // and help bindings intact and retire with the current template or field.
        if (_automationLabel is not null && IsLabelVisible && !string.IsNullOrWhiteSpace(LabelText))
        {
            _fieldLabel = field.SetValue(AutomationProperties.LabeledByProperty, _automationLabel, BindingPriority.Template);
        }
        var messages = new List<string>();
        if (!string.IsNullOrWhiteSpace(Help))
        {
            messages.Add(Help);
        }
        if (ValidateWarningMessages is { } warnings)
        {
            messages.AddRange(warnings);
        }
        if (ValidateErrorMessages is { } errors)
        {
            messages.AddRange(errors);
        }
        if (messages.Count > 0)
        {
            _fieldDescription = field.SetValue(AutomationProperties.ItemStatusProperty,
                string.Join(" ", messages.Distinct()), BindingPriority.Template);
        }
    }

    private void BindContentAppearance()
    {
        RefreshFieldAutomation();
        _contentBindings?.Dispose();
        _contentBindings = null;
        if (Content is not { } content || !this.IsAttachedToVisualTree())
        {
            return;
        }
        _contentBindings = FormContentBinding.Bind(this, content);
    }

    private void RefreshFeedback()
    {
        if (!IsValueItem || Content is not IFormItemFeedbackAware target || OwnerForm is not { } owner ||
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

    private void HandleMediaBreakChanged(object? sender, MediaBreakPointChangedEventArgs args)
    {
        if (IsEffectiveLabelVisible && Layout == FormItemLayout.Horizontal)
        {
            ConfigureLayout();
        }
    }

    private void UpdateLabelVisibility()
    {
        IsEffectiveLabelVisible = IsLabelVisible && !string.IsNullOrWhiteSpace(LabelText);
        IsEffectiveColonVisible = IsEffectiveLabelVisible && IsColonVisible && Layout == FormItemLayout.Horizontal;
    }

    private void ConfigureLayout()
    {
        if (_bodyLayout == null || _contentLayout == null)
        {
            return;
        }

        var columns = _bodyLayout.ColumnDefinitions;
        var rows = _bodyLayout.RowDefinitions;
        var hasLabel = IsEffectiveLabelVisible;
        if (hasLabel && Layout == FormItemLayout.Horizontal)
        {
            var breakpoint = _mediaOwner?.MediaBreakPoint ?? MediaBreakPoint.Large;
            var label = LabelColInfo is { } labelInfo ? GetGridLengthForMediaBreak(breakpoint, labelInfo) : GridLength.Star;
            var content = WrapperColInfo is { } wrapperInfo ? GetGridLengthForMediaBreak(breakpoint, wrapperInfo) : new GridLength(3, GridUnitType.Star);
            if (columns.Count == 2 && rows.Count == 1)
            {
                columns[0].Width = label;
                columns[1].Width = content;
                return;
            }
            columns.Clear();
            rows.Clear();
            columns.Add(new ColumnDefinition(label));
            columns.Add(new ColumnDefinition(content));
            rows.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(_contentLayout, 0);
            Grid.SetColumn(_contentLayout, 1);
            return;
        }

        var contentRow = hasLabel ? 1 : 0;
        if (columns.Count == 1 && rows.Count == contentRow + 1)
        {
            return;
        }
        columns.Clear();
        rows.Clear();
        columns.Add(new ColumnDefinition(GridLength.Star));
        if (contentRow == 1)
        {
            rows.Add(new RowDefinition(GridLength.Auto));
        }
        rows.Add(new RowDefinition(hasLabel ? GridLength.Auto : GridLength.Star));
        Grid.SetRow(_contentLayout, contentRow);
        Grid.SetColumn(_contentLayout, 0);
    }

    private static GridLength GetGridLengthForMediaBreak(MediaBreakPoint breakPoint, MediaBreakGridLength info) => breakPoint switch
    {
        MediaBreakPoint.ExtraSmall => info.ExtraSmall,
        MediaBreakPoint.Small => info.Small,
        MediaBreakPoint.Medium => info.Medium,
        MediaBreakPoint.Large => info.Large,
        MediaBreakPoint.ExtraLarge => info.ExtraLarge,
        MediaBreakPoint.ExtraExtraLarge => info.ExtraExtraLarge,
        MediaBreakPoint.ExtraExtraExtraLarge => info.ExtraExtraExtraLarge,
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
