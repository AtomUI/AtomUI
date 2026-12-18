using AtomUI.Desktop.Controls.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal readonly record struct MentionTrigger(int Index, string Prefix, string Predicate);

internal sealed class MentionTextArea : TextArea
{
    #region 内部协作 API

    internal Mentions? Owner { get; set; }
    internal MentionTrigger? Trigger { get; private set; }

    internal void UpdateTrigger()
    {
        if (_isProcessingTextInput || Owner is not { } owner)
        {
            return;
        }

        // Prefixes and separators are parser inputs. Read them from the owner when
        // parsing instead of keeping a second set of properties on the editor.
        var previous = Trigger;
        Trigger = FindTrigger(owner);
        if (!_isInserting && previous != Trigger && (IsFocused || owner.IsDropDownOpen))
        {
            owner.NotifyTriggerChanged(previous);
        }
    }

    internal Rect? GetTriggerBounds(Control relativeTo)
    {
        if (Trigger is not { } trigger || _textPresenter is not { } presenter ||
            presenter.Text is not { } text || trigger.Index >= text.Length)
        {
            return null;
        }

        var bounds = presenter.TextLayout.HitTestTextPosition(trigger.Index);
        return presenter.TranslatePoint(bounds.Position, relativeTo) is { } point
            ? new Rect(point, bounds.Size)
            : null;
    }

    internal bool TryInsertMentionOption(string value)
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Trigger is not { } trigger || Text is not { } text)
        {
            return false;
        }

        var split = Owner?.Split;
        var separator = string.IsNullOrEmpty(split) ? " " : split;
        var before = text.AsSpan(0, trigger.Index);
        var end = CaretIndex;
        var after = text.AsSpan(end);
        var left = before.IsEmpty || char.IsWhiteSpace(before[^1]) || before.EndsWith(separator, StringComparison.Ordinal)
            ? string.Empty : separator;
        var right = separator;
        if (after.StartsWith(separator, StringComparison.Ordinal))
        {
            // Include the existing separator so the caret lands beyond it in one undoable edit.
            end += separator.Length;
        }
        else if (!after.IsEmpty && char.IsWhiteSpace(after[0]))
        {
            right = string.Empty;
        }

        var insertion = string.Concat(left, trigger.Prefix, value, right);
        var expected = string.Concat(before, insertion, text.AsSpan(end));
        if (MaxLength > 0 && GetTextLength(expected) > MaxLength)
        {
            return false;
        }

        // Selection and text changes move the caret several times during one native undoable edit.
        // Intermediate prefixes must not start another query.
        _isInserting = true;
        try
        {
            this.SnapshotUndoRedo();
            SetCurrentValue(SelectionStartProperty, trigger.Index);
            SetCurrentValue(SelectionEndProperty, end);
            this.HandleTextInput(insertion);
            return Text == expected && CaretIndex == trigger.Index + insertion.Length;
        }
        finally
        {
            _isInserting = false;
        }
    }

    #endregion

    private TextPresenter? _textPresenter;
    private bool _isInserting;
    private bool _isProcessingTextInput;

    static MentionTextArea()
    {
        PreferredLinesProperty.OverrideDefaultValue<MentionTextArea>(1);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _textPresenter = e.NameScope.Find<TextPresenter>("PART_TextPresenter");
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CaretIndexProperty || change.Property == IsReadOnlyProperty)
        {
            UpdateTrigger();
        }
        else if (change.Property == TextProperty && CaretIndex > 0)
        {
            // An insertion first changes Text at the old caret. Only a change before it can
            // affect this query before the editor publishes the new caret position.
            var old = change.GetOldValue<string?>().AsSpan();
            var current = Text.AsSpan();
            if (CaretIndex > old.Length || CaretIndex > current.Length ||
                !old[..CaretIndex].SequenceEqual(current[..CaretIndex]))
            {
                UpdateTrigger();
            }
        }
    }

    protected override void OnTextInput(TextInputEventArgs e)
    {
        // Replacing a selection publishes Text before moving the caret through the selection start.
        // Query once with the final caret, even when old and new text have the same length.
        _isProcessingTextInput = true;
        try
        {
            base.OnTextInput(e);
        }
        finally
        {
            _isProcessingTextInput = false;
            UpdateTrigger();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Owner?.NotifyTextAreaPointerPressed(e);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        Owner?.NotifyTextAreaPointerReleased(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (Owner?.IsDropDownOpen == true && e.Key is Key.Up or Key.Down or Key.Return)
        {
            return;
        }
        base.OnKeyDown(e);
    }

    private MentionTrigger? FindTrigger(Mentions owner)
    {
        var caret = CaretIndex;
        if (caret < 1 || Text is not { } text || caret > text.Length || IsReadOnly ||
            owner.TriggerPrefix is not { Count: > 0 } prefixes)
        {
            return null;
        }

        var split = owner.Split;
        for (var end = caret; end > 0; end--)
        {
            if (char.IsWhiteSpace(text[end - 1]) || char.IsControl(text[end - 1]))
            {
                break;
            }

            var span = text.AsSpan(0, end);
            string? match = null;
            for (var i = 0; i < prefixes.Count; i++)
            {
                var prefix = prefixes[i];
                if (!string.IsNullOrEmpty(prefix) && prefix.Length > (match?.Length ?? 0) &&
                    prefix[^1] == text[end - 1] && span.EndsWith(prefix, StringComparison.Ordinal))
                {
                    match = prefix;
                }
            }
            if (match != null)
            {
                return new MentionTrigger(end - match.Length, match, text[end..caret]);
            }
            if (!string.IsNullOrEmpty(split) && span.EndsWith(split, StringComparison.Ordinal))
            {
                break;
            }
        }
        return null;
    }
}
