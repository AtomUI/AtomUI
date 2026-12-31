# AtomUI 版本发布准备规范

本文档定义 AtomUI 版本发布的破坏性变更审计、发布准备、NuGet 可信发布流程和发布后缺陷处理策略。
候选包的验收范围和放行条件由 [NuGet 发布质量门禁规范](release-quality-gates.md)统一规定。
使用 `project-version-release` 技能时，须按两份规范核对本次发布的实际证据。

**正式发布只触发一次 Release 工作流。** 用户授权后，在同一次运行中完成打包、六道门禁验收、审批和推送。
仅在用户明确要求时单独演练。

## 适用范围

用户要求发布或准备 AtomUI 版本，或评审发布就绪时适用。正式 changelog 摘要仍由 `CHANGELOG.md` 与
`CHANGELOG.zh-CN.md` 维护；本文档只定义判定口径与门禁，不重复变更条目。

## 破坏性变更的定义

判定依据是**消费方可见的契约是否发生变化**，而不是「是否删除了 C# `public` 成员」。以下任一表面改变即视为破坏性变更：

| 表面 | 典型变化 |
| --- | --- |
| C# 公共 API | 类型、成员、签名、枚举值、默认行为 |
| MSBuild 契约 | `build/**` 属性、Target、`UsingTask` 注册方式、任务参数、Item/Property 名 |
| 包契约 | 目标框架、产物布局（`tools/`、`buildTransitive/`）、包 ID、交付文件 |
| 构建前提 | 所需 SDK/Runtime 版本、`global.json` |
| 运行时契约 | 设计 Token、主题键、资源键、AOT/trimming 行为 |

**构建工具与打包契约的变更同样属于破坏性变更，即使控件 API 完全不动。** 仓库已有先例：

- `docs/releases/6.1.4-api-changes.md`：构建任务路径覆盖 `AtomUILocalizationBuildTasksAssembly` 更名为
  `AtomUIBuildTasksAssembly`。
- v6.1.9：构建任务由 `netstandard2.0` 进程内加载改为 `net10.0` 单次进程执行，新增 .NET 10 SDK 构建要求，
  移除影子副本属性与目录布局。

## 强制审计步骤

1. 枚举破坏性候选项：

   ```bash
   git log <previous-tag>..HEAD --format='%h %s' | grep -E '!:'
   ```

   每个命中项都必须单独给出结论。带 `!` 的提交是仓库在提示存在破坏性变更，不得无证据忽略。

2. 按上表逐面比对 diff：C# 公共表面、`build/**`、包布局、TFM/SDK、运行时契约。

3. 证据规则：判定「非破坏性」必须**正面说明**该变更触及哪些表面、为什么消费方不受影响。
   只返回空结果的否定式检查（例如 `grep '^-.*public '`）**不构成证据**——它看不见 MSBuild、打包、
   TFM、SDK 变化，不得作为结论。

4. 先例核对：只要存在破坏性候选项，或改动触及 `build/`、打包或 TFM，先读最近一份
   `docs/releases/*-api-changes.md`，并在全部历史迁移文档中检索同类：

   ```bash
   grep -rln -iE 'build|packaging|msbuild|netstandard|net10|sdk|tools/' docs/releases/*-api-changes.md
   ```

5. 产出结论表并在发布提交前报告用户：

   | 候选项 | 是否破坏性 | 证据 |
   | --- | --- | --- |
   | `<commit / 变更>` | 是 / 否 | 触及的表面 + 为何消费方受影响或不受影响 |

## 机械化门禁

发布流程保留兼容性与包布局校验，另用清单核对每个迁移决定和对应的发布证据。

| 门禁 | 实现 | 覆盖表面 | 是否受 `!` 标记影响 |
| --- | --- | --- | --- |
| 包 API 校验 | `EnablePackageValidation` + `PackageValidationBaselineVersion`（`build/PackageValidation.props`，ApiCompat IL 级比对上一版） | `lib/` 公共 API、跨 TFM 一致性 | 否 |
| 包布局校验 | `scripts/verification/verify-package-layout.ps1` | `tools/`、`buildTransitive/`、`build/`、`lib/` TFM 集合 | 否 |
| API Breaks 清单 | [release.py](../../../scripts/verification/api-breaks/release.py) | 已审核的比较基线、逐包事实、迁移规则、双语锚点和客户文件 | 否 |

发布工作流的 Release 构建始终启用 `-VerifyApiBreaks`，包括只构建不推送的运行。它对审核文件中的每个基线运行包比较和布局校验。
额外传入 `-PackageValidationBaselineVersion` 表示声明向后兼容，严格校验仍须通过。不得用清单绕过兼容性失败。
日常 Debug 构建和独立本地打包不要求存在待发布的清单。

### 关键性质

- **各项门禁都不依赖提交的 `!` 标记**，观测的是产物事实，因此能拦住"漏打 `!`"的情况。6.1.9 的
  `tools/netstandard2.0 → tools/net10.0` 属于包布局门禁的覆盖范围；ApiCompat 看不到它（它只比对 `lib/` 程序集）。
- 基线包由发布脚本对每个发布包项目的 build 步骤隐式 restore 拉取（该 build 带 Release 配置与校验属性），随后
  `pack --no-build` 复用同一 restore。产品库的默认目标框架集合跨配置保持一致，但额外执行未带校验属性的
  `dotnet restore` 会丢失基线包信息。前置构建工具不施加产品 API 基线属性。TypeMap 目标工具清单与迁移状态见
  [构建与打包](../../architecture/foundations/build-and-packaging.md)。
- AtomUI 开启 `AvaloniaAccessUnstablePrivateApis` 后，`build/PackageValidation.props` 必须在 SDK 完成每个 TFM 的
  `PackageValidationReferencePath` 收集后追加 Avalonia 真实拆分程序集。任何 `Could not resolve reference` 都说明
  ApiCompat 引用图不完整；即使命令退出码为 0，也不能把该次运行作为包 API 门禁通过证据。
- 断言"无破坏"必须有正面证据；只返回空结果的否定式检查不构成证据。

### 有意破坏的处理

- **包 API 破坏**：不得用 ApiCompat suppression 让兼容性门禁通过。若公共 API 删除、成员删除或枚举值变化是产品要求，
  发布必须调整版本/基线策略，使该发布不再声明与被比较基线 API 兼容；否则包验证失败是正确结果。
- **包布局破坏**：在 `scripts/verification/package-layout-allowlist.json` 中按**基线版本 + 包 ID** 记录条目与
  `reason`。条目必须被当前比对实际命中，否则门禁失败，防止清单腐化。
- 两类确认都必须同时补 `docs/releases/<version>-api-changes.md` 迁移说明。

### 发布 API Breaks 清单

1. 按[操作说明](../../../scripts/verification/api-breaks/README.md)准备基线和候选包。核对前一版标签的提交与包清单，保留退出的包。稳定版和预览版基线分别审核。
2. 按事实审核根因、行为和迁移路径。每个客户规则 ID 对应双语指南中的一个同名锚点。每条 CP 诊断在每个框架下须有唯一的旧声明规则或列明签名及理由的 AXAML 生成方法排除项。禁止用整包或类型匹配替代缺失成员。包级规则只处理补充事实。仅显式、同签名、等价的属性和字段改名可自动应用。
3. 在发布提交前生成并纳入 `docs/releases/<版本>-api-breaks.json`。无已知破坏时保留已比较的空规则集，不为未比较的版本补空记录。新包的首次发布仍遵循 [PackageBaseline.ps1](../../../scripts/verification/PackageBaseline.ps1)。
4. 用 `-VerifyApiBreaks` 回放。比对 `coverage.jsonl` 逐项归属、`comparison.json` 原始诊断集合摘要以及 `receipt.json` 规则与事实摘要。审核摘要、候选包或锚点有差异时先检查证据，禁止直接覆盖审核摘要放行。

## 迁移文档门禁

- 审计发现任意破坏性变更时，**必须**创建 `docs/releases/<version>-api-changes.md` 与
  `docs/releases/<version>-api-changes.zh-CN.md`，写入 `docs/releases/overview.md`。
- 在两份 Changelog 的版本日期下方各放一行[双语快捷链接](../contributing/changelog-guidelines.md#迁移指南快捷链接)，
  直达该版本的中英文指南首页。各条破坏性变更保留对应语言的章节链接。
- `Breaking Changes` 组中每一条都必须对应迁移文档中的一个章节。无法对应时，要么补章节，要么记录用户确认的豁免理由。
- 审计未发现破坏性变更时不创建双语迁移指南，仍生成已核对的机器清单。

发布工作流在编译前运行 `python3 scripts/verification/api-breaks/release.py --sources-only`，
打包时通过 `-VerifyApiBreaks` 再次检查。检查覆盖所有已有指南的正式版和预览版，即使本次发布没有破坏性变更也会执行。
缺少任一语言的指南、版本条目或快捷链接，以及入口重复、位置错误或目标不符，都会阻止发布。

## 发版全量范围

发版使用 `scripts/run-full-regression.sh` 的默认项目集，不运行 `AtomUI.Localization.IntegrationTests`。
Gallery 独立发布，其测试不在默认项目集内，也不作为库的发版条件。流程见 [Gallery 发布](gallery-aot-release-workflow.md)。
只有用户明确要求该项目或 `--with-integration` 时才加入；发行范围涉及本地化、Generator、语言包或 `build/`
不构成自动追加理由。汇报时注明默认排除的范围，不将其视为发版缺口，也不因此补跑。
全量回归属于 G1。每次 NuGet 发布还须执行[独立消费者验证](release-quality-gates.md#consumers)和
[部署矩阵](release-quality-gates.md#deployment)，再按改动追加适用的平台专项。

## 发布就绪清单

- [ ] 破坏性审计完成，结论表已报告用户
- [ ] `build/Versions.props` 的 `AtomUIVersion` 是唯一版本来源，无散落硬编码
- [ ] 中英文 README 四处版本一致，Release Notes 段落已按本版本重写
- [ ] 中英文 CHANGELOG 同版本、同日期、同信息量，`Breaking Changes` 组在最前
- [ ] 迁移文档与 `overview.md` 链接齐备，双语快捷链接检查通过，逐项核对了对应语言的章节链接
- [ ] API Breaks 清单已生成，发布候选包重算结果与提交中的清单逐字节一致
- [ ] 对照上一版本完成包 API 和包布局校验。按「有意破坏的处理」记录 API 破坏与基线策略，以及获准的包布局例外。
- [ ] 默认项目集的全量回归通过（仅按用户明确要求额外包含端到端集成测试）
- [ ] 按[放行判定](release-quality-gates.md#decision)核对 G1–G6 汇总，全部必检项通过，证据与待推送的产物清单一致
- [ ] `git diff --check` 干净

## NuGet 可信发布

[AtomUI NuGet 发布 workflow](../../../.github/workflows/release-nuget-packages.yml) 是 `AtomUI/AtomUI` 正式推送
NuGet 包到 nuget.org 的入口。推包使用 GitHub OIDC 换取临时 NuGet 凭据。线上切换以首次获准的正式运行通过下述验收为准。

### 构建与推送

1. 正式发布需经授权，从 `release/6.0` 直接触发一次，显式设置 `PublishToNuget=true` 和 `BuildType=Release`。
   正式构建固定检出本次运行的 `github.sha`。`TargetRef` 须为 `release/6.0` 或本次运行的提交 SHA，
   其他值应在构建前报错。
2. 仅构建或独立演练时，保留手动触发表单的安全默认值 `PublishToNuget=false`。此时可用 `TargetRef`
   选择分支、标签或提交，构建 Job 完成验包并上传产物，推送 Job 跳过。只要求演练时，完成门禁核验后结束。
3. 构建 Job 调用 [BuildNuGetPackages.ps1](../../../scripts/BuildNuGetPackages.ps1)，按
   [正式包清单](../../../scripts/NuGetPackageProjects.ps1) 打包。包校验和本地 feed 验证通过后，上传本次运行的
   `.nupkg`、API Breaks 文件和产物清单。清单记录源码提交、包 ID、版本、包文件与 API Breaks 文件的 SHA-256。比较日志和审核依据独立保存。正式发布仍须满足本文的发布就绪门禁。
4. Release 演练和正式推送均须核验同一批候选包的[六道质量门禁](release-quality-gates.md#gates)。
   推送任务依赖 `VerifyReleaseGates` [自动汇总](release-quality-gates.md#receipts)成功，并须经审批人在 `production` 环境批准。
   未完成的检查按[接入验收要求](release-quality-gates.md#adoption)列为缺口。
5. 推送使用独立 Job，绑定 GitHub 的 `production` 环境，且仅此 Job 获得 `id-token: write`。该 Job 按构建 Job 给出的 ID 下载本次运行的
   artifact，并复核提交、包清单、文件哈希及目标版本状态，通过后才申请凭据。
6. 固定到官方发布版本的完整提交 SHA 来调用 `NuGet/login`。以 `chinware` 换取一小时有效的临时 API Key，
   将 `NUGET_API_KEY` 输出作为推包步骤的环境变量传入 `dotnet nuget push`，目标源为
   `https://api.nuget.org/v3/index.json`。凭据仅用于该步骤，换钥失败或任一推包命令失败时结束推送 Job。
   详见 [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)。
7. 全部包上线后，`CreateGitHubRelease` 用[发布说明脚本](../../../scripts/verification/github_release.py)在源码提交上创建 `v<版本>` 标签和 GitHub Release，
   内容取自中英文 Changelog。标签已指向其他提交时停止，不移动标签。批准推送即授权创建该标签和 Release。

### 信任策略

| 配置项 | 值 |
| --- | --- |
| GitHub 仓库所有者 | `AtomUI` |
| GitHub 仓库 | `AtomUI` |
| Workflow File | `release-nuget-packages.yml` |
| GitHub Environment | `production` |
| NuGet 包所有者和登录账号 | `chinware` |
| Scopes | **Push new packages and package versions** |
| 包范围 | NuGet 策略使用 `AtomUI.*`。workflow 按正式包清单逐包验证与推送。 |

`production` 的部署分支限定为 `release/6.0`，并设置必需审批人，允许发起人自行批准。正式包清单变更时，发布前同步复核 NuGet 策略范围。
如果策略显示 7 天待激活，在获准的首次发布窗口内激活，推包成功后确认状态为 `Active`。
详见 [GitHub 部署环境](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
与 [NuGet 策略激活](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing#policies-pending-full-activation)。

### 切换验收与失败重试

1. 首次接入可信发布或更改门禁放行条件时，静态检查 workflow，并验证从其他 ref 启动的发布、
   指向其他提交的 `TargetRef` 以及 `Debug` 发布均被拒绝。
2. 首次正式 OIDC 发布使用下一个已批准的新版本。推送前逐个核对目标包 ID 和版本，确认该版本尚未发布。
   推送后由工作流按清单向 [NuGet 包内容接口](https://learn.microsoft.com/en-us/nuget/api/package-base-address-resource)
   发送 HTTP HEAD 请求，确认各版本可用，并记录 Actions 运行及提交 SHA。
   发布完成和失败重试均不从 NuGet.org 下载本次版本的包做内容比对，也不在本机重复执行该步骤。
3. 部分推送失败时，核对原运行的推送记录，只重跑同一次运行的推送 Job，复用原 artifact。
   每次推送命令成功后记录该包文件名、构建 artifact ID 和清单 SHA-256。即使后续包失败，也会保存本轮的 `NuGetPush-*` 记录。
   重试仅跳过返回 HTTP 200 且同一构建已成功推送的包。只补推返回 404 的包，其他响应阻止推送。
   首次推送、仅重跑门禁或新构建遇到已有版本均停止。记录损坏或缺失时不能据尝试次数跳过冲突，须核对原运行日志。
4. 首次 OIDC 发布整批验收通过后，核对旧密钥的使用范围，再移除 GitHub 的 `NUGET_API_KEY` Secret 并在
   NuGet.org 撤销旧密钥。

## 发布后缺陷处理

- 标签一旦推送，默认**不移动**。发布后再发现缺陷（例如缺失迁移文档），默认在发布分支上追加提交做前向修复，
  并说明影响范围与用户可见后果。
- 只有在用户明确指示时才用 `git tag -f` 重打已推送标签，且不得静默执行；重打会改写已发布引用，需说明风险。
- 授权顺序：准备并验证 → 提交 → 打标签 → 推送/触发发布。禁止在破坏性审计完成前请求标签或推送授权。

## 反模式

- 用 `grep '^-.*public '` 的空结果宣告「无破坏性变更」。
- 把构建工具或打包契约变更当作「非公共 API」而不写迁移文档。
- 看到 `!` 标记的提交仍按普通 fix 处理。
- 在破坏性审计完成前提交、打标签或推送。
- 发现已推送标签有缺陷时直接 `git tag -f` 重打而不询问。
