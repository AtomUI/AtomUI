using System.Collections.ObjectModel;
using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> TransientPaths()
    {
        yield return new(InternalControl("LeaveHost"), "masonry-retire-interrupt", RetireTile);
        yield return new(InternalControl("FocusOutlineAdorner"), "focus-transfer-detach", MoveFocus);
        yield return new(InternalControl("RippleVisual"), "ripple-clear-mid-flight", Ripple);
        yield return new(typeof(D.Button), "activate-wave-reuse", Wave);
    }

    private enum DragExit { Release, CaptureLoss, Detach }

    private static IEnumerable<Scenario> TreeDragPaths()
    {
        yield return new(InternalControl("DragPreview"), "tree-drag-capture-loss",
            (host, row) => DragTree(host, row, DragExit.CaptureLoss));
        yield return new(InternalControl("DragPreviewAdorner"), "tree-drag-detach",
            (host, row) => DragTree(host, row, DragExit.Detach));
        yield return new(typeof(D.TreeView), "tree-drag-release", (host, row) => DragTree(host, row, DragExit.Release));
        yield return new(typeof(D.TreeView), "tree-drag-window-close", DragOwnerClose);
    }

    private static IEnumerable<Scenario> DragStressPaths()
    {
        yield return new(typeof(D.TreeView), "drag-retire-twenty", async (host, row) =>
        {
            for (var i = 0; i < 20; i++)
            {
                await DragTree(host, row, i % 2 == 1 ? DragExit.Detach : DragExit.CaptureLoss);
                host.Samples.Children.Clear();
                await Program.Frame(host);
            }
        });
    }

    private static Control[] ActiveVisuals(DemoWindow host, string name) =>
        host.GetVisualDescendants().OfType<Control>().Where(c => c.GetType().Name == name).ToArray();

    private static async Task RetireTile(DemoWindow host, Observation row)
    {
        var items = new ObservableCollection<string> { "One", "Two", "Three", "Four" };
        var tiles = new D.Masonry { ItemsSource = items, ColumnCount = 2 };
        await Mount(host, tiles);
        items.RemoveAt(1);
        host.UpdateLayout();
        var leaving = ActiveVisuals(host, "LeaveHost").Single();
        row.Tree(leaving);
        row.Track(tiles);
        row.Keep(items);
        host.Samples.Children.Remove(tiles);
        await Program.Frame(host);
        row.Check(leaving.GetVisualParent() == null, "leave host remained attached");
        await Mount(host, tiles);
        row.Check(tiles.GetLayoutSnapshot()?.Count == 3, "removed tile reappeared");
    }

    private static async Task DragOwnerClose(DemoWindow host, Observation row)
    {
        var child = new DemoWindow();
        try
        {
            child.Show(host);
            await Program.Frame(child);
            await DragTree(child, row, DragExit.CaptureLoss);
            child.Samples.Children.Clear();
            row.Track(child);
        }
        finally
        {
            child.Close();
        }
        row.Check(child.TryGetPlatformHandle() == null, "drag owner still has a platform handle");
    }

    private static async Task DragTree(DemoWindow host, Observation row, DragExit exit)
    {
        var from = new D.TreeViewItem { Header = "Move" };
        var tree = new D.TreeView
        {
            Width = 460, Height = 250, IsDraggable = true,
            Items = { from, new D.TreeViewItem { Header = "Destination" } }
        };
        var started = 0;
        var completed = 0;
        tree.ItemDragStarted += (_, _) => started++;
        tree.ItemDragCompleted += (_, _) => completed++;
        await Mount(host, tree);
        var header = from.GetVisualDescendants().OfType<Control>().Single(c => c.GetType().Name == "TreeViewItemHeader");
        var origin = header.TranslatePoint(new Point(header.Bounds.Width / 2, header.Bounds.Height / 2), host)!.Value;
        var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        try
        {
            from.RaiseEvent(new PointerPressedEventArgs(from, pointer, host, origin, 1,
                new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
                KeyModifiers.None));
            pointer.Capture(tree);
            tree.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, tree, pointer, host,
                origin + new Point(38, 9), 2,
                new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));
            await Program.Frame(host);
            row.Check(started == 1, "drag did not start exactly once");
            var layer = ActiveVisuals(host, "DragPreviewAdorner").Single();
            row.Tree(layer);
            row.Require(InternalControl("DragPreviewAdorner"));
            row.Track(tree);
            if (exit == DragExit.Detach)
            {
                host.Samples.Children.Remove(tree);
            }
            else if (exit == DragExit.Release)
            {
                tree.RaiseEvent(new PointerReleasedEventArgs(tree, pointer, host, origin + new Point(38, 9), 3,
                    new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
                    KeyModifiers.None, MouseButton.Left));
            }
        }
        finally
        {
            pointer.Capture(null);
        }
        await Program.Frame(host);
        row.Check(completed == 1, "drag did not end exactly once");
        row.Check(ActiveVisuals(host, "DragPreviewAdorner").Length == 0 && pointer.Captured == null,
            "drag preview survived " + exit);
        row.Require(InternalControl("DragPreview"));
    }

    private static async Task MoveFocus(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "Next" };
        var next = new D.Button { Content = "Finish" };
        await Mount(host, first);
        await Mount(host, next);
        await ActivateHost(host);
        row.Check(first.Focus(NavigationMethod.Tab), "tab focus refused");
        await Program.Frame(host);
        var ring = ActiveVisuals(host, "FocusOutlineAdorner").Single();
        row.Track(ring);
        row.Track(first);
        row.Check(next.Focus(NavigationMethod.Tab), "focus transfer refused");
        host.Samples.Children.Remove(first);
        await Program.Frame(host);
        row.Check(!first.IsFocused && next.IsFocused, "focus did not move");
        host.Samples.Children.Remove(next);
        await Program.Frame(host);
        row.Check(ActiveVisuals(host, "FocusOutlineAdorner").Length == 0, "orphan focus outline");
    }

    private static D.Button EffectButton() => new()
    {
        Content = "Activate", Width = 126, Height = 36, IsMotionEnabled = true, IsVisualFeedbackEnabled = true
    };

    private static async Task Ripple(DemoWindow host, Observation row)
    {
        var button = EffectButton();
        InteractionEffect.SetEffect(button, InkRippleInteractionEffect.Default);
        await Mount(host, button);
        var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        try
        {
            var origin = button.TranslatePoint(new Point(10, 10), host)!.Value;
            button.RaiseEvent(new PointerPressedEventArgs(button, pointer, host, origin, 1,
                new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
                KeyModifiers.None));
            await Program.Frame(host);
            var adorner = ActiveVisuals(host, "InteractionEffectAdorner").Single();
            row.Tree(adorner);
            row.Track(button);
            row.Require(InternalControl("InteractionEffectAdorner"));
            host.Samples.Children.Remove(button);
        }
        finally
        {
            pointer.Capture(null);
        }
        await Program.Frame(host);
        row.Check(ActiveVisuals(host, "RippleVisual").Length == 0, "ripple survived release");
    }

    private static async Task Wave(DemoWindow host, Observation row)
    {
        var seen = new HashSet<Control>();
        for (var pass = 0; pass < 2; pass++)
        {
            var buttons = Enumerable.Range(0, 12).Select(_ => EffectButton()).ToArray();
            var group = new WrapPanel();
            foreach (var button in buttons)
            {
                group.Children.Add(button);
                row.Track(button);
            }
            await Mount(host, group);
            var clicks = 0;
            foreach (var button in buttons)
            {
                button.Click += (_, _) => clicks++;
                button.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
                button.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyUpEvent, Key = Key.Enter });
            }
            await Program.Frame(host);
            var outlines = ActiveVisuals(host, "WaveOutline");
            row.Check(clicks == buttons.Length, $"activation count {clicks}");
            // PrimeNG and Shadcn explicitly select InteractionEffect.None for the default button.
            var expected = Program.Variant.StartsWith("AntDesign.", StringComparison.Ordinal) ? buttons.Length : 0;
            row.Check(outlines.Length == expected, $"wave count {outlines.Length}, expected {expected}");
            foreach (var outline in outlines)
            {
                row.RecordLease(outline);
            }
            if (pass == 1)
            {
                // A full wave pool retains at most eight outlines. The other leases need new visuals.
                var reused = outlines.Count(seen.Contains);
                row.Check(reused == Math.Min(8, expected), $"wave pool reused {reused}");
                row.State = $"wave count {outlines.Length}, reused {reused}";
            }
            seen.UnionWith(outlines);
            host.Samples.Children.Remove(group);
            await Program.Frame(host);
            row.Check(outlines.All(x => !x.IsLoaded && x.GetVisualParent() == null), "wave still attached");
        }
    }
}
