using System.Reflection;
using AtomUI.Reflection;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

internal static class BindingBaseReflectionExtensions
{
    private static readonly Lazy<Func<object, object>> ShallowCopy = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic,
                null, Type.EmptyTypes, null),
            typeof(object), "MemberwiseClone()").CreateDelegate<Func<object, object>>());

    // Retain weak anchors and name scopes while allowing the editor to own its binding mode.
    internal static BindingBase CopyForEditing(this BindingBase binding) => (BindingBase)ShallowCopy.Value(binding);
}
