# 原生窗口采集

把同一个场景驱动移植到目标系统的真实桌面会话。采集端只负责输出目标窗口的原始 PNG 和窗口身份，交互仍由临时 Demo 通过控件 API 或 Avalonia 输入路由驱动。按仓库已有方式构建实际 `AtomUI.Desktop.Controls.Window`。

## 所有后端的校准

1. 核对进程 PID、可执行文件、已加载的控件程序集及摘要、实际窗口后端、客户区大小和渲染缩放。采集端核对捕获对象、窗口标识与 PID。Wayland 缺少可用原生窗口句柄时，用选窗标题、Demo 发出的运行标识及帧内标记核对对应关系。
2. 在目标客户区放入两个固定的、可定位的校准标记，分开 X、Y 坐标。由已知 DIP 位置及实际捕获的像素中心求得 X/Y 比例和原点；用客户区尺寸或第三个标记核对映射。先将控件局部矩形变换到窗口坐标并求包围矩形，再映射到 PNG；特别核对 RTL 镜像、滚动裁剪和独立弹层。标题栏、阴影和留黑的处理以当前后端的实际边界为准。
3. 固定焦点、指针停放位置、客户区、主题和显示器，等待对应布局与帧提交。单桌面上的多版本运行串行取证。把交互状态编号与采集请求关联，确认到达的是本轮帧。对持续动态内容使用可观察的时间或状态信号，保留产品动效和原始交互。
4. 另取稳定的 A、A/A、移动校准标记 1 DIP、恢复四帧。用相同窗口和采样范围核对 `0 / >0 / 0`，变化局限在标记的旧、新位置合并区域。焦点变化、标题栏动画、尺寸变化、混入其它窗口或旧帧都需查明并重新校准。DPI、采集对象或窗口表面改变后刷新映射。

```text
python .agents/skills/atomui-commit-range-visual-acceptance/scripts/check_calibration.py A.png AA.png shift.png restore.png --marker-rect X Y WIDTH HEIGHT
```

`--marker-rect` 是原生 PNG 中涵盖移动前后标记的像素矩形。脚本需要 Pillow，检查解码后的像素以及标记矩形外的差异。它依赖驱动保证标记确实移动 1 DIP，并且使用了同一个原生窗口。若验收的是客户区，可以用经过验证的相同像素裁剪矩形截取所有帧，保留未裁剪的临时原始帧便于复核。涉及窗口边框或标题栏的场景需取证对应区域。

遇到独立原生弹窗时，分别识别与采样所属窗口，并记录所属关系。采集不到子窗口时保留已得到的控件状态证据，并将对应像素断言标为阻塞。后端不可用、权限拒绝或采样校准失败时，报告具体平台与场景。离屏帧仅用于另外标注的诊断。

## Linux

### Wayland

- 用 XDG Desktop Portal 的 `ScreenCast` 创建会话，`SelectSources` 请求单个应用窗口，`Start` 由用户选择本次 Demo。用 `OpenPipeWireRemote` 返回的连接读取该窗口流。只采集验收窗口；选择操作一般按版本窗口执行，每个窗口内部可以连续驱动多个独立场景。[XDG ScreenCast](https://flatpak.github.io/xdg-desktop-portal/docs/doc-org.freedesktop.portal.ScreenCast.html)
- 检查返回的流确为所需窗口。请求多个源时，以实际返回的流和帧内身份为准。在可用的 Portal 版本上优先按 `pipewire-serial` 选定 PipeWire 目标；旧实现按该会话的节点 ID 连接。可用 PipeWire 客户端或 GStreamer `pipewiresrc` 读取像素缓冲区，把最新完整帧保留用于本轮请求，按实际格式、宽高和 stride 写 PNG。每次采样前验证帧内状态标记；会话结束关闭流和请求进程。[XDG PipeWire 流约定](https://flatpak.github.io/xdg-desktop-portal/docs/doc-org.freedesktop.portal.ScreenCast.html#pipewire-streams)
- 分别记录 Avalonia 的 `RenderScaling` 与捕获映射。GNOME 等合成器可以给窗口流附加留黑或采用不同的合成比例，不能从桌面会话类型或输出分辨率推断客户区。

### X11 与 XWayland

- 由 Avalonia 的实际后端和窗口 XID 确认运行身份。用 `xwd -silent -id XID -out capture.xwd` 或 Xlib `XGetImage` 读取自己启动且可见的窗口，再用保留像素尺寸的解码或转换写 PNG。需要弹层画面时核对弹层是否为单独的 X11 窗口。检查裁剪、遮挡及窗口尺寸，靠四帧校准确认采样有效。[xwd 手册](https://manpages.debian.org/testing/x11-apps/xwd.1.en.html)
- GNOME Wayland 会话里使用 X11 后端的 Demo 按 XWayland 记录。以实际应用后端确定覆盖；原生 Wayland 场景在对应后端执行。

## macOS

- 复用项目[现有 macOS 驱动](../../atomui-visual-acceptance/references/acceptance-driver.md#native-window-capture-macos)，从实际 `NSWindow` 解析 `windowNumber`，用 `screencapture -x -o -l WINDOW_NUMBER capture.png` 取帧。按系统提示完成屏幕录制授权。已有 ScreenCaptureKit 工具时，也可按 `SCWindow` 过滤到目标窗口并仅选已完成的帧。[ScreenCaptureKit 窗口采集](https://developer.apple.com/documentation/screencapturekit/capturing-screen-content-in-macos)
- 核对 Retina 缩放、客户区、标题栏和窗口边框的实际位置。全屏、标题栏释放或实时缩放相关差异保留原生转场和多屏触发条件。跨屏或进入全屏后，分别在相同终态做 A/B；若契约涉及转场过程，用相同阶段的帧和实际窗口状态判断。

## Windows

- 从 Avalonia 平台句柄取得 HWND，核对 `GetWindowThreadProcessId` 与 Demo PID。用 Windows Graphics Capture 的 `IGraphicsCaptureItemInterop::CreateForWindow` 获取目标窗口的 `GraphicsCaptureItem`，从 D3D 帧池读取完整帧，按帧的 `ContentSize` 和实际像素行距编码 PNG。现有采集器可复用；需要临时实现时采用 Win32 样例的按 HWND 捕获和帧池入口，并把回放的状态标记用于帧确认。直接按 HWND 建立目标需要 Windows 10 1903 或更新版本，捕获仍须通过运行时能力与桌面权限检查。[CreateForWindow](https://learn.microsoft.com/en-us/windows/win32/api/windows.graphics.capture.interop/nf-windows-graphics-capture-interop-igraphicscaptureiteminterop-createforwindow) [Win32CaptureSample](https://github.com/robmikh/Win32CaptureSample)
- 确认 DPI 感知模式，再记录当前窗口 DPI、客户区物理位置和捕获帧尺寸。使用实际客户区标记完成映射。窗口边框、最大化、非客户区和每屏 DPI 变化分别记录，跨屏后刷新 DPI、采集帧池尺寸及坐标校准。[Windows 每屏 DPI](https://learn.microsoft.com/en-us/windows/win32/hidpi/high-dpi-desktop-application-development-on-windows)
- HDR 与 SDR 分别在各自一致的像素格式和颜色解释下做 A/B。窗口关闭或尺寸改变时重建或释放相应帧资源，采样条件与验收环境一起记录。[Windows 屏幕捕获](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture)
