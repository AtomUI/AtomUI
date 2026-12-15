using AtomUI.Reflection;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests;

/// <summary>
/// Checks exact member resolution and diagnostics shared by framework adapters.
/// </summary>
public class FixedMemberReflectionTests
{
    /// <summary>
    /// A fixed adapter must fail before mutating a field whose type has changed.
    /// </summary>
    [Fact]
    public void Constructors_and_field_types_are_checked_at_resolution()
    {
        var owner = typeof(object);
        var constructor = owner.GetConstructor(Type.EmptyTypes);
        FixedMemberReflection.RequireConstructor(constructor, owner).ShouldBeSameAs(constructor);
        Should.Throw<MissingMethodException>(() => FixedMemberReflection.RequireConstructor(null, owner))
            .Message.ShouldContain("System.Object..ctor()");
        var field = typeof(string).GetField(nameof(string.Empty));
        FixedMemberReflection.RequireField(field, typeof(string), nameof(string.Empty), typeof(string)).ShouldBeSameAs(field);
        Should.Throw<MissingFieldException>(() =>
                FixedMemberReflection.RequireField(field, typeof(string), nameof(string.Empty), typeof(int)))
            .Message.ShouldContain("System.String.Empty");
    }

    /// <summary>
    /// Accepts an already resolved method, field, property or event without replacing it.
    /// </summary>
    [Fact]
    public void Validators_Return_Resolved_Members()
    {
        var method = typeof(string).GetMethod(nameof(string.ToString), Type.EmptyTypes);
        var field = typeof(string).GetField(nameof(string.Empty));
        var property = typeof(string).GetProperty(nameof(string.Length));
        var eventInfo = typeof(AppDomain).GetEvent(nameof(AppDomain.AssemblyLoad));

        FixedMemberReflection.RequireMethod(method, typeof(string), nameof(string.ToString)).ShouldBeSameAs(method);
        FixedMemberReflection.RequireField(field, typeof(string), nameof(string.Empty)).ShouldBeSameAs(field);
        FixedMemberReflection.RequireProperty(property, typeof(string), nameof(string.Length)).ShouldBeSameAs(property);
        FixedMemberReflection.RequireEvent(eventInfo, typeof(AppDomain), nameof(AppDomain.AssemblyLoad)).ShouldBeSameAs(eventInfo);
    }

    /// <summary>
    /// Requires the failure to identify the declaring type, requested member and kind of lookup.
    /// </summary>
    [Fact]
    public void Validators_Throw_The_Member_Specific_Exception_With_Context()
    {
        Should.Throw<MissingMethodException>(() =>
                FixedMemberReflection.RequireMethod(null, typeof(string), "MissingMethod"))
            .Message.ShouldContain("System.String.MissingMethod");
        Should.Throw<MissingFieldException>(() =>
                FixedMemberReflection.RequireField(null, typeof(string), "MissingField"))
            .Message.ShouldContain("System.String.MissingField");
        Should.Throw<MissingMemberException>(() =>
                FixedMemberReflection.RequireProperty(null, typeof(string), "MissingProperty"))
            .Message.ShouldContain("System.String.MissingProperty");
        Should.Throw<MissingMemberException>(() =>
                FixedMemberReflection.RequireEvent(null, typeof(string), "MissingEvent"))
            .Message.ShouldContain("System.String.MissingEvent");
    }
}
