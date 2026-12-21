using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AtomUI.Verification;

internal sealed class ConsumerScan
{
    private readonly Dictionary<IAssemblySymbol, string> _packages = new(SymbolEqualityComparer.Default);
    private readonly HashSet<string> _names;
    private readonly HashSet<string> _ids;
    private readonly HashSet<string> _markupMembers;
    private readonly HashSet<(string Id, string File, int Line, int Column)> _seen = [];
    private readonly CSharpCompilation _compilation;

    private ConsumerScan(JsonElement input)
    {
        _ids = input.GetProperty("symbols").Deserialize<HashSet<string>>()!;
        _names = _ids.Select(id => id.Split('(')[0].Split('.').Last().Split((char)96)[0]).ToHashSet();
        _markupMembers = _ids.Where(id => id.StartsWith("P:") || id.StartsWith("E:"))
            .Select(id => id.Split('(')[0].Split('.').Last()).ToHashSet();
        var defines = input.GetProperty("defines").GetString()!.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var options = new CSharpParseOptions(preprocessorSymbols: defines);
        var trees = input.GetProperty("sources").Deserialize<string[]>()!.Select(
            file => CSharpSyntaxTree.ParseText(File.ReadAllText(file), options, file));
        var references = input.GetProperty("references").Deserialize<Dictionary<string, string>>()!;
        _compilation = CSharpCompilation.Create("Consumer", trees,
            references.Keys.Select(path => MetadataReference.CreateFromFile(path)));
        foreach (var reference in _compilation.References)
        {
            var package = references[reference.Display!];
            if (package != "" && _compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol assembly)
            {
                _packages.Add(assembly, package);
            }
        }
    }

    public static void Run()
    {
        using var input = JsonDocument.Parse(Console.OpenStandardInput());
        var scan = new ConsumerScan(input.RootElement);
        foreach (var tree in scan._compilation.SyntaxTrees)
        {
            scan.ScanCode(tree);
        }
        foreach (var file in input.RootElement.GetProperty("markup").Deserialize<string[]>()!)
        {
            scan.ScanMarkup(file);
        }
    }

    private static void Pending(string file, int line, int column, string reason)
    {
        Console.WriteLine(JsonSerializer.Serialize(new { file, line, column, reason }));
    }

    private void Record(ISymbol symbol, string file, int line, int column)
    {
        var id = symbol.OriginalDefinition.GetDocumentationCommentId();
        if (id != null && _ids.Contains(id) && _seen.Add((id, file, line, column)))
        {
            if (!_packages.TryGetValue(symbol.ContainingAssembly, out var package))
            {
                Pending(file, line, column, $"Unverified assembly for {id}");
                return;
            }
            Console.WriteLine(JsonSerializer.Serialize(new { id, package, file, line, column }));
        }
    }

    private void RecordTypes(INamedTypeSymbol? type, string file, int line, int column)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            Record(current, file, line, column);
        }
        if (type != null)
        {
            foreach (var contract in type.AllInterfaces)
            {
                Record(contract, file, line, column);
            }
        }
    }

    private void RecordMember(ISymbol symbol, string file, int line, int column)
    {
        if (symbol is IMethodSymbol { ReducedFrom: { } original })
        {
            symbol = original;
        }
        Record(symbol, file, line, column);
        RecordTypes(symbol.ContainingType, file, line, column);
        ISymbol? parent = symbol switch
        {
            IMethodSymbol method => method.OverriddenMethod,
            IPropertySymbol property => property.OverriddenProperty,
            IEventSymbol @event => @event.OverriddenEvent,
            _ => null
        };
        if (parent != null)
        {
            RecordMember(parent, file, line, column);
        }
    }

    private void ScanCode(SyntaxTree tree)
    {
        var model = _compilation.GetSemanticModel(tree);
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            if (node is BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or
                BinaryExpressionSyntax or PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax or
                CastExpressionSyntax or ElementAccessExpressionSyntax)
            {
                var member = model.GetSymbolInfo(node).Symbol;
                if (member is IMethodSymbol or IPropertySymbol)
                {
                    var at = node.GetLocation().GetLineSpan().StartLinePosition;
                    RecordMember(member, tree.FilePath, at.Line + 1, at.Character + 1);
                }
            }
            if (node is BaseMethodDeclarationSyntax or BasePropertyDeclarationSyntax)
            {
                var declaration = model.GetDeclaredSymbol(node);
                if (declaration?.IsOverride == true)
                {
                    var at = node.GetLocation().GetLineSpan().StartLinePosition;
                    RecordMember(declaration, tree.FilePath, at.Line + 1, at.Character + 1);
                }
            }
            if (node is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.StringLiteralExpression)
                && _names.Contains(literal.Token.ValueText))
            {
                var start = literal.GetLocation().GetLineSpan().StartLinePosition;
                Pending(tree.FilePath, start.Line + 1, start.Character + 1,
                    "String reference: " + literal.Token.ValueText);
            }
            if (node is not SimpleNameSyntax name)
            {
                continue;
            }
            var text = name.Identifier.ValueText;
            var position = name.GetLocation().GetLineSpan().StartLinePosition;
            int line = position.Line + 1;
            int column = position.Character + 1;
            var symbol = model.GetSymbolInfo(name).Symbol;
            if (text is "dynamic" or "GetType" or "GetProperty" or "GetField" or "GetMethod" or "GetEvent"
                || symbol == null && _names.Contains(text))
            {
                Pending(tree.FilePath, line, column, "Unresolved or dynamic: " + text);
            }
            if (symbol is INamedTypeSymbol type)
            {
                RecordTypes(type, tree.FilePath, line, column);
            }
            else if (symbol is IPropertySymbol or IFieldSymbol or IEventSymbol or IMethodSymbol)
            {
                RecordMember(symbol, tree.FilePath, line, column);
            }
        }
    }

    private IEnumerable<INamedTypeSymbol> MarkupTypes(XName name)
    {
        foreach (var assembly in _packages.Keys)
        {
            foreach (var attribute in assembly.GetAttributes())
            {
                if (attribute.AttributeClass?.Name != "XmlnsDefinitionAttribute" ||
                    attribute.ConstructorArguments.Length != 2 ||
                    attribute.ConstructorArguments[0].Value as string != name.NamespaceName)
                {
                    continue;
                }
                var type = assembly.GetTypeByMetadataName($"{attribute.ConstructorArguments[1].Value}.{name.LocalName}");
                if (type?.DeclaredAccessibility == Accessibility.Public)
                {
                    yield return type;
                }
            }
        }
    }

    private void ScanMarkup(string file)
    {
        var document = XDocument.Load(file, LoadOptions.SetLineInfo);
        foreach (var element in document.Descendants())
        {
            var location = (IXmlLineInfo)element;
            var types = MarkupTypes(element.Name).ToList();
            if (types.Count == 1)
            {
                RecordTypes(types[0], file, location.LineNumber, location.LinePosition);
            }
            else if (element.Name.NamespaceName.StartsWith("https://atomui.net", StringComparison.Ordinal)
                     || element.Name.NamespaceName.StartsWith("using:", StringComparison.Ordinal)
                     || element.Name.NamespaceName.StartsWith("clr-namespace:", StringComparison.Ordinal))
            {
                Pending(file, location.LineNumber, location.LinePosition, "Check markup type: " + element.Name);
            }
            foreach (var attribute in element.Attributes().Where(a => !a.IsNamespaceDeclaration))
            {
                var at = (IXmlLineInfo)attribute;
                var name = attribute.Name.LocalName;
                if (name is "Selector" or "Property" or "TargetType" || attribute.Value.Contains("Binding"))
                {
                    Pending(file, at.LineNumber, at.LinePosition, "Check style or binding: " + name);
                }
                if (!_markupMembers.Contains(name.Split('.').Last()))
                {
                    continue;
                }
                ISymbol[] matches = [];
                if (types.Count == 1 && attribute.Name.NamespaceName == "" && !name.Contains('.'))
                {
                    for (var type = types[0]; type != null && matches.Length == 0; type = type.BaseType)
                    {
                        matches = type.GetMembers(name).ToArray();
                    }
                }
                if (matches.Length == 1 && matches[0] is IPropertySymbol or IEventSymbol)
                {
                    Record(matches[0], file, at.LineNumber, at.LinePosition);
                }
                else
                {
                    Pending(file, at.LineNumber, at.LinePosition, "Check markup member: " + name);
                }
            }
        }
    }
}
