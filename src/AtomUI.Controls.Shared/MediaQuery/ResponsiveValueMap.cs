using System.Collections.ObjectModel;

namespace AtomUI.Controls;

/// <summary>
/// A value that either holds for every breakpoint or is picked per breakpoint; the responsive row information of
/// <c>Grid</c> in AtomUI.Controls keeps its values in it.
/// </summary>
/// <typeparam name="T">
/// Type of the value that is resolved for a breakpoint.
/// </typeparam>
/// <remarks>
/// A scalar map ignores the breakpoint. A breakpoint map holds the value of the largest breakpoint in
/// <c>ResponsiveBreakpoints.Descending</c> that is not above the current one and has a value; when there is none,
/// <c>Resolve</c> returns the fallback and <c>TryResolve</c> returns <see langword="false" />. The dictionary
/// given to the constructor is copied.
/// </remarks>
internal readonly record struct ResponsiveValueMap<T>
{
    private readonly IReadOnlyDictionary<MediaBreakPoint, T>? _values;

    public ResponsiveValueMap(T scalar)
    {
        IsScalar = true;
        Scalar = scalar;
        _values = null;
    }

    public ResponsiveValueMap(IReadOnlyDictionary<MediaBreakPoint, T> values)
    {
        IsScalar = false;
        Scalar = default;
        _values = new ReadOnlyDictionary<MediaBreakPoint, T>(new Dictionary<MediaBreakPoint, T>(values));
    }

    public bool IsScalar { get; }

    public T? Scalar { get; }

    public bool Equals(ResponsiveValueMap<T> other)
    {
        if (IsScalar != other.IsScalar)
        {
            return false;
        }
        if (IsScalar)
        {
            return EqualityComparer<T>.Default.Equals(Scalar, other.Scalar);
        }
        if (ReferenceEquals(_values, other._values))
        {
            return true;
        }
        if (_values is null || other._values is null || _values.Count != other._values.Count)
        {
            return false;
        }

        foreach (var (key, value) in _values)
        {
            if (!other._values.TryGetValue(key, out var candidate) ||
                !EqualityComparer<T>.Default.Equals(value, candidate))
            {
                return false;
            }
        }
        return true;
    }

    public override int GetHashCode()
    {
        if (IsScalar)
        {
            return HashCode.Combine(true, Scalar);
        }

        var hash = new HashCode();
        hash.Add(false);
        if (_values is not null)
        {
            foreach (var key in ResponsiveBreakpoints.Ascending)
            {
                if (_values.TryGetValue(key, out var value))
                {
                    hash.Add(key);
                    hash.Add(value);
                }
            }
        }
        return hash.ToHashCode();
    }

    public T Resolve(MediaBreakPoint current, T fallback)
    {
        if (IsScalar)
        {
            return Scalar!;
        }

        if (_values is null)
        {
            return fallback;
        }

        foreach (var breakPoint in ResponsiveBreakpoints.Descending)
        {
            if (current >= breakPoint && _values.TryGetValue(breakPoint, out var value))
            {
                return value;
            }
        }

        return fallback;
    }

    public bool TryResolve(MediaBreakPoint current, out T value)
    {
        if (IsScalar)
        {
            value = Scalar!;
            return true;
        }

        if (_values is not null)
        {
            foreach (var breakPoint in ResponsiveBreakpoints.Descending)
            {
                if (current >= breakPoint && _values.TryGetValue(breakPoint, out value!))
                {
                    return true;
                }
            }
        }

        value = default!;
        return false;
    }
}
