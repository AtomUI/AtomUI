---
name: atomui-resource-lifecycle
description: Review or test AtomUI resource ownership and investigate .NET, Avalonia and native leaks. Use for lifecycle demos, retained controls or Gallery pages, DynamicResource, TokenResourceBinder, non-Visual hosts, container recycling, subscriptions, timers, asynchronous work and disposal.
---

# AtomUI Resource Lifecycle

Read the [resource lifecycle testing standard](../../../docs/engineering/development/resource-lifecycle-testing.md) first. It owns test admission, coverage, calibration and verdicts. For a review, trace ownership and report evidence. For a test plan, specify scenarios and release criteria. Run diagnostics or change product code when the task calls for them. Treat search results as leads until measured.

For each suspect, name the resource, the owner that must stay alive, the object expected to die, the acquisition site, and the event ending ownership. Distinguish hiding, temporary detach, pooled reuse, removal, close and final disposal. Record who owns each returned handle. Check replacement, cancellation, failure and teardown during an active operation as well as normal completion.

## Trace the mechanism before choosing a probe

Use section 4 of the standard as a checklist. Search the changed module, its base types, templates and long-lived consumers. Resolve generated code and the actual Avalonia assemblies when implementation details matter. Follow each acquisition to normal, interrupted and failed exits.

```bash
module=src/AtomUI.Controls  # Replace with the affected module
rg -n 'DynamicResource|TokenResourceBinder|ResourcesChanged|ThemeVariantChanged|ResourceHost' "$module"
rg -n 'AddClassHandler|AddHandler|[+]=|Subscribe[(]|GetObservable|Bind[(]|Register[(]' "$module"
rg -n 'Dispatcher|Timer|RequestAnimationFrame|RunAsync|CancellationToken|AsyncLocal|TaskCompletionSource' "$module"
rg -n 'ConditionalWeakTable|Cache|Lease|Pool|Stream|Bitmap|GCHandle|SafeHandle|Dispose|Release' "$module"
```

- **Notifications after exit.** Keep the actual publisher alive. First prove the callback fires. Replace the consumer and publish again. Trace static delegates, closures, event buses, property and collection observers, binding tokens and retained subscriptions. A class handler using its argument can be application-wide. An instance captured by it needs scrutiny. A weak reference to the observed source does not make its observers weak.
- **Pending work.** Pause a controllable operation, leave, then deliver success, failure or cancellation. Check retained state machines, dispatcher jobs, execution context and late results. Disposing a cancellation source does not request cancellation. Registration can invoke synchronously and disposal can wait for an executing callback. Keep the UI thread free. Distinguish a queued thread-pool timer callback from renewed scheduling. For [feedback](../../../src/AtomUI.Controls/Feedback/FeedbackLifetimeScheduler.cs) inspect both the wakeup and Tick handler. For [text effects](../../../src/AtomUI.Controls/TextEffects/Playback/TextEffectClock.cs) check sessions while the Application key remains alive.
- **One object per use.** Break down template parts, data items, recycled containers, editor sessions, animation subscriptions and queued frames. Check each previous instance after re-template, source reset and eviction. Inspect singletons, DI scopes, weak-table keys, pools and cached values for outside owners. For [theme leases](../../../src/AtomUI.Core/Theme/ThemeContextLease.cs), replace the lease on a live TopLevel and check both the previous resource bridge and current theme updates.
- **Popup or window survives.** Identify the active overlay or native host. Distinguish the opened host from reusable child content, visibility from close and canceled closing from actual teardown. Check deactivation, pointer capture, focus, anchors, nested roots and global input subscriptions. Exercise both teardown orders in [macOS popup handling](../../../src/AtomUI.Native/MacOS/MacOSPopupShadowPassThrough.cs).
- **Wrappers die but resources grow.** Trace per-resource IDs through ownership transfers. Test partial acquisition, failure of one cleanup, borrowed resources and duplicate shutdown. See [upload batches](../../../src/AtomUI.Desktop.Controls/Upload/UploadInputBatchOperation.cs). Compare regular and pinned handles, streams, bitmaps, reference-counted render objects and native callbacks with matched releases. Wait for render handoff before concluding retention.

- **Only the latest sibling survives.** Keep a peer alive. Compare same-turn removal of child and parent with removal across frames, then reattach the entire subtree. Use plain Avalonia controls to distinguish composition retention from a component subscription.
- **Frames stop during animation churn.** Record the first exception per thread before shutdown. Check the loaded Avalonia version's animation clock and composition batch paths. Retest at the original concurrency and timeout.

## DynamicResource Scoped Host Rule

An owner-managed non-Visual AvaloniaObject carrying a dynamic resource binding needs a scoped resource lifetime. A long-lived publisher retaining a released page through the binding is a blocking defect. Verify both resource behavior and collectability.

1. For AXAML `DynamicResource`, reproduce the real markup, target, template or dictionary anchor and theme. Inspect the resolved Avalonia version if diagnosing a host change. The expression can use the target's `IResourceHost`, an anchor host or an anchor provider's owner. Check provider owner changes, host events and any theme override. A missing scoped host can lead to an Application subscription, but that path needs evidence. A static value or an unanchored binding cannot reproduce this case.
2. For code bindings, follow the selected overload into [TokenResourceBinder](../../../src/AtomUI.Core/Data/TokenResourceBinder.cs). `CreateGlobalTokenBinding` identifies a shared token. Lookup can use an explicit owner, a control, an `IResourceHost`, an `IResourceProvider`, or the Application fallback. `CreateGlobalResourceBinding` explicitly observes application resources. Identify the actual source of notifications separately from the resource lookup fallback. A key name alone does not establish a root.
3. Prefer a ControlTheme when it expresses the same behavior. For a required code binding, follow the project's binding rules, keep the returned disposable with the acquiring lifetime and release it on all exits. Avoid attaching a short-lived target to an application publisher in a constructor. Exercise never-shown and reopened instances. Do not replace dynamic resources with constants to remove a subscription.
4. For eligible descriptor types use [GenerateScopedResourceHost](../../../docs/engineering/development/scoped-resource-host.md). The [generator](../../../docs/modules/generator/scoped-resource-host-generator.md) supplies the interfaces, lookup, counting and generation checks. The owner stores and disposes each attachment token with its item or container bindings. Check remove/reset, source replacement, recycling, re-template, owner change and detach. Inspect existing hand-written hosts such as DataGrid columns against their actual contract. Do not duplicate generated state or force a migration during diagnosis.

Verify scoped lookup before Application fallback, changed values after resource and theme updates, and no delivery from the old host. For counted attachments, release one of two tokens, then the last. Switch A → B → A and dispose stale tokens to prove they cannot detach the current generation. Confirm fresh bindings work after reattachment. A shared resource can remain alive while its former consumer is collectible.

Test synchronous reentrancy if acquiring a binding can publish a value before its disposable returns. Remove the target or switch owners from that callback. The late token must be disposed without overwriting or releasing a newer attachment. See [Watermark](../../../src/AtomUI.Controls/Watermark/Watermark.cs) and [shared glyph ownership](../../../src/AtomUI.Controls/Watermark/Glyphs/WatermarkGlyph.cs) for a disposable slot installed before acquisition and restoration of the previous active owner.

See the [historical leak](../../../docs/engineering/case-studies/avalonia-dynamic-resource-memory-leak-case-study.md) for the Application root pattern. Current navigation cases include `NavNode` in SideNav, TopNav and flyouts.

## Exercise and measure the actual lifetime

- Run control demos in a visible native `AtomUI.Desktop.Controls.Window` using the workspace build. Verify the platform handle and real frame before observing teardown. Never substitute a headless or offscreen run for a control scenario. Assert that the intended template, container, popup, animation or callback actually ran. Keep the real data size, virtualization and motion where they trigger the problem.
- Check deterministic release **before** forcing GC. Observe event counts, disposed leases, canceled work, stopped timers, closed popup roots, drained callbacks, file descriptors and native allocations as applicable. Keep a long-lived source active and mutate it after removal. The old consumer must receive no further updates. Check that reattachment does not multiply subscriptions. Never dispose a caller-owned resource just to pass a check.
- For collection tests create, exercise and release in a separate non-inlined helper. Return weak references and scalar observations only. Avoid captures in tasks, assertion logs, test fixtures and dispatcher queues. Keep the publisher alive through the check with `GC.KeepAlive` where needed. Also test the inverse direction when a retained item could keep an old owner alive.
- Finish pending work using observable completion and a bounded deadline. Drain UI jobs and render callbacks, then repeat collection, finalizer wait and collection with UI turns. Keep the dispatcher responsive to finalizers. Record the collection budget and count surviving instances by generation. A timeout or an unexercised path leaves coverage incomplete. Confirm ambiguous lifetimes in an optimized build without a debugger.
- Calibrate with a released control and an intentionally rooted control in isolation. Compare warm, repeated batches against an empty host. Separate natural memory growth from forced-GC checks. Use heap snapshots and a GC root chain to explain managed survivors. Trace native allocations and matching release calls separately. RSS, heap size and process-wide handle counts alone do not prove a leak or successful release.
- For documented caches and pools identify the owner, bound or eviction event, then drive eviction and verify release. Distinguish baseline runtime objects from previous generations. A reproducible outstanding resource can be a defect even when the managed wrapper eventually collects.

For unexplained survivors, rerun with synthetic data and a private dump path outside the repository. Where supported, use `dotnet-dump collect -p "$pid" -o "$dump"` and `dotnet-dump analyze "$dump"`. In SOS, narrow `dumpheap -stat` with `dumpheap -type <type>`. Inspect an old instance with `dumpobj <address>` and `gcroot <address>`. Follow every independent root, using `dumpasync`, `gchandles` or `finalizequeue` as indicated. Identify the instance again in each dump because objects move. A `dotnet-gcdump` collection induces GC. Keep it out of the natural-growth run. Missing symbols, incomplete capture and unavailable platform diagnostics are evidence gaps.

## Native control suite

Use [the independent desktop demos](../../../tests/AtomUI.ResourceLifecycle.Tests/README.md) for component acceptance.
Trace the product source, base implementations, themes and owners before writing a case. Start with
`python3 scripts/verification/lifecycle.py inventory` and replay a path using
`python3 scripts/verification/lifecycle.py owners --select range-drag-detach`. Verify native startup and
collection controls with `self-test`. Use `windows` for replacement and window release, and `stress` for a separate
natural run. Run only the requested scope. A type appearing in a tree is evidence of its presence only.
Require branch-specific assertions for the scenario. Keep Gallery results separate from the control ledger.
For a dynamic collection, keep one owner alive while repeatedly removing and replacing items. Track the
removed items and their generated content separately. Compare a simple item in the same owner type.
If the owner still roots every retired generation, releasing the owner at the end only establishes the
retention boundary. For example, use `owners --select columns` to compare four grid column types.
When investigating animation load, record the number of concurrent animations. Preserve the original
result alongside any smaller batch used for diagnosis.

If a target survives, examine both the retaining publisher and its release. Reproduce with a framework-only peer,
vary the render boundary, and inspect captures in the driver. Record each attempt before changing the test.
When a popup is still animating, observe the close callback and verify the actual visual state with a bounded wait.

## Existing probes and their limits

The [performance tools](../../../tools/performances/README.md) below run headless. They cannot certify native desktop scenarios. Check the user's scope before using them for separate diagnostics.

- [ControlBaseline](../../../tools/performances/AtomUI.ControlBaseline/Program.cs) accepts `--mode atomui --filter Button --count 20 --leak --json <temporary-file>`. Verify the actual type set, row errors and `alive` values. In a separate run, `--leak-selftest` should retain every sample. Its batch window and constructor filter miss owner-specific paths, windows and popups.
- [Gallery audit](../../../tools/performances/AtomUI.GalleryPerformance/GalleryAuditProbe.cs) accepts `--audit --audit-showcases button --leak-check 5 --markdown <temporary-file>`. Omit `--snapshot-dir` because it selects the snapshot branch before leak checks. Compare requested routes to [the measured visits](../../../tools/performances/AtomUI.GalleryPerformance/GalleryGuardProbe.cs), exceptions and survivors. Confirm deferred content was reached before claiming coverage. Also navigate a seeded sequence for cross-page failures.
- In a settled single-window Gallery expect only the current route's page. After leaving for Overview, all tested former pages must be collectible unless an explicit cache owns them and eviction is verified. Track old ShowCaseItem, column, node, popup and binding instances independently. Never clear the router or DataContext as harness cleanup to make the test pass.
- A successful process exit can coexist with skipped keys, errors or survivors. [Comparison guards](../../../tools/performances/verify_guard_coverage.py) check regressions relative to a baseline. For an absolute leak audit account for every expected row and every surviving target, including existing failures. Report missing, unsupported and inconclusive cases separately.

## Evidence and cleanup

Follow [test admission and acceptance](../../../docs/engineering/development/test-value-and-lifecycle.md) and the requested deliverable. Reuse durable lifecycle contracts where available. Keep disposable reproducers separate from authorized long-lived scenario sources. Never commit screenshots, dumps, traces or raw measurements. Use a private temporary directory outside the repository, clean it after extracting the findings, and stop only the processes started for this run.

Record the candidate, environment, workload, exercised paths, release checkpoints, counts, uncertainty and reproduction steps. For a fix, show the same failing assertion before and passing result after, verify resource updates still work, then run [focused verification](../../../docs/engineering/workflows/affected-verification.md) in the cleaned tree. Preserve failure evidence in text when diagnosis is incomplete.
