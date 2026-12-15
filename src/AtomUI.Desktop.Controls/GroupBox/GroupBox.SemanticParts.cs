using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

// GroupBoxHeaderStyle targets the permanent title block. Its arranged bounds define the gap
// in the frame. The block is hidden when there is neither a title nor an icon.
[SemanticPart(
    "header",
    SelectorClass = "semantic-header",
    ContractType = typeof(Border),
    Since = "6.2.0")]
// GroupBoxIconStyle targets the icon presenter, which stays in the template when hidden.
[SemanticPart(
    "icon",
    SelectorClass = "semantic-icon",
    ContractType = typeof(IconPresenter),
    Since = "6.2.0")]
// GroupBoxTitleStyle targets the title, hidden for blank text. The public contract uses the
// Avalonia base type even though the built-in template instantiates an AtomUI text block.
[SemanticPart(
    "title",
    SelectorClass = "semantic-title",
    ContractType = typeof(Avalonia.Controls.TextBlock),
    Since = "6.2.0")]
// GroupBoxContentStyle targets the content presenter, including when Content is empty.
[SemanticPart(
    "content",
    SelectorClass = "semantic-content",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
public partial class GroupBox
{
}
