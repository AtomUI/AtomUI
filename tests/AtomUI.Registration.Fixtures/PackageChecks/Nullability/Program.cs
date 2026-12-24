using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

// Usage: Nullability <references file> <package>...
// Reports every externally visible position of the packages whose type is unresolved or has no nullable annotation.
var references = File.ReadAllLines(args[0])
                     .Select(line => line.Split('|', 2))
                     .Select(parts => (Package: parts[0], Image: MetadataReference.CreateFromFile(parts[1])))
                     .ToArray();
var compilation = CSharpCompilation.Create("Scan", references: references.Select(reference => reference.Image));
var scan = new NullabilityScan();
var packages = args.Skip(1).ToHashSet(StringComparer.OrdinalIgnoreCase);
var scanned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
foreach (var (package, image) in references)
{
    if (packages.Contains(package))
    {
        scan.Visit(((IAssemblySymbol)compilation.GetAssemblyOrModuleSymbol(image)!).GlobalNamespace);
        scanned.Add(package);
    }
}
foreach (var problem in scan.Problems)
{
    Console.WriteLine(problem);
}
foreach (var package in packages.Except(scanned, StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine($"NOT SCANNED {package}");
}
Console.WriteLine($"NULLABILITY packages={scanned.Count} members={scan.Members} positions={scan.Positions} " +
                  $"generated={scan.Generated} problems={scan.Problems.Count}");
return scan.Problems.Count == 0 && scanned.Count == packages.Count && scan.Positions > 0 ? 0 : 1;

/// <summary>
/// Walks the public and protected members of an assembly and checks the annotation of each type position.
/// </summary>
internal sealed class NullabilityScan
{
    public SortedSet<string> Problems { get; } = new(StringComparer.Ordinal);
    public int Members { get; private set; }
    public int Positions { get; private set; }
    public int Generated { get; private set; }

    public void Visit(INamespaceOrTypeSymbol container)
    {
        foreach (var symbol in container.GetMembers())
        {
            if (symbol is INamespaceSymbol child)
            {
                Visit(child);
                continue;
            }
            if (symbol.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected
                or Accessibility.ProtectedOrInternal))
            {
                continue;
            }
            Members++;
            switch (symbol)
            {
                case INamedTypeSymbol type:
                    CheckType(type);
                    break;
                case IMethodSymbol { AssociatedSymbol: null, IsImplicitlyDeclared: false } method:
                    CheckMethod(method, method);
                    break;
                case IPropertySymbol property:
                    Check(property, property.Type, property.NullableAnnotation, "type");
                    foreach (var parameter in property.Parameters)
                    {
                        Check(property, parameter.Type, parameter.NullableAnnotation, parameter.Name);
                    }
                    break;
                case IFieldSymbol { ContainingType.TypeKind: not TypeKind.Enum } field:
                    Check(field, field.Type, field.NullableAnnotation, "type");
                    break;
                case IEventSymbol @event:
                    Check(@event, @event.Type, @event.NullableAnnotation, "type");
                    break;
            }
        }
    }

    private void CheckType(INamedTypeSymbol type)
    {
        CheckConstraints(type, type.TypeParameters);
        foreach (var contract in type.Interfaces)
        {
            CheckArguments(type, contract, "interface");
        }
        if (type.BaseType is { } baseType)
        {
            CheckArguments(type, baseType, "base");
        }
        if (type.TypeKind == TypeKind.Delegate)
        {
            CheckMethod(type, type.DelegateInvokeMethod!);
        }
        else
        {
            Visit(type);
        }
    }

    private void CheckMethod(ISymbol owner, IMethodSymbol method)
    {
        if (!method.ReturnsVoid)
        {
            Check(owner, method.ReturnType, method.ReturnNullableAnnotation, "return");
        }
        foreach (var parameter in method.Parameters)
        {
            Check(owner, parameter.Type, parameter.NullableAnnotation, parameter.Name);
        }
        CheckConstraints(owner, method.TypeParameters);
    }

    private void CheckConstraints(ISymbol owner, IEnumerable<ITypeParameterSymbol> parameters)
    {
        foreach (var parameter in parameters)
        {
            if (parameter is { HasReferenceTypeConstraint: true, ReferenceTypeConstraintNullableAnnotation: NullableAnnotation.None })
            {
                Report(owner, $"class constraint of {parameter}");
            }
            for (var i = 0; i < parameter.ConstraintTypes.Length; i++)
            {
                Check(owner, parameter.ConstraintTypes[i], parameter.ConstraintNullableAnnotations[i], $"constraint of {parameter}");
            }
        }
    }

    private void CheckArguments(ISymbol owner, INamedTypeSymbol type, string position)
    {
        for (var i = 0; i < type.TypeArguments.Length; i++)
        {
            if (!SymbolEqualityComparer.Default.Equals(type.TypeArguments[i], type.TypeParameters[i]))
            {
                Check(owner, type.TypeArguments[i], type.TypeArgumentNullableAnnotations[i], position);
            }
        }
    }

    private void Check(ISymbol owner, ITypeSymbol type, NullableAnnotation annotation, string position)
    {
        Positions++;
        if (type.TypeKind == TypeKind.Error)
        {
            Problems.Add($"UNRESOLVED {owner.GetDocumentationCommentId()} {position}: {type}");
            return;
        }
        if (type.IsReferenceType && annotation == NullableAnnotation.None)
        {
            Report(owner, $"{position}: {type}");
        }
        if (type is IArrayTypeSymbol array)
        {
            Check(owner, array.ElementType, array.ElementNullableAnnotation, position + "[]");
        }
        if (type is INamedTypeSymbol named)
        {
            CheckArguments(owner, named, position + "<>");
        }
    }

    private void Report(ISymbol owner, string position)
    {
        // The XAML compiler and the record members emitted by Roslyn are not written by AtomUI or its generators.
        if (IsEmittedByCompiler(owner, position))
        {
            Generated++;
        }
        else
        {
            Problems.Add($"OBLIVIOUS {owner.GetDocumentationCommentId()} {position}");
        }
    }

    private static bool IsEmittedByCompiler(ISymbol owner, string position)
    {
        var top = owner;
        while (top.ContainingType is not null)
        {
            top = top.ContainingType;
        }
        return top.ContainingNamespace?.ToString()?.StartsWith("CompiledAvaloniaXaml", StringComparison.Ordinal) == true ||
               owner.Name.StartsWith("!Xaml", StringComparison.Ordinal) ||
               owner.GetAttributes().Any(attribute => attribute.AttributeClass?.Name == "CompilerGeneratedAttribute") ||
               owner is INamedTypeSymbol { IsRecord: true } && position.StartsWith("interface", StringComparison.Ordinal);
    }
}
