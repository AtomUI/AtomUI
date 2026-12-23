# AtomUI Gallery 示例页逐项验收

[实施计划](../plans/2026-12-23-gallery-showcase.md) · [原台账](2026-12-21-gallery-v1.md)

## 范围与读法

**桌面示例页迁移完成。** 7 个批次共 92 个视图，四组语言与主题组合共 368 次逐页通过，另有 877/877 个示例通过窄窗逐卡检查。按后续反馈保留中性灰预览底色，移除统一装饰渐变。

以已验收的 Button 为标杆，基线 `c309d1229`。按实际注册的 80 条组件路由和 12 个独立子视图清点。子视图用父路由的数据上下文分别挂载，在同一产品窗口里走完整测试，不增加导航入口，不把子视图声明数当成独立产品用法数。

M01 9/9 页（68 例）、M02 6/6 页（49 例）、M03 10/10 页（122 例）、M04 22/22 页（263 例）、M05 31/31 页（265 例）、M06 11/11 页（94 例）、M07 3/3 页（16 例）。

- **实窗组合**　英为 Ant Design 浅色 en-US，简为 Ant Design 深色 zh-CN，葡为 PrimeNG.Aura 浅色 pt-BR，繁为 Shadcn.Vega 深色 zh-TW。窗口依次为 1242 × 718、1242 × 718、726 × 718、1040 × 718 DIP。单元格中出现相应字样表示该页该组合的脚本通过，未列出的排列组合不计入覆盖。
- **滚动和延迟**　90 页在英文常规窗口测量首屏稳定后的已实例化数，共 229 项。逐段滚动，等待延迟布局稳定，检查末卡完整进入并在底部三个位置命中原卡，回到页首。表中箭头记录实测装载数。所有页面合计 877 个卡片声明。初批配置为 1，后续每批 2，视口缓冲 24 DIP。视口内的追加装载也计入首屏。
- **逐卡**　另开一轮 520 × 620 的窄窗，逐项定位、检查实体、卡片和预览的边界，截图对照标题前景色。高首卡额外滚到说明区取证。分子为命中标题像素的项数，分母为直接声明数。这个检查不代替逐一操作每个演示内部的所有分支。
- **共用动作**　90 个面板均测浏览与专注、换项、返回、源码键命中、首卡放大与关闭、原实例保留、正文滚动宿主宽度与窄窗布局。68 页另测语义页签首次打开及返回，数字表示声明的预览数。调色板和图标使用原有场景开关，单测载入和切换，表内不计卡片数。

## M01 · General

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [Palette](../../../controlgallery/AtomUIGallery/ShowCases/General/Palette/Views/PaletteShowCase.axaml) | 0 | 专用场景 | 英 简 葡 繁 | — | — | 两种色板切换 |
| [Icon](../../../controlgallery/AtomUIGallery/ShowCases/General/Icon/Views/IconShowCase.axaml) | 0 | 专用场景 | 英 简 葡 繁 | — | — | 三种风格切换 |
| [Button](../../../controlgallery/AtomUIGallery/ShowCases/General/Button/Views/ButtonShowCase.axaml) | 13 | 标杆回归 | 英 简 葡 繁 | 3 → 13 | 13/13 | 语义预览 1、分栏、目录跳转、源码抽屉、快速切换 |
| [FloatButton](../../../controlgallery/AtomUIGallery/ShowCases/General/FloatButton/Views/FloatButtonShowCase.axaml) | 14 | 共用阅读器 | 英 简 葡 繁 | 3 → 14 | 14/14 | 语义预览 3 |
| [SplitButton](../../../controlgallery/AtomUIGallery/ShowCases/General/SplitButton/Views/SplitButtonShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 3 → 7 | 7/7 | 语义预览 1 |
| [Separator](../../../controlgallery/AtomUIGallery/ShowCases/General/Separator/Views/SeparatorShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 3 → 7 | 7/7 | 语义预览 1 |
| [TextBlock](../../../controlgallery/AtomUIGallery/ShowCases/General/TextBlock/Views/TextBlockShowCase.axaml) | 12 | 共用阅读器 | 英 简 葡 繁 | 3 → 12 | 12/12 | 语义预览 1 |
| [CustomizeTheme](../../../controlgallery/AtomUIGallery/ShowCases/General/CustomizeTheme/Views/CustomizeThemeShowCase.axaml) | 5 | 共用阅读器 | 英 简 葡 繁 | 2 → 5 | 5/5 | 浏览、专注、源码和放大 |
| [Window](../../../controlgallery/AtomUIGallery/ShowCases/General/Window/Views/WindowShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 3 → 10 | 10/10 | 浏览、专注、源码和放大 |

## M02 · Layout

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [AdaptiveLayout](../../../controlgallery/AtomUIGallery/ShowCases/Layout/AdaptiveLayout/Views/AdaptiveLayoutShowCase.axaml) | 2 | 共用阅读器 | 英 简 葡 繁 | 2 → 2 | 2/2 | 浏览、专注、源码和放大 |
| [FlexPanel](../../../controlgallery/AtomUIGallery/ShowCases/Layout/FlexPanel/Views/FlexPanelShowCase.axaml) | 11 | 共用阅读器 | 英 简 葡 繁 | 2 → 11 | 11/11 | 分段选项局部滚动 |
| [Grid](../../../controlgallery/AtomUIGallery/ShowCases/Layout/Grid/Views/GridShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 2 → 9 | 9/9 | 浏览、专注、源码和放大 |
| [Space](../../../controlgallery/AtomUIGallery/ShowCases/Layout/Space/Views/SpaceShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 3 → 10 | 10/10 | 语义预览 1、常规预览、宽窗首开 |
| [Splitter](../../../controlgallery/AtomUIGallery/ShowCases/Layout/Splitter/Views/SplitterShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 2 → 10 | 10/10 | 语义预览 1、矮窗放大与 Esc |
| [Masonry](../../../controlgallery/AtomUIGallery/ShowCases/Layout/Masonry/Views/MasonryShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 1 → 7 | 7/7 | 语义预览 1、等异步布局稳定再测末项 |

## M03 · Navigation

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [Breadcrumb](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/Breadcrumb/Views/BreadcrumbShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 2 → 7 | 7/7 | 语义预览 1 |
| [ButtonSpinner](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/ButtonSpinner/Views/ButtonSpinnerShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 4 → 9 | 9/9 | 语义预览 1、首卡与专注区灰底实测 |
| [ComboBox](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/ComboBox/Views/ComboBoxShowCase.axaml) | 13 | 共用阅读器 | 英 简 葡 繁 | 3 → 13 | 13/13 | 语义预览 1、展开与第 4 项选择保留 |
| [DropdownButton](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/DropdownButton/Views/DropdownButtonShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 3 → 6 | 6/6 | 语义预览 1 |
| [Menu](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/Menu/Views/MenuShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 3 → 9 | 9/9 | 语义预览 1 |
| [Pagination](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/Pagination/Views/PaginationShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 2 → 10 | 10/10 | 语义预览 2、完整页码与跳转控件 |
| [Nav](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/Nav/Views/NavShowCase.axaml) | 16 | 共用阅读器 | 英 简 葡 繁 | 2 → 16 | 16/16 | 语义预览 3、横向导航局部滚动 |
| [Steps](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/Steps/Views/StepsShowCase.axaml) | 17 | 共用阅读器 | 英 简 葡 繁 | 3 → 17 | 17/17 | 语义预览 1、17 项目录末行可见 |
| [TabControl](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/TabControl/Views/TabControlShowCase.axaml) | 18 | 共用阅读器 | 英 简 葡 繁 | 3 → 18 | 18/18 | 语义预览 3 |
| [TabStrip](../../../controlgallery/AtomUIGallery/ShowCases/Navigation/TabStrip/Views/TabStripShowCase.axaml) | 17 | 共用阅读器 | 英 简 葡 繁 | 2 → 17 | 17/17 | 语义预览 3 |

## M04 · DataEntry

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [AutoComplete](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/AutoComplete/Views/AutoCompleteShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 3 → 10 | 10/10 | 语义预览 1 |
| [Cascader](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Cascader/Views/CascaderShowCase.axaml) | 23 | 共用阅读器 | 英 简 葡 繁 | 3 → 23 | 23/23 | 语义预览 1、双列绑定区换行 |
| [CheckBox](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/CheckBox/Views/CheckBoxShowCase.axaml) | 8 | 共用阅读器 | 英 简 葡 繁 | 4 → 8 | 8/8 | 语义预览 1 |
| [ColorPicker](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/ColorPicker/Views/ColorPickerShowCase.axaml) | 15 | 共用阅读器 | 英 简 葡 繁 | 3 → 15 | 15/15 | 语义预览 1、分轨卡标题与说明 |
| [DatePicker](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/DatePicker/Views/DatePickerShowCase.axaml) | 15 | 共用阅读器 | 英 简 葡 繁 | 2 → 15 | 15/15 | 语义预览 1 |
| [TimePicker](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/TimePicker/Views/TimePickerShowCase.axaml) | 16 | 共用阅读器 | 英 简 葡 繁 | 2 → 16 | 16/16 | 语义预览 1 |
| [Form](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Form/Views/FormShowCase.axaml) | 21 | 共用阅读器 | 英 简 葡 繁 | 2 → 21 | 21/21 | 语义预览 1、窄窗字段收缩 |
| [LineEdit / LineEditBasic](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditBasicShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 3 → 7 | 7/7 | 浏览、专注、源码和放大 |
| [LineEdit / LineEditSearch](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditSearchShowCase.axaml) | 3 | 共用阅读器 | 英 简 葡 繁 | 1 → 3 | 3/3 | 浏览、专注、源码和放大 |
| [LineEdit](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditShowCase.axaml) | 22 | 共用阅读器 | 英 简 葡 繁 | 3 → 22 | 22/22 | 语义预览 5、第 3 卡键入后专注，内容保留 |
| [LineEdit / LineEditState](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditStateShowCase.axaml) | 2 | 共用阅读器 | 英 简 葡 繁 | 1 → 2 | 2/2 | 浏览、专注、源码和放大 |
| [LineEdit / LineEditTextArea](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/LineEdit/Views/LineEditTextAreaShowCase.axaml) | 4 | 共用阅读器 | 英 简 葡 繁 | 1 → 4 | 4/4 | 浏览、专注、源码和放大 |
| [Mentions](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Mentions/Views/MentionsShowCase.axaml) | 12 | 共用阅读器 | 英 简 葡 繁 | 3 → 12 | 12/12 | 语义预览 1 |
| [NumberUpDown](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/NumberUpDown/Views/NumberUpDownShowCase.axaml) | 16 | 共用阅读器 | 英 简 葡 繁 | 4 → 16 | 16/16 | 语义预览 2 |
| [RadioButton](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/RadioButton/Views/RadioButtonShowCase.axaml) | 13 | 共用阅读器 | 英 简 葡 繁 | 4 → 13 | 13/13 | 语义预览 1 |
| [Rate](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Rate/Views/RateShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 5 → 7 | 7/7 | 浏览、专注、源码和放大 |
| [Select](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Select/Views/SelectShowCase.axaml) | 17 | 共用阅读器 | 英 简 葡 繁 | 3 → 17 | 17/17 | 语义预览 1、前后缀组合换行 |
| [Slider](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Slider/Views/SliderShowCase.axaml) | 8 | 共用阅读器 | 英 简 葡 繁 | 3 → 8 | 8/8 | 语义预览 1 |
| [ToggleSwitch](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/ToggleSwitch/Views/ToggleSwitchShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 3 → 6 | 6/6 | 语义预览 1、切换阅读方式后保持选中 |
| [TreeSelect](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/TreeSelect/Views/TreeSelectShowCase.axaml) | 14 | 共用阅读器 | 英 简 葡 繁 | 3 → 14 | 14/14 | 语义预览 1 |
| [Transfer](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Transfer/Views/TransferShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 2 → 9 | 9/9 | 语义预览 2、左右面板滚动范围 |
| [Upload](../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload/Views/UploadShowCase.axaml) | 15 | 共用阅读器 | 英 简 葡 繁 | 2 → 15 | 15/15 | 语义预览 1 |

## M05 · DataDisplay

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [Avatar](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Avatar/Views/AvatarShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 2 → 7 | 7/7 | 语义预览 2、缩窗复测 |
| [Badge](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Badge/Views/BadgeShowCase.axaml) | 11 | 共用阅读器 | 英 简 葡 繁 | 3 → 11 | 11/11 | 语义预览 3 |
| [Calendar](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Calendar/Views/CalendarShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 1 → 10 | 10/10 | 语义预览 1、局部横滚 |
| [Card / CardAdvanced](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Card/Views/CardAdvancedShowCase.axaml) | 3 | 共用阅读器 | 英 简 葡 繁 | 2 → 3 | 3/3 | 浏览、专注、源码和放大 |
| [Card / CardBasic](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Card/Views/CardBasicShowCase.axaml) | 4 | 共用阅读器 | 英 简 葡 繁 | 2 → 4 | 4/4 | 浏览、专注、源码和放大 |
| [Card / CardLayout](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Card/Views/CardLayoutShowCase.axaml) | 3 | 共用阅读器 | 英 简 葡 繁 | 2 → 3 | 3/3 | 浏览、专注、源码和放大 |
| [Card](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Card/Views/CardShowCase.axaml) | 11 | 共用阅读器 | 英 简 葡 繁 | 2 → 11 | 11/11 | 语义预览 2 |
| [Carousel](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Carousel/Views/CarouselShowCase.axaml) | 8 | 共用阅读器 | 英 简 葡 繁 | 2 → 8 | 8/8 | 语义预览 1 |
| [Collapse](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Collapse/Views/CollapseShowCase.axaml) | 13 | 共用阅读器 | 英 简 葡 繁 | 2 → 13 | 13/13 | 语义预览 1 |
| [Descriptions](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Descriptions/Views/DescriptionsShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 3 → 9 | 9/9 | 语义预览 1 |
| [DataGrid](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/DataGrid/Views/DataGridShowCase.axaml) | 26 | 共用阅读器 | 英 简 葡 繁 | 2 → 26 | 26/26 | 语义预览 1、宽预览、26 项目录、宽窗首开 |
| [DateViewer](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/DateViewer/Views/DateViewerShowCase.axaml) | 8 | 共用阅读器 | 英 简 葡 繁 | 1 → 8 | 8/8 | 语义预览 1、三处双月日期滚至最右 |
| [Expander / ExpanderAppearance](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Expander/Views/ExpanderAppearanceShowCase.axaml) | 3 | 共用阅读器 | 英 简 葡 繁 | 3 → 3 | 3/3 | 浏览、专注、源码和放大 |
| [Expander / ExpanderBasic](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Expander/Views/ExpanderBasicShowCase.axaml) | 2 | 共用阅读器 | 英 简 葡 繁 | 2 → 2 | 2/2 | 浏览、专注、源码和放大 |
| [Expander / ExpanderBehavior](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Expander/Views/ExpanderBehaviorShowCase.axaml) | 5 | 共用阅读器 | 英 简 葡 繁 | 3 → 5 | 5/5 | 浏览、专注、源码和放大 |
| [Expander](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Expander/Views/ExpanderShowCase.axaml) | 11 | 共用阅读器 | 英 简 葡 繁 | 3 → 11 | 11/11 | 语义预览 1 |
| [Empty](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Empty/Views/EmptyShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 3 → 6 | 6/6 | 语义预览 1 |
| [ImagePreviewer](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/ImagePreviewer/Views/ImagePreviewerShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 3 → 10 | 10/10 | 语义预览 2、条件项隐藏、后继选择与恢复 |
| [GroupBox](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/GroupBox/Views/GroupBoxShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 3 → 6 | 6/6 | 语义预览 1 |
| [InfoFlyout](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/InfoFlyout/Views/InfoFlyoutShowCase.axaml) | 5 | 共用阅读器 | 英 简 葡 繁 | 3 → 5 | 5/5 | 语义预览 1 |
| [List / ListAdvanced](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/List/Views/ListAdvancedShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 2 → 6 | 6/6 | 搜索 Racing 及返回 |
| [List / ListBasic](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/List/Views/ListBasicShowCase.axaml) | 5 | 共用阅读器 | 英 简 葡 繁 | 2 → 5 | 5/5 | 浏览、专注、源码和放大 |
| [List](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/List/Views/ListShowCase.axaml) | 17 | 共用阅读器 | 英 简 葡 繁 | 2 → 17 | 17/17 | 语义预览 2 |
| [QRCode](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/QRCode/Views/QRCodeShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 2 → 9 | 9/9 | 语义预览 1 |
| [Segmented](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Segmented/Views/SegmentedShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 2 → 10 | 10/10 | 语义预览 1 |
| [Statistic](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Statistic/Views/StatisticShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 2 → 6 | 6/6 | 语义预览 1 |
| [Tag](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tag/Views/TagShowCase.axaml) | 7 | 共用阅读器 | 英 简 葡 繁 | 3 → 7 | 7/7 | 语义预览 2 |
| [Timeline](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Timeline/Views/TimelineShowCase.axaml) | 12 | 共用阅读器 | 英 简 葡 繁 | 2 → 12 | 12/12 | 语义预览 2 |
| [TreeView](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/TreeView/Views/TreeViewShowCase.axaml) | 15 | 共用阅读器 | 英 简 葡 繁 | 2 → 15 | 15/15 | 语义预览 1、绑定区自适应换行 |
| [Tooltip](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tooltip/Views/TooltipShowCase.axaml) | 5 | 共用阅读器 | 英 简 葡 繁 | 3 → 5 | 5/5 | 语义预览 1 |
| [Tour](../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tour/Views/TourShowCase.axaml) | 12 | 共用阅读器 | 英 简 葡 繁 | 3 → 12 | 12/12 | 语义预览 1 |

## M06 · Feedback

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [Alert](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Alert/Views/AlertShowCase.axaml) | 8 | 共用阅读器 | 英 简 葡 繁 | 3 → 8 | 8/8 | 语义预览 1 |
| [Drawer](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Drawer/Views/DrawerShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 3 → 9 | 9/9 | 语义预览 1 |
| [Message](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Message/Views/MessageShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 4 → 6 | 6/6 | 语义预览 1 |
| [Modal](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Modal/Views/ModalShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 3 → 10 | 10/10 | 语义预览 3 |
| [Notification](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Notification/Views/NotificationShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 3 → 9 | 9/9 | 语义预览 1 |
| [PopupConfirm](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/PopupConfirm/Views/PopupConfirmShowCase.axaml) | 5 | 共用阅读器 | 英 简 葡 繁 | 2 → 5 | 5/5 | 语义预览 1 |
| [ProgressBar](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/ProgressBar/Views/ProgressBarShowCase.axaml) | 21 | 共用阅读器 | 英 简 葡 繁 | 3 → 21 | 21/21 | 语义预览 4 |
| [Result](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Result/Views/ResultShowCase.axaml) | 10 | 共用阅读器 | 英 简 葡 繁 | 2 → 10 | 10/10 | 语义预览 1、灰底参照 |
| [Skeleton](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Skeleton/Views/SkeletonShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 3 → 6 | 6/6 | 语义预览 2 |
| [Spin](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Spin/Views/SpinShowCase.axaml) | 6 | 共用阅读器 | 英 简 葡 繁 | 3 → 6 | 6/6 | 语义预览 2 |
| [Watermark](../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Watermark/Views/WatermarkShowCase.axaml) | 4 | 共用阅读器 | 英 简 葡 繁 | 3 → 4 | 4/4 | 矮窗放大与 Esc |

## M07 · Other

| 页面或独立子视图 | 声明数 | 迁移 | 实窗组合 | 首屏 → 滚至末端 | 窄窗逐卡 | 专项观察 |
| --- | ---: | --- | --- | ---: | ---: | --- |
| [BorderBeam](../../../controlgallery/AtomUIGallery/ShowCases/Other/BorderBeam/Views/BorderBeamShowCase.axaml) | 9 | 共用阅读器 | 英 简 葡 繁 | 2 → 9 | 9/9 | 浏览、专注、源码和放大 |
| [TextEffects](../../../controlgallery/AtomUIGallery/ShowCases/Other/TextEffects/TextEffectsShowCase.axaml) | 4 | 共用阅读器 | 英 简 葡 繁 | 2 → 4 | 4/4 | 重播、改状态、忙碌、关闭动效 |
| [Splash](../../../controlgallery/AtomUIGallery/ShowCases/Other/Splash/Views/SplashShowCase.axaml) | 3 | 共用阅读器 | 英 简 葡 繁 | 2 → 3 | 3/3 | 浏览、专注、源码和放大 |

## 验收记录

### 桌面实窗脚本

在 macOS 的 U24P10R 外屏运行本仓库 `.artifacts/bin/Debug/AtomUIGallery.Desktop/net10.0/AtomUIGallery.Desktop`。临时启动入口调用实际应用初始化和导航，不另建仿制窗口。使用 AtomUI 的 WorkspaceWindow。先记录进程、主窗口编号、加载路径和 SHA-256，按原生窗口号调用 `screencapture -x -o -l`。以控件坐标换算采样区，窗口 RenderScaling 为 2，校正截图高度与客户区差值，RGB 三通道最大偏差不超过 8 才计入前景像素。检查可见性、边界、选中项和实例引用，再结合实窗截图复核。临时探针只载入桌面宿主，不进入 Gallery 产品。

| AC | 操作与预期 | 实测 | 结果 |
| --- | --- | --- | --- |
| A05 | 先对照原版，再回归 Button | 改造前 Space、ComboBox、DataGrid 均找不到阅读器。按用户要求统一灰底之前，英文 1242 × 718 的 Button 新旧首帧整窗差异为 0 像素。正文重复捕获差异 0，页头偏移 1 DIP 后差异约 5248 像素，复位为 0 | 通过 |
| M01–M07 | 按清单逐页验证内容和源码 | 对比原视图、面板、声明顺序、SourceKey 和延迟模板。877 个键均能从产品片段提供器取得非空片段组。68 个语义模板及 98 个预览子树保持一致。Palette、Icon 保留各自场景切换 | 通过 |
| 内容与语言 | 核对变更的四语目录 | ColorPicker 50 项、ComboBox 65 项、TextEffects 15 项逐键核对。4 个语种的键与源文一致、目标译文非空。语义模板与专用 Style 保留 | 通过 |
| G07 | 第二项往返调整目录预算，预览和源码仍为原对象 | Button 与 DataGrid 各往返 15 个采样点。剩余宽度 43/44、111/112、167/168、199/200 DIP，实测序号、标题、整栏和增长上限符合设计，关闭右栏仍有菜单 | 通过 |
| G08、G18 | 操作后进入专注再退出，保持真实输入 | LineEdit 第 1 卡键入 AtomUI 123。Tab 到第 3 卡不改选择，键入 AtomUI 456 后进入第 3 卡。ComboBox 打开并选择第 4 项，ToggleSwitch 保持选中，ListAdvanced 去掉前后空格后以 Racing 过滤 | 通过 |
| G17 | ImagePreviewer 已选的条件项不可用时选中后继 | 原第 8 项隐藏后目录为 9 条，原第 9 项仍对应声明下标 8，目录下标变为 7。恢复后目录为 10 条，当前项不变 | 通过 |
| G21、G22 | 切换阅读方式、点击目录与查看代码 | Button 改为单列再改回双列，偏移 1050 → 301 → 1050。连续切换 50 个往返后保留实例和选择。菜单 13 项，选择第 6 项后收起并定位到视口内 57 DIP。单独验证源码抽屉可打开与关闭 | 通过 |
| G23 | 固定 1920 × 937 英文首开，禁止通过缩放补刷 | Button 初次采样 5/13，最终 13/13，范围 3104.5、视口 896、最大偏移 2208.5。Space 10/10、DataGrid 26/26，末项可达、可命中、可回滚 | 通过 |
| M07 | 操作延迟模板中的文本特效 | 重播、变形至 Ready for review、启动忙碌状态、禁用动效均在实际模板中执行 | 通过 |
| G06 | 临时用五张卡验算相邻配对和隐藏中项 | 655 全单列，656 和 815 仅末两张配对，816 两对卡片槽宽 400。同行等高，隐藏第二张后第一张铺满，第三张接替选择 | 通过 |
| G16 | Space、DataGrid 从 520 到 1260 再返回 | 各采样 164 次。811/812/813 时导航宽 64/65/66，正文均为 747 DIP，预览区与目录预算之和等于实测阅读宽度 | 通过 |
| G23 追加 | 真实窗口按命中控件发送滚轮路由事件 | 先固定 1920 × 937，Button 从顶部滚到 2208.5 后反向回到 0，13 个实例均已构造。未使用调整窗口触发末批加载 | 通过 |
| G24 | 放大后缩至 520 × 420，按 Escape 返回 | LineEdit 保留 Sample 789，Splitter 和 Watermark 验证拉伸画布，三者退出后焦点均回到放大入口。另有 90 页首卡用退出按钮归还原实例 | 通过 |
| 预览底色 | 首卡、普通卡、专注和放大都用与 Result 一致的灰底 | ButtonSpinner 浅色预览左右两端从不同颜色统一为 `#FAFBFC`，深色为 `#22252B`。Button 与 ButtonSpinner 在常规英文窗口的正文差异只落在 1960 × 340 物理像素的首卡预览范围，页首和工具栏保持一致 | 通过 |

### 发现与回归

- **延迟装载与滚动**　初轮 81/92 页通过。目录标题虚拟化导致短暂错误的滚动范围，Steps 切换时从 102 降至 50.5，实际合法上限 95.5。调整为一次测量目录标题，仍对演示内容延迟加载。Steps 回到正确的 95.5，再返回 102。深色轮次曾有 11 页返回浏览时选中卡片落在视口外，改为在邻卡补载后核对真实位置。旧回调在用户操作、切换目标或离开页面后失效。
- **目录与输入**　紧凑目录原来可能没有条目，已统一绑定同一份可见投影。DataGrid 选择第 26 项时原行顶 813.5，超出 478 高的目录视口。调整后目录自身滚动 366.5，行底位于 478，页面偏移为 0。修复用键盘填写第三张卡仍打开首卡的问题，保留仅用 Tab 经过时的选择。
- **窄窗与内部溢出**　第一轮逐卡仅检查预览根的尺寸。再扫描子控件和查看实窗，发现双月日期、分页、菜单、选项行、穿梭框和表单等内部可超出预览。字段和选项优先伸缩或换行，必须保留横排的演示提供局部横向滚动。DateViewer 三处双月面板原先最右文字边界 462.5，超过预览宽 454，修正后滚至右端为 420。表格沿用自身列滚动。图标、动画和开关模板内部不可见或裁剪的备用状态不当作页面溢出。
- **脚本校准**　Tag 的嵌套关闭按钮与放大层按钮重名，探针按模板所有者定位。Masonry 图片异步完成会改变高度，按稳定后的范围取样。Avatar 有一次缩窗时页头离开采样区，独立复测和随后整轮均通过。搜索值按实际文本比较。滚轮验证从窗口命中元素发起，由滚动内容承接，直接给外层滚动条发事件的试验不计通过。

### 复核与边界

1. 按计划中的分组依次打开 Gallery，核对首屏的标题、分类、操作区和可见条目。常规窗下先滚动 102 DIP 再切换专注，在合法范围内检查偏移是否保留。按视口高度约七成累进到末端，等高度稳定，再回到开头进入放大，关闭后查实例，首次切换语义页签，最终收窄至 520 × 620。
2. 每个候选按同一组导航键、具体页类型和实际面板名检查。若目录预算充足，另选最后一项并检查返回浏览时露出目标。在葡语紧凑目录和繁中、简中完整目录中，检查选中行边界在目录自身视口内。剩余宽度低于 44 DIP 时核对菜单入口。若源码缺失、任何必测样本没有可见像素，或边界检查失败，该次不计通过。
3. 本轮签收 macOS Desktop Debug 的示例页面。调色板与图标不套用示例卡片。测试覆盖四种语言和三种设计语言的指定组合，非所有系统缩放、密度、读屏与输入设备的排列。脚本通过路由事件、控件命令与属性执行，不代表逐个验证过系统对话框、本地文件替换、网络上传或每项业务分支。未对不可由产品配置触发的全隐藏状态、全键盘无障碍链路及跨进程资源释放作验收。Browser、Windows、Linux、NativeAOT、移动端和发布验证维持原计划边界。

### 候选与批次

以下记录对应按用户反馈去除渐变之后的最后一轮。窗口从外屏工作区启动，宽窗场景在进入页面前固定尺寸。各专项与语言轮次覆盖有交集，页面总数按唯一视图计。

| 轮次 | PID / NSWindow | 通过页数 | 实窗采样帧数 |
| --- | --- | ---: | ---: |
| 底色专项 | 95759 / 14312 | 4/4 | 27 |
| 滚轮往返 | 96248 / 14331 | 1/1 | 3 |
| 布局与退出 | 96515 / 14341 | 6/6 | 37 |
| 子控件边界复测 | 97170 / 14355 | 16/16 | 22 |
| 键盘与目录 | 98601 / 14373 | 4/4 | 16 |
| 临界点和交互 | 98806 / 14400 | 8/8 | 35 |
| 宽窗首开 | 99232 / 14413 | 3/3 | 21 |
| 简中 | 99689 / 14473 | 92/92 | 367 |
| 葡语 | 6331 / 14530 | 92/92 | 257 |
| 繁中 | 9473 / 14662 | 92/92 | 327 |
| 英文 | 12274 / 14727 | 92/92 | 528 |
| 窄窗逐项 | 19906 / 14821 | 92/92 | 974 |

加载的三个程序集在上述批次中 SHA-256 一致。

- `AtomUI.Desktop.Controls.dll`  `BF599DE38DDEDAD968ACD5FE60DBEB790B69630630106F98C064E8793E8125CE`
- `AtomUIGallery.dll`  `E70B0B8BE83707D5A4081D2C9967D1BC7353FAACAE76C69BCE3296C2F2DF9256`
- `AtomUI.GalleryKit.Desktop.dll`  `4EB3F2F57C5DF3DD90968274964BEFF66A2B910858E66A31D01A94C34AE073F4`

### A06 收尾

- **清理**　临时启动入口、辅助脚本、截图、逐帧数据与专项日志已删除。未在测试项目中保留临时控件用例。验收进程已退出。
- **普通宿主**　移除探针后以 Debug、net10.0 重新构建 AtomUIGallery.Desktop，0 错误、0 警告。已核对普通宿主不含探针入口，三个程序集摘要与验收轮次一致。
- **模块验证**　执行 `python3 scripts/verification/test.py run --scope iterate --path controlgallery/AtomUIGallery`，结果为 `iteration-passed`。AtomUI.Generator.Tests 13 项、AtomUIGallery.Tests 16 项通过，共 29 项。未执行全仓回归。
- **文档与差异**　核对计划、验收记录和编写说明的相对文件链接，执行 `git diff --check`。提交留待审查。
