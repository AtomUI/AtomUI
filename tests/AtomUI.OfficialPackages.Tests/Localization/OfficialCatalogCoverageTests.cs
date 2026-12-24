using AtomUI.Controls.Localization;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Tests.Localization;
using Xunit;

namespace AtomUI.OfficialPackages.Tests.Localization;

/// <summary>
/// Checks the catalogs shipped by the library packages, including their pt-BR language packs.
/// </summary>
public class OfficialCatalogCoverageTests
{
    static OfficialCatalogCoverageTests()
    {
        AvaloniaTestApp.EnsureInitialized();
    }

    /// <summary>
    /// Verifies that the enums, XLIFF sources and compiled translations below src agree.
    /// </summary>
    [Fact]
    public void Official_Catalogs_Preserve_Their_Enum_Xliff_And_Compiled_Translation_Contracts()
    {
        CatalogContract.Verify(
            "src",
            typeof(CommonLangResourceKind).Assembly,
            typeof(DatePickerLangResourceKind).Assembly,
            typeof(ColorPickerLangResourceKind).Assembly,
            typeof(DataGridLangResourceKind).Assembly);
    }
}
