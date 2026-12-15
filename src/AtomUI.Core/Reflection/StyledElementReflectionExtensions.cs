using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia;

namespace AtomUI.Reflection;

internal static class StyledElementReflectionExtensions
{
    #region 反射信息定义
    
    private static readonly Lazy<PropertyInfo> TemplatedParentPropertyInfo = new(() =>
        FixedMemberReflection.RequireProperty(
            typeof(StyledElement).GetProperty("TemplatedParent", BindingFlags.Instance | BindingFlags.Public),
            typeof(StyledElement),
            "TemplatedParent"));

    private static readonly Lazy<MethodInfo> TemplatedParentThemeInvalidation = new(ResolveTemplatedParentThemeInvalidation);

    [DynamicDependency("OnTemplatedParentControlThemeChanged", typeof(StyledElement))]
    private static MethodInfo ResolveTemplatedParentThemeInvalidation()
    {
        return FixedMemberReflection.RequireMethod(
            typeof(StyledElement).GetMethod("OnTemplatedParentControlThemeChanged", BindingFlags.Instance | BindingFlags.NonPublic),
            typeof(StyledElement), "OnTemplatedParentControlThemeChanged");
    }
    
    private static readonly Lazy<FieldInfo> ImplicitTheme = new(static () =>
        FixedMemberReflection.RequireField(
            typeof(StyledElement).GetField("_implicitTheme", BindingFlags.Instance | BindingFlags.NonPublic),
            typeof(StyledElement), "_implicitTheme", typeof(Avalonia.Styling.ControlTheme)));

    private static readonly Lazy<Action<StyledElement>> Reevaluate = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(StyledElement).GetMethod("ReevaluateImplicitTheme", BindingFlags.Instance | BindingFlags.NonPublic,
                null, Type.EmptyTypes, null),
            typeof(StyledElement), "ReevaluateImplicitTheme()").CreateDelegate<Action<StyledElement>>());

    // Only an opted-in host has this method in its application-local Avalonia.Base.
    private delegate void InstallCallbacks(Func<StyledElement, bool> target,
        Func<StyledElement, object, object?> resource, Action<StyledElement> refresh);

    private static readonly Lazy<InstallCallbacks> Install = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(StyledElement).GetMethod("RegisterAtomUIScopedTheme", BindingFlags.Static | BindingFlags.NonPublic,
                null, [typeof(Func<StyledElement, bool>), typeof(Func<StyledElement, object, object>),
                       typeof(Action<StyledElement>)], null),
            typeof(StyledElement), "RegisterAtomUIScopedTheme(target, resource, refresh)").CreateDelegate<InstallCallbacks>());

    #endregion

    internal static void RegisterScopedTheme(Func<StyledElement, bool> target,
        Func<StyledElement, object, object?> resource, Action<StyledElement> refresh) =>
        Install.Value(target, resource, refresh);

    internal static void ReevaluateImplicitTheme(this StyledElement element) => Reevaluate.Value(element);

    internal static bool HasImplicitThemeCache(this StyledElement element) => ImplicitTheme.Value.GetValue(element) is not null;

    internal static void ClearImplicitThemeCache(this StyledElement element) => ImplicitTheme.Value.SetValue(element, null);

    
    public static void SetTemplatedParent(this StyledElement styledElement, AvaloniaObject? templateParent)
    {
        TemplatedParentPropertyInfo.Value.SetValue(styledElement, templateParent);
    }

    internal static void ReleaseTemplatedParentTheme(this StyledElement styledElement)
    {
        // Logical detach removes Style frames, but leaves TemplatedParentTheme
        // frames subscribed to the former owner. Use only at template retirement.
        TemplatedParentThemeInvalidation.Value.Invoke(styledElement, null);
    }
}
