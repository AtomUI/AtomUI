using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Theme;

[Collection(ThemeConfigProviderTestCollection.Name)]
public class ThemeFollowSystemTests
{
    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void Initial_System_Appearance_Commits_An_Explicit_Matching_Variant(
        ThemeAppearance initialAppearance)
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var light = new ThemeRequest(
                AntDesignThemes.DaybreakBlue,
                new ThemeConfigBuilder().WithAppearance(ThemeAppearance.Light).Build(),
                ThemeTransitionReason.FollowSystem);
            var dark = new ThemeRequest(
                AntDesignThemes.DaybreakBlue,
                new ThemeConfigBuilder().WithAppearance(ThemeAppearance.Dark).Build(),
                ThemeTransitionReason.FollowSystem);
            var builder = new ThemeManagerBuilder().AddAntDesign();
            builder.WithFollowSystemThemes(light, dark);
            var manager = builder.Build();

            manager.InitializeApplication(application, initialAppearance);

            manager.CurrentTheme!.Appearance.ShouldBe(initialAppearance);
            application.RequestedThemeVariant.ShouldBe(
                initialAppearance == ThemeAppearance.Dark
                    ? ThemeVariant.Dark
                    : ThemeVariant.Light);
            application.RequestedThemeVariant.ShouldNotBe(ThemeVariant.Default);
        });
    }

    /// <summary>
    /// A seed callback runs once across preparation and startup. Previewing the original selection
    /// captures fresh values without changing the selection already in use.
    /// </summary>
    [Fact]
    public void Startup_and_both_system_appearances_share_one_seed_snapshot()
    {
        HeadlessTestApp.Run(() =>
        {
            var calls = 0;
            var selection = ThemeSelection.Of<AntDesignLanguage>()
                .WithSeed(token => token.FontSize = 20 + ++calls)
                .FollowSystemAppearance();
            var builder = new ThemeManagerBuilder().AddAntDesign();
            builder.WithInitialTheme(selection);
            var inputs = builder.CaptureStartupInputs();
            var manager = builder.Build();
            manager.InitializeApplication(Application.Current!, ThemeAppearance.Light);

            var snapshot = manager.CurrentSelection!;
            inputs.InitialSelection!.Seeds["FontSize"].ShouldBe("21");
            var dark = manager.ResolveSelection(snapshot, ThemeAppearance.Dark);
            dark.Request.Config!.Tokens["FontSize"].ShouldBe("21");
            dark.Request.Config.Appearance.ShouldBe(ThemeAppearance.Dark);
            calls.ShouldBe(1);

            var preview = manager.ResolveSelection(selection);
            preview.Request.Config!.Tokens["FontSize"].ShouldBe("22");
            manager.CurrentSelection!.Seeds["FontSize"].ShouldBe("21");
            calls.ShouldBe(2);
        });
    }

    [Fact]
    public async Task Rapid_System_Appearance_Changes_Commit_Only_Explicit_Matching_Variants()
    {
        await HeadlessTestApp.RunAsync(async () =>
        {
            var application = Application.Current!;
            var light = new ThemeRequest(
                AntDesignThemes.DaybreakBlue,
                new ThemeConfigBuilder().WithAppearance(ThemeAppearance.Light).Build(),
                ThemeTransitionReason.FollowSystem);
            var dark = new ThemeRequest(
                AntDesignThemes.DaybreakBlue,
                new ThemeConfigBuilder().WithAppearance(ThemeAppearance.Dark).Build(),
                ThemeTransitionReason.FollowSystem);
            var builder = new ThemeManagerBuilder().AddAntDesign();
            builder.WithFollowSystemThemes(light, dark);
            var manager = builder.Build();
            manager.InitializeApplication(application, ThemeAppearance.Light);
            var observed = new List<(ThemeAppearance Appearance, ThemeVariant? Variant)>();
            manager.ThemeChanged += (_, args) => observed.Add((
                args.State.Appearance,
                application.RequestedThemeVariant));

            var darkTask = manager.ApplySystemAppearanceAsync(
                ThemeAppearance.Dark,
                TestContext.Current.CancellationToken);
            var lightTask = manager.ApplySystemAppearanceAsync(
                ThemeAppearance.Light,
                TestContext.Current.CancellationToken);
            await Task.WhenAll(darkTask, lightTask);

            manager.CurrentTheme!.Appearance.ShouldBe(ThemeAppearance.Light);
            application.RequestedThemeVariant.ShouldBe(ThemeVariant.Light);
            application.RequestedThemeVariant.ShouldNotBe(ThemeVariant.Default);
            observed.ShouldAllBe(item =>
                item.Variant == (item.Appearance == ThemeAppearance.Dark
                    ? ThemeVariant.Dark
                    : ThemeVariant.Light));
        });
    }

    /// <summary>
    /// Switching to system appearance must start listening even when the current snapshot already matches.
    /// Only a successful explicit selection or disposal stops the listener.
    /// </summary>
    [Fact]
    public async Task Runtime_selection_tracks_platform_changes_until_fixed_or_disposed()
    {
        await HeadlessTestApp.RunAsync(async () =>
        {
            using var scope = AvaloniaLocator.EnterScope();
            var settings = new TestPlatformSettings();
            AvaloniaLocator.CurrentMutable.Bind<IPlatformSettings>().ToConstant(settings);
            var application = Application.Current!;
            var builder = new ThemeManagerBuilder().AddAntDesign();
            var light = ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light);
            builder.WithInitialTheme(light);
            using (var manager = builder.Build())
            {
                manager.InitializeApplication(application);
                settings.SubscriberCount.ShouldBe(0);

                var follow = light.FollowSystemAppearance();
                (await manager.ApplyAsync(follow)).Status.ShouldBe(ThemeTransitionStatus.NoOp);
                settings.Change(PlatformThemeVariant.Dark);
                manager.CurrentTheme!.Appearance.ShouldBe(ThemeAppearance.Dark);
                application.RequestedThemeVariant.ShouldBe(ThemeVariant.Dark);

                await manager.ApplyAsync(follow);
                settings.SubscriberCount.ShouldBe(1);
                var invalid = light.WithSeed("FontSize", "invalid");
                (await manager.ApplyAsync(invalid)).Status.ShouldBe(ThemeTransitionStatus.Failed);
                manager.CurrentSelection!.FollowSystem.ShouldBeTrue();

                await Task.Run(() => settings.Change(PlatformThemeVariant.Light), TestContext.Current.CancellationToken);
                // Read the theme after the UI thread has processed the platform notification.
                await Dispatcher.UIThread.InvokeAsync(
                    () => manager.CurrentTheme.Appearance.ShouldBe(ThemeAppearance.Light), DispatcherPriority.Background);
                application.RequestedThemeVariant.ShouldBe(ThemeVariant.Light);

                (await manager.ApplyAsync(light)).Status.ShouldBe(ThemeTransitionStatus.NoOp);
                settings.SubscriberCount.ShouldBe(0);
                settings.Change(PlatformThemeVariant.Dark);
                manager.CurrentTheme.Appearance.ShouldBe(ThemeAppearance.Light);

                (await manager.ApplyAsync(follow)).Status.ShouldBe(ThemeTransitionStatus.Committed);
                manager.CurrentTheme.Appearance.ShouldBe(ThemeAppearance.Dark);
                settings.SubscriberCount.ShouldBe(1);
            }
            settings.SubscriberCount.ShouldBe(0);
        });
    }

    private sealed class TestPlatformSettings : DefaultPlatformSettings
    {
        private PlatformColorValues _values = new() { ThemeVariant = PlatformThemeVariant.Light };
        internal int SubscriberCount => ColorValuesChanged?.GetInvocationList().Length ?? 0;
        public override event EventHandler<PlatformColorValues>? ColorValuesChanged;
        public override PlatformColorValues GetColorValues() => _values;

        internal void Change(PlatformThemeVariant variant)
        {
            _values = new PlatformColorValues { ThemeVariant = variant };
            ColorValuesChanged?.Invoke(this, _values);
        }
    }
}
