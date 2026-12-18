using AtomUI.Startup.Data;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Resources;
using AtomUI.Registration;

namespace AtomUI.Theme.Schema;

internal sealed class ThemeSchemaRegistry
{
    private readonly StartupPackageIndex? _startupIndex;
    private readonly FrozenDictionary<string, TokenDescriptor> _globalTokensByName;
    private readonly FrozenDictionary<ControlTokenIdentity, ControlTokenDescriptor> _controlsByIdentity;
    private readonly FrozenDictionary<Type, ControlTokenDescriptor> _controlsByType;
    private readonly FrozenDictionary<string, DesignLanguageDescriptor> _languagesById;
    private readonly FrozenDictionary<(Type LanguageTokenType, ControlTokenIdentity Control), ControlTokenRuleDescriptor>
        _tokenRulesByKey;
    // One table per language, indexed by control slot, built on the language's first use.
    private readonly ConditionalWeakTable<DesignLanguageDescriptor, ControlTokenRuleDescriptor?[]> _tokenRuleTables = new();
    private Dictionary<(Type Control, Type Language), ControlBehaviorDescriptor>? _controlBehaviors;
    // Constructor-only: written by the constructors.
    private ThemeSchemaRevision _revision;
    private readonly FrozenDictionary<object, int> _controlResourceSlotsByKey;
    private readonly FrozenDictionary<Type, int> _controlSlotsByKeyType;
    private readonly object?[] _sharedResourceKeys;
    private readonly SchemaPrefixState _resourceKeySchemaPrefix;

    internal ThemeSchemaRegistry(IEnumerable<TokenDescriptor> globalTokens, StartupPackageIndex index,
        IEnumerable<DesignLanguageDescriptor> languages,
        IEnumerable<ControlTokenRuleDescriptor>? rules)
        // Chains straight to the private constructor: a forwarding overload in between would be one more jitted
        // method on every startup.
        : this(globalTokens, Array.Empty<ControlTokenDescriptor>(), languages, null, null, rules)
    {
        _startupIndex = index;
        Controls = new StartupControlList(index);
        // Neither the compiled stamp nor Core's global fingerprint sees the languages and rules of packages.
        _revision = FoldLanguages(index.CompiledStamp is { } stamp ? new ThemeSchemaRevision(stamp) :
            ComputeCombinedRevision(Generated.AtomUICore.GeneratedThemeSchema.GlobalSchemaFingerprint,
            index.Packages.Select(package => new PackageSchemaFingerprint(package.Definition.Id,
                package.Definition.Data.SchemaFingerprint)).Concat(index.ManualSchemaStamp is { } manualStamp
                    ? [new PackageSchemaFingerprint("$manual", manualStamp)] : Array.Empty<PackageSchemaFingerprint>()).ToArray()),
            Languages, ControlTokenRules);
        ValidateTokenRuleCoverage();
    }

    internal bool HasSameControlSlot(ThemeSchemaRegistry previous, int slot)
    {
        if ((uint)slot >= (uint)previous.Controls.Count)
        {
            return false;
        }
        if (_startupIndex is { } current && previous._startupIndex is { } old)
        {
            return ReferenceEquals(current.Controls[slot], old.Controls[slot]);
        }
        var descriptor = Controls[slot];
        var previousDescriptor = previous.Controls[slot];
        return descriptor.Identity == previousDescriptor.Identity && descriptor.ControlType == previousDescriptor.ControlType &&
            ReferenceEquals(descriptor.CompilationIdentity, previousDescriptor.CompilationIdentity);
    }

    internal bool UsesStartupIndex => _startupIndex is not null;
    internal bool MatchesControlRequirement(ControlTokenIdentity identity, Type ownerType,
        string ownerAssemblyName, string ownerMetadataName)
    {
        if (_startupIndex is { } index)
        {
            return index.MatchesControlRequirement(identity, ownerType, ownerAssemblyName, ownerMetadataName);
        }
        return _controlsByIdentity.TryGetValue(identity, out var descriptor) &&
               descriptor.ControlType == ownerType &&
               ControlTokenIdentityCanonicalizer.Matches(identity, ownerType) &&
               string.Equals(ownerType.FullName, ownerMetadataName, StringComparison.Ordinal) &&
               string.Equals(ownerType.Assembly.GetName().Name, ownerAssemblyName, StringComparison.Ordinal);
    }

    internal void NotifyControlFirstUse(int slot) => _startupIndex?.NotifyFirstUse(slot);
    internal ControlTokenIdentity GetControlIdentity(int slot) =>
        _startupIndex is { } index ? index.Controls[slot].Identity : Controls[slot].Identity;
    internal bool ControlHasOwnTokens(int slot) =>
        _startupIndex is { } index ? index.Controls[slot].Data.OwnTokens.Count != 0 : Controls[slot].HasOwnTokens;

    private sealed class StartupControlList(StartupPackageIndex index) : IReadOnlyList<ControlTokenDescriptor>
    {
        public int Count => index.ControlCount;
        public ControlTokenDescriptor this[int slot] => index.Controls[slot].GetDescriptor();
        public IEnumerator<ControlTokenDescriptor> GetEnumerator()
        {
            for (var slot = 0; slot < Count; slot++)
            {
                yield return this[slot];
            }
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    internal ThemeSchemaRegistry(
        IEnumerable<TokenDescriptor> globalTokens,
        IEnumerable<ControlTokenDescriptor> controls,
        IEnumerable<DesignLanguageDescriptor> languages,
        IEnumerable<ControlThemeAssetDescriptor>? themeAssets = null,
        IEnumerable<ControlTokenRuleDescriptor>? rules = null)
        : this(globalTokens, controls, languages, themeAssets, null, rules)
    {
        ValidateTokenRuleCoverage();
    }

    /// <summary>
    /// Startup path for inputs that all carry compile-time package fingerprints: the revision is composed from the
    /// supplied fingerprints instead of being computed by walking every descriptor field. The registry content is
    /// built exactly as it is without fingerprints; only the <see cref="Revision" /> is calculated differently.
    /// </summary>
    internal ThemeSchemaRegistry(
        IEnumerable<TokenDescriptor> globalTokens,
        IEnumerable<ControlTokenDescriptor> controls,
        IEnumerable<DesignLanguageDescriptor> languages,
        IEnumerable<ControlThemeAssetDescriptor>? themeAssets,
        ulong globalSchemaFingerprint,
        IReadOnlyList<PackageSchemaFingerprint> packageFingerprints,
        IEnumerable<ControlTokenRuleDescriptor>? rules = null)
        : this(globalTokens, controls, languages, themeAssets, (globalSchemaFingerprint, packageFingerprints),
            rules)
    {
        ValidateTokenRuleCoverage();
    }

    private ThemeSchemaRegistry(
        IEnumerable<TokenDescriptor> globalTokens,
        IEnumerable<ControlTokenDescriptor> controls,
        IEnumerable<DesignLanguageDescriptor> languages,
        IEnumerable<ControlThemeAssetDescriptor>? themeAssets,
        (ulong GlobalSchemaFingerprint, IReadOnlyList<PackageSchemaFingerprint> Packages)? combinedRevisionEvidence,
        IEnumerable<ControlTokenRuleDescriptor>? rules)
    {
        ArgumentNullException.ThrowIfNull(globalTokens);
        ArgumentNullException.ThrowIfNull(controls);
        ArgumentNullException.ThrowIfNull(languages);
        themeAssets ??= Array.Empty<ControlThemeAssetDescriptor>();

        // Generated registrations already arrive canonically ordered; the O(n) check lets that input
        // skip the sort while any other input keeps the original OrderBy behavior unchanged.
        var globalArray = ToOrderedArray(
            globalTokens,
            static descriptor => descriptor.Slot,
            Comparer<int>.Default,
            static source => source.OrderBy(static descriptor => descriptor.Slot).ToArray());
        var controlInputs = ToOrderedArray(
            controls,
            static descriptor => descriptor.Identity,
            ControlIdentityKeyComparer.Instance,
            static source => source.OrderBy(static descriptor => descriptor.Identity.Catalog, StringComparer.Ordinal)
                                   .ThenBy(static descriptor => descriptor.Identity.Id, StringComparer.Ordinal)
                                   .ToArray());
        var languageArray = ToOrderedArray(
            languages,
            static descriptor => descriptor.Id,
            StringComparer.Ordinal,
            static source => source.OrderBy(static descriptor => descriptor.Id, StringComparer.Ordinal).ToArray());
        var ruleArray = OrderTokenRules(rules);
        var assetArray = ToOrderedArray(
            themeAssets,
            static descriptor => descriptor.AssetUri.ToString(),
            StringComparer.Ordinal,
            static source => source.OrderBy(
                    static descriptor => descriptor.AssetUri.ToString(),
                    StringComparer.Ordinal)
                .ToArray());

        ValidateDenseSlots(globalArray, static descriptor => descriptor.Slot, "global Token");

        // Capture the [version head + count + names] prefix once; per-asset registered
        // fingerprints continue from it instead of re-hashing the global names per asset.
        {
            var prefix = new SchemaFingerprintBuilder();
            prefix.Add(ControlThemeFingerprintFormat.ResourceKeySchema);
            prefix.Add(globalArray.Length);
            foreach (var descriptor in globalArray)
            {
                prefix.Add(descriptor.Name);
            }
            _resourceKeySchemaPrefix = prefix.Save();
        }

        var globalMap = BuildUniqueMap(
            globalArray,
            static descriptor => descriptor.Name,
            StringComparer.Ordinal,
            "global Token");
        foreach (var descriptor in globalArray)
        {
            if (descriptor.Stage is TokenStage.Control or TokenStage.Language)
            {
                throw new ThemeSchemaException(
                    $"Global Token '{descriptor.Name}' cannot use the {descriptor.Stage} stage.");
            }
        }

        var controlInputMap = BuildUniqueMap(
            controlInputs,
            static descriptor => descriptor.Identity,
            EqualityComparer<ControlTokenIdentity>.Default,
            "Control");
        foreach (var descriptor in controlInputs)
        {
            ValidateControlDescriptor(descriptor, globalMap);
        }
        ValidateThemeAssets(controlInputMap, assetArray);

        var globalTokensView = Array.AsReadOnly(globalArray);
        var controlArray = new ControlTokenDescriptor[controlInputs.Length];
        for (var slot = 0; slot < controlInputs.Length; slot++)
        {
            controlArray[slot] = controlInputs[slot].Bind(slot);
            controlInputMap[controlArray[slot].Identity] = controlArray[slot];
        }

        var languageMap = BuildUniqueMap(
            languageArray,
            static descriptor => descriptor.Id,
            StringComparer.Ordinal,
            "design language");
        foreach (var language in languageArray)
        {
            ValidateLanguage(language, globalMap);
        }

        GlobalTokens          = globalTokensView;
        Controls              = Array.AsReadOnly(controlArray);
        Languages             = Array.AsReadOnly(languageArray);
        ControlTokenRules    = Array.AsReadOnly(ruleArray);
        ThemeAssets           = Array.AsReadOnly(assetArray);
        if (combinedRevisionEvidence is { } evidence)
        {
            ArgumentNullException.ThrowIfNull(evidence.Packages);
            _revision = FoldLanguages(
                ComputeCombinedRevision(evidence.GlobalSchemaFingerprint, evidence.Packages), languageArray,
                ruleArray);
        }
        else
        {
            _revision = FoldLanguages(ComputeRevision(globalArray, controlArray, assetArray), languageArray,
                ruleArray);
        }
        _globalTokensByName   = globalMap.ToFrozenDictionary(StringComparer.Ordinal);
        _controlsByIdentity   = controlInputMap.ToFrozenDictionary();
        _controlsByType       = BuildUniqueMap(
                                    controlArray,
                                    static descriptor => descriptor.ControlType,
                                    EqualityComparer<Type>.Default,
                                    "Control CLR type")
                                .ToFrozenDictionary();
        _languagesById        = languageMap.ToFrozenDictionary(StringComparer.Ordinal);
        _tokenRulesByKey     = BuildTokenRuleMap(ruleArray);
        _controlResourceSlotsByKey = CreateControlResourceSlotMap(controlArray);
        _controlSlotsByKeyType = controlArray.Where(static control => control.Identity.Keys is not null)
            .ToFrozenDictionary(static control => control.Identity.Keys!.Type, static control => control.Slot);
        _sharedResourceKeys = CreateSharedResourceKeys(globalArray);
    }

    public IReadOnlyList<TokenDescriptor> GlobalTokens { get; }
    public IReadOnlyList<ControlTokenDescriptor> Controls { get; }
    /// <summary>
    /// The enabled design languages, ordered by identity.
    /// </summary>
    public IReadOnlyList<DesignLanguageDescriptor> Languages { get; }

    /// <summary>
    /// The registered control rules, ordered by language token type and then control identity. A rule
    /// whose language or control is not registered is kept here but never called.
    /// </summary>
    internal IReadOnlyList<ControlTokenRuleDescriptor> ControlTokenRules { get; }
    public ThemeSchemaRevision Revision => _revision;
    // A structural revision does not identify descriptor callbacks or binding ownership.
    // The key carries this small identity instead of retaining the entire registry.
    internal object BindingIdentity { get; } = new();
    internal IReadOnlyList<ControlThemeAssetDescriptor> ThemeAssets { get; }

    /// <summary>
    /// <see langword="true" /> only on the registry that the startup prepare step creates with
    /// <see cref="CreateGlobalOnly" />. It holds the global Tokens and the languages but no controls, so theme
    /// definition binding skips the control section, which only affects control-layer Tokens; the global layer is
    /// bound as with a full registry.
    /// </summary>
    internal bool IsGlobalOnly { get; private init; }

    internal static ThemeSchemaRegistry CreateGlobalOnly(IReadOnlyList<DesignLanguageDescriptor> languages) =>
        new(Generated.AtomUICore.GeneratedThemeSchema.GetGlobalTokens(),
            Array.Empty<ControlTokenDescriptor>(),
            languages)
        {
            IsGlobalOnly = true
        };

    // Global compilation depends only on the immutable global Token and language descriptors compared here, not on the
    // registry revision of controls/assets. Comparing exact object identity also covers the behavior of custom setters
    // and factories; names or version numbers do not. A language added to this registry does not change an already
    // compiled global result, because a configuration carries its languages by identity. Only each language
    // descriptor of `previous` must therefore be present here by reference.
    internal bool ExtendsGlobalSchemaOf(ThemeSchemaRegistry previous)
    {
        ArgumentNullException.ThrowIfNull(previous);
        if (ReferenceEquals(this, previous))
        {
            return true;
        }
        if (GlobalTokens.Count != previous.GlobalTokens.Count || Languages.Count < previous.Languages.Count)
        {
            return false;
        }
        for (var index = 0; index < GlobalTokens.Count; index++)
        {
            if (!ReferenceEquals(GlobalTokens[index], previous.GlobalTokens[index]))
            {
                return false;
            }
        }
        foreach (var language in previous.Languages)
        {
            if (!_languagesById.TryGetValue(language.Id, out var current) || !ReferenceEquals(current, language))
            {
                return false;
            }
        }
        return true;
    }

    internal static ulong ComputeResourceKeySchemaFingerprint(
        ControlThemeAssetDescriptor descriptor,
        IReadOnlyList<TokenDescriptor> globalTokens)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(globalTokens);

        return ComputeResourceKeySchemaFingerprintCore(
            descriptor, globalTokens.Count, globalTokens.OrderBy(static token => token.Slot));
    }

    internal ulong ComputeRegisteredResourceKeySchemaFingerprint(ControlThemeAssetDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        // Registry construction captured the [version head + global names] prefix from the
        // validated, slot-ordered global table; continue from it instead of re-hashing per asset.
        var fingerprint = SchemaFingerprintBuilder.Restore(_resourceKeySchemaPrefix);
        AddAssetSchemaCore(ref fingerprint, descriptor);
        return fingerprint.Value;
    }

    private static ulong ComputeResourceKeySchemaFingerprintCore(
        ControlThemeAssetDescriptor descriptor,
        int globalTokenCount,
        IEnumerable<TokenDescriptor> orderedGlobalTokens)
    {
        // Field order must stay byte-identical to the generated variant below and to the
        // prefix produced by HashGlobalTokenNames: [version head] → [global names] → [asset schema].
        var fingerprint = new SchemaFingerprintBuilder();
        fingerprint.Add(ControlThemeFingerprintFormat.ResourceKeySchema);
        fingerprint.Add(globalTokenCount);
        foreach (var token in orderedGlobalTokens)
        {
            fingerprint.Add(token.Name);
        }
        AddAssetSchemaCore(ref fingerprint, descriptor);
        return fingerprint.Value;
    }

    // Field order must stay byte-identical to AtomUI.Generator RegistrationFingerprint.ComputeContract:
    // [contract version head] → [global names shared prefix] → [asset-specific fields].
    internal static ulong ComputeGeneratedContractFingerprint(
        ControlThemeAssetDescriptor descriptor, IReadOnlyList<string> compiledGlobalTokenNames)
    {
        var fingerprint = new SchemaFingerprintBuilder();
        fingerprint.Add("AtomUI.GeneratedControlThemeAssetContract");
        fingerprint.Add(ControlThemeFingerprintFormat.GeneratedContract);
        fingerprint.Add(compiledGlobalTokenNames.Count);
        foreach (var name in compiledGlobalTokenNames)
        {
            fingerprint.Add(name);
        }
        AddGeneratedContractAssetSchema(ref fingerprint, descriptor);

        return fingerprint.Value;
    }

    /// <summary>
    /// Hashes the compile-time list of global Token names into the saved prefix state of the two generated
    /// fingerprints, contract and resource key. Differential tests check generated code against it, and generated
    /// code resumes hashing from it.
    /// </summary>
    internal static (SchemaPrefixState ContractPrefix, SchemaPrefixState ResourceKeyPrefix) HashGlobalTokenNames(
        IReadOnlyList<string> globalTokenNames)
    {
        ArgumentNullException.ThrowIfNull(globalTokenNames);

        var contract = new SchemaFingerprintBuilder();
        contract.Add("AtomUI.GeneratedControlThemeAssetContract");
        contract.Add(ControlThemeFingerprintFormat.GeneratedContract);
        contract.Add(globalTokenNames.Count);
        foreach (var name in globalTokenNames)
        {
            contract.Add(name);
        }

        var resourceKey = new SchemaFingerprintBuilder();
        resourceKey.Add(ControlThemeFingerprintFormat.ResourceKeySchema);
        resourceKey.Add(globalTokenNames.Count);
        foreach (var name in globalTokenNames)
        {
            resourceKey.Add(name);
        }

        return (contract.Save(), resourceKey.Save());
    }

    internal static void AddGeneratedContractAssetSchema(
        ref SchemaFingerprintBuilder fingerprint,
        ControlThemeAssetDescriptor descriptor)
    {
        fingerprint.Add(descriptor.AssetId);
        fingerprint.Add(descriptor.AssetUri.ToString());
        fingerprint.Add(descriptor.ExportedThemes.Count);
        // This layer is independently ordered by metadata names, not reference/runtime AQN order.
        foreach (var export in descriptor.ExportedThemes.OrderBy(static value => value.TargetType.FullName, StringComparer.Ordinal)
                     .ThenBy(static value => value.ResourceKey is Type ? 0 : 1)
                     .ThenBy(static value => value.ResourceKey is Type type ? type.FullName : (string)value.ResourceKey, StringComparer.Ordinal))
        {
            fingerprint.Add(export.TargetType.FullName!);
            fingerprint.Add(export.LanguageType is not null ? (byte)2 : export.ResourceKey is Type ? (byte)1 : (byte)0);
            fingerprint.Add(export.ResourceKey is Type type ? type.FullName! : (string)export.ResourceKey);
            if (export.LanguageType is { } language)
            {
                fingerprint.Add(language.Assembly.GetName().Name!);
                fingerprint.Add(language.FullName!);
                var languageToken = export.LanguageTokenType!;
                fingerprint.Add(languageToken.Assembly.GetName().Name!);
                fingerprint.Add(languageToken.FullName!);
            }
        }
        fingerprint.Add(descriptor.RequiredTokenOwners.Count);
        foreach (var owner in descriptor.RequiredTokenOwners.OrderBy(static value => value.Catalog, StringComparer.Ordinal).ThenBy(static value => value.Id, StringComparer.Ordinal))
        {
            fingerprint.Add(owner.Catalog);
            fingerprint.Add(owner.Id);
            fingerprint.Add(owner.OwnerType!.FullName!);
        }
        fingerprint.Add(descriptor.SemanticThemeBindings.Count);
        foreach (var binding in descriptor.SemanticThemeBindings.OrderBy(static value => value.OwnerIdentity.Catalog, StringComparer.Ordinal)
                     .ThenBy(static value => value.OwnerIdentity.Id, StringComparer.Ordinal)
                     .ThenBy(static value => value.PropertyName, StringComparer.Ordinal)
                     .ThenBy(static value => value.TargetType.FullName, StringComparer.Ordinal))
        {
            fingerprint.Add(binding.OwnerIdentity.Catalog);
            fingerprint.Add(binding.OwnerIdentity.Id);
            fingerprint.Add(binding.OwnerIdentity.OwnerType!.FullName!);
            fingerprint.Add(binding.PropertyName);
            fingerprint.Add(binding.TargetType.FullName!);
        }
    }


    internal bool TryGetGlobalToken(
        string name,
        [NotNullWhen(true)] out TokenDescriptor? descriptor)
    {
        return _globalTokensByName.TryGetValue(name, out descriptor);
    }

    internal bool TryGetControl(
        ControlTokenIdentity identity,
        [NotNullWhen(true)] out ControlTokenDescriptor? descriptor)
    {
        if (_startupIndex is not null)
        {
            return _startupIndex.TryGetControl(identity, out descriptor);
        }
        if (_controlsByIdentity.TryGetValue(identity, out descriptor) &&
            ControlTokenIdentityCanonicalizer.Matches(identity, descriptor.ControlType))
        {
            return true;
        }
        descriptor = null;
        return false;
    }

    internal bool TryGetControl(
        Type controlType,
        [NotNullWhen(true)] out ControlTokenDescriptor? descriptor)
    {
        ArgumentNullException.ThrowIfNull(controlType);
        if (_startupIndex is not null)
        {
            return _startupIndex.TryGetControl(controlType, out descriptor);
        }
        return _controlsByType.TryGetValue(controlType, out descriptor);
    }

    internal bool TryGetLanguage(string id, [NotNullWhen(true)] out DesignLanguageDescriptor? descriptor)
    {
        ArgumentNullException.ThrowIfNull(id);
        return _languagesById.TryGetValue(id, out descriptor);
    }

    internal void SetControlBehaviors(IReadOnlyList<ControlBehaviorDescriptor>? registrations,
                                      ThemeSchemaRegistry? parent = null)
    {
        if (registrations is not { Count: > 0 } && parent?._controlBehaviors is null)
        {
            return;
        }
        var behaviors = parent?._controlBehaviors is { } previous
            ? new Dictionary<(Type, Type), ControlBehaviorDescriptor>(previous)
            : new Dictionary<(Type, Type), ControlBehaviorDescriptor>();
        if (registrations is not null)
        {
            foreach (var registration in registrations)
            {
                var key = (registration.ControlType, registration.LanguageTokenType);
                if (!behaviors.TryAdd(key, registration) && !ReferenceEquals(behaviors[key], registration))
                {
                    throw new ThemeSchemaException($"Multiple behaviors were registered for '{key.ControlType}' under '{key.LanguageTokenType}'.");
                }
            }
        }
        _controlBehaviors = behaviors;
        var fingerprint = new SchemaFingerprintBuilder();
        fingerprint.Add(_revision.Value);
        fingerprint.Add(behaviors.Count);
        foreach (var behavior in behaviors.Values.OrderBy(static item => item.ControlType.AssemblyQualifiedName, StringComparer.Ordinal)
                     .ThenBy(static item => item.LanguageTokenType.AssemblyQualifiedName, StringComparer.Ordinal))
        {
            fingerprint.Add(behavior.ControlType.AssemblyQualifiedName!);
            fingerprint.Add(behavior.LanguageTokenType.AssemblyQualifiedName!);
            fingerprint.Add(behavior.BehaviorType.AssemblyQualifiedName!);
            fingerprint.Add(behavior.BehaviorType.Module.ModuleVersionId.ToString("N"));
        }
        _revision = new ThemeSchemaRevision(fingerprint.Value);
    }

    internal ControlBehaviorDescriptor? FindControlBehavior(Type control, Type languageTokenType)
    {
        if (_controlBehaviors is not { } behaviors)
        {
            return null;
        }
        for (var type = languageTokenType; type is not null && typeof(LanguageDesignToken).IsAssignableFrom(type);
             type = type.BaseType)
        {
            if (behaviors.TryGetValue((control, type), out var behavior))
            {
                return behavior;
            }
        }
        return null;
    }

    /// <summary>
    /// The rule of the control in <paramref name="controlSlot" /> under <paramref name="language" />: the first one
    /// registered along the language token type's base types, from the most specific to
    /// <see cref="LanguageDesignToken" />. <see langword="null" /> for a control without control tokens.
    /// </summary>
    internal ControlTokenRuleDescriptor? FindControlTokenRule(DesignLanguageDescriptor language, int controlSlot)
    {
        ArgumentNullException.ThrowIfNull(language);
        var table = _tokenRuleTables.GetValue(language, CreateTokenRuleTable);
        return table[controlSlot];
    }

    /// <summary>
    /// The first rule registered for <paramref name="control" /> along <paramref name="languageTokenType" /> and
    /// its base types, from the most specific to <see cref="LanguageDesignToken" />.
    /// <see langword="null" /> when none is registered.
    /// </summary>
    internal ControlTokenRuleDescriptor? FindControlTokenRule(Type languageTokenType, ControlTokenIdentity control)
    {
        for (var type = languageTokenType;
             type is not null && typeof(LanguageDesignToken).IsAssignableFrom(type);
             type = type.BaseType)
        {
            if (_tokenRulesByKey.TryGetValue((type, control), out var rule))
            {
                return rule;
            }
        }

        return null;
    }

    private ControlTokenRuleDescriptor?[] CreateTokenRuleTable(DesignLanguageDescriptor language)
    {
        var table = new ControlTokenRuleDescriptor?[Controls.Count];
        for (var slot = 0; slot < table.Length; slot++)
        {
            if (ControlHasOwnTokens(slot))
            {
                table[slot] = FindControlTokenRule(language.LanguageTokenType, GetControlIdentity(slot));
            }
        }

        return table;
    }

    /// <summary>
    /// Requires every enabled language to find a rule for every control token class of every enabled control
    /// package, and checks that each found rule's value package was built against the loaded control package's
    /// token schema. A missing rule throws a <see cref="ThemeSchemaException" /> whose message names the control,
    /// the language and the value package to install and enable. Nothing is checked when no language is enabled.
    /// </summary>
    private void ValidateTokenRuleCoverage()
    {
        if (Languages.Count == 0)
        {
            return;
        }

        List<string>? missing = null;
        foreach (var language in Languages)
        {
            for (var slot = 0; slot < Controls.Count; slot++)
            {
                if (!ControlHasOwnTokens(slot))
                {
                    continue;
                }

                var identity = GetControlIdentity(slot);
                if (FindControlTokenRule(language.LanguageTokenType, identity) is { } found)
                {
                    // The value package must have been built against the loaded control package's token schema.
                    found.ValidateTokenSchema();
                }
                else
                {
                    var assembly = identity.OwnerType?.Assembly.GetName().Name ?? identity.Catalog;
                    (missing ??= []).Add($"'{identity}' under '{language.Id}' (install and enable '{assembly}.Themes.{language.Id}')");
                }
            }
        }

        if (missing is not null)
        {
            throw new ThemeSchemaException(
                "Controls without a token rule in an enabled design language: " + string.Join(", ", missing.Take(16)) +
                (missing.Count > 16 ? $", and {missing.Count - 16} more." : "."));
        }
    }

    /// <summary>
    /// Validates the rules a package append brings, where this registry is the appended one and
    /// <paramref name="previous" /> the committed one. A new rule is rejected when its control is committed and
    /// a committed language has a token type equal to the rule's token type or derived from it, because the rule
    /// could then replace values that are already committed.
    /// </summary>
    internal void ValidateAppendedTokenRules(ThemeSchemaRegistry previous)
    {
        ArgumentNullException.ThrowIfNull(previous);
        foreach (var descriptor in ControlTokenRules)
        {
            if (previous._tokenRulesByKey.TryGetValue((descriptor.LanguageTokenType, descriptor.Control), out var committed) &&
                ReferenceEquals(committed, descriptor))
            {
                continue;
            }
            if (previous.TryGetControl(descriptor.Control, out _) &&
                previous.Languages.Any(language => descriptor.LanguageTokenType.IsAssignableFrom(language.LanguageTokenType)))
            {
                throw new ThemeLoadException(
                    $"Package append cannot add a token rule for the already registered control '{descriptor.Control}' " +
                    $"under a registered language ('{descriptor.LanguageTokenType.Name}').");
            }
        }
    }

    internal bool TryGetControlResourceSlot(object resourceKey, out int controlSlot)
    {
        if (_startupIndex is not null)
        {
            return _startupIndex.TryGetOwnResourceSlot(resourceKey, out controlSlot);
        }
        return _controlResourceSlotsByKey.TryGetValue(resourceKey, out controlSlot);
    }

    internal bool TryGetEffectiveGlobalKey(object key, out int controlSlot, out object sharedKey)
    {
        controlSlot = -1;
        sharedKey = null!;
        if (key is not Enum value || value is SharedTokenKey)
        {
            return false;
        }

        var type = value.GetType();
        if (!(_startupIndex is { } startup ? startup.TryGetKeyOwner(type, out controlSlot)
                : _controlSlotsByKeyType.TryGetValue(type, out controlSlot)))
        {
            return false;
        }

        // Only generated Int32 enums reach this point. IConvertible would box their underlying value on every lookup.
        var slot = (int)key;
        if (slot < 0)
        {
            if ((uint)~slot >= (uint)Controls[controlSlot].OwnTokens.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(key));
            }
            return false;
        }
        sharedKey = GetSharedResourceKey((SharedTokenKey)slot);
        return true;
    }

    internal object GetSharedResourceKey(SharedTokenKey kind)
    {
        var kindSlot = (int)kind;
        if ((uint)kindSlot >= (uint)_sharedResourceKeys.Length ||
            _sharedResourceKeys[kindSlot] is not { } key)
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }
        return key;
    }

    private static object?[] CreateSharedResourceKeys(
        IReadOnlyList<TokenDescriptor> globalTokens)
    {
        var kinds = Enum.GetValues<SharedTokenKey>();
        var length = kinds.Length == 0 ? 0 : kinds.Max(static kind => (int)kind) + 1;
        var result = new object?[length];
        foreach (var descriptor in globalTokens)
        {
            if (descriptor.ResourceKey is SharedTokenKey kind)
            {
                result[(int)kind] = descriptor.ResourceKey;
            }
        }
        return result;
    }

    private static FrozenDictionary<object, int> CreateControlResourceSlotMap(
        IReadOnlyList<ControlTokenDescriptor> controls)
    {
        var result = new Dictionary<object, int>();
        foreach (var control in controls)
        {
            foreach (var token in control.OwnTokens)
            {
                if (!result.TryAdd(token.ResourceKey, control.Slot))
                {
                    throw new ThemeSchemaException(
                        $"Control Token resource key '{token.ResourceKey}' is registered more than once.");
                }
            }
        }

        return result.ToFrozenDictionary();
    }

    private static void ValidateThemeAssets(
        IReadOnlyDictionary<ControlTokenIdentity, ControlTokenDescriptor> controlsByIdentity,
        IReadOnlyList<ControlThemeAssetDescriptor> themeAssets)
    {
        foreach (var asset in themeAssets)
        {
            ArgumentNullException.ThrowIfNull(asset);
            foreach (var identity in asset.RequiredTokenOwners)
            {
                if (!controlsByIdentity.TryGetValue(identity, out var descriptor) ||
                    !ControlTokenIdentityCanonicalizer.Matches(identity, descriptor.ControlType))
                {
                    throw new ThemeSchemaException(
                        $"Control theme asset '{asset.AssetUri}' requires unregistered or incorrectly owned Token identity '{identity}'.");
                }
            }
        }
    }

    private static void ValidateControlDescriptor(
        ControlTokenDescriptor descriptor,
        IReadOnlyDictionary<string, TokenDescriptor> globalTokens)
    {
        if (!ControlTokenIdentityCanonicalizer.Matches(descriptor.Identity, descriptor.ControlType))
        {
            throw new ThemeSchemaException($"Control Token identity '{descriptor.Identity}' has an incorrect owner.");
        }
        ValidateDenseSlots(descriptor.OwnTokens, static token => token.Slot, $"{descriptor.Identity} own Token");
        var ownNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var token in descriptor.OwnTokens)
        {
            if (token.Stage != TokenStage.Control)
            {
                throw new ThemeSchemaException(
                    $"Control Token '{descriptor.Identity}:{token.Name}' must use the Control stage.");
            }

            if (!ownNames.Add(token.Name))
            {
                throw new ThemeSchemaException(
                    $"Control '{descriptor.Identity}' contains duplicate own Token '{token.Name}'.");
            }
            if (globalTokens.ContainsKey(token.Name))
            {
                throw new ThemeSchemaException(
                    $"Control '{descriptor.Identity}' Own Token '{token.Name}' conflicts with a Global Token.");
            }
        }
    }

    private static Dictionary<TKey, TDescriptor> BuildUniqueMap<TDescriptor, TKey>(
        IEnumerable<TDescriptor> descriptors,
        Func<TDescriptor, TKey> keySelector,
        IEqualityComparer<TKey> comparer,
        string kind)
        where TDescriptor : class
        where TKey : notnull
    {
        var map = new Dictionary<TKey, TDescriptor>(comparer);
        foreach (var descriptor in descriptors)
        {
            var key = keySelector(descriptor);
            if (!map.TryAdd(key, descriptor))
            {
                throw new ThemeSchemaException($"Duplicate {kind} identity '{key}'.");
            }
        }

        return map;
    }

    private static void ValidateDenseSlots<TDescriptor>(
        IReadOnlyList<TDescriptor> descriptors,
        Func<TDescriptor, int> slotSelector,
        string kind)
    {
        for (var index = 0; index < descriptors.Count; index++)
        {
            var slot = slotSelector(descriptors[index]);
            if (slot != index)
            {
                throw new ThemeSchemaException(
                    $"The {kind} slot table must be contiguous from zero; expected {index}, found {slot}.");
            }
        }
    }

    private static TDescriptor[] ToOrderedArray<TDescriptor, TKey>(
        IEnumerable<TDescriptor> source,
        Func<TDescriptor, TKey> keySelector,
        IComparer<TKey> comparer,
        Func<TDescriptor[], TDescriptor[]> sortFallback)
    {
        var array = source.ToArray();
        if (array.Length == 0)
        {
            return array;
        }
        var previous = keySelector(array[0]);
        for (var index = 1; index < array.Length; index++)
        {
            var current = keySelector(array[index]);
            if (comparer.Compare(previous, current) > 0)
            {
                return sortFallback(array);
            }
            previous = current;
        }
        return array;
    }

    private sealed class ControlIdentityKeyComparer : IComparer<ControlTokenIdentity>
    {
        internal static readonly ControlIdentityKeyComparer Instance = new();

        public int Compare(ControlTokenIdentity left, ControlTokenIdentity right)
        {
            var result = string.CompareOrdinal(left.Catalog, right.Catalog);
            return result != 0 ? result : string.CompareOrdinal(left.Id, right.Id);
        }
    }

    // Combined domain: startup registries whose inputs are entirely compile-time fingerprinted
    // compose the revision from the package constants instead of re-walking every schema field.
    // In-process determinism and content discrimination are the only requirements; combined
    // values never mix with full-walk values in a comparable way.
    private static ThemeSchemaRevision ComputeCombinedRevision(
        ulong globalSchemaFingerprint,
        IReadOnlyList<PackageSchemaFingerprint> packageFingerprints)
    {
        var fingerprint = new SchemaFingerprintBuilder();
        fingerprint.Add("AtomUI.PackageSchemaRevision");
        fingerprint.Add(2); // Combined schema format version, independent of the full-walk format.
        fingerprint.Add(globalSchemaFingerprint);
        fingerprint.Add(packageFingerprints.Count);
        foreach (var package in packageFingerprints)
        {
            fingerprint.Add(package.PackageId);
            fingerprint.Add(package.Fingerprint);
        }
        return new ThemeSchemaRevision(fingerprint.Value);
    }

    // Compile-time revisions (startup image stamp, Core's global fingerprint) cover only the token schema. The languages
    // and rules of packages are folded in on every path; their revisions are the module version ids of their
    // assemblies, so a code change invalidates every cache that depends on them.
    private static ThemeSchemaRevision FoldLanguages(
        ThemeSchemaRevision revision,
        IReadOnlyList<DesignLanguageDescriptor> languages,
        IReadOnlyList<ControlTokenRuleDescriptor> rules)
    {
        if (languages.Count == 0 && rules.Count == 0)
        {
            return revision;
        }
        var fingerprint = new SchemaFingerprintBuilder();
        fingerprint.Add("AtomUI.DesignLanguageRevision");
        fingerprint.Add(1);
        fingerprint.Add(revision.Value);
        fingerprint.Add(languages.Count);
        foreach (var language in languages)
        {
            fingerprint.Add(language.Id);
            fingerprint.Add(language.Revision.ToString("N", CultureInfo.InvariantCulture));
            fingerprint.Add(language.LanguageTokens.Count);
            foreach (var token in language.LanguageTokens)
            {
                fingerprint.Add(token.Name);
                fingerprint.Add((byte)token.Stage);
            }
        }
        fingerprint.Add(rules.Count);
        foreach (var rule in rules)
        {
            fingerprint.Add(rule.LanguageTokenType.FullName ?? rule.LanguageTokenType.Name);
            fingerprint.Add(rule.Control.Catalog);
            fingerprint.Add(rule.Control.Id);
            fingerprint.Add(rule.Revision.ToString("N", CultureInfo.InvariantCulture));
        }
        return new ThemeSchemaRevision(fingerprint.Value);
    }

    private static ControlTokenRuleDescriptor[] OrderTokenRules(IEnumerable<ControlTokenRuleDescriptor>? rules)
    {
        if (rules is null)
        {
            return Array.Empty<ControlTokenRuleDescriptor>();
        }
        // Project the type names once before sorting. NativeAOT can rebuild a name each time FullName is read.
        return rules.Select(static descriptor => descriptor ??
                throw new ArgumentException("Control rule descriptors cannot contain null.", nameof(rules)))
            .OrderBy(static descriptor => descriptor.LanguageTokenType.FullName, StringComparer.Ordinal)
            .ThenBy(static descriptor => descriptor.Control, ControlIdentityKeyComparer.Instance)
            .ToArray();
    }

    private static FrozenDictionary<(Type LanguageTokenType, ControlTokenIdentity Control), ControlTokenRuleDescriptor>
        BuildTokenRuleMap(IReadOnlyList<ControlTokenRuleDescriptor> rules)
    {
        var map = new Dictionary<(Type LanguageTokenType, ControlTokenIdentity Control), ControlTokenRuleDescriptor>(
            rules.Count);
        foreach (var descriptor in rules)
        {
            if (!map.TryAdd((descriptor.LanguageTokenType, descriptor.Control), descriptor))
            {
                throw new ThemeSchemaException(
                    $"Duplicate control token rule for '{descriptor.LanguageTokenType.Name}' and control '{descriptor.Control}'.");
            }
        }
        return map.ToFrozenDictionary();
    }

    private static void ValidateLanguage(DesignLanguageDescriptor language,
        IReadOnlyDictionary<string, TokenDescriptor> globalTokens)
    {
        ValidateDenseSlots(language.LanguageTokens, static token => token.Slot, $"{language.Id} language Token");
        foreach (var token in language.LanguageTokens)
        {
            if (token.Stage is not (TokenStage.Seed or TokenStage.Language))
            {
                throw new ThemeSchemaException(
                    $"Language Token '{language.Id}:{token.Name}' must use the Seed or Language stage.");
            }
            if (globalTokens.ContainsKey(token.Name))
            {
                throw new ThemeSchemaException(
                    $"Language Token '{language.Id}:{token.Name}' conflicts with a Global Token.");
            }
        }
        foreach (var seed in language.Axes.AdjustableSeeds)
        {
            if (seed.Stage != TokenStage.Seed)
            {
                throw new ThemeSchemaException(
                    $"Design language '{language.Id}' declares '{seed.Name}' as an adjustable seed, but it is not a seed.");
            }
        }
    }

    private static ThemeSchemaRevision ComputeRevision(
        IReadOnlyList<TokenDescriptor> globalTokens,
        IReadOnlyList<ControlTokenDescriptor> controls,
        IReadOnlyList<ControlThemeAssetDescriptor> themeAssets)
    {
        var fingerprint = new SchemaFingerprintBuilder();
        // Only this revision calculation owns the cache; no runtime Types are retained globally.
        var typeNames = new Dictionary<Type, (string AssemblyName, string TypeName)>();
        fingerprint.Add(globalTokens.Count);
        foreach (var token in globalTokens)
        {
            AddToken(ref fingerprint, token, typeNames);
        }

        fingerprint.Add(controls.Count);
        foreach (var control in controls)
        {
            fingerprint.Add(control.Identity.Catalog);
            fingerprint.Add(control.Identity.Id);
            fingerprint.Add(control.ControlType.AssemblyQualifiedName!);
            fingerprint.Add(control.Slot);
            fingerprint.Add(control.OwnTokens.Count);
            foreach (var token in control.OwnTokens)
            {
                AddToken(ref fingerprint, token, typeNames);
            }
        }

        fingerprint.Add(themeAssets.Count);
        foreach (var asset in themeAssets)
        {
            AddAssetSchema(ref fingerprint, asset);
            fingerprint.Add(asset.ResourceKeySchemaFingerprint);
        }

        return new ThemeSchemaRevision(fingerprint.Value);
    }

    private static void AddAssetSchema(ref SchemaFingerprintBuilder fingerprint, ControlThemeAssetDescriptor asset)
    {
        fingerprint.Add(ControlThemeFingerprintFormat.ResourceKeySchema);
        AddAssetSchemaCore(ref fingerprint, asset);
    }

    internal static void AddAssetSchemaCore(ref SchemaFingerprintBuilder fingerprint, ControlThemeAssetDescriptor asset)
    {
        fingerprint.Add(asset.AssetId);
        fingerprint.Add(asset.AssetUri.ToString());
        fingerprint.Add(asset.ExportedThemes.Count);
        foreach (var export in asset.ExportedThemes)
        {
            fingerprint.Add(export.TargetType.AssemblyQualifiedName!);
            fingerprint.Add(export.LanguageType is not null ? (byte)2 : export.ResourceKey is Type ? (byte)1 : (byte)0);
            fingerprint.Add(export.ResourceKey is Type type ? type.AssemblyQualifiedName! : (string)export.ResourceKey);
            if (export.LanguageType is { } language)
            {
                fingerprint.Add(language.AssemblyQualifiedName!);
                fingerprint.Add(export.LanguageTokenType!.AssemblyQualifiedName!);
            }
        }
        fingerprint.Add(asset.RequiredTokenOwners.Count);
        foreach (var identity in asset.RequiredTokenOwners)
        {
            fingerprint.Add(identity.Catalog);
            fingerprint.Add(identity.Id);
            fingerprint.Add(identity.OwnerType!.AssemblyQualifiedName!);
        }
        fingerprint.Add(asset.SemanticThemeBindings.Count);
        foreach (var binding in asset.SemanticThemeBindings)
        {
            fingerprint.Add(binding.OwnerIdentity.Catalog);
            fingerprint.Add(binding.OwnerIdentity.Id);
            fingerprint.Add(binding.OwnerIdentity.OwnerType!.AssemblyQualifiedName!);
            fingerprint.Add(binding.PropertyName);
            fingerprint.Add(binding.TargetType.AssemblyQualifiedName!);
        }
    }

    private static void AddToken(
        ref SchemaFingerprintBuilder fingerprint,
        TokenDescriptor token,
        Dictionary<Type, (string AssemblyName, string TypeName)> typeNames)
    {
        fingerprint.Add(token.Name);
        fingerprint.Add(token.Slot);
        fingerprint.Add((byte)token.Stage);
        AddTypeName(ref fingerprint, token.ValueType, typeNames);
        AddResourceKey(ref fingerprint, token.ResourceKey, typeNames);
    }

    private static void AddTypeName(
        ref SchemaFingerprintBuilder fingerprint,
        Type type,
        Dictionary<Type, (string AssemblyName, string TypeName)> typeNames)
    {
        if (!typeNames.TryGetValue(type, out var names))
        {
            names = (type.Assembly.GetName().Name ?? string.Empty, type.FullName ?? type.Name);
            typeNames.Add(type, names);
        }
        fingerprint.Add(names.AssemblyName);
        fingerprint.Add(names.TypeName);
    }

    private static void AddResourceKey(
        ref SchemaFingerprintBuilder fingerprint,
        object resourceKey,
        Dictionary<Type, (string AssemblyName, string TypeName)> typeNames)
    {
        var keyType = resourceKey.GetType();
        AddTypeName(ref fingerprint, keyType, typeNames);
        switch (resourceKey)
        {
            case Enum enumValue:
                fingerprint.Add(unchecked((ulong)Convert.ToInt64(enumValue, CultureInfo.InvariantCulture)));
                break;
            case string stringValue:
                fingerprint.Add(stringValue);
                break;
            default:
                throw new ThemeSchemaException(
                    $"Resource key type '{keyType.FullName}' must be an enum or string to participate in a deterministic schema.");
        }
    }
}

internal sealed class ThemeSchemaException : Exception
{
    internal ThemeSchemaException(string message)
        : base(message)
    {
    }
}
