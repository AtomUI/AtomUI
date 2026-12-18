using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Navigation;
using Shouldly;
using Xunit;

namespace AtomUIGallery.Tests.Workspace;

/// <summary>
/// Checks the product registration shared by the Desktop and Browser applications.
/// </summary>
public class AtomUIGalleryModuleTests
{
    /// <summary>
    /// The registered application configuration must supply the source drawer and a route for every selectable page.
    /// </summary>
    [Fact]
    public void AtomUI_Gallery_Module_Registers_All_Navigation_Pages_As_Routes()
    {
        AvaloniaTestApp.EnsureInitialized();
        var configuration = GalleryKitConfigurationProvider.GetRequired();

        configuration.SourceCodeDisplay.CanShowSourceCode.ShouldBeTrue();
        configuration.Routes.ContainsRoute(configuration.DefaultRoute).ShouldBeTrue();

        foreach (var node in Walk(configuration.NavigationNodes))
        {
            if (node.IsRoute)
            {
                configuration.Routes.ContainsRoute(node.Key)
                             .ShouldBeTrue($"Expected route for navigation node '{node.Key}'.");
            }
        }
    }

    /// <summary>
    /// Both hosts need the same deferred view factories for the shared navigation tree.
    /// </summary>
    [Fact]
    public void Desktop_And_Browser_Register_Views_Through_Product_Module()
    {
        var desktopProgram = File.ReadAllText(GetRepoPath("controlgallery/AtomUIGallery.Desktop/Program.cs"));
        var browserProgram = File.ReadAllText(GetRepoPath("controlgallery/AtomUIGallery.Browser/Program.cs"));

        desktopProgram.ShouldContain("AtomUIGalleryModule.RegisterViews(locator)");
        browserProgram.ShouldContain("AtomUIGalleryModule.RegisterViews(locator)");
        desktopProgram.ShouldNotContain("new ShowCaseViewModule()");
        browserProgram.ShouldNotContain("new ShowCaseViewModule()");
    }

    private static IEnumerable<GalleryNavigationNode> Walk(IEnumerable<GalleryNavigationNode> nodes)
    {
        foreach (var node in nodes)
        {
            yield return node;
            foreach (var child in Walk(node.Children))
            {
                yield return child;
            }
        }
    }

    private static string GetRepoPath(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate) || Directory.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, relativePath);
    }
}
