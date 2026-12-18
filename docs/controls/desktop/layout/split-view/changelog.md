# SplitView Changelog

## 2026-12-18

- `IsPaneOpen` 默认双向绑定，保留显式绑定模式。重复写入相同状态不再发起开合事件。
- 新增 `PaneDismissTriggers`，可独立控制外部指针、Escape 与返回。
- 关闭时恢复隐藏区域内的焦点，完全折叠后跳过 Tab 导航。切换停靠方向及重新挂载保留面板状态。
