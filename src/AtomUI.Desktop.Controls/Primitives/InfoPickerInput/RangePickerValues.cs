using Avalonia;
using Avalonia.Diagnostics;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Synchronizes a range and its independently bound endpoints. Only a settled pair reaches the
/// editor and form. The date and time pickers use different representations for an incomplete pair.
/// </summary>
internal sealed class RangePickerValues<T, TRange>(
    RangeInfoPickerInput owner,
    StyledProperty<T?> startProperty,
    StyledProperty<T?> endProperty,
    StyledProperty<TRange> rangeProperty,
    Func<TRange, (T? Start, T? End)> split,
    Func<T?, T?, TRange> combine,
    Action? onChanged = null)
    where T : struct
{
    private (T? Start, T? End) _committed;
    private (T? Start, T? End) _pending;
    private AvaloniaProperty? _writing;
    private bool _updating;
    private bool _replaced;

    internal void Initialize(T? defaultStart = null, T? defaultEnd = null)
    {
        if (_replaced)
        {
            return;
        }

        if (HasExplicitRange())
        {
            Synchronize(split(owner.GetValue(rangeProperty)));
        }
        else
        {
            Synchronize((owner.IsSet(startProperty) ? owner.GetValue(startProperty) : defaultStart,
                owner.IsSet(endProperty) ? owner.GetValue(endProperty) : defaultEnd));
        }
    }

    // SetCurrentValue projects the endpoints onto the range without supplying a new value source.
    // At initialization an explicit whole value, including a bound null, wins in either assignment order.
    private bool HasExplicitRange() =>
        owner.IsSet(rangeProperty) && !owner.GetDiagnostic(rangeProperty).IsOverriddenCurrentValue;

    internal void Replace(T? start, T? end)
    {
        _replaced = true;
        Synchronize((start, end));
    }

    internal void OnPropertyChanged(AvaloniaProperty property)
    {
        if (_writing == property)
        {
            // Consume just our own notification. Even a write to the same property by a binding
            // or a listener during this update is a new request.
            _writing = null;
            return;
        }

        if (property == rangeProperty)
        {
            Synchronize(split(owner.GetValue(rangeProperty)));
        }
        else if (!owner.IsInitialized && !_updating && HasExplicitRange())
        {
            // Wait for initialization so a binding can finish delivering its initial endpoint.
            return;
        }
        else if (property == startProperty)
        {
            Synchronize((owner.GetValue(startProperty), _pending.End));
        }
        else
        {
            Synchronize((_pending.Start, owner.GetValue(endProperty)));
        }
    }

    private void Synchronize((T? Start, T? End) pair)
    {
        _pending = pair;
        if (_updating)
        {
            return;
        }

        _updating = true;
        try
        {
            do
            {
                pair = _pending;
                Write(startProperty, pair.Start);
                Write(endProperty, _pending.End);
                if (pair.Equals(_pending))
                {
                    Write(rangeProperty, combine(pair.Start, pair.End));
                }
            }
            while (!pair.Equals(_pending));
        }
        finally
        {
            _writing = null;
            _updating = false;
        }

        if (!_committed.Equals(pair))
        {
            _committed = pair;
            onChanged?.Invoke();
        }
    }

    private void Write<TProperty>(StyledProperty<TProperty> property, TProperty value)
    {
        if (!EqualityComparer<TProperty>.Default.Equals(owner.GetValue(property), value))
        {
            _writing = property;
            owner.SetCurrentValue(property, value);
            _writing = null;
        }
    }
}
