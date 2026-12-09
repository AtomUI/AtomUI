using AtomUI.Core.Tests.Theme;
using AtomUI.Media;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Generated.AtomUICore;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Definitions;
using AtomUI.Theme.Schema;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Media;

/// <summary>
/// A language's <see cref="SurfaceContrastScheme" /> reaches control rules at compile time and colors an instance
/// brings at run time alike, and every usage it does not answer falls back to the framework rule.
/// </summary>
public class SurfaceContrastSchemeTests
{
    private static readonly SurfaceSolver Marker = (palette, inputs, _) =>
        new BrandSurfaceColors(inputs.Foreground.Color, inputs.Rest.Color, inputs.Rest.Color, inputs.Rest.Color);

    private sealed class SchemeLanguage : DesignLanguage<ProbeLanguageToken>
    {
        private static readonly DesignLanguageAxes s_axes = new(
            [ProbeLanguage.ProbeStyle], ProbeLanguage.ProbeStyle, [DesignDensity.Default], [DesignIdiom.Desktop], []);

        public override string Id => "SchemeProbe";

        public override DesignLanguageAxes Axes => s_axes;

        public override SurfaceContrastScheme SurfaceContrastScheme { get; } = new KeepSolidLabels();

        public override void DefineSeeds(in DesignVariant variant, DesignToken seed, ProbeLanguageToken languageSeed)
        {
        }

        public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, ProbeLanguageToken language)
        {
        }

        public SurfaceSolver? GlobalSolver { get; private set; }

        public override void DeriveGlobal(in TokenEvaluationContext<ProbeLanguageToken> context, DesignToken token) =>
            GlobalSolver = context.SurfaceSolver(SurfaceUsage.SolidLabel);
    }

    private sealed class KeepSolidLabels : SurfaceContrastScheme
    {
        public override bool TryGetSolver(SurfaceUsage usage, in DesignVariant variant, out SurfaceSolver? solver)
        {
            solver = usage == SurfaceUsage.SolidLabel ? Marker : null;
            return solver is not null;
        }
    }

    private static readonly DesignVariant Variant =
        new(ProbeLanguage.ProbeStyle, ThemeAppearance.Light, DesignDensity.Default, DesignIdiom.Desktop);

    /// <summary>
    /// A control token rule gets the rule its language answers, and the framework rule for usages it does not answer.
    /// </summary>
    [Fact]
    public void A_Control_Rule_Gets_The_Rule_Of_Its_Language()
    {
        var descriptor = new DesignLanguageDescriptor(new SchemeLanguage(), Array.Empty<TokenDescriptor>());
        var context = new TokenEvaluationContext<ProbeLanguageToken>(Variant, new ProbeLanguageToken(), descriptor,
            [descriptor]);

        context.SurfaceSolver(SurfaceUsage.SolidLabel).ShouldBe(Marker);
        context.SurfaceSolver(SurfaceUsage.LabelOnFill).ShouldBe(SurfaceSolvers.For(SurfaceUsage.LabelOnFill));
    }

    private static readonly SurfaceSolver DarkMarker = (palette, inputs, _) =>
        new BrandSurfaceColors(inputs.Foreground.Color, inputs.Rest.Color, inputs.Rest.Color, inputs.Rest.Color);

    private sealed class ByAppearance : SurfaceContrastScheme
    {
        public override bool TryGetSolver(SurfaceUsage usage, in DesignVariant variant, out SurfaceSolver? solver)
        {
            solver = usage == SurfaceUsage.SolidLabel
                ? variant.Appearance == ThemeAppearance.Dark ? DarkMarker : Marker
                : null;
            return solver is not null;
        }
    }

    private sealed class AppearanceLanguage : DesignLanguage<ProbeLanguageToken>
    {
        private static readonly DesignLanguageAxes s_axes = new(
            [ProbeLanguage.ProbeStyle], ProbeLanguage.ProbeStyle, [DesignDensity.Default], [DesignIdiom.Desktop], []);

        public override string Id => "AppearanceProbe";

        public override DesignLanguageAxes Axes => s_axes;

        public override SurfaceContrastScheme SurfaceContrastScheme { get; } = new ByAppearance();

        public override void DefineSeeds(in DesignVariant variant, DesignToken seed, ProbeLanguageToken languageSeed)
        {
        }

        public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, ProbeLanguageToken language)
        {
        }

        public override void DeriveGlobal(in TokenEvaluationContext<ProbeLanguageToken> context, DesignToken token)
        {
        }
    }

    /// <summary>
    /// A language token that extends the probe token: its language answers no usage and inherits the scheme of the
    /// language of the base token type.
    /// </summary>
    public sealed class DerivedProbeLanguageToken : ProbeLanguageToken;

    private sealed class InheritingLanguage : DesignLanguage<DerivedProbeLanguageToken>
    {
        private static readonly DesignLanguageAxes s_axes = new(
            [ProbeLanguage.ProbeStyle], ProbeLanguage.ProbeStyle, [DesignDensity.Default], [DesignIdiom.Desktop], []);

        public override string Id => "InheritingProbe";

        public override DesignLanguageAxes Axes => s_axes;

        public override void DefineSeeds(in DesignVariant variant, DesignToken seed, DerivedProbeLanguageToken languageSeed)
        {
        }

        public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, DerivedProbeLanguageToken language)
        {
        }

        public override void DeriveGlobal(in TokenEvaluationContext<DerivedProbeLanguageToken> context, DesignToken token)
        {
        }
    }

    /// <summary>
    /// A scheme that varies by appearance gives the rule of the variant it is asked for, at compile time as at run time.
    /// </summary>
    [Fact]
    public void The_Rule_Of_A_Usage_Follows_The_Variant_It_Is_Asked_For()
    {
        var descriptor = new DesignLanguageDescriptor(new AppearanceLanguage(), Array.Empty<TokenDescriptor>());
        var dark = Variant with { Appearance = ThemeAppearance.Dark };

        SurfaceContrastSelection.Resolve(descriptor, [descriptor], Variant, SurfaceUsage.SolidLabel).ShouldBe(Marker);
        SurfaceContrastSelection.Resolve(descriptor, [descriptor], dark, SurfaceUsage.SolidLabel).ShouldBe(DarkMarker);
        new TokenEvaluationContext<ProbeLanguageToken>(dark, new ProbeLanguageToken(), descriptor, [descriptor])
            .SurfaceSolver(SurfaceUsage.SolidLabel).ShouldBe(DarkMarker);
    }

    /// <summary>
    /// A language that answers no usage inherits the scheme of the language of its base token type, then the framework rule.
    /// </summary>
    [Fact]
    public void A_Language_Without_An_Answer_Inherits_The_Scheme_Of_Its_Base_Language()
    {
        var baseLanguage = new DesignLanguageDescriptor(new SchemeLanguage(), Array.Empty<TokenDescriptor>());
        var derived = new DesignLanguageDescriptor(new InheritingLanguage(), Array.Empty<TokenDescriptor>());

        SurfaceContrastSelection.Resolve(derived, [derived, baseLanguage], Variant, SurfaceUsage.SolidLabel).ShouldBe(Marker);
        SurfaceContrastSelection.Resolve(derived, [derived, baseLanguage], Variant, SurfaceUsage.LabelOnFill)
                                .ShouldBe(SurfaceSolvers.For(SurfaceUsage.LabelOnFill));
        SurfaceContrastSelection.Resolve(derived, [derived], Variant, SurfaceUsage.SolidLabel)
                                .ShouldBe(SurfaceSolvers.For(SurfaceUsage.SolidLabel));
    }

    /// <summary>
    /// A control whose configuration fixes its appearance records the variant it was compiled in, for its run-time rules.
    /// </summary>
    [Fact]
    public void A_Control_With_A_Fixed_Appearance_Keeps_The_Variant_It_Was_Compiled_In()
    {
        var button = ThemeCompilerTests.CreateCompilerButtonDescriptor();
        var snapshot = ThemeTestSnapshotFactory.Compile(new ThemeConfigBuilder()
            .WithControl(CompilerButtonToken.ControlIdentity,
                new ControlThemeConfigBuilder().WithAppearance(ThemeAppearance.Dark).Build())
            .Build(), button);
        snapshot.Registry.TryGetControl(CompilerButtonToken.ControlIdentity, out var control).ShouldBeTrue();

        snapshot.Variant.Appearance.ShouldBe(ThemeAppearance.Light);
        snapshot.Controls[control!.Slot].Variant.Appearance.ShouldBe(ThemeAppearance.Dark);
        snapshot.Controls[control.Slot].Variant.Style.ShouldBe(snapshot.Variant.Style);
    }

    /// <summary>
    /// Without a theme snapshot every usage resolves to the framework rule.
    /// </summary>
    [Fact]
    public void Run_Time_Selection_Without_A_Snapshot_Uses_The_Framework_Rule()
    {
        foreach (var usage in Enum.GetValues<SurfaceUsage>())
        {
            SurfaceContrastSelection.Resolve(null, null, usage).ShouldBe(SurfaceSolvers.For(usage));
        }
    }

    /// <summary>
    /// A context created without a language descriptor uses the framework rule.
    /// </summary>
    [Fact]
    public void A_Context_Without_A_Language_Uses_The_Framework_Rule()
    {
        var context = new TokenEvaluationContext<ProbeLanguageToken>(Variant, new ProbeLanguageToken());

        context.SurfaceSolver(SurfaceUsage.SolidLabel).ShouldBe(SurfaceSolvers.For(SurfaceUsage.SolidLabel));
    }

    /// <summary>
    /// The global derivation of a language gets the rule of that language.
    /// </summary>
    [Fact]
    public void The_Global_Derivation_Gets_The_Rule_Of_Its_Language()
    {
        var language = new SchemeLanguage();
        var descriptor = new DesignLanguageDescriptor(language, Array.Empty<TokenDescriptor>());

        language.DeriveGlobalCore(Variant, new ProbeLanguageToken(), new DesignToken(), descriptor, [descriptor]);

        language.GlobalSolver.ShouldBe(Marker);
    }

    /// <summary>
    /// The compiler hands the language to the global derivation, so it gets the language's rule.
    /// </summary>
    [Fact]
    public void The_Compiler_Hands_The_Language_To_The_Global_Derivation()
    {
        var language = new SchemeLanguage();
        var descriptor = new DesignLanguageDescriptor(language, Array.Empty<TokenDescriptor>());
        var registry = new ThemeSchemaRegistry(GeneratedThemeSchema.GetGlobalTokens(),
            Array.Empty<ControlTokenDescriptor>(), [descriptor], null, Array.Empty<ControlTokenRuleDescriptor>());
        var definition = ThemeTestSnapshotFactory.CreateLanguageDefinition(descriptor);
        var defaults = ThemeCompiler.CreateDefinitionDefaults(definition, registry);
        var config = new NormalizedThemeConfig(false, defaults.Axes, Array.Empty<NormalizedTokenValue>(),
            Array.Empty<LanguageTokenValue>(), Array.Empty<NormalizedControlThemeConfig>(), definition);

        new ThemeCompiler().Compile(new ThemeCompileInput(definition, new ThemeDefinitionRevision("test", "1", "A1"),
            config, registry, null, null));

        language.GlobalSolver.ShouldBe(Marker);
    }
}

