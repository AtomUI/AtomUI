using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using AtomUI.Controls.Localization;
using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Logging;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Base class of one-time password inputs. It keeps the code in <see cref="Text" />, one character per cell, and
/// handles typing, deletion, navigation between cells, masking, formatting, validation status and form
/// integration. A deriving control renders the cells.
/// </summary>
public abstract class AbstractOtpInput : TemplatedControl, IInputControlStatusAware, IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Text" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<AbstractOtpInput, string?>(nameof(Text),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true,
            coerce: static (owner, value) => ((AbstractOtpInput)owner).CoerceText(value));

    /// <summary>
    /// Identifies the <see cref="Length" /> property.
    /// </summary>
    public static readonly StyledProperty<int> LengthProperty =
        AvaloniaProperty.Register<AbstractOtpInput, int>(
            nameof(Length),
            6,
            coerce: static (owner, value) => Math.Max(1, ((AbstractOtpInput)owner).NormalizeLength(value)));

    /// <summary>
    /// Identifies the <see cref="InputMode" /> property.
    /// </summary>
    public static readonly StyledProperty<OtpLineEditInputMode> InputModeProperty =
        AvaloniaProperty.Register<AbstractOtpInput, OtpLineEditInputMode>(nameof(InputMode));

    /// <summary>
    /// Identifies the <see cref="InputFormatter" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<string, string>?> InputFormatterProperty =
        AvaloniaProperty.Register<AbstractOtpInput, Func<string, string>?>(nameof(InputFormatter));

    /// <summary>
    /// Identifies the <see cref="TextFormatter" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<string, string>?> TextFormatterProperty =
        AvaloniaProperty.Register<AbstractOtpInput, Func<string, string>?>(nameof(TextFormatter));

    /// <summary>
    /// Identifies the <see cref="IsMasked" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMaskedProperty =
        AvaloniaProperty.Register<AbstractOtpInput, bool>(nameof(IsMasked));

    /// <summary>
    /// Identifies the <see cref="MaskChar" /> property.
    /// </summary>
    public static readonly StyledProperty<char> MaskCharProperty =
        AvaloniaProperty.Register<AbstractOtpInput, char>(nameof(MaskChar), '•');

    /// <summary>
    /// Identifies the <see cref="IsReadOnly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<AbstractOtpInput, bool>(nameof(IsReadOnly));

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<AbstractOtpInput>();

    /// <summary>
    /// Identifies the <see cref="EffectiveStatus" /> property.
    /// </summary>
    protected static readonly DirectProperty<AbstractOtpInput, InputControlStatus> EffectiveStatusProperty =
        AvaloniaProperty.RegisterDirect<AbstractOtpInput, InputControlStatus>(
            nameof(EffectiveStatus),
            o => o.EffectiveStatus);

    /// <summary>
    /// Identifies the <see cref="ActiveIndex" /> property.
    /// </summary>
    protected static readonly DirectProperty<AbstractOtpInput, int> ActiveIndexProperty =
        AvaloniaProperty.RegisterDirect<AbstractOtpInput, int>(nameof(ActiveIndex), input => input.ActiveIndex);

    /// <summary>
    /// The code, with one Unicode text element per cell. An assignment is formatted, filtered and limited
    /// to <see cref="Length" /> cells. Binds two-way by default. The initial value is committed when
    /// initialization finishes, using the final length and formatters.
    /// </summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Number of cells. Defaults to six and clamps to at least one. Reducing the length discards excess
    /// text and can raise <see cref="Completed" />.
    /// </summary>
    public int Length
    {
        get => GetValue(LengthProperty);
        set => SetValue(LengthProperty, value);
    }

    /// <summary>
    /// Restricts the characters kept in <see cref="Text" />. Changing it normalizes the current text, so characters
    /// that are no longer allowed are removed.
    /// </summary>
    public OtpLineEditInputMode InputMode
    {
        get => GetValue(InputModeProperty);
        set => SetValue(InputModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the function applied to incoming text before filtering and counting the cells to replace.
    /// Assigning <see cref="Text" /> supplies the entire replacement. Deletion skips this step.
    /// </summary>
    public Func<string, string>? InputFormatter
    {
        get => GetValue(InputFormatterProperty);
        set => SetValue(InputFormatterProperty, value);
    }

    /// <summary>
    /// Gets or sets the function applied to the complete code after an edit, including deletion.
    /// The result must still satisfy <see cref="InputMode" /> and <see cref="Length" />.
    /// <see cref="Clear" /> bypasses both formatters.
    /// </summary>
    public Func<string, string>? TextFormatter
    {
        get => GetValue(TextFormatterProperty);
        set => SetValue(TextFormatterProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> to show <see cref="MaskChar" /> in every filled cell instead of the character.
    /// </summary>
    public bool IsMasked
    {
        get => GetValue(IsMaskedProperty);
        set => SetValue(IsMaskedProperty, value);
    }

    /// <summary>
    /// Character shown in filled cells while <see cref="IsMasked" /> is <see langword="true" />. The default is a
    /// bullet (U+2022).
    /// </summary>
    public char MaskChar
    {
        get => GetValue(MaskCharProperty);
        set => SetValue(MaskCharProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> stops keyboard editing: typing, Backspace and Delete are ignored, while
    /// <see cref="Text" /> can still be assigned.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>
    /// Validation state painted on the cells: <see cref="InputControlStatus.Warning" /> or
    /// <see cref="InputControlStatus.Error" /> colors them accordingly, and <see cref="InputControlStatus.Default" />
    /// leaves them neutral. Data validation errors and an error reported by the form take precedence and force the
    /// error state; a form warning takes precedence over the manual status.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    private InputControlStatus _effectiveStatus;

    /// <summary>
    /// The status the cells are painted with: <see cref="Status" /> combined with the validation status reported by
    /// the form and with data validation errors. It is read-only and is a direct property so that a theme can bind
    /// to it.
    /// </summary>
    protected InputControlStatus EffectiveStatus
    {
        get => _effectiveStatus;
        private set => SetAndRaise(EffectiveStatusProperty, ref _effectiveStatus, value);
    }

    private int _activeIndex;

    /// <summary>
    /// Index of the cell that receives keyboard input. Assigned values are clamped to the range from 0 to the first
    /// empty cell. The cell is highlighted only while the control is enabled and has keyboard focus.
    /// </summary>
    protected int ActiveIndex
    {
        get => _activeIndex;
        set => SetAndRaise(ActiveIndexProperty, ref _activeIndex, Math.Clamp(value, 0, GetActiveIndexUpperBound()));
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="TextChanged" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<TextChangedEventArgs> TextChangedEvent =
        RoutedEvent.Register<AbstractOtpInput, TextChangedEventArgs>(nameof(TextChanged), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when <see cref="Text" /> reaches <see cref="Length" /> characters while it was not complete before.
    /// It is not raised again until the text is shorter once more. For the same change it is raised before
    /// <see cref="TextChanged" />.
    /// </summary>
    public event EventHandler<OtpLineEditCompletedEventArgs>? Completed;

    /// <summary>
    /// Raised after <see cref="Text" /> changed, whatever the cause: typing, deletion, assignment, normalization after
    /// <see cref="Length" />, <see cref="InputMode" /> or <see cref="TextFormatter" /> changed, or <see cref="Clear" />.
    /// </summary>
    public event EventHandler<TextChangedEventArgs>? TextChanged
    {
        add => AddHandler(TextChangedEvent, value);
        remove => RemoveHandler(TextChangedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<AbstractOtpInput>();

    internal FormValidateStatus FormStatus => GetValue(FormStatusProperty);

    #endregion

    private bool _isCompleted;
    private string? _preparedText;
    private EventHandler? _formValueChanged;
    private int _editVersion;

    static AbstractOtpInput()
    {
        FocusableProperty.OverrideDefaultValue<AbstractOtpInput>(true);
    }

    /// <summary>
    /// Initializes the empty state and validation status of the input.
    /// </summary>
    protected AbstractOtpInput()
    {
        UpdateEffectiveStatus();
        UpdateCompletedState();
    }

    /// <summary>
    /// Sets <see cref="Text" /> to <see langword="null" />, which empties every cell.
    /// </summary>
    public void Clear()
    {
        _editVersion++;
        CommitText(null);
    }

    /// <summary>
    /// Returns the cell position measured from the left edge for a zero-based logical index.
    /// </summary>
    protected int GetVisualCellIndex(int logicalIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(logicalIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(logicalIndex, Length);
        return FlowDirection == FlowDirection.RightToLeft ? Length - 1 - logicalIndex : logicalIndex;
    }

    /// <summary>
    /// Adjusts the requested number of cells. The effective length is always at least one.
    /// </summary>
    protected virtual int NormalizeLength(int length) => Math.Max(1, length);

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        // Avalonia retains the uncoerced initial value. Re-evaluate it only once, after the last
        // initial length and input mode have arrived, so two-way bindings never see a partial code.
        CoerceValue(LengthProperty);
        CoerceValue(TextProperty);
        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _editVersion++;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new OtpAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        var property = change.Property;
        if (property == LengthProperty || property == InputModeProperty ||
            property == InputFormatterProperty || property == TextFormatterProperty)
        {
            _editVersion++;
            if (property != InputFormatterProperty && Text is { } text)
            {
                var updated = property == TextFormatterProperty ? FormatText(text) : Filter(text, Length);
                if (text != updated)
                {
                    CommitText(updated);
                }
            }
        }

        if (property == TextProperty || property == LengthProperty)
        {
            if (property == TextProperty)
            {
                _editVersion++;
            }
            ActiveIndex = IsKeyboardFocusWithin ? ActiveIndex : ElementCount(Text);
            UpdateCompletedState();
            if (property == TextProperty)
            {
                _formValueChanged?.Invoke(this, EventArgs.Empty);
                RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
            }
        }
        else if (property == StatusProperty || property == FormStatusProperty ||
                 property == DataValidationErrors.HasErrorsProperty || property == DataValidationErrors.ErrorsProperty)
        {
            UpdateEffectiveStatus();
        }
        else if (property == IsReadOnlyProperty || property == IsEffectivelyEnabledProperty ||
                 property == ActiveIndexProperty || property == IsKeyboardFocusWithinProperty)
        {
            _editVersion++;
            if (property == IsReadOnlyProperty)
            {
                PseudoClasses.Set(":readonly", IsReadOnly);
            }
            if (property == IsKeyboardFocusWithinProperty && IsKeyboardFocusWithin)
            {
                ActiveIndex = GetActiveIndexUpperBound();
            }
        }
    }

    /// <summary>
    /// Passes the text of the event to <see cref="TryHandleTextInput" /> when the event comes from this control and
    /// marks the event handled when the text is accepted; in every other case the event is passed to the base class.
    /// An override must call the base method, otherwise typing does nothing.
    /// </summary>
    protected override void OnTextInput(TextInputEventArgs e)
    {
        if (!ReferenceEquals(e.Source, this) || !TryHandleTextInput(e))
        {
            base.OnTextInput(e);
        }
    }

    /// <summary>
    /// Lets <see cref="TryHandleKeyDown" /> process the key when the event comes from this control; keys it does not
    /// handle are passed to the base class. An override must call the base method, otherwise the cells do not react
    /// to the keyboard.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!ReferenceEquals(e.Source, this) || !TryHandleKeyDown(e))
        {
            base.OnKeyDown(e);
        }
    }

    /// <summary>
    /// Writes <paramref name="text" /> into the cells starting at the active cell, replacing the characters there,
    /// and moves the active cell to the first empty cell.
    /// </summary>
    /// <param name="text">
    /// The text to insert.
    /// </param>
    /// <returns>
    /// <see langword="true" /> for a handled input, including one rejected by the filter; <see langword="false" /> when
    /// <see cref="CanEdit" /> is <see langword="false" /> or <paramref name="text" /> is empty.
    /// </returns>
    protected bool InsertText(string text)
    {
        if (!CanEdit() || string.IsNullOrEmpty(text))
        {
            return false;
        }

        var incoming = FormatInput(text);
        if (incoming.Length == 0)
        {
            return true;
        }

        // Count accepted cells before replacing anything. A rejected character cannot consume a suffix cell.
        var current = Text ?? string.Empty;
        var start = Offset(current, ActiveIndex);
        var end = Offset(current, ActiveIndex + ElementCount(incoming));
        CommitText(FormatText(string.Concat(current.AsSpan(0, start), incoming, current.AsSpan(end))));
        ActiveIndex = GetActiveIndexUpperBound();
        return true;
    }

    /// <summary>
    /// Removes the character of the active cell, or the last character when the active cell is empty, and leaves
    /// the active cell on the position of the removed character.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when the key was processed, also for empty text; <see langword="false" /> when
    /// <see cref="CanEdit" /> is <see langword="false" />.
    /// </returns>
    protected bool Backspace()
    {
        if (!CanEdit())
        {
            return false;
        }

        RemoveCell(Math.Min(ActiveIndex, ElementCount(Text) - 1));
        return true;
    }

    /// <summary>
    /// Passes the text of the event to <see cref="InsertText" /> and marks the event handled when that accepts it.
    /// </summary>
    /// <param name="e">
    /// The text input event to process.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the event was handled; <see langword="false" /> when it was left untouched.
    /// </returns>
    protected bool TryHandleTextInput(TextInputEventArgs e)
    {
        if (e.Text is not { } text || !InsertText(text))
        {
            return false;
        }

        e.Handled = true;
        return true;
    }

    /// <summary>
    /// Handles copy, paste and the Backspace, Delete, Left, Right, Home and End keys for the active cell. Left
    /// and Right follow the flow direction: with right-to-left flow they move to the next and the previous cell.
    /// </summary>
    /// <param name="e">
    /// The key event to process.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when a command was handled. A read-only input still accepts copy.
    /// </returns>
    protected bool TryHandleKeyDown(KeyEventArgs e)
    {
        if (e.Handled || !IsEffectivelyEnabled)
        {
            return false;
        }

        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard is not null && !string.IsNullOrEmpty(Text) &&
            this.GetPlatformSettings()?.HotkeyConfiguration.Copy.Any(gesture => gesture.Matches(e)) == true)
        {
            e.Handled = true;
            _ = CopyAsync(clipboard, Text);
            return true;
        }

        if (!CanEdit())
        {
            return false;
        }

        if (clipboard is not null &&
            this.GetPlatformSettings()?.HotkeyConfiguration.Paste.Any(gesture => gesture.Matches(e)) == true)
        {
            e.Handled = true;
            _ = PasteAsync(clipboard, ++_editVersion);
            return true;
        }

        switch (e.Key)
        {
            case Key.Back:
                Backspace();
                e.Handled = true;
                return true;
            case Key.Delete:
                if (ActiveIndex < ElementCount(Text))
                {
                    RemoveCell(ActiveIndex);
                    ActiveIndex = Math.Min(ActiveIndex, ElementCount(Text) - 1);
                }
                e.Handled = true;
                return true;
            case Key.Left:
                ActiveIndex += FlowDirection == FlowDirection.RightToLeft ? 1 : -1;
                e.Handled = true;
                return true;
            case Key.Right:
                ActiveIndex += FlowDirection == FlowDirection.RightToLeft ? -1 : 1;
                e.Handled = true;
                return true;
            case Key.Home:
                ActiveIndex = 0;
                e.Handled = true;
                return true;
            case Key.End:
                ActiveIndex = GetActiveIndexUpperBound();
                e.Handled = true;
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Returns whether keyboard editing is accepted: the control is effectively enabled and not read-only.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when text may be inserted or removed.
    /// </returns>
    protected bool CanEdit()
    {
        return IsEffectivelyEnabled && !IsReadOnly;
    }

    #region 实现 IFormItemAware 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value)
    {
        SetCurrentValue(TextProperty, value?.ToString());
    }

    object? IFormItemAware.GetFormValue()
    {
        return Text;
    }

    void IFormItemAware.ClearFormValue()
    {
        Clear();
    }

    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status)
    {
        SetCurrentValue(FormStatusProperty, status);
    }

    #endregion

    #region 内部协作 API

    internal static int ElementCount(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return 0;
        }
        if (Ascii.IsValid(value) && !value.Contains('\r'))
        {
            return value.Length;
        }

        var count = 0;
        var remaining = value.AsSpan();
        while (!remaining.IsEmpty)
        {
            remaining = remaining[StringInfo.GetNextTextElementLength(remaining)..];
            count++;
        }
        return count;
    }

    #endregion

    private static int Offset(string value, int cells)
    {
        if (cells >= value.Length)
        {
            return value.Length;
        }
        if (Ascii.IsValid(value) && !value.Contains('\r'))
        {
            return cells;
        }

        var offset = 0;
        while (offset < value.Length && cells-- > 0)
        {
            offset += StringInfo.GetNextTextElementLength(value.AsSpan(offset));
        }
        return offset;
    }

    private string? CoerceText(string? value)
    {
        if (!IsInitialized)
        {
            return null;
        }

        // A two-way source can publish the normalized value back to this binding. That echo is
        // already the committed text, so it must not run either formatter again.
        return value is null || ReferenceEquals(value, _preparedText) || value == Text
            ? value
            : FormatText(FormatInput(value));
    }

    private string FormatInput(string input) =>
        Filter(InputFormatter is { } format ? format(input) ?? string.Empty : input, int.MaxValue);

    private string FormatText(string text) =>
        Filter(TextFormatter is { } format ? format(text) ?? string.Empty : text, Length);

    private string Filter(string value, int limit)
    {
        var mode = InputMode;
        if (mode == OtpLineEditInputMode.Text)
        {
            return value[..Offset(value, limit)];
        }

        StringBuilder? filtered = null;
        var offset = 0;
        var count = 0;
        while (offset < value.Length && count < limit)
        {
            var width = StringInfo.GetNextTextElementLength(value.AsSpan(offset));
            if (Rune.TryGetRuneAt(value, offset, out var rune) &&
                (mode == OtpLineEditInputMode.Numeric ? width == rune.Utf16SequenceLength && Rune.IsDigit(rune) : Rune.IsLetterOrDigit(rune)))
            {
                filtered?.Append(value, offset, width);
                count++;
            }
            else
            {
                filtered ??= new StringBuilder(value, 0, offset, offset);
            }
            offset += width;
        }
        return filtered?.ToString() ?? value[..offset];
    }

    private void CommitText(string? value)
    {
        // Only this already normalized value can skip coercion. A two-way binding may synchronously
        // supply a different value while processing the same change.
        var previous = _preparedText;
        _preparedText = value;
        try
        {
            SetCurrentValue(TextProperty, value);
        }
        finally
        {
            _preparedText = previous;
        }
    }

    private void RemoveCell(int index)
    {
        if (index < 0 || Text is not { } text)
        {
            return;
        }

        var start = Offset(text, index);
        var remaining = text.Remove(start, StringInfo.GetNextTextElementLength(text.AsSpan(start)));
        ActiveIndex = index;
        var updated = FormatText(remaining);
        CommitText(updated.Length == 0 ? null : updated);
    }

    private int GetActiveIndexUpperBound() => Math.Min(ElementCount(Text), Length - 1);

    private void UpdateCompletedState()
    {
        var filled = ElementCount(Text) == Length;
        var completed = filled && !_isCompleted;
        _isCompleted = filled;
        PseudoClasses.Set(":filled", filled);
        PseudoClasses.Set(":empty", string.IsNullOrEmpty(Text));
        if (completed && Text is { } text)
        {
            Completed?.Invoke(this, new OtpLineEditCompletedEventArgs(text));
        }
    }

    private void UpdateEffectiveStatus()
    {
        EffectiveStatus = InputControlState.ResolveEffectiveStatus(this, Status, FormStatus);
        PseudoClasses.Set(StdPseudoClass.Warning, EffectiveStatus == InputControlStatus.Warning);
    }

    private async Task CopyAsync(IClipboard clipboard, string text)
    {
        try
        {
            await clipboard.SetTextAsync(text);
        }
        catch (Exception error) when (error is TimeoutException or OperationCanceledException or UnauthorizedAccessException or COMException)
        {
            Logger.TryGet(LogEventLevel.Warning, AtomUILogArea.Control)?.Log(this,
                "Could not copy text to the clipboard: {Error}", error);
        }
    }

    private async Task PasteAsync(IClipboard clipboard, int version)
    {
        string? pastedText;
        try
        {
            pastedText = await clipboard.TryGetTextAsync();
        }
        catch (Exception error) when (error is TimeoutException or OperationCanceledException or UnauthorizedAccessException or COMException)
        {
            Logger.TryGet(LogEventLevel.Warning, AtomUILogArea.Control)?.Log(this,
                "Could not read text from the clipboard: {Error}", error);
            return;
        }

        // An edit or a newer paste invalidates this request even if the user returns to the same cell.
        if (version == _editVersion && IsKeyboardFocusWithin && !string.IsNullOrEmpty(pastedText))
        {
            InsertText(pastedText);
        }
    }

    private sealed class OtpAutomationPeer : ControlAutomationPeer, IValueProvider
    {
        private AbstractOtpInput Input => (AbstractOtpInput)Owner;

        private ILanguageManager? _languages;
        private string? _lastHelp;
        private string? _lastStatus;

        public OtpAutomationPeer(AbstractOtpInput input) : base(input)
        {
            input.PropertyChanged += HandleInputChanged;
            input.AttachedToVisualTree += HandleAttached;
            input.DetachedFromVisualTree += HandleDetached;
            if (input.IsAttachedToVisualTree())
            {
                ObserveLanguage();
            }
        }

        private void HandleAttached(object? sender, VisualTreeAttachmentEventArgs e) => ObserveLanguage();

        private void ObserveLanguage()
        {
            if (_languages is null && Application.Current?.GetLanguageManager() is { } manager)
            {
                _languages = manager;
                manager.LanguageChanged += HandleLanguageChanged;
            }
            _lastHelp = GetHelpTextCore();
            _lastStatus = GetItemStatusCore();
        }

        private void HandleDetached(object? sender, VisualTreeAttachmentEventArgs e)
        {
            if (_languages is not null)
            {
                _languages.LanguageChanged -= HandleLanguageChanged;
                _languages = null;
            }
        }

        private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs e) => RefreshDescription();

        protected override string? GetHelpTextCore()
        {
            var position = Application.Current?.GetLocalizer()?.Format(CommonLangResourceKind.OtpPosition,
                Input.ActiveIndex + 1, Input.Length) ?? $"Position {Input.ActiveIndex + 1} of {Input.Length}";
            var help = base.GetHelpTextCore();
            return string.IsNullOrWhiteSpace(help) ? position : $"{help} {position}";
        }

        protected override string? GetItemStatusCore()
        {
            var status = base.GetItemStatusCore();
            if (Input.EffectiveStatus != InputControlStatus.Error)
            {
                return status;
            }
            var invalid = Application.Current?.GetLocalizer()?.Get(CommonLangResourceKind.OtpInvalid) ?? "Invalid code";
            return string.IsNullOrWhiteSpace(status) ? invalid : $"{invalid} {status}";
        }

        private void RefreshDescription()
        {
            var help = GetHelpTextCore();
            var status = GetItemStatusCore();
            if (_lastHelp != help)
            {
                var previous = _lastHelp;
                _lastHelp = help;
                RaisePropertyChangedEvent(AutomationElementIdentifiers.HelpTextProperty, previous, help);
            }
            if (_lastStatus != status)
            {
                var previous = _lastStatus;
                _lastStatus = status;
                RaisePropertyChangedEvent(AutomationElementIdentifiers.ItemStatusProperty, previous, status);
            }
        }

        public bool IsReadOnly => !Input.CanEdit();
        public string? Value => Display(Input.Text);

        public void SetValue(string? value)
        {
            if (!IsReadOnly)
            {
                Input.Text = value;
            }
        }

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Edit;

        private string? Display(string? value) =>
            Input.IsMasked ? new string(Input.MaskChar, ElementCount(value)) : value;

        private void HandleInputChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == LengthProperty || change.Property == ActiveIndexProperty ||
                change.Property == EffectiveStatusProperty || change.Property == AutomationProperties.HelpTextProperty ||
                change.Property == AutomationProperties.ItemStatusProperty)
            {
                RefreshDescription();
            }
            if (change.Property == TextProperty)
            {
                RaisePropertyChangedEvent(ValuePatternIdentifiers.ValueProperty, Display(change.GetOldValue<string?>()), Value);
            }
            else if (change.Property == IsMaskedProperty || change.Property == MaskCharProperty && Input.IsMasked)
            {
                RaisePropertyChangedEvent(ValuePatternIdentifiers.ValueProperty, null, Value);
            }
        }
    }
}
