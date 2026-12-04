using AtomUI.Registration;
using AtomUI.Startup.Data;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Theme;

/// <summary>
/// Verifies language theme ownership and inheritance without executing resource factories.
/// </summary>
public sealed class LanguageThemeIndexTests
{
    /// <summary>
    /// A registered base theme remains available when only its descendant is selectable.
    /// </summary>
    [Fact]
    public void Registered_Base_Theme_Does_Not_Require_Enabling_Base_Language()
    {
        var language = Describe(new BrandLanguage());
        var baseTheme = Theme<ProbeLanguage>("base");
        var index = Index([baseTheme], [language]);

        index.Find(language, ButtonKey).ShouldBeSameAs(baseTheme);
        baseTheme.IsLoaded.ShouldBeFalse();

        var derivedTheme = Theme<BrandLanguage>("derived");
        var withOverride = Index([baseTheme, derivedTheme], [language]);
        withOverride.Find(language, ButtonKey).ShouldBeSameAs(derivedTheme);
    }

    /// <summary>
    /// Different languages can share a Token type while an ambiguous ancestor lookup is rejected.
    /// </summary>
    [Fact]
    public void Shared_Token_Type_Preserves_Direct_Owners_And_Rejects_Ambiguous_Inheritance()
    {
        var original = Describe(new ProbeLanguage());
        var alternate = Describe(new AlternateLanguage());
        var derived = Describe(new BrandLanguage());
        var first = Theme<ProbeLanguage>("first");
        var second = Theme<AlternateLanguage>("second");
        var index = Index([first, second], [original, alternate]);

        index.Find(original, ButtonKey).ShouldBeSameAs(first);
        index.Find(alternate, ButtonKey).ShouldBeSameAs(second);

        var error = Should.Throw<ThemeSchemaException>(() =>
            Index([second, first], [derived]));
        error.Message.ShouldContain("ambiguous inherited theme");
        error.Message.ShouldContain("'first'");
        error.Message.ShouldContain("'second'");
        first.IsLoaded.ShouldBeFalse();
        second.IsLoaded.ShouldBeFalse();
    }

    /// <summary>
    /// A duplicate slot reports the same assets regardless of registration order.
    /// </summary>
    [Fact]
    public void Duplicate_Registration_Reports_Both_Assets_Before_Materialization()
    {
        var first = Theme<ProbeLanguage>("first");
        var second = Theme<ProbeLanguage>("second");

        var error = Should.Throw<ThemeSchemaException>(() => Index([first, second], []));
        var reversed = Should.Throw<ThemeSchemaException>(() => Index([second, first], []));
        error.Message.ShouldBe(reversed.Message);
        error.Message.ShouldContain("'first' and 'second'");
        first.IsLoaded.ShouldBeFalse();
        second.IsLoaded.ShouldBeFalse();
    }

    /// <summary>
    /// The manifest carries the language and its Token type alongside the style key.
    /// </summary>
    [Fact]
    public void Startup_Manifest_Preserves_Language_And_Token_Identity()
    {
        var theme = new StartupLanguageThemeData(StartupPackageIndex.TypeKey(typeof(ProbeLanguage)),
            StartupPackageIndex.TypeKey(typeof(ProbeLanguageToken)), ButtonKey);
        var asset = new StartupAssetData("base", "avares://Tests/Base.axaml", 1, 0, [ButtonKey], [], [],
            languageThemes: [theme]);
        var package = new StartupPackageData("Tests", "Tests", [], [asset], 1);

        var decoded = StartupManifestCodec.Decode(StartupManifestCodec.Encode(package));
        decoded.Assets.Single().LanguageThemes.ShouldBe([theme]);
        var other = new StartupAssetData("other", "avares://Other/Theme.axaml", 1, 0, [ButtonKey], [], [],
            languageThemes: [theme]);
        var secondPackage = new StartupPackageData("Other", "Other", [], [other], 1);
        StartupManifestLinker.Validate([decoded, secondPackage]);
        StartupManifestLinker.ValidatePackageLanguageThemeSlots(decoded);
        Should.Throw<InvalidDataException>(() => StartupManifestLinker.ValidatePackageLanguageThemeSlots(
            new StartupPackageData("Combined", "Combined", [], [asset, other], 1)));
    }

    /// <summary>
    /// A conflicting addition leaves the committed template and its provider available.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Rejected_Runtime_Append_Preserves_The_Registered_Theme(bool registeredFactory)
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var committed = new ControlTheme(typeof(Button));
            var first = Package("Tests.First", () => new ResourceDictionary { [typeof(Button)] = committed });
            var conflict = Package("Tests.Second", () => throw new InvalidOperationException("Conflict executed its factory."));
            if (!registeredFactory)
            {
                conflict.ControlThemesProvider.ControlThemes.Add(new ResourceDictionary
                {
                    [typeof(Button)] = new ControlTheme(typeof(Button))
                });
                conflict = new ControlPackageRegistration(conflict.Id, conflict.Controls, conflict.ThemeAssets,
                    conflict.SemanticControls, conflict.ControlThemesProvider, []);
            }
            TestDesignLanguages.AttachWithAntDesign(application, builder => builder.Theme.AddControlPackage(first));
            var manager = (ThemeManager)application.GetThemeManager()!;
            var snapshot = manager.CurrentSnapshot;
            var button = new Button();
            var window = new Window { Content = button };
            try
            {
                window.Show();
                manager.ResolveScopedControlTheme(button, typeof(Button), application).ShouldBeSameAs(committed);

                var error = Should.Throw<ThemeSchemaException>(() => application.GetAtomUI().LoadPackages(
                    builder => builder.Theme.AddControlPackage(conflict)));
                error.Message.ShouldContain("'Tests.First' and 'Tests.Second'");
                manager.CurrentSnapshot.ShouldBeSameAs(snapshot);
                manager.ResolveScopedControlTheme(button, typeof(Button), application).ShouldBeSameAs(committed);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// Without the scoped theme adapter, an element takes the theme of its active language unless a nearer theme
    /// exists, and a type whose themes all belong to other languages keeps the native implicit lookup.
    /// </summary>
    [Fact]
    public void Managed_Fallback_Selects_The_Active_Language_Theme_And_Leaves_Other_Languages_To_The_Implicit_Lookup()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var language = new ControlTheme(typeof(Button));
            var nearer = new ControlTheme(typeof(Button));
            var active = Package("Tests.Active", () => new ResourceDictionary { [typeof(Button)] = language });
            var inactive = Package("Tests.Inactive", static () => new ResourceDictionary(), typeof(ProbeLanguage),
                typeof(TextBox));
            TestDesignLanguages.AttachWithAntDesign(application, builder =>
            {
                builder.Theme.AddControlPackage(active);
                builder.Theme.AddControlPackage(inactive);
            });
            var lookups = new LookupCounter();
            var button = new Button();
            var textBox = new TextBox();
            var plain = new Border();
            var window = new Window();
            window.Resources.MergedDictionaries.Add(lookups);
            try
            {
                window.Content = new StackPanel { Children = { button, textBox, plain } };
                window.Show();

                button.Theme.ShouldBeSameAs(language);
                textBox.Theme.ShouldBeNull();
                lookups.Count(typeof(Border)).ShouldBeGreaterThan(0);
                lookups.Count(typeof(TextBox)).ShouldBe(lookups.Count(typeof(Border)));

                window.Resources[typeof(Button)] = nearer;
                button.Theme.ShouldBeSameAs(nearer);
                window.Resources.Remove(typeof(Button));
                button.Theme.ShouldBeSameAs(language);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// An unbound language export fails before startup acquires ownership of the package dictionaries.
    /// </summary>
    [Fact]
    public void Missing_Language_Asset_Factory_Leaves_The_Resource_Unowned()
    {
        HeadlessTestApp.Run(() =>
        {
            var package = Package("Tests.Unbound", () => throw new InvalidOperationException());
            var dictionary = new ResourceDictionary { [typeof(Button)] = new ControlTheme(typeof(Button)) };
            package.ControlThemesProvider.ControlThemes.Add(dictionary);
            var unbound = new ControlPackageRegistration(package.Id, package.Controls, package.ThemeAssets,
                package.SemanticControls, package.ControlThemesProvider, []);
            var error = Should.Throw<ThemeSchemaException>(() => TestDesignLanguages.AttachWithAntDesign(
                Application.Current!, builder => builder.Theme.AddControlPackage(unbound)));
            error.Message.ShouldContain("Tests.Unbound");
            dictionary.Owner.ShouldBeNull();
        });
    }

    private static ControlPackageRegistration Package(string assetId, Func<IResourceProvider> factory,
        Type? owner = null, Type? target = null)
    {
        owner ??= TestDesignLanguages.AntDesign.Language.GetType();
        target ??= typeof(Button);
        var asset = ControlThemeAssetContractTests.Asset([new(target, target, owner)], id: assetId,
            globals: AtomUI.Generated.AtomUICore.GeneratedThemeSchema.GetGlobalTokens());
        var provider = new TestThemesProvider(assetId);
        return new ControlPackageRegistration(provider.Id, [], [asset], [], provider,
            [new ControlThemeResourceRegistration(assetId, ControlResourcePhase.Control, 0, factory)]);
    }

    private sealed class LookupCounter : ResourceProvider
    {
        private readonly Dictionary<object, int> _lookups = [];

        public override bool HasResources => true;

        internal int Count(object key) => _lookups.GetValueOrDefault(key);

        public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
        {
            _lookups[key] = _lookups.GetValueOrDefault(key) + 1;
            value = null;
            return false;
        }
    }

    private sealed class TestThemesProvider : ControlThemesProvider
    {
        public TestThemesProvider(string id)
        {
            Id = id;
        }
    }

    private static LanguageThemeIndex Index(DeferredControlThemeResourceProvider[] providers, DesignLanguageDescriptor[] languages)
    {
        var assets = providers.Select(provider => ControlThemeAssetContractTests.Asset(provider.Exports, id: provider.AssetId)).ToArray();
        return new LanguageThemeIndex(StartupPackageIndex.Create([], manualAssets: assets), providers, languages);
    }

    private static string ButtonKey => StartupPackageIndex.ResourceKey(typeof(Button))!;

    private static DesignLanguageDescriptor Describe(DesignLanguage language) => new(language, []);

    private static DeferredControlThemeResourceProvider Theme<TLanguage>(string assetId) =>
        new(assetId, static () => throw new InvalidOperationException("Theme selection must not call the asset factory."),
            exports: [new ControlThemeExportDescriptor(typeof(Button), typeof(Button), typeof(TLanguage))]);

    private sealed class BrandToken : ProbeLanguageToken;

    private abstract class TestLanguage<TToken> : DesignLanguage<TToken> where TToken : LanguageDesignToken, new()
    {
        public override DesignLanguageAxes Axes => new ProbeLanguage().Axes;
        public override void DefineSeeds(in DesignVariant variant, DesignToken seed, TToken languageSeed) { }
        public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, TToken language) { }
        public override void DeriveGlobal(in TokenEvaluationContext<TToken> context, DesignToken token) { }
    }

    private sealed class BrandLanguage : TestLanguage<BrandToken>
    {
        public override string Id => "Brand";
    }

    private sealed class AlternateLanguage : TestLanguage<ProbeLanguageToken>
    {
        public override string Id => "Alternate";
    }
}
