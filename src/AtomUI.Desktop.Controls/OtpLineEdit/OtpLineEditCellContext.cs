using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The presentation of one character in <see cref="OtpLineEdit.CellTemplate" />.
/// Indices refer to Unicode text elements and start at zero.
/// </summary>
public sealed class OtpLineEditCellContext : INotifyPropertyChanged
{
    private int _visualIndex;
    private string? _displayText;
    private string? _placeholderText;
    private bool _isActive;
    private bool _isInputTarget;

    internal OtpLineEditCellContext(int cellIndex, int visualIndex)
    {
        CellIndex = cellIndex;
        _visualIndex = visualIndex;
    }

    /// <summary>
    /// The position from the beginning of the code, regardless of writing direction.
    /// </summary>
    public int CellIndex { get; }

    /// <summary>
    /// The position from the left edge of the row.
    /// </summary>
    public int VisualIndex
    {
        get => _visualIndex;
        internal set => SetField(ref _visualIndex, value);
    }

    /// <summary>
    /// The visible character, or <see langword="null" /> for an empty cell.
    /// A masked input supplies only the mask character.
    /// </summary>
    public string? DisplayText
    {
        get => _displayText;
        internal set => SetField(ref _displayText, value);
    }

    /// <summary>
    /// The hint assigned to this cell when the input is empty.
    /// </summary>
    public string? PlaceholderText
    {
        get => _placeholderText;
        internal set => SetField(ref _placeholderText, value);
    }

    /// <summary>
    /// Whether this cell is highlighted by keyboard focus.
    /// </summary>
    public bool IsActive
    {
        get => _isActive;
        internal set => SetField(ref _isActive, value);
    }

    /// <summary>
    /// Whether this cell can receive the next character.
    /// </summary>
    public bool IsInputTarget
    {
        get => _isInputTarget;
        internal set => SetField(ref _isInputTarget, value);
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
