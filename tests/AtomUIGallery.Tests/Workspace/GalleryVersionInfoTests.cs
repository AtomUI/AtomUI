using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace AtomUIGallery.Tests.Workspace;

public class GalleryVersionInfoTests
{
    /// <summary>
    /// Verifies that the application and library versions come from their own version files.
    /// </summary>
    [Fact]
    public void Application_And_Library_Versions_Come_From_Their_Own_Version_Files()
    {
        GalleryVersionInfo.ApplicationDisplayVersion
                          .ShouldBe($"v{ReadVersion("controlgallery/Versions.props", "GalleryVersion")}");
        GalleryVersionInfo.DisplayVersion
                          .ShouldBe($"v{ReadVersion("build/Versions.props", "AtomUIVersion")}");
    }

    private static string ReadVersion(string relativePath, string property)
    {
        var version = XDocument.Load(GetRepoFile(relativePath)).Descendants(property).Single().Value;
        version.ShouldNotBeNullOrWhiteSpace();
        return version;
    }

    private static string GetRepoFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not find repository file: {relativePath}");
    }
}
