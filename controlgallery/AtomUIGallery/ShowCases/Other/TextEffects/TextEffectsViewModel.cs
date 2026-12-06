using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.TextEffects;

/// <summary>
/// Routes to the examples for the shared text effects.
/// </summary>
public sealed class TextEffectsViewModel(IScreen hostScreen) : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Identifies the text effects page.
    /// </summary>
    public static EntityKey ID { get; } = "TextEffects";

    /// <inheritdoc />
    public IScreen HostScreen { get; } = hostScreen;

    /// <inheritdoc />
    public string UrlPathSegment => ID.ToString();
}
