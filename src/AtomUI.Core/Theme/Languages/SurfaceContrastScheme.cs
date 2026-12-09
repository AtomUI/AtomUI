using AtomUI.Theme.Schema;
using AtomUI.Media;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.DesignTokens;

namespace AtomUI.Theme.Languages;

/// <summary>
/// Supplies the contrast rules a design language uses for colors that a control instance brings at run time, per
/// <see cref="SurfaceUsage" />.
/// </summary>
/// <remarks>
/// A language without a scheme, or a scheme that does not answer a usage, inherits the scheme of its base language and
/// then the framework rule of <see cref="SurfaceSolvers.For" />.
/// </remarks>
public abstract class SurfaceContrastScheme
{
    /// <summary>
    /// Returns <see langword="false" /> to inherit, or <see langword="true" /> with the rule of the language.
    /// </summary>
    public abstract bool TryGetSolver(SurfaceUsage usage, in DesignVariant variant, out SurfaceSolver? solver);
}

internal static class SurfaceContrastSelection
{
    /// <summary>
    /// The rule of <paramref name="usage" /> for the language of <paramref name="snapshot" />, its base languages, or
    /// the framework, in the variant of the control view <paramref name="controlSlot" /> (the variant the compiler
    /// evaluated that control in), or of the scope without one.
    /// </summary>
    internal static SurfaceSolver Resolve(ThemeSnapshot? snapshot, int? controlSlot, SurfaceUsage usage) =>
        snapshot is null
            ? SurfaceSolvers.For(usage)
            : Resolve(snapshot.Language, snapshot.Registry.Languages,
                controlSlot is { } slot ? snapshot.Controls[slot].Variant : snapshot.Variant, usage);

    /// <summary>
    /// The rule of <paramref name="usage" /> for <paramref name="language" />, the languages of its base token types
    /// among <paramref name="languages" />, or the framework.
    /// </summary>
    internal static SurfaceSolver Resolve(DesignLanguageDescriptor language,
        IReadOnlyList<DesignLanguageDescriptor> languages, in DesignVariant variant, SurfaceUsage usage)
    {
        if (language.Language.SurfaceContrastScheme?.TryGetSolver(usage, in variant, out var solver) == true &&
            solver is not null)
        {
            return solver;
        }
        for (var type = language.LanguageTokenType.BaseType;
             type is not null && type != typeof(LanguageDesignToken); type = type.BaseType)
        {
            foreach (var candidate in languages)
            {
                if (candidate.LanguageTokenType == type &&
                    candidate.Language.SurfaceContrastScheme?.TryGetSolver(usage, in variant, out solver) == true &&
                    solver is not null)
                {
                    return solver;
                }
            }
        }
        return SurfaceSolvers.For(usage);
    }
}
