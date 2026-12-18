using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Read-only text with pointer selection, platform shortcuts and an awaitable copy operation.
/// Form values use the underlying Text even when only part of it is selected.
/// </summary>
public class SelectableTextBlock : Avalonia.Controls.SelectableTextBlock, IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsTextSelected" /> property.
    /// </summary>
    public static readonly DirectProperty<SelectableTextBlock, bool> IsTextSelectedProperty =
        AvaloniaProperty.RegisterDirect<SelectableTextBlock, bool>(nameof(IsTextSelected), block => block.IsTextSelected);

    /// <summary>
    /// Identifies the <see cref="SelectionLength" /> property.
    /// </summary>
    public static readonly DirectProperty<SelectableTextBlock, int> SelectionLengthProperty =
        AvaloniaProperty.RegisterDirect<SelectableTextBlock, int>(nameof(SelectionLength), block => block.SelectionLength);

    /// <summary>
    /// Whether the current range contains text, in either selection direction.
    /// </summary>
    public bool IsTextSelected => SelectionLength != 0;

    /// <summary>
    /// Number of selected UTF-16 code units. Zero means the selection is empty.
    /// </summary>
    public int SelectionLength => Math.Abs(SelectionEnd - SelectionStart);

    #endregion

    private InlineTextObserver? _inlineObserver;

    static SelectableTextBlock()
    {
        FontStyleProperty.OverrideDefaultValue<SelectableTextBlock>(FontStyle.Normal);
        ClipToBoundsProperty.OverrideDefaultValue<SelectableTextBlock>(false);
    }

    /// <summary>
    /// Selects a range of UTF-16 code units. The start and end are clamped to the current text.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The length is negative.
    /// </exception>
    public void Select(int start, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        SetCurrentValue(SelectionStartProperty, Math.Max(0, start));
        var first = SelectionStart;
        SetCurrentValue(SelectionEndProperty, first + Math.Min(length, int.MaxValue - first));
    }

    /// <summary>
    /// Selects a UTF-16 range in the current text, including text supplied by inline elements.
    /// </summary>
    /// <param name="range">
    /// The inclusive start and exclusive end, optionally counted from the end.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// An endpoint is outside the current text or the end precedes the start.
    /// </exception>
    public void Select(Range range)
    {
        var text = Inlines is { Count: > 0 } inlines ? inlines.Text : Text;
        var (start, length) = range.GetOffsetAndLength(text?.Length ?? 0);
        Select(start, length);
    }

    /// <summary>
    /// Copies the current selection unless a <c>CopyingToClipboard</c> handler handles the request.
    /// Clipboard errors reach the caller.
    /// </summary>
    /// <returns>
    /// True after the clipboard write succeeds. An empty selection, handled request or missing clipboard
    /// returns false.
    /// </returns>
    public async Task<bool> CopyAsync()
    {
        if (!CanCopy || SelectedText is not { Length: > 0 } text)
        {
            return false;
        }

        var args = new RoutedEventArgs(CopyingToClipboardEvent);
        RaiseEvent(args);
        if (args.Handled || TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard)
        {
            return false;
        }

        await clipboard.SetTextAsync(text);
        return true;
    }

    /// <inheritdoc />
    protected override TextLayout CreateTextLayout(string? text)
    {
        if (!IsTextSelected || SelectionForegroundBrush is null)
        {
            return TextRangeSource.CreateLayout(this, GetMaxSizeFromConstraint(), text, _textRuns, [], null);
        }

        // Only the foreground changes on selection. Preserve inline font sizes,
        // decorations and baseline shifts when a selection spans multiple runs.
        var start = Math.Min(SelectionStart, SelectionEnd);
        return TextRangeSource.CreateLayout(this, GetMaxSizeFromConstraint(), text, _textRuns,
            [(start, start + SelectionLength)], SelectionForegroundBrush);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == InlinesProperty)
        {
            _inlineObserver ??= new InlineTextObserver(RefreshInlineSelection);
            _inlineObserver.Replace(change.OldValue as InlineCollection, change.NewValue as InlineCollection);
        }
        else if (change.Property == SelectionStartProperty || change.Property == SelectionEndProperty)
        {
            var other = change.Property == SelectionStartProperty ? SelectionEnd : SelectionStart;
            var oldLength = Math.Abs(other - change.GetOldValue<int>());
            var length = SelectionLength;
            if (oldLength != length)
            {
                RaisePropertyChanged(SelectionLengthProperty, oldLength, length);
                if (oldLength == 0 || length == 0)
                {
                    RaisePropertyChanged(IsTextSelectedProperty, oldLength != 0, length != 0);
                }
            }
        }
        else if (change.Property == TextProperty)
        {
            _formValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    #region 实现 FormItem 接口

    private event EventHandler? _formValueChanged;

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    object? IFormItemAware.GetFormValue() => Text;

    void IFormItemAware.SetFormValue(object? value) => SetCurrentValue(TextProperty, value as string);

    void IFormItemAware.ClearFormValue() => SetCurrentValue(TextProperty, null);

    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    private void RefreshInlineSelection()
    {
        if (SelectionStart == 0 && SelectionEnd == 0)
        {
            return;
        }

        CoerceValue(SelectionStartProperty);
        CoerceValue(SelectionEndProperty);
        // A same-length edit can change the selected text without moving either endpoint.
        RaisePropertyChanged(SelectedTextProperty, string.Empty, string.Empty);
    }
}
