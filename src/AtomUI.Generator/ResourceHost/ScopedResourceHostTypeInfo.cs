namespace AtomUI.Generator.ResourceHost;

internal sealed class ScopedResourceHostTypeInfo
{
    public ScopedResourceHostTypeInfo(
        string? @namespace,
        string accessibility,
        string typeName,
        bool useExplicitInterfaceImplementation)
    {
        Namespace     = @namespace;
        Accessibility = accessibility;
        TypeName      = typeName;
        UseExplicitInterfaceImplementation = useExplicitInterfaceImplementation;
    }

    public string? Namespace { get; }

    public string Accessibility { get; }

    public string TypeName { get; }

    public bool UseExplicitInterfaceImplementation { get; }
}
