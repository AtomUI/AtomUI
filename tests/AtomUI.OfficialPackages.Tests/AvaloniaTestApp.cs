using AtomUI.Generated.AtomUIOfficialPackagesTests;
using Avalonia;
using Avalonia.Headless;
using AtomUI.Desktop.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Localization;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(AtomUI.OfficialPackages.Tests.TestAppBuilder))]
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AtomUI.OfficialPackages.Tests;

internal static class AvaloniaTestApp
{
    private static int _initialized;

    public static void EnsureInitialized()
    {
        if (Interlocked.Exchange(ref _initialized, 1) == 1)
        {
            return;
        }

        TestAppBuilder.BuildAvaloniaApp().SetupWithoutStarting();
    }
}

/// <summary>
/// Configures the headless application with every official control package and design language.
/// </summary>
public static class TestAppBuilder
{
    /// <summary>
    /// Creates the application used by all tests in this project.
    /// </summary>
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<TestApplication>()
                         .UseHeadless(new AvaloniaHeadlessPlatformOptions())
                         .UseAtomUI(builder =>
                         {
                             builder.UseDesktopControls();
                             builder.UseDesktopExtras();
                             builder.UseDesktopColorPicker();
                             builder.UseDesktopDataGrid();
                             builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
                             builder.UsePrimeNG();
                             builder.UseShadcn();
                             builder.WithInitialDesignLanguage<AntDesignLanguage>();
                             builder.UseLanguages(
                                 LanguageTags.EnUS,
                                 [LanguageTags.EnUS, LanguageTags.ZhCN, LanguageTags.ZhTW, LanguageTags.PtBR]);
                         });
    }
}

// This project references the generator: the app class is declared partial and the generator adds the
// RegisterServices hook.
internal sealed partial class TestApplication : Application;
