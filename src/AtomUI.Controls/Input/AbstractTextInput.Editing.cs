using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AtomUI.Controls;

/// <summary>
/// The unit used to count and limit text.
/// </summary>
public enum TextLengthMode
{
    /// <summary>
    /// The length is counted in UTF-16 code units, the unit of the Avalonia text box.
    /// </summary>
    Utf16,
    /// <summary>
    /// The length is counted in text elements, so a combining sequence or an emoji counts as one.
    /// </summary>
    TextElement
}

public abstract partial class AbstractTextInput
{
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

    /// <summary>
    /// Whether an input method composition is in progress, that is, the input shows uncommitted pre-edit text.
    /// While composing, the Enter key does not raise <see cref="EnterPressed" /> and text changes are not reported to
    /// the form system.
    /// </summary>
    public bool IsComposing => _isComposing;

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

    private bool _isComposing;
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
    /// Cancels pre-edit and clears the current value. An already empty input raises no event.
    /// </summary>
    public new void Clear()
    {
        if (!IsComposing && string.IsNullOrEmpty(Text))
        {
            return;
        }
        ResetComposition();
        base.Clear();
        RaiseEvent(new RoutedEventArgs(ClearedEvent, this));
    }

    /// <summary>
    /// Handles an Enter press after the input's own EnterPressed handlers have declined it.
    /// </summary>
    /// <param name="args">
    /// The key event before the text box processes it.
    /// </param>
    protected virtual void OnEnterPressedUnhandled(KeyEventArgs args)
    {
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled || !ReferenceEquals(e.Source, this))
        {
            return;
        }
        if (!IsComposing && e.Key == Key.Enter)
        {
            var args = new RoutedEventArgs(EnterPressedEvent, this);
            RaiseEvent(args);
            if (args.Handled)
            {
                e.Handled = true;
                return;
            }
            OnEnterPressedUnhandled(e);
        }
        if (!e.Handled)
        {
            base.OnKeyDown(e);
        }
    }

    /// <inheritdoc />
    protected override void OnTextInput(TextInputEventArgs e)
    {
        if (_isResettingComposition)
        {
            e.Handled = true;
            return;
        }

        if (!e.Handled && !IsComposing && MaxLength > 0 && e.Text is { Length: > 0 } text)
        {
            var (start, end) = ReplacementRange();
            var limit = InsertionLength(Text ?? string.Empty, start, end, text);
            if (limit < text.Length)
            {
                e.Text = text[..limit];
            }
        }
        base.OnTextInput(e);
    }

    /// <inheritdoc />
    protected override string? CoerceText(string? value)
    {
        if (!_isResettingComposition && !string.IsNullOrEmpty(_textPresenter?.PreeditText) &&
            Text is { } committed && SelectionStart != SelectionEnd && value == TextWithoutSelection(committed))
        {
            return committed;
        }

        if (!IsComposing && value is not null && MaxLength > 0 && value.Length > MaxLength)
        {
            if (ReferenceEquals(value, _nativeProposal))
            {
                return Text;
            }

            var length = LimitedLength(value);
            if (length == value.Length)
            {
                return base.CoerceText(value);
            }
            if (TryLimitEdit(value, out var accepted))
            {
                return base.CoerceText(accepted);
            }
            // An unchanged effective value raises no property change, including the initial binding read.
            if (BindingOperations.GetBindingExpressionBase(this, TextProperty) is { } binding)
            {
                if (_pendingSourceUpdate is null)
                {
                    Dispatcher.UIThread.Post(UpdateLimitedSource);
                }
                _pendingSourceUpdate = binding;
            }
            value = value[..length];
        }
        return base.CoerceText(value);
    }

    private bool TryLimitEdit(string proposal, out string accepted)
    {
        accepted = proposal;
        var text = Text ?? string.Empty;
        var (start, end) = ReplacementRange();
        var prefix = text.AsSpan(0, start);
        var suffix = text.AsSpan(end);
        var size = proposal.Length - prefix.Length - suffix.Length;
        if (size <= 0 || !proposal.AsSpan().StartsWith(prefix) || !proposal.AsSpan().EndsWith(suffix) ||
            !TextBoxEdit.IsEdit(this))
        {
            return false;
        }

        var inserted = proposal.AsSpan(start, size);
        var length = InsertionLength(text, start, end, inserted);
        if (length < size)
        {
            accepted = length == 0 ? text : string.Concat(prefix, inserted[..length], suffix);
            _acceptedCaret = start + length;
            // TextBox writes the untrimmed proposal and its caret after CoerceText returns.
            // Correct both during the same edit, before the next key or undo snapshot.
            _proposedCaret = start + size;
            _nativeProposal = proposal;
            _awaitingNativeCaret = _textPresenter is null;
        }
        return true;
    }

    private void UpdateLimitedSource()
    {
        var binding = _pendingSourceUpdate;
        _pendingSourceUpdate = null;
        if (binding is not null && ReferenceEquals(binding, BindingOperations.GetBindingExpressionBase(this, TextProperty)))
        {
            binding.UpdateSource();
        }
    }

    private void UpdatePreeditState()
    {
        var composing = !string.IsNullOrEmpty(_textPresenter?.PreeditText);
        if (composing == _isComposing)
        {
            return;
        }

        SetAndRaise(IsComposingProperty, ref _isComposing, composing);
        AtomUI.Theme.ThemeCompositionProtection.Track(this, composing);
        ConfigurePlaceholderTextVisibility();
        if (!composing && !_isResettingComposition)
        {
            ApplyLengthLimit();
            QueueFormNotification();
        }
    }

    private void ResetComposition()
    {
        if (_textPresenter is null || string.IsNullOrEmpty(_textPresenter.PreeditText))
        {
            return;
        }

        _isResettingComposition = true;
        try
        {
            // Removing the active client through the public attached property requests a platform reset.
            // Restoring the previous value connects the same text control and keeps keyboard focus intact.
            using (SetValue(InputMethod.IsInputMethodEnabledProperty, false, BindingPriority.Animation))
            {
                _textPresenter.SetCurrentValue(TextPresenter.PreeditTextProperty, null);
            }
        }
        finally
        {
            _isResettingComposition = false;
        }
    }

    private string TextWithoutSelection(string text)
    {
        var start = Math.Min(SelectionStart, SelectionEnd);
        var end = Math.Max(SelectionStart, SelectionEnd);
        return start >= 0 && end <= text.Length ? text.Remove(start, end - start) : text;
    }
}
