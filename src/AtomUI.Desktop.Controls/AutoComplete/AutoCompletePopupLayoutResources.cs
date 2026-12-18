using AtomUI.Desktop.Controls.DesignTokens;

namespace AtomUI.Desktop.Controls;

internal static class AutoCompletePopupLayoutResources
{
    public static CandidatePopupLayoutTokenResourceKeys AutoComplete { get; } =
        new(AutoCompleteTokenKey.OptionHeight, AutoCompleteTokenKey.PopupContentPadding);

    public static CandidatePopupLayoutTokenResourceKeys SearchEdit { get; } =
        new(AutoCompleteSearchEditTokenKey.OptionHeight, AutoCompleteSearchEditTokenKey.PopupContentPadding);

    public static CandidatePopupLayoutTokenResourceKeys TextArea { get; } =
        new(AutoCompleteTextAreaTokenKey.OptionHeight, AutoCompleteTextAreaTokenKey.PopupContentPadding);
}
