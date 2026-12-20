using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using AtomWindow = AtomUI.Desktop.Controls.Window;

namespace AtomUI.ResourceLifecycle.Tests;

internal sealed class Observation(string id, string path, int iteration)
{
    internal string? State { get; set; }
    private readonly List<(string Type, WeakReference Instance)> _targets = [];
    private Dictionary<string, int>? _leases;
    private readonly List<string> _errors = [];
    private readonly List<int> _remaining = [];
    private static object? s_root;

    private readonly List<object> _publishers = [];
    // A released consumer must disappear even when the application still uses its data.
    internal void Keep(object publisher) => _publishers.Add(publisher);

    internal void Track(object target)
    {
        _targets.Add((target.GetType().FullName!, new WeakReference(target)));
    }

    // Count pooled leases separately. A pool may legitimately retain a returned instance.
    internal void RecordLease(Control control)
    {
        var type = control.GetType().FullName!;
        _leases ??= [];
        _leases[type] = _leases.GetValueOrDefault(type) + 1;
    }

    internal void Require(Type type) =>
        Check(_targets.Any(target => target.Type == type.FullName), "missing participant " + type.FullName);

    internal void Tree(Control target)
    {
        Track(target);
        foreach (var child in target.GetVisualDescendants())
        {
            if (child.GetType().Namespace?.StartsWith("AtomUI.", StringComparison.Ordinal) == true)
            {
                Track(child);
            }
        }
    }

    internal void Check(bool success, string failure)
    {
        if (!success)
        {
            _errors.Add(failure);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal int Survivors() => _targets.Count(x => x.Instance.IsAlive);

    internal static async Task Collect(AtomWindow window, IReadOnlyList<Observation> rows)
    {
        // Let pending frames retire before counting. Finalizers may themselves require a responsive UI.
        for (var round = 0; round < 4; round++)
        {
            await Program.Frame(window);
            await Task.Run(() =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }).WaitAsync(Program.Timeout);
            foreach (var row in rows)
            {
                row._remaining.Add(row.Survivors());
            }
        }
    }

    internal static async Task Finish(AtomWindow window, IReadOnlyList<Observation> rows)
    {
        if (!Program.Natural)
        {
            await Collect(window, rows);
        }
        using var process = Process.GetCurrentProcess();
        Program.Write("sample", new
        {
            Program.Variant, managed = GC.GetTotalMemory(false), allocated = GC.GetTotalAllocatedBytes(),
            rss = process.WorkingSet64, threads = process.Threads.Count, gen2 = GC.CollectionCount(2)
        });
        foreach (var row in rows)
        {
            row.Report();
        }
        // Keep publishers and the native owner alive until the diagnostic snapshot has completed.
        if (rows.Any(r => r.Survivors() > 0) &&
            Environment.GetEnvironmentVariable("ATOMUI_LIFECYCLE_HOLD") is { } signal)
        {
            Program.Write("hold", new { signal });
            await Program.Until(() => File.Exists(signal), TimeSpan.FromMinutes(3));
            GC.KeepAlive(rows);
        }
        if (!Program.Natural)
        {
            var retained = rows.Where(r => r._publishers.Count > 0 && r.Survivors() > 0).ToArray();
            if (retained.Length > 0)
            {
                foreach (var row in retained)
                {
                    row._publishers.Clear();
                }
                await Collect(window, retained);
                foreach (var row in retained)
                {
                    row.ReportAfterRelease();
                }
            }
        }
    }

    private void ReportAfterRelease()
    {
        Program.Write("after-release", new { Program.Variant, id, path, iteration, alive = Survivors() });
    }

    private void Report()
    {
        var observed = _targets.GroupBy(t => t.Type).ToDictionary(g => g.Key, g => g.Count());
        var alive = _targets.Where(t => t.Instance.IsAlive).GroupBy(t => t.Type)
                            .ToDictionary(g => g.Key, g => g.Count());
        Check(_targets.Count > 0, "not exercised");
        var passed = _errors.Count == 0 && (Program.Natural || alive.Count == 0);
        Program.Record(passed, new
        {
            id, path, iteration, State, observed, leases = _leases, alive, rounds = _remaining, errors = _errors
        });
        GC.KeepAlive(_publishers);
    }

    internal static async Task Calibrate(AtomWindow workspace)
    {
        var free = new Observation("free", "calibration", 0);
        var kept = new Observation("kept", "calibration", 0);
        await MountCalibration(free, false);
        await MountCalibration(kept, true);
        await Task.Delay(350);
        await Collect(workspace, [free, kept]);
        var held = kept.Survivors();
        var released = free.Survivors();
        s_root = null;
        await Collect(workspace, [kept]);
        Program.Write("calibration", new { free = free._remaining, kept = kept._remaining });
        if (held != 1 || released != 0 || kept.Survivors() != 0)
        {
            throw new InvalidOperationException("Invalid collector calibration.");
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task MountCalibration(Observation row, bool retain)
    {
        // An intentionally retained peer must not share a logical root with the negative control.
        var window = new AtomWindow { Width = 420, Height = 180, Title = "AtomUI · Lifecycle calibration" };
        var sample = new Border { Child = new TextBlock { Text = retain ? "Keep alive" : "Release" } };
        window.Content = sample;
        window.Show();
        await Program.Frame(window);
        if (!sample.IsLoaded)
        {
            throw new InvalidOperationException("Calibration failed to attach.");
        }
        row.Track(sample);
        window.Content = null;
        await Program.Frame(window);
        if (retain)
        {
            s_root = sample;
        }
        window.Close();
    }
}
