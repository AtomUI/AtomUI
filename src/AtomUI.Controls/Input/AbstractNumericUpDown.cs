using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;

namespace AtomUI.Controls;

/// <summary>
/// Base class of the AtomUI numeric up-down controls. It adds the AtomUI input status, a string mode that keeps
/// the text as entered, a fixed display precision and the form value contract to the Avalonia numeric up-down.
/// </summary>
public abstract class AbstractNumericUpDown : Avalonia.Controls.NumericUpDown, IFormItemAware, IInputControlStatusAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<AbstractNumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="IsStringMode" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsStringModeProperty =
        AvaloniaProperty.Register<AbstractNumericUpDown, bool>(nameof(IsStringMode));

    /// <summary>
    /// Identifies the <see cref="StringValue" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> StringValueProperty =
        AvaloniaProperty.Register<AbstractNumericUpDown, string?>(nameof(StringValue),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="Digits" /> property.
    /// </summary>
    public static readonly StyledProperty<int?> DigitsProperty =
        AvaloniaProperty.Register<AbstractNumericUpDown, int?>(nameof(Digits),
            validate: digits => digits is null or >= 0 and <= 28);

    /// <summary>
    /// <see cref="InputControlStatus.Warning" /> and <see cref="InputControlStatus.Error" /> paint the frame in that
    /// state, and <see cref="InputControlStatus.Default" /> leaves it neutral. Data validation errors and an error
    /// reported by the form take precedence and force the error state; a warning reported by the form forces the
    /// warning state.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> keeps the text as entered in <see cref="StringValue" />, next to the parsed
    /// <see cref="NumericUpDown.Value" />. The default is <see langword="false" />.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In string mode the typed text is copied to <see cref="StringValue" />, a <see cref="StringValue" /> assigned
    /// from outside updates the displayed text and the parsed <see cref="NumericUpDown.Value" />, and a
    /// <see cref="NumericUpDown.Value" /> that did not come from typed text is written to <see cref="StringValue" />
    /// in general format. Typed text that cannot be parsed leaves
    /// <see cref="NumericUpDown.Value" /> unchanged and is kept in <see cref="StringValue" />.
    /// </para>
    /// <para>
    /// While string mode or <see cref="Digits" /> is active, the control installs its own converter in
    /// <see cref="NumericUpDown.TextConverter" /> and restores the converter assigned by the application when neither
    /// is active.
    /// </para>
    /// </remarks>
    public bool IsStringMode
    {
        get => GetValue(IsStringModeProperty);
        set => SetValue(IsStringModeProperty, value);
    }

    /// <summary>
    /// The text as entered, including leading and trailing zeros. Binds two-way by default. While
    /// <see cref="IsStringMode" /> is off, a replacement waits until the mode is enabled. A later numeric
    /// edit, form assignment or reset takes precedence over the waiting text.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Setting it replaces the displayed text and sets <see cref="NumericUpDown.Value" /> to the parsed number, or to
    /// <see langword="null" /> when the text cannot be parsed. Range checks use <see cref="NumericUpDown.ClipValueToMinMax" />.
    /// </para>
    /// <para>
    /// It follows the typed text, and it follows <see cref="NumericUpDown.Value" /> when the value does not come from
    /// typed text. It is <see langword="null" /> while the text is empty.
    /// </para>
    /// </remarks>
    public string? StringValue
    {
        get => GetValue(StringValueProperty);
        set => SetValue(StringValueProperty, value);
    }

    /// <summary>
    /// The number of fractional digits kept when text is committed: the value is rounded half away from zero to this
    /// many digits and clamped into the range of <see cref="NumericUpDown.Minimum" /> and <see
    /// cref="NumericUpDown.Maximum" />. Outside string mode, the text also shows this many fractional digits in place
    /// of <see cref="NumericUpDown.FormatString" />.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Valid values are 0 to 28. <see langword="null" />, the default, rounds nothing and leaves the text to
    /// <see cref="NumericUpDown.FormatString" /> and <see cref="NumericUpDown.NumberFormat" />.
    /// </para>
    /// <para>
    /// While a value is set, the control installs its own converter in <see cref="NumericUpDown.TextConverter" />. A
    /// converter assigned by the application is still used to parse the text and to format the value, and is restored
    /// when <see cref="Digits" /> is cleared and <see cref="IsStringMode" /> is off.
    /// </para>
    /// </remarks>
    public int? Digits
    {
        get => GetValue(DigitsProperty);
        set => SetValue(DigitsProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<AbstractNumericUpDown>();

    /// <summary>
    /// Validation status that the form system last reported for the control; <see cref="NotifyValidateStatus" />
    /// stores it when the status differs from the stored value. The theme passes it to the decorated input frames
    /// of the template, so that their outline follows the form.
    /// </summary>
    internal FormValidateStatus FormStatus => GetValue(FormStatusProperty);

    #endregion

    #region 内部协作 API

    internal TextBox? InputPart { get; private set; }

    /// <summary>
    /// Clears the edit even when the numeric value was already empty. Existing value and text bindings stay active.
    /// </summary>
    internal void ClearInput()
    {
        _editState = EditState.ValueChanged;
        if (!IsStringMode && StringValue is not null)
        {
            SetRawText(null);
        }
        if (UsesEditPolicy)
        {
            TryCommitText(null);
        }
        else
        {
            SetCurrentValue(ValueProperty, null);
            SetDisplayText(string.Empty);
        }
    }

    #endregion

    private EventHandler? _formValueChanged;
    private decimal? _lastCommittedValue;
    private FormatException? _parseError;
    private NumericUpDownTextConverter? _converter;
    private EditSource _source;
    private EditState _editState;

    /// <summary>
    /// Creates a numeric editor with the native number format and range.
    /// </summary>
    protected AbstractNumericUpDown()
    {
    }

    /// <summary>
    /// Whether an empty or whitespace text counts as valid input. With <see langword="true" />, the default, committing
    /// an empty text sets <see cref="NumericUpDown.Value" /> to <see langword="null" />.
    /// </summary>
    /// <remarks>
    /// <para>
    /// With <see langword="false" />, an empty text is never passed to the base class, and committing it restores the
    /// last value that was committed or assigned directly.
    /// </para>
    /// <para>
    /// It is read each time text is parsed or committed, so an override may return a value that changes at runtime.
    /// </para>
    /// </remarks>
    protected virtual bool AllowsEmptyText => true;

    /// <summary>
    /// Reports conversion failures through <see cref="DataValidationErrors" />. The default is
    /// <see langword="true" />. Precision and required input always report failures.
    /// </summary>
    protected virtual bool ReportsTextConversionErrors => true;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        // Resolve the final binding values together. An explicit null clears the number, whereas a
        // binding without a value yet must not take precedence over a supplied number.
        _lastCommittedValue = Value;
        _editState = IsSet(StringValueProperty) ? EditState.TextPending : EditState.ValueChanged;
        if (UsesEditPolicy && !IsSet(ValueProperty) && !IsSet(StringValueProperty) && Text is not null)
        {
            ApplyEdit(Text, EditSource.Text);
        }
        SynchronizeEditor();
        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        InputPart = e.NameScope.Find<TextBox>("PART_TextBox");
        base.OnApplyTemplate(e);
    }

    /// <summary>
    /// Commits precision and raw input before the native focus handler synchronizes the display.
    /// </summary>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        if (UsesEditPolicy && !IsReadOnly)
        {
            TryCommitText(Text);
        }
        base.OnLostFocus(e);
    }

    /// <summary>
    /// Handles Enter when the current edit cannot be committed.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && e.Key == Key.Return && UsesEditPolicy && !IsReadOnly)
        {
            e.Handled = !TryCommitText(Text);
            return;
        }
        base.OnKeyDown(e);
    }

    /// <summary>
    /// Commits a decimal edit, rounding midpoint values away from zero when <see cref="Digits" /> is set.
    /// </summary>
    /// <param name="text">
    /// Text to parse with the application converter or the configured number format.
    /// </param>
    /// <returns>
    /// True for an accepted edit. Invalid or rejected out-of-range text retains the current value.
    /// </returns>
    protected bool TryCommitText(string? text) => ApplyEdit(text, EditSource.Commit);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!IsInitialized)
        {
            return;
        }

        if (change.Property == IsStringModeProperty)
        {
            SynchronizeEditor();
        }
        else if (change.Property == DigitsProperty)
        {
            UpdateConverter();
        }
        else if (change.Property == StringValueProperty && _source == EditSource.None)
        {
            _editState = EditState.TextPending;
            if (IsStringMode)
            {
                ApplyEdit(StringValue, EditSource.StringValue);
            }
        }
    }

    private void SynchronizeEditor()
    {
        if (IsStringMode)
        {
            if (_editState == EditState.TextPending)
            {
                ApplyEdit(StringValue, EditSource.StringValue);
            }
            else if (_editState == EditState.ValueChanged)
            {
                PublishValue(Value);
            }
        }

        var previous = _source;
        _source = EditSource.Value;
        try
        {
            UpdateConverter();
        }
        finally
        {
            _source = previous;
        }
    }

    /// <inheritdoc />
    protected override void OnTextConverterChanged(IValueConverter? oldValue, IValueConverter? newValue)
    {
        if (IsInitialized && UsesEditPolicy && !ReferenceEquals(newValue, _converter))
        {
            UpdateConverter();
            return;
        }
        base.OnTextConverterChanged(oldValue, newValue);
    }

    /// <inheritdoc />
    protected override void OnTextChanged(string? oldValue, string? newValue)
    {
        if (!IsInitialized || _source != EditSource.None)
        {
            return;
        }
        if (UsesEditPolicy)
        {
            // The native value, format and initialization paths write their formatted output back to Text.
            // Reading that projection as a new edit would round the value before the user commits it.
            if (_parseError is not null || newValue != GetDisplayText())
            {
                ApplyEdit(newValue, EditSource.Text);
            }
        }
        else
        {
            if (newValue != GetDisplayText())
            {
                _editState = EditState.ValueChanged;
            }
            base.OnTextChanged(oldValue, newValue);
        }
    }

    /// <summary>
    /// Publishes external values and spin results to the raw editor. Each value change reaches the form once.
    /// </summary>
    protected override void OnValueChanged(decimal? oldValue, decimal? newValue)
    {
        if (_source == EditSource.None && IsInitialized)
        {
            PublishValue(newValue);
        }
        base.OnValueChanged(oldValue, newValue);
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    #region 实现 IFormItemAware 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value as decimal?);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Applies a value assigned by the form system. The default sets <see cref="NumericUpDown.Value" /> with
    /// <c>SetCurrentValue</c>, so a binding on <see cref="NumericUpDown.Value" /> is kept. The form system passes the
    /// argument as <c>object</c>: only a boxed <c>decimal</c> is assigned, any other argument clears the value.
    /// </summary>
    /// <param name="value">
    /// The value to assign, or <see langword="null" /> to clear.
    /// </param>
    protected virtual void NotifySetFormValue(decimal? value)
    {
        if (value is null)
        {
            ClearInput();
            return;
        }
        if (Value == value)
        {
            // A form can reset an edit without changing its numeric value.
            PublishValue(value);
            SetDisplayText(GetDisplayText());
            return;
        }
        SetCurrentValue(ValueProperty, value);
    }

    /// <summary>
    /// Returns the value reported to the form system.
    /// </summary>
    /// <returns>
    /// The current <see cref="NumericUpDown.Value" />.
    /// </returns>
    protected virtual decimal? NotifyGetFormValue()
    {
        return Value;
    }

    /// <summary>
    /// Resets the value on behalf of the form system. The default sets <see cref="NumericUpDown.Value" /> to <see
    /// langword="null" /> with <c>SetCurrentValue</c>, so a binding on <see cref="NumericUpDown.Value" /> is kept.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        ClearInput();
    }

    /// <summary>
    /// Called when the form system reports a new validation status. The default stores a status that differs in
    /// <c>FormStatus</c>, which lets the frame follow the form. An override must call the base method to keep that
    /// behavior.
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

    #endregion

    private bool ReportsErrors => Digits.HasValue || !AllowsEmptyText || ReportsTextConversionErrors;
    private bool UsesEditPolicy => IsStringMode || ReportsErrors;
    private IValueConverter? ApplicationConverter =>
        TextConverter == _converter ? _converter?.ApplicationConverter : TextConverter;

    private void UpdateConverter()
    {
        if (!UsesEditPolicy)
        {
            SetTextConversionError(false);
            if (_converter is not null)
            {
                var original = _converter.ApplicationConverter;
                _converter = null;
                SetCurrentValue(TextConverterProperty, original);
            }
            return;
        }

        if (_converter is null || TextConverter != _converter)
        {
            _converter = new NumericUpDownTextConverter(this, TextConverter);
            SetCurrentValue(TextConverterProperty, _converter);
        }
        else if (IsInitialized)
        {
            SetDisplayText(GetDisplayText());
        }
    }

    private void PublishValue(decimal? value)
    {
        _lastCommittedValue = value;
        SetTextConversionError(false);
        _editState = IsStringMode ? EditState.Synchronized : EditState.ValueChanged;
        if (IsStringMode)
        {
            SetRawText(value?.ToString("G", NumberFormat));
        }
    }

    private void SetRawText(string? text)
    {
        var previous = _source;
        _source = EditSource.Value;
        try
        {
            SetCurrentValue(StringValueProperty, text);
        }
        finally
        {
            _source = previous;
        }
    }

    private bool ApplyEdit(string? text, EditSource source)
    {
        var previous = _source;
        _source = source;
        try
        {
            _editState = IsStringMode ? EditState.Synchronized : EditState.ValueChanged;
            var raw = string.IsNullOrEmpty(text) ? null : text;
            if (IsStringMode && StringValue != raw)
            {
                SetCurrentValue(StringValueProperty, raw);
            }

            var valid = TryReadValue(raw, out var value);
            SetTextConversionError(!valid && ReportsErrors);
            if (valid)
            {
                if (source == EditSource.Commit && value is { } parsed && Digits is { } digits)
                {
                    value = Math.Clamp(decimal.Round(parsed, digits, MidpointRounding.AwayFromZero), Minimum, Maximum);
                }
                if (source != EditSource.Text)
                {
                    _lastCommittedValue = value;
                }
                if (AllowsEmptyText || raw is not null || source == EditSource.Commit)
                {
                    SetCurrentValue(ValueProperty, value);
                }
            }
            else if (source == EditSource.StringValue)
            {
                SetCurrentValue(ValueProperty, null);
            }

            SetDisplayText(valid && source == EditSource.Commit ? GetDisplayText() : raw ?? string.Empty);
            return valid;
        }
        finally
        {
            _source = previous;
        }
    }

    private bool TryReadValue(string? text, out decimal? value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = AllowsEmptyText ? null : _lastCommittedValue;
            return true;
        }

        // A converter assigned by the application takes precedence over the built-in parsing.
        var converter = ApplicationConverter;
        if (converter is not null)
        {
            try
            {
                value = converter.Convert(text, typeof(decimal?), null, CultureInfo.CurrentCulture) as decimal?;
            }
            catch (Exception exception) when (exception is FormatException or OverflowException or ArgumentException)
            {
                value = null;
            }
        }
        else
        {
            value = decimal.TryParse(text, ParsingNumberStyle, NumberFormat, out var parsed) ? parsed : null;
        }

        if (value is not { } number)
        {
            return false;
        }
        if (ClipValueToMinMax)
        {
            value = Math.Clamp(number, Minimum, Maximum);
            return true;
        }
        return number >= Minimum && number <= Maximum;
    }

    private void SetTextConversionError(bool hasError)
    {
        if (!hasError && _parseError is null)
        {
            return;
        }

        var errors = DataValidationErrors.GetErrors(this);
        if (hasError && _parseError is not null && errors?.Contains(_parseError) == true)
        {
            return;
        }

        var remaining = errors?.Where(error => !ReferenceEquals(error, _parseError)).ToList() ?? [];
        _parseError = hasError ? new FormatException() : null;
        if (_parseError is not null)
        {
            remaining.Add(_parseError);
        }
        DataValidationErrors.SetErrors(this, remaining.Count == 0 ? null : remaining);
    }

    private void SetDisplayText(string text)
    {
        if (Text != text)
        {
            SetCurrentValue(TextProperty, text);
        }
        if (InputPart is not null && InputPart.Text != text)
        {
            InputPart.SetCurrentValue(TextBox.TextProperty, text);
        }
    }

    private string GetDisplayText()
    {
        if (IsStringMode)
        {
            return StringValue ?? string.Empty;
        }
        if (_source == EditSource.Text || _parseError is not null)
        {
            return Text ?? string.Empty;
        }
        if (ApplicationConverter is { } converter)
        {
            return converter.ConvertBack(Value, typeof(string), null, CultureInfo.CurrentCulture)?.ToString() ?? string.Empty;
        }
        if (Value is not { } number)
        {
            return string.Empty;
        }

        var format = Digits is { } digits ? $"F{digits}" : FormatString;
        return format?.Contains("{0", StringComparison.Ordinal) == true
            ? string.Format(NumberFormat, format, number)
            : number.ToString(format, NumberFormat);
    }

    // Keep the spelling in StringValue. The state records which side, if any, still needs applying.
    private enum EditState
    {
        Synchronized,
        TextPending,
        ValueChanged
    }

    // A draft can represent the same decimal in several ways. Only external values and spin results
    // replace the spelling. A commit rounds the decimal without replacing a string-mode draft.
    private enum EditSource
    {
        None,
        Text,
        StringValue,
        Commit,
        Value
    }

    // Avalonia synchronizes the display again on focus loss. ApplyEdit has already parsed the draft,
    // so this adapter hands back the accepted value and never invokes the application parser twice.
    private sealed class NumericUpDownTextConverter(AbstractNumericUpDown owner, IValueConverter? applicationConverter)
        : IValueConverter
    {
        public IValueConverter? ApplicationConverter { get; } = applicationConverter;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => owner.Value;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            owner.GetDisplayText();
    }
}
