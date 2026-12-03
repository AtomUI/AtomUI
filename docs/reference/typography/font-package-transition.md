# 独立字体包的发行交接

[字体扩展规范](font-extension-specification.md)定义公共契约。本页记录现有包从主仓转向独立发行的进度。

## 逐包状态

2026-12-03，`AtomUI.Fonts` 发布了两个 Alibaba 字族包的独立版本 6.3.2。两包的公开字族 URI 沿用 6.3.1 的值，
运行时依赖为 Avalonia 12.2.0 和 `AtomUI.Fonts.Shared` 1.0.0。主仓移除了两个源码项目、打包条目和
`AtomUI.Controls` 对 Alibaba Sans 的传递引用。[独立仓发布记录](https://github.com/AtomUI/AtomUI.Fonts/actions/runs/47046211070)

| 包 | 公共源版本 | 消费方式 |
|---|---|---|
| `AtomUI.Fonts.AlibabaSans` | [6.3.2](https://www.nuget.org/packages/AtomUI.Fonts.AlibabaSans/6.3.2) | Desktop、Browser Gallery 与验证工具调用 `WithFontAlibabaSans()` |
| `AtomUI.Fonts.AlibabaPuHuiTi` | [6.3.2](https://www.nuget.org/packages/AtomUI.Fonts.AlibabaPuHuiTi/6.3.2) | Browser Gallery 调用 `WithFontAlibabaPuHuiTi()` |
| `AtomUI.Fonts.Shared` | [1.0.0](https://www.nuget.org/packages/AtomUI.Fonts.Shared/1.0.0) | 随字族包的传递依赖恢复 |
| `AtomUI.Fonts.Inter`、`AtomUI.Fonts.JetBrainsMono` | 6.3.2 | 独立入口为 `WithFontInter()` 和 `WithFontJetBrainsMono()`，Inter 沿用 `fonts:AtomUIInter` |

## 已有验收及缺口

下列条目描述规范草案与参考实现的差异。

- V1 仍可接受缺少 `source` 或重复字重的清单。V1/V5 尚未交叉核对清单键与实际公开常量。
- 共享包迁移补齐了 V3 的两个字族重复注册、manager 隔离、不同字体键、并发和失败重试验证。V6 按字节比较清单，
  V2 至 V5 的测试覆盖与发布清单交叉核对。发布工作流已接入 V9 消费证据与待上传包哈希比对。
- 正式候选的 Gallery 视觉验收待登记对应的交付证据。

## 主仓切换验证

- 从 nuget.org 恢复两个 6.3.2 包。七个原始字面的 SHA-256 与主仓移除的资产一致。
- Desktop 和 Browser Gallery、启动性能工具、主题资产验证工具构建通过。Browser WASM 启动清单引用的
  两个字族程序集及 Shared 与 NuGet 包内程序集逐字节一致。
- 以真实 Skia 字体后端运行 Browser 使用的回退链，`A` 解析为 Alibaba Sans，`中` 解析为 Alibaba PuHuiTi 3.0。
  主题验证工具共实例化 380 个主题资产并释放应用作用域，7 个 Gallery 定向测试通过。

## 应用迁移与发布交接

1. 在应用中显式引用所用字族包。升级到 6.3.2 时，将原来的 `UseAlibabaSansFont()`、
   `UseAlibabaPuHuiTiFont()` 或 `WithAlibaba…Font()` 改为 `AppBuilder` 上的 `WithFontAlibabaSans()` 和
   `WithFontAlibabaPuHuiTi()`。原有设计语言、字族 URI 和回退链可直接沿用。
2. 更新后验证窗口使用的实际字族。独立包在 Avalonia 的 `AfterSetup` 阶段登记，启动 Splash 可能先行排版。
3. 已发布的 6.3.2 包删除了 6.3.1 的公开注册入口。这是本次已发生的 API 变更。后续发行按规范第 8 章
   确定兼容级别。Core 仍保留 6.3.1 字族程序集调用的内部注册帮助类，供继续使用旧包的消费端过渡。
