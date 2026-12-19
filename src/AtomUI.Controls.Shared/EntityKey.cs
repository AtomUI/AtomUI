using System.Globalization;
using AtomUI.Utils;

namespace AtomUI.Controls;

/// <summary>
/// The text key of a data item, such as a list item, a tree node, a menu item or a navigation route.
/// Two keys are equal when their texts match exactly. Use a nullable key to distinguish a missing key
/// from an empty key. String comparisons are available on typed operands only.
/// </summary>
public readonly struct EntityKey : IEquatable<EntityKey>
{
    private readonly string? _value;

    public EntityKey()
    {
        _value = string.Empty;
    }
    
    /// <summary>
    /// Creates a key whose text is <paramref name="value" />, stored as given. Texts that differ in case or in
    /// white space give different keys.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// The supplied text is null.
    /// </exception>
    public EntityKey(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _value = value;
    }

    /// <summary>
    /// The key text. Both the default value and the parameterless constructor yield an empty string.
    /// </summary>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Returns a value that indicates whether this key and <paramref name="other" /> have the same text.
    /// </summary>
    public bool Equals(EntityKey other)
    {
        return Equals(other.Value);
    }

    /// <summary>
    /// Compares the key to text using ordinal comparison. Null never matches a key.
    /// </summary>
    public bool Equals(string? other)
    {
        return string.Equals(Value, other, StringComparison.Ordinal);
    }

    /// <summary>
    /// Returns true only for an <see cref="EntityKey" /> with the same text.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is EntityKey other && Equals(other);
    }

    /// <summary>
    /// Returns the hash code of the key text.
    /// </summary>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// Returns a value that indicates whether <paramref name="left" /> and <paramref name="right" /> have the same
    /// text.
    /// </summary>
    public static bool operator ==(EntityKey left, EntityKey right)
    {
        return left.Equals(right);
    }

    /// <summary>
    /// Returns a value that indicates whether <paramref name="left" /> and <paramref name="right" /> differ in text.
    /// </summary>
    public static bool operator !=(EntityKey left, EntityKey right)
    {
        return !left.Equals(right);
    }

    /// <summary>
    /// Returns a value that indicates whether the text of <paramref name="left" /> equals <paramref name="right" />.
    /// </summary>
    public static bool operator ==(EntityKey left, string? right)
    {
        return left.Equals(right);
    }

    /// <summary>
    /// Returns a value that indicates whether the text of <paramref name="left" /> differs from
    /// <paramref name="right" />.
    /// </summary>
    public static bool operator !=(EntityKey left, string? right)
    {
        return !left.Equals(right);
    }

    /// <summary>
    /// Returns whether the text matches the key. Null never matches.
    /// </summary>
    public static bool operator ==(string? left, EntityKey right) => right.Equals(left);

    /// <summary>
    /// Returns whether the text differs from the key.
    /// </summary>
    public static bool operator !=(string? left, EntityKey right) => !right.Equals(left);

    /// <summary>
    /// Creates a key whose text is <paramref name="value" />.
    /// </summary>
    public static implicit operator EntityKey(string value)
    {
        return new EntityKey(value);
    }
    
    /// <summary>
    /// Converts text to a nullable key, preserving a missing value.
    /// </summary>
    public static implicit operator EntityKey?(string? value)
    {
        return value is null ? default(EntityKey?) : new EntityKey(value);
    }

    /// <summary>
    /// Returns the key text.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }
    
    /// <summary>
    /// Converts the string form of a key to an <see cref="EntityKey" />.
    /// </summary>
    /// <param name="s">
    /// The key text. Leading and trailing white space is ignored.
    /// </param>
    /// <exception cref="System.FormatException">
    /// <paramref name="s" /> is empty or holds more than one token, for example text that contains white space or a
    /// comma.
    /// </exception>
    public static EntityKey Parse(string s)
    {
        using (var tokenizer = new SpanStringTokenizer(s, CultureInfo.InvariantCulture, exceptionMessage: "Invalid EntityKey."))
        {
            return new EntityKey(
                tokenizer.ReadString()
            );
        }
    }
}