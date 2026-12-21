using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Generated.FixtureLanguage;
using AtomUI.Generated.FixtureValues;
using AtomUI.Reflection;
using AtomUI.Registration;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Fixture.Controls.DesignTokens;
using Button = AtomUI.Desktop.Controls.Button;

Console.WriteLine($"DEPLOYMENT net{Environment.Version.Major}.0 trimmed={ControlRegistrationRuntime.IsTrimmed} " +
                  $"dynamic={System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported}");
if (GlobalClockReflection.TryGetGlobalClock() is not null)
{
    throw new InvalidOperationException("Unexpected clock before platform setup.");
}
try
{
    GlobalClockReflection.GetGlobalClock();
    throw new InvalidOperationException("Required clock lookup succeeded before platform setup.");
}
catch (InvalidOperationException error) when (error.Message.Contains("not registered", StringComparison.Ordinal))
{
}

AppBuilder.Configure<ConsumerApp>()
          .UseHeadless(new AvaloniaHeadlessPlatformOptions())
          .UseAtomUI(builder => builder.UseDesktopControls().UseAntDesign(language => language.AddDesktopControls()))
          .SetupWithoutStarting();
VerifyClock();
VerifyGeneratedApi();
VerifyTheme();

static void VerifyClock()
{
    var clock = GlobalClockReflection.GetGlobalClock();
    if (!ReferenceEquals(clock, GlobalClockReflection.TryGetGlobalClock()))
    {
        throw new InvalidOperationException("Clock lookups disagree.");
    }
    var observers = GlobalClockReflection.GetObservers(clock);
    var observer = new FrameObserver();
    using (clock.Subscribe(observer))
    {
        if (!observers.Contains(observer))
        {
            throw new InvalidOperationException("Clock subscription missing.");
        }
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
        Dispatcher.UIThread.RunJobs();
        if (observer.Frames == 0 || observer.LastFrame != GlobalClockReflection.GetCurrentTimestamp(clock))
        {
            throw new InvalidOperationException("No matching frame timestamp.");
        }
    }
    var count = observer.Frames;
    AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
    Dispatcher.UIThread.RunJobs();
    if (observers.Contains(observer) || observer.Frames != count)
    {
        throw new InvalidOperationException("Clock subscription survived disposal.");
    }
    Console.WriteLine($"CLOCK_PASS frames={count}");
}

static void VerifyGeneratedApi()
{
    var key = new ResourceKeyProbe();
    if (!Equals(key.Read(ProbeTokenKey.ProbeThickness), ProbeTokenKey.ProbeThickness) ||
        !Equals(key.Read(ProbeTokenKey.ControlHeight), ProbeTokenKey.ControlHeight))
    {
        throw new InvalidOperationException("Unexpected resource key.");
    }
    foreach (var value in new[] { int.MinValue, int.MaxValue })
    {
        try
        {
            key.Read((ProbeTokenKey)value);
            throw new InvalidOperationException("Invalid resource key accepted.");
        }
        catch (ArgumentOutOfRangeException error) when (error.ParamName == "kind")
        {
        }
    }

    CheckLanguage(DesignLanguageRegistration.Register);
    CheckLanguage(GeneratedDesignLanguageRegistration.Register);
    Register(GeneratedControlTokenRuleRegistration.Register);
    var package = GeneratedControlTokenRuleRegistration.Package;
    if (package.ControlAssembly != "Fixture.Controls" || package.LanguageTokenType != typeof(AntDesignToken))
    {
        throw new InvalidOperationException("Unexpected control value package.");
    }
#if NET10_0_OR_GREATER
    if (GeneratedControlTokenRuleRegistration.ResolvePackage() is { } resolved && !ReferenceEquals(resolved, package))
    {
        throw new InvalidOperationException("Inconsistent package resolution.");
    }
#endif
    Console.WriteLine("GENERATED_API_PASS");
}

static void VerifyTheme()
{
    var button = new Button { Content = "Probe", IsMotionEnabled = false };
    var window = new Avalonia.Controls.Window { Content = button };
    window.Show();
    Dispatcher.UIThread.RunJobs();
    if (button.Template is null || !button.GetVisualDescendants().Any() ||
        !button.TryFindResource(SharedTokenKey.ColorBgContainer, out var before))
    {
        throw new InvalidOperationException("Missing control template or theme resource.");
    }
    var manager = Application.Current!.GetThemeManager()!;
    var transition = manager.ApplyAsync(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Dark));
    var timeout = System.Diagnostics.Stopwatch.StartNew();
    while (!transition.IsCompleted)
    {
        if (timeout.Elapsed > TimeSpan.FromSeconds(30))
        {
            throw new TimeoutException("Theme transition did not complete.");
        }
        Dispatcher.UIThread.RunJobs();
    }
    if (transition.GetAwaiter().GetResult().Status != ThemeTransitionStatus.Committed ||
        manager.CurrentTheme?.Appearance != ThemeAppearance.Dark ||
        !button.TryFindResource(SharedTokenKey.ColorBgContainer, out var after) || Equals(before, after))
    {
        throw new InvalidOperationException("Dark theme did not change the resource.");
    }
    window.Close();
    Console.WriteLine($"THEME_PASS {before} -> {after}");
}

static ThemeManagerBuilder Register(Action<IThemeManagerBuilder> register)
{
    try
    {
        register(null!);
        throw new InvalidOperationException("Null builder accepted.");
    }
    catch (ArgumentNullException error) when (error.ParamName == "builder")
    {
    }
    var builder = new ThemeManagerBuilder();
    register(builder);
    return builder;
}

static void CheckLanguage(Action<IThemeManagerBuilder> register)
{
    if (Register(register).Languages.Single().Language.Id != "Probe")
    {
        throw new InvalidOperationException("Unexpected language registration.");
    }
}

internal sealed class ResourceKeyProbe : ProbeTokenResourceExtension
{
    internal object Read(ProbeTokenKey key) => GetResourceKey(key);
}

internal sealed partial class ConsumerApp : Application
{
}

internal sealed class FrameObserver : IObserver<TimeSpan>
{
    internal int Frames { get; private set; }
    internal TimeSpan? LastFrame { get; private set; }

    public void OnNext(TimeSpan value)
    {
        Frames++;
        LastFrame = value;
    }

    public void OnCompleted()
    {
    }

    public void OnError(Exception error) => throw error;
}
