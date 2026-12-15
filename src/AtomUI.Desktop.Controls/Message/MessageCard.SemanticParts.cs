using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

// MessageCardWrapperStyle targets the panel that arranges the icon and selectable text.
[SemanticPart(
    "wrapper",
    SelectorClass = "semantic-wrapper",
    ContractType = typeof(DockPanel),
    Since = "6.2.0")]
// MessageCardIconStyle targets the presenter shared by custom and built-in icons.
[SemanticPart(
    "icon",
    SelectorClass = "semantic-icon",
    ContractType = typeof(IconPresenter),
    Since = "6.2.0")]
// The message text, which the user can select and copy. MessageCardTitleStyle applies to the text.
[SemanticPart(
    "title",
    SelectorClass = "semantic-title",
    ContractType = typeof(Avalonia.Controls.SelectableTextBlock),
    Since = "6.2.0")]
public partial class MessageCard
{
}
