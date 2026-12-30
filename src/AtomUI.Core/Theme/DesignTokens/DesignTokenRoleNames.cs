#if ATOMUI_AGENT_DOCS
namespace AtomUI.Theme.DesignTokens;

// Stable identifiers consumed by the design snapshot and by independent Roslyn extraction.
// These constants exist only in the documentation build. Token property names use nameof.

internal static class DesignSections
{
    internal const string Colors = "colors";
    internal const string Elevation = "elevation";
    internal const string Layout = "layout";
    internal const string Motion = "motion";
    internal const string Shapes = "shapes";
    internal const string Typography = "typography";
}

internal static class DesignRoles
{
    internal const string BodyFamily = "body.family";
    internal const string BodyLineHeight = "body.lineHeight";
    internal const string BodyMargin = "body.margin";
    internal const string BodyPadding = "body.padding";
    internal const string BodySize = "body.size";
    internal const string BorderFocus = "border.focus";
    internal const string BorderPrimary = "border.primary";
    internal const string BorderSecondary = "border.secondary";
    internal const string BorderWidth = "border.width";
    internal const string ButtonOpacity = "button.opacity";
    internal const string ButtonPressMoves = "button.pressMoves";
    internal const string CellFontSize = "cell.fontSize";
    internal const string CellPadding = "cell.padding";
    internal const string CellWidth = "cell.width";
    internal const string CloseIconSize = "close.iconSize";
    internal const string ContainerBackground = "container.background";
    internal const string ControlHeight = "control.height";
    internal const string ControlHeightExtraSmall = "control.height.extraSmall";
    internal const string ControlHeightLarge = "control.height.large";
    internal const string ControlHeightSmall = "control.height.small";
    internal const string DefaultOutlinedBackground = "default.outlined.background";
    internal const string DefaultOutlinedBorder = "default.outlined.border";
    internal const string DefaultOutlinedForeground = "default.outlined.foreground";
    internal const string DescriptionMargin = "description.margin";
    internal const string DotSize = "dot.size";
    internal const string DurationFast = "duration.fast";
    internal const string DurationMid = "duration.mid";
    internal const string DurationSlow = "duration.slow";
    internal const string DurationVerySlow = "duration.verySlow";
    internal const string EasingIn = "easing.in";
    internal const string EasingInOut = "easing.inOut";
    internal const string EasingOut = "easing.out";
    internal const string ElevatedBackground = "elevated.background";
    internal const string ExtraForeground = "extra.foreground";
    internal const string ExtraMargin = "extra.margin";
    internal const string FooterBackground = "footer.background";
    internal const string FooterFontSize = "footer.fontSize";
    internal const string FooterForeground = "footer.foreground";
    internal const string FooterPadding = "footer.padding";
    internal const string GlyphForeground = "glyph.foreground";
    internal const string GlyphSize = "glyph.size";
    internal const string HandleBackground = "handle.background";
    internal const string HeaderBackground = "header.background";
    internal const string HeaderFontSize = "header.fontSize";
    internal const string HeaderFontWeight = "header.fontWeight";
    internal const string HeaderForeground = "header.foreground";
    internal const string HeaderMinHeight = "header.minHeight";
    internal const string HeaderPadding = "header.padding";
    internal const string Heading1Size = "heading1.size";
    internal const string Heading2Size = "heading2.size";
    internal const string Heading3Size = "heading3.size";
    internal const string Heading4Size = "heading4.size";
    internal const string Heading5Size = "heading5.size";
    internal const string IconMargin = "icon.margin";
    internal const string IconOnlyLoadingSize = "iconOnly.loading.size";
    internal const string IconSize = "icon.size";
    internal const string IndicatorSize = "indicator.size";
    internal const string InputOutlineWidth = "input.outline.width";
    internal const string ItemBackground = "item.background";
    internal const string ItemForeground = "item.foreground";
    internal const string ItemPadding = "item.padding";
    internal const string LabelMargin = "label.margin";
    internal const string LargeSize = "large.size";
    internal const string LayoutBackground = "layout.background";
    internal const string MarkForeground = "mark.foreground";
    internal const string OptionBackground = "option.background";
    internal const string OptionFontSize = "option.fontSize";
    internal const string OptionFontWeight = "option.fontWeight";
    internal const string OptionForeground = "option.foreground";
    internal const string OptionHeaderHeight = "option.headerHeight";
    internal const string OptionHeaderMargin = "option.headerMargin";
    internal const string OptionHeaderPadding = "option.headerPadding";
    internal const string OptionMargin = "option.margin";
    internal const string OptionMinHeight = "option.minHeight";
    internal const string OptionPadding = "option.padding";
    internal const string OptionRadius = "option.radius";
    internal const string OverlayMask = "overlay.mask";
    internal const string PaddingBase = "padding.base";
    internal const string PaddingLg = "padding.lg";
    internal const string PaddingMd = "padding.md";
    internal const string PaddingSm = "padding.sm";
    internal const string PaddingXl = "padding.xl";
    internal const string PaddingXs = "padding.xs";
    internal const string PaddingXxs = "padding.xxs";
    internal const string PaginationMargin = "pagination.margin";
    internal const string PopupPadding = "popup.padding";
    internal const string PrimaryBorder = "primary.border";
    internal const string PrimaryFill = "primary.fill";
    internal const string PrimarySolidForeground = "primary.solid.foreground";
    internal const string PrimaryTint = "primary.tint";
    internal const string RadiusLg = "radius.lg";
    internal const string RadiusMd = "radius.md";
    internal const string RadiusOuter = "radius.outer";
    internal const string RadiusSm = "radius.sm";
    internal const string RadiusXs = "radius.xs";
    internal const string RailBackground = "rail.background";
    internal const string ResizeHandleSize = "resizeHandle.size";
    internal const string ResizeHandleStroke = "resizeHandle.stroke";
    internal const string RightAddOnPadding = "rightAddOn.padding";
    internal const string RowBackground = "row.background";
    internal const string SectionRadius = "section.radius";
    internal const string ShadowLevel1 = "shadow.level1";
    internal const string ShadowLevel2 = "shadow.level2";
    internal const string ShadowLevel3 = "shadow.level3";
    internal const string ShadowWindow = "shadow.window";
    internal const string SmallSize = "small.size";
    internal const string SpinnerBackground = "spinner.background";
    internal const string SpinnerIcon = "spinner.icon";
    internal const string StatusError = "status.error";
    internal const string StatusInfo = "status.info";
    internal const string StatusSuccess = "status.success";
    internal const string StatusWarning = "status.warning";
    internal const string StrongWeight = "strong.weight";
    internal const string SubTitleFontSize = "subTitle.fontSize";
    internal const string TagBackground = "tag.background";
    internal const string TagFontSize = "tag.fontSize";
    internal const string TagForeground = "tag.foreground";
    internal const string TextFontSize = "text.fontSize";
    internal const string TextOnSolid = "text.onSolid";
    internal const string TextPadding = "text.padding";
    internal const string TextPlaceholder = "text.placeholder";
    internal const string TextPrimary = "text.primary";
    internal const string TextSecondary = "text.secondary";
    internal const string TextTertiary = "text.tertiary";
    internal const string TitleFontSize = "title.fontSize";
    internal const string TitleForeground = "title.foreground";
    internal const string TitleMargin = "title.margin";
    internal const string TrackBackground = "track.background";
    internal const string UncheckedBorder = "unchecked.border";
}

internal static class DesignStates
{
    internal const string ActiveCandidate = "activeCandidate";
    internal const string AutoWidthLarge = "CellWidth=null, SizeType=Large";
    internal const string AutoWidthMiddle = "CellWidth=null, SizeType=Middle";
    internal const string AutoWidthSmall = "CellWidth=null, SizeType=Small";
    internal const string CandidateSelected = "candidateSelected";
    internal const string Checked = "checked";
    internal const string CheckedHover = "checked.hover";
    internal const string Disabled = "disabled";
    internal const string Expanded = "expanded";
    internal const string Focused = "focused";
    internal const string HasDescription = "hasDescription";
    internal const string HasMessageAndDescription = "hasMessageAndDescription";
    internal const string Hover = "hover";
    internal const string Indeterminate = "indeterminate";
    internal const string KeyboardActive = "keyboard-active";
    internal const string NoDescription = "noDescription";
    internal const string PresetLarge = "IsCustomFontSize=False, SizeType=Large";
    internal const string PresetMiddle = "IsCustomFontSize=False, SizeType=Middle";
    internal const string PresetSmall = "IsCustomFontSize=False, SizeType=Small";
    internal const string Pressed = "pressed";
    internal const string Rest = "rest";
    internal const string Selected = "selected";
    internal const string SizeTypeLarge = "SizeType=Large";
    internal const string SizeTypeMiddle = "SizeType=Middle";
    internal const string SizeTypeSmall = "SizeType=Small";
    internal const string StandardHeader = "IsInnerMode=False";
    internal const string StyleVariantFilled = "StyleVariant=Filled";
    internal const string Unchecked = "unchecked";
    internal const string UncheckedHover = "unchecked.hover";
}

internal static class DesignParts
{
    internal const string Body = "body";
    internal const string BodyCell = "body.cell";
    internal const string BodyRow = "body.row";
    internal const string Cell = "cell";
    internal const string Close = "close";
    internal const string Content = "content";
    internal const string DecreaseButton = "decreaseButton";
    internal const string Description = "description";
    internal const string Extra = "extra";
    internal const string Footer = "footer";
    internal const string Header = "header";
    internal const string HeaderCell = "header.cell";
    internal const string HeaderWrapper = "header.wrapper";
    internal const string Icon = "icon";
    internal const string IncreaseButton = "increaseButton";
    internal const string Indicator = "indicator";
    internal const string Input = "input";
    internal const string Item = "item";
    internal const string ItemIcon = "itemIcon";
    internal const string Label = "label";
    internal const string PaginationRoot = "pagination.root";
    internal const string PopupListItem = "popup.listItem";
    internal const string PopupRoot = "popup.root";
    internal const string Rail = "rail";
    internal const string Section = "section";
    internal const string SubTitle = "subTitle";
    internal const string Title = "title";
    internal const string Track = "track";
}

// Conditions describe public selector suffixes. They do not expose private template routes.
internal static class DesignConditions
{
    internal const string Large = "[SizeType=Large]";
    internal const string Middle = "[SizeType=Middle]";
    internal const string Small = "[SizeType=Small]";
    internal const string PresetLarge = "[IsCustomFontSize=False]" + Large;
    internal const string PresetMiddle = "[IsCustomFontSize=False]" + Middle;
    internal const string PresetSmall = "[IsCustomFontSize=False]" + Small;
    internal const string Enabled = ":not(:disabled)";
    internal const string Disabled = ":disabled";
    internal const string Hover = ":pointerover";
    internal const string NoHover = ":not(:pointerover)";
    internal const string Pressed = ":pressed";
    internal const string NoPress = ":not(:pressed)";
    internal const string Selected = ":selected";
    internal const string Unselected = ":not(:selected)";
    internal const string Checked = ":checked";
    internal const string Unchecked = ":unchecked";
    internal const string HasDescription = ":has-description";
    internal const string NoDescription = ":not(:has-description)";
    internal const string HasMessageAndDescription = ":has-message" + HasDescription;
    internal const string HeaderPadding = ":not(:custom-header-padding)";
    internal const string ContentPadding = ":not(:custom-content-padding)";
    internal const string StandardHeader = "[IsInnerMode=False]";
    internal const string ItemRest = Unselected + Enabled + NoHover + NoPress;
    internal const string ItemHover = Unselected + Enabled + Hover + NoPress;
    internal const string ItemPressed = Unselected + Enabled + Pressed;
    internal const string HandleRest = Enabled + NoHover + NoPress;
    internal const string HandleHover = Enabled + Hover + NoPress;
    internal const string HandlePressed = Enabled + Pressed;
    internal const string IconOnlyLoading = ":icononly:loading";
    internal const string VisibleBadge = "[IsBadgeVisible=True]";
    internal const string Filled = "[StyleVariant=Filled]";
    internal const string NotFilled = ":not([StyleVariant=Filled])";
    internal const string UncheckedHover = ":not(:checked)" + Hover + Enabled;
    internal const string Indeterminate = ":indeterminate" + Enabled;
    internal const string CheckedEnabled = Checked + Enabled;

    // EffectiveColor and EffectiveVariant are internal. Only target explicit public choices.
    internal const string DefaultOutlined = "[Color=Default][Variant=Outlined][IsGhost=False]:not(:danger)" + Enabled;
    internal const string PrimarySolid = "[Color=Primary][Variant=Solid][IsGhost=False]:not(:danger)" + Enabled;
}

internal static class DesignSetters
{
    internal const string Background = "Background";
    internal const string BadgeBackground = "atom:CountBadgeIndicatorStyle.Background";
    internal const string BadgeForeground = "atom:CountBadgeIndicatorStyle.Foreground";
    internal const string BorderBrush = "BorderBrush";
    internal const string DotSize = "DotSize";
    internal const string FontSize = "FontSize";
    internal const string FontWeight = "FontWeight";
    internal const string Foreground = "Foreground";
    internal const string Height = "Height";
    internal const string IconBrush = "IconBrush";
    internal const string IndicatorSize = "IndicatorSize";
    internal const string Margin = "Margin";
    internal const string MinHeight = "MinHeight";
    internal const string NodeHoverBackground = "atom:TreeSelectPopupListItemStyle.NodeHoverBackground";
    internal const string NodeSelectedBackground = "atom:TreeSelectPopupListItemStyle.NodeSelectedBackground";
    internal const string NodeSelectedForeground = "atom:TreeSelectPopupListItemStyle.NodeSelectedForeground";
    internal const string Padding = "Padding";
    internal const string RadioInnerBackground = "atom:RadioButtonIconStyle.RadioInnerBackground";
    internal const string TextFontSize = "TextElement.FontSize";
    internal const string TristateMarkBrush = "atom:CheckBoxIconStyle.TristateMarkBrush";
    internal const string Width = "Width";
}

internal static class DesignUnits
{
    internal const string Dip = "DIP";
    internal const string Ratio = "ratio";
}
#endif
