# AtomUI Agent Guide

This file gives AI coding agents the stable entry points for working in AtomUI. Keep this file small. Put concrete, detailed rules in focused documents under `docs/`, then link them here.

## Project Profile

AtomUI is an Ant Design 6 style component system for Avalonia/.NET desktop applications. It contains runtime libraries, optional desktop control packages, source generators, icon/font packages, tests, and the AtomUI Gallery sample application.

```text
AtomUI/
├── src/
│   ├── AtomUI.Native             # Native platform window capabilities
│   ├── AtomUI.Core               # Cross-cutting runtime infrastructure
│   │   ├── Theme                 # Theme manager, token system, palette, styling
│   │   ├── Language              # Localization providers and language resources
│   │   ├── Animations            # Transitions, state initialization, Motion definitions and playback
│   │   ├── Controls/Icon         # Icon base types and rendering contracts
│   │   ├── Data                  # Resource and binding support infrastructure
│   │   ├── Media                 # Text/media helpers
│   │   ├── Reflection            # Explicit compatibility boundary for reflection helpers
│   │   └── Utils                 # Shared low-level utilities
│   ├── AtomUI.Controls.Shared    # Shared contracts and data infrastructure
│   ├── AtomUI.Controls           # Cross-platform base controls for mobile and desktop
│   ├── AtomUI.Desktop.Controls   # Desktop control library
│   │   └── DatePicker            # Representative localized control folder
│   │       ├── DatePicker.cs     # Control implementation
│   │       ├── DatePickerToken.cs
│   │       ├── CalendarView/     # Internal view primitives for the control
│   │       ├── Localization/
│   │       │   ├── en_US.cs
│   │       │   ├── zh_CN.cs
│   │       │   └── zh_TW.cs
│   │       └── Themes/
│   │           ├── DatePickerTheme.axaml
│   │           ├── DatePickerPresenterTheme.axaml
│   │           ├── RangeDatePickerTheme.axaml
│   │           └── DatePickerThemes.axaml
│   ├── AtomUI.Desktop.Controls.DataGrid
│   ├── AtomUI.Desktop.Controls.ColorPicker
│   ├── AtomUI.Desktop.Controls.Extras # Stable supplemental controls beyond Ant Design
│   ├── AtomUI.Icons.*            # Icon infrastructure and Ant Design icon package
│   ├── AtomUI.Toolchain          # Build tasks, shared build models, ILLink/ILC registration backends
│   └── AtomUI.Generator          # Roslyn source generators
├── controlgallery/              # AtomUIGallery and desktop host
├── tests/                       # Unit and regression tests
├── docs/                        # Architecture, engineering, Gallery, and control docs
├── build/                       # Build props and supporting scripts
└── resources/                   # Images and static resources
```

Important source boundaries:

- `AtomUI.Core`: theme, token, language, resources, animation, platform infrastructure.
- `AtomUI.Controls.Shared`: cross-control data contracts, collection views, shared state.
- `AtomUI.Controls`: common controls and primitives.
- `AtomUI.Desktop.Controls`: main desktop control package.
- `AtomUI.Desktop.Controls.DataGrid`, `AtomUI.Desktop.Controls.ColorPicker`, and `AtomUI.Desktop.Controls.Extras`: optional desktop packages.
- `AtomUI.GalleryKit.Desktop` and `AtomUI.GalleryKit.Desktop.Generator` are external NuGet dependencies of [AtomUIGallery](docs/gallery/overview.md).
- `AtomUI.Generator`: Roslyn source generators referenced as analyzers.
- `AtomUI.Toolchain`: one build-tool project with isolated Tasks/ILLink8/ILLink10 profiles and the ILC8 adapter recipe; never an application runtime dependency.
- `AtomUIGallery`: product branding, navigation, routes, showcases, localization, and platform hosts.

Mobile boundary: `AtomUI.Mobile.Controls` lives in the separate AtomUI.Mobile repository and consumes AtomUI packages from
NuGet. `AtomUI.Core`, `AtomUI.Controls.Shared`, `AtomUI.Controls` and `AtomUI.Native` grant it internal visibility; Mobile
architecture, controls and Gallery documentation are maintained in that repository.

## Instruction Structure

Do not let `AGENTS.md` become a rule dump. When adding durable guidance:

1. Put narrow, concrete constraints in the most relevant document under `docs/`.
2. Link that document from this file only when it is a common entry point.
3. Prefer a new focused document over expanding this file when the rule applies to one subsystem or workflow.
4. Keep this file limited to project context, routing, and non-negotiable collaboration expectations.

## Required Reading

Read the relevant document before touching the corresponding area:

- Overall architecture: [docs/architecture/overview.md](docs/architecture/overview.md)
- Module boundaries: [docs/architecture/foundations/dependency-graph.md](docs/architecture/foundations/dependency-graph.md)
- Build-tool ownership and profiles: [docs/modules/toolchain/overview.md](docs/modules/toolchain/overview.md)
- Mobile (separate repository) entry: [docs/architecture/systems/mobile/overview.md](docs/architecture/systems/mobile/overview.md)
- Localization target architecture: [docs/architecture/systems/localization/overview.md](docs/architecture/systems/localization/overview.md)
- AI collaboration and bug-fix discipline: [docs/engineering/contributing/agent-guidelines.md](docs/engineering/contributing/agent-guidelines.md)
- Core unit tests, temporary control validation, and mandatory feature/bug-fix acceptance in the [unit testing and acceptance standard](docs/engineering/development/test-value-and-lifecycle.md).
- Long-lived per-control leak scenarios, resource ownership and release evidence in the [resource lifecycle testing standard](docs/engineering/development/resource-lifecycle-testing.md).
- Reference project source lookup: [docs/engineering/contributing/reference-project-source-guidelines.md](docs/engineering/contributing/reference-project-source-guidelines.md)
- Branch and worktree management (hard constraint): [docs/engineering/contributing/branch-and-worktree-guidelines.md](docs/engineering/contributing/branch-and-worktree-guidelines.md)
- AOT and trimming architecture: [docs/architecture/foundations/aot-and-trimming.md](docs/architecture/foundations/aot-and-trimming.md)
- TypeMap registration pipeline: [docs/architecture/foundations/aot-typemap-registration.md](docs/architecture/foundations/aot-typemap-registration.md)
- Control, Token and resource registration contracts: [docs/architecture/foundations/control-registration-contracts.md](docs/architecture/foundations/control-registration-contracts.md)
- Font extension packages (`AtomUI.Fonts.*`) contract: [docs/reference/typography/font-extension-specification.md](docs/reference/typography/font-extension-specification.md)
- Browser fine trimming backend: [docs/architecture/foundations/aot-browser-linking.md](docs/architecture/foundations/aot-browser-linking.md)
- Control registration generator: [docs/modules/generator/control-registration.md](docs/modules/generator/control-registration.md)
- AOT programming, dynamic data, source generators: [docs/engineering/development/aot-programming-guidelines.md](docs/engineering/development/aot-programming-guidelines.md)
- Compiler diagnostics: [docs/engineering/development/compiler-diagnostics-guidelines.md](docs/engineering/development/compiler-diagnostics-guidelines.md)
- [Code style](docs/engineering/development/code-style-guidelines.md) and [method naming by responsibility](docs/engineering/development/code-style-guidelines.md#方法命名). Use `On` for lifecycle and event callbacks, `Notify` for cross-object notifications, and `Handle` for private event handlers.
- Source comments: [docs/engineering/development/code-comment-guidelines.md](docs/engineering/development/code-comment-guidelines.md)
- AtomUI-owned Boolean properties must start with `Is`. New controls and new or changed control properties must follow [Control property forms and naming](docs/engineering/development/control-development-guidelines.md#控件属性形态与命名).
- Documentation structure and file naming: [docs/engineering/contributing/documentation-structure-guidelines.md](docs/engineering/contributing/documentation-structure-guidelines.md)
- Changelog and release notes: [docs/engineering/contributing/changelog-guidelines.md](docs/engineering/contributing/changelog-guidelines.md)
- For NuGet releases read the [release preparation rules](docs/engineering/workflows/release-preparation.md) and [release quality gates](docs/engineering/workflows/release-quality-gates.md).
- Apple iOS development environment: [docs/engineering/platforms/apple-ios/overview.md](docs/engineering/platforms/apple-ios/overview.md)
- Android engineering boundary (Host and commands unvalidated): [docs/engineering/platforms/android/overview.md](docs/engineering/platforms/android/overview.md)
- Gallery NativeAOT release flow: [docs/engineering/workflows/gallery-aot-release-workflow.md](docs/engineering/workflows/gallery-aot-release-workflow.md)
- Gallery page structure: [docs/gallery/authoring/gallery-showcase-design-pattern.md](docs/gallery/authoring/gallery-showcase-design-pattern.md)
- Gallery organization: [docs/gallery/authoring/organization.md](docs/gallery/authoring/organization.md)
- Resource lifecycle case study: [docs/engineering/case-studies/avalonia-dynamic-resource-memory-leak-case-study.md](docs/engineering/case-studies/avalonia-dynamic-resource-memory-leak-case-study.md)
- Non-Visual AvaloniaObject scoped resource host generator: [docs/modules/generator/scoped-resource-host-generator.md](docs/modules/generator/scoped-resource-host-generator.md)

## Agent Behavior

Detailed AI collaboration rules live in [docs/engineering/contributing/agent-guidelines.md](docs/engineering/contributing/agent-guidelines.md). In this file, keep only the short behavioral contract:

- Understand the affected module before changing code.
- Keep changes scoped to the user request and the ownership boundary.
- When the user asks to reference another project's source, follow the local-first lookup order in [Reference Project Source Lookup](docs/engineering/contributing/reference-project-source-guidelines.md) before using GitHub or relying on memory.
- Prefer root-cause fixes over trigger-point patches.
- Follow the [unit testing and acceptance standard](docs/engineering/development/test-value-and-lifecycle.md) for every feature and bug fix. Reserve permanent unit tests for framework core contracts. Remove temporary control tests after acceptance. Keep qualifying lifecycle demos and release assertions in the dedicated resource lifecycle suite. Record before/after evidence, test disposition, cleanup and final module verification.
- For hover, pointer, hit-testing, wheel, scrolling, clipping, or overlay bugs, preserve the original UX contract and follow the [UI input and scrolling bug discipline](docs/engineering/contributing/agent-guidelines.md#ui-输入与滚动-bug).
- Treat AOT compatibility as a first-class design constraint for new features and bug fixes.
- Follow the code style rule that C# control-flow bodies must always use `{}`; even a single-line body may not omit braces.
- Verify with tests or publish checks that match the risk of the change.
- Do not invoke Superpowers skills for this project. Follow the repository's documented implementation and verification workflows. Superseded instructions in older plans are historical guidance.

## 主题绑定优先强约束（本项目生效）

1. **ControlTheme 优先**：Avalonia 控件的模板/样式类绑定（含 RenderTransform、Transitions、模板部件属性、伪类驱动的 Setter 等），只要同时满足以下全部条件，必须优先放在 AXAML ControlTheme 中声明，禁止先写成代码绑定：
   - ControlTheme 能表达该绑定（选择器 / Setter / 模板绑定可达目标元素）；
   - 逻辑效果与代码绑定完全一致（触发时机、状态条件、取值、动画行为）；
   - 性能无可测量差异。
2. **代码绑定是兜底**：仅当 ControlTheme 无法完成时（如目标元素在 Content 子树跨不进 `/template/` 链、依赖 internal 成员而 XAML 编译绑定不可见、目标值为运行时计算值、AOT 约束禁止反射绑定等），才允许放到控件代码中绑定，且必须在代码注释中写明 ControlTheme 不可行的具体原因。
3. **迁移义务**：发现既有的代码绑定实际上可以等价迁移到 ControlTheme 时，在触及该文件的改动中一并迁移，不留“下次再说”。
4. **声明位置边界**：`Transitions` 必须声明在 ControlTheme 的 style setter 中，禁止直接写在 ControlTemplate 内容里——模板构建期元素尚未挂载 clock，会抛 NullReferenceException。

## Semantic PART 专用 Style 强约束（本项目生效）

1. **专用 Style 是唯一定制入口**：Semantic PART 改造中，Gallery 示例、文档示例与测试对语义部件的样式定制，必须使用源生成器产出的专用 Semantic Part Style 类（如 `FlyoutHostPopupRootStyle`、`TreeSelectPopupListStyle`）在 AXAML 声明式应用；禁止在 code-behind 获取目标节点后直接设置属性（Background / Foreground / Padding / CornerRadius 等）作为定制手段。
2. **专用 Style 不生效等于契约缺陷，不是限制**：生成的专用 Style 未命中目标节点时，说明 `SelectorRoute`（`/template/`、`>`、`>>` 组合器）与目标节点的真实树拓扑（模板内 / 逻辑后代 / 跨视觉根代码创建节点）不匹配，必须修正 route 并补可失败的命中测试；禁止把“生成 Style 无法命中”当作限制写进文档，或改用代码回退绕过专用 Style。
3. **验收专用 Style 形态**。新增或改写 Semantic PART 演示时，临时页面测试或快照必须断言专用 Style 类与关键 Setter 值存在、无以 Name / Loaded / Unloaded 事件处理器为特征的代码回退。验收后清理用例及专用快照。

详细规则见 [Semantic Part 系统设计](docs/architecture/systems/theming/semantic-parts.md)。

## 提交审查强约束（本项目生效）

1. **未经明确指令不得提交**：没有用户的明确要求，完成一个任务或模块的开发之后，必须先交用户审查；未通过审查前，禁止自行创建 git commit，同样禁止 amend、rebase 等改写已有提交的动作。
2. **验证照常、提交信息可先备好**：构建、测试、运行验证不受本条限制照常执行；提交信息可以预先准备好（如用 commit-msg 技能生成草稿），但执行提交必须等用户明确指令。
3. **例外仅限用户授权**：仅当用户明确要求提交（如“提交”、"commit"、“创建 commit”）或事先授权（如“这个任务做完直接提交”）时才可提交，且只提交授权范围内的工作，不顺手捎带未审查的改动。
4. **提交前必须审查注释。** 含代码变动的提交，必须按[注释规范的提交前检查要求](docs/engineering/development/code-comment-guidelines.md#8-提交前检查)核对最终暂存内容，检查通过后方可提交。
5. **执行本地测试准入检查**。提交前通过 `python3 scripts/verification/test.py audit --staged`，并遵循[本地提交检查](docs/engineering/development/test-value-and-lifecycle.md#32-本地提交检查)。该命令同时拦截暂存内容新增的源码注释违规，待办用 `python3 scripts/verification/comments.py list --path <目录>` 查看。禁止通过跳过 hook 或更改 hook 配置绕过拦截。

## 分支与 Worktree 强约束（本项目生效）

1. **主线开发**：主线是 `release/6.0`，默认直接在主工作区的 `release/6.0` 上开发；不得自行切换到其他分支。
2. **未经许可不得创建**：没有用户在对话中的明确许可，禁止创建任何分支或 worktree（含 `git branch`/`checkout -b`/`switch -c`/`worktree add`，以及 `EnterWorktree`、子代理 worktree 隔离等隐式创建方式）。技能默认要求隔离时，以本条为准。许可单次有效，只覆盖所申请的那个分支 / worktree。
3. **名称必须有明确含义**：分支名用 `<类型>/<范围>-<简述>`（如 `fix/datagrid-541-slot-offset`、`perf/navmenu-incremental-ownership`），worktree 目录名与分支名一致；禁止工具自动生成的随机名、哈希、纯日期/序号、`tmp`/`wip`，以及 `claude/`、`codex/` 等代理名前缀。
4. **完成即合并回主线**：经许可创建的分支与 worktree，开发完成并经用户审查授权提交后，必须合并进 `release/6.0`，在主线上验证通过，再删除 worktree 与分支；不得遗留、不得自行推送。

详细规则见 [分支与 Worktree 管理规范](docs/engineering/contributing/branch-and-worktree-guidelines.md)。

## 研发记录存放规范（本项目生效）

1. **只用 `docs/developments/`**：研发方案、实施计划与进度记录放在 `docs/developments/` 下（`specs/`、`plans/`、`progress/`）；禁止在 `.superpowers/` 或其他隐藏目录下写入任何内容。
2. **只存文字记录**：该目录只存放开发日志、任务规划与设计记录（Markdown），用于日后查询做过哪些调整、修复了哪些 bug。截图、录屏、视频、图片、TRX、二进制、构建产物、原始采样数据和日志转储一律禁止放入；视觉证据只写结论与必要的数值，媒体文件留在临时目录并在验证后删除。
3. **防止膨胀**：执行过程的临时产物（任务说明、评审 diff、评审包等）放在会话临时目录，完成后删除，不进入 `docs/developments/`。`.gitignore` 对该目录只放行 `.md`；新增非 Markdown 文件视为违反本约束。

## Common Commands

Use [affected verification](docs/engineering/workflows/affected-verification.md) as the default. The following sequence is a mandatory hard constraint for bug fixes and ordinary code changes:

1. For a bug, reproduce with an existing or temporary failing test; follow the documented manual-evidence exception only when automation is not feasible. Validate the fix, decide test disposition, and delete temporary tests and their dedicated artifacts before final verification.
2. Verify only the modules you changed in the final cleaned working tree, through `run --scope iterate --path ...` or an exact `dotnet test --filter`; every iterate run must name its module paths explicitly.
3. Do not run local `change` scope, affected-wide regression, or full regression on your own initiative. Focused tests are the execution gate; bug-fix completion additionally requires the test lifecycle and acceptance checks above.
4. Run `scripts/run-full-regression.sh` only when the user explicitly asks for it or during a release (`version-release`).
5. When a full run does happen and fails, let it finish and collect the complete failure list. Repair every failure with focused tests, then run one final full confirmation. Never rerun the full suite after each individual failure.

The verification CLI enforces scope restrictions, not test-value judgments or the complete bug-fix acceptance checklist. Local `change` scope requires an explicit branch base, local `full` scope is rejected, and focused iterate scope requires `--path`. CI may continue to use `--base`/`--tests-only` for selected or baseline jobs.

```bash
python3 scripts/verification/test.py plan
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Popup
python3 scripts/verification/test.py audit
# Only on explicit user request or during a release:
scripts/run-full-regression.sh
```

For CI or an explicitly requested committed-branch comparison, pass `--scope change --base <target-branch>`. Direct project commands below are for reproduction and module-focused diagnosis:

```bash
dotnet test tests/AtomUI.Controls.Shared.Tests/AtomUI.Controls.Shared.Tests.csproj --framework net10.0 --no-restore
dotnet test tests/AtomUI.Core.Tests/AtomUI.Core.Tests.csproj --framework net10.0 --no-restore
dotnet test tests/AtomUI.Desktop.Controls.DataGrid.Tests/AtomUI.Desktop.Controls.DataGrid.Tests.csproj --framework net10.0 --no-restore
dotnet test tests/AtomUIGallery.Tests/AtomUIGallery.Tests.csproj --framework net10.0 --no-restore
git diff --check
```

For NativeAOT Gallery validation:

```bash
pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath /tmp/atomui-gallery-aot-run -runtime osx-arm64 -buildType Release -publishAot true
```
