using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json.Nodes;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static int RunTransferMoveMeasurement(PerfOptions options)
    {
        if (options.Count != 1)
        {
            Console.Error.WriteLine("The Transfer interaction measures one click per process. Use --count 1.");
            return 1;
        }

        // Warm the same templates and click path on a separate control in both processes.
        MeasureTransferMove();
        var sample = MeasureTransferMove();
        var report = new JsonObject
        {
            ["version"] = 1,
            ["suite"] = "transfer",
            ["runtime"] = Environment.Version.ToString(),
            ["scenarios"] = new JsonArray(sample)
        };
        if (options.JsonOutputPath is { } path)
        {
            var fullPath = Path.GetFullPath(path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, report.ToJsonString());
        }
        Console.WriteLine($"Transfer.Move8Of128: enumerations={sample["sourceEnumerations"]}, " +
                          $"notifications={sample["notifications"]}, allocatedBytes={sample["allocatedBytes"]}");
        return 0;
    }

    private static JsonObject MeasureTransferMove()
    {
        var rows = Enumerable.Range(0, 128).Select(i =>
        {
            var key = i.ToString(CultureInfo.InvariantCulture);
            return new ListItemData { ItemKey = key, Content = key };
        }).ToArray();
        var source = new CountingTransferSource(rows);
        var targets = new ObservableCollection<EntityKey>();
        var list = new ListTransfer { ItemsSource = source, TargetKeys = targets };
        var window = new Avalonia.Controls.Window { Width = 720, Height = 450, Content = list };
        window.Show();
        try
        {
            SettleTransferWindow(window);
            var moved = rows.Take(8).Select(row => row.ItemKey!.Value).ToList();
            list.SelectedKeys = moved.ToList();
            SettleTransferWindow(window);

            var views = GetTransferListViews(list);
            var left = views.Single(view => view.ViewType == TransferViewType.Source);
            var right = views.Single(view => view.ViewType == TransferViewType.Target);
            var initial = TransferKeyValues(left.SelectedItems.Cast<IItemKey>().Select(item => item.ItemKey!.Value));
            var button = list.GetVisualDescendants().OfType<Button>().Single(b => b.Tag is TransferDirection.ToTarget);
            if (!button.IsEffectivelyEnabled || targets.Count != 0)
            {
                throw new InvalidOperationException("The Transfer source selection must enable a move into an empty target.");
            }
            var notifications = 0;
            int? eventSourceCount = null, eventTargetCount = null, eventPublicCount = null;
            var eventTargetsFinal = false;
            list.SelectionChanged += (_, e) =>
            {
                notifications++;
                eventSourceCount = e.SourceSelectedKeys?.Count;
                eventTargetCount = e.TargetSelectedKeys?.Count;
                eventPublicCount = list.SelectedKeys?.Count ?? 0;
                eventTargetsFinal = ReferenceEquals(targets, list.TargetKeys) && targets.Count == moved.Count;
                for (var i = 0; eventTargetsFinal && i < moved.Count; i++)
                {
                    eventTargetsFinal = targets[i] == moved[i];
                }
            };

            source.Enumerations = 0;
            var start = Stopwatch.GetTimestamp();
            var before = GC.GetAllocatedBytesForCurrentThread();
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            var elapsed = Stopwatch.GetElapsedTime(start);
            var enumerations = source.Enumerations;

            return new JsonObject
            {
                ["name"] = "Transfer.Move8Of128",
                ["count"] = 1,
                ["allocatedBytes"] = bytes,
                ["elapsedTicks"] = elapsed.Ticks,
                ["visualNodesPerRoot"] = list.GetSelfAndVisualDescendants().Count(),
                ["sourceEnumerations"] = enumerations,
                ["notifications"] = notifications,
                ["eventSourceSelectedCount"] = eventSourceCount,
                ["eventTargetSelectedCount"] = eventTargetCount,
                ["eventPublicSelectedCount"] = eventPublicCount,
                ["eventTargetsFinal"] = eventTargetsFinal,
                ["initialSelectedKeys"] = initial,
                ["sourceRows"] = TransferKeyValues(GetViewItemKeys(left)),
                ["targetRows"] = TransferKeyValues(GetViewItemKeys(right)),
                ["targetKeys"] = TransferKeyValues(list.TargetKeys ?? []),
                ["selectedKeys"] = TransferKeyValues(list.SelectedKeys ?? []),
                ["sourceSelectedCount"] = left.SelectedItems.Count,
                ["targetSelectedCount"] = right.SelectedItems.Count,
                ["targetCollectionRetained"] = ReferenceEquals(targets, list.TargetKeys)
            };
        }
        finally
        {
            window.Close();
        }
    }

    private static JsonArray TransferKeyValues(IEnumerable<EntityKey> keys)
    {
        var result = new JsonArray();
        foreach (var key in keys)
        {
            result.Add(key.Value);
        }
        return result;
    }

    private static void SettleTransferWindow(Avalonia.Controls.Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
        Dispatcher.UIThread.RunJobs();
    }

    private sealed class CountingTransferSource(IReadOnlyList<IListItemData> rows) : IEnumerable<IListItemData>
    {
        internal int Enumerations { get; set; }

        public IEnumerator<IListItemData> GetEnumerator()
        {
            Enumerations++;
            return rows.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
