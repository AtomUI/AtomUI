# QRCode 桌面版实现原理

## 1. 实现定位

编码、尺寸与状态投影属于共享控件。桌面模板使用可缩放的矢量路径，保留外框、图标和状态层各自的绘制边界。
公共用法见[控件设计](overview.md)。

## 2. 源码文件结构

| 位置 | 职责 |
| --- | --- |
| [AbstractQRCode.cs](../../../../../src/AtomUI.Controls/QRCode/AbstractQRCode.cs) 和 [QRCodeEnums.cs](../../../../../src/AtomUI.Controls/QRCode/QRCodeEnums.cs) | 注册属性、校验类型、生成码点与裁剪路径、分发刷新请求 |
| [QRCode.cs](../../../../../src/AtomUI.Desktop.Controls/QRCode/QRCode.cs) 和 [QRCode.SemanticParts.cs](../../../../../src/AtomUI.Desktop.Controls/QRCode/QRCode.SemanticParts.cs) | 桌面主题键、静态遮罩描述符 |
| [QRCodeTheme.axaml](../../../../../src/AtomUI.Desktop.Controls/QRCode/Themes/QRCodeTheme.axaml) | 面板叠放、默认状态、内容呈现和资源绑定 |
| [QRCodeToken.cs](../../../../../src/AtomUI.Desktop.Controls/QRCode/QRCodeToken.cs) 和 [Localization](../../../../../src/AtomUI.Desktop.Controls/QRCode/Localization) | 码色与遮罩色，过期、刷新和已扫描文本 |

## 3. 核心类职责

`AbstractQRCode` 保存唯一一份当前码点几何。只读输出供主题绑定，外部样式不能覆盖计算结果。
`QRCode` 继承整个状态模型。模板通过 `Path`、`Image` 和一个自定义内容呈现器消费各项输出。

## 4. 状态与数据流

| 变化 | 影响 |
| --- | --- |
| 文本、纠错等级 | 使当前几何失效。空值和容量不足均清除旧结果。 |
| 边长、图标尺寸、图标有无 | 重新确定中心裁剪区域。图标替换直接更新 Image。 |
| 画刷、主题、边框、内距 | 更新绘制或布局，复用编码结果。 |
| 状态、对应内容或内容模板 | 由同一状态选择自定义内容与模板。切换模板前先解除旧内容，空内容不套用模板。 |

## 5. 组合结构模型

```text
QRCode
└─ PixelAlignedBorder
   └─ Panel
      ├─ Viewbox
      │  └─ Panel
      │     ├─ Path
      │     └─ Border → Image
      └─ Border (cover)
         └─ Panel
            ├─ Spin
            ├─ StackPanel → 过期文本、刷新按钮
            ├─ Panel → 已扫描文本
            └─ ContentPresenter
```

| 角色 | 稳定性 | 协作关系 |
| --- | --- | --- |
| QRCode 和遮罩 Border | 公共语义区域 | 遵守 [root 与 cover 契约](semantic-part.md) |
| `PART_RefreshButton` | template-stable，可选 | 提供默认过期操作 |
| 码面、图标与状态内部节点 | internal-observable | 仅用于理解布局和验收，应用通过公共属性定制 |

## 6. 生命周期与模板接入

首次挂入视觉树时编码。离树期间编辑输入会清除旧结果，重挂时按最新输入恢复。未改变内容的实例可复用路径。
模板替换由 Avalonia 解除原有模板绑定。按钮通过路由事件到达控件，实例无需缓存按钮或订阅主题管理器。
应用仍持有传入图像及自定义内容的所有权。

## 7. 交互与事件处理

`Click` 必须来自本控件当前模板中具备有效可见性和启用状态的指定按钮。
仅挂树、处于 Expired 且使用默认内容时分发一次 `RefreshRequested`。页面负责业务更新。
加载动画由 Spin 的有效可见性和窗口活动状态控制。

## 8. 内部算法与关键流程

编码器以原文和指定纠错等级生成无额外留白的方阵。每一行连续的深色模块合并成一个闭合矩形，
用模块为单位写入一条 `StreamGeometry`。编码器的容量异常表示无可绘制内容，其余异常向上传播。

模板按边长建立方形坐标面，路径按方阵边界铺满，使用硬边绘制。图标的起点为
`(Size - EffectiveIconSize) / 2`，两个坐标相同。外正方形和中心正方形按奇偶填充规则生成裁剪路径，
中心留出透明区域。Viewbox 在扣除边框和内距后等比缩放整个坐标面。背景只在外框绘制一次，
内框圆角裁剪同时作用于码面与遮罩。

## 9. 资源、性能与 AOT 边界

每个实例只持有当前路径及可选的裁剪路径，替换后由视觉树释放旧引用。尺寸和画刷变化不重新编码。
模板通过编译期属性、[Token 资源](token.md)与生成的语言目录读取当前作用域，运行时无需反射定位部件。

## 10. 维护不变量

禁止让无效输入继续显示此前的码。保持图标与挖孔同心、背景单次合成、遮罩在内距之外且不覆盖边线。
同一自定义子节点可以在状态间转移，旧模板和隐藏按钮不能发起刷新。

## 11. 测试与验证

使用现有 QRCode 状态检查和 Gallery 页面，分别检查编码复用、真实模板替换、离树编辑、动画停启和对象回收。
在不同外观、密度和缩放下核对定位图案、遮罩四角与解码结果。模板、绑定或注册变化后验证桌面 NativeAOT 发布和启动。
历史变化见[变更记录](changelog.md)。

## 留白的坐标系

编码时记录原矩阵边长。内层面板单侧边距为 `Size × QuietZone / 矩阵边长`，位于 Viewbox 内并与码点、图标、裁切同步缩放。这样 Path 的 Fill 拉伸不会消除矩阵外围的留白。仅调整尺寸或留白不用重新编码。
