using AtomUI.Controls.Primitives;
using AtomUI.Theme;
using Avalonia.Controls;

namespace AtomUI.Controls;

/// <summary>
/// The avatar that the default theme is written for and that <c>AvatarGroup</c> arranges among its children.
/// The behavior is defined by <see cref="AbstractAvatar" />.
/// </summary>
// AvatarFrameStyle decorates the background and outline behind every content type.
[SemanticPart("frame", SelectorClass = "semantic-frame", ContractType = typeof(PixelAlignedBorder),
    Cardinality = SemanticPartCardinality.Single, Since = "6.3.5")]
// AvatarIconStyle targets the placeholder presenter, visible when neither text nor an image is shown.
[SemanticPart("icon", SelectorClass = "semantic-icon", ContractType = typeof(IconPresenter),
    Cardinality = SemanticPartCardinality.Single, Since = "6.3.5")]
// AvatarImageStyle targets the image inside the clipping frame, including a loaded fallback.
[SemanticPart("image", SelectorClass = "semantic-image", ContractType = typeof(Image),
    Cardinality = SemanticPartCardinality.Single, Since = "6.3.5")]
// AvatarTextStyle styles the initials before the viewbox fits them to the available width.
[SemanticPart("text", SelectorClass = "semantic-text", ContractType = typeof(TextBlock),
    Cardinality = SemanticPartCardinality.Single, Since = "6.3.5")]
public partial class Avatar : AbstractAvatar
{
}
