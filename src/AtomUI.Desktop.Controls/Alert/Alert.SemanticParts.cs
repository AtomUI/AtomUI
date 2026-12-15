using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

// The status icon before the content. Shown only while IsShowIcon is true.
// The template holds one icon per alert type and shows the one that matches Type.
// AlertIconStyle applies to every icon.
[SemanticPart(
    "icon",
    SelectorClass = "semantic-icon",
    ContractType = typeof(Icon),
    Cardinality = SemanticPartCardinality.Multiple,
    Since = "6.2.0")]
// The column that stacks the title and the description. AlertSectionStyle applies to the column.
[SemanticPart(
    "section",
    SelectorClass = "semantic-section",
    ContractType = typeof(StackPanel),
    Since = "6.2.0")]
// The same title wraps or scrolls, so a style survives changes to IsMessageMarqueeEnabled.
[SemanticPart(
    "title",
    SelectorClass = "semantic-title",
    ContractType = typeof(MarqueeLabel),
    Since = "6.2.0")]
// The secondary text below the title. An empty description takes no space.
[SemanticPart(
    "description",
    SelectorClass = "semantic-description",
    ContractType = typeof(Avalonia.Controls.TextBlock),
    Since = "6.2.0")]
// The action area at the trailing end of the alert, before the close button.
// Visible only when ExtraAction is not null. AlertActionsStyle applies to the area.
[SemanticPart(
    "actions",
    SelectorClass = "semantic-actions",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
// The close button at the trailing end of the alert. Visible only when IsClosable is true.
// AlertCloseStyle applies to the button.
[SemanticPart(
    "close",
    SelectorClass = "semantic-close",
    ContractType = typeof(IconButton),
    Since = "6.2.0")]
public partial class Alert
{
}
