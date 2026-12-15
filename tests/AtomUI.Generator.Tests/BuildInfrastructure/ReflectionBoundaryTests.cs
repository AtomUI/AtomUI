using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shouldly;
using Xunit;

namespace AtomUI.Generator.Tests.BuildInfrastructure;

/// <summary>
/// Guards the fixed-member boundary shared by the runtime packages and Gallery hosts.
/// </summary>
public class ReflectionBoundaryTests
{
    /// <summary>
    /// Verifies hand-written code without relying on the developer's active target framework.
    /// </summary>
    [Fact]
    public void Runtime_access_stays_inside_reviewed_adapters()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "AtomUI.slnx")))
        {
            root = root.Parent;
        }
        var repo = root?.FullName ?? throw new DirectoryNotFoundException("Cannot locate AtomUI.slnx.");
        var violations = new List<string>();
        foreach (var path in new[] { "src", "controlgallery", "tools" })
        {
            foreach (var file in Directory.EnumerateFiles(Path.Combine(repo, path), "*.cs", SearchOption.AllDirectories))
            {
                var name = Path.GetRelativePath(repo, file).Replace('\\', '/');
                if (name.Contains("/obj/") || name.Contains("/bin/") || name.Contains("/GeneratedFiles/"))
                {
                    continue;
                }

                var source = File.ReadAllText(file);
                if (source.Contains("UnsafeAccessor") || source.Contains("NonPublic") ||
                    source.Contains("DynamicDependency") || source.Contains("DynamicallyAccessedMembers") ||
                    source.Contains("CreateInstance") || source.Contains("InfoOrThrow") ||
                    source.Contains("SuppressMessage") || source.Contains("MakeGeneric") || source.Contains("DynamicMethod"))
                {
                    violations.AddRange(Inspect(name, source));
                }
            }
        }
        violations.ShouldBeEmpty();
    }

    /// <summary>
    /// Resolves aliases and ignores comments, literals and independent APIs with similar names.
    /// </summary>
    [Fact]
    public void Recognizes_qualified_and_aliased_access()
    {
        const string source = """
            using Fetch = System.Runtime.CompilerServices.UnsafeAccessorAttribute;
            using Flags = System.Reflection.BindingFlags;
            using Members = System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes;
            class Sample {
                // UnsafeAccessor
                const string Value = "BindingFlags.NonPublic";
                [Fetch(default)] static extern void A();
                [global::System.Runtime.CompilerServices.UnsafeAccessor(default)] static extern void B();
                [System.Diagnostics.CodeAnalysis.DynamicDependency(Members.NonPublicFields, typeof(Sample))]
                void C() { var f = Flags.NonPublic; System.Activator.CreateInstance(typeof(Sample), true); }
            }
            """;
        Inspect("src/Sample.cs", source).Count().ShouldBe(5);
        Inspect("src/Sample.cs", "class Sample { string Value = \"UnsafeAccessor\"; }").ShouldBeEmpty();
    }

    /// <summary>
    /// Protects disabled platform code, static imports and tool-only entry points.
    /// </summary>
    [Fact]
    public void Platform_conditions_and_static_imports_cannot_hide_private_access()
    {
        const string source = """
            using static System.Reflection.BindingFlags;
            using static System.Activator;
            class Sample {
            #if PLATFORM
                [System.Runtime.CompilerServices.UnsafeAccessorAttribute(default)]
                private static extern void Call();
            #endif
                void Use() { var f = NonPublic; CreateInstance(typeof(Sample), true); }
            }
            """;
        Inspect("src/Sample.cs", source).Count().ShouldBe(3);
        Inspect("tools/Sample.cs", source).Count().ShouldBe(1);
    }

    private static IEnumerable<string> Inspect(string file, string source)
    {
        var root = CSharpSyntaxTree.ParseText(source).GetRoot();
        // The repository targets several TFMs. Inspect both sides of platform directives
        // without parsing text that only looks like a directive inside a literal or comment.
        var directives = root.DescendantTrivia().Where(t => t.IsDirective).ToArray();
        if (directives.Length != 0)
        {
            root = CSharpSyntaxTree.ParseText(root.ReplaceTrivia(directives,
                (original, _) => SyntaxFactory.EndOfLine("\n")).ToFullString()).GetRoot();
        }
        var imports = root.DescendantNodes().OfType<UsingDirectiveSyntax>().ToList();
        var aliases = imports
            .Where(u => u.Alias != null && u.Name != null)
            .ToLookup(u => u.Alias!.Name.Identifier.ValueText, u => u.Name!.GetLastToken().ValueText);
        bool Is(string token, string name) => token == name || aliases[token].Contains(name);
        string At(SyntaxNode node) => $"{file}:{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1} {node}";
        var tool = file.StartsWith("tools/", StringComparison.Ordinal);
        var adapter = file.EndsWith("ReflectionExtensions.cs", StringComparison.Ordinal) ||
                      file is "src/AtomUI.Core/Reflection/RenderLoopReflection.cs" or
                          "src/AtomUI.Core/Reflection/GlobalClockReflection.cs" or
                          "src/AtomUI.Core/Reflection/GridMeasureCacheCompatibility.cs" or
                          "src/AtomUI.Native/Linux/WaylandInitialScaling.cs" or
                          "src/AtomUI.Native/Linux/WaylandPointerFocus.cs" or
                          "src/AtomUI.Native/Linux/WaylandPopupShadowInputRegion.cs" or
                          "src/AtomUI.Native/Linux/Rendering/WaylandFramePacingCompatibility.cs";
        var compatibility = file is "src/AtomUI.Core/Reflection/ObjectExtension.cs" or
            "src/AtomUI.Core/Reflection/TypeMemberExtension.cs";
        foreach (var import in imports.Where(u => !u.GlobalKeyword.IsKind(SyntaxKind.None)))
        {
            if (import.Name?.GetLastToken().ValueText is "UnsafeAccessor" or "UnsafeAccessorAttribute")
            {
                yield return At(import);
            }
        }
        foreach (var attribute in root.DescendantNodes().OfType<AttributeSyntax>())
        {
            var name = attribute.Name.GetLastToken().ValueText;
            if (Is(name, "UnsafeAccessor") || Is(name, "UnsafeAccessorAttribute"))
            {
                yield return At(attribute);
            }
            if (tool)
            {
                continue;
            }
            if (Is(name, "DynamicDependency") || Is(name, "DynamicDependencyAttribute") ||
                !compatibility && (Is(name, "DynamicallyAccessedMembers") || Is(name, "DynamicallyAccessedMembersAttribute")))
            {
                var argument = attribute.ArgumentList?.Arguments.FirstOrDefault()?.Expression;
                if (argument?.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(n =>
                    n.Identifier.ValueText.StartsWith("NonPublic", StringComparison.Ordinal) ||
                    n.Identifier.ValueText is "All" or "PublicFields" or "PublicMethods" or "PublicProperties") == true)
                {
                    yield return At(attribute);
                }
            }
            if (Is(name, "UnconditionalSuppressMessage") || Is(name, "UnconditionalSuppressMessageAttribute"))
            {
                var method = attribute.FirstAncestorOrSelf<MethodDeclarationSyntax>()?.Identifier.ValueText;
                var id = attribute.ArgumentList?.Arguments.ElementAtOrDefault(1)?.Expression.GetFirstToken().ValueText;
                if (file == "src/AtomUI.Icons.AntDesign/AntDesignIconProvider.Factory.g.cs" &&
                    id == "IL2063" && method?.StartsWith("GetIconType", StringComparison.Ordinal) == true)
                {
                    continue;
                }
                if ((file, method, id) is not
                    ("src/AtomUI.Controls.Shared/Data/DataMemberAccessors/DataMemberRuntimeComparerFactory.cs", "GetRuntimeGeneratedComparer", "IL3050") and not
                    ("src/AtomUI.Controls.Shared/Data/ListCollectionViews/ListCollectionView.Editing.cs", "FindConstructor", "IL2075") and not
                    ("src/AtomUI.Controls.Shared/Data/ListCollectionViews/ListSortDescription.cs", "Initialize" or "GetValue", "IL2026") and not
                    ("src/AtomUI.Toolkits.GalleryBase/Shell/GalleryMediaBreakPointResolver.cs", "ReadWidth", "IL2026") &&
                    id?.StartsWith("IL", StringComparison.Ordinal) == true)
                {
                    yield return At(attribute);
                }
            }
        }

        if (tool)
        {
            yield break;
        }
        var staticTypes = imports.Where(u => u.StaticKeyword.IsKind(SyntaxKind.StaticKeyword))
            .Select(u => u.Name?.GetLastToken().ValueText).ToHashSet();
        foreach (var id in root.DescendantNodes().OfType<IdentifierNameSyntax>())
        {
            if (id.Parent is MemberAccessExpressionSyntax)
            {
                continue;
            }
            if ((id.Identifier.ValueText == "NonPublic" && staticTypes.Contains("BindingFlags") && !adapter && !compatibility) ||
                (id.Identifier.ValueText == "CreateInstance" && staticTypes.Contains("Activator")))
            {
                yield return At(id);
            }
        }
        foreach (var access in root.DescendantNodes().OfType<MemberAccessExpressionSyntax>())
        {
            var receiver = access.Expression.GetLastToken().ValueText;
            var name = access.Name.Identifier.ValueText;
            if (Is(receiver, "BindingFlags") && name == "NonPublic" && !adapter && !compatibility)
            {
                var lookup = access.FirstAncestorOrSelf<InvocationExpressionSyntax>();
                var field = lookup?.ArgumentList.Arguments.FirstOrDefault()?.Expression.GetFirstToken().ValueText;
                if ((file, field) is not ("src/AtomUI.Controls/Buttons/AbstractIconButton.cs", "_isFlyoutOpen")
                    and not ("src/AtomUI.Controls/Input/TextBoxEdit.cs", "_textMutationKind"))
                {
                    yield return At(access);
                }
            }
            if (!compatibility && name is "GetFieldInfoOrThrow" or "GetPropertyInfoOrThrow" or "GetEventInfoOrThrow" or "GetMethodInfoOrThrow")
            {
                yield return At(access);
            }
            if (Is(receiver, "Activator") && name == "CreateInstance" ||
                name is "MakeGenericType" or "MakeGenericMethod" &&
                !(file == "src/AtomUI.Controls.Shared/Data/DataMemberAccessors/DataMemberRuntimeComparerFactory.cs" &&
                  access.FirstAncestorOrSelf<MethodDeclarationSyntax>()?.Identifier.ValueText == "GetRuntimeGeneratedComparer"))
            {
                yield return At(access);
            }
        }
        foreach (var creation in root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
        {
            if (Is(creation.Type.GetLastToken().ValueText, "DynamicMethod"))
            {
                yield return At(creation);
            }
        }
    }
}
