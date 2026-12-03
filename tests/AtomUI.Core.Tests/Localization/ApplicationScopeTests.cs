using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Core.Tests.Theme;
using AtomUI.Localization;
using AtomUI.Registration;
using AtomUI.Theme;
using AtomUI.Theme.Definitions;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Localization;

public class ApplicationScopeTests
{
    [Fact]
    public void Scope_Mounts_One_Stable_Provider_And_Exposes_Exact_Service_Instances()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            using var scope = CreateScope(application);

            scope.InitializeApplication();

            application.Styles.Resources.MergedDictionaries
                       .Count(provider => ReferenceEquals(provider, scope.ResourceProvider))
                       .ShouldBe(1);
            scope.ResourceProvider.Owner.ShouldBeSameAs(application);
            ApplicationScopeRegistry.Get(application).ShouldBeSameAs(scope);
            scope.LanguageManager.ShouldBeSameAs(scope.LocalizationHost.LanguageManager);
            scope.Localizer.ShouldBeSameAs(scope.LocalizationHost.Localizer);

            application.Resources = new ResourceDictionary { ["ApplicationOverride"] = "preserved" };
            application.TryGetResource(LanguageResourceKeys.FlowDirection, null, out var direction).ShouldBeTrue();
            direction.ShouldBe(FlowDirection.LeftToRight);

            var originalDictionaries = application.Styles.Resources.MergedDictionaries.ToArray();
            var settings = application.GetFlowDirectionSettings();
            settings.Mode = FlowDirectionMode.RightToLeft;
            application.TryGetResource(LanguageResourceKeys.FlowDirection, null, out direction).ShouldBeTrue();
            direction.ShouldBe(FlowDirection.RightToLeft);
            scope.ResourceProvider.TryGetResource(LanguageResourceKeys.FlowDirection, null, out direction).ShouldBeTrue();
            direction.ShouldBe(FlowDirection.LeftToRight);

            application.Resources[LanguageResourceKeys.FlowDirection] = FlowDirection.LeftToRight;
            application.TryGetResource(LanguageResourceKeys.FlowDirection, null, out direction).ShouldBeTrue();
            direction.ShouldBe(FlowDirection.LeftToRight);
            application.Resources.Remove(LanguageResourceKeys.FlowDirection);
            application.TryGetResource(LanguageResourceKeys.FlowDirection, null, out direction).ShouldBeTrue();
            direction.ShouldBe(FlowDirection.RightToLeft);
            application.Styles.Resources.MergedDictionaries.ToArray().ShouldBe(originalDictionaries);
        });
    }

    [Fact]
    public void Scope_Projects_FlowDirection_Through_The_Same_Language_Provider()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            using var scope = CreateScope(
                application,
                builder => builder.UseLanguages(
                    LanguageTags.ArSA,
                    [LanguageTags.ArSA, LanguageTags.EnUS]));
            scope.InitializeApplication();
            var provider = scope.ResourceProvider;
            var settings = application.GetFlowDirectionSettings();
            var changes = new List<string?>();
            settings.PropertyChanged += (_, args) => changes.Add(args.PropertyName);
            var child = new Border { FlowDirection = FlowDirection.LeftToRight };
            var first = new Window { Content = child };
            var second = new Window();
            var late = new Window();
            try
            {
                first.Show();
                second.Show();
                settings.Mode.ShouldBe(FlowDirectionMode.FollowLanguage);
                first.FlowDirection.ShouldBe(FlowDirection.RightToLeft);
                second.FlowDirection.ShouldBe(FlowDirection.RightToLeft);
                child.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                var revision = scope.LanguageManager.Current.Revision;

                settings.Mode = FlowDirectionMode.LeftToRight;
                settings.Mode = FlowDirectionMode.LeftToRight;
                late.Show();
                first.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                second.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                late.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                scope.LanguageManager.Current.Revision.ShouldBe(revision);
                changes.ShouldBe([nameof(settings.Mode), nameof(settings.EffectiveDirection)]);

                changes.Clear();
                scope.LanguageManager.ChangeLanguage(LanguageTags.EnUS);
                scope.LanguageManager.ChangeLanguage(LanguageTags.ArSA);
                first.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                changes.ShouldBeEmpty();

                second.FlowDirection = FlowDirection.LeftToRight;
                settings.Mode = FlowDirectionMode.FollowLanguage;
                first.FlowDirection.ShouldBe(FlowDirection.RightToLeft);
                late.FlowDirection.ShouldBe(FlowDirection.RightToLeft);
                second.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                child.FlowDirection.ShouldBe(FlowDirection.LeftToRight);
                second.ClearValue(Visual.FlowDirectionProperty);
                second.FlowDirection.ShouldBe(FlowDirection.RightToLeft);

                changes.Clear();
                settings.Mode = FlowDirectionMode.RightToLeft;
                settings.Mode = FlowDirectionMode.FollowLanguage;
                scope.LanguageManager.ChangeLanguage(LanguageTags.EnUS);
                changes.ShouldBe([nameof(settings.Mode), nameof(settings.Mode), nameof(settings.EffectiveDirection)]);
                settings.EffectiveDirection.ShouldBe(FlowDirection.LeftToRight);
                scope.ResourceProvider.ShouldBeSameAs(provider);
                Should.Throw<ArgumentOutOfRangeException>(() => settings.Mode = (FlowDirectionMode)99);
                var backgroundWrite = Task.Factory.StartNew(
                    () => Record.Exception(() => settings.Mode = FlowDirectionMode.RightToLeft),
                    CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
                backgroundWrite.GetAwaiter().GetResult().ShouldBeOfType<InvalidOperationException>();
                settings.Mode.ShouldBe(FlowDirectionMode.FollowLanguage);
            }
            finally
            {
                late.Close();
                second.Close();
                first.Close();
            }
        });
    }

    [Fact]
    public void Scope_Rejects_Duplicate_Initialization_For_The_Same_Application()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            using var first = CreateScope(application);
            using var second = CreateScope(application);
            first.InitializeApplication();

            var exception = Should.Throw<InvalidOperationException>(() => second.InitializeApplication());

            exception.Message.ShouldContain("already initialized");
            application.Styles.Resources.MergedDictionaries
                       .Count(provider => ReferenceEquals(provider, second.ResourceProvider))
                       .ShouldBe(0);
        });
    }

    [Fact]
    public void Dispose_Unmounts_Application_Resources_Styles_And_Services()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var scope = CreateScope(application);
            scope.InitializeApplication();
            var provider = scope.ResourceProvider;
            var flowDirectionStyle = scope.FlowDirectionStyle;
            var settings = application.GetFlowDirectionSettings();
            var overrides = settings.ResourceProvider;
            overrides.Owner.ShouldBeSameAs(application);

            scope.Dispose();

            application.Styles.Resources.MergedDictionaries.Contains(overrides).ShouldBeFalse();
            overrides.Owner.ShouldBeNull();
            Should.Throw<ObjectDisposedException>(() => settings.Mode = FlowDirectionMode.RightToLeft);
            Should.Throw<InvalidOperationException>(() => application.GetFlowDirectionSettings());
            application.Styles.Resources.MergedDictionaries.Contains(provider).ShouldBeFalse();
            application.Styles.Contains(flowDirectionStyle).ShouldBeFalse();
            ApplicationScopeRegistry.Get(application).ShouldBeNull();
            Should.Throw<InvalidOperationException>(() =>
                scope.LanguageManager.ChangeLanguage(LanguageTags.EnUS));
        });
    }

    [Fact]
    public void Owned_Services_Attach_In_Registration_Order_And_Cleanup_In_Reverse_Order()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var log = new List<string>();
            var first = new TrackingOwnedService("first", log);
            var second = new TrackingOwnedService("second", log);
            var scope = CreateScope(application, ownedServices: [first, second]);

            scope.InitializeApplication();
            scope.Dispose();

            log.ShouldBe([
                "attach:first",
                "attach:second",
                "detach:second",
                "detach:first",
                "dispose:second",
                "dispose:first"
            ]);
            ApplicationScopeRegistry.Get(application).ShouldBeNull();
        });
    }

    [Fact]
    public void Owned_Service_Attach_Failure_Rolls_Back_Only_Successfully_Attached_Services()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var log = new List<string>();
            FlowDirectionSettings? captured = null;
            var first = new TrackingOwnedService("first", log)
            {
                OnAttach = app => captured = app.GetFlowDirectionSettings()
            };
            var second = new TrackingOwnedService("second", log) { ThrowOnAttach = true };
            var third = new TrackingOwnedService("third", log);
            var scope = CreateScope(application, ownedServices: [first, second, third]);

            Should.Throw<InvalidOperationException>(() => scope.InitializeApplication())
                  .Message.ShouldContain("attach:second");

            var released = captured.ShouldNotBeNull();
            released.ResourceProvider.Owner.ShouldBeNull();
            application.Styles.Resources.MergedDictionaries.Contains(released.ResourceProvider).ShouldBeFalse();
            Should.Throw<ObjectDisposedException>(() => released.Mode = FlowDirectionMode.LeftToRight);
            log.ShouldBe([
                "attach:first",
                "attach:second",
                "detach:first"
            ]);
            ApplicationScopeRegistry.Get(application).ShouldBeNull();
            application.Styles.Resources.MergedDictionaries.Contains(scope.ResourceProvider).ShouldBeFalse();
            application.Styles.Contains(scope.FlowDirectionStyle).ShouldBeFalse();

            scope.Dispose();
            log.ShouldBe([
                "attach:first",
                "attach:second",
                "detach:first",
                "dispose:third",
                "dispose:second",
                "dispose:first"
            ]);
        });
    }

    [Fact]
    public void Dispose_Continues_After_Detach_And_Dispose_Failures()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var log = new List<string>();
            var first = new TrackingOwnedService("first", log) { ThrowOnDetach = true };
            var second = new TrackingOwnedService("second", log) { ThrowOnDispose = true };
            var scope = CreateScope(application, ownedServices: [first, second]);
            scope.InitializeApplication();

            var exception = Should.Throw<AggregateException>(scope.Dispose);

            exception.InnerExceptions.Count.ShouldBe(2);
            log.ShouldBe([
                "attach:first",
                "attach:second",
                "detach:second",
                "detach:first",
                "dispose:second",
                "dispose:first"
            ]);
            ApplicationScopeRegistry.Get(application).ShouldBeNull();
            application.Styles.Resources.MergedDictionaries.Contains(scope.ResourceProvider).ShouldBeFalse();
            application.Styles.Contains(scope.FlowDirectionStyle).ShouldBeFalse();
        });
    }

    [Fact]
    public void Initialize_Aggregates_Attach_And_Rollback_Failures()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var log = new List<string>();
            var first = new TrackingOwnedService("first", log) { ThrowOnDetach = true };
            var second = new TrackingOwnedService("second", log) { ThrowOnAttach = true };
            var scope = CreateScope(application, ownedServices: [first, second]);

            var exception = Should.Throw<AggregateException>(() => scope.InitializeApplication());

            exception.InnerExceptions.Count.ShouldBe(2);
            log.ShouldBe([
                "attach:first",
                "attach:second",
                "detach:first"
            ]);
            ApplicationScopeRegistry.Get(application).ShouldBeNull();
            scope.Dispose();
        });
    }

    [Fact]
    public void Owned_Service_Factory_Failure_Disposes_Previously_Created_Services_In_Reverse_Order()
    {
        HeadlessTestApp.Run(() =>
        {
            var application = Application.Current!;
            var log = new List<string>();
            var first = new TrackingOwnedService("first", log);
            var second = new TrackingOwnedService("second", log);

            var exception = Should.Throw<InvalidOperationException>(() => TestDesignLanguages.AttachWithAntDesign(application, builder =>
            {
                var atomBuilder = (AtomUIBuilder)builder;
                atomBuilder.AddOwnedService("first", _ => first);
                atomBuilder.AddOwnedService("second", _ => second);
                atomBuilder.AddOwnedService(
                    "failure",
                    _ => throw new InvalidOperationException("factory:failure"));
            }));

            exception.Message.ShouldBe("factory:failure");
            log.ShouldBe([
                "dispose:second",
                "dispose:first"
            ]);
            ApplicationScopeRegistry.Get(application).ShouldBeNull();
        });
    }

    private static ApplicationScope CreateScope(
        Application application,
        Action<IAtomUIBuilder>? configure = null,
        IReadOnlyList<IAtomUIOwnedService>? ownedServices = null)
    {
        var builder = new AtomUIBuilder(application.GetType());
        builder.UseAntDesign();
        configure?.Invoke(builder);
        return new ApplicationScope(
            application,
            builder.ThemeManagerBuilder.Build(),
            builder.LocalizationBuilder.Build(),
            ownedServices ?? [],
            new StartupProcess());
    }

    private static void RegisterSemanticPackage(IAtomUIBuilder builder, ControlTokenIdentity identity)
    {
        ControlRegistrationRuntime.RegisterPackage(
            builder,
            "Deferred.Package",
            static () => new DeferredProvider("Deferred.Package"),
            collection => collection.AddSemanticControl(new ControlSemanticDescriptor(
                typeof(Button),
                identity,
                [new SemanticPartDescriptor(
                    "root",
                    "root",
                    null,
                    typeof(Button),
                    SemanticPartCardinality.Single,
                    SemanticPartCustomization.Root,
                    null,
                    false,
                    null,
                    false)])));
    }

    private sealed class FailingResolver : IThemeDefinitionResolver
    {
        public string Id => nameof(FailingResolver);
        public bool SupportsReload => false;

        public ThemeDefinitionResolveResult Resolve(ThemeDefinitionResolveContext context)
        {
            return new ThemeDefinitionResolveResult(
                [],
                [new ThemeDiagnostic(
                    "TEST-STAGE-TWO",
                    ThemeDiagnosticSeverity.Error,
                    Id,
                    "$",
                    "Stage 2 preparation failure")]);
        }
    }

    private sealed class DeferredProvider : ControlThemesProvider
    {
        internal DeferredProvider(string id)
        {
            Id = id;
        }
    }

    private sealed class TestSubscriberException : Exception;

    private sealed class TrackingOwnedService : IAtomUIOwnedService
    {
        private readonly string _name;
        private readonly ICollection<string> _log;

        internal TrackingOwnedService(string name, ICollection<string> log)
        {
            _name = name;
            _log = log;
        }

        internal Action<Application>? OnAttach { get; init; }

        internal bool ThrowOnAttach { get; init; }

        internal bool ThrowOnDetach { get; init; }

        internal bool ThrowOnDispose { get; init; }

        public void Attach(Application application)
        {
            _log.Add($"attach:{_name}");
            OnAttach?.Invoke(application);
            if (ThrowOnAttach)
            {
                throw new InvalidOperationException($"attach:{_name}");
            }
        }

        public void Detach(Application application)
        {
            _log.Add($"detach:{_name}");
            if (ThrowOnDetach)
            {
                throw new InvalidOperationException($"detach:{_name}");
            }
        }

        public void Dispose()
        {
            _log.Add($"dispose:{_name}");
            if (ThrowOnDispose)
            {
                throw new InvalidOperationException($"dispose:{_name}");
            }
        }
    }
}
