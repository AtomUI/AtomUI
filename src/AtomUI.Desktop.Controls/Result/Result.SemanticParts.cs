using AtomUI.Theme;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

// The status image above the title. The template holds two nodes of this part, the status icon and the
// error-code illustration. Custom images use the first slot. ResultIconStyle applies to both.
[SemanticPart(
    "icon",
    SelectorClass = "semantic-icon",
    ContractType = typeof(Control),
    Cardinality = SemanticPartCardinality.Multiple,
    Since = "6.2.0")]
// The title of the result, under the status image. Hidden when Header is null.
// ResultTitleStyle applies to it.
[SemanticPart(
    "title",
    SelectorClass = "semantic-title",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
// The subtitle under the title. Hidden when SubHeader is null. ResultSubTitleStyle applies to it.
[SemanticPart(
    "subTitle",
    SelectorClass = "semantic-sub-title",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
// The area for the extra content between the subtitle and the main content. ResultExtraStyle
// applies to it. Empty or hidden actions reserve no layout space.
[SemanticPart(
    "extra",
    SelectorClass = "semantic-extra",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
// The main content area below the subtitle and the extra area, with a filled background. Hidden when
// Content is null. ResultBodyStyle applies to it.
[SemanticPart(
    "body",
    SelectorClass = "semantic-body",
    ContractType = typeof(ContentPresenter),
    Since = "6.2.0")]
public partial class Result
{
}
