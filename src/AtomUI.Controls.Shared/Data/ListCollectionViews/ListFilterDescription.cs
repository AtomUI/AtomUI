using System.Collections.ObjectModel;
using AtomUI.Controls.Utils;

namespace AtomUI.Controls.Data;

/// <summary>
/// A filter that keeps a list record when its value matches a filter condition. <see cref="Filter" /> makes the
/// comparison when it is set; otherwise a value filter built from <see cref="FallbackFilterMode" /> makes it.
/// </summary>
public class ListFilterDescription : IListFilterDescription
{
    /// <inheritdoc />
    public DefaultFilterValueSelector? FilterPropertySelector { get; init; }

    /// <summary>
    /// The matching rule that compares a record value with a filter condition when <see cref="Filter" /> is
    /// <see langword="null" />. The value filter is built from the mode on first use and cached, so the mode can only
    /// be set when the description is created. With <see cref="ValueFilterMode.None" /> no filter is built and no
    /// record passes.
    /// </summary>
    public ValueFilterMode FallbackFilterMode { get; init; } = ValueFilterMode.Contains;
    
    /// <inheritdoc />
    public ObservableCollection<object> FilterConditions { get; init; } = [];

    /// <inheritdoc />
    public Func<object, object, bool>? Filter { get; init; }

    private IValueFilter? _fallbackFilter;
    
    /// <summary>
    /// Matches any condition against the extracted value. Empty conditions and null values do not match.
    /// </summary>
    /// <param name="record">
    /// The source record.
    /// </param>
    /// <returns>
    /// True when at least one condition succeeds.
    /// </returns>
    public virtual bool FilterBy(object record)
    {
        if (FilterConditions.Count == 0)
        {
            return false;
        }
        var value = FilterPropertySelector is null ? record : FilterPropertySelector(record);
        if (value is null)
        {
            return false;
        }
        foreach (var condition in FilterConditions)
        {
            if (Filter is not null ? Filter(value, condition) : GetFallbackFilter()?.Filter(value, condition) == true)
            {
                return true;
            }
        }
        return false;
    }

    private IValueFilter? GetFallbackFilter()
    {
        _fallbackFilter ??= ValueFilterFactory.BuildFilter(FallbackFilterMode);
        return _fallbackFilter;
    }
}

/// <summary>
/// The view requires all descriptions to match, in addition to its custom predicate.
/// </summary>
public sealed class FilterDescriptionList : ListDescriptionCollection<IListFilterDescription>
{
    /// <summary>
    /// Creates an independent rule collection.
    /// </summary>
    public FilterDescriptionList() { }

    internal FilterDescriptionList(ListCollectionView owner) => Attach(owner);
}