using AtomUI.Theme;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

// EmptyImageStyle applies to both the SVG and the custom image presenter. At most one is visible.
[SemanticPart(
    "image",
    SelectorClass = "semantic-image",
    ContractType = typeof(Control),
    Cardinality = SemanticPartCardinality.Multiple,
    Since = "6.2.0")]
// EmptyDescriptionStyle applies to text and custom content. A null description or
// IsDescriptionVisible set to false removes the region from layout.
[SemanticPart(
    "description",
    SelectorClass = "semantic-description",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
// The footer under the description. Visible only while Footer is set. EmptyFooterStyle applies to it.
[SemanticPart(
    "footer",
    SelectorClass = "semantic-footer",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
public partial class Empty
{
}
