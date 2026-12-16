namespace AtomUI.Desktop.Controls;

// Only the in-memory source can run a row predicate before computing page and range counts.
internal interface IDataGridLocalSource : IDataGridSource
{
}

// A generation owns the predicates. The source can cache the resulting index by identity without
// keeping the callbacks, their view models or the grid alive after that generation ends.
internal sealed class DataGridLocalFilterPlan
{
    internal static readonly DataGridFilterOperatorSchema Operator =
        new(new DataGridOperatorId("atomui:column"), 1, 1024, DataGridScalarKinds.All);

    private readonly Dictionary<DataGridFieldId, Predicate<object>> _predicates = new();

    internal object Identity { get; } = new();

    internal void Add(DataGridFieldId field, Func<object, object?, bool> evaluate, object?[] values)
    {
        _predicates.Add(field, item =>
        {
            foreach (var value in values)
            {
                if (evaluate(item, value))
                {
                    return true;
                }
            }
            return false;
        });
    }

    internal void Retain(DataGridFieldId field, Predicate<object> predicate) => _predicates.Add(field, predicate);

    internal bool TryGet(DataGridFieldId field, out Predicate<object> predicate) =>
        _predicates.TryGetValue(field, out predicate!);
}
