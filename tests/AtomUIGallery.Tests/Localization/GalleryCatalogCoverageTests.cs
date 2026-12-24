using System.Text.RegularExpressions;
using System.Xml.Linq;
using AtomUI.Tests.Localization;
using Shouldly;
using Xunit;

namespace AtomUIGallery.Tests.Localization;

public class GalleryCatalogCoverageTests
{
    static GalleryCatalogCoverageTests()
    {
        AvaloniaTestApp.EnsureInitialized();
    }

    /// <summary>
    /// Verifies that the enums, XLIFF sources and compiled translations of the Gallery agree.
    /// </summary>
    [Fact]
    public void Gallery_Catalogs_Preserve_Their_Enum_Xliff_And_Compiled_Translation_Contracts()
    {
        CatalogContract.Verify("controlgallery", typeof(BaseGalleryApplication).Assembly);
    }

    [Fact]
    public void Gallery_PtBr_Templates_Match_All_Application_Catalog_Sources()
    {
        var root = CatalogContract.GetRepoRoot();
        var sourceFiles = Directory.GetFiles(
                                  Path.Combine(root, "controlgallery", "AtomUIGallery"),
                                  "en-US.xlf",
                                  SearchOption.AllDirectories)
                              .OrderBy(static path => path, StringComparer.Ordinal)
                              .ToArray();

        foreach (var sourcePath in sourceFiles)
        {
            var targetPath = Path.Combine(
                Path.GetDirectoryName(sourcePath)!,
                "pt-BR.xlf");
            File.Exists(targetPath).ShouldBeTrue();

            XNamespace xliff = "urn:oasis:names:tc:xliff:document:2.0";
            var source = XDocument.Load(sourcePath).Root.ShouldNotBeNull();
            var target = XDocument.Load(targetPath).Root.ShouldNotBeNull();
            ((string?)source.Attribute("srcLang")).ShouldBe("en-US");
            source.Attribute("trgLang").ShouldBeNull();
            ((string?)target.Attribute("srcLang")).ShouldBe("en-US");
            ((string?)target.Attribute("trgLang")).ShouldBe("pt-BR");
            ((string?)target.Element(xliff + "file")?.Attribute("id"))
                .ShouldBe((string?)source.Element(xliff + "file")?.Attribute("id"));

            var targetUnits = target.Descendants(xliff + "unit").ToArray();
            var sourceUnits = source.Descendants(xliff + "unit").ToArray();
            var sourceUnitsByKey = sourceUnits.ToDictionary(
                static unit => unit.Attribute("id").ShouldNotBeNull().Value,
                StringComparer.Ordinal);
            targetUnits.Select(static unit => (string?)unit.Attribute("id"))
                       .OrderBy(static id => id, StringComparer.Ordinal)
                       .ShouldBe(sourceUnits.Select(static unit => (string?)unit.Attribute("id"))
                                           .OrderBy(static id => id, StringComparer.Ordinal));
            foreach (var unit in targetUnits)
            {
                var key = unit.Attribute("id").ShouldNotBeNull().Value;
                var sourceSegment = sourceUnitsByKey[key]
                    .Element(xliff + "segment")
                    .ShouldNotBeNull();
                var segment = unit.Element(xliff + "segment").ShouldNotBeNull();
                var sourceText = sourceSegment.Element(xliff + "source").ShouldNotBeNull().Value;
                segment.Element(xliff + "source").ShouldNotBeNull().Value.ShouldBe(sourceText);
                var targetElement = segment.Element(xliff + "target").ShouldNotBeNull();
                targetElement.Value.ShouldNotBeEmpty();
                ((string?)targetElement.Attribute("state")).ShouldBe("translated");
                ExtractPlaceholders(targetElement.Value).ShouldBe(ExtractPlaceholders(sourceText));
            }
        }
    }

    private static string[] ExtractPlaceholders(string text)
    {
        return Regex.Matches(text, @"\{\d+\}")
                    .Select(static match => match.Value)
                    .OrderBy(static placeholder => placeholder, StringComparer.Ordinal)
                    .ToArray();
    }
}
