# Linux Gallery 并发采样 SIGSEGV 复验

2026-12-19 至 12-20 · Ubuntu 26.04.1 LTS x86-64 · 内核 `7.0.0-43-generic` · 时间按 UTC+8 记录

关联 [v6.4.0 桌面视觉验收](2026-12-19-v6.4.0-visual-acceptance.md)。在 AtomUI `6c521cedaf` 和相邻 GalleryKit `55048f8` 的工作区修改上验证。使用 .NET SDK 10.0.301、Microsoft.NETCore.App 10.0.9、Avalonia 12.2.2 和 Debug 桌面宿主。

**根因未定位，修复未完成。** 专项复验的 57 个实机窗口进程和 24 个 Xvfb 对照进程均以 0 退出。原始三次故障均落在 CoreCLR 后台 GC 线程，尚无证据能把原因归到特定控件、采样代码或运行时。此项继续列为 v6.4.0 发布风险。

## 原始故障

将系统 Apport 记录的进程、信号、时间和可执行文件与内核日志的故障线程及指令字节进行匹配。三次均在 `.NET BGC` 线程发生读取错误。表中导航为脚本当时最后发出的请求。

| 发生时间 | Gallery PID / 故障 TID | 最后导航 | 模块文件偏移 | 访问地址 |
|---|---|---|---|---|
| 21:28:43.876 | 2502390 / 2502456 | 英文 Lyra 标准浅色，OverviewPage → CommunityPage | `0x5d5df4` | `0x7f0d41293b20` |
| 21:32:29.121 | 2502988 / 2503049 | 葡语 Lyra 标准深色，Upload 语义页 → Transfer | `0x5ece19` | `0x0` |
| 21:32:58.951 | 2505870 / 2506125 | 繁中 Nora 紧凑浅色，Card 语义页 → Collapse | `0x3e45e5` | `0xb0` |

三处指令字节与本机 `libcoreclr.so` 10.0.9 的对应偏移一致。以 Microsoft 符号服务器中相同 ELF Build ID `7bc0cb44b93802d3effdaf97f1fb8b89e9eaac2d` 的调试文件解析。可执行段的虚拟地址比文件偏移大 `0x1000`，使用 `llvm-addr2line-21 -fCie libcoreclr.so.dbg 0x5d6df4 0x5ede19 0x3e55e5` 还原内联关系。

| 故障 | 所在函数与内联路径 |
|---|---|
| 1 | `WKS::gc_heap::background_mark_simple1`，`gc.cpp:28619`，经 `my_get_size` 读取对象方法表标志 |
| 2 | `WKS::gc_heap::background_ephemeral_sweep`，`gc.cpp:46580`，经 `my_get_size` 读取对象方法表标志 |
| 3 | `MethodTable::GetLoaderAllocatorObjectForGC`，`methodtable.cpp:8849`，内联到 `ModuleBase::GetLoaderAllocator` |

系统当时未保留这三个 Gallery 进程的转储。上述结果仅定位故障指令和内联调用关系，缺少更早的对象写入历史。21:30 的系统采样区间平均 CPU 空闲率为 0.60%，当时可用内存约 23.9 GiB。该时段内核日志没有记录 OOM 终止 Gallery。

12 月 20 日对照 dotnet/runtime 的 [v10.0.9 gc.cpp](https://github.com/dotnet/runtime/blob/v10.0.9/src/coreclr/gc/gc.cpp) 与 [release/10.0 gc.cpp](https://github.com/dotnet/runtime/blob/release/10.0/src/coreclr/gc/gc.cpp)，以及两个版本的 [v10.0.9 methodtable.cpp](https://github.com/dotnet/runtime/blob/v10.0.9/src/coreclr/vm/methodtable.cpp) 和 [release/10.0 methodtable.cpp](https://github.com/dotnet/runtime/blob/release/10.0/src/coreclr/vm/methodtable.cpp)。忽略空行和行首尾空白后，表中三个外层函数体逐行一致。此项未覆盖内联依赖、调用方和其他运行时变更，不能据此判断更换补丁版本的效果。

## 可见窗口压力复验

正式宿主 `AtomUIGallery.Desktop --windowing-platform x11` 在当前桌面 XWayland `:0` 显示可见的 1,300 × 900 DIP 窗口。临时启动钩子通过正式窗口命令切换语言、设计风格、明暗、密度、导航和语义页签。每次启动核对 PID、窗口句柄、可见性、缩放、运行时和控件库 SHA-256。启用进程级崩溃转储，保留默认工作站后台 GC。未改系统转储配置。

英文路径每轮检查两个普通页。葡语和繁中路径分别检查两个普通页及两次语义页切换。混合路径每轮依次走完六个页面，共十次画面采样。通过 XGetImage 按窗口读取像素并编码 PNG。高压模式会在桌面合成前收到上一帧，以下计数用于衡量崩溃复现负载，不重复计为视觉验收通过数。

| 日期 | 负载 | 并发窗口 | 进程数 | 导航次数 | 采样次数 | 退出码为 0 |
|---|---|---:|---:|---:|---:|---:|
| 12-19 | 三条路径分别重复 40 轮，200% 缩放 | 3 | 3 | 240 | 400 | 3 |
| 12-19 | 混合路径各 25 轮，200% 缩放 | 6 | 6 | 900 | 1,500 | 6 |
| 12-19 | 混合路径各 15 轮，共用 2 个逻辑核 | 4 | 4 | 360 | 600 | 4 |
| 12-19 | 8 批冷启动，每个进程走对应路径 3 轮 | 4 | 32 | 192 | 288 | 32 |
| 12-20 | 按原顺序逐页，布局前等 240 ms | 4 | 4 | 328 | 600 | 4 |
| 12-20 | 逐页并记录 GC 事件，布局前等 130 ms | 4 | 4 | 328 | 600 | 4 |
| 12-20 | 同配置逐页，附加托管内存分配 | 4 | 4 | 328 | 600 | 4 |
| 合计 | | | 57 | 2,676 | 4,588 | 57 |

后五组按 100% 缩放平铺。逐页测试的每个进程依次打开 82 页，另切换 68 次语义页签。核对目标页面可见、语义说明已挂载且非空。校验本次工作区的 `AtomUIGallery.dll`、`AtomUI.Desktop.Controls.dll` 和 `AtomUI.GalleryKit.Desktop.dll` 与视觉验收报告中的最终哈希一致。上表各组均未复现 SIGSEGV。

### GC 事件对照

两组均使用逻辑核 3、14、25、31，英文两个窗口，葡语和繁中各一个。每个进程设置 `DOTNET_PROCESSOR_COUNT=2`、`LIBGL_ALWAYS_SOFTWARE=1` 和 `LP_NUM_THREADS=2`。加压组同时循环分配 2 MiB 数组和成批的 8 KiB 数组，分别每轮等待 11 ms 和 5 ms。未强制调用 `GC.Collect`。

按 [Microsoft 的 GCStart 事件定义](https://learn.microsoft.com/en-us/dotnet/fundamentals/diagnostics/runtime-garbage-collection-events#gcstart_v2-event)区分类型，在单个进程内将相同序号的开始和结束事件配对后汇总。只计已配对事件。加压组有一个开始事件在统计时尚未收到结束事件。

| 组别 | 后台 GC 之外的阻塞回收 | 后台 GC | 后台 GC 期间的阻塞回收 | 已配对合计 |
|---|---:|---:|---:|---:|
| 普通 | 445 | 431 | 7 | 883 |
| 加压 | 1,417 | 705 | 249 | 2,371 |

两组覆盖了前台与后台回收重叠的情况。原始三次故障没有 GC 事件流，无法判断当时是否有此类重叠。

## Xvfb 崩溃对照

12 月 20 日 09:04:52 至 09:08:16，另按授权进行一轮非实机对照。24 个进程共用 8 个逻辑核，每个进程使用独立的 Xvfb 显示器（1,600 × 1,100，24 位色）和独立配置目录。按原始出错的三种配置各启动 8 个窗口。每组 4 个进程启用 GC 事件监听，其余 4 个不监听。保留默认工作站后台 GC，不附加合成分配压力。

恢复早期脚本的逐页顺序、首行校验块、截图保留与像素统计、PNG 写盘。每次激活后等 800 ms，更新布局后再等 60 ms，Masonry 额外等 1,400 ms。逐帧校验颜色标识以核对采样顺序。首行校验块会改变菜单间距，本组仅用于复现进程退出，不计入正式视觉验收。

| 配置 | 目标路径 | 普通页 | 语义页 | 返回首页 | 退出码为 0 |
|---|---|---:|---:|---:|---:|
| 英文 Lyra 标准浅色 | OverviewPage → CommunityPage | 656 | 544 | 8 | 8/8 |
| 葡语 Lyra 标准深色 | Upload 语义页 → Transfer | 656 | 544 | 8 | 8/8 |
| 繁中 Nora 紧凑浅色 | Card 语义页 → Collapse | 656 | 544 | 8 | 8/8 |

24 组截图校准的像素差均为 0、70、0。逐进程核对完整导航顺序和退出码，3,624 帧按顺序匹配，无需重采。含标签计数在内的 3,648 项脚本检查通过。12 个监听进程配对到 1,624 次后台 GC，期间发生 46 次阻塞回收。

原始批次按 52 个并发槽位调度，另有同期作业。这次使用最终工作区构建，限制在 24 个进程和 8 个逻辑核，未重建当时整机负载和进程调度。两天的专项复验共 81 个不同的 Gallery PID、8,212 次采样（不含校准帧），无新转储。不能从本次退出码推断原故障已消失。

## 取证与处置

临时启动器按进程启用 [.NET 崩溃转储](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/collect-dumps-crash)。后续重放可沿用下列设置，从仓库根目录运行。命令启动单个正式窗口，导航与并发负载需单独驱动。

```bash
dump_dir="$(mktemp -d /tmp/atomui-gallery-crash-XXXXXX)"
DOTNET_DbgEnableMiniDump=1 DOTNET_DbgMiniDumpType=2 \
DOTNET_DbgMiniDumpName="$dump_dir/fault-%p.dmp" \
DOTNET_CreateDumpDiagnostics=1 DOTNET_EnableCrashReport=1 \
  .artifacts/bin/Debug/AtomUIGallery.Desktop/net10.0/AtomUIGallery.Desktop --windowing-platform x11
```

再次发生时，先以 PID、线程号和时间关联导航、内核日志和转储，使用与运行时 Build ID 一致的符号还原完整线程栈并检查故障时的托管堆，再设计单变量复现。

专项结束后已核对 81 个进程的退出记录，确认 Gallery 和临时 Xvfb 均已退出，清除临时启动钩子、测试脚本、截图、符号文件、Xvfb 包和原始日志。本次专项仅更新两份验收记录，未改动产品代码、GC 策略或依赖版本，未增加常驻测试，未运行全量回归。
