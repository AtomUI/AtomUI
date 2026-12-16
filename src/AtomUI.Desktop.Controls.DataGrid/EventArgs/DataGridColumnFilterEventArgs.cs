namespace AtomUI.Desktop.Controls;

/// <summary>
/// A proposed column filter. Setting <see cref="System.ComponentModel.HandledEventArgs.Handled" />
/// prevents the grid from applying it, so a handler can supply its own query.
/// </summary>
public sealed class DataGridColumnFilterEventArgs : DataGridColumnEventArgs
{
    /// <summary>
    /// A read-only snapshot of the proposed values. An empty list requests that the filter be cleared.
    /// </summary>
    public IReadOnlyList<object?> FilterValues { get; }

    /// <summary>
    /// Captures the proposed values of a column filter before the query changes.
    /// </summary>
    public DataGridColumnFilterEventArgs(DataGridColumn column, IReadOnlyList<object?> filterValues)
        : base(column)
    {
        ArgumentNullException.ThrowIfNull(filterValues);
        FilterValues = Array.AsReadOnly(filterValues.ToArray());
    }
}
