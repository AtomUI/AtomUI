# 参与 AtomUI 开发

[English](CONTRIBUTING.md) · 简体中文

欢迎帮忙复现缺陷、完善 Gallery 示例、修正文档或贡献代码。Issue 和拉取请求（PR）都可以用中文或英文撰写。

## 从哪里开始

| 想做的事 | 第一步 |
| --- | --- |
| 咨询控件用法 | 在 [Discussions 讨论区](https://github.com/AtomUI/AtomUI/discussions)提问，尽量附上一小段相关的 AXAML。 |
| 报告疑似安全漏洞 | 请按[安全策略](SECURITY.zh-CN.md)私下联系维护者，避免在公开的 Issue 或 PR 中披露细节。 |
| 反馈缺陷或版本回归 | 先[搜索所有 Issue](https://github.com/AtomUI/AtomUI/issues?q=is%3Aissue)，包括已关闭的记录。已有相同问题时可补充复现信息，否则请[提交缺陷报告](https://github.com/AtomUI/AtomUI/issues/new?template=bug_report.yml)。 |
| 提出功能建议 | 在[功能建议](https://github.com/AtomUI/AtomUI/issues/new?template=feature_request.yml)中描述使用场景、目前的替代方案和期望行为。 |
| 改进文档 | 从[文档总览](docs/overview.md)找到对应页面。修正错别字等小问题可以直接修改并提交 PR。 |

## 运行桌面版 Gallery

开发代码时请以 **`release/6.0`** 为基线，提交 PR 时通常也选择这个目标分支。
如果通过 Fork 参与，请先同步上游的这个分支。

请安装符合 [global.json](global.json) 要求的 .NET SDK 稳定版（10.0.300 或更高版本）和 .NET 10 运行时。
仓库验证脚本需要 Python 3.9 或更高版本。本文命令都在仓库根目录执行。

```bash
dotnet run --project controlgallery/AtomUIGallery.Desktop/AtomUIGallery.Desktop.csproj
```

使用 IDE 时，打开 `AtomUI.slnx`，将 `AtomUIGallery.Desktop` 设为启动项目。
想从界面找到控件实现，可以从 [DatePicker 示例](controlgallery/AtomUIGallery/ShowCases/DataEntry/DatePicker/Views/DatePickerShowCase.axaml)入手，
对照查看[控件源码](src/AtomUI.Desktop.Controls/DatePicker/DatePicker.cs)和[主题模板](src/AtomUI.Desktop.Controls/DatePicker/Themes/DatePickerTheme.axaml)。

## 修复缺陷

1. **还原原始场景。** 记录 AtomUI、Avalonia 和 .NET 版本、运行平台、初始状态及操作步骤。
   尽量提供最小复现项目或可复现问题的 Gallery 示例。分享日志和截图前，请移除敏感信息。
2. **修改前先验证失败。** 使用已有测试或临时复现用例，确认失败原因与报告的问题一致。
   确实无法自动化时，请说明原因，记录可重复的手动步骤和实际结果。
3. **修复根因，再按原步骤复测。** 界面问题要同时检查外观和交互。
   例如，弹层中的列表无法滚动时，复测要保留原有高度限制和足以溢出视口的数据量。
   检查滚动条是否可见、列表内部能否滚动，以及滚到边界后滚轮如何响应。

## 新功能与新控件

开发新功能前，请先在新建或已有的 Issue 中与维护者讨论。举例说明应用将如何使用它、现有控件已经支持什么，以及默认行为应该是什么。
涉及交互时，请分别说明用户完成操作和取消操作后的结果。

设计新控件时，请考虑键盘导航、焦点、无障碍访问、本地化和主题切换，并遵循[控件研发规范](docs/engineering/development/control-development-guidelines.md)。
同步更新[控件文档](docs/engineering/contributing/control-documentation-guidelines.md)，使用 `ShowCasePanel` 和 `ShowCaseItem`
添加 [Gallery 示例](docs/gallery/authoring/gallery-showcase-design-pattern.md)。需要独占一行的示例设置 `IsOccupyEntireRow="True"`。

## 验证改动

对比改动前后的表现。验证单个控件的行为或 Gallery 示例时，请使用临时用例，在最终模块验证前清理这些用例及其配套文件。
常驻单元测试用于保护框架共享机制的契约。需要长期验证资源释放的场景归入[资源生命周期专项](docs/engineering/development/resource-lifecycle-testing.md)。
测试去留和验证记录的要求见[单元测试与验收规范](docs/engineering/development/test-value-and-lifecycle.md)。

以 DatePicker 为例，先预览验证计划，再执行选中的检查。
请将路径替换为实际改动的模块。涉及多个模块时，可以重复传入 `--path`。

```bash
python3 scripts/verification/test.py plan --scope iterate --path src/AtomUI.Desktop.Controls/DatePicker
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/DatePicker
```

查看报告中列出的覆盖缺口和[专项检查](docs/engineering/workflows/affected-verification.md)。
例如，修改注册机制或动态访问逻辑时，可能需要验证[裁剪或 NativeAOT 发布](docs/engineering/development/aot-programming-guidelines.md)。
修改文档时，请预览 Markdown 并逐一检查改动过的链接。

## 代码风格与兼容性

- 遵循 [`.editorconfig`](.editorconfig) 和[代码风格规范](docs/engineering/development/code-style-guidelines.md)。
  C# 控制流语句即使只有一行也要使用大括号。AtomUI 自有的布尔属性以 `Is` 开头。
- 可重写的回调用 `On`，跨对象通知用 `Notify`，订阅事件的私有处理器用 `Handle`。
  公开 API 使用英文编写 [XML 文档注释](docs/engineering/development/code-comment-guidelines.md)。
- 样式和模板绑定在行为和性能上等价时，使用 AXAML 的 `ControlTheme` 声明。`Transitions` 放在样式的 Setter 中。
- 保持公开和受保护的 API、AXAML 用法、主题资源键及可观察行为兼容。
  如需引入不兼容变更，请先取得维护者同意，在 PR 中说明影响范围、迁移步骤和弃用 API 的替代方案。

## 提交 PR

每个 PR 聚焦一个目标。提交信息应清楚说明变更意图，例如 `fix(DatePicker): restore focus when the popup closes`。
避免混入无关的格式调整。
只暂存准备提交的文件，然后检查暂存内容。

```bash
git diff --cached --check
python3 scripts/verification/test.py audit --staged
```

向 `release/6.0` 提交 PR 时，GitHub 会自动填入 [PR 模板](.github/PULL_REQUEST_TEMPLATE.md)。
请删除不适用的章节，说明这次改了什么、执行了哪些验证、结果如何、还有哪些未验证项，以及希望评审者重点关注的地方。
涉及界面变化时，可以附上改动前后的对比图。
每个已解决的 Issue 用 `Fixes #123` 关联。仅供参考、需要保持开放的 Issue 用 `Refs #456` 关联。

如果使用 AI 辅助，请通读完整差异和 PR 描述，亲自核实验证结果，并回应评审中的问题。
使用编码代理时，请让它先阅读[仓库协作说明](AGENTS.md)。

## 行为准则

在 Issue、讨论区和代码评审中，请遵守 [AtomUI 行为准则](CODE_OF_CONDUCT.zh-CN.md)。
