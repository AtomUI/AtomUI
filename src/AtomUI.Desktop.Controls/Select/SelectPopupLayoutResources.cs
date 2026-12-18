using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;

namespace AtomUI.Desktop.Controls;

internal static class SelectPopupLayoutResources
{
    public static CandidatePopupLayoutTokenResourceKeys Select { get; } =
        new(SelectTokenKey.OptionHeight, SelectTokenKey.PopupContentPadding);

    public static CandidatePopupLayoutTokenResourceKeys TreeSelect { get; } =
        new(ControlTokenResourceKey.Global(TreeSelectTokens.Identity, SharedTokenKey.ControlHeight),
            TreeSelectTokenKey.PopupContentPadding);

    public static CandidatePopupLayoutTokenResourceKeys Cascader { get; } =
        new(ControlTokenResourceKey.Global(CascaderTokens.Identity, SharedTokenKey.ControlHeight),
            DefaultMaxHeight: CascaderTokenKey.DropdownHeight);
}
