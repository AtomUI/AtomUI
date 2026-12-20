# Win11 同帧卸载后 Avalonia 合成树保留兄弟节点

2026-12-20 · `release/6.0` · Windows 11 x64 10.0.26300 · .NET 10.0.8 · Avalonia 12.2.2 · `AntDesign.Light.Normal`

**[AtomUI 兼容处理](#atomui-兼容处理)已在官方 Avalonia 12.2.2 上通过原同帧用例。** [纯 Avalonia 示例](#单文件复现)仍可复现，[本地上游修复实验](#上游修复实验)独立记录。

[资源生命周期专项](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs#L27)登记在 `AtomUI.Desktop.Controls.ScrollViewer` 下，但 [Sibling](../../../tests/AtomUI.ResourceLifecycle.Tests/WorkflowCases.cs#L202) 实际构造的是 `Avalonia.Controls.ScrollViewer`。原始场景已证实存在强引用滞留，目前没有证据指向 AtomUI 的滚动逻辑。该问题独立于 Windows DWM 帧回调滞留。

## 最小复现

1. 在真实窗口中挂载 `StackPanel`。第一个子项为高 180 的 Avalonia ScrollViewer，内容为高 1600 的 Border。第二个子项为蓝色 48 × 48 的 Border。
2. 滚到底部并等到渲染完成，确认偏移量大于 50 且兄弟节点已加载。用弱引用跟踪后者。
3. 移除兄弟节点，滚回顶部，保留滚动控件的强引用。在同一轮 UI 操作里将父容器从窗口卸载。
4. 等待 600 ms，执行四轮推进窗口帧、完整 GC、等待终结器、再完整 GC。兄弟节点的视觉父节点已经为空，预期其可回收。

在仓库根目录运行 `python3 scripts/verification/lifecycle.py owners --select ScrollViewer`，比较 `removed-sibling-control` 和 `removed-sibling-after-frame`。前者同帧卸载，后者插入两帧后卸载。保留两者及原始保活条件。

## 直接证据

在 [ba3d0e3b4 的堆诊断](2026-12-20-windows11-resource-lifecycle-diagnosis.md#scrollviewerremoved-sibling-control) 中，保活的滚动控件通过 `ScrollViewportPresenter` 到达内容 Border，再从其 `_borderVisual` 沿 `_parent` 上溯至旧合成树祖先。祖先的 `Children` 仍包含兄弟节点的 `CompositionBorderVisual`，后者的 `Visual` 属性指回已移除的 Border。

| 对照 | 存活数 / 样本数 |
| --- | ---: |
| 独立父容器，同帧卸载 | 5 / 5 |
| 独立父容器，跨两帧卸载 | 0 / 5 |
| 回收时保持父容器挂载 | 0 / 5 |
| 用普通 Border 取代滚动控件，去掉滚动操作，同帧卸载 | 5 / 5 |
| 用空 StackPanel 取代滚动控件，同帧卸载 | 0 / 5 |

保活来源不变时，重新挂载原父容器后存活数归零。同一个父容器复用 8 次，只有末次移除的对象存活。保活多棵旧树时，每棵旧树均可能留下对象。

## 计时器修复后的复测

2026-12-20 在 Win11 上执行 `python3 scripts/verification/lifecycle.py owners`。同帧路径四轮的存活数为 `1 / 1 / 1 / 1`，唯一对象为 `Avalonia.Controls.Border`。释放外部保活来源后存活数为 0。跨帧路径为 `0 / 0 / 0 / 0`。这两条路径都实际执行，判据与修复前一致。

## 处置与复核

同帧用例维持原失败断言，跨帧用例维持原通过断言。修复验收要求在未重挂、未释放保活来源的情况下，同帧及跨帧两条路径均能回收。

## Avalonia 12.2.2 源码和运行时证据

2026-12-20 在 AtomUI `617735477` 上复核。纯 Avalonia 程序只直接引用 `Avalonia.Desktop` 和 `Avalonia.Themes.Fluent` 12.2.2，检查了依赖清单和运行目录，无 AtomUI 或 Headless 依赖。Win11、150% 缩放、.NET 10.0.8、Release，校验真实 HWND、窗口可见、节点已加载和实际滚动偏移。5 个独立进程中，ScrollViewer 和普通 Border 两种场景均为同帧 5 / 5 残留、跨两帧 0 / 5 残留，放掉保活引用后均为 0。

源码取自本地 `D:\workspace\projects\AtomUI\.referenceprojects\Avalonia`，检出版本 `5d9e6d1b0e`（12.2.0）。正式 NuGet 包标记 12.2.2 提交 `544998eebf83ef4682b3201b40118a5554f9a69d`，本地没有该提交。用官方 12.2.2 符号包核对两份 DLL 的 CodeView 标识和 PDB 文档校验值。下述关键文件与本地源码逐字节一致，并用实际程序集 IL 核验调用顺序。`Compositor.cs` 整文件不匹配，对提交时序的判断依据实际 12.2.2 运行结果。

1. `Avalonia.Controls/Panel.cs:134–159` 删除逻辑和视觉子节点。由 `Avalonia.Base/Visual.cs:569–572` 请求重算子列表。`Rendering/Composition/CompositingRenderer.cs:180–217` 先排队，随后在渲染更新中同步。
2. `Visual.cs:627–654` 中，父容器先执行离树回调，再调用 `DetachFromCompositor`，最后递归处理尚在树内的后代。到了 ScrollViewer 的离树回调，父容器的呈现源和合成节点都已经为空。
3. `Visual.Composition.cs:30–46` 丢弃当前合成节点引用，仅显式移除自定义子合成节点。普通子列表尚未同步。更新阶段遇到已清空的合成节点会跳过，旧集合中的兄弟节点仍在。
4. `Avalonia.Controls/Border.cs:58,85–86,212–218` 另存 `_borderVisual` 用于更新圆角。基类离树不会清除它。`Rendering/Composition/VisualCollection.cs:41–72` 在实际移除或清空集合时才解除父链接。`CompositionDrawListVisual.cs:16` 仍强引用原控件。普通 Border 由此可达整个旧合成分支。

在两个宿主中用弱引用保存旧节点身份。移除前父面板有两个控件和两个合成子节点。移除后控件数为 1，被移除对象已无视觉父级及当前合成节点。父面板同帧卸载后，旧合成子列表在四轮 GC 后仍为 2，第二项的 `Visual` 与目标对象引用相同。内容 Border 的缓存沿父链接在纯 Avalonia 走 4 层、在实际 AtomUI ScrollViewer 走 6 层抵达该列表。若在卸载前等到提交完成，旧列表只剩 1 项。

## AtomUI 能处理的范围

分别用纯 Avalonia Fluent 窗口和真实 AtomUI AntDesign 窗口运行。后者使用工作区桌面控件模块 `144ef9fd-bd1f-4672-8234-fb42316bf6b4`。两套宿主各做 23 组基础和 11 组扩展对照，每组 5 次，共 340 次。额外诊断场景等待 200 ms 后四轮 GC，正式用例及下方示例仍等 600 ms。表内数字为每个宿主中仍存活的次数，两侧结果相同。

| 操作 | 仅保留滚动控件 | 父容器还留有另一个 Border |
| --- | ---: | ---: |
| 同帧卸载 | 5 / 5 | 5 / 5 |
| 仅更新布局，或标记重绘再更新布局 | 各 5 / 5 | 未测 |
| 等实际帧后再卸载 | 0 / 5 | 未测 |
| 卸载前只请求合成提交，不等待 | 未测 | 5 / 5 |
| 卸载后才等待提交渲染完成 | 5 / 5 | 未测 |
| 卸载前等待批次 Rendered | 0 / 5 | 0 / 5 |
| 卸载前等待批次 Processed，分别测试直接等待与先隐藏父容器 | 见单文件示例 | 各 0 / 5 |
| ScrollViewer 离树时仅断开自己的合成父链接 | 0 / 5 | 5 / 5 |
| 离树时仅清空 ScrollViewer 自身的合成子列表 | 0 / 5 | 5 / 5 |
| 诊断时清除滚动控件子树内所有 Border 缓存 | 0 / 5 | 5 / 5 |
| 诊断时从父合成列表精确移除旧兄弟，或在父容器离树时清空旧列表 | 各 0 / 5 | 各 0 / 5 |

在双 Border 场景中，仅清除被保活 Border 的私有缓存即可使残留从 5 / 5 变为 0 / 5。滚动控件有更多来源。只清内容 Border 无效，保活的滚动控件子树中，纯 Avalonia 包含 7 个 Border，AtomUI 包含 5 个。额外兄弟也有自己的缓存。清空整个父子树的缓存后，额外兄弟场景同样为 0 / 5。直接修改框架集合和反射写字段仅用于验证因果关系。

由 AtomUI 管理的异步关闭流程可以先移除子节点，保持父容器挂载，等待当前合成批次完成后再卸载。应用自行在同一调用栈卸载父容器时，ScrollViewer 无法保证上述顺序。原同帧场景需要在每个 Border 自己的生命周期内处理缓存。

## AtomUI 兼容处理

[ApplicationStartup](../../../src/AtomUI.Core/Startup/ApplicationStartup.cs) 的两条启动路径均安装 [Border 卸载处理器](../../../src/AtomUI.Core/Reflection/BorderReflectionExtensions.cs)。按进程只注册一次 `Control.UnloadedEvent` 类处理器，静态委托不捕获窗口或控件。仅在当前应用已接入 AtomUI 时，才对收到该事件的 Border 复用既有 `ReleaseDetachedCompositionCache`。选择 Border 是因为同一父容器中任何一个保活的 Border 都能到达旧合成列表。只处理 ScrollViewer 的后代会漏掉兄弟分支。

Avalonia 的 `Control.OnDetachedFromVisualTreeCore` 先执行基类离树逻辑，再触发 `OnUnloadedCore`。只有已经脱离视觉树且当前合成节点为空时才清除 `_borderVisual`。保持现有精确到单字段的 `DynamicDependency`。若字段缺失、只读或类型不再兼容，记录警告并跳过该兼容处理。升级到修复版后，应以纯 Avalonia 同帧复现和 AtomUI 原断言验证后退役此 Hook。未收到 `Unloaded` 的实例不在该机制覆盖范围。

使用官方 Avalonia 12.2.2，核对宿主的 Avalonia.Controls.dll 与 NuGet 包中的文件哈希一致。没有改用本地上游实验构建。只运行 `python3 scripts/verification/lifecycle.py owners --select removed-sibling-control` 对应的原生 HWND 场景，原有保活来源、移除顺序、GC 轮次与断言保持不变。

| 定向结果 | 修复前 | 接入 Hook 后 |
| --- | --- | --- |
| 观察到的 Avalonia.Controls.Border | 1 | 1 |
| 保活滚动控件时各轮存活数 | 1 / 1 / 1 / 1 | 0 / 0 / 0 / 0 |
| 判定 | 失败 | 通过 |

Release 构建零警告、零错误。两次原生宿主的校准均为释放 0、保活 1、解除保活 0。修复后实测 1 / 1，缺项和证据缺口均为 0。本轮没有重跑另外 192 条路径、其他平台或 NativeAOT 发布。保留原专项用例，临时日志与采集数据已清理。

## 上游修复实验

在临时 Avalonia.Controls 副本中，只修改 `Border.cs`。移除重复缓存，从当前合成节点同步圆角。离树后改圆角只更新控件属性，重挂时仍从当前值初始化新节点。

```diff
-        private CompositionBorderVisual? _borderVisual;

-                    if (_borderVisual != null)
-                        _borderVisual.CornerRadius = CornerRadius;
+                    if (CompositionVisual is CompositionBorderVisual borderVisual)
+                    {
+                        borderVisual.CornerRadius = CornerRadius;
+                    }

-            return _borderVisual = new CompositionBorderVisual(compositor, this)
+            return new CompositionBorderVisual(compositor, this)
```

两侧均用相同本地源码集合构建，仅替换临时目录里的 Avalonia.Controls。保留官方 12.2.2 的 Avalonia.Base 和平台依赖。Avalonia.Controls 对应 544 份非生成源码中，520 份与 12.2.2 符号校验值一致，含本次修改前的 Border.cs，22 份采用本地近邻版本，另有 2 份本地缺失。这个实验用于验证改动的因果关系，仍需在完整上游分支复核。未更换正式包或修改参考仓库。

| 原条件复测 | 本地对照构建 | 仅修改 Border 后 |
| --- | ---: | ---: |
| 纯 Avalonia 双 Border 和 ScrollViewer 同帧场景 | 两者四轮均存活 | 两者四轮均归零 |
| 纯 Avalonia 跨两帧场景 | 全部回收 | 全部回收 |
| 原始 AtomUI 生命周期宿主 `owners AntDesign.Light.Normal ScrollViewer 3` | 6 / 9 通过，同帧 3 次均失败 | 9 / 9 通过，原断言不变 |

另外在修改版上测试实际 AtomUI ScrollViewer、增加第三个 Border、增加第三个 Border 并断开滚动控件合成父链接三组场景。每组 5 次，15 / 15 在重挂前回收旧兄弟。重挂后滚动偏移均大于 50，离树时设圆角 3，挂载后读取得到 3，再改为 8，当前合成节点均同步为 8。该改动解决已验证的 Border 持有链。其他自行缓存合成节点的控件仍需单独判断。

## 单文件复现

将下方代码保存为独立目录中的 `Sibling.cs`，使用 .NET SDK 10 在 Win11 图形桌面执行 `dotnet run --file .\Sibling.cs -c Release`。这份代码已在官方 12.2.2 包上实际运行。两类控件的 `wait=False` 均输出 `held=1111 released=0000`，`wait=True` 均输出 `held=0000 released=0000`。每位对应一轮 GC，1 表示还活着。等待参数仅改变卸载相对合成提交的顺序。

```csharp
#:package Avalonia.Desktop@12.2.2
#:package Avalonia.Themes.Fluent@12.2.2
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;

public sealed class Demo : Application
{
    private static Control? kept;

    [STAThread]
    public static int Main(string[] args) =>
        AppBuilder.Configure<Demo>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);

    public override void Initialize() => Styles.Add(new FluentTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            throw new InvalidOperationException();
        }

        var host = new StackPanel { Margin = new Thickness(20) };
        var window = new Window { Width = 480, Height = 340, Content = host };
        desktop.MainWindow = window;
        window.Opened += async (_, _) =>
        {
            try
            {
                await Frame(window);
                var handle = window.TryGetPlatformHandle();
                if (!window.IsVisible || handle is not { Handle: not 0, HandleDescriptor: "HWND" })
                {
                    throw new InvalidOperationException("A visible Win32 window is required.");
                }
                Console.WriteLine($"Avalonia {typeof(Visual).Assembly.GetName().Version} HWND={handle.Handle:X}");
                foreach (var scroll in new[] { true, false })
                {
                    foreach (var wait in new[] { false, true })
                    {
                        window.Title = $"{(scroll ? "ScrollViewer" : "Border")} wait={wait}";
                        kept = scroll
                            ? new ScrollViewer { Height = 180, Content = new Border { Height = 1600 } }
                            : new Border { Height = 180, Background = Brushes.Bisque };
                        Mount(host);
                        await Frame(window);
                        (kept as ScrollViewer)?.ScrollToEnd();
                        await Frame(window);
                        var weak = RemovePeer(host);
                        if (wait)
                        {
                            var visual = ElementComposition.GetElementVisual(host.Children[0])!;
                            await visual.Compositor.RequestCompositionBatchCommitAsync().Processed
                                .WaitAsync(TimeSpan.FromSeconds(5));
                        }
                        host.Children.Clear();
                        await Task.Delay(600);
                        var held = await Collect(window, weak);
                        GC.KeepAlive(kept);
                        kept = null;
                        Console.WriteLine($"{window.Title} held={held} released={await Collect(window, weak)}");
                    }
                }
                desktop.Shutdown(0);
            }
            catch (Exception error)
            {
                Console.Error.WriteLine(error);
                desktop.Shutdown(2);
            }
        };
        base.OnFrameworkInitializationCompleted();
    }

    private static void Mount(StackPanel host)
    {
        var peer = new Border { Width = 48, Height = 48, Background = Brushes.Blue };
        host.Children.Add(new StackPanel { Children = { kept!, peer } });
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference RemovePeer(StackPanel host)
    {
        var panel = (StackPanel)host.Children[0];
        var peer = panel.Children[1];
        if (!peer.IsLoaded || peer.Bounds.Height <= 0 || kept is ScrollViewer { Offset.Y: <= 50 })
        {
            throw new InvalidOperationException("The sample did not render or scroll.");
        }
        var weak = new WeakReference(peer);
        panel.Children.RemoveAt(1);
        (kept as ScrollViewer)?.ScrollToHome();
        return weak;
    }

    private static async Task Frame(Window window)
    {
        window.UpdateLayout();
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.RequestAnimationFrame(_ => done.SetResult());
        await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
    }

    private static async Task<string> Collect(Window window, WeakReference weak)
    {
        var result = "";
        for (var i = 0; i < 4; i++)
        {
            await Frame(window);
            await Task.Run(() =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            });
            result += weak.IsAlive ? "1" : "0";
        }
        return result;
    }
}
```
