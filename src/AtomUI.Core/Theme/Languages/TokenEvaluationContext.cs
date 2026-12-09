using AtomUI.Theme.Schema;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;

namespace AtomUI.Theme.Languages;

/// <summary>
/// The variant and language tokens used during global or control token evaluation.
/// </summary>
public readonly ref struct TokenEvaluationContext<TLanguageToken>
    where TLanguageToken : LanguageDesignToken
{
    /// <summary>
    /// Creates a context for evaluating the tokens of <paramref name="variant" /> with the language package
    /// <paramref name="language" />.
    /// </summary>
    /// <param name="variant">
    /// The design variant being evaluated, with its style, density and idiom.
    /// </param>
    /// <param name="language">
    /// The language token package the evaluation reads.
    /// </param>
    public TokenEvaluationContext(DesignVariant variant, TLanguageToken language)
    {
        Variant  = variant;
        Language = language;
    }

    internal TokenEvaluationContext(DesignVariant variant, TLanguageToken language,
        DesignLanguageDescriptor? descriptor, IReadOnlyList<DesignLanguageDescriptor>? languages)
        : this(variant, language)
    {
        _descriptor = descriptor;
        _languages  = languages;
    }

    private readonly DesignLanguageDescriptor? _descriptor;
    private readonly IReadOnlyList<DesignLanguageDescriptor>? _languages;

    /// <summary>
    /// The contrast rule the language being evaluated gives <paramref name="usage" />
    /// (<see cref="DesignLanguage.SurfaceContrastScheme" />, then its base languages, then the framework rule), so that a
    /// control rule pairs a foreground and a fill the way the same language pairs them for a color an instance brings
    /// at run time.
    /// </summary>
    public SurfaceSolver SurfaceSolver(SurfaceUsage usage) =>
        _descriptor is not null && _languages is not null
            ? SurfaceContrastSelection.Resolve(_descriptor, _languages, Variant, usage)
            : SurfaceSolvers.For(usage);

    /// <summary>
    /// The design variant being evaluated, with its style, density and idiom.
    /// </summary>
    public DesignVariant Variant { get; }

    /// <summary>
    /// The language token package the evaluation reads its language-specific values from.
    /// </summary>
    public TLanguageToken Language { get; }
}
