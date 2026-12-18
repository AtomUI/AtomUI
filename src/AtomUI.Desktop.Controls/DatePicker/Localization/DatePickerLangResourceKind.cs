using AtomUI.Localization;

namespace AtomUI.Desktop.Controls.Localization;

/// <summary>
/// Localized actions and validation messages for date pickers.
/// </summary>
[LanguageCatalog]
public enum DatePickerLangResourceKind
{
    /// <summary>
    /// Label of the Today button in the popup, which selects the current date.
    /// The button is shown only when IsShowNow is on and the mode is Date without the time selection.
    /// </summary>
    Today,
    /// <summary>
    /// Label of the Now button in the popup, which selects the current date and time.
    /// The button is shown only when IsShowNow is on and the mode is Date with the time selection.
    /// </summary>
    Now,
    /// <summary>
    /// Feedback when typed text does not match the date format or allowed range.
    /// </summary>
    InvalidDate
}
