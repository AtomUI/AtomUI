using System.Diagnostics;
using System.Text.Json;
using AtomUI.Controls;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using AtomWindow = AtomUI.Desktop.Controls.Window;

namespace AtomUI.ResourceLifecycle.Tests;

internal static class Program
{
    internal static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);
    internal static string Variant { get; private set; } = "";
    internal static int Failures { get; private set; }
    internal static int Count { get; private set; }
    internal static bool Natural { get; private set; }
    internal static string Filter { get; private set; } = "";
    internal static int Repeats { get; private set; }
    internal static int IconBatch { get; private set; } = 160;
    private static int s_status = 3;
    private static readonly Observation Splash = new(typeof(SplashWindow).FullName!, "startup-close", 0);
    private static int s_splashOpened;
    private static int s_splashClosed;

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Specify inventory, startup, controls, windows, themes, owners, stress or self-test.");
            return 2;
        }

        var variants = DesignLanguageVariant.All;
        if (args[0] == "inventory")
        {
            Write("inventory", new
            {
                variants = variants.Select(v => v.Key),
                types = Cases.Types.Select(t => new
                {
                    assembly = t.Assembly.GetName().Name, type = t.FullName, visible = t.IsVisible,
                    paths = Cases.Paths(t)
                })
            });
            return 0;
        }

        Filter = args.ElementAtOrDefault(2) ?? "*";
        Repeats = int.Parse(args.ElementAtOrDefault(3) ?? "1");
        if (args.Length > 4)
        {
            if (args[0] != "windows" || !int.TryParse(args[4], out var batch) || batch < 1)
            {
                return 2;
            }
            IconBatch = batch;
        }
        Natural = args[0] == "stress";
        if (Repeats <= 0 || args[0] is not ("controls" or "windows" or "themes" or "stress" or "self-test" or "owners" or "startup"))
        {
            return 2;
        }
        var selected = variants.Where(v => args.ElementAtOrDefault(1) is null or "*" || v.Key == args[1]).ToArray();
        if (selected.Length == 0)
        {
            return 2;
        }

        using var opened = Window.WindowOpenedEvent.AddClassHandler<SplashWindow>((window, _) =>
        {
            s_splashOpened++;
            Splash.Tree(window);
            Splash.Check(window.TryGetPlatformHandle() is { Handle: not 0 }, "missing splash platform handle");
        });
        using var closed = Window.WindowClosedEvent.AddClassHandler<SplashWindow>((_, _) => s_splashClosed++);
        AppBuilder.Configure<LifecycleApplication>()
                  .UseAtomUIPlatformDetect(AtomUIWindowingPlatform.Auto)
                  .WithAtomUIDefaultOptions()
                  .WithFontAlibabaSans()
                  .UseAtomUI(LifecycleApplication.Configure)
                  .AfterSetup(_ => Dispatcher.UIThread.Post(() => Start(args[0], selected)))
                  .StartWithClassicDesktopLifetime([], ShutdownMode.OnExplicitShutdown);
        return s_status;
    }

    private static async void Start(string mode, DesignLanguageVariant[] variants)
    {
        var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime
                       ?? throw new InvalidOperationException("Desktop lifetime required.");
        try
        {
            await Until(() => lifetime.MainWindow is DemoWindow { IsVisible: true, IsLoaded: true });
            var monitor = (DemoWindow)lifetime.MainWindow!;
            await Frame(monitor);
            Write("host", new
            {
                pid = Environment.ProcessId, binary = Environment.ProcessPath, mode, Filter, Repeats, IconBatch,
                runtime = Environment.Version.ToString(), platform = Environment.OSVersion.VersionString,
                avalonia = typeof(Visual).Assembly.GetName().Version!.ToString(),
                build = typeof(Program).Assembly.ManifestModule.ModuleVersionId,
                product = typeof(AtomWindow).Assembly.ManifestModule.ModuleVersionId,
                window = monitor.TryGetPlatformHandle()!.HandleDescriptor
            });
            await Observation.Calibrate(monitor);
            if (mode == "startup")
            {
                Variant = "startup";
                Splash.Check(s_splashOpened == 1 && s_splashClosed == 1, $"startup {s_splashOpened}/{s_splashClosed}");
                await Observation.Finish(monitor, [Splash]);
                variants = [];
            }
            foreach (var variant in variants)
            {
                Variant = variant.Key;
                var theme = await ApplyTheme(monitor, variant);
                Write("variant", new { Variant, theme.ThemeId, theme.Fingerprint });
                if (mode == "owners")
                {
                    await Cases.RunOwners(monitor);
                }
                else if (mode == "windows")
                {
                    await Cases.RunWindows(monitor);
                }
                else if (mode != "self-test")
                {
                    await Cases.Run(monitor, mode == "themes" ? variant : null);
                }
                Write("end-variant", new { Variant, Count, Failures });
            }

            s_status = Count == 0 && mode != "self-test" ? 2 : Failures > 0 ? 1 : 0;
            Write("end", new { Count, Failures, s_status });
        }
        catch (Exception e)
        {
            Write("error", new { error = e.ToString() });
        }
        finally
        {
            lifetime.Shutdown(s_status);
        }
    }

    internal static async Task<ThemeState> ApplyTheme(AtomWindow window, DesignLanguageVariant variant)
    {
        var manager = Application.Current!.GetThemeManager()!;
        var request = variant.Request(manager);
        var result = await manager.ApplyThemeAsync(request);
        if (result.Status is not (ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp) ||
            manager.CurrentTheme is not { } theme || theme.Appearance != variant.Appearance ||
            theme.ThemeId != request.ThemeId)
        {
            throw new InvalidOperationException("Theme did not commit: " + variant.Key);
        }
        await Frame(window);
        return theme;
    }

    internal static async Task Until(Func<bool> predicate, TimeSpan? timeout = null)
    {
        var clock = Stopwatch.StartNew();
        while (!predicate())
        {
            if (clock.Elapsed > (timeout ?? Timeout))
            {
                throw new TimeoutException("UI state did not arrive.");
            }
            await Task.Delay(10);
        }
    }

    internal static async Task Frame(AtomWindow window)
    {
        if (!window.IsVisible || window.TryGetPlatformHandle() is not { Handle: not 0 })
        {
            throw new InvalidOperationException("Native AtomUI window required.");
        }
        window.UpdateLayout();
        var painted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.RequestAnimationFrame(_ => painted.SetResult());
        await painted.Task.WaitAsync(Timeout);
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
    }

    internal static void Record(bool passed, object evidence)
    {
        Count++;
        if (!passed)
        {
            Failures++;
        }
        Write("case", new { Variant, passed, evidence });
    }

    internal static void Write(string kind, object data)
    {
        Console.WriteLine("RL " + JsonSerializer.Serialize(new { kind, data }));
    }
}
