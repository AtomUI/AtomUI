namespace AtomUI.Desktop.Controls;

/// <summary>
/// A proposed column filter. Setting <see cref="System.ComponentModel.HandledEventArgs.Handled" />
/// prevents the grid from applying it, so a handler can supply its own query.
/// </summary>
public class DataGridColumnFilterEventArgs : DataGridColumnEventArgs
{
    /// <summary>
    /// A read-only snapshot of the proposed values. Assign a new list to replace the proposal for
    /// subsequent handlers and the default submission. An empty list clears the filter.
    /// </summary>
    public IReadOnlyList<object?> FilterValues
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            field = Array.AsReadOnly(value.ToArray());
        }
    }

    /// <summary>
    /// Captures the proposed values of a column filter before the query changes.
    /// </summary>
    public DataGridColumnFilterEventArgs(DataGridColumn column, IReadOnlyList<object?> filterValues)
        : base(column)
    {
        ArgumentNullException.ThrowIfNull(filterValues);
        FilterValues = filterValues;
    }
}
