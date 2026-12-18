using AtomUI.Theme;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

// The clipped viewport around the current and outgoing pages.
[SemanticPart(
    "viewport",
    SelectorClass = "semantic-viewport",
    ContractType = typeof(Border),
    Since = "6.4.0")]
// The button that navigates toward the first page.
[SemanticPart(
    "previousButton",
    SelectorClass = "semantic-previous-button",
    ContractType = typeof(CarouselNavButton),
    Since = "6.4.0")]
// The button that navigates toward the last page.
[SemanticPart(
    "nextButton",
    SelectorClass = "semantic-next-button",
    ContractType = typeof(CarouselNavButton),
    Since = "6.4.0")]
// The entire pagination strip, including its rotation on vertical edges.
[SemanticPart(
    "pagination",
    SelectorClass = "semantic-pagination",
    ContractType = typeof(LayoutTransformControl),
    Since = "6.4.0")]
public partial class Carousel
{
}
