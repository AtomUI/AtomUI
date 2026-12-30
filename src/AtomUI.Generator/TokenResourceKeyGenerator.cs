using Microsoft.CodeAnalysis;

namespace AtomUI.Generator;

/// <summary>
/// Produces the build-time output of a package from its Token, design language and <c>[SemanticPart]</c>
/// declarations, its theme AXAML assets and its compiled theme inputs: the registration of a control package, the
/// theme build contracts and compiled theme package, the startup image, the theme schema, the Semantic Part
/// manifest and the resource key class. The checks of the theme assets run in the same pass. A compilation in
/// which <c>TokenResourceExtension&lt;T&gt;</c> cannot be found produces no output.
/// </summary>
[Generator]
public class TokenResourceKeyGenerator : IIncrementalGenerator
{
    /// <summary>
    /// Registers the pipeline that combines the Token, design language and <c>[SemanticPart]</c> declarations, the
    /// theme assets, the compiled theme inputs, the startup references and the localization model with the compilation,
    /// and writes the package output as implementation source.
    /// </summary>
    public void Initialize(IncrementalGeneratorInitializationContext initContext)
    {
        // Attribute providers cache metadata names only. Bind their symbols against this compilation
        // inside one transform, and detach every result before returning to the incremental graph.
        IncrementalValueProvider<System.Collections.Immutable.ImmutableArray<string>> Declarations(string attribute) =>
            initContext.SyntaxProvider.ForAttributeWithMetadataName(attribute, static (_, _) => true,
                static (context, _) => RegistrationType.MetadataNameOf((INamedTypeSymbol)context.TargetSymbol)).Collect();
        var declarations = Declarations(TargetMarkConstants.GlobalDesignTokenAttribute)
            .Combine(Declarations(TargetMarkConstants.ControlDesignTokenAttribute))
            .Combine(Declarations(TargetMarkConstants.LanguageDesignTokenAttribute))
            .Combine(Declarations(TargetMarkConstants.SemanticPartAttribute))
            .Combine(Declarations(TargetMarkConstants.DesignLanguageAttribute));
        var assets = initContext.AdditionalTextsProvider
            .Where(static text => text.Path.EndsWith(".axaml", StringComparison.OrdinalIgnoreCase))
            .Combine(initContext.AnalyzerConfigOptionsProvider)
            .Where(static input =>
            {
                input.Right.GetOptions(input.Left).TryGetValue("build_metadata.AdditionalFiles.Link", out var link);
                return ThemeAssetInfo.IsThemeAssetPath(input.Left.Path) ||
                       ThemeAssetInfo.IsThemeAssetPath(string.IsNullOrWhiteSpace(link) ? input.Left.Path : link!);
            })
            .Select(static (input, token) =>
            {
                input.Right.GlobalOptions.TryGetValue("build_property.AtomUIThemeAssetProjectDirectory", out var directory);
                input.Right.GetOptions(input.Left).TryGetValue("build_metadata.AdditionalFiles.Link", out var link);
                return new ThemeAssetInput(input.Left.Path, input.Left.GetText(token)?.ToString() ?? "", directory, link);
            })
            .Collect();
        var inputs = initContext.CompilationProvider.Combine(initContext.AnalyzerConfigOptionsProvider).Combine(declarations).Combine(assets);
        var themeInputs = initContext.AdditionalTextsProvider
            .Where(static file => file.Path.EndsWith(AtomUI.Theme.Build.CompiledThemeInput.Extension, StringComparison.OrdinalIgnoreCase))
            .Select(static (file, token) => (file.Path, Text: file.GetText(token)?.ToString() ?? "")).Collect();
        var roleTables = initContext.AdditionalTextsProvider
            .Where(static file => file.Path.EndsWith(".design-roles.md", StringComparison.Ordinal))
            .Select(static (file, token) => file.GetText(token)?.ToString() ?? string.Empty)
            .Collect();
        var output = inputs.Combine(themeInputs).Combine(StartupReferenceReader.Create(initContext))
            .Combine(Localization.LocalizationCompilationProvider.Create(initContext)).Combine(roleTables)
            .Select(static (combined, cancellationToken) =>
        {
            var tables = combined.Right;
            var input = combined.Left.Left.Left.Left;
            var themeInputs = combined.Left.Left.Left.Right;
            var references = combined.Left.Left.Right;
            var localization = combined.Left.Right;
            var compilation = input.Left.Left.Left;
            var options = input.Left.Left.Right;
            var declarations = input.Left.Right.Left;
            var languageDeclarations = input.Left.Right.Right;
            var documents = new Dictionary<string, System.Xml.Linq.XElement>(StringComparer.Ordinal);
            var assets = input.Right.Select(asset =>
            {
                var info = ThemeAssetInfo.Create(asset.AsAdditionalText(), asset.Directory, asset.Link,
                    cancellationToken, out var root);
                if (root is not null && !documents.ContainsKey(info.Path))
                {
                    documents.Add(info.Path, root);
                }

                return info;
            }).ToArray();
            var context = new GenerationOutput();
            if (compilation.GetTypeByMetadataName("AtomUI.Theme.Resources.TokenResourceExtension`1") is null)
            {
                return context.Freeze();
            }

            var assemblyName = compilation.AssemblyName ?? "AtomUI";
            var packageId = ThemeGeneratorOptions.GetPackageId(options, assemblyName);
            var catalog = ThemeGeneratorOptions.GetControlCatalog(options, assemblyName);
            var info = new TokenInfo();
            foreach (var name in declarations.Left.Left.Left.Distinct(StringComparer.Ordinal))
            {
                var symbol = compilation.GetTypeByMetadataName(name);
                if (symbol is null)
                {
                    continue;
                }

                foreach (var reference in symbol.DeclaringSyntaxReferences)
                {
                    var walker = new TokenPropertyWalker(compilation.GetSemanticModel(reference.SyntaxTree));
                    walker.Visit(reference.GetSyntax(cancellationToken));
                    foreach (var token in walker.TokenNames)
                    {
                        info.Tokens.Add(new(token, walker.TokenResourceCatalog!));
                    }

                    info.SchemaTokens.UnionWith(walker.SchemaTokens);
                }
            }
            var ownTokens = new List<ControlTokenInfo>();
            foreach (var name in declarations.Left.Left.Right.Distinct(StringComparer.Ordinal))
            {
                var symbol = compilation.GetTypeByMetadataName(name);
                var reference = symbol?.DeclaringSyntaxReferences.FirstOrDefault();
                if (reference is null)
                {
                    continue;
                }

                var walker = new ControlTokenPropertyWalker(compilation.GetSemanticModel(reference.SyntaxTree), cancellationToken);
                walker.Visit(reference.GetSyntax(cancellationToken));
                ownTokens.Add(walker.ControlTokenInfo);
            }
            var localLanguages = DesignLanguages.LocalLanguageModel.Collect(compilation, declarations.Left.Right,
                languageDeclarations, context.ReportDiagnostic, cancellationToken);
            var semanticDeclarations = declarations.Right.Distinct(StringComparer.Ordinal).Select(compilation.GetTypeByMetadataName)
                .Where(static symbol => symbol is not null).Select(symbol => SemanticControlDeclaration.Create(symbol!, cancellationToken)).ToArray();
            var globalNames = compilation.GetTypeByMetadataName("AtomUI.Theme.Resources.SharedTokenKey")?.GetMembers().OfType<IFieldSymbol>()
                .Where(static field => field.HasConstantValue && field.Name != "value__")
                .OrderBy(static field => Convert.ToInt64(field.ConstantValue, System.Globalization.CultureInfo.InvariantCulture))
                .Select(static field => field.Name).ToArray() ?? Array.Empty<string>();
            if (info.SchemaTokens.Count > 0)
            {
                globalNames = info.SchemaTokens.OrderBy(t => t.Name, StringComparer.Ordinal).Select(t => t.Name).ToArray();
            }

            info.AvailableGlobalTokenNames.UnionWith(globalNames);
            info.AvailableGlobalTokenNames.UnionWith(info.Tokens.Select(t => t.Name));
            var controlInfos = ControlThemeModelBuilder.Build(compilation, ownTokens,
                info.AvailableGlobalTokenNames, context.ReportDiagnostic).ToList();
            var hasSemanticRuntime = compilation.GetTypeByMetadataName("AtomUI.Theme.Schema.ControlSemanticDescriptor") is not null;
            var resourceFacts = new RegistrationModelBuilder(compilation, packageId, catalog, context.ReportDiagnostic);
            var registrationAssets = assets.Where(static asset => ThemeAssetInfo.IsThemeAssetPath(asset.AssetPath)).ToArray();
            resourceFacts.ReadResources(registrationAssets, documents, semanticDeclarations);
            var semanticControls = hasSemanticRuntime ? SemanticPartModelBuilder.Build(compilation, semanticDeclarations, registrationAssets, resourceFacts, context.ReportDiagnostic) : Array.Empty<SemanticControlDeclaration>();
            if (hasSemanticRuntime)
            {
                ExternalThemeSemanticValidator.Validate(compilation, registrationAssets, context.ReportDiagnostic, cancellationToken);
                SemanticThemeFacts.Write(context, registrationAssets);
            }
            RegistrationPackage? ownRegistration = null;
            if (compilation.GetTypeByMetadataName("AtomUI.Registration.ControlPackageMarkerAttribute") is not null)
            {
                if (compilation.GetTypeByMetadataName("AtomUI.Registration.ControlPackageDefinition") is null)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Diagnostics.AtomUIDiagnosticDescriptors.StartupManifestInvalid,
                        Location.None, $"'{packageId}' requires the AtomUI control package definition contract"));
                    return context.Freeze();
                }
                controlInfos.RemoveAll(static control => !control.HasOwnToken);
                var package = resourceFacts.Build(controlInfos, semanticControls, globalNames);
                ownRegistration = package;
                if (RegistrationFrameworkResolver.TryResolve(compilation, options.GlobalOptions, out var framework, out var error))
                {
                    TypeMapRegistrationWriter.Write(context, package,
                        supportsTypeMap: framework == AtomUI.Build.Tasks.Registration.RegistrationFrameworkFamily.OfficialTypeMap);
                }
                else
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        Diagnostics.AtomUIDiagnosticDescriptors.RegistrationUnsupportedBackend, Location.None, error));
                }
            }
            ThemeBuildContracts? contracts = null;
            AtomUI.Theme.Definitions.Compiled.CompiledThemeManifest? ownTheme = null;
            if (ThemeBuildContracts.HasAbi(compilation))
            {
                contracts = ThemeBuildContracts.Build(compilation, catalog, info.SchemaTokens, controlInfos, localLanguages, context);
                contracts.Write(context);
                ownTheme = CompiledThemePackageWriter.Write(context, compilation, contracts, themeInputs, assemblyName, packageId);
            }
            else if (themeInputs.Length != 0)
            {
                CompiledThemePackageWriter.Error(context, null, 0, 0, "Compiled theme inputs require generated ABI v1.");
            }
            info.ControlThemeInfos.AddRange(controlInfos);
            // Token identities of this package: controls with Own Tokens plus identity-only controls that the
            // registration model adds for exported themes (IconButton, OptionButtonGroup, ...), and owners published
            // by referenced packages. Collected after the registration build so identity-only controls are included.
            var identityControls = new HashSet<string>(
                controlInfos.Where(static control => control.HasDescriptor).Select(static control => control.ControlName),
                StringComparer.Ordinal);
            identityControls.UnionWith(ThemeAssetConsumptionAnalyzer.GetReferencedIdentityControls(compilation));
            // Analyses the theme AXAML against those identities; documents never enter the cache.
            var analyzedAssets = new HashSet<string>(StringComparer.Ordinal);
            foreach (var asset in assets)
            {
                if (analyzedAssets.Add(asset.Path) && documents.TryGetValue(asset.Path, out var assetRoot))
                {
                    ThemeAssetConsumptionAnalyzer.Analyze(asset, assetRoot, identityControls, context.ReportDiagnostic);
                }
            }
            // Promise state of every Own Token and the global Token consumption map, from the parsed theme AXAML and this package's code.
            var consumption = OwnTokenReferenceAnalysis.Analyze(compilation, catalog, controlInfos,
                info.AvailableGlobalTokenNames, identityControls, documents.Values, cancellationToken);
            OwnTokenReferenceAnalysis.Report(consumption, context.ReportDiagnostic);
            new GeneratedThemeConsumptionWriter(context, assemblyName, consumption).Write();
            StartupImageWriter.Write(context, compilation, ownRegistration, references, localization, contracts, ownTheme);
            ThemeControlCatalogMetadataWriter.Write(context, catalog);
            if (info.SchemaTokens.Count > 0 || controlInfos.Count > 0)
            {
                new GeneratedThemeSchemaWriter(context, assemblyName, info.SchemaTokens, controlInfos, ThemeBuildContracts.HasAbi(compilation)).Write();
                DesignTokenRoleWriter.Write(context, compilation, catalog, info.SchemaTokens, controlInfos, tables);
            }
            // The token schema digest that a value package records and the runtime compares.
            var tokenSchemaDigest = TokenSchemaDigestWriter.Write(context, compilation, controlInfos);
            var controlToken = compilation.GetTypeByMetadataName(TargetMarkConstants.ControlTokenInterface);
            // Bound terminal tokens get their IControlToken half.
            ControlTokenIdentityWriter.Write(context, ControlTokenBindings.GetBindings(compilation, controlInfos),
                controlToken?.GetMembers("TokenSchemaDigest").IsEmpty == false ? tokenSchemaDigest : null);

            if (hasSemanticRuntime)
            {
                new SemanticPartManifestWriter(context, assemblyName, catalog, semanticControls,
                !SemanticPartStyleContract.HasCanonicalXmlnsDefinition(compilation.Assembly)).Write();
            }

            new ResourceKeyClassWriter(context, info, catalog).Write();
            return context.Freeze();
        }).WithTrackingName("ControlRegistrationOutput");
        initContext.RegisterImplementationSourceOutput(output, static (context, output) => output.Write(context));
    }
}
