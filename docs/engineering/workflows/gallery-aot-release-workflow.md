# Gallery NativeAOT Release Workflow

这份文档记录 Gallery 发布 workflow 的 NativeAOT 开关、发布脚本职责和验证规则。平台 NativeAOT 工具链细节仍以 [Windows NativeAOT 发布](../platforms/windows-native-aot-publish.md)、[Linux NativeAOT 发布](../platforms/linux-native-aot-publish.md) 和 [AOT 编程规范](../development/aot-programming-guidelines.md) 为准。

## 目标

Gallery 发布管理员手动运行 `.github/workflows/release-gallery.yml` 时，可以选择是否使用 NativeAOT 发布。正式发布默认使用 NativeAOT；取消勾选只用于临时排障或兼容性验证。

## 与库发布的边界

Gallery 使用自己的版本、标签、测试和 GitHub Release。版本由[版本文件](../../../controlgallery/Versions.props)维护，
说明见 [Gallery 文档](../../gallery/overview.md#接入-gallerykit)。库的回归、门禁和 NuGet 发布不构建、不还原 Gallery。

发布前先将 `GalleryAtomUIVersion` 和 `GalleryKitVersion` 设为已上线的版本。安装包任务依赖
[Gallery 验证工作流](../../../.github/workflows/verify-gallery.yml)通过。该工作流在涉及 Gallery 的 PR 中也会运行，
使用仓库内的库源码，不能代替对安装包本身的检查。

## Workflow 输入

`release-gallery.yml` 的 `workflow_dispatch.inputs` 包含：

```yaml
PublishAot:
   description: 'Publish Gallery with NativeAOT'
   type: boolean
   default: true
```

所有 Gallery 平台发布任务都把该输入传给 `controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1`：

```powershell
-publishAot '${{ inputs.PublishAot }}' -usePublishedPackages '${{ inputs.UsePublishedPackages }}'
```

`UsePublishedPackages` 默认开启，安装包使用 nuget.org 上的 AtomUI 包。关闭后使用仓库内的库源码，仅用于试构建。

## 可选的 GitHub Release

`CreateGitHubRelease` 默认关闭。仅构建时，六个平台产物仍可从 Actions 下载。开启后使用以下输入。

- `TargetBranch` 填已存在的 Gallery 标签，例如 `gallery-v6.4.0`。标签必须与该提交的 `GalleryVersion` 一致。
- `BuildConfiguration` 选 `Release`，`PublishAot` 和 `UsePublishedPackages` 选 `true`。

准备 Job 解析标签并固定提交，六个平台 Job 都构建该提交。全部成功后，独立发布 Job 下载同一次运行的六个
artifact，核对版本、架构文件名和构建后缀。只有发布 Job 拥有 `contents: write`。

新建的 Release 先保存为草稿。脚本上传六个安装包和双语 `Gallery-README.md`，逐个比对 GitHub 返回的 SHA-256，
通过后公开 Release，不将其标为仓库的 Latest。同标签已有公开 Release 时，可补齐缺少的文件并保留其正文。已有同名文件的哈希不同时会报错。
本流程创建的草稿可在失败后只重跑发布 Job，复用原产物。手工维护的草稿由其维护者发布。

## 安装包打包脚本

安装包由仓库内 `controlgallery/AtomUIGallery.Desktop/scripts/packaging/` 的 PowerShell 脚本生成，不依赖外部私有工具，
也不需要跨仓库 checkout 的 token：

| 脚本 | 产物 | 平台 |
| --- | --- | --- |
| `New-GalleryZip.ps1` | `{Name}-{Version}.{BuildStamp}-{rid}.zip`，仅含 `*.exe` 与 `*.dll` | Windows |
| `New-GalleryAppImage.ps1` | `{Name}-{rid}-{Version}.{BuildStamp}.AppImage` | Linux |
| `New-GalleryDmg.ps1` | `{Name}-{Version}.{BuildStamp}-{rid}.dmg`，可选 `-CertIdentity` 签名 | macOS |

三个脚本共用 `GalleryPackaging.Common.ps1`，参数为 `-ConfigPath`（`PublishToLocal.ps1` 输出的 `config/InstallerConfig.xml`，
仓库模板中的 `__VERSION__` 和含换行的配置值会被拒绝）、`-PackagesPath`、`-OutputPath`、`-Runtime`、`-BuildStamp`。
`release-gallery.yml` 的 `Prepare` job 按 UTC 计算一次 `MMdd` 构建后缀并传给全部平台 job，同一次发布的产物后缀一致；
CI（`GITHUB_ACTIONS=true`）中缺少 `-BuildStamp` 直接失败，本机运行省略时取当前 UTC 日期。后缀插在版本最后一个点之后的
数字后面，与原打包工具一致：`6.2.10` → `6.2.10.1030`，`6.0.0-rc` → `6.0.0.1030-rc`，`6.2.0-beta.1` → `6.2.0-beta.1.1030`。

外部工具（appimagetool、linuxdeploy、AppImage type2-runtime、create-dmg）在 `packaging-tools.json` 中固定版本与 SHA256，
脚本下载后校验，不使用 `continuous` 构建或未锁定的 Homebrew 版本。appimagetool 通过 `--runtime-file` 使用清单中的
runtime，否则它会自行下载 continuous runtime 并嵌入 AppImage。create-dmg 按 tag 下载仓库原始文件（脚本、`support/`
模板与仓库哨兵文件 `.this-is-the-create-dmg-repo`，缺少哨兵时它不会读取同目录的 `support/`），逐个校验，不依赖 GitHub
动态生成的源码包校验和。下载对任何失败最多重试 3 次。工具下载到每次运行独立的目录（CI 为 `RUNNER_TEMP` 下），运行结束删除。
升级工具时只修改该清单的版本、URL 与 SHA256，并完整运行一次 Gallery 发布 workflow 验证全部平台。

macOS 签名沿用既有顺序：`Contents/MacOS` 下文件按序号（Ordinal）排序逐个签名、主程序最后，再签 bundle，最后
`codesign --verify --deep --strict`。签名身份经步骤环境变量 `CERT_IDENTITY` 传入脚本，不直接插值进脚本文本；CI 传
`-RequireSignature`，缺少身份时失败而不是产出未签名 DMG。本机无法授权 Finder 自动化时可加 `-SkipFinderLayout` 跳过 DMG
窗口布局，CI 不使用。

## 发布脚本职责

`PublishToLocal.ps1` 统一处理 AOT 和非 AOT 两条路径。
脚本先检查发布模式与输出路径，再清理旧产物。输出路径不能包含 `.`、`..`、通配符或指向目录的符号链接，
不能是文件系统根、用户主目录、仓库根及其上级；仓库内仅允许写入 `.artifacts/gallery_published` 或
`binaries/gallery_published` 的子目录。已有的非空输出目录须包含脚本写入的
`.atomui-gallery-publish-root` 标记，否则脚本拒绝覆盖。首次发布可使用不存在或为空的目录；
后续同一路径发布会替换先前由该脚本创建的产物。

当 `publishAot` 为 `true`：

- 要求 `buildType` 为 `Release`。
- 先执行显式 restore，并传入 `-p:Configuration=Release -p:GalleryPublishTrimmed=true -p:GalleryPublishAot=true`。
- `AtomUIGallery.Desktop.csproj` 将 `GalleryPublishTrimmed` 和 `GalleryPublishAot` 映射到本项目的发布属性。不要在命令行直接传全局 `PublishAot=true`，否则 source generator 等非最终可执行项目也会收到该属性，并可能触发 `NETSDK1207`。
- 检查 `project.assets.json` 包含 `Microsoft.DotNet.ILCompiler`，并存在目标 RID 对应的 restore target。
- 再执行 `dotnet publish --no-restore`，并显式传入 `-p:GalleryPublishTrimmed=true -p:GalleryPublishAot=true`。
- 检查输出目录里不存在普通 self-contained runtime 标志文件。

当 `publishAot` 为 `false`：

- Release 使用 self-contained single-file，并默认启用 ReadyToRun；`-publishReadyToRun false` 可构建对照产物。
  Debug 非 AOT 发布必须显式传 `-publishReadyToRun false`，避免误以为生成了 R2R。
- `AtomUIGallery.Desktop.csproj` 仅在 Gallery 发布入口把 `GalleryPublishReadyToRun` 映射到 SDK 属性，Toolchain 仍保持
  portable net10.0，不继承应用 RID/R2R。
- 该模式不作为默认正式发布形态。

脚本在两种模式开始前只清理当前 Gallery 应用 RID 中间目录里的 `linked/` 与 `R2R/`。SDK 的普通 `clean` 不会移除这两处；
从裁剪发布切换到未裁剪 R2R 时，旧的 ReactiveUI 产物曾让新调用方遇到 `MissingMethodException`。这些目录仅含可重建的
发布中间文件；清理不会触及源码、NuGet 缓存或 Toolchain 的独立输出。

## 产物校验规则

### 发布运行时版本

`controlgallery/Versions.props` 集中维护 Gallery 的安全 servicing 版本：Desktop 使用 `AtomUIGalleryRuntimeVersion`，
当前为 `11.0.1`，主版本跟随 Desktop 宿主的目标框架 `net11.0`；Browser 使用 `AtomUIGalleryBrowserRuntimeVersion`，当前为 `10.0.14`。
Desktop 的 self-contained 发布和 Browser 应用使用 `RuntimeFrameworkVersion` 选择运行时及匹配的 ILCompiler/ILLink 包，
而不是只覆盖编译器版本。两个宿主拒绝低于各自版本的显式覆盖；SDK 基线与普通 Desktop framework-dependent 开发配置保持原有选择方式。
`PublishToLocal.ps1` 未传 `-framework` 时读取 Desktop 项目求值后的目标框架。

修复进入最终 NativeAOT 可执行文件和 Browser runtime pack，必须重新发布；更新开发机共享运行时不能替换已经静态链接的产物。
验收检查 restore 图、实际使用的编译器/运行时包及最终启动，不以版本属性存在或审计输出安静代替。
裁剪工具 ILLink 也需要匹配的构建宿主运行时：Desktop 的 ILLink 11.0.1 需要 .NET 11.0.1 runtime（SDK 11.0.101 及以上），
Browser 的 ILLink 10.0.14 需要 .NET 10.0.14 runtime。
工具必须由实际包含该 runtime 的宿主执行；不改写 NuGet 工具的 runtimeconfig，也不以旧 runtime 冒充已修复版本。
旧 net8-only 包的混合 ABI 桥仍遵守[独立工具链能力边界](../../modules/toolchain/framework-routing.md)，不因 Gallery 的 servicing 版本更新放宽门禁。

NativeAOT 发布成功不只看 `dotnet publish` 退出码。脚本还会拒绝包含下列文件的输出目录：

```text
coreclr.dll
clrjit.dll
libcoreclr.so
libcoreclr.dylib
libclrjit.so
libclrjit.dylib
System.Private.CoreLib.dll
AtomUIGallery.Desktop.dll
```

这些文件出现时，说明产物很可能退化成普通 self-contained 发布。

## 平台前置条件

macOS 任务安装：

```bash
brew untap --force aws/tap azure/bicep
brew install openssl@3
```

create-dmg 不通过 Homebrew 安装，由 `New-GalleryDmg.ps1` 按工具清单下载。Finder AppleScript 布局偶发超时时脚本最多重试 3 次，
每次失败都清理中间的 `rw.*.dmg`；最终未生成 DMG 时任务失败。

GitHub-hosted macOS runner 可能预置 `aws/tap` 和 `azure/bicep`。Gallery 发布不依赖这些 tap，workflow 在安装包依赖前先 untap，避免 Homebrew tap trust 检查把无关第三方 tap 的预警或强制校验带进发布流程。

`AtomUIGallery.Desktop.csproj` 保留 Apple Silicon 和 Intel Homebrew OpenSSL linker 搜索路径。

Linux AppImage 任务安装：

```bash
sudo apt-get install -y fuse libfuse2 patchelf desktop-file-utils file clang zlib1g-dev
sudo apt-get install -y libxcb1 libxcb-shape0 libxcb-shape0-dev xvfb
```

`xvfb` 供 AppImage 冒烟测试使用；linuxdeploy、appimagetool 与 runtime 不再由 workflow 手动下载。

`clang` 和 `zlib1g-dev` 是 Linux NativeAOT 链接所需的本地工具链依赖。

`New-GalleryAppImage.ps1` 在调用 appimagetool 前就生成完整的 AppDir：根目录 `AppRun`（设置 `LD_LIBRARY_PATH`
到 `usr/lib` 后执行 Gallery）、`.desktop`、普通文件形式的 `.DirIcon`；iconset 各尺寸另放入
`usr/share/icons/hicolor/<N>x<N>/apps/AtomUIGallery.png`（linuxdeploy 缺少主题图标时会失败），linuxdeploy 之后把根目录
`AtomUIGallery.png` 还原为 512 像素原图；并统一权限（目录 755、文件 644，`AppRun`、主程序与
`usr/lib` 下共享库 755），以满足 appimagetool 的 AppDir 校验。AppImage 只打包一次，随后解包检查 `AppRun`、`.desktop`、
`.DirIcon` 与主程序。workflow 另外在 `xvfb-run` 下运行解包后的 `AppRun` 20 秒作为冒烟测试（`timeout -k 10s 20s`，进程不响应 SIGTERM 时强制结束）。
全部安装包上传步骤设置 `if-no-files-found: error`，打包未生成产物时发布失败。

## 维护检查

修改 Gallery 发布 workflow 或 `PublishToLocal.ps1` 后至少运行：

```bash
ruby -e 'require "yaml"; YAML.load_file(".github/workflows/release-gallery.yml"); puts "ok"'
pwsh -NoLogo -NoProfile -Command '$errors = $null; $null = [System.Management.Automation.Language.Parser]::ParseFile("controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1", [ref]$null, [ref]$errors); if ($errors.Count) { $errors | Format-List; exit 1 }'
pwsh -NoLogo -NoProfile -Command 'Get-ChildItem controlgallery/AtomUIGallery.Desktop/scripts/packaging/*.ps1 | ForEach-Object { $errors = $null; $null = [System.Management.Automation.Language.Parser]::ParseFile($_.FullName, [ref]$null, [ref]$errors); if ($errors.Count) { $errors | Format-List; exit 1 } }'
pwsh -NoLogo -NoProfile -Command 'Get-Content controlgallery/AtomUIGallery.Desktop/scripts/packaging/packaging-tools.json -Raw | ConvertFrom-Json | Out-Null'
pwsh -NoLogo -NoProfile -Command '[xml](Get-Content -Path "controlgallery/AtomUIGallery.Desktop/AtomUIGallery.Desktop.csproj" -Raw) | Out-Null'
git diff --check
```

真实 NativeAOT publish 仍需要对应 GitHub runner、签名 secrets 和平台工具链。
