#if ATOMUI_AGENT_DOCS
using System.ComponentModel;
using System.Text;
using System.Text.Json;
using AtomUI.Generated.AtomUICore;
using AtomUI.Registration;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Definitions;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Theme.DesignTokens;

/// <summary>
/// Collects generated role declarations and exports the corresponding values from compiled theme snapshots.
/// Registration is local to this operation and does not install application resources.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class DesignTokenSnapshot
{
    private sealed record Binding(string Section, string Role, string? State, string Name, string Evidence,
        string? Component, string? TokenSet, ControlTokenIdentity? Owner, string? Part = null,
        string? Condition = null, bool Expected = false);

    private readonly List<Binding> _bindings = [];

    private DesignTokenSnapshot()
    {
    }

    /// <summary>
    /// Registers one generated global role. The value comes from the final global table, including normalization.
    /// </summary>
    public void AddGlobal(string name, string section, string role, string? state, string evidence)
    {
        _bindings.Add(new Binding(section, role, state, name, evidence, null, null, null));
    }

    /// <summary>
    /// Registers a generated control role. The catalog and owner identify the table that supplies its value.
    /// </summary>
    public void AddControl(string catalog, string owner, string component, string tokenSet,
        string name, string role, string state, string evidence)
    {
        AddControl(catalog, owner, component, tokenSet, name, role, state, evidence, null);
    }

    /// <summary>
    /// Registers a control role with its optional condition and exact semantic part on this component.
    /// Inherited tokens retain the documentation ID of the original property.
    /// </summary>
    public void AddControl(string catalog, string owner, string component, string tokenSet,
        string name, string role, string? state, string evidence, string? part)
    {
        AddControl(catalog, owner, component, tokenSet, name, role, state, evidence, part, null, null);
    }

    /// <summary>
    /// Registers a role selected by the compiled value of a Boolean token in the same control.
    /// A role may require either a true or a false condition.
    /// </summary>
    public void AddControl(string catalog, string owner, string component, string tokenSet,
        string name, string role, string? state, string evidence, string? part, string? whenTrue, string? whenFalse)
    {
        if (whenTrue is not null && whenFalse is not null)
        {
            throw new ArgumentException($"Conflicting role conditions on '{tokenSet}.{name}'.");
        }
        _bindings.Add(new Binding("components", role, state, name, evidence, component, tokenSet,
            new ControlTokenIdentity(catalog, owner), part, whenTrue ?? whenFalse, whenTrue is not null));
    }

    /// <summary>
    /// Compiles the implicit language theme for each requested variant and writes its version-one Token snapshot.
    /// No system appearance, local overrides or application font settings enter this baseline.
    /// </summary>
    /// <param name="register">
    /// Registers one language, the control packages to sample and their value packages.
    /// </param>
    /// <param name="packageId">
    /// The NuGet package that supplies the language.
    /// </param>
    /// <param name="key">
    /// Stable directory key of the design language.
    /// </param>
    /// <param name="variants">
    /// Variant identifiers and explicit axes, in display order, with the default combination first.
    /// </param>
    /// <param name="collect">
    /// Adds control roles from the generated catalogs of the registered packages.
    /// </param>
    /// <returns>
    /// The snapshot JSON, with values keyed by the same variant identifiers used by the role bindings.
    /// </returns>
    public static string Export(Action<IAtomUIBuilder> register, string packageId, string key,
        IReadOnlyList<(string Id, DesignVariant Variant)> variants, Action<DesignTokenSnapshot> collect)
    {
        return Export(register, _ => new LanguagePlan(packageId, key, variants), collect);
    }

    /// <summary>
    /// Describes the package, stable directory key and selected variants of a registered language.
    /// </summary>
    public sealed record LanguagePlan(string PackageId, string Key, IReadOnlyList<(string Id, DesignVariant Variant)> Variants);

    /// <summary>
    /// Compiles all selected language baselines in one product snapshot. Each variant belongs to exactly
    /// one language and every selected variant must compile with its requested language and axes.
    /// </summary>
    /// <param name="register">
    /// Registers the control packages, languages and their value packages.
    /// </param>
    /// <param name="plan">
    /// Selects variants from each registered language's declared axes, in display order.
    /// </param>
    /// <param name="collect">
    /// Adds the generated control roles shared by these languages.
    /// </param>
    /// <returns>
    /// A single version-one snapshot with a separate binding list per language.
    /// </returns>
    public static string Export(Action<IAtomUIBuilder> register, Func<DesignLanguageDescriptor, LanguagePlan> plan,
        Action<DesignTokenSnapshot> collect)
    {
        ArgumentNullException.ThrowIfNull(register);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(collect);
        var builder = new AtomUIBuilder(typeof(Application));
        register(builder);
        var theme = builder.ThemeManagerBuilder;
        theme.CompletePendingRegistrations();
        var plans = theme.Languages.Select(language => (Language: language, Plan: plan(language))).ToArray();
        if (plans.Length == 0 || plans.Select(p => p.Plan.Key).Distinct(StringComparer.Ordinal).Count() != plans.Length)
        {
            throw new ArgumentException("Supply at least one language and use distinct directory keys.", nameof(plan));
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (language, selection) in plans)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(selection.PackageId);
            ArgumentException.ThrowIfNullOrWhiteSpace(selection.Key);
            ArgumentNullException.ThrowIfNull(selection.Variants);
            if (selection.Variants.Count == 0 || !selection.Variants.Any(v => v.Variant.Style == language.Axes.DefaultStyle))
            {
                throw new ArgumentException($"Include the default style of '{language.Id}'.", nameof(plan));
            }
            foreach (var (id, variant) in selection.Variants)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(id);
                if (!ids.Add(id) || !language.Axes.Supports(variant))
                {
                    throw new ArgumentException($"Duplicate ID or unsupported variant '{id}' ({language.Id}, {variant}).", nameof(plan));
                }
            }
        }

        var index = StartupPackageIndex.Create(builder.PackageDeclarations);
        try
        {
            var registry = new ThemeSchemaRegistry(GlobalTokenSchema.Tokens, index, theme.Languages, theme.TokenRules);
            var load = CompiledThemeCatalog.LoadInitial(registry, Array.Empty<IThemeDefinitionResolver>(),
                new ThemeDefinitionResolveContext(nameof(DesignTokenSnapshot), string.Empty, false, 0));
            if (!load.Success)
            {
                throw new ThemeLoadException(CompiledThemeCatalog.Describe(load.Diagnostics), load.Exception);
            }

            var roles = new DesignTokenSnapshot();
            GeneratedDesignRoles.Collect(roles);
            collect(roles);
            var compiler = new ThemeCompiler();
            var snapshots = new List<(string Id, ThemeSnapshot Snapshot)>();
            foreach (var (language, selection) in plans)
            {
                foreach (var (id, variant) in selection.Variants)
                {
                    var config = new ThemeConfigBuilder().WithLanguage(language.Id).WithStyle(variant.Style)
                        .WithAppearance(variant.Appearance).WithDensity(variant.Density).WithIdiom(variant.Idiom).Build();
                    var request = new ThemeRequest(ThemeInfo.LanguageDefaultId(language.Id), config, ThemeTransitionReason.Startup);
                    var result = ThemeStartupCompilation.CompileInitial(request, null, load.Catalog!, registry, null, compiler);
                    if (!result.Success || result.Snapshot!.Language.Id != language.Id || result.Snapshot.Variant != variant)
                    {
                        throw new ThemeLoadException($"Failed to compile {language.Id} '{id}': " +
                            string.Join(", ", result.Diagnostics.Select(d => d.Message)), result.Exception);
                    }
                    snapshots.Add((id, result.Snapshot));
                }
            }

            return roles.Write(plans, snapshots);
        }
        finally
        {
            index.Release();
        }
    }

    private string Write(IReadOnlyList<(DesignLanguageDescriptor Language, LanguagePlan Plan)> plans,
        IReadOnlyList<(string Id, ThemeSnapshot Snapshot)> snapshots)
    {
        using var buffer = new MemoryStream();
        using var json = new Utf8JsonWriter(buffer);
        json.WriteStartObject();
        json.WriteNumber("contractVersion", 1);
        json.WriteStartArray("variants");
        foreach (var (id, snapshot) in snapshots)
        {
            var variant = snapshot.Variant;
            json.WriteStartObject();
            json.WriteString("id", id);
            json.WriteStartObject("dimensions");
            json.WriteString("language", snapshot.Language.Id);
            json.WriteString("style", variant.Style.Id);
            json.WriteString("appearance", variant.Appearance.ToString());
            json.WriteString("density", variant.Density.Id);
            json.WriteString("idiom", variant.Idiom.Id);
            json.WriteEndObject();
            json.WriteBoolean("featured", true);
            json.WriteEndObject();
        }
        json.WriteEndArray();

        json.WriteStartObject("globalTokens");
        WriteValues(json, snapshots, _bindings.Where(b => b.Owner is null));
        json.WriteEndObject();
        json.WriteStartObject("controlTokens");
        foreach (var group in _bindings.Where(b => b.Owner is not null).GroupBy(b => b.TokenSet, StringComparer.Ordinal)
                     .OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            json.WriteStartObject(group.Key!);
            WriteValues(json, snapshots, group);
            json.WriteEndObject();
        }
        json.WriteEndObject();

        json.WriteStartObject("design");
        json.WriteNumber("schemaVersion", 1);
        json.WriteStartArray("languages");
        var byId = snapshots.ToDictionary(s => s.Id, s => s.Snapshot, StringComparer.Ordinal);
        foreach (var (language, selection) in plans.OrderBy(p => p.Language.Id, StringComparer.Ordinal))
        {
            WriteLanguage(json, language, selection, byId);
        }
        json.WriteEndArray();
        json.WriteEndObject();
        json.WriteEndObject();
        json.Flush();
        return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, checked((int)buffer.Length));
    }

    private void WriteLanguage(Utf8JsonWriter json, DesignLanguageDescriptor language, LanguagePlan selection,
        IReadOnlyDictionary<string, ThemeSnapshot> byId)
    {
        json.WriteStartObject();
        json.WriteString("id", language.Id);
        json.WriteString("key", selection.Key);
        json.WriteString("packageId", selection.PackageId);
        json.WriteString("defaultStyle", language.Axes.DefaultStyle.Id);
        json.WriteStartArray("variantIds");
        foreach (var (id, _) in selection.Variants)
        {
            json.WriteStringValue(id);
        }
        json.WriteEndArray();
        json.WriteStartArray("bindings");
        foreach (var (id, _) in selection.Variants)
        {
            foreach (var binding in _bindings)
            {
                if (binding.Condition is { } condition)
                {
                    var (_, value) = ReadToken(byId[id], binding.Owner, condition);
                    if (value is not bool enabled)
                    {
                        throw new InvalidOperationException($"Expected a Boolean token '{binding.TokenSet}.{condition}'.");
                    }
                    if (enabled != binding.Expected)
                    {
                        continue;
                    }
                }
                json.WriteStartObject();
                json.WriteString("variantId", id);
                json.WriteString("section", binding.Section);
                json.WriteString("role", binding.Role);
                json.WriteString("scope", binding.Owner is null ? "global" : "control");
                json.WriteString("token", binding.Name);
                json.WriteString("evidence", binding.Evidence);
                if (binding.State is not null)
                {
                    json.WriteString("state", binding.State);
                }
                if (binding.Component is not null)
                {
                    json.WriteString("component", binding.Component);
                    json.WriteString("tokenSet", binding.TokenSet);
                }
                if (binding.Part is not null)
                {
                    json.WriteString("part", binding.Part);
                }
                json.WriteEndObject();
            }
        }
        json.WriteEndArray();
        json.WriteEndObject();
    }

    private static void WriteValues(Utf8JsonWriter json, IReadOnlyList<(string Id, ThemeSnapshot Snapshot)> snapshots,
        IEnumerable<Binding> bindings)
    {
        // Several states may share one foreground. Store the value once and retain each binding separately.
        foreach (var binding in bindings.DistinctBy(b => b.Name).OrderBy(b => b.Name, StringComparer.Ordinal))
        {
            json.WriteStartObject(binding.Name);
            foreach (var (id, snapshot) in snapshots)
            {
                var (token, value) = ReadToken(snapshot, binding.Owner, binding.Name);
                // A composite FontFamily.ToString() repeats the fallback chain after its internal URI.
                json.WriteString(id, value switch
                {
                    Color color => $"#{color.ToUInt32():X8}",
                    FontFamily family => family.FamilyNames.ToString(),
                    _ => token.Format(value)
                });
            }
            json.WriteEndObject();
        }
    }

    private static (TokenDescriptor Token, object? Value) ReadToken(ThemeSnapshot snapshot, ControlTokenIdentity? owner,
        string name)
    {
        var descriptors = GlobalTokenSchema.Tokens;
        var values = snapshot.GlobalTokenValues;
        if (owner is { } identity)
        {
            if (!snapshot.Registry.TryGetControl(identity, out var control))
            {
                throw new InvalidOperationException($"Unregistered token owner '{identity}'.");
            }
            descriptors = control.OwnTokens;
            values = snapshot.Controls[control.Slot].ControlTokenValues;
        }
        var token = descriptors.Single(t => t.Name == name);
        return (token, values.GetValue(token.Slot));
    }
}
#endif
