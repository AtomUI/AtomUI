using System.Reflection;

namespace AtomUI.Reflection;

internal static class FixedMemberReflection
{
    internal static ConstructorInfo RequireConstructor(ConstructorInfo? member, Type owner) =>
        member ?? throw new MissingMethodException(owner.FullName, ".ctor()");

    internal static FieldInfo RequireField(FieldInfo? member, Type owner, string name, Type fieldType)
    {
        var field = RequireField(member, owner, name);
        if (field.FieldType != fieldType)
        {
            throw new MissingFieldException(owner.FullName, $"{name} ({fieldType.FullName})");
        }
        return field;
    }

    internal static MethodInfo RequireMethod(MethodInfo? member, Type owner, string name) =>
        member ?? throw new MissingMethodException(owner.FullName, name);

    internal static FieldInfo RequireField(FieldInfo? member, Type owner, string name) =>
        member ?? throw new MissingFieldException(owner.FullName, name);

    internal static PropertyInfo RequireProperty(PropertyInfo? member, Type owner, string name) =>
        member ?? throw Missing(owner, name, "property");

    internal static EventInfo RequireEvent(EventInfo? member, Type owner, string name) =>
        member ?? throw Missing(owner, name, "event");

    private static MissingMemberException Missing(Type owner, string name, string kind) =>
        new($"The {kind} '{owner.FullName}.{name}' was not found.");
}
