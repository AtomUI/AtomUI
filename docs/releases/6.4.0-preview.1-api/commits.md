# Breaking changes by commit · 破坏性变更与迁移

[API index · 变更索引](overview.md)

Each row links the introducing commit to the relevant migration steps. Multiple commits may affect the same API. The declaration index also includes changes without a breaking-change marker.

按迁移主题列出 133 个明确标记破坏性变更的提交。一个 API 可能涉及多个提交。未标记破坏性变更的公开声明差异也已纳入索引。

## Packages and build · 包与构建

[Migration](../6.4.0-preview.1-api-changes.md#packages) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#packages)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [5c2cf12ab](https://github.com/AtomUI/AtomUI/commit/5c2cf12ab3bbf6719c38c5e000984d76e03c6839) | Gallery | `refactor(Gallery)!: replace GalleryBase with GalleryKit` |

## Themes and shared types · 主题与共享类型

[Migration](../6.4.0-preview.1-api-changes.md#themes) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#themes)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [15eea8310](https://github.com/AtomUI/AtomUI/commit/15eea8310ad8aded66039865696473eb1f814c3c) | Token keys | `feat(Theme)!: unify generated and runtime token keys` |
| [49a07b11b](https://github.com/AtomUI/AtomUI/commit/49a07b11b315fd7b702be2298bc7142576f41f79) | IThemeManager | `feat(Theme)!: capture seed callbacks for startup and preview` |
| [7c5151376](https://github.com/AtomUI/AtomUI/commit/7c515137661a23fb9947dbc046bf86d66a4ddea9) | Dimension | `feat(Dimension)!: enforce units and round-trip finite lengths` |
| [98e17a1cc](https://github.com/AtomUI/AtomUI/commit/98e17a1ccb99fb79139b1691217340eaab62b2d6) | EntityKey | `fix(EntityKey)!: distinguish missing keys from empty text` |
| [19d4abcfc](https://github.com/AtomUI/AtomUI/commit/19d4abcfc8a739c5a49fec6737b592d45858d7a7) | AsyncLoadOutcome | `feat(AsyncLoad)!: guarantee consistent load outcomes` |
| [4832e035f](https://github.com/AtomUI/AtomUI/commit/4832e035f1e33f21823d6fc0c14f9c65124a5c36) | Visual effects | `feat(Controls)!: clarify visual feedback and clipping options` |
| [633137386](https://github.com/AtomUI/AtomUI/commit/633137386c1603bdc71bb47b77a04bf33791d077) | BorderBeam | `feat(BorderBeam)!: scope resource access to color stops` |
| [42ea9e12b](https://github.com/AtomUI/AtomUI/commit/42ea9e12b7c9ea7883b53dae4ecd05f279625e45) | BorderBeam | `fix(BorderBeam)!: scope color stops and stop invisible animations` |

## Upload and validation · 上传与校验

[Migration](../6.4.0-preview.1-api-changes.md#upload) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#upload)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [e8f7eefd9](https://github.com/AtomUI/AtomUI/commit/e8f7eefd9b9613e818bb4ed2d2748f3e0dbdfbbb) | Upload | `feat(Upload)!: return admission results from AddFilesAsync` |
| [01f63af1b](https://github.com/AtomUI/AtomUI/commit/01f63af1b918b5217607e97ab99f2e8cc5e1ff20) | Upload | `feat(Upload)!: return ordered results for individual attempts` |
| [2ff996d85](https://github.com/AtomUI/AtomUI/commit/2ff996d8523118e9a8c73784b421c565298270f8) | Upload | `feat(Upload)!: make automatic upload configurable` |
| [c54a3670e](https://github.com/AtomUI/AtomUI/commit/c54a3670eabfa8e65db288bc82bd6ea296b462a4) | Form | `feat(Form)!: control validation scope and item participation` |
| [d71fc28db](https://github.com/AtomUI/AtomUI/commit/d71fc28db1c19f121018fa728b6f425d1d354bae) | Form | `fix(Form)!: keep field values and validation in sync` |

## Editors and ranges · 编辑器与范围

[Migration](../6.4.0-preview.1-api-changes.md#input) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#input)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [6e6943711](https://github.com/AtomUI/AtomUI/commit/6e6943711efee9a988dfffc098055468e375bf8b) | DatePicker / TimePicker | `feat(Pickers)!: synchronize range values and endpoint editing` |
| [dd6d888e3](https://github.com/AtomUI/AtomUI/commit/dd6d888e30b135c309356239c9269966d291fac3) | DatePicker / TimePicker | `fix(DatePicker)!: preserve times across range edits` |
| [7b572cb43](https://github.com/AtomUI/AtomUI/commit/7b572cb43468a8b965de4feacc4f5281f307d170) | DatePicker / TimePicker | `feat(TimePicker,Input)!: unify time edits and preserve editor focus` |
| [e7e72b59f](https://github.com/AtomUI/AtomUI/commit/e7e72b59f72be41fae26b345fe44a5c782682f26) | DateViewer / InfoPickerInput | `fix(DateViewer)!: keep navigation, focus and ranges in sync` |
| [1fb63aec2](https://github.com/AtomUI/AtomUI/commit/1fb63aec2359aa3a017479fdbae922a533e0e756) | DateViewer / InfoPickerInput | `fix(InfoPickerInput)!: stabilize picker focus and popup placement` |
| [4dff38e99](https://github.com/AtomUI/AtomUI/commit/4dff38e9972235c10ad327e64693bdd71f709212) | Input | `feat(Input)!: unify affixes and text editing contracts` |
| [5fa133024](https://github.com/AtomUI/AtomUI/commit/5fa13302430b1a4cb94721b402921b4e31425eb8) | Input | `fix(Input)!: keep text limits and resize grips consistent` |
| [3d80c7860](https://github.com/AtomUI/AtomUI/commit/3d80c786079707f305c49cf5696ed34e088e7bb5) | Input | `fix(OtpLineEdit)!: preserve code cells across edits and paste` |
| [aa623d9fc](https://github.com/AtomUI/AtomUI/commit/aa623d9fc8cff12f290e4b64cee96e2a04fe0960) | NumericUpDown | `feat(NumericUpDown)!: separate editing from numeric values` |
| [0b4173faa](https://github.com/AtomUI/AtomUI/commit/0b4173faa2efe3e3d738bd280457346ca79de39e) | NumericUpDown | `fix(NumericUpDown)!: preserve numeric edits across mode changes` |
| [d6e37ed36](https://github.com/AtomUI/AtomUI/commit/d6e37ed36f8c2a8bfe9d76065605bb3499639698) | ColorPicker | `feat(ColorPicker)!: synchronize gradient and spectrum edits` |
| [850a327c9](https://github.com/AtomUI/AtomUI/commit/850a327c9fb18551796488f1de2eb47eed2467cf) | ColorPicker | `fix(ColorPicker)!: keep edits and gradient previews in sync` |
| [21ab67875](https://github.com/AtomUI/AtomUI/commit/21ab67875bb2b2042a25ef853fb6049eb8621916) | Clear and reveal buttons · 清除与显密按钮 | `refactor(Input)!: unify clear and reveal button properties` |

## Selection and trees · 选择与树

[Migration](../6.4.0-preview.1-api-changes.md#selection) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#selection)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [f795a7f7c](https://github.com/AtomUI/AtomUI/commit/f795a7f7c9719cfa3c71a93e1ab8068bc7bec65b) | Select / AutoComplete | `feat(Select)!: coordinate candidate navigation and async queries` |
| [310510e63](https://github.com/AtomUI/AtomUI/commit/310510e63ef478d62ad7e047c3631d5e6cc50935) | Select / AutoComplete | `fix(AutoComplete)!: keep suggestions in sync with user input` |
| [f4e61c17d](https://github.com/AtomUI/AtomUI/commit/f4e61c17ddc6d33eb7c477c8840c9acc45d49deb) | Select / AutoComplete | `fix(CandidateList)!: commit only the active candidate` |
| [83d82f080](https://github.com/AtomUI/AtomUI/commit/83d82f080bcbef3adc9c93d9b83658c8630b795a) | Select / AutoComplete | `fix(Select)!: keep selection, search and tags in sync` |
| [e6a7e7abd](https://github.com/AtomUI/AtomUI/commit/e6a7e7abd2376e6dd8755c796ef9e2e9ae5cbce2) | Mentions | `fix(Mentions)!: keep candidates in sync with the active query` |
| [5570d88c5](https://github.com/AtomUI/AtomUI/commit/5570d88c5d04a49be911c8191c2874d06e510186) | TreeSelect / Cascader | `fix(TreeSelect)!: render connectors in the popup tree` |
| [b2787596e](https://github.com/AtomUI/AtomUI/commit/b2787596e93c0bd666e3fc63fa524f7e2670ab05) | TreeSelect / Cascader | `fix(TreeSelect)!: apply default expansion once per popup node` |
| [0dcaa4dff](https://github.com/AtomUI/AtomUI/commit/0dcaa4dff679c9a1634531ad1d08e5b5b9bfe455) | TreeSelect / Cascader | `fix(Cascader)!: keep selection in sync with the option tree` |
| [d2d26ad63](https://github.com/AtomUI/AtomUI/commit/d2d26ad63fdcd7103c894b65d7fb845b50af58e4) | TreeView | `feat(TreeView)!: bind checked items and unify subtree updates` |
| [be4899b31](https://github.com/AtomUI/AtomUI/commit/be4899b31f4dddf90cf2040d3ef1cad747f94f50) | TreeView | `feat(TreeView)!: give mutable nodes stable identity and parent links` |
| [bfac10f1b](https://github.com/AtomUI/AtomUI/commit/bfac10f1b86c549e79043c731b9bf7111d43c2ad) | Transfer | `feat(Transfer)!: make paging and removal optional panel capabilities` |
| [93b28683b](https://github.com/AtomUI/AtomUI/commit/93b28683b06b61cdbc02e413aa4da950a692140c) | Transfer | `fix(Transfer)!: isolate selection snapshots from panel edits` |
| [4f62a0ebd](https://github.com/AtomUI/AtomUI/commit/4f62a0ebd16e0dac22860ae4e8c026d479fdf3f1) | ComboBox / CheckBoxGroup / RadioButton | `fix(ComboBox)!: preserve selection bindings and reuse filter results` |
| [590b3caa8](https://github.com/AtomUI/AtomUI/commit/590b3caa8976bd94d94cfb46e966e6c6882b5d06) | ComboBox / CheckBoxGroup / RadioButton | `fix(CheckBox)!: keep group selection independent of containers` |
| [c08b50eec](https://github.com/AtomUI/AtomUI/commit/c08b50eec12fdec4a6ca175a7a9e9af4036fe316) | ComboBox / CheckBoxGroup / RadioButton | `fix(RadioButton)!: sync selection and preserve disabled borders` |
| [3809e304d](https://github.com/AtomUI/AtomUI/commit/3809e304d6e3890db1a9cb69ce3202358bdcc902) | OptionButtonGroup | `feat(OptionButtonGroup)!: report checked options and positions` |
| [38421be18](https://github.com/AtomUI/AtomUI/commit/38421be1852419e5071c86714ac5f9bf16c1f98a) | OptionButtonGroup | `fix(OptionButtonGroup)!: keep selection and option state in sync` |

## Lists and grids · 列表与表格

[Migration](../6.4.0-preview.1-api-changes.md#lists) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#lists)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [fd57b960f](https://github.com/AtomUI/AtomUI/commit/fd57b960f4b03ffbcd8f5f78c80f3b93c77d692c) | DataGrid | `feat(DataGrid)!: synchronize column filters and frozen positions` |
| [6947c6426](https://github.com/AtomUI/AtomUI/commit/6947c6426b66cef43e788cdbbf520db5edcf9ec3) | DataGrid | `fix(DataGrid)!: keep column filters in sync with grid queries` |
| [5444f1040](https://github.com/AtomUI/AtomUI/commit/5444f10406a62571110b06a16c542905685eb925) | ListView / ListBox | `feat(ListView)!: separate selection access from index mapping` |
| [6ce55552f](https://github.com/AtomUI/AtomUI/commit/6ce55552fbda84e9de7dd01df215912557e2dd87) | ListView / ListBox | `fix(ListView)!: keep selection in sync and batch updates` |
| [c6c2a0dab](https://github.com/AtomUI/AtomUI/commit/c6c2a0dab83ec65657ad2cbfafbf646b93e5a9d4) | ListView / ListBox | `fix(ListBox)!: keep filtered rows and templates in sync` |
| [e83cae950](https://github.com/AtomUI/AtomUI/commit/e83cae950ef75bc75132f74389beeeca36c9599b) | Pagination | `feat(Pagination)!: support unpaged lists and total formats` |
| [fcedd433e](https://github.com/AtomUI/AtomUI/commit/fcedd433e64fabef341f9d7d9ade75f592e8db9b) | Pagination | `fix(Pagination)!: synchronize page changes and size navigation items` |

## Windows and popups · 窗口与弹层

[Migration](../6.4.0-preview.1-api-changes.md#popups) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#popups)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [53592b457](https://github.com/AtomUI/AtomUI/commit/53592b4577e002211d041cf346ff24da4981ef44) | Popup / Menu | `feat(Popup)!: coordinate popup hosts, placement and menu layers` |
| [59d56cf9e](https://github.com/AtomUI/AtomUI/commit/59d56cf9e2d1fff8659934fc7f9815c4216539df) | Popup / Menu | `fix(Popup)!: preserve placement bindings and update open content` |
| [04b9def8c](https://github.com/AtomUI/AtomUI/commit/04b9def8c527960c81e81ae2dff28f941b614f9f) | Popup / Menu | `fix(ArrowDecoratedBox)!: align popup arrows, borders and shadows` |
| [b69c0263a](https://github.com/AtomUI/AtomUI/commit/b69c0263ad994908530d0a6d5dbf9aecf8c77b3a) | Window / AdornerLayer | `fix(Window)!: type frame layer templates as IDataTemplate` |
| [49982b4dc](https://github.com/AtomUI/AtomUI/commit/49982b4dca5813c31f064ed134f124940b65ca59) | Window / AdornerLayer | `fix(AdornerLayer)!: keep adorners aligned with their targets` |
| [4b9543b92](https://github.com/AtomUI/AtomUI/commit/4b9543b928e48584b34eae0ab1f503f60b10f2e2) | Drawer / FlyoutHost / Menu | `feat(Drawer)!: track nested layers across host changes` |
| [883785c8b](https://github.com/AtomUI/AtomUI/commit/883785c8bc465856ccdb81e1c3c002051db56b77) | Drawer / FlyoutHost / Menu | `fix(Flyouts)!: keep shared flyouts bound to the active trigger` |
| [fa517fbff](https://github.com/AtomUI/AtomUI/commit/fa517fbff09d085025635bda2ece1c6f8160bb99) | Drawer / FlyoutHost / Menu | `fix(Menu)!: unify menu state and isolate private framework access` |
| [1c31ec236](https://github.com/AtomUI/AtomUI/commit/1c31ec236783b8e3d341af272f318ac08b3882c8) | PopupConfirm / ToolTip | `feat(PopupConfirm)!: support templated titles and fallback actions` |
| [a29122947](https://github.com/AtomUI/AtomUI/commit/a29122947280c4becfb0a20db7eb9a63b662c255) | PopupConfirm / ToolTip | `fix(PopupConfirm)!: scope actions and content to the active flyout` |
| [52364bf54](https://github.com/AtomUI/AtomUI/commit/52364bf54148ec268cd43cc56f0f23d5a293fdb4) | PopupConfirm / ToolTip | `fix(ToolTip)!: preserve open requests across host changes` |

## Dialogs and feedback · 对话框与反馈

[Migration](../6.4.0-preview.1-api-changes.md#feedback) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#feedback)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [f01b152eb](https://github.com/AtomUI/AtomUI/commit/f01b152ebb107d3bb9ceb2ed7897441752af4eb3) | Dialog / MessageBox | `feat(Dialog)!: separate dialog outcomes from button options` |
| [115087be6](https://github.com/AtomUI/AtomUI/commit/115087be68fd5849934ea37d521fcd820600aff0) | Dialog / MessageBox | `fix(Dialog)!: commit each result once and preserve footer actions` |
| [e4fd7aa8c](https://github.com/AtomUI/AtomUI/commit/e4fd7aa8c130ccd12c75f1921b16c9837294b6bd) | Dialog / MessageBox | `fix(MessageBox)!: separate presets from dialog actions` |
| [71d0cf63f](https://github.com/AtomUI/AtomUI/commit/71d0cf63f93962871aaa947dd8d9ba848e8961d0) | Message / Notification | `feat(Feedback)!: coordinate message and notification lifetimes` |
| [fe0764d52](https://github.com/AtomUI/AtomUI/commit/fe0764d5292fa41bb3164395d001508e46ff077c) | Message / Notification | `fix(Message)!: keep cards readable and close each message once` |
| [98803871a](https://github.com/AtomUI/AtomUI/commit/98803871a69f5e795f78aef0c437e13fb6bae0e8) | Message / Notification | `fix(Controls)!: stabilize notifications and standardize Boolean properties` |
| [85d952c85](https://github.com/AtomUI/AtomUI/commit/85d952c8584a60ddca879fa73df098eae9018f37) | Tour | `feat(Tour)!: synchronize step navigation and completion` |
| [1a0e8767c](https://github.com/AtomUI/AtomUI/commit/1a0e8767cc6ef719d12e1b68087b3dd8c8cd8fc3) | Tour | `fix(Tour)!: keep steps, focus and the target mask in sync` |
| [7fb9d35b7](https://github.com/AtomUI/AtomUI/commit/7fb9d35b7379c34c8417fbc3141d33e3711c9e00) | Alert / Result / Spin | `fix(Alert)!: preserve close icon bindings and release retired templates` |
| [6acb9d2ce](https://github.com/AtomUI/AtomUI/commit/6acb9d2ceeff77fe7816843470ff529116be7d2c) | Alert / Result / Spin | `fix(Result)!: keep icons and illustrations in sync on remount` |
| [dfd947851](https://github.com/AtomUI/AtomUI/commit/dfd9478517dd80c653d6ba668f900f0f495991b2) | Alert / Result / Spin | `fix(Spin)!: preserve icon sizing and stop stale animations` |
| [a50f8fbe5](https://github.com/AtomUI/AtomUI/commit/a50f8fbe5d2f1f8106d8103b0ee76fb1e6aa4c7c) | Empty | `feat(Empty)!: scope custom image styles to the active presenter` |
| [fe343c239](https://github.com/AtomUI/AtomUI/commit/fe343c2394284c56766f7723298a8b565394b958) | Empty | `fix(Empty)!: keep illustrations and spacing in sync with content` |

## Buttons and indicators · 按钮与指示器

[Migration](../6.4.0-preview.1-api-changes.md#buttons) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#buttons)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [582d09b96](https://github.com/AtomUI/AtomUI/commit/582d09b96dd2a79500b4f5d7a0afe65d911c2202) | Button / SplitButton / DropdownButton | `feat(Buttons)!: separate primary actions from flyout behavior` |
| [c7d4c1761](https://github.com/AtomUI/AtomUI/commit/c7d4c1761ff03d79c76c57f7aa2d27770551a91c) | Button / SplitButton / DropdownButton | `fix(Buttons)!: resolve colors and variants independently` |
| [258c87f09](https://github.com/AtomUI/AtomUI/commit/258c87f09c2478d6cb684e93db31daabedc6eb4b) | Button / SplitButton / DropdownButton | `fix(DropdownButton)!: keep menus aligned with the active trigger` |
| [575d48699](https://github.com/AtomUI/AtomUI/commit/575d48699c4d96732f453126d2e8127a00629843) | Button / SplitButton / DropdownButton | `fix(SplitButton)!: isolate actions and shared flyout ownership` |
| [20e9e80f3](https://github.com/AtomUI/AtomUI/commit/20e9e80f39f281679e10ccb18dd6eb947f75a462) | ButtonSpinner | `fix(ButtonSpinner)!: respect step limits and handle visibility` |
| [22e12e743](https://github.com/AtomUI/AtomUI/commit/22e12e74331767fead18e1686ac0d8f8d39a1761) | ButtonSpinner | `fix(ButtonSpinner)!: preserve add-on icons and their bindings` |
| [a8ce38033](https://github.com/AtomUI/AtomUI/commit/a8ce38033f4f381bb7759aeed187d85ea18987f3) | ButtonSpinner | `fix(AddOnDecoratedBox)!: sync borders and colors with visible content` |
| [1e28e3bd7](https://github.com/AtomUI/AtomUI/commit/1e28e3bd7fb5621926e9c9fbb54496aebcec22cd) | Badge / FloatButton | `refactor(Controls)!: define abstract control extension points` |
| [2fc9fd058](https://github.com/AtomUI/AtomUI/commit/2fc9fd058fff896e18eaae13ed2953ca189d5e68) | Badge / FloatButton | `fix(Badge)!: preserve visibility bindings across updates` |
| [7cc1289b2](https://github.com/AtomUI/AtomUI/commit/7cc1289b289d01b09858c37d4fefcccda1b491de) | Badge / FloatButton | `fix(FloatButton)!: keep badges, menus and scroll targets in sync` |
| [cc14f3499](https://github.com/AtomUI/AtomUI/commit/cc14f349987a22f8716d2d2298eeb70dda9cd162) | Slider | `feat(Slider)!: distinguish drag previews from committed values` |
| [29789711c](https://github.com/AtomUI/AtomUI/commit/29789711cdf3e322333d3cd733059eca5ff09233) | Slider | `fix(Slider)!: keep range handles in sync across input and layout` |
| [99718b7b2](https://github.com/AtomUI/AtomUI/commit/99718b7b2d9ce6457bfb1121e75ac17054e46583) | ProgressBar | `feat(ProgressBar)!: resolve brushes and step state consistently` |
| [1014db897](https://github.com/AtomUI/AtomUI/commit/1014db897fc191c0118a6e5480e3ae6c0a912ca1) | ProgressBar | `fix(ProgressBar)!: align progress, labels and success segments` |
| [1cf1250ae](https://github.com/AtomUI/AtomUI/commit/1cf1250ae9757cf9295a6a5979cd3aa10c84c014) | Rate | `feat(Rate)!: distinguish unrated values from zero` |
| [b8ebf95b7](https://github.com/AtomUI/AtomUI/commit/b8ebf95b754511ad25e58e219fd726e7908cc033) | Rate | `fix(Rate)!: separate hover previews from committed ratings` |
| [0bc733cdc](https://github.com/AtomUI/AtomUI/commit/0bc733cdc00dc48f2b1335649d77dbc8fad5d30c) | Segmented | `feat(Segmented)!: expose effective indicator styling` |
| [fbe7ffa3f](https://github.com/AtomUI/AtomUI/commit/fbe7ffa3fbf8fce1b4ba2af8ceda58bd13bcd725) | Segmented | `fix(Segmented)!: keep the thumb aligned with the selected option` |
| [6644f4984](https://github.com/AtomUI/AtomUI/commit/6644f49842d1e3e063ee97e0795fab2b205caae5) | ToggleSwitch | `feat(ToggleSwitch)!: expose loading and live content offsets` |
| [a143ee0be](https://github.com/AtomUI/AtomUI/commit/a143ee0be05b3aa14101521b66f2bdb0aaf4cf89) | ToggleSwitch | `fix(ToggleSwitch)!: block loading input and align switch content` |
| [5589692b4](https://github.com/AtomUI/AtomUI/commit/5589692b4b9a72b48d0e857dca0dd0c84c201746) | Tag | `feat(Tag)!: expose selection snapshots and close icon templates` |
| [ae2a179a0](https://github.com/AtomUI/AtomUI/commit/ae2a179a0b7d6fda1c0809516adcaf54d52dded9) | Tag | `fix(Tag)!: preserve close bindings and unify group selection` |

## Layout and navigation · 布局与导航

[Migration](../6.4.0-preview.1-api-changes.md#layout) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#layout)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [7d990a7d2](https://github.com/AtomUI/AtomUI/commit/7d990a7d2ac6be7b7c628b89fb4a6a7a34bd9016) | Card / CompactSpace | `fix(Card)!: preserve grid state and release retired templates` |
| [4debf6e80](https://github.com/AtomUI/AtomUI/commit/4debf6e806a1b33aabc6f65191a4218b123c26fd) | Card / CompactSpace | `fix(Space)!: keep separators and compact slots aligned` |
| [020fc85c6](https://github.com/AtomUI/AtomUI/commit/020fc85c6021f68348550f69dbfd1d27e6d537ab) | Collapse / Expander | `feat(Collapse)!: share item data and frame styles with expanders` |
| [26a1227b4](https://github.com/AtomUI/AtomUI/commit/26a1227b497156b54687fa326ab2db5f5fd20810) | Collapse / Expander | `fix(Collapse)!: preserve expansion and bindings across panel changes` |
| [c5f9ed08a](https://github.com/AtomUI/AtomUI/commit/c5f9ed08ab05818267d242ae172802e8a2281e3b) | Collapse / Expander | `fix(Expander)!: preserve bindings and release retired templates` |
| [be8849879](https://github.com/AtomUI/AtomUI/commit/be88498798e1afab2d70c5b66c75a04dfc680f4d) | Separator / GroupBox | `feat(Layout)!: support templated headers and separator insets` |
| [1a31edf7e](https://github.com/AtomUI/AtomUI/commit/1a31edf7e91f7d342f1c4b2f3e500a9251b37438) | Separator / GroupBox | `fix(GroupBox)!: align the frame with the visible header` |
| [a6b94b47b](https://github.com/AtomUI/AtomUI/commit/a6b94b47b4ed9f2e9608a0412e3ec61526d22c3b) | Separator / GroupBox | `fix(Separator)!: align titles and honor explicit insets` |
| [338aefd90](https://github.com/AtomUI/AtomUI/commit/338aefd9031d0338b877fa5a170f45e46053ba89) | TabControl / TabStrip | `feat(TabControl)!: align tabs independently of side content` |
| [919eba77e](https://github.com/AtomUI/AtomUI/commit/919eba77ed4f93fcc395de31191d777f4cbddb8d) | TabControl / TabStrip | `fix(TabControl,TabStrip)!: align tab headers and share drag handling` |
| [61c8eb1db](https://github.com/AtomUI/AtomUI/commit/61c8eb1db6356755bba975d1b20e302c36492398) | SideNav / TopNav | `feat(Navigation)!: clarify node ownership and item styling` |
| [ea67bf3f6](https://github.com/AtomUI/AtomUI/commit/ea67bf3f65f3e1dae8756314a4fd69d86c2f00f3) | SideNav / TopNav | `fix(SideNav,TopNav)!: keep navigation in sync with entry changes` |
| [7d082bf1f](https://github.com/AtomUI/AtomUI/commit/7d082bf1fd1a87ea72e03988c88a99441c748970) | Breadcrumb / Steps | `fix(Breadcrumb)!: keep separators and navigation in sync` |
| [4a71239cf](https://github.com/AtomUI/AtomUI/commit/4a71239cf3914247c1d84b83d4c1fb2e84170d77) | Breadcrumb / Steps | `fix(Steps)!: release removed steps and keep rows within bounds` |
| [40188c0c3](https://github.com/AtomUI/AtomUI/commit/40188c0c32b74465e9f72a8287c74bb09fce59d8) | ScrollViewer | `fix(IndicatorScrollViewer)!: honor auto-hide and disabled axes` |
| [c7928984c](https://github.com/AtomUI/AtomUI/commit/c7928984c714e23597ad231d19e8ed245601ea9b) | ScrollViewer | `fix(ScrollViewer)!: keep scroll ranges and drag visibility in sync` |
| [7d45c04b7](https://github.com/AtomUI/AtomUI/commit/7d45c04b7a1d2c2011cca7705278f3ff08b98a56) | Masonry | `fix(Masonry)!: report final layouts and release fading items` |

## Content and motion · 内容与动画

[Migration](../6.4.0-preview.1-api-changes.md#display) · [迁移步骤](../6.4.0-preview.1-api-changes.zh-CN.md#display)

| Commit · 提交 | Area · 范围 | Change · 改动 |
|---|---|---|
| [01ad16427](https://github.com/AtomUI/AtomUI/commit/01ad16427d10c27ee3b3767cb8841a3827e095fd) | TextBlock | `feat(TextBlock)!: support explicit highlights and rich links` |
| [e82deda91](https://github.com/AtomUI/AtomUI/commit/e82deda91456f48e4a12ed86237a626f88679319) | TextBlock | `feat(TextBlock)!: preserve inline styles and fix link lifetimes` |
| [83a56d823](https://github.com/AtomUI/AtomUI/commit/83a56d823939664988237e7775ef56eafbabdbc6) | ImagePreviewer / Avatar | `feat(Images)!: share preview models and expose loading states` |
| [b34df062d](https://github.com/AtomUI/AtomUI/commit/b34df062d00d51e76f7e87866338d72a4228ca3b) | ImagePreviewer / Avatar | `fix(Avatar)!: preserve sizing and update groups incrementally` |
| [339819f71](https://github.com/AtomUI/AtomUI/commit/339819f7167e95fa967a5602b0ccb68f10d528a6) | ImagePreviewer / Avatar | `fix(ImagePreviewer)!: unify preview sessions and navigation` |
| [ffcd4f3a3](https://github.com/AtomUI/AtomUI/commit/ffcd4f3a36fa4d41c47fc19162f5c95c7a6c4b15) | QRCode | `feat(QRCode)!: resolve icon size from code dimensions` |
| [0cd9b69df](https://github.com/AtomUI/AtomUI/commit/0cd9b69df7c1affca023117d1592693f78e9d60b) | QRCode | `fix(QRCode)!: clear stale codes and reuse the module path` |
| [d73ee610c](https://github.com/AtomUI/AtomUI/commit/d73ee610cf5913f1c94b36c8bcbf01383fb5aa92) | Descriptions | `feat(Descriptions)!: project labels and content from data` |
| [9a454a6d6](https://github.com/AtomUI/AtomUI/commit/9a454a6d6836bd94344a9b840e96ecf6ae3b32f5) | Descriptions | `fix(Descriptions)!: keep cells in sync with the active collection` |
| [6dd605134](https://github.com/AtomUI/AtomUI/commit/6dd605134a9fe7895960b9ebedbc4cb729c17226) | Timeline | `feat(Timeline)!: separate pending content from timeline entries` |
| [9e0c6c4d7](https://github.com/AtomUI/AtomUI/commit/9e0c6c4d765c4b6a99caa126aaabe8ccc28e24ce) | Timeline | `feat(Timeline,Icon)!: separate pending events from source items` |
| [ef1403dcf](https://github.com/AtomUI/AtomUI/commit/ef1403dcfa38176f28af8293e3e010328a566129) | Statistic | `feat(Statistic)!: expose formatted content and timer precision` |
| [ce8ae44f2](https://github.com/AtomUI/AtomUI/commit/ce8ae44f2684c52949df7500dfce0dc6c6b3f2bb) | Statistic | `fix(Statistic)!: preserve numeric precision and countdown state` |
| [d6bbe89f5](https://github.com/AtomUI/AtomUI/commit/d6bbe89f56e3f0794e2a0bf9f61deb1ce73ab344) | MarqueeLabel | `feat(MarqueeLabel)!: express speed in pixels per second` |
| [1e417de03](https://github.com/AtomUI/AtomUI/commit/1e417de03ed73cb6852ce8c5bb66d688de5bdfcf) | MarqueeLabel | `fix(MarqueeLabel)!: keep scrolling in sync with the visible text` |
| [6b408df9a](https://github.com/AtomUI/AtomUI/commit/6b408df9ae480f9550a38a702e61461ae8ac9c27) | Carousel | `feat(Carousel)!: coordinate navigation with page transitions` |
| [5a612a645](https://github.com/AtomUI/AtomUI/commit/5a612a64555e1eb02cb5e665d0149743df027c0d) | Carousel | `fix(Carousel)!: keep pages and autoplay in sync with selection` |
| [0946e6486](https://github.com/AtomUI/AtomUI/commit/0946e6486595b14684e1254a9d01b5032bc8143b) | Skeleton | `feat(Skeleton)!: separate shimmer from loading state` |
| [ddbc7d738](https://github.com/AtomUI/AtomUI/commit/ddbc7d738bafb86e80e6bf08f79122887ab422dc) | Skeleton | `fix(Skeleton)!: reuse rows and release idle shimmer resources` |
