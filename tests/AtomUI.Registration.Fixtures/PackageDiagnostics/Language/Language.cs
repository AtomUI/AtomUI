using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace Fixture.Language;

[LanguageDesignToken]
internal sealed partial class ProbeToken : AntDesignToken
{
}

[DesignLanguage]
internal sealed class ProbeLanguage : DesignLanguage<ProbeToken>
{
    private readonly AntDesignLanguage _base = new();
    public override string Id => "Probe";
    public override DesignLanguageAxes Axes => _base.Axes;

    public override void DefineSeeds(in DesignVariant variant, DesignToken seed, ProbeToken languageSeed) =>
        _base.DefineSeeds(variant, seed, languageSeed);

    public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, ProbeToken language) =>
        _base.DeriveLanguage(variant, seed, language);

    public override void DeriveGlobal(in TokenEvaluationContext<ProbeToken> context, DesignToken token) =>
        _base.DeriveGlobal(new TokenEvaluationContext<AntDesignToken>(context.Variant, context.Language), token);
}
