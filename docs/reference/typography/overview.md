# 字体 Reference

> [字体扩展规范](font-extension-specification.md) 当前为待批准状态，以已拆分的 `AtomUI.Fonts` 为参考实现。
> 两个 Alibaba 字体包的公开版本、候选与逐包交接状态见[独立字体包的发行交接](font-package-transition.md)。

本目录定义 AtomUI 字体扩展包（`AtomUI.Fonts.*`）的公共契约：包标识、依赖、公开 API、注册语义、包布局、清单、
版本与一致性验证。它面向字体包作者、发布工具维护者，以及需要确定性字体的应用作者。

| 文档 | 所有权 |
| --- | --- |
| [字体扩展规范](font-extension-specification.md) | `AtomUI.Fonts.*` 包的完整契约、检查项与发布约束 |
| [独立字体包的发行交接](font-package-transition.md) | 逐包发布状态、参考实现验收边界与 6.x 应用迁移步骤 |

机制说明见 [字体子系统架构](../../architecture/systems/typography/overview.md)；默认字体链的构成与静默回退见
[字体族解析与回退](../../architecture/systems/typography/font-family-resolution.md)。
