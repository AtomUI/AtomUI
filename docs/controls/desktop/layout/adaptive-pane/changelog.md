# AdaptivePane Changelog

## 2026-12-18

- API
  - Define the pane contract for continuous allocation, optional compact content, read-only presentation state and focus recovery.
- Behavior
  - Commit visibility and presentation together after arrangement. Preserve recovery thresholds across a row with zero height.
- Theme
  - Keep full and compact presenters separate. Exclude inactive content from input and accessibility.
