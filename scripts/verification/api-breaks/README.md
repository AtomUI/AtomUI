# AtomUI API Breaks

发布工具面向 AtomUI 维护者。项目检查器供 `upgrade-project-atomui` 在消费项目中使用。
二者共用[清单契约](../../../docs/developments/specs/2026-12-20-api-breaks-manifest-design.md)。
运行环境为 .NET SDK 11 和 Python 3.10 以上，发布端还需要 Git 完整标签和 PowerShell 7。
从可信的 AtomUI 检出目录运行，以下命令在仓库根目录执行。Windows 可将 `python3` 换成 `python`。

## 生成与发布

1. 在 `reviews/<目标版本>.json` 中按已核实的基线版本添加 `commit`、`rules`、`comparison`、`reviewed`、`sources`。
   `commit` 填基线标签指向的完整 SHA。`rules` 只写客户需要的动作。`comparison`、`reviewed` 与 `sources` 初始均为 `{}`。
   涉及多个升级起点时分别给出比较结果。基线及目标包清单由对应版本的 `NuGetPackageProjects.ps1` 提供。
2. 确认 [发布审计](../../../docs/engineering/workflows/release-preparation.md)中的运行时、默认值、注册、资源、生成及部署风险。
   给每个规则加上双语指南锚点，例如 `<a id="upload-admission"></a>`。在两份 Changelog 中按
   [快捷链接格式](../../../docs/engineering/contributing/changelog-guidelines.md#迁移指南快捷链接)链接两份指南，并在各条变更中链接具体章节。
   先完成一次不推送的 Release 打包。
3. 运行生成命令。每个基线独立保存证据，默认在 `.artifacts/api-breaks/`。传入 `--baseline-dir` 可指定含完整旧包的平面目录。
   未指定时依次查找 NuGet 缓存和 nuget.org。运行前应还原并构建当前 Release 配置，保留 SDK 比较所需引用。

```sh
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -BuildType Release -PackageOutputDir .artifacts/candidate
python3 scripts/verification/api-breaks/release.py --packages .artifacts/candidate --generate
```

### 如何核对每条诊断

1. 将逐包 SDK 日志与旧包的公开声明对照。按包、框架及完整签名匹配，属性和事件访问器归到声明。接口或抽象成员新增时，从新包反查所属旧契约，同时记录新增成员。枚举值按旧枚举字段核实。重载、包或框架存在歧义时停止。遇到可空标记显示差异时逐一核对两个签名，仅在 `nullableDisplays` 中列出已确认的旧声明 ID。
2. 每条 CP 诊断必须命中当前框架内唯一的 `rename` 或 `review` 旧声明。声明类型、同名成员和包级规则都不能代替缺少的成员。唯一允许排除的是编译器生成的 AXAML 资源方法，按完整 ID 在 `excluded` 中逐个列出，并写明 `reason`。重复、同时命中规则或没有对应诊断的排除项均失败。
3. 检查 `coverage.jsonl`。每行依次为包名、诊断码、仅规范化框架路径的消息、各框架的处理结果。框架值依次为规则或排除 ID、旧声明 ID、新增契约成员 ID 或 `null`。归并前逐项比对原始诊断和处理结果，拒绝重复、漏项和额外项。`comparison.json` 保存归并行数和包含每个框架的完整原始集合摘要。审核后更新基线的 `comparison`，即使行数未变也要检查摘要。
4. 检查 `facts.jsonl` 中的补充事实。只有声明差异、资产、依赖、源码或退出的包等补充事实可经 `routes` 或包规则归类。按具体声明、`包名/事实种类`、包规则或包名路由的顺序核对。补充事实不能被排除。源码摘要只提示重新审核，行为、默认值和资源仍需主动核实。

`sources` 按组记录产品源码的摘要，只用 Git 即可核对。源码在审核后又有改动时，下列命令列出需要重审的分组、文件和新摘要。
Release 工作流在编译前先运行它，同时检查所有版本的双语指南和 Changelog 快捷链接，并校验目标版本的规则锚点。

```sh
python3 scripts/verification/api-breaks/release.py --sources-only
```

逐组审查 `receipt.json` 中变化的摘要及对应事实。摘要同时绑定规则内容与事实，排除项绑定理由。
仅将已确认的组写入 `reviewed`。不允许在 CI 中自动接受新摘要。重新执行 `--generate`，成功后提交审核文件、
双语指南及 `docs/releases/<目标版本>-api-breaks.json`。已比较且无破坏时保留该基线的空规则对象。
`--generate` 仅在所有检查成功后更新客户文件，省略参数只核对，`--stage` 额外复制到包目录。

```sh
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -BuildType Release -PackageOutputDir .artifacts/candidate -VerifyApiBreaks
```

Release 工作流核验并绑定包、客户文件和提交。额外声明严格兼容时传 `-PackageValidationBaselineVersion`。
历史版本回放应单独注明来源，不能据此声称旧标签已包含该文件。

## 核对消费项目

确认工具源码、客户项目及 MSBuild 导入可信。`scan` 不改客户源码，但 `ResolveReferences` 可能生成中间文件。
严格只读评估应使用现有证据或隔离副本。升级前先用原依赖完成锁定还原和基线构建。
从已核实的发布提交或已认证的发布产物取得清单及其预期 SHA-256。勿仅凭下载文件自算的摘要判定来源。

```sh
dotnet build scripts/verification/api-breaks/Symbols.csproj -c Release
checker=scripts/verification/api-breaks/client.py
manifest=docs/releases/6.4.0-preview.1-api-breaks.json
work=$(mktemp -d)
options=(--project "$project" --config Release --base 6.3.5 --target 6.4.0-preview.1
         --manifest "$manifest" --sha256 "$trusted_sha256" --state "$work/before.json")
python3 "$checker" scan "${options[@]}"
python3 "$checker" apply "${options[@]}"
```

上面的 Bash 示例中，`project` 为消费项目的绝对路径，`trusted_sha256` 为已核实的摘要。
`apply` 可选，须在旧引用仍生效时执行。它重新扫描并核对旧快照，只写所有目标框架结论一致的直接用法。
若同一文件参与其他项目或配置，先对每个消费方独立扫描，比较位置和声明。存在冲突时只做人工迁移。
保留首次扫描快照，针对已修改的文件再次应用旧快照会被拒绝。

- 每个项目、配置和版本段使用独立快照。多段路径可用 `route --base ... --target ...` 重复传 `--manifest`，
  用 `--symbol` 追踪旧声明。路径缺失或不唯一时停止自动处理。`route` 仅列候选路径，每一段都要单独核实来源。
- 检查器读取还原图、实际引用和编译项，核对 NuGet 内容摘要、归档与所选程序集，解析 C# 及可静态解析的 AXAML 属性。
  `hits` 按 ID 保留旧用法，`pending` 中的动态字符串、样式、模板或绑定需人工定位。检查器不能穷举反射、
  第三方预编译插件、源生成器运行时产生的用法、非 C# 项目或所有 RID。未覆盖部分单独报告。
- 升级生效的包版本并按项目策略还原，迁移 `review` 和 `package` 所涉及的代码、资源和部署方式。按位置重新绑定时，
  文件或行号发生变化需要人工复核。不要为使检查通过而重写旧快照。

```sh
python3 "$checker" verify "${options[@]}"
python3 "$checker" verify "${options[@]}" --evidence "$work/proof.json"
```

第一次 `verify` 编译全部目标框架并生成 `before.required.json`。有待核项目时返回非零。
本地 `proof.json` 保留同一 `snapshot` 和框架、规则 ID。每个核验名映射到 `{"file":"相对文件名","sha256":"文件摘要"}`。
复核记录需逐处列出已检查的位置和结论。核验名按 `review@文件:行:列:旧声明` 或 `review@包名` 区分。
同一位置上不同的旧声明分别提供结论。`?` 下的核验名使用位置和未能解析的原因。
证据文件中每项单独一行，例如 `PASS net8.0 tree-parent review@/app/Tree.cs:14:14:T:AtomUI.Desktop.Controls.ITreeItemNode`。
一个文件可包含多条结果。必须保留检查器给出的完整名称，包括文件路径。
行为测试应输出单独一行 `PASS net8.0 upload-admission uploadFailed` 等结果。失败或跳过使用 `FAIL`、`SKIP`。
同一事项的重复或矛盾结果、证据变化、缺项及未知检查均不会放行。检查器仅核对证据与当前快照的一致性，
不能替代对测试内容和人工结论真实性的审核。不得根据待核清单批量生成通过标记。
