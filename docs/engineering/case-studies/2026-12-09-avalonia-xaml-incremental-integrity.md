# Avalonia XAML 编译增量完整性排查与验证

日期：2026-12-09。当前规则由 `build/AtomUI.AvaloniaXamlIntegrity.targets` 与 `VerifyAvaloniaXamlCompilationTask` 维护，
按需验证入口为 `scripts/verification/avalonia-xaml-integrity/verify.py`。

## 现象

无头 Gallery 运行 Form 页面时崩溃，报 `No precompiled XAML found for …ColorPicker…GeneratedThemeAssetResource_208069AD05754941`。
共享输出 `.artifacts/bin/Debug/net10.0/AtomUI.Desktop.Controls.ColorPicker.dll` 与 Gallery 输出中的同名文件完全没有
`CompiledAvaloniaXaml` 类型，对该项目执行 `--no-incremental` 后恢复。当时多个 agent 在同一 worktree 中并发构建不同项目，
并有其他项目的源码刚被修改。

## 根因

Avalonia 12.2.1 的 `AvaloniaBuildTasks.targets` 不给 `CompileAvaloniaXaml` 声明 Inputs/Outputs，而是在
`AvaloniaPrepareCoreCompile` 中把它追加到 `TargetsTriggeredByCompilation`。Roslyn 的 `CoreCompile` 只有在本次真正执行
Csc 后才 `CallTarget` 这些 target。于是“该程序集已完成 XAML 编译”这一状态不在任何增量输入中：

1. 某次构建的 Csc 写出 `obj/.../X.dll`（此时仍包含未替换的 `AvaloniaXamlLoader.Load(this)`）。
2. 同一次构建在 XAML 编译完成前中止：`CompileAvaloniaXaml` 报错，或进程被取消/终止。
3. 之后任何普通构建都看到 `X.dll` 比所有 `CoreCompile` 输入新，跳过 `CoreCompile`，也就不会触发 XAML 编译；
   未编译的程序集被复制到 `bin` 和应用输出，构建成功，运行时才失败。只有改动该项目的输入或全量重建才会恢复。

共享 `.artifacts` 下的并发构建会自然地制造第 2 步：

- Avalonia 的 `AvaloniaDeleteRefAssemblyBeforeOutputCopy` 在每次构建（包括无改动的增量构建）中删除
  `$(TargetRefPath)`，即 `.artifacts/<Project>/obj/.../ref/<Project>.dll`，再由 `CopyRefAssembly` 复制回来（inode 改变、
  修改时间保留，所以下游不会失效）。另一进程此刻加载引用就会失败（`CS0006` 或 `AVLN9999 Could not find file`）。
- 两个进程同时编译同一项目时，一方的 XAML 编译读取另一方正在写的程序集或 PDB，报
  `AVLN9999 … being used by another process`。

`GeneratedThemeAssetResource_208069AD05754941` 是 `Themes/ColorPickerTheme.axaml` 的 FNV-1a 名称，生成器与
Build Task 对相同路径始终给出相同名称；类名漂移、生成 wrapper 漏入 `AvaloniaXaml`、复制了 Cecil 写入前的旧文件等假设都
不成立：坏程序集中整个 `CompiledAvaloniaXaml` 命名空间都不存在，而它在 obj 与 bin 中是同一个 Csc 输出。

## 变更

守卫位于 `build/AtomUI.AvaloniaXamlIntegrity.targets`，由 `build/AtomUI.Repository.targets` 导入，只作用于源码构建。
单独成文件是为了让按需验证脚本把它导入临时项目，而不引入整套仓库构建。判断全部基于程序集内容，由 toolchain 的
`VerifyAvaloniaXamlCompilationTask`（`src/AtomUI.Toolchain/Tasks/`）在独立 worker 进程中完成，不比较任何文件时间。
它的 `UsingTask` 只在这个仓库文件中注册，打包的 `AtomUI.Toolchain.Tasks.targets` 不变；适配器类仍在共享的
`AtomUI.Build.Tasks.Process.cs` 中，因为所有适配器与 worker 协议同处这一个源文件，包内没有注册它的 `UsingTask`，
消费者不会实例化它。新打出的包与 6.3.4 的布局一致，没有新增包内资产。

| Target | 时机 | 作用 |
| --- | --- | --- |
| `AtomUIRecompileUnverifiedAvaloniaXaml` | `BeforeTargets="CoreCompile"` | 程序集未验证时，向 `CustomAdditionalCompileOutputs` 加入一个永不存在的路径，`CoreCompile` 必然执行并经 Avalonia 原有钩子完成 XAML 编译；每次构建都把 stamp 登记为 `FileWrites` |
| `AtomUIRecordAvaloniaXamlCompilation` | `AfterTargets="CompileAvaloniaXaml"` | 两次读取程序集，确认含编译后的 XAML 且前后一致，才把其 MVID 原子写入 `obj/.../Avalonia/atomui-xaml-compiled.stamp`；否则不写 |
| `AtomUIVerifyAvaloniaXamlCompilation` | `BeforeTargets="AvaloniaDeleteRefAssemblyBeforeOutputCopy;CopyFilesToOutputDirectory"` | 未验证时以 `ATOMUIBUILD001` 失败，不复制，`obj/ref` 保持原样 |
| `AtomUIVerifyCopiedAvaloniaXamlCompilation` | `AfterTargets="CopyFilesToOutputDirectory"` | 只检查复制出的 `$(TargetPath)` 是否含编译后的 XAML；没有则删除该文件并以 `ATOMUIBUILD001` 失败 |
| `AtomUIVerifyAvaloniaXamlCompilationForPublish` | `BeforeTargets="ComputeResolvedFilesToPublishList"` | 与复制前检查相同，覆盖 `publish --no-build`；它也在 NativeAOT 的 `IlcCompile` 之前运行 |
| `AtomUIVerifyPublishedAvaloniaXamlCompilation` | `AfterTargets="CopyFilesToPublishDirectory"` | 发布目录中存在托管程序集时，同样只检查编译标记，没有则删除并失败 |

所有检查只在项目含 XAML（`AvaloniaXaml`/`AvaloniaResource` 中的 `.axaml`、`.xaml`、`.paml`）且 toolchain 任务程序集
已存在时运行；这两个条件在 `_AtomUIResolveAvaloniaXamlIntegrity` 中计算一次。没有 XAML 的项目不启动 worker。

“已验证”指：程序集可读、定义了 `CompiledAvaloniaXaml` 命名空间的类型，且 MVID 等于 stamp。Avalonia 用 Cecil 原地
改写程序集并保留 Csc 生成的 MVID，实测未编译与已编译的同一输出 MVID 相同，所以区分编译态必须看只有 XAML 编译器才会生成
的类型。stamp 仍然有用：它只在 `CompileAvaloniaXaml` 整体成功后写入，因此能识别“程序集已写出编译类型，但 XAML 编译器
在写引用程序集和 PDB 之前中止”的状态。读取失败（包括另一进程正在写）在重试后视为未验证，代价只是多编译一次；只有
worker 进程本身崩溃或无法启动时，适配器才会让构建失败。

一次强制重编译不只重编译该项目：XAML 编译器用 Cecil 重写引用程序集后，`CopyRefAssembly` 无法按 MVID 跳过复制，下游项目
看到更新的引用程序集，也会各自重新编译一次。

设计中排除的做法与原因：

- 比较写入时间：输出带未来时间或文件系统时间精度较粗时，touch 的触发文件不能使 `CoreCompile` 运行，守卫会永久报错；
  CI 缓存恢复的秒级时间同理。改为内容判断后这些情况都不再相关。
- 只在执行 XAML 编译的构建中登记 stamp：无改动构建不登记，`IncrementalClean` 会删除 stamp，导致隔一次构建就重编译并
  连带下游。stamp 现在每次构建都登记。
- 只在复制前检查：检查与 `Copy` 之间约 80 ms 内，另一进程的 Csc 仍可能改写 obj 中的程序集。复制后的标记检查关闭了这一
  窗口，因此任何成功的构建或发布都不会产出未编译 XAML 的程序集。

开销：每个含 XAML 的项目在无改动构建中启动三次 worker（编译前、复制前、复制后），XAML 编译后再一次，发布时再加两次。
副本中无改动的全解决方案构建为 8 个含 XAML 的项目共 24 次调用，任务累计耗时 3.2–9.7 s（5 次构建），分布在并行节点上；
同一构建中已有的 `GenerateThemeAssetWrappersTask` 为 8 次、约 2.2 s。负载较高的机器上整次构建耗时波动远大于此，未能得出
可信的墙钟差值。

stamp 缺失或来自旧实现时按未验证处理：升级后每个 Avalonia 项目会重新编译一次。

已知限制：

- Visual Studio 的 fast up-to-date check 不运行 MSBuild，因此在 VS 判定项目最新时守卫不会运行，自愈要等下一次实际
  执行的构建。命令行、Rider 与 CI 构建都经过 MSBuild。
- 未修改 Avalonia 的 ref 程序集删除逻辑：它用于避免 Cecil 去掉 `.mvid` 节后 `CopyRefAssembly` 的警告。同一项目被两个
  进程同时构建仍可能互相报错，这是共享输出树的固有限制；本修复保证的是不会成功产出未编译 XAML 的程序集。

## 验证结果

在 macOS、.NET SDK 11.0.100、Avalonia 12.2.1 上执行。ColorPicker 复现在 worktree 的独立副本中进行（不与其他构建共享
`.artifacts`）。“编译态”以 `ilspycmd -l c` 统计 `CompiledAvaloniaXaml` 命名空间下的类型数判断：正常的 ColorPicker 为 59，
坏程序集为 0。

| 复现 | 修改前 | 修改后 |
| --- | --- | --- |
| A 注入并发删除：ColorPicker 的 XAML 编译前删除 `AtomUI.Desktop.Controls` 的 `obj/ref` 程序集，然后普通增量构建 | 10/10：首次 `AVLN9999`，第二次成功但 obj 与 bin 均为 0 | 10/10：首次 `AVLN9999`，第二次报告未完成并重新编译，obj 与 bin 均为 59 |
| B 中断：Csc 写出程序集后立即 `kill -9` 构建，然后普通增量构建 | 10/10 成功退出且 obj 与 bin 均为 0 | 10/10 成功退出，obj 与 bin 均为 59 |
| C 复制前检查之前，把未编译 XAML 的程序集写回 obj | 静默复制 | 10/10 以 `ATOMUIBUILD001` 失败，bin 与 `obj/ref` 保持原样；重试成功且为 59 |
| D 复制前检查通过之后、`Copy` 之前，把未编译 XAML 的程序集写回 obj | 只有复制前检查时静默复制（第二轮评审复现） | 10/10 由复制后检查以 `ATOMUIBUILD001` 失败并删除 bin 中的副本；重试成功且为 59 |

连续无改动构建：副本中连续 6 次 `dotnet build AtomUI.slnx`，第 1 次因守卫变更重新编译，第 2–6 次 57 个 `CoreCompile` 全部跳过，9 个
Avalonia 项目的 stamp 始终存在，零警告零错误。旧的时间戳实现在无改动构建中被 `IncrementalClean` 删除 stamp，导致隔次重编译。

按需验证脚本 `scripts/verification/avalonia-xaml-integrity/verify.py`（临时 Lib + App 两项目，`--repeat 3`）：副本与 worktree 中 29 项检查全部通过；worktree 中经 `test.py check --id avalonia-xaml-integrity` 记录为 passed。

以 `--without-guard` 去掉守卫时 21 项检查失败、8 项通过（通过的是首次构建、无改动构建跳过 `CoreCompile`、制造未编译
程序集等前置步骤）。其中 16 项体现缺陷本身：中断与引用删除后的下一次构建成功但仍是未编译程序集（6），两种改写都被静默
复制（6，另有改写准备步骤 1），`publish --no-build` 发布了未编译程序集且之后不自愈（2），未来时间输出后的构建仍复制未编译
程序集（1）。另外 5 项只反映守卫缺席：无改动构建后没有 stamp（4），以及未输出“重新编译”提示（1）。

NativeAOT：第二轮评审在 `osx-arm64` 上确认发布检查先于 `IlcCompile` 运行，对未编译程序集执行
`dotnet publish --no-build -r osx-arm64 -p:PublishAot=true` 以 `ATOMUIBUILD001` 失败。

真实并发（无注入）：修改 `AtomUI.Desktop.Controls` 公开 API 后同时构建三个 ColorPicker 主题项目。修改前 4 轮中每轮都有
构建因 `AVLN9999 … being used by another process` 或 `CS0006 … obj/ref/AtomUI.Desktop.Controls.dll could not be found`
失败，证明上述第 2 步在共享输出树中会自然发生；这些轮次恰好由其他进程的成功编译覆盖，未留下坏程序集。

其他验证：worktree 中 `dotnet build AtomUI.slnx` 零警告零错误；`verify-build-task-isolation.ps1` 在 worktree 与新打出的 Generator 包上均
通过；新打出的 Generator、Desktop.Controls、ColorPicker 包经 `verify-package-layout.ps1` 与 6.3.4 布局一致，包内没有守卫文件，
打包的任务注册表不含新任务；iterate 范围 Build.Tasks 116 项、Generator 18 项测试通过，`test.py self-test` 144 项通过、
`audit` 无问题；`comments.py check` 通过。conditional registration 专项未执行：本次未改变注册、裁剪或发布转换。

```bash
python3 scripts/verification/test.py check --id avalonia-xaml-integrity -- python3 scripts/verification/avalonia-xaml-integrity/verify.py
dotnet build AtomUI.slnx
pwsh -NoProfile -File scripts/verification/verify-build-task-isolation.ps1
pwsh -NoProfile -File scripts/verification/verify-package-layout.ps1 -PackageDirectory <packed> -BaselineVersion 6.3.4
python3 scripts/verification/comments.py check
git diff --check
```
