using Shouldly;
using Xunit;
using static AtomUI.Generator.Tests.Registration.TypeMapRegistrationGeneratorTests;

namespace AtomUI.Generator.Tests.Registration;

/// <summary>
/// Verifies the generator's distinction between typed language overrides and ordinary theme exports.
/// </summary>
public sealed class LanguageThemeExportTests
{
    private const string LanguageSource = """
        using AtomUI.Theme;
        using AtomUI.Theme.DesignTokens;
        using AtomUI.Theme.Languages;
        using Avalonia.Controls;

        LANGUAGE_PACKAGE

        namespace Demo;

        public sealed class SplitButton : Control { }
        public sealed class Other : Control { }
        public sealed class SplitButtonTheme : Avalonia.Styling.ControlTheme { }

        [LanguageDesignToken]
        public partial class BrandToken : LanguageDesignToken { }

        [DesignLanguage]
        public sealed class BrandLanguage : DesignLanguage<BrandToken>
        {
            public override string Id => "Brand";
            public override DesignLanguageAxes Axes => throw new System.NotSupportedException();
            public override void DefineSeeds(in DesignVariant variant, DesignToken seed, BrandToken languageSeed) { }
            public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, BrandToken language) { }
            public override void DeriveGlobal(in TokenEvaluationContext<BrandToken> context, DesignToken token) { }
        }
        """;

    /// <summary>
    /// An implicit root export is valid only in a package providing the ordinary control theme.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Implicit_Root_Export_Is_Rejected_In_A_Language_Package(bool languagePackage)
    {
        var asset = new TextFile("SplitButton/Themes/SplitButtonTheme.axaml", """
            <ControlTheme xmlns="https://github.com/avaloniaui" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                          xmlns:local="using:Demo" x:Class="Demo.SplitButtonTheme" TargetType="local:SplitButton" />
            """);
        var result = Run(SourceFor(languagePackage), asset);
        if (languagePackage)
        {
            var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
            diagnostic.Id.ShouldBe("ATOMUIREG001");
            diagnostic.GetMessage().ShouldContain("ResourceDictionary with an explicit x:Type key");
        }
        else
        {
            result.Diagnostics.ShouldBeEmpty();
            Source(result, "GeneratedTypeMapRegistration.g.cs").ShouldContain(
                "new(typeof(global::Demo.SplitButton), typeof(global::Demo.SplitButton))");
        }
    }

    /// <summary>
    /// A legacy override key is rejected whether or not its package has declared the language.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Legacy_Override_Key_Is_Rejected_At_Its_Declaration(bool languagePackage)
    {
        var asset = Asset("SplitButton",
            """<ControlTheme x:Key="AtomUI.Theme.Brand.Demo.SplitButton" TargetType="local:SplitButton" />""");
        var diagnostic = Run(SourceFor(languagePackage), asset).Diagnostics.ShouldHaveSingleItem();
        diagnostic.Id.ShouldBe("ATOMUIREG016");
        diagnostic.Location.GetLineSpan().Path.ShouldBe(asset.Path);
    }

    /// <summary>
    /// A correct override carries its owner and a named resource remains an ordinary export.
    /// </summary>
    [Fact]
    public void Typed_Override_And_Ordinary_Named_Theme_Have_Distinct_Exports()
    {
        var asset = Asset("SplitButton", """
            <ControlTheme x:Key="{x:Type local:SplitButton}" TargetType="local:SplitButton" />
            <ControlTheme x:Key="AtomUI.Theme.2x.Demo.SplitButton" TargetType="local:SplitButton" />
            <ControlTheme x:Key="AtomUI.Theme.Brand.SplitButton.Appearance" TargetType="local:SplitButton" />
            """);
        var result = Run(SourceFor(true), asset);
        result.Diagnostics.ShouldBeEmpty();
        var source = Source(result, "GeneratedTypeMapRegistration.g.cs");
        source.ShouldContain("new(typeof(global::Demo.SplitButton), typeof(global::Demo.SplitButton), typeof(global::Demo.BrandLanguage))");
        source.ShouldContain("""new(typeof(global::Demo.SplitButton), "AtomUI.Theme.Brand.SplitButton.Appearance")""");
    }

    private static string SourceFor(bool languagePackage) => LanguageSource.Replace("LANGUAGE_PACKAGE",
        languagePackage ? "[assembly: DesignLanguageThemePackage(typeof(Demo.BrandLanguage))]" : "");
}
