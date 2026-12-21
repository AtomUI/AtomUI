# 生成 API 与 NativeAOT 包消费回归

2026-12-20，在 `release/6.0` 的 `30eb16d1b` 基础上验证。对照为 `6.4.0-preview.1` 发布时的原始包。
修复组使用相同版本号、独立目录和独立缓存，按包内容哈希区分。没有推送 NuGet 或更改 AtomUI.Terminal。

## 复现和修复

| 问题 | 原始行为 | 修复与复验 |
| --- | --- | --- |
| RS0041 | 独立库在 .NET 8 有 5 条，.NET 10、11 各 3 条。三个生成器语义测试均读到 `NullableAnnotation.None` | 资源键、语言注册、控件规则注册输出显式启用可空上下文。验证 `GetResourceKey` 返回值、三个 `Register` 的 `builder` 参数和 `Package` 属性均非空，`ResolvePackage()` 返回值可空 |
| IL2037 | 在 .NET 8 的 osx-arm64 NativeAOT 中，`IGlobalClock` 的 `Interfaces` 依赖未解析。程序仍能运行 | 移除多余的接口元数据依赖，保留常量类型查找和两个精确字段依赖。分别验证未注册、订阅、时间戳和释放 |
| .NET 11 发布模式 | 完整裁剪后程序可启动，但 `IsTrimmed=false`。NativeAOT 响应文件也缺少两个注册开关 | 在工具链收集特性开关前执行[注册目标](../../../build/AtomUI.Registration.targets)。复核裁剪后运行值及 NativeAOT 的两个特性开关 |

生成成员的 Roslyn 元数据复查覆盖每个框架的 26 个产品程序集。下表是本次检查的目标方法、取值方法和返回位置，
没有覆盖任意公共 API 的所有嵌套类型。Terminal 原报告的 184 条是另一组工程的编译诊断，两者不能相加。

| 框架 | 检查成员数 | 原包未标注 | 修复后未标注 | 普通构建 / 完整裁剪 / NativeAOT |
| --- | ---: | ---: | ---: | --- |
| net8.0 | 231 | 230 | 0 | 通过 / 通过 / 通过 |
| net10.0 | 243 | 206 | 0 | 通过 / 通过 / 通过 |
| net11.0 | 243 | 206 | 0 | 通过 / 通过 / 通过 |

## 验证范围与后续

- 通过正式脚本从干净源码目录构建 33 个 Release 包。发现 .NET 11 问题后，复用已编译程序集重新打包并校验 33 个包。
  逐项比对归档内容，仅 10 个包内的 `buildTransitive/AtomUI.Registration.targets` 发生变化。11 份生成器 DLL 哈希一致。
- 用 .NET SDK 11.0.100、Avalonia 12.2.2、PublicApiAnalyzers 5.6.0 按框架分组运行[包诊断专项](../../../tests/AtomUI.Registration.Fixtures/verify_package_diagnostics.py)。
  因外部下载中断，额外使用本地第三方依赖源。所有 AtomUI 依赖均从同一批候选包还原，逐个核对来源及哈希。
  九格均启动成功、无警告，控件模板可用，主题切换后容器背景从白色变为 `#ff141414`。
  专项的链接器和调试符号配置见[接入验收](../../engineering/workflows/release-quality-gates.md#adoption)。
- 生成器及构建契约 145 项、Core 动画及资源键 13 项、构建任务 31 项，均通过且无跳过。保留框架级断言和独立消费夹具。
  反例覆盖旧包、分析器停用、缺包、包替换、重复记录、清单摘要、提交和还原源不匹配。
- 使用修复包和旧的 `~` 基线重建 .NET 8 样例，出现 5 条 RS0036。下游升级后应逐项审核未发布 API 基线，
  保持 `ResolvePackage()` 可空，重新执行自身的编译、打包与部署验证。
- 本地日志与按框架分组的回执保存在 `.artifacts/verification/package-diagnostics.Pplh7OFM/`。
  未运行全量回归、其他 RID 或远程发布演练。专项通过不构成六道门禁的完整放行结论。
