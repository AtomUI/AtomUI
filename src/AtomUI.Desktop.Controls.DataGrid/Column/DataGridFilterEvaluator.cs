namespace AtomUI.Desktop.Controls;

/// <summary>
/// Tests one local row against a single selected value. The local source runs this on a worker
/// before paging and keeps the row if any selected value matches.
/// </summary>
/// <param name="row">
/// The complete source item.
/// </param>
/// <param name="filterValue">
/// One selected value, including null when the filter selects null.
/// </param>
/// <returns>
/// True to include the row for this field.
/// </returns>
public delegate bool DataGridFilterEvaluator(object row, object? filterValue);
