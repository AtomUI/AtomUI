# AtomUI.Desktop.Controls

## Alert (AlertToken)

### close

| Token | Role | Unit |
| --- | --- | --- |
| CloseIconSize | close.iconSize | DIP |

### description

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| DescriptionLabelMargin | description.margin | hasMessageAndDescription | DIP | Margin | :has-message:has-description |

### icon

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| IconWithDescriptionMargin | icon.margin | hasDescription | DIP | Margin | :has-description |
| IconDefaultMargin | icon.margin | noDescription | DIP | Margin | :not(:has-description) |
| WithDescriptionIconSize | icon.size | hasDescription | DIP | Width | :has-description |
| DefaultIconSize | icon.size | noDescription | DIP | Width | :not(:has-description) |

## AutoCompleteSearchEdit (AutoCompleteSearchEditToken)

### popup.listItem

| Token | Role | State | Unit | Setter | Style state |
| --- | --- | --- | --- | --- | --- |
| OptionColor | option.foreground | rest |  | Foreground | Rest |
| OptionSelectedColor | option.foreground | selected |  | Foreground | Selected |
| OptionMargin | option.margin |  | DIP |  |  |
| OptionHeight | option.minHeight |  | DIP |  |  |
| OptionBorderRadius | option.radius |  | DIP |  |  |

### popup.root

| Token | Role | Unit |
| --- | --- | --- |
| PopupContentPadding | popup.padding | DIP |

## AutoCompleteTextArea (AutoCompleteTextAreaToken)

### popup.listItem

| Token | Role | State | Unit | Setter | Style state |
| --- | --- | --- | --- | --- | --- |
| OptionColor | option.foreground | rest |  | Foreground | Rest |
| OptionSelectedColor | option.foreground | selected |  | Foreground | Selected |
| OptionMargin | option.margin |  | DIP |  |  |
| OptionHeight | option.minHeight |  | DIP |  |  |
| OptionBorderRadius | option.radius |  | DIP |  |  |

### popup.root

| Token | Role | Unit |
| --- | --- | --- |
| PopupContentPadding | popup.padding | DIP |

## AutoComplete (AutoCompleteToken)

### popup.listItem

| Token | Role | State | Unit | Setter | Style state |
| --- | --- | --- | --- | --- | --- |
| OptionColor | option.foreground | rest |  | Foreground | Rest |
| OptionSelectedColor | option.foreground | selected |  | Foreground | Selected |
| OptionMargin | option.margin |  | DIP |  |  |
| OptionHeight | option.minHeight |  | DIP |  |  |
| OptionBorderRadius | option.radius |  | DIP |  |  |

### popup.root

| Token | Role | Unit |
| --- | --- | --- |
| PopupContentPadding | popup.padding | DIP |

## Breadcrumb (BreadcrumbToken)

### item

| Token | Role | Unit |
| --- | --- | --- |
| BreadcrumbItemContentPadding | item.padding | DIP |

### separator

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| SeparatorColor | separator.foreground | multiple |  | Foreground | :not(:empty):not(:singleitem) |
| SeparatorMargin | separator.margin | multiple | DIP | Margin | :not(:empty):not(:singleitem) |

## ButtonSpinner (ButtonSpinnerToken)

### actions

| Token | Role | State | Setter | Owner condition |
| --- | --- | --- | --- | --- |
| FilledHandleBg | handle.background | filled | Background | [IsButtonSpinnerVisible=True][StyleVariant=Filled]:not(:disabled) |
| HandleBg | handle.background | rest | Background | [IsButtonSpinnerVisible=True]:not([StyleVariant=Filled]):not(:disabled) |

### decreaseButton

| Token | Role | State | Unit | Setter | Part condition |
| --- | --- | --- | --- | --- | --- |
| HandleHoverColor | glyph.foreground | hover |  | IconBrush | :not(:disabled):pointerover:not(:pressed) |
| HandlePressedColor | glyph.foreground | pressed |  | IconBrush | :not(:disabled):pressed |
| HandleIconColor | glyph.foreground | rest |  | IconBrush | :not(:disabled):not(:pointerover):not(:pressed) |
| HandleIconSize | glyph.size |  | DIP |  |  |
| HandleHoverBg | handle.background | hover |  | Background | :not(:disabled):pointerover:not(:pressed) |
| HandleActiveBg | handle.background | pressed |  | Background | :not(:disabled):pressed |

### increaseButton

| Token | Role | State | Unit | Setter | Part condition |
| --- | --- | --- | --- | --- | --- |
| HandleHoverColor | glyph.foreground | hover |  | IconBrush | :not(:disabled):pointerover:not(:pressed) |
| HandlePressedColor | glyph.foreground | pressed |  | IconBrush | :not(:disabled):pressed |
| HandleIconColor | glyph.foreground | rest |  | IconBrush | :not(:disabled):not(:pointerover):not(:pressed) |
| HandleIconSize | glyph.size |  | DIP |  |  |
| HandleHoverBg | handle.background | hover |  | Background | :not(:disabled):pointerover:not(:pressed) |
| HandleActiveBg | handle.background | pressed |  | Background | :not(:disabled):pressed |

## Button (ButtonToken)

| Token | Role | State | Unit | When true | When false |
| --- | --- | --- | --- | --- | --- |
| DisabledOpacity | button.opacity | disabled | ratio | DisabledByOpacity |  |
| PressMoves | button.pressMoves | pressed |  | PressMoves |  |
| DefaultHoverBg | default.outlined.background | hover |  |  |  |
| DefaultActiveBg | default.outlined.background | pressed |  |  | PressMoves |
| DefaultBg | default.outlined.background | rest |  |  |  |
| DefaultBorderColorDisabled | default.outlined.border | disabled |  |  | DisabledByOpacity |
| DefaultHoverBorderColor | default.outlined.border | hover |  |  |  |
| DefaultActiveBorderColor | default.outlined.border | pressed |  |  | PressMoves |
| DefaultBorderColor | default.outlined.border | rest |  |  |  |

### content

| Token | Role | State | Unit | Setter | Owner condition | When false |
| --- | --- | --- | --- | --- | --- | --- |
| DefaultHoverColor | default.outlined.foreground | hover |  | Foreground | [Color=Default][Variant=Outlined][IsGhost=False]:not(:danger):not(:disabled):pointerover:not(:pressed) |  |
| DefaultActiveColor | default.outlined.foreground | pressed |  | Foreground | [Color=Default][Variant=Outlined][IsGhost=False]:not(:danger):not(:disabled):pressed | PressMoves |
| DefaultColor | default.outlined.foreground | rest |  | Foreground | [Color=Default][Variant=Outlined][IsGhost=False]:not(:danger):not(:disabled):not(:pointerover):not(:pressed) |  |
| PrimaryHoverColor | primary.solid.foreground | hover |  | Foreground | [Color=Primary][Variant=Solid][IsGhost=False]:not(:danger):not(:disabled):pointerover:not(:pressed) |  |
| PrimaryActiveColor | primary.solid.foreground | pressed |  | Foreground | [Color=Primary][Variant=Solid][IsGhost=False]:not(:danger):not(:disabled):pressed | PressMoves |
| PrimaryColor | primary.solid.foreground | rest |  | Foreground | [Color=Primary][Variant=Solid][IsGhost=False]:not(:danger):not(:disabled):not(:pointerover):not(:pressed) |  |
| ContentFontSizeLG | text.fontSize | SizeType=Large | DIP | FontSize | [SizeType=Large] |  |
| ContentFontSize | text.fontSize | SizeType=Middle | DIP | FontSize | [SizeType=Middle] |  |
| ContentFontSizeSM | text.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |  |

### icon

| Token | Role | State | Unit | Setter | Paired setter | Owner condition |
| --- | --- | --- | --- | --- | --- | --- |
| OnlyIconSizeLG | iconOnly.loading.size | SizeType=Large | DIP | Width | Height | :icononly:loading[SizeType=Large] |
| OnlyIconSize | iconOnly.loading.size | SizeType=Middle | DIP | Width | Height | :icononly:loading[SizeType=Middle] |
| OnlyIconSizeSM | iconOnly.loading.size | SizeType=Small | DIP | Width | Height | :icononly:loading[SizeType=Small] |

## Card (CardToken)

### actions

| Token | Role | State | Setter | Part condition |
| --- | --- | --- | --- | --- |
| ActionsBg | actions.background | visible | Background | [IsVisible=True] |

### body

| Token | Role | State | Unit |
| --- | --- | --- | --- |
| BodyPaddingLG | body.padding | regularContent.SizeType=Large | DIP |
| BodyPadding | body.padding | regularContent.SizeType=Middle | DIP |
| BodyPaddingSM | body.padding | regularContent.SizeType=Small | DIP |

### extra

| Token | Role |
| --- | --- |
| ExtraColor | extra.foreground |

### header

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| HeaderBg | header.background | IsInnerMode=False |  | Background | [IsInnerMode=False] |
| HeaderFontSizeLG | header.fontSize | SizeType=Large | DIP | TextElement.FontSize | [SizeType=Large] |
| HeaderFontSize | header.fontSize | SizeType=Middle | DIP | TextElement.FontSize | [SizeType=Middle] |
| HeaderFontSizeSM | header.fontSize | SizeType=Small | DIP | TextElement.FontSize | [SizeType=Small] |
| HeaderHeightLG | header.minHeight | SizeType=Large | DIP | MinHeight | [SizeType=Large] |
| HeaderHeight | header.minHeight | SizeType=Middle | DIP | MinHeight | [SizeType=Middle] |
| HeaderHeightSM | header.minHeight | SizeType=Small | DIP | MinHeight | [SizeType=Small] |
| HeaderPaddingLG | header.padding | SizeType=Large | DIP | Padding | [SizeType=Large] |
| HeaderPadding | header.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle] |
| HeaderPaddingSM | header.padding | SizeType=Small | DIP | Padding | [SizeType=Small] |

## Cascader (CascaderToken)

### input

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| InputFontSizeSM | text.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |

### item

| Token | Role | State | Unit | Setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- | --- |
| FilledMultipleItemBg | tag.background | StyleVariant=Filled |  | Background | [StyleVariant=Filled] | :not(:disabled) |
| MultipleItemBg | tag.background | rest |  | Background | :not([StyleVariant=Filled]) | :not(:disabled) |
| OptionFontSize | tag.fontSize |  | DIP |  |  |  |
| MultipleItemColorDisabled | tag.foreground | disabled |  | Foreground |  | :disabled |

### popup.listItem

| Token | Role | State | Unit | Setter | Style state |
| --- | --- | --- | --- | --- | --- |
| OptionHoverBg | option.background | candidateSelected |  | Background | Candidate |
| OptionSelectedBg | option.background | expanded |  | Background | Expanded |
| OptionSelectedFontWeight | option.fontWeight | expanded |  | FontWeight | Expanded |
| OptionSelectedColor | option.foreground | expanded |  | Foreground | Expanded |
| OptionMargin | option.margin |  | DIP |  |  |
| HeaderHeight | option.minHeight |  | DIP |  |  |
| OptionPadding | option.padding |  | DIP |  |  |

## CheckBox (CheckBoxToken)

### icon

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| CheckIndicatorSize | indicator.size |  | DIP |  |  |
| IndicatorTristateMarkColor | mark.foreground | indeterminate |  | atom:CheckBoxIconStyle.TristateMarkBrush | :indeterminate:not(:disabled) |
| IndicatorHoverBorderColor | unchecked.border | hover |  | BorderBrush | :not(:checked):pointerover:not(:disabled) |

### label

| Token | Role | Unit |
| --- | --- | --- |
| TextMargin | label.margin | DIP |

## ComboBox (ComboBoxToken)

### indicator

| Token | Role | State | Setter | Part condition |
| --- | --- | --- | --- | --- |
| HandleHoverColor | indicator.foreground | hover | IconBrush | :pointerover:not(:pressed):not(:disabled) |

### popup.listItem

| Token | Role | State | Unit | Setter | Part condition | Style state |
| --- | --- | --- | --- | --- | --- | --- |
| ItemHoverBgColor | option.background | candidateSelected |  | Background |  | Candidate |
| ItemBgColor | option.background | rest |  | Background |  | Rest |
| ItemSelectedBgColor | option.background | selected |  | Background | :selected |  |
| ItemHoverColor | option.foreground | candidateSelected |  | Foreground |  | Candidate |
| ItemDisabledColor | option.foreground | disabled |  | Foreground | :disabled |  |
| ItemColor | option.foreground | rest |  | Foreground |  | Rest |
| ItemSelectedColor | option.foreground | selected |  | Foreground | :selected:not(:disabled) |  |
| ItemPadding | option.padding |  | DIP |  |  |  |

### popup.root

| Token | Role | Unit |
| --- | --- | --- |
| PopupContentPadding | popup.padding | DIP |

## CountBadge (CountBadgeToken)

### indicator

| Role | State | Setter | Owner condition | Style state |
| --- | --- | --- | --- | --- |
| IndicatorSurface.background | rest | atom:CountBadgeIndicatorStyle.Background | [IsBadgeVisible=True] | Surface |
| IndicatorSurface.foreground | rest | atom:CountBadgeIndicatorStyle.Foreground | [IsBadgeVisible=True] | Label |

## Expander (ExpanderToken)

### body

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| ContentPaddingLG | body.padding | SizeType=Large | DIP | Padding | [SizeType=Large]:not(:custom-content-padding) |
| ContentPadding | body.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle]:not(:custom-content-padding) |
| ContentPaddingSM | body.padding | SizeType=Small | DIP | Padding | [SizeType=Small]:not(:custom-content-padding) |

### header

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| HeaderFontWeight | header.fontWeight |  |  |  |  |
| HeaderPaddingLG | header.padding | SizeType=Large | DIP | Padding | [SizeType=Large]:not(:custom-header-padding) |
| HeaderPadding | header.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle]:not(:custom-header-padding) |
| HeaderPaddingSM | header.padding | SizeType=Small | DIP | Padding | [SizeType=Small]:not(:custom-header-padding) |

### icon

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| RightExpandButtonHMargin | icon.margin | ExpandIconPosition=End | DIP | Margin | [ExpandIconPosition=End]:not(:custom-header-padding) |
| LeftExpandButtonHMargin | icon.margin | ExpandIconPosition=Start | DIP | Margin | [ExpandIconPosition=Start]:not(:custom-header-padding) |

### title

| Token | Role |
| --- | --- |
| HeaderColor | title.foreground |

## LineEdit (LineEditToken)

### input

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| InputFontSizeLG | text.fontSize | IsCustomFontSize=False, SizeType=Large | DIP | TextElement.FontSize | [IsCustomFontSize=False][SizeType=Large] |
| InputFontSize | text.fontSize | IsCustomFontSize=False, SizeType=Middle | DIP | TextElement.FontSize | [IsCustomFontSize=False][SizeType=Middle] |
| InputFontSizeSM | text.fontSize | IsCustomFontSize=False, SizeType=Small | DIP | TextElement.FontSize | [IsCustomFontSize=False][SizeType=Small] |

## ListBox (ListBoxToken)

### item

| Token | Role | State | Unit | Setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- | --- |
| ItemHoverBgColor | item.background | hover |  | Background |  | :not(:selected):not(:disabled):pointerover |
| ItemSelectedBgColor | item.background | selected |  | Background |  | :selected:not(:disabled) |
| ItemPaddingLG | item.padding | SizeType=Large | DIP | Padding | [SizeType=Large] |  |
| ItemPadding | item.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle] |  |
| ItemPaddingSM | item.padding | SizeType=Small | DIP | Padding | [SizeType=Small] |  |

## ListView (ListViewToken)

### groupHeader

| Token | Role |
| --- | --- |
| GroupHeaderColor | group.foreground |

### item

| Token | Role | State | Setter | Part condition |
| --- | --- | --- | --- | --- |
| ItemHoverBgColor | item.background | hover | Background | [IsSelected=False]:pointerover:not(:disabled) |
| ItemSelectedBgColor | item.background | selected | Background | [IsSelected=True]:not(:disabled) |

## Mentions (MentionsToken)

### popup.listItem

| Token | Role | State | Setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- |
| OptionSelectedColor | option.foreground | selected | Foreground | :candidateopen:not(:disabled) | [IsSelected=True][IsEnabled=True] |

### popup.root

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| PopupContentPadding | popup.padding | open | DIP | Padding | :candidateopen |

## NumericUpDown (NumericUpDownToken)

| Token | Role | State |
| --- | --- | --- |
| HandleActiveBg | spinner.background | pressed |
| HandleHoverColor | spinner.icon | hover |

### input

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| InputFontSizeSM | text.fontSize | IsCustomFontSize=False, SizeType=Small | DIP | FontSize | [IsCustomFontSize=False][SizeType=Small] |

## OtpLineEdit (OtpLineEditToken)

### cell

| Token | Role | State | Unit | Setter | Owner condition | Style state |
| --- | --- | --- | --- | --- | --- | --- |
| CellWidthLG | cell.width | CellWidth=null, SizeType=Large | DIP | Width | [SizeType=Large] | AutomaticWidth |
| CellWidth | cell.width | CellWidth=null, SizeType=Middle | DIP | Width | [SizeType=Middle] | AutomaticWidth |
| CellWidthSM | cell.width | CellWidth=null, SizeType=Small | DIP | Width | [SizeType=Small] | AutomaticWidth |

## Pagination (PaginationToken)

### item

| Token | Role | State |
| --- | --- | --- |
| ItemActiveBg | page.background | pageIndicator.selected |
| ItemActiveBgDisabled | page.background | pageIndicator.selected.disabled |

## ProgressBar (ProgressBarToken)

### rail

| Token | Role |
| --- | --- |
| RemainingColor | rail.background |

### track

| Token | Role |
| --- | --- |
| DefaultColor | track.background |

## RadioButton (RadioButtonToken)

### icon

| Role | State | Setter | Owner condition |
| --- | --- | --- | --- |
| CheckedIndicator.background | rest | Background | :checked:not(:disabled) |
| CheckedIndicator.foreground | rest | atom:RadioButtonIconStyle.RadioInnerBackground | :checked:not(:disabled) |

## Result (ResultToken)

### body

| Token | Role | Unit |
| --- | --- | --- |
| ContentMargin | body.margin | DIP |
| ContentPadding | body.padding | DIP |

### extra

| Token | Role | Unit |
| --- | --- | --- |
| ExtraMargin | extra.margin | DIP |

### icon

| Token | Role | Unit |
| --- | --- | --- |
| StatusImageMargin | icon.margin | DIP |

### subTitle

| Token | Role | Unit |
| --- | --- | --- |
| SubHeaderFontSize | subTitle.fontSize | DIP |

### title

| Token | Role | Unit |
| --- | --- | --- |
| HeaderFontSize | title.fontSize | DIP |
| HeaderMargin | title.margin | DIP |

## SearchEdit (SearchEditToken)

### input

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| InputFontSizeSM | text.fontSize | IsCustomFontSize=False, SizeType=Small | DIP | TextElement.FontSize | [IsCustomFontSize=False][SizeType=Small] |

## Segmented (SegmentedToken)

### item

| Token | Role | State | Setter | Part condition |
| --- | --- | --- | --- | --- |
| ItemHoverBg | item.background | hover | Background | :not(:selected):not(:disabled):pointerover:not(:pressed) |
| ItemActiveBg | item.background | pressed | Background | :not(:selected):not(:disabled):pressed |
| ItemHoverColor | item.foreground | hover | Foreground | :not(:selected):not(:disabled):pointerover:not(:pressed) |
| ItemSelectedColor | item.foreground | pressed | Foreground | :not(:selected):not(:disabled):pressed |
| ItemColor | item.foreground | rest | Foreground | :not(:selected):not(:disabled):not(:pointerover):not(:pressed) |
| ItemSelectedColor | item.foreground | selected | Foreground | :selected:not(:disabled) |

### label

| Token | Role | State | Unit |
| --- | --- | --- | --- |
| SegmentedItemContentMargin | label.margin | item.hasIcon | DIP |

## Select (SelectToken)

### input

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| InputFontSizeSM | text.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |

### item

| Token | Role | State | Unit | Setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- | --- |
| FilledMultipleItemBg | tag.background | StyleVariant=Filled |  | Background | [StyleVariant=Filled] | :not(:disabled) |
| MultipleItemBg | tag.background | rest |  | Background | :not([StyleVariant=Filled]) | :not(:disabled) |
| OptionFontSize | tag.fontSize |  | DIP |  |  |  |
| MultipleItemColorDisabled | tag.foreground | disabled |  | Foreground |  | :disabled |

### popup.listItem

| Token | Role | State | Unit | Setter | Style state |
| --- | --- | --- | --- | --- | --- |
| OptionActiveBg | option.background | activeCandidate |  | Background | ActiveCandidate |
| OptionSelectedBg | option.background | selected |  | Background | Selected |
| OptionFontSize | option.fontSize |  | DIP |  |  |
| OptionSelectedFontWeight | option.fontWeight | selected |  | FontWeight | Selected |
| OptionSelectedColor | option.foreground | selected |  | Foreground | Selected |
| OptionHeight | option.minHeight |  | DIP |  |  |
| OptionPadding | option.padding |  | DIP |  |  |
| OptionBorderRadius | option.radius |  | DIP |  |  |

### popup.root

| Token | Role | Unit |
| --- | --- | --- |
| PopupContentPadding | popup.padding | DIP |

## Separator (SeparatorToken)

### content

| Token | Role | State | Setter | Owner condition |
| --- | --- | --- | --- | --- |
| TitleFontWeight | title.fontWeight | horizontal.title | FontWeight | [Orientation=Horizontal]:has-title[IsPlain=False] |

## SimplePagination (SimplePaginationToken)

### item

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| ItemSizeSM | page.size | SizeType=Small | DIP | Height | [SizeType=Small] |
| ItemSize | page.size | SizeType=Middle | DIP | Height | [SizeType=Middle] |

## Slider (SliderToken)

### handle

| Token | Role | State | Setter | Part condition |
| --- | --- | --- | --- | --- |
| ThumbBg | handle.background |  |  |  |
| ThumbCircleBorderColorDisabled | handle.border | disabled | BorderBrush | :disabled |
| ThumbCircleBorderActiveColor | handle.border | hover | BorderBrush | :pointerover:not(:disabled) |

### rail

| Token | Role | State | Setter | Owner condition |
| --- | --- | --- | --- | --- |
| RailHoverBg | rail.background | hover | Background | :pointerover |
| RailBg | rail.background | rest | Background | :not(:pointerover) |

### track

| Token | Role | State | Setter | Owner condition |
| --- | --- | --- | --- | --- |
| TrackBgDisabled | track.background | disabled | Background | :disabled |
| TrackHoverBg | track.background | hover | Background | :not(:disabled):pointerover |
| TrackBg | track.background | rest | Background | :not(:disabled):not(:pointerover) |

## Spin (SpinToken)

### indicator

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| DotSizeLG | dot.size | SizeType=Large | DIP | DotSize | [SizeType=Large] |
| DotSize | dot.size | SizeType=Middle | DIP | DotSize | [SizeType=Middle] |
| DotSizeSM | dot.size | SizeType=Small | DIP | DotSize | [SizeType=Small] |
| IndicatorSizeLG | indicator.size | SizeType=Large | DIP | IndicatorSize | [SizeType=Large] |
| IndicatorSize | indicator.size | SizeType=Middle | DIP | IndicatorSize | [SizeType=Middle] |
| IndicatorSizeSM | indicator.size | SizeType=Small | DIP | IndicatorSize | [SizeType=Small] |

## Steps (StepsToken)

### itemIcon

| Role | State | Setter | Style state |
| --- | --- | --- | --- |
| ProcessIndicator.background | hover | Background | ProcessHover |
| ProcessIndicator.background | rest | Background | Process |
| ProcessIndicator.foreground | hover | Foreground | ProcessHover |
| ProcessIndicator.foreground | rest | Foreground | Process |

## Tag (TagToken)

### close

| Token | Role | State | Unit | Setter | Paired setter | Owner condition |
| --- | --- | --- | --- | --- | --- | --- |
| TagCloseIconSize | close.iconSize | closable | DIP | IconWidth | IconHeight | [IsClosable=True] |

### content

| Token | Role | Unit |
| --- | --- | --- |
| TagFontSize | text.fontSize | DIP |
| TagFontWeight | text.fontWeight |  |

### icon

| Token | Role | State | Unit | Setter | Paired setter | Part condition |
| --- | --- | --- | --- | --- | --- | --- |
| TagIconSize | icon.size | visible | DIP | Width | Height | [IsVisible=True] |

## TextArea (TextAreaToken)

| Token | Role | State | Unit |
| --- | --- | --- | --- |
| ResizeHandleSize | resizeHandle.size |  | DIP |
| ResizeIndicatorLineColor | resizeHandle.stroke |  |  |
| RightAddOnPaddingLG | rightAddOn.padding | SizeType=Large | DIP |
| RightAddOnPadding | rightAddOn.padding | SizeType=Middle | DIP |
| RightAddOnPaddingSM | rightAddOn.padding | SizeType=Small | DIP |

## TextBox (TextBoxToken)

| Token | Role | State | Unit |
| --- | --- | --- | --- |
| ContentPaddingLG | text.padding | SizeType=Large | DIP |
| ContentPadding | text.padding | SizeType=Middle | DIP |
| ContentPaddingSM | text.padding | SizeType=Small | DIP |

## ToggleSwitch (ToggleSwitchToken)

### content

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| ExtraInfoFontSizeSM | text.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |

### indicator

| Token | Role | State | Setter | Owner condition |
| --- | --- | --- | --- | --- |
| HandleCheckedBg | handle.background | checked | Background | :checked:not(:pointerover) |
| HandleCheckedHoverBg | handle.background | checked.hover | Background | :checked:pointerover:not(:disabled) |
| HandleBg | handle.background | unchecked | Background | :unchecked:not(:pointerover) |
| HandleHoverBg | handle.background | unchecked.hover | Background | :unchecked:pointerover:not(:disabled) |

## TreeSelect (TreeSelectToken)

### input

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| InputFontSizeSM | text.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |

### item

| Token | Role | State | Unit | Setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- | --- |
| FilledMultipleItemBg | tag.background | StyleVariant=Filled |  | Background | [StyleVariant=Filled] | :not(:disabled) |
| MultipleItemBg | tag.background | rest |  | Background | :not([StyleVariant=Filled]) | :not(:disabled) |
| OptionFontSize | tag.fontSize |  | DIP |  |  |  |
| MultipleItemColorDisabled | tag.foreground | disabled |  | Foreground |  | :disabled |

### popup.listItem

| Token | Role | State | Unit | Setter | Style state |
| --- | --- | --- | --- | --- | --- |
| NodeHoverBg | option.background | hover |  | atom:TreeSelectPopupListItemStyle.NodeHoverBackground | Hover |
| NodeHoverBg | option.background | keyboard-active |  | atom:TreeSelectPopupListItemStyle.NodeHoverBackground | KeyboardActive |
| NodeSelectedBg | option.background | selected |  | atom:TreeSelectPopupListItemStyle.NodeSelectedBackground | Selected |
| NodeSelectedColor | option.foreground | selected |  | atom:TreeSelectPopupListItemStyle.NodeSelectedForeground | Selected |
| HeaderHeight | option.headerHeight |  | DIP |  |  |
| TreeItemHeaderMargin | option.headerMargin |  | DIP |  |  |
| TreeItemHeaderPadding | option.headerPadding |  | DIP |  |  |
| TreeItemMargin | option.margin |  | DIP |  |  |

### popup.root

| Token | Role | Unit |
| --- | --- | --- |
| PopupContentPadding | popup.padding | DIP |

## TreeView (TreeViewToken)

### item

| Token | Role | State | Unit |
| --- | --- | --- | --- |
| TreeItemMargin | node.headerMargin |  | DIP |
| NodeSelectedBg | node.background | selectable.selected |  |
