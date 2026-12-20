using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> ReusePaths()
    {
        foreach (var remount in new[] { false, true })
        {
            var path = remount ? "remount-distinct-content" : "keep-distinct-content";
            yield return new(typeof(D.RibbonBadge), path, (host, row) => DistinctLeaves(host, row, true, remount));
            yield return new(typeof(D.RibbonBadge), "avalonia-" + path,
                (host, row) => DistinctLeaves(host, row, false, remount), Subject: typeof(Border));
        }
    }

    private static async Task DistinctLeaves(DemoWindow host, Observation row, bool ribbon, bool remount)
    {
        var leaves = new WrapPanel();
        var owners = new WrapPanel();
        for (var i = 0; i < 20; i++)
        {
            var leaf = new Border { Background = Brushes.Blue, Width = 80, Height = 32 };
            Control owner = ribbon ? new D.RibbonBadge { Text = "New", DecoratedTarget = leaf }
                                   : new Border { Child = leaf };
            owners.Children.Add(owner);
            row.Track(owner);
        }
        await Mount(host, owners);
        await Program.Frame(host);
        foreach (var owner in owners.Children)
        {
            Control child;
            if (owner is D.RibbonBadge badge)
            {
                child = badge.DecoratedTarget!;
                badge.DecoratedTarget = null;
            }
            else
            {
                child = ((Border)owner).Child!;
                ((Border)owner).Child = null;
            }
            row.Check(child.Bounds.Width > 0 && child.GetVisualParent() == null, "missing leaf layout or removal");
            row.Keep(child);
            if (remount)
            {
                leaves.Children.Add(child);
            }
        }
        host.Samples.Children.Remove(owners);
        await Program.Frame(host);
        if (remount)
        {
            await Mount(host, leaves);
            row.Check(leaves.Children.Count(c => c.IsLoaded) == 20, "remount incomplete");
        }
    }

    private enum ReleaseOrder { SameTurn, AfterFrame, OwnerFirst, Remount }

    private static IEnumerable<Scenario> BoundaryPaths(params ReleaseOrder[] orders)
    {
        foreach (var order in orders)
        {
            var path = order switch
            {
                ReleaseOrder.OwnerFirst => "remove-owner-clear-content",
                ReleaseOrder.Remount => "remount-content-replace",
                ReleaseOrder.AfterFrame => "keep-content-after-frame",
                _ => "keep-content-same-turn"
            };
            yield return Boundary(path, () => new D.RibbonBadge { Text = "New" },
                (control, child) => control.DecoratedTarget = child, order);
            yield return Boundary(path, () => new D.CountBadge { Count = 5 },
                (control, child) => control.DecoratedTarget = child, order);
            yield return Boundary(path, () => new D.DotBadge { IsBadgeVisible = true },
                (control, child) => control.DecoratedTarget = child, order);
            yield return Boundary(path, () => new D.GroupBox { HeaderTitle = "Panel" },
                (control, child) => control.Content = child, order);
            yield return Boundary(path, () => new D.CardGridItem(),
                (control, child) => control.Content = child, order);
            yield return Boundary(path, () => new D.CarouselPage(),
                (control, child) => control.Content = child, order);
            yield return Boundary(path, () => new D.Button(),
                (control, child) => control.Content = child, order);
            yield return Boundary(path, () => new D.ScrollViewer(),
                (control, child) => control.Content = child, order);
            yield return Boundary(path, () => new AdaptivePane(),
                (control, child) => control.Content = child, order);
            yield return Boundary("avalonia-" + path, () => new Border(),
                (control, child) => control.Child = child, order, typeof(D.RibbonBadge));
        }
    }

    // Keep only the detached, reusable leaf alive. A delayed frame lets the original parent
    // synchronize its child visuals before its own removal. Both orders have the same logical tree.
    private static Scenario Boundary<T>(string path, Func<T> create, Action<T, Control?> setChild,
        ReleaseOrder order, Type? comparisonFor = null) where T : Control =>
        new(comparisonFor ?? typeof(T), path, async (host, row) =>
        {
            var child = new Border { Background = Brushes.Blue, Width = 80, Height = 32 };
            var generations = order is ReleaseOrder.AfterFrame or ReleaseOrder.SameTurn ? 3 : 1;
            for (var i = 0; i < generations; i++)
            {
                var owner = create();
                setChild(owner, child);
                Control sample = owner is AdaptivePane pane
                    ? new AdaptiveLayout { Children = { pane }, Width = 550 }
                    : owner;
                await Mount(host, sample);
                await Program.Frame(host);
                row.Check(child.IsLoaded && child.GetVisualAncestors().Contains(sample), "leaf never rendered");
                row.Track(owner);
                if (order is ReleaseOrder.OwnerFirst or ReleaseOrder.Remount)
                {
                    host.Samples.Children.Remove(sample);
                    await Program.Frame(host);
                    row.Check(!child.IsLoaded, "child still loaded with detached owner");
                }
                if (order == ReleaseOrder.Remount)
                {
                    await Mount(host, sample);
                    row.Check(child.IsLoaded && child.GetVisualAncestors().Contains(sample) && child.Bounds.Width > 0,
                        "child not restored with owner");
                    var replacement = new Border { Background = Brushes.Red, Width = 80, Height = 32 };
                    setChild(owner, replacement);
                    await Program.Frame(host);
                    row.Check(!child.IsLoaded && replacement.IsLoaded, "content did not change after remount");
                    row.Track(replacement);
                }
                else
                {
                    setChild(owner, null);
                }
                if (order == ReleaseOrder.AfterFrame)
                {
                    await Program.Frame(host);
                    await Program.Frame(host);
                }
                if (order != ReleaseOrder.OwnerFirst)
                {
                    host.Samples.Children.Remove(sample);
                }
                await Program.Frame(host);
                row.Check(!owner.IsLoaded && !child.IsLoaded && child.GetVisualParent() == null, "leaf still attached");
            }
            row.Keep(child);
        }, Subject: typeof(T));
}
