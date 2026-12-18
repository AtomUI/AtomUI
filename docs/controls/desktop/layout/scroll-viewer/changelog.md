# ScrollViewer Changelog

本文记录桌面 ScrollViewer 家族的控件级契约变更。正式发布信息见仓库发布说明。

## 2026-12-18

- API
  - 在 `AbstractScrollBar` 增加 `OnIsExpandedChanged(bool oldValue, bool newValue)`，用于观察原生展开状态变化。
    原先重写 `UpdateIsExpandedState()` 的派生类若只关心自动隐藏配置，改为观察 `AllowAutoHideProperty`。
  - `ScrollBar` 新增 `track`、`thumb` 语义部件及对应的专用样式。
- Theme
  - Lite 模式关闭自动隐藏时保持滚动条可见，已展开的滑块在指针离开后按原生延迟收起。
  - 在更换滑块所在模板时结束旧的拖动，避免旧捕获令滚动条一直处于展开状态。
- Docs
  - 新增显示策略矩阵、轴向样式、独立滚动条与局部主题示例。
