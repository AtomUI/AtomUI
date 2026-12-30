using AtomUI.Desktop.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Data rows outside drag and drop feedback.
/// </summary>
public enum DataGridBodyRowState
{
    /// <summary>
    /// An unselected row outside the hover area.
    /// </summary>
    Rest,
    /// <summary>
    /// An unselected row inside the row hover area.
    /// </summary>
    Hover,
    /// <summary>
    /// A selected row outside the hover area.
    /// </summary>
    Selected,
    /// <summary>
    /// A selected row inside the row hover area.
    /// </summary>
    SelectedHover,
}

/// <summary>
/// Applies setters to matching data rows outside drag and drop feedback.
/// </summary>
public sealed partial class DataGridBodyRowStyle : Style
{
    /// <summary>
    /// Restricts this style to the specified state. Omit it to keep the complete semantic route.
    /// </summary>
    public DataGridBodyRowState State
    {
        init
        {
            var selected = value switch
            {
                DataGridBodyRowState.Rest or DataGridBodyRowState.Hover => false,
                DataGridBodyRowState.Selected or DataGridBodyRowState.SelectedHover => true,
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
            var row = Selector.Is<DataGridRow>()
                .PropertyEquals(DataGridRow.IsDraggingProperty, false)
                .PropertyEquals(DataGridRow.DropPositionProperty, DataGridRowDropPosition.None)
                .PropertyEquals(DataGridRow.IsSelectedProperty, selected);
            Selector = value is DataGridBodyRowState.Hover or DataGridBodyRowState.SelectedHover
                ? row.Class(DataGridPseudoClass.RowHover)
                : row.Not(static s => s.Class(DataGridPseudoClass.RowHover));
        }
    }
}
