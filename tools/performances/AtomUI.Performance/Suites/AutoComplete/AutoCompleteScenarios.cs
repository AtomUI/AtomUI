using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls;
using Window = AtomUI.Desktop.Controls.Window;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static IReadOnlyList<PerfScenario> CreateAutoCompleteScenarios()
    {
        return
        [
            new PerfScenario("AutoComplete.Default.Closed", _ => new AutoComplete
            {
                Width         = 240,
                OptionsSource = CreateAutoCompleteOptions()
            }),
            new PerfScenario("AutoComplete.AllowClear.Closed", _ => new AutoComplete
            {
                Width         = 240,
                IsClearButtonEnabled = true,
                OptionsSource = CreateAutoCompleteOptions()
            }),
            new PerfScenario("AutoComplete.ContainsFilter.Closed", _ => new AutoComplete
            {
                Width         = 260,
                IsClearButtonEnabled = true,
                Filter        = ValueFilterFactory.BuildFilter(ValueFilterMode.Contains),
                OptionsSource = CreateAutoCompleteOptions()
            }),
            new PerfScenario("AutoComplete.SearchEdit.Closed", _ => new AutoCompleteSearchEdit
            {
                Width             = 300,
                SearchButtonStyle = SearchButtonType.Primary,
                OptionsSource     = CreateAutoCompleteOptions()
            }),
            new PerfScenario("AutoComplete.TextArea.Closed", _ => new AutoCompleteTextArea
            {
                Width         = 300,
                PreferredLines         = 5,
                IsClearButtonEnabled = true,
                OptionsSource = CreateAutoCompleteOptions()
            }),
            new PerfScenario("AutoComplete.AsyncDebounce.Closed", _ => new AutoComplete
            {
                Width             = 240,
                QueryDelay = TimeSpan.FromMilliseconds(120),
                OptionsSource     = CreateAutoCompleteOptions()
            }),
            new PerfScenario("AutoComplete.PopupMaterialized", _ => new AutoComplete
            {
                Width               = 240,
                MinQueryLength = 0,
                OptionsSource       = CreateAutoCompleteOptions(),
                Value               = "a",
                IsDropDownOpen      = true
            }) { CreateWindow = static () => new Window() },
            new PerfScenario("AutoComplete.SearchEdit.PopupMaterialized", _ => new AutoCompleteSearchEdit
            {
                Width               = 300,
                MinQueryLength = 0,
                OptionsSource       = CreateAutoCompleteOptions(),
                Value               = "a",
                IsDropDownOpen      = true
            }) { CreateWindow = static () => new Window() }
        ];
    }

    private static List<IAutoCompleteOption> CreateAutoCompleteOptions()
    {
        return
        [
            new AutoCompleteOption { Header = "Apple", Content = "Apple" },
            new AutoCompleteOption { Header = "Apricot", Content = "Apricot" },
            new AutoCompleteOption { Header = "Banana", Content = "Banana" },
            new AutoCompleteOption { Header = "Blueberry", Content = "Blueberry" },
            new AutoCompleteOption { Header = "Cherry", Content = "Cherry" },
            new AutoCompleteOption { Header = "Orange", Content = "Orange" }
        ];
    }
}
