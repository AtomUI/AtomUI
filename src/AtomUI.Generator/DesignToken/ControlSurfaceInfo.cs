using System.Text;
using AtomUI.Generator.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AtomUI.Generator;

/// <summary>
/// Validates and emits the typed writes shared by value packages for a control surface.
/// </summary>
internal sealed record ControlSurfaceInfo(string Name, string[] Members, bool[] Global)
{
    internal static void Collect(INamedTypeSymbol type, Compilation compilation, ControlTokenInfo token)
    {
        var global = compilation.GetTypeByMetadataName("AtomUI.Theme.DesignTokens.DesignToken");
        for (var layer = type; layer is not null; layer = layer.BaseType)
        {
            foreach (var attribute in layer.GetAttributes().Where(a =>
                         a.AttributeClass?.ToDisplayString() == TargetMarkConstants.ControlTokenSurfaceAttribute))
            {
                var args = attribute.ConstructorArguments.Select(a => a.Value as string).ToArray();
                var name = args.FirstOrDefault() ?? string.Empty;
                var fields = args.Skip(1).TakeWhile(x => x is not null).Cast<string>().ToArray();
                if (!SyntaxFacts.IsValidIdentifier(name) || token.Surfaces.Any(s => s.Name == name) ||
                    fields.Length is < 2 or > 4 || args.Skip(fields.Length + 1).Any(x => x is not null) ||
                    fields.Distinct(StringComparer.Ordinal).Count() != fields.Length)
                {
                    Error("expected a unique surface name and distinct consecutive color members");
                    continue;
                }

                var globalMembers = new bool[fields.Length];
                var valid = true;
                for (var i = 0; i < fields.Length; i++)
                {
                    var own = token.SchemaTokens.FirstOrDefault(t => t.Name == fields[i]);
                    globalMembers[i] = own is null;
                    if (own is null ? !IsWritableGlobal(global, fields[i]) :
                        own.ValueType != "global::Avalonia.Media.Color")
                    {
                        Error($"'{fields[i]}' must be a writable Color token");
                        valid = false;
                    }
                }
                if (valid)
                {
                    token.Surfaces.Add(new ControlSurfaceInfo(name, fields, globalMembers));
                }

                void Error(string reason) => token.Diagnostics.Add(Diagnostic.Create(
                    AtomUIDiagnosticDescriptors.InvalidControlSurface,
                    attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation(), type.Name, reason));
            }
        }
    }

    private static bool IsWritableGlobal(INamedTypeSymbol? global, string name)
    {
        var property = global?.GetMembers(name).OfType<IPropertySymbol>().FirstOrDefault();
        if (property?.Type.ToDisplayString() != "Avalonia.Media.Color" ||
            property.SetMethod?.DeclaredAccessibility != Accessibility.Public)
        {
            return false;
        }
        var kind = property.GetAttributes().FirstOrDefault(a =>
            a.AttributeClass?.ToDisplayString() == TargetMarkConstants.DesignTokenKindAttribute);
        return kind is not null && kind.ConstructorArguments[0].Value is int stage && stage != 0;
    }

    internal void Write(StringBuilder source, string type)
    {
        const string media = "global::AtomUI.Media.";
        const string languages = "global::AtomUI.Theme.Languages.";
        var roles = new[] { "Foreground", "Rest", "Hover", "Pressed" };
        var names = new[] { "foreground", "rest", "hover", "pressed" };
        var literals = Members.Select(m => SymbolDisplay.FormatLiteral(m, true));
        source.Append("        [global::AtomUI.Theme.DesignTokens.ControlTokenSurface(")
              .Append(SymbolDisplay.FormatLiteral(Name, true)).Append(", ").Append(string.Join(", ", literals)).AppendLine(")]");
        source.Append("        public static void Set").Append(Name).Append("(this ").Append(languages)
              .Append("ControlTokenTarget<global::").Append(type).Append("> target, ").Append(media)
              .Append("SurfaceStateInputs inputs, ").Append(media).AppendLine("SurfaceStateSolver solve)");
        source.AppendLine("        {");
        for (var i = 0; i < Members.Length; i++)
        {
            var owner = Global[i] ? "target.Global" : "target.Own";
            var slot = owner + "." + Members[i];
            var fallback = i switch
            {
                2 => "inputs.Hover ?? rest",
                3 => "inputs.Pressed ?? hover",
                _ => "inputs." + roles[i]
            };
            source.Append("            var ").Append(names[i]).Append(" = ").Append(Global[i] ? "target.FromGlobal" : "target.FromOwn")
                  .Append("(nameof(").Append(slot).Append("), ").Append(slot)
                  .Append(").OrDefault(").Append(fallback).AppendLine(");");
        }
        source.Append("            var result = solve(target.SurfacePalette, new ").Append(media)
              .Append("SurfaceStateInputs(").Append(string.Join(", ", names.Take(Members.Length))).AppendLine("));");
        for (var i = 0; i < Members.Length; i++)
        {
            source.Append("            ").Append(Global[i] ? "target.Global." : "target.Own.").Append(Members[i])
                  .Append(" = ").Append(names[i]).Append(".IsFixed ? ").Append(names[i])
                  .Append(".Color : result.").Append(roles[i]).AppendLine(";");
        }
        source.AppendLine("        }");
    }
}
