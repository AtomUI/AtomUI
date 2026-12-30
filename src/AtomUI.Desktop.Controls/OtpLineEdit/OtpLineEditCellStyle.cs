using AtomUI.Desktop.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Width conditions available on a code cell.
/// </summary>
public enum OtpLineEditCellState
{
    /// <summary>
    /// The editor has no explicit cell width and uses a size preset.
    /// </summary>
    AutomaticWidth
}

/// <summary>
/// Styles every code cell or just the cell at a specific logical index.
/// </summary>
public sealed partial class OtpLineEditCellStyle : Style
{
    private Selector? _cellSelector;
    private int? _cellIndex;

    /// <summary>
    /// Restricts the style to cells using the automatic width. The index filter remains independent.
    /// </summary>
    public OtpLineEditCellState State
    {
        init
        {
            if (value != OtpLineEditCellState.AutomaticWidth)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            // The template maintains this class from the editor's nullable CellWidth.
            _cellSelector = (_cellSelector ?? Selector).Not(static s => s.Class("custom-cell-width"));
            CellIndex = _cellIndex;
        }
    }

    /// <summary>
    /// Gets or sets the zero-based position from the beginning of the code.
    /// The default, <see langword="null" />, matches every cell.
    /// </summary>
    public int? CellIndex
    {
        get => _cellIndex;
        set
        {
            if (value is < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            _cellSelector ??= Selector;
            _cellIndex = value;
            Selector = value is { } index
                ? _cellSelector.PropertyEquals(OtpLineEditCell.CellIndexProperty, index)
                : _cellSelector;
        }
    }
}
