# AdaptiveLayout Changelog

## 2026-12-18

- API
  - Add `AdaptiveLayout`, `AdaptivePane` and `PaneGrowthRange` to `AtomUI.Controls`. A single main pane shares the row with any number of panes whose growth intervals do not overlap.
  - Expose `AdaptivePaneState`, `ContentState` and the optional `CompactRevealWidth`, `CompactContent` and `CompactContentTemplate` properties.
- Behavior
  - Allocate space from the immediate container. Separate content visibility and focus recovery from the width reserved for a pane.
- Theme
  - Register the shared `AdaptivePane` template with clipped content and a required `PART_ContentPresenter`. A separate compact view uses `PART_CompactContentPresenter`.
- Gallery
  - Show an optional icon action in a narrow navigation or details pane. Keep the document width unchanged when the icon option is toggled.
