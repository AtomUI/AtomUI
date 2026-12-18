using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The <see cref="AbstractAutoComplete" /> whose text box is a multi-line <see cref="TextArea" />. The
/// suggestion popup opens next to the line that holds the caret.
/// </summary>
public partial class AutoCompleteTextArea : AbstractAutoComplete
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PreferredLines" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PreferredLinesProperty =
        TextArea.PreferredLinesProperty.AddOwner<AutoCompleteTextArea>();

    /// <summary>
    /// Identifies the <see cref="IsAutoSize" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoSizeProperty =
        TextArea.IsAutoSizeProperty.AddOwner<AutoCompleteTextArea>();

    /// <summary>
    /// Identifies the <see cref="IsShowCount" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowCountProperty =
        TextArea.IsShowCountProperty.AddOwner<AutoCompleteTextArea>();

    /// <summary>
    /// Identifies the <see cref="IsResizable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsResizableProperty =
        TextArea.IsResizableProperty.AddOwner<AutoCompleteTextArea>();

    /// <summary>
    /// The number of text rows the input is high for; longer text scrolls inside it. The default is 2. The value
    /// is passed to the inner <see cref="TextArea" />. It sets the height only while <see cref="IsAutoSize" /> is
    /// false and the inner <see cref="TextArea" /> has no <c>Height</c>.
    /// </summary>
    public int PreferredLines
    {
        get => GetValue(PreferredLinesProperty);
        set => SetValue(PreferredLinesProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> makes the input grow and shrink with its text; <see cref="PreferredLines" /> then no longer
    /// sets the height. The default is <see langword="false" />. The value is passed to the inner
    /// <see cref="TextArea" />.
    /// </summary>
    public bool IsAutoSize
    {
        get => GetValue(IsAutoSizeProperty);
        set => SetValue(IsAutoSizeProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows a counter for the length of the entered text. The default is
    /// <see langword="false" />. The value is passed to the inner <see cref="TextArea" />.
    /// </summary>
    public bool IsShowCount
    {
        get => GetValue(IsShowCountProperty);
        set => SetValue(IsShowCountProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows a resize handle on the input with which the user drags its height. The
    /// default is <see langword="false" />. The value is passed to the inner <see cref="TextArea" />.
    /// </summary>
    public bool IsResizable
    {
        get => GetValue(IsResizableProperty);
        set => SetValue(IsResizableProperty, value);
    }

    #endregion

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CaretIndexProperty)
        {
            UpdatePopupAnchor();
        }
        else if (change.Property == IsDropDownOpenProperty)
        {
            LayoutUpdated -= HandleOpenLayoutUpdated;
            if (IsDropDownOpen)
            {
                LayoutUpdated += HandleOpenLayoutUpdated;
            }
        }
    }

    /// <inheritdoc />
    private protected override void UpdatePopupAnchor()
    {
        if (!IsDropDownOpen || _popup == null || InputBox is not AutoCompleteTextAreaBox box ||
            box.GetCaretBounds(this) is not { } caret)
        {
            return;
        }
        var offset = Placement == AutoCompletePlacementMode.Bottom
            ? Math.Min(caret.Bottom - Bounds.Height, 0)
            : Math.Max(caret.Y, 0);
        if (!_popup.VerticalOffset.Equals(offset))
        {
            _popup.VerticalOffset = offset;
        }
    }

    private void HandleOpenLayoutUpdated(object? sender, EventArgs e) => UpdatePopupAnchor();
}
