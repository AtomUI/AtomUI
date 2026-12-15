# ListView Regression Matrix

## Functional Matrix

- [ ] ItemsSource wrapping keeps `IListCollectionView.Filter` unset when `Filter` or `FilterValue` is inactive.
- [ ] Active `Filter` + `FilterValue` installs the ListView-owned default filter callback, and clearing the condition removes it.
- [ ] Collection item-count changes update `TotalItemCount` and attached pagination `Total`.
- [ ] `PaginationVisibility` changes only pagination visibility and does not mutate pagination `IsMotionEnabled`.
- [ ] Attached pagination keeps `CurrentPage >= 1`, including non-paged collection views whose `PageIndex` is `-1`.
- [ ] The read-only `Selection` keeps its identity. Assigning a selected source index again leaves the row selected, including in toggle mode.
- [ ] Switching to single selection keeps one active item. Disabling selection clears it even with `AlwaysSelected`.
- [ ] A batch of selection commands publishes one change. Earlier snapshots do not change.
- [ ] A container selection request reaches the model. Disabled rows and group headers cannot become selected.
- [ ] Selected indicator remains in the static item template and toggles `IsVisible`.
- [ ] Empty indicator remains in the static control template and toggles `IsVisible`.

## Multi-Step User Flows

- [ ] ListView Gallery: open default list, select an item, clear selection, select another item; selected indicator visibility follows selection.
- [ ] ListView Gallery: switch non-empty data to empty data; empty indicator becomes visible without dynamic template child creation.
- [ ] ListView Gallery: attach bottom pagination, change item count, switch pagination visibility between `None` and `Bottom`; page state and motion state remain stable.

## Lifecycle Matrix

- [ ] Mount ListView with plain `ItemsSource`, replace with a new source, and verify the previous view stops tracking its source after the last borrower releases it. Reuse the retained view after a source edit and verify it catches up.
- [ ] Toggle filtering on/off/on and verify only the ListView-owned default callback is added and removed.
- [ ] Replace top and bottom pagination controls and verify old controls no longer receive page-change or binding updates.
- [ ] Reapply the template, recycle rows, and verify that selected indicators, enabled state, selection and click routing follow the new occurrence.
- [ ] Change the anchor or disable automatic scrolling before first layout. No old scroll target is used.
- [ ] With text search enabled, type a prefix, pause for one second and search again. Check text binding, display member and content fallback on the current page.

## Mixed selection workload

Keep the first pass of a fresh process. Use the same host, runtime, data, default motion and order on
both sides. Run five warmups and thirty samples per step. Do not insert a pause or drain the dispatcher
between consecutive selections.

1. In a 1,000-row multiple-selection list, clear the selection and select source indexes 0–499 under one
   selection batch. Check the published count after disposal.
2. Replace the source with 20,000 rows. Clear and select the inclusive range 19,990–19,999.
3. In an 830 × 620 DIP AtomUI window, mount a 420 × 300 list of 20 rows with the indicator enabled.
   Measure mounting and first selection of row 1 separately, including layout.
4. On the last mounted list, alternate indexes 2 and 1. Measure through layout and verify the selected row.
5. Replace the source with 20,000 rows. Jump by 500 rows, measuring through layout. Verify realization and
   record prepared, cleared and distinct containers.
6. Show a 300 DIP high TransferListView with 2,000 rows and a page size of 100. Clear and settle before
   each command. Measure the synchronous SelectCurrentPage call and verify the 100 selected source slots.

Report the median and P95 for each step, plus allocations and the exact order. A much faster first step
can put the two hosts in different stages of tiered compilation. If a later step slows down, compare the
JIT tiers of the shared property, layout and event paths in separate diagnostic runs. Test the earlier
change alone against unchanged UI code. Keep default-runtime results separate from compilation controls
and later passes. Report any remaining first-pass cost even if the steady-state comparison improves.
