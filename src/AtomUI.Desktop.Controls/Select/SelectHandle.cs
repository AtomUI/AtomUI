using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal class SelectHandle : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsInputFocused" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsInputFocusedProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsInputFocused));

    public static readonly StyledProperty<bool> IsInputHoverProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsInputHover));

    public static readonly StyledProperty<bool> IsInputPressedProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsInputPressed));

    public static readonly StyledProperty<bool> IsFilterEnabledProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsFilterEnabled));

    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsClearButtonEnabled));

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SelectHandle>();

    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsLoading));

    public static readonly StyledProperty<bool> IsSelectionEmptyProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsSelectionEmpty), true);

    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<SelectHandle, bool>(nameof(IsDropDownOpen), false);

    public static readonly StyledProperty<PathIcon?> OpenIndicatorProperty =
        AvaloniaProperty.Register<SelectHandle, PathIcon?>(nameof(OpenIndicator));

    public static readonly StyledProperty<PathIcon?> LoadingIconProperty =
        AvaloniaProperty.Register<SelectHandle, PathIcon?>(nameof(LoadingIcon));

    public static readonly StyledProperty<IconTemplate?> FilterIndicatorTemplateProperty =
        AvaloniaProperty.Register<SelectHandle, IconTemplate?>(nameof(FilterIndicatorTemplate));

    public static readonly StyledProperty<FormValidateFeedback?> FormFeedbackProperty =
        AvaloniaProperty.Register<SelectHandle, FormValidateFeedback?>(nameof(FormFeedback));

    public static readonly DirectProperty<SelectHandle, bool> IsFormFeedbackVisibleProperty =
        AvaloniaProperty.RegisterDirect<SelectHandle, bool>(
            nameof(IsFormFeedbackVisible),
            o => o.IsFormFeedbackVisible);

    /// <summary>
    /// Gets or sets whether keyboard focus is within the owning input.
    /// </summary>
    public bool IsInputFocused
    {
        get => GetValue(IsInputFocusedProperty);
        set => SetValue(IsInputFocusedProperty, value);
    }

    public bool IsInputHover
    {
        get => GetValue(IsInputHoverProperty);
        set => SetValue(IsInputHoverProperty, value);
    }

    public bool IsInputPressed
    {
        get => GetValue(IsInputPressedProperty);
        set => SetValue(IsInputPressedProperty, value);
    }

    public bool IsFilterEnabled
    {
        get => GetValue(IsFilterEnabledProperty);
        set => SetValue(IsFilterEnabledProperty, value);
    }

    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    public bool IsSelectionEmpty
    {
        get => GetValue(IsSelectionEmptyProperty);
        set => SetValue(IsSelectionEmptyProperty, value);
    }

    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    public PathIcon? OpenIndicator
    {
        get => GetValue(OpenIndicatorProperty);
        set => SetValue(OpenIndicatorProperty, value);
    }

    public PathIcon? LoadingIcon
    {
        get => GetValue(LoadingIconProperty);
        set => SetValue(LoadingIconProperty, value);
    }

    public IconTemplate? FilterIndicatorTemplate
    {
        get => GetValue(FilterIndicatorTemplateProperty);
        set => SetValue(FilterIndicatorTemplateProperty, value);
    }

    public FormValidateFeedback? FormFeedback
    {
        get => GetValue(FormFeedbackProperty);
        set => SetValue(FormFeedbackProperty, value);
    }

    private bool _isFormFeedbackVisible;

    public bool IsFormFeedbackVisible
    {
        get => _isFormFeedbackVisible;
        private set => SetAndRaise(IsFormFeedbackVisibleProperty, ref _isFormFeedbackVisible, value);
    }
    #endregion

    #region 公共事件定义

    public static readonly RoutedEvent<RoutedEventArgs> ClearRequestedEvent =
        RoutedEvent.Register<SelectHandle, RoutedEventArgs>(nameof(ClearRequested), RoutingStrategies.Bubble);

    public event EventHandler<RoutedEventArgs>? ClearRequested
    {
        add => AddHandler(ClearRequestedEvent, value);
        remove => RemoveHandler(ClearRequestedEvent, value);
    }
    #endregion

    #region 内部属性定义

    /// <summary>
    /// Size of the indicator icon, resolved from the owning select's effective globals by the theme.
    /// </summary>
    internal static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<SelectHandle, double>(nameof(IconSize));

    internal static readonly DirectProperty<SelectHandle, PathIcon?> CurrentIndicatorIconProperty =
        AvaloniaProperty.RegisterDirect<SelectHandle, PathIcon?>(
            nameof(CurrentIndicatorIcon),
            o => o.CurrentIndicatorIcon);

    internal static readonly DirectProperty<SelectHandle, bool> IsCurrentIndicatorVisibleProperty =
        AvaloniaProperty.RegisterDirect<SelectHandle, bool>(
            nameof(IsCurrentIndicatorVisible),
            o => o.IsCurrentIndicatorVisible);

    internal double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    private PathIcon? _currentIndicatorIcon;

    internal PathIcon? CurrentIndicatorIcon
    {
        get => _currentIndicatorIcon;
        private set => SetAndRaise(CurrentIndicatorIconProperty, ref _currentIndicatorIcon, value);
    }

    private bool _isCurrentIndicatorVisible;

    internal bool IsCurrentIndicatorVisible
    {
        get => _isCurrentIndicatorVisible;
        private set => SetAndRaise(IsCurrentIndicatorVisibleProperty, ref _isCurrentIndicatorVisible, value);
    }
    #endregion

    #region 内部协作 API

    internal PathIcon? FilterIndicator => _filterIndicator;

    #endregion

    private PathIcon? _filterIndicator;
    private IconButton? _clearButton;
    private IDisposable? _feedbackStatusSubscription;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_clearButton != null)
        {
            _clearButton.Click -= HandleClearButtonClicked;
        }
        _clearButton = e.NameScope.Find<IconButton>("PART_ClearButton");
        if (_clearButton != null)
        {
            _clearButton.Click += HandleClearButtonClicked;
        }
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ConfigureFormFeedbackSubscription();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FormFeedbackProperty)
        {
            ConfigureFormFeedbackSubscription();
        }
        else if (change.Property == OpenIndicatorProperty ||
                 change.Property == LoadingIconProperty ||
                 change.Property == FilterIndicatorTemplateProperty ||
                 change.Property == IsLoadingProperty ||
                 change.Property == IsFilterEnabledProperty ||
                 change.Property == IsDropDownOpenProperty)
        {
            if (change.Property == FilterIndicatorTemplateProperty)
            {
                _filterIndicator = null;
            }
            UpdateCurrentIndicatorIcon();
        }
    }

    private void UpdateCurrentIndicatorIcon()
    {
        CurrentIndicatorIcon = IsFilterEnabled && IsDropDownOpen
            ? GetFilterIndicator()
            : IsLoading
                ? LoadingIcon
                : OpenIndicator;
        IsCurrentIndicatorVisible = CurrentIndicatorIcon is not null;
    }

    private PathIcon? GetFilterIndicator()
    {
        return _filterIndicator ??= FilterIndicatorTemplate?.Build();
    }

    private void ConfigureFormFeedbackSubscription()
    {
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
        if (!((ILogical)this).IsAttachedToLogicalTree)
        {
            IsFormFeedbackVisible = false;
            return;
        }

        if (FormFeedback is { } feedback)
        {
            _feedbackStatusSubscription = feedback.GetObservable(FormValidateFeedback.ValidateStatusProperty)
                                                  .Subscribe(status => IsFormFeedbackVisible = status != FormValidateStatus.Default);
        }
        else
        {
            IsFormFeedbackVisible = false;
        }
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
    }

    private void HandleClearButtonClicked(object? sender, RoutedEventArgs e)
    {
        var returnMethod = (sender as InputClearIconButton)?.GetFocusReturnMethod();
        var owner = this.FindAncestorOfType<AbstractSelect>();
        RaiseEvent(new RoutedEventArgs(ClearRequestedEvent, this));
        if (returnMethod is { } method && owner is { IsEffectivelyEnabled: true })
        {
            owner.Focus(method);
        }
    }
}
