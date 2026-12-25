using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private sealed record Scenario(Type Target, string Path, Func<DemoWindow, Observation, Task> Exercise,
        string Group = "owners", Type? Subject = null);

    private static IEnumerable<Scenario> OwnerPaths()
    {
        yield return new(typeof(D.Window), "show-hide-reopen-close", WindowCycle);
        yield return new(typeof(D.Window), "full-screen-title-bar-remount", FullScreenTitleBarRemount);
        yield return new(typeof(Watermark), "shared-glyph-replace-clear", WatermarkCycle);
        yield return new(typeof(D.Slider), "range-handles-marks-replace", SliderCycle);
        yield return new(typeof(D.NavFlyoutPresenter), "topnav-keyboard-flyout", NavCycle);
        yield return new(typeof(D.ComboBox), "editable-open-detach", DetachOpenEditableComboBox);
        yield return new(typeof(D.WindowMessageManager), "message-close-dispose", Messages);
        yield return new(typeof(D.WindowNotificationManager), "notification-expire-dispose", Notifications);
        foreach (var exit in new[] { "complete", "fail-retry", "cancel", "remove", "detach" })
        {
            yield return new(typeof(D.Upload), exit, (host, row) => Transfer(host, row, exit));
        }
        foreach (var type in Types.Where(t => Standalone(t) &&
                 (typeof(InfoPickerInput).IsAssignableFrom(t) || typeof(D.AbstractSelect).IsAssignableFrom(t) ||
                  (typeof(D.AbstractAutoComplete).IsAssignableFrom(t) && t != typeof(D.CompactSpaceAwareAutoComplete)) || typeof(D.AbstractColorPicker).IsAssignableFrom(t)))
                  .Concat([typeof(D.Popup), typeof(D.ComboBox), typeof(D.Drawer), typeof(D.Tour),
                           typeof(D.Dialog), typeof(D.ImagePreviewer)]))
        {
            foreach (var leaveOpen in new[] { false, true })
            {
                var path = leaveOpen ? "open-detach" : "open-close-reopen-close";
                yield return new(type, path, (host, row) => PopupCycle(host, type, row, leaveOpen));
            }
        }
        yield return new(typeof(D.Dialog), "native-dialog-close", (host, row) =>
            PopupCycle(host, typeof(D.Dialog), row, false, true));
        yield return new(typeof(D.Dialog), "close-detach", (host, row) =>
            PopupCycle(host, typeof(D.Dialog), row, true, closeBeforeDetach: true));
        yield return new(typeof(D.Dialog), "placement-target-detach", DetachPlacementTarget);
    }

    private static readonly Lazy<Scenario[]> Inventory = new(() => OwnerPaths()
        .Concat(InteractionPaths().Select(s => s with { Group = "interactions" }))
        .Concat(ResourcePaths().Concat(AsyncPaths()).Select(s => s with { Group = "resources" }))
        .Concat(WorkflowPaths().Select(s => s with { Group = "workflows" }))
        .Concat(LayoutPaths().Select(s => s with { Group = "layout" }))
        .Concat(CompositePaths().Select(s => s with { Group = "composite" }))
        .Concat(PartPaths().Select(s => s with { Group = "parts" }))
        .Concat(StatePaths().Select(s => s with { Group = "state" }))
        .Concat(ContentPaths().Select(s => s with { Group = "content" }))
        .Concat(ChangePaths().Select(s => s with { Group = "changes" }))
        .Concat(TeardownPaths().Select(s => s with { Group = "teardown" }))
        .Concat(ColumnPaths().Select(s => s with { Group = "columns" }))
        .Concat(CommandPaths().Select(s => s with { Group = "commands" }))
        .Concat(ReparentPaths().Select(s => s with { Group = "reparent" }))
        .Concat(HostedPaths().Select(s => s with { Group = "hosted" }))
        .Concat(BoundaryPaths(ReleaseOrder.SameTurn, ReleaseOrder.AfterFrame).Select(s => s with { Group = "boundaries" }))
        .Concat(BoundaryPaths(ReleaseOrder.OwnerFirst, ReleaseOrder.Remount).Select(s => s with { Group = "owner-first" }))
        .Concat(InternalPaths().Select(s => s with { Group = "internals" }))
        .Concat(TransientPaths().Select(s => s with { Group = "transient" }))
        .Concat(TreeDragPaths().Select(s => s with { Group = "tree-drag" }))
        .Concat(DragStressPaths().Select(s => s with { Group = "drag-stress" }))
        .Concat(ReactivePaths().Select(s => s with { Group = "reactive" }))
        .Concat(ActivityPaths().Select(s => s with { Group = "activity" }))
        .Concat(PrimitivePaths().Select(s => s with { Group = "primitives" }))
        .Concat(DirectPartPaths().Select(s => s with { Group = "direct-parts" }))
        .Concat(ReusePaths().Select(s => s with { Group = "retained-content" }))
        .Concat(ContainerPaths().Select(s => s with { Group = "containers" }))
        .Concat(PresentedContentPaths().Select(s => s with { Group = "presented" }))
        .ToArray());

    // Removing a live dialog can invalidate the native layout pass. Keep its evidence in a separate run.
    private static bool IsIsolated(Scenario s) => s.Target == typeof(D.Dialog) && s.Path is "open-detach" or "close-detach";

    private static bool MatchesControl(Type type) =>
        type.Name == Program.Filter || type.FullName == Program.Filter ||
        type.IsGenericTypeDefinition && type.Name.Split('`')[0] == Program.Filter;

    internal static async Task RunOwners(D.Window workspace)
    {
        var selected = Inventory.Value.Where(s => Program.Filter == "*" ||
                                               Program.Filter == "regular" && !IsIsolated(s) ||
                                               Program.Filter == "isolated" && IsIsolated(s) ||
                                               Program.Filter == s.Group ||
                                               Parts(s).Any(MatchesControl) || MatchesControl(s.Target) ||
                                               s.Path == Program.Filter)
            .OrderBy(s => s.Target == typeof(D.Dialog) && s.Path == "open-detach")
            .ToArray();
        if (selected.Length == 0)
        {
            throw new InvalidOperationException("No owner paths selected.");
        }
        var host = new DemoWindow();
        host.Show();
        await Program.Frame(host);
        try
        {
            for (var cycle = 0; cycle < Program.Repeats; cycle++)
            {
                foreach (var group in selected.Chunk(6))
                {
                    var batch = new List<Observation>();
                    foreach (var scenario in group)
                    {
                        var row = new Observation(scenario.Target.FullName!, scenario.Path, cycle);
                        batch.Add(row);
                        var name = $"{scenario.Target.Name} · {scenario.Path}";
                        Program.Write("begin", new { name, cycle });
                        host.Scenario.Text = name;
                        Task? work = null;
                        try
                        {
                            work = scenario.Exercise(host, row);
                            await work.WaitAsync(Program.Timeout + TimeSpan.FromSeconds(3));
                            row.Require(scenario.Subject ?? scenario.Target);
                            foreach (var participant in Parts(scenario))
                            {
                                row.Require(participant);
                            }
                        }
                        catch (Exception e) when (work == null || work.IsCompleted)
                        {
                            row.Check(false, e.ToString());
                        }
                        finally
                        {
                            host.Samples.Children.Clear();
                            await Program.Frame(host);
                        }
                    }
                    await Task.Delay(600);
                    await Observation.Finish(host, batch);
                }
            }
        }
        finally
        {
            host.Close();
            await Program.Frame(workspace);
        }
    }

    private static async Task Mount(DemoWindow host, Control sample)
    {
        host.Samples.Children.Add(sample);
        await Program.Frame(host);
        if (!sample.IsLoaded || TopLevel.GetTopLevel(sample) != host)
        {
            throw new InvalidOperationException("Sample missed its native owner.");
        }
    }

    private static async Task ActivateHost(DemoWindow host)
    {
        // On macOS the previous window can still be resigning key status after Show returns.
        // Wait for activation before opening a light-dismiss popup or transferring focus.
        if (!host.IsActive)
        {
            host.Activate();
        }
        await Program.Until(() => host.IsActive, TimeSpan.FromSeconds(3));
        await Program.Frame(host);
    }

    private static async Task WindowCycle(DemoWindow host, Observation row)
    {
        var child = new D.Window { Content = new D.Button { Content = "Close" }, Width = 480, Height = 300 };
        var closed = 0;
        child.Closed += (_, _) => closed++;
        child.Show(host);
        await Program.Frame(child);
        child.Hide();
        row.Check(!child.IsVisible && closed == 0, "hide ended ownership");
        child.Show();
        await Program.Frame(child);
        row.Tree(child);
        // Window decorations can be siblings of the window under its presentation root.
        var source = child.GetPresentationSource();
        var titleBars = source?.RootVisual?.GetSelfAndVisualDescendants().OfType<D.WindowTitleBar>()
            .Where(bar => ReferenceEquals(bar.GetPresentationSource(), source) && bar.IsLoaded &&
                          bar.IsEffectivelyVisible && bar.Bounds.Height > 0)
            .ToArray() ?? [];
        row.Check(titleBars.Length == 1, $"expected one visible title bar, found {titleBars.Length}");
        foreach (var bar in titleBars)
        {
            if (!child.IsVisualAncestorOf(bar))
            {
                row.Track(bar);
            }
        }
        child.Close();
        row.Check(closed == 1 && child.TryGetPlatformHandle() == null, "window did not close");
    }

    private static async Task FullScreenTitleBarRemount(DemoWindow host, Observation row)
    {
        var content = new TextBlock { Text = "Full screen" };
        row.Keep(content);
        var window = new D.Window
        {
            Width = 640,
            Height = 420,
            FullScreenTitleBar = content,
            FullScreenTitleBarMode = D.FullScreenTitleBarMode.Pinned
        };
        try
        {
            // An owned window cannot enter native full screen on macOS.
            window.Show();
            await Program.Frame(window);
            var normalSize = window.ClientSize;
            window.WindowState = WindowState.FullScreen;
            await Program.Until(() => window.WindowState == WindowState.FullScreen &&
                                      window.ClientSize != normalSize && content.IsLoaded);
            if (OperatingSystem.IsMacOS())
            {
                // AppKit reports the new size before its Space transition ends. Closing during that transition
                // can restart Avalonia rendering after Closed, independently of the title bar.
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
            await Program.Frame(window);
            var retired = new Observation(typeof(D.Window).FullName!, "retired-host", 0);
            RemountFullScreenTitleBar(window, content, retired);
            await Program.Frame(window);
            if (!Program.Natural)
            {
                await Observation.Collect(window, [retired]);
                row.Check(retired.Survivors() == 0, "retired title bar host survived on the live window");
            }
            TrackFullScreenTitleBar(window, content, row);
        }
        finally
        {
            row.Track(window);
            window.Close();
        }
        row.Check(content.Parent is null && content.GetVisualParent() is null, "closed window retained title bar content");
        await Program.Frame(host);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RemountFullScreenTitleBar(D.Window window, Control content, Observation row)
    {
        TrackFullScreenTitleBar(window, content, row);
        var template = window.Template;
        window.Template = null;
        window.ApplyTemplate();
        if (content.Parent is not null || content.GetVisualParent() is not null)
        {
            throw new InvalidOperationException("Retired title bar host still owns the application's control.");
        }
        window.Template = template;
        window.ApplyTemplate();
    }

    private static void TrackFullScreenTitleBar(D.Window window, Control content, Observation row)
    {
        row.Check(content.TemplatedParent is null, "window claimed application content as a template part");
        if (content.Parent is not ContentControl { Name: "PART_FullScreenTitleBarHost", Presenter: { } presenter } bar ||
            !ReferenceEquals(content.GetVisualParent(), presenter) || TopLevel.GetTopLevel(content) != window)
        {
            throw new InvalidOperationException("Full-screen content did not reach its current presenter.");
        }
        row.Track(bar);
        row.Track(presenter);
    }

    private static async Task WatermarkCycle(DemoWindow host, Observation row)
    {
        var a = new Border();
        var b = new Border();
        var glyph = new TextGlyph { Text = "AtomUI" };
        await Mount(host, a);
        await Mount(host, b);
        Watermark.SetGlyph(a, glyph);
        Watermark.SetGlyph(b, glyph);
        await Program.Frame(host);
        var layers = host.GetVisualDescendants().OfType<Watermark>().ToArray();
        row.Check(layers.Length == 2, "shared mark count");
        foreach (var layer in layers)
        {
            row.Track(layer);
        }
        Watermark.SetGlyph(b, new TextGlyph { Text = "Replacement" });
        glyph.Text = "Updated";
        await Program.Frame(host);
        row.Check(Watermark.GetGlyph(a) == glyph, "previous owner not restored");
        Watermark.SetGlyph(a, null);
        Watermark.SetGlyph(b, null);
        await Program.Frame(host);
        row.Check(!host.GetVisualDescendants().OfType<Watermark>().Any(), "old watermark attached");
        row.Track(glyph);
    }

    private static async Task SliderCycle(DemoWindow host, Observation row)
    {
        var slider = new D.Slider
        {
            IsRangeMode = true, Minimum = 0, Maximum = 100, RangeValues = [20, 50],
            IsRangeDragEnabled = true, Marks = [new("Low", 10), new("High", 90)]
        };
        await Mount(host, slider);
        foreach (var values in new double[][] { [20, 50], [10, 30, 80], [30, 60] })
        {
            slider.RangeValues = values;
            await Program.Frame(host);
            var handles = slider.GetVisualDescendants().OfType<D.SliderThumb>().ToArray();
            row.Check(handles.Length == values.Length, "range handle count " + handles.Length);
            foreach (var handle in handles)
            {
                row.Track(handle);
            }
        }
        slider.IsRangeMode = false;
        slider.Marks = null;
        await Program.Frame(host);
        row.Check(slider.GetVisualDescendants().OfType<D.SliderThumb>().Count() == 1, "single thumb");
        row.Tree(slider);
    }

    private static Task NavCycle(DemoWindow host, Observation row) => OpenNavigation(host, row, false);

    private static async Task OpenNavigation(DemoWindow host, Observation row, bool grouped)
    {
        var node = new D.NavNode { Header = "Options", ItemKey = "options" };
        node.Entries.Add(new D.NavNode { Header = "Settings", ItemKey = "settings" });
        if (grouped)
        {
            node.Entries.Add(new D.NavDivider());
            node.Entries.Add(new D.NavGroup
            {
                Header = "Workspace", Entries = { new D.NavNode { Header = "Projects", ItemKey = "projects" } }
            });
        }
        var nav = new D.TopNav { Items = { node } };
        D.NavFlyoutPresenter? opened = null;
        using var listener = Control.LoadedEvent.AddClassHandler<D.NavFlyoutPresenter>((presenter, _) =>
        {
            opened = presenter;
            row.Tree(presenter);
        });
        await Mount(host, nav);
        nav.Focus();
        foreach (var key in new[] { Key.Right, Key.Down })
        {
            nav.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key });
        }
        await Task.Delay(200);
        await Program.Frame(host);
        row.Check(opened != null, "missing navigation flyout");
        if (grouped && opened != null)
        {
            row.Tree(opened);
            var children = opened.GetVisualDescendants().Select(c => c.GetType().Name).ToHashSet();
            row.Check(children.Contains("NavFlyoutItemGroup") && children.Contains("NavFlyoutSeparator"),
                "group or divider not rendered");
        }
        row.Track(node);
        row.Tree(nav);
        nav.Items.Clear();
        if (grouped && opened != null)
        {
            await Program.Until(() => !opened.IsLoaded || !opened.IsEffectivelyVisible, TimeSpan.FromSeconds(3));
        }
    }

    private static async Task DetachOpenEditableComboBox(DemoWindow host, Observation row)
    {
        await ActivateHost(host);
        var combo = new D.ComboBox
        {
            IsEditable = true,
            IsFilterEnabled = true,
            IsMotionEnabled = false,
            IsPopupPinnedOpen = true,
            ItemsSource = new[] { "First", "Second" }
        };
        var page = new Border { Child = combo };
        // ContentPresenter removes the visual child before disconnecting its logical tree.
        var presenter = new Avalonia.Controls.Presenters.ContentPresenter { Content = page };
        await Mount(host, presenter);
        await Program.Until(() => PopupTrees(combo).Any(root => root.IsLoaded && root.IsVisible),
            TimeSpan.FromSeconds(3));
        row.Check(combo.GetVisualDescendants().OfType<TextBox>().Any(input => input.IsEffectivelyVisible),
            "missing editable input");
        host.FocusManager.Focus(null);
        row.Check(host.FocusManager.GetFocusedElement() is null, "expected an unfocused editor");
        row.Track(page);
        row.Tree(combo);
        foreach (var root in PopupTrees(combo))
        {
            row.Tree(root);
        }

        var focused = false;
        combo.GotFocus += (_, _) => focused = true;
        presenter.Content = null;
        await Program.Frame(host);
        row.Check(!focused, "popup close focused the departing editor");
        row.Check(!combo.IsLoaded && !combo.IsDropDownOpen && !PopupTrees(combo).Any(),
            "editor or popup still mounted after detach");
    }

    private static IEnumerable<Control> PopupTrees(Control control)
    {
        foreach (var popup in control.GetSelfAndVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>())
        {
            if (popup.Child is { IsLoaded: true } child)
            {
                yield return child;
            }
        }
        if (control is ISemanticPartCrossRootProvider provider)
        {
            foreach (var root in provider.GetCrossRoots().OfType<Control>())
            {
                yield return root;
            }
        }
    }

    private static void Switch(Control item, bool open)
    {
        switch (item)
        {
            case D.Popup p: p.IsOpen = open; break;
            case D.AbstractSelect s: s.IsDropDownOpen = open; break;
            case D.AbstractAutoComplete a: a.IsDropDownOpen = open; break;
            case D.AbstractColorPicker c:
                c.IsPopupPinnedOpen = open;
                if (!open)
                {
                    c.ClosePicker();
                }
                break;
            case InfoPickerInput p: p.IsPickerOpen = open; break;
            case D.ComboBox b: b.IsDropDownOpen = open; break;
            case D.Drawer d: d.IsOpen = open; break;
            case D.Tour t: t.IsOpen = open; break;
            case D.Dialog d: d.IsOpen = open; break;
            case D.AbstractImagePreviewer i: i.IsOpen = open; break;
            default: throw new ArgumentException(item.GetType().FullName);
        }
    }

    private static async Task DetachPlacementTarget(DemoWindow host, Observation row)
    {
        var anchor = new D.Button { Content = "Show dialog" };
        await Mount(host, anchor);
        var body = new D.Button { Content = "Continue" };
        var dialog = new D.Dialog
        {
            PlacementTarget = anchor,
            DialogHostType = D.DialogHostType.Overlay,
            Content = body,
            StandardButtons = D.DialogStandardButton.OkCancel
        };
        var closed = 0;
        dialog.Closed += (_, _) => closed++;
        // A programmatic dialog has no logical parent. Its placement target supplies the resources.
        var result = dialog.OpenAsync();
        await Program.Until(() => body.IsLoaded || result.IsCompleted, TimeSpan.FromSeconds(3));
        row.Check(TopLevel.GetTopLevel(body) == host, "programmatic dialog never mounted");
        row.Track(dialog);
        row.Tree(body);
        foreach (var root in PopupTrees(dialog))
        {
            row.Tree(root);
        }
        host.Samples.Children.Remove(anchor);
        row.Check(TopLevel.GetTopLevel(body) == null, "dialog still visible without placement target");
        var outcome = await result.WaitAsync(TimeSpan.FromSeconds(3));
        row.Check(outcome.Reason == D.DialogCloseReason.PlacementTargetDetached, "unexpected close reason");
        row.Check(!dialog.IsOpen && closed == 1, "programmatic dialog did not close exactly once");
        row.Keep(anchor);
    }

    private static async Task PopupCycle(DemoWindow host, Type type, Observation row, bool leaveOpen,
        bool native = false, bool closeBeforeDetach = false)
    {
        var anchor = new D.Button { Content = type.Name };
        await Mount(host, anchor);
        var control = (Control)Activator.CreateInstance(type)!;
        switch (control)
        {
            case D.Popup p:
                p.PlacementTarget = anchor;
                p.Child = new D.Button { Content = "Popup child" };
                break;
            case D.Select s:
                s.OptionsSource = [new D.SelectOption { Header = "Blue", ItemKey = "blue" }];
                break;
            case D.TreeSelect t:
                t.ItemsSource = [new D.TreeItemNode { Header = "Tree", ItemKey = "tree" }];
                break;
            case D.Cascader c:
                c.OptionsSource = [new D.BindableCascaderOption { Header = "City", ItemKey = "city" }];
                break;
            case D.AbstractAutoComplete a:
                a.MinQueryLength = 0;
                a.QueryDelay = TimeSpan.Zero;
                a.Value = "At";
                a.OptionsSource = [new D.AutoCompleteOption { Header = "AtomUI", ItemKey = "atom" }];
                break;
            case D.ComboBox b: b.ItemsSource = new[] { "Item 1", "Item 2" }; break;
            case D.Drawer d: d.Content = new D.Button { Content = "Accept" }; break;
            case D.Tour t: t.Steps.Add(new D.TourStep { Target = anchor, Title = "Step" }); break;
            case D.Dialog d:
                d.StandardButtons = D.DialogStandardButton.OkCancel;
                d.DialogHostType = native ? D.DialogHostType.Window : D.DialogHostType.Overlay;
                d.PlacementTarget = anchor;
                d.Content = new D.Button { Content = "Continue" };
                break;
            case D.AbstractImagePreviewer i:
                i.ItemsSource = [new ImagePreviewItem(new BytesImageSource(SampleImage()))];
                break;
        }
        await Mount(host, control);
        Control? sharedMask = null;
        var closed = 0;
        var opened = 0;
        if (control is D.Dialog dialog)
        {
            dialog.Opened += (_, _) => opened++;
            dialog.Closed += (_, _) => closed++;
        }
        if (control is D.Drawer drawer)
        {
            drawer.Closed += (_, _) => closed++;
        }
        for (var i = 0; i < (leaveOpen ? 1 : 2); i++)
        {
            Switch(control, true);
            await Program.Frame(host);
            await Task.Delay(100);
            var roots = PopupTrees(control).Distinct().ToArray();
            row.Check(roots.Length != 0, "no active popup root");
            foreach (var root in roots)
            {
                // The layer manager reuses this mask for the lifetime of the window.
                if (control is D.Tour && root.GetType().FullName == "AtomUI.Desktop.Controls.TourLayer")
                {
                    sharedMask = root;
                    row.Check(root.Parent == control && root.IsVisible, "inactive tour mask");
                    continue;
                }
                row.Tree(root);
            }
            if (!leaveOpen)
            {
                var closing = System.Diagnostics.Stopwatch.StartNew();
                Switch(control, false);
                await Program.Until(() => (control is not (D.Drawer or D.Dialog) || closed == i + 1) &&
                    !PopupTrees(control).Any(r => r.IsLoaded && r.IsVisible), TimeSpan.FromSeconds(3));
                await Program.Frame(host);
                Program.Write("popup-close", new { type = type.Name, milliseconds = closing.ElapsedMilliseconds });
                row.Check(!PopupTrees(control).Any(r => r.IsLoaded && r.IsVisible), "popup still open");
            }
        }
        row.Tree(control);
        if (control is D.Dialog { Content: Control body } && leaveOpen)
        {
            row.Check(body.IsLoaded && TopLevel.GetTopLevel(body) == host, "dialog body never mounted");
            if (closeBeforeDetach)
            {
                await Program.Until(() => opened == 1, TimeSpan.FromSeconds(3));
                Switch(control, false);
            }
        }
        host.Samples.Children.Remove(control);
        if (control is D.Dialog { Content: Control detachedBody } closingDialog && leaveOpen)
        {
            row.Check(TopLevel.GetTopLevel(detachedBody) == null, "dialog body still on overlay after owner removal");
            await Program.Until(() => closed == 1, TimeSpan.FromSeconds(3));
            row.Check(!closingDialog.IsOpen, "detached dialog still open");
        }
        await Program.Frame(host);
        row.Check(!control.IsLoaded, "owner still loaded");
        if (control is D.Dialog)
        {
            row.Check(closed == (leaveOpen ? 1 : 2), "unexpected dialog close event count");
        }
        if (control is D.Tour)
        {
            row.Check(sharedMask is { Parent: null, IsVisible: false }, "tour mask still owned");
        }
    }

    private static async Task Messages(DemoWindow host, Observation row)
    {
        using var manager = new D.WindowMessageManager(host);
        var message = new D.Message("Success");
        manager.Show(message);
        await Program.Frame(host);
        row.Tree(manager);
        row.Track(message);
        row.Check(manager.GetVisualDescendants().OfType<D.MessageCard>().Any(), "message never mounted");
        manager.Close(message);
        manager.DestroyAll();
    }

    private static async Task Notifications(DemoWindow host, Observation row)
    {
        using var manager = new D.WindowNotificationManager(host);
        var item = new D.Notification("Test") { Expiration = TimeSpan.FromMilliseconds(200), IsProgressBarEnabled = true };
        manager.Show(item);
        await Program.Frame(host);
        row.Tree(manager);
        row.Track(item);
        row.Check(manager.GetVisualDescendants().OfType<D.NotificationCard>().Any(), "notification never mounted");
        await Task.Delay(850);
        row.Check(!manager.GetVisualDescendants().OfType<D.NotificationCard>().Any(), "expiry");
    }
}
