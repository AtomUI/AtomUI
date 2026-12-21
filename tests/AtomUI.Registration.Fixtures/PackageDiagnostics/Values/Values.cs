using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Fixture.Controls;

namespace Fixture.Values;

[ControlTokenRule]
internal sealed class ProbeRule : IControlTokenRule<AntDesignToken, ProbeToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<ProbeToken> target)
    {
        target.Own.ProbeThickness = target.Global.LineWidth;
    }
}
