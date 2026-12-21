using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using static Microsoft.CodeAnalysis.SymbolDisplayMemberOptions;
using static Microsoft.CodeAnalysis.SymbolDisplayMiscellaneousOptions;
using static Microsoft.CodeAnalysis.SymbolDisplayParameterOptions;

namespace AtomUI.Verification;

internal static class Symbols
{
    private static readonly SymbolDisplayFormat Diagnostic = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        memberOptions: SymbolDisplayMemberOptions.IncludeType | IncludeContainingType |
                       IncludeParameters | IncludeExplicitInterface | IncludeRef,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType | IncludeParamsRefOut,
        miscellaneousOptions: UseSpecialTypes | IncludeNullableReferenceTypeModifier);

    private static readonly SymbolDisplayFormat Signature = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters |
                         SymbolDisplayGenericsOptions.IncludeTypeConstraints |
                         SymbolDisplayGenericsOptions.IncludeVariance,
        memberOptions: SymbolDisplayMemberOptions.IncludeType | IncludeParameters | IncludeAccessibility |
                       SymbolDisplayMemberOptions.IncludeModifiers | IncludeExplicitInterface | IncludeRef | IncludeConstantValue,
        parameterOptions: IncludeDefaultValue | IncludeName | SymbolDisplayParameterOptions.IncludeType |
                          IncludeParamsRefOut | IncludeExtensionThis,
        propertyStyle: SymbolDisplayPropertyStyle.ShowReadWriteDescriptor,
        kindOptions: SymbolDisplayKindOptions.IncludeTypeKeyword | SymbolDisplayKindOptions.IncludeMemberKeyword,
        miscellaneousOptions: EscapeKeywordIdentifiers | UseSpecialTypes | IncludeNullableReferenceTypeModifier);

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args[0] == "scan")
        {
            ConsumerScan.Run();
            return;
        }
        if (args[0] == "surface")
        {
            ReadPackages(args[1]);
            return;
        }
        throw new ArgumentException("Unknown operation.");
    }

    private static void ReadPackages(string input)
    {
        var packages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(input))!;
        var assets = new List<(string Package, string Framework, PortableExecutableReference Image)>();
        foreach (var (package, path) in packages)
        {
            using var zip = ZipFile.OpenRead(path);
            foreach (var entry in zip.Entries)
            {
                var parts = entry.FullName.Split('/');
                if (parts.Length != 3 || parts[0] is not ("lib" or "ref") || !entry.Name.EndsWith(".dll"))
                {
                    continue;
                }
                using var stream = entry.Open();
                using var buffer = new MemoryStream();
                stream.CopyTo(buffer);
                assets.Add((package, parts[1], MetadataReference.CreateFromImage(buffer.ToArray())));
            }
        }
        // Without the core library Roslyn can interpret value types as nullable reference types.
        var platform = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Where(path => Path.GetFileName(path).StartsWith("System.", StringComparison.Ordinal))
            .Select(path => MetadataReference.CreateFromFile(path)).ToArray();
        foreach (var group in assets.GroupBy(asset => asset.Framework))
        {
            var compilation = CSharpCompilation.Create("Contracts",
                references: platform.Concat(group.Select(asset => asset.Image)));
            if (compilation.GetSpecialType(SpecialType.System_Boolean).TypeKind != TypeKind.Struct)
            {
                throw new InvalidDataException("Could not resolve the platform reference assemblies.");
            }
            foreach (var (package, framework, reference) in group)
            {
                var assembly = (IAssemblySymbol)compilation.GetAssemblyOrModuleSymbol(reference)!;
                foreach (var symbol in Exported(assembly.GlobalNamespace))
                {
                    var signature = symbol.ToDisplayString(Signature);
                    if (symbol is INamedTypeSymbol type)
                    {
                        signature += $" : {type.BaseType} {string.Join(", ", type.Interfaces)}";
                    }
                    Console.WriteLine(JsonSerializer.Serialize(new object?[]
                    {
                        package, framework, assembly.Name, symbol.GetDocumentationCommentId(), signature,
                        symbol.ContainingType?.GetDocumentationCommentId(), DiagnosticNames(symbol)
                    }));
                }
            }
        }
    }

    private static IEnumerable<string> DiagnosticNames(ISymbol symbol)
    {
        yield return symbol.ToDisplayString(Diagnostic);
        if (symbol is IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } field)
        {
            yield return field.ContainingType.Name + "." + field.Name;
        }
        if (symbol is IMethodSymbol method)
        {
            yield return method.ToDisplayString(Diagnostic.WithMemberOptions(
                Diagnostic.MemberOptions & ~SymbolDisplayMemberOptions.IncludeType));
        }
        IMethodSymbol?[] accessors = symbol switch
        {
            IPropertySymbol property => [property.GetMethod, property.SetMethod],
            IEventSymbol @event => [@event.AddMethod, @event.RemoveMethod],
            _ => []
        };
        foreach (var accessor in accessors)
        {
            if (accessor != null && accessor.DeclaredAccessibility != Accessibility.Private)
            {
                yield return accessor.ToDisplayString(Diagnostic);
            }
        }
    }

    private static IEnumerable<ISymbol> Exported(INamespaceOrTypeSymbol parent)
    {
        foreach (var member in parent.GetMembers())
        {
            if (member is not INamespaceSymbol)
            {
                if (member.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected
                    or Accessibility.ProtectedOrInternal) || member is IMethodSymbol { AssociatedSymbol: not null })
                {
                    continue;
                }
                yield return member;
            }
            if (member is INamespaceOrTypeSymbol nested)
            {
                foreach (var child in Exported(nested))
                {
                    yield return child;
                }
            }
        }
    }
}
