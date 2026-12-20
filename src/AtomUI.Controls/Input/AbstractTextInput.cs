using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace AtomUI.Controls;

using AvaloniaTextBox = Avalonia.Controls.TextBox;
using AvaloniaButton = Avalonia.Controls.Button;

/// <summary>
/// Shared editing and validation behavior for AtomUI text inputs.
/// </summary>
public abstract partial class AbstractTextInput : AvaloniaTextBox,
                                           IMotionAwareControl,
                                           IFormItemAware,
                                           IFormItemFeedbackAware,
                                           IInputControlStatusAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<AbstractTextInput>();

    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsClearButtonEnabled));

    /// <summary>
    /// Identifies the <see cref="IsRevealButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRevealButtonEnabledProperty =
        AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsRevealButtonEnabled));

    /// <summary>
    /// Identifies the <see cref="IsShowCount" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowCountProperty =
        AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsShowCount));

    /// <summary>
    /// Identifies the <see cref="ClearIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ClearIconProperty =
        AvaloniaProperty.Register<AbstractTextInput, PathIcon?>(nameof(ClearIcon));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractTextInput>();

    /// <summary>
    /// Identifies the <see cref="IsPlaceholderTextVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractTextInput, bool> IsPlaceholderTextVisibleProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, bool>(
            nameof(IsPlaceholderTextVisible),
            o => o.IsPlaceholderTextVisible,
            (o, value) => o.IsPlaceholderTextVisible = value);

    /// <summary>
    /// Identifies the read-only <see cref="EffectiveMaxLength" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractTextInput, int> EffectiveMaxLengthProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, int>(nameof(EffectiveMaxLength), input => input.EffectiveMaxLength);

    /// <summary>
    /// Identifies the <see cref="AbstractTextInput.TextLengthMode" /> property.
    /// </summary>
    public static readonly StyledProperty<TextLengthMode> TextLengthModeProperty =
        AvaloniaProperty.Register<AbstractTextInput, TextLengthMode>(nameof(TextLengthMode));

    /// <summary>
    /// Identifies the <see cref="IsClearButtonOnlyWhenFocused" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonOnlyWhenFocusedProperty =
        AvaloniaProperty.Register<AbstractTextInput, bool>(nameof(IsClearButtonOnlyWhenFocused));

    /// <summary>
    /// Identifies the <see cref="IsComposing" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractTextInput, bool> IsComposingProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, bool>(nameof(IsComposing), input => input.IsComposing);

    /// <summary>
    /// Validation state of the input frame: <see cref="InputControlStatus.Warning" /> or
    /// <see cref="InputControlStatus.Error" /> paints the frame in that state, and
    /// <see cref="InputControlStatus.Default" /> leaves it neutral. Data validation errors and an error reported by
    /// the form take precedence and force the error state; a warning reported by the form forces the warning state.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> lets a clear button appear in the input. The default is <see langword="false" />.
    /// The button is visible only while <see cref="CanClearText" /> is true and any focus requirement set by
    /// <see cref="IsClearButtonOnlyWhenFocused" /> is satisfied. Clicking it calls <see cref="Clear" /> and
    /// raises <see cref="Cleared" />. Disabling the button leaves <see cref="Clear" /> available.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows the reveal button of the theme, which toggles <c>RevealPassword</c> with its
    /// checked state. The default is <see langword="false" />. Removing the button leaves <c>RevealPassword</c>
    /// unchanged. Themes without a reveal button ignore the value.
    /// </summary>
    public bool IsRevealButtonEnabled
    {
        get => GetValue(IsRevealButtonEnabledProperty);
        set => SetValue(IsRevealButtonEnabledProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows a counter with the length of the text and <see cref="EffectiveMaxLength" />,
    /// separated by a slash. The length is measured in the unit selected by <see cref="TextLengthMode" />.
    /// </summary>
    public bool IsShowCount
    {
        get => GetValue(IsShowCountProperty);
        set => SetValue(IsShowCountProperty, value);
    }

    /// <summary>
    /// Icon of the clear button. While <see cref="IsClearButtonEnabled" /> is <see langword="true" />, a
    /// <see langword="null" /> value lets the button supply its own default icon.
    /// </summary>
    public PathIcon? ClearIcon
    {
        get => GetValue(ClearIconProperty);
        set => SetValue(ClearIconProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> enables the animated state transitions of the input frame, the clear button and the
    /// reveal button. When the value is not set, the theme supplies it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private bool _isPlaceholderTextVisible = true;

    /// <summary>
    /// Whether the placeholder text of the theme is visible; the themes bind the visibility of the placeholder to
    /// it. The control sets it to <see langword="true" /> while the text and the pre-edit text of the input method
    /// are both empty, and to <see langword="false" /> otherwise. The initial value is <see langword="true" />.
    /// </summary>
    public bool IsPlaceholderTextVisible
    {
        get => _isPlaceholderTextVisible;
        private set => SetAndRaise(IsPlaceholderTextVisibleProperty, ref _isPlaceholderTextVisible, value);
    }

    /// <summary>
    /// The limit in the selected length unit. Zero allows text of any length.
    /// </summary>
    /// <remarks>
    /// Set the inherited <see cref="TextBox.MaxLengthProperty" /> to supply a limit. Its native
    /// UTF-16 clipping value stays at zero. Observe <see cref="EffectiveMaxLength" /> for changes.
    /// </remarks>
    public new int MaxLength
    {
        get => EffectiveMaxLength;
        set => base.MaxLength = value;
    }

    private int _effectiveMaxLength;

    /// <summary>
    /// The limit supplied by the winning MaxLength setter or binding, before native UTF-16 clipping.
    /// Bind to this property when reading the input's limit.
    /// </summary>
    public int EffectiveMaxLength
    {
        get => _effectiveMaxLength;
        private set => SetAndRaise(EffectiveMaxLengthProperty, ref _effectiveMaxLength, value);
    }

    /// <summary>
    /// Selects the unit in which <see cref="MaxLength" /> and the counter of <see cref="IsShowCount" /> are measured:
    /// UTF-16 code units (the default) or text elements. Switching to <see cref="TextLengthMode.TextElement" /> cuts
    /// existing text that is longer than <see cref="MaxLength" />.
    /// </summary>
    public TextLengthMode TextLengthMode
    {
        get => GetValue(TextLengthModeProperty);
        set => SetValue(TextLengthModeProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows the clear button only while the input has keyboard focus. The default is
    /// <see langword="false" />, which shows it whenever the text can be cleared.
    /// </summary>
    public bool IsClearButtonOnlyWhenFocused
    {
        get => GetValue(IsClearButtonOnlyWhenFocusedProperty);
        set => SetValue(IsClearButtonOnlyWhenFocusedProperty, value);
    }

    private bool _isComposing;

    /// <summary>
    /// Whether an input method composition is in progress, that is, the input shows uncommitted pre-edit text.
    /// While composing, the Enter key does not raise <see cref="EnterPressed" /> and text changes are not reported to
    /// the form system.
    /// </summary>
    public bool IsComposing => _isComposing;

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="EnterPressed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> EnterPressedEvent =
        RoutedEvent.Register<AbstractTextInput, RoutedEventArgs>(nameof(EnterPressed), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="Cleared" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClearedEvent =
        RoutedEvent.Register<AbstractTextInput, RoutedEventArgs>(nameof(Cleared), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when the Enter key is pressed in the input, the key event is not handled yet and no input method
    /// composition is in progress. Handle the event to consume the key, so that the text box base class does not
    /// receive it. When the event is not handled, <see cref="OnEnterPressedUnhandled" /> is called, and the key
    /// goes on to the base class unless that method marks the key event handled.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? EnterPressed
    {
        add => AddHandler(EnterPressedEvent, value);
        remove => RemoveHandler(EnterPressedEvent, value);
    }

    /// <summary>
    /// Raised after the text was cleared through <see cref="Clear" />, which the clear button calls.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Cleared
    {
        add => AddHandler(ClearedEvent, value);
        remove => RemoveHandler(ClearedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<AbstractTextInput, bool> IsEffectiveShowClearButtonProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, bool>(
            nameof(IsEffectiveShowClearButton),
            o => o.IsEffectiveShowClearButton,
            (o, value) => o.IsEffectiveShowClearButton = value);

    internal static readonly DirectProperty<AbstractTextInput, string?> CountTextProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, string?>(
            nameof(CountText),
            o => o.CountText,
            (o, value) => o.CountText = value);

    internal static readonly StyledProperty<FormValidateFeedback?> FormFeedbackProperty =
        AvaloniaProperty.Register<AbstractTextInput, FormValidateFeedback?>(nameof(FormFeedback));

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<AbstractTextInput>();

    internal static readonly DirectProperty<AbstractTextInput, InputControlStatus> EffectiveStatusProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, InputControlStatus>(
            nameof(EffectiveStatus),
            o => o.EffectiveStatus);

    internal static readonly DirectProperty<AbstractTextInput, bool> IsFormFeedbackVisibleProperty =
        AvaloniaProperty.RegisterDirect<AbstractTextInput, bool>(
            nameof(IsFormFeedbackVisible),
            o => o.IsFormFeedbackVisible,
            (o, value) => o.IsFormFeedbackVisible = value);

    private bool _isEffectiveShowClearButton;

    internal bool IsEffectiveShowClearButton
    {
        get => _isEffectiveShowClearButton;
        private set => SetAndRaise(IsEffectiveShowClearButtonProperty, ref _isEffectiveShowClearButton, value);
    }

    private string? _countText;

    internal string? CountText
    {
        get => _countText;
        private set => SetAndRaise(CountTextProperty, ref _countText, value);
    }

    /// <summary>
    /// The feedback control that shows the validation messages of the form item that owns this input; the theme
    /// presents it as content of the feedback area. The form system assigns it through
    /// <see cref="NotifySetFeedBackControl" />; <see langword="null" />, the default, shows no feedback. While the
    /// input is in a logical tree, the validation status of the control is observed to update
    /// <see cref="IsFormFeedbackVisible" />.
    /// </summary>
    internal FormValidateFeedback? FormFeedback
    {
        get => GetValue(FormFeedbackProperty);
        private set => SetCurrentValue(FormFeedbackProperty, value);
    }

    /// <summary>
    /// The validation status that the hosting form item reports for this input; the form system assigns it through
    /// <see cref="NotifyValidateStatus" />, and <see cref="FormValidateStatus.Default" /> means that nothing is
    /// reported. The themes pass it to a template part. Together with <see cref="Status" /> it decides the state of
    /// the input frame, as described there.
    /// </summary>
    internal FormValidateStatus FormStatus
    {
        get => GetValue(FormStatusProperty);
        private set => SetCurrentValue(FormStatusProperty, value);
    }

    private InputControlStatus _effectiveStatus;

    /// <summary>
    /// The status the input frame shows, resolved from <see cref="Status" />, <see cref="FormStatus" /> and the data
    /// validation errors by the same rule as the frame. The themes select on it to color the text, so text and frame
    /// cannot disagree.
    /// </summary>
    internal InputControlStatus EffectiveStatus
    {
        get => _effectiveStatus;
        private set => SetAndRaise(EffectiveStatusProperty, ref _effectiveStatus, value);
    }

    private bool _isFormFeedbackVisible;

    /// <summary>
    /// Whether the feedback area of the theme is visible; the theme binds the visibility of the feedback presenter
    /// to it. The control sets it to <see langword="true" /> while <see cref="FormFeedback" /> reports a status
    /// other than <see cref="FormValidateStatus.Default" />, and to <see langword="false" /> while there is no
    /// feedback control or the input is not in a logical tree.
    /// </summary>
    internal bool IsFormFeedbackVisible
    {
        get => _isFormFeedbackVisible;
        private set => SetAndRaise(IsFormFeedbackVisibleProperty, ref _isFormFeedbackVisible, value);
    }

    #endregion

    #region 内部协作 API

    internal void UnsetClearButton(AvaloniaButton button)
    {
        if (ReferenceEquals(button, _clearButton))
        {
            SetClearButton(null);
        }
    }

    internal void SetClearButton(AvaloniaButton? button)
    {
        if (ReferenceEquals(button, _clearButton))
        {
            return;
        }
        if (_clearButton is not null)
        {
            _clearButton.Click -= HandleClearButtonClicked;
        }
        _clearButton = button;
        if (_clearButton is not null)
        {
            _clearButton.Click += HandleClearButtonClicked;
        }
    }

    internal virtual void ReleaseTemplateResources()
    {
        SetClearButton(null);
        _nativeProposal = null;
        _awaitingNativeCaret = false;
        if (_textPresenter is not null)
        {
            _textPresenter.PropertyChanged -= OnPresenterPropertyChanged;
            _textPresenter = null;
            UpdatePreeditState();
        }
    }

    #endregion

    private AvaloniaButton? _clearButton;
    private TextPresenter? _textPresenter;
    private IDisposable? _feedbackStatusSubscription;
    private EventHandler? _formValueChanged;
    private string? _lastFormValue;
    private bool _formNotificationQueued;

    private bool _isResettingComposition;
    private BindingExpressionBase? _pendingSourceUpdate;
    private string? _nativeProposal;
    private int _acceptedCaret;
    private int _proposedCaret;
    private bool _awaitingNativeCaret;

    static AbstractTextInput()
    {
        // TextBox clips UTF-16 before it calls CoerceText. Resolve every limit through the one
        // inherited property, then apply the budget in the editor, including for native paste.
        MaxLengthProperty.OverrideMetadata<AbstractTextInput>(
            new StyledPropertyMetadata<int>(coerce: static (owner, limit) =>
            {
                ((AbstractTextInput)owner).EffectiveMaxLength = Math.Max(0, limit);
                return 0;
            }));

        var coerceCaret = CaretIndexProperty.GetMetadata(typeof(TextBox)).CoerceValue!;
        CaretIndexProperty.OverrideMetadata<AbstractTextInput>(
            new StyledPropertyMetadata<int>(coerce: (owner, index) =>
            {
                var input = (AbstractTextInput)owner;
                if (input._awaitingNativeCaret && index == input._proposedCaret)
                {
                    input._awaitingNativeCaret = false;
                    input._nativeProposal = null;
                    index = input._acceptedCaret;
                    if (input.CaretIndex == index)
                    {
                        input._textPresenter?.MoveCaretToTextPosition(index);
                    }
                }
                return coerceCaret(owner, index);
            }));
    }

    /// <summary>
    /// The <c>PART_TextPresenter</c> part of the current template, or <see langword="null" /> while no such part is
    /// attached.
    /// </summary>
    protected TextPresenter? InputTextPresenter => _textPresenter;

    /// <summary>
    /// Whether the text can be cleared in the current state: the input is not read-only, the text is not empty and,
    /// for multi-line input, <see cref="AllowsClearForMultilineInput" /> is <see langword="true" />. Together with
    /// <see cref="IsClearButtonEnabled" /> and <see cref="IsClearButtonOnlyWhenFocused" /> it decides whether the clear
    /// button is visible.
    /// </summary>
    protected virtual bool CanClearText =>
        !IsReadOnly && !string.IsNullOrEmpty(Text) && (!AcceptsReturn || AllowsClearForMultilineInput);

    /// <summary>
    /// Allows multiline text controls to opt into the same clear semantics as
    /// single-line controls without making the shared layer depend on a concrete type.
    /// </summary>
    protected virtual bool AllowsClearForMultilineInput => false;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        var property = change.Property;
        if (property == TextProperty)
        {
            ConfigureEffectiveShowClearButton();
            ConfigurePlaceholderTextVisibility();
            UpdateCount();
            QueueFormNotification();
        }
        else if (property == AcceptsReturnProperty || property == IsReadOnlyProperty ||
                 property == IsClearButtonEnabledProperty || property == IsClearButtonOnlyWhenFocusedProperty ||
                 property == IsKeyboardFocusWithinProperty)
        {
            ConfigureEffectiveShowClearButton();
        }
        else if (property == TextLengthModeProperty || property == EffectiveMaxLengthProperty)
        {
            ApplyLengthLimit();
        }
        else if (property == IsShowCountProperty)
        {
            UpdateCount();
        }
        else if (property == FormFeedbackProperty)
        {
            ConfigureFormFeedbackSubscription();
        }
        else if (property == StatusProperty || property == FormStatusProperty ||
                 property == DataValidationErrors.HasErrorsProperty || property == DataValidationErrors.ErrorsProperty)
        {
            UpdateEffectiveStatus();
        }
    }

    /// <summary>
    /// Resolves <c>PART_ClearButton</c> and <c>PART_TextPresenter</c>, subscribes to pre-edit changes and refreshes
    /// the visibility of the clear button and of the placeholder and the validation state. An override
    /// must call the base method, otherwise the clear button and the input method state do not work.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (e.NameScope.Find<AvaloniaButton>("PART_ClearButton") is { } clearButton)
        {
            SetClearButton(clearButton);
        }
        _textPresenter = e.NameScope.Get<TextPresenter>("PART_TextPresenter");
        _textPresenter.PropertyChanged += OnPresenterPropertyChanged;
        UpdatePreeditState();
        ConfigureEffectiveShowClearButton();
        ConfigurePlaceholderTextVisibility();
        UpdateEffectiveStatus();
    }

    /// <summary>
    /// Starts observing the validation status of the assigned form feedback control. An override must call the base
    /// method, otherwise the feedback is never shown.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ConfigureFormFeedbackSubscription();
    }

    /// <summary>
    /// Stops observing the validation status of the form feedback control. An override must call the base method to
    /// release the subscription.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _nativeProposal = null;
        _awaitingNativeCaret = false;
        base.OnDetachedFromLogicalTree(e);
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
        IsFormFeedbackVisible = false;
    }

    /// <summary>
    /// Returns how focus moves back to the input after its clear button was clicked. The base implementation returns
    /// <see langword="null" />, which leaves the focus where it is.
    /// </summary>
    /// <param name="button">
    /// The clear button that was clicked.
    /// </param>
    /// <returns>
    /// The navigation method used to focus the input, or <see langword="null" /> to leave the focus unchanged.
    /// </returns>
    protected virtual NavigationMethod? GetClearButtonFocusReturnMethod(AvaloniaButton? button) => null;

    /// <summary>
    /// Called when the clear button of the input was clicked. The base implementation calls <see cref="Clear" />.
    /// </summary>
    protected virtual void NotifyClearButtonClicked() => Clear();

    /// <summary>
    /// Applies a value assigned by the form system. The default sets <see cref="TextBox.Text" /> with
    /// <c>SetCurrentValue</c>, so a binding on <see cref="TextBox.Text" /> is kept.
    /// </summary>
    /// <param name="value">
    /// The text to assign, or <see langword="null" />.
    /// </param>
    protected virtual void NotifySetFormValue(string? value) => SetCurrentValue(TextProperty, value);

    /// <summary>
    /// Returns the value reported to the form system.
    /// </summary>
    /// <returns>
    /// The current <see cref="TextBox.Text" />.
    /// </returns>
    protected virtual string? NotifyGetFormValue() => Text;

    /// <summary>
    /// Resets the value on behalf of the form system. The default sets <see cref="TextBox.Text" /> to
    /// <see langword="null" /> with <c>SetCurrentValue</c>.
    /// </summary>
    protected virtual void NotifyClearFormValue() => SetCurrentValue(TextProperty, null);

    /// <summary>
    /// Called when the form system reports a new validation status. The default stores a status that differs in
    /// <c>FormStatus</c>, which lets the input frame follow the form. An override must call the base method to keep
    /// that behavior.
    /// </summary>
    /// <param name="status">
    /// The validation status reported by the form system.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
        if (FormStatus != status)
        {
            SetCurrentValue(FormStatusProperty, status);
        }
    }

    /// <summary>
    /// Called by the form system to assign the control that shows validation messages. The default stores a control
    /// that differs from the current one in <c>FormFeedback</c>. An override must call the base method, otherwise the
    /// feedback is never shown.
    /// </summary>
    /// <param name="value">
    /// The feedback control, or <see langword="null" /> to show none.
    /// </param>
    protected virtual void NotifySetFeedBackControl(FormValidateFeedback? value)
    {
        if (!ReferenceEquals(FormFeedback, value))
        {
            SetCurrentValue(FormFeedbackProperty, value);
        }
    }

    #region 实现 FormItem 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add
        {
            if (_formValueChanged is null)
            {
                _lastFormValue = Text;
            }
            _formValueChanged += value;
        }
        remove
        {
            _formValueChanged -= value;
            if (_formValueChanged is null)
            {
                _lastFormValue = null;
            }
        }
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value?.ToString());

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();

    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();

    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    void IFormItemFeedbackAware.SetFeedbackControl(FormValidateFeedback? value) => NotifySetFeedBackControl(value);

    #endregion

    private void QueueFormNotification()
    {
        if (_formValueChanged is null || IsComposing || _formNotificationQueued || Text == _lastFormValue)
        {
            return;
        }
        _formNotificationQueued = true;
        Dispatcher.UIThread.Post(NotifyFormValueChanged);
    }

    private void NotifyFormValueChanged()
    {
        _formNotificationQueued = false;
        if (_formValueChanged is not null && !IsComposing && Text != _lastFormValue)
        {
            _lastFormValue = Text;
            _formValueChanged.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnPresenterPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TemplatedParentProperty && e.NewValue is null)
        {
            // The property can switch back to the same template before layout. Only a removed
            // presenter proves that Avalonia actually discarded the current visual tree.
            ReleaseTemplateResources();
            if (Template is null)
            {
                // TextBox requires a presenter and only disconnects its old IME client and
                // scroll viewer in OnApplyTemplate, which Avalonia skips for an empty template.
                var scope = new NameScope();
                scope.Register("PART_TextPresenter", new TextPresenter { CaretBlinkInterval = TimeSpan.Zero });
                base.OnApplyTemplate(new TemplateAppliedEventArgs(scope));
            }
        }
        else if (e.Property == TextPresenter.PreeditTextProperty)
        {
            UpdatePreeditState();
        }
        else if (e.Property == TextPresenter.TextProperty && _nativeProposal is not null &&
                 ReferenceEquals(e.NewValue, _nativeProposal) && _textPresenter is not null)
        {
            _textPresenter.SetCurrentValue(TextPresenter.TextProperty, Text);
            // The built-in selection reset also coerces the caret before it writes the proposed text.
            _awaitingNativeCaret = true;
        }
    }

    private void UpdateEffectiveStatus()
    {
        EffectiveStatus = InputControlState.ResolveEffectiveStatus(this, Status, FormStatus);
        PseudoClasses.Set(StdPseudoClass.Warning, EffectiveStatus == InputControlStatus.Warning);
    }

    private void UpdateCount()
    {
        CountText = IsShowCount ? $"{GetTextLength(Text)} / {MaxLength}" : null;
    }

    private void ConfigureEffectiveShowClearButton()
    {
        IsEffectiveShowClearButton = IsClearButtonEnabled && CanClearText &&
                                     (!IsClearButtonOnlyWhenFocused || IsKeyboardFocusWithin);
    }

    private void ConfigurePlaceholderTextVisibility()
    {
        IsPlaceholderTextVisible = string.IsNullOrEmpty(Text) && string.IsNullOrEmpty(_textPresenter?.PreeditText);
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

        _feedbackStatusSubscription = FormFeedback?.GetObservable(FormValidateFeedback.ValidateStatusProperty)
            .Subscribe(status => IsFormFeedbackVisible = status != FormValidateStatus.Default);
        if (FormFeedback is null)
        {
            IsFormFeedbackVisible = false;
        }
    }

    private void HandleClearButtonClicked(object? sender, RoutedEventArgs args)
    {
        if (!IsEffectivelyEnabled || !IsEffectiveShowClearButton)
        {
            return;
        }
        // Where the clear button is a tab stop (TextArea, Mentions), focus returns to the input, as in Ant Design;
        // the button hides once the text is gone.
        var focusReturnMethod = GetClearButtonFocusReturnMethod(sender as AvaloniaButton);
        NotifyClearButtonClicked();
        if (focusReturnMethod is { } navigationMethod)
        {
            Focus(navigationMethod);
        }
    }
}
