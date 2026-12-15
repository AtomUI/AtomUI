using Avalonia;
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
