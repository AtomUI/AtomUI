# DeferredContentControl Changelog

## 2026-12-22

- 新增单模板宿主，支持挂载、可见和进入视口三种加载时机。可独立配置在隐藏、脱树或模板变化时释放内容。
- 与 `AsyncImage` 共用视口观察逻辑。Gallery 的 Button 源码查看器通过模板按需创建，切换示例时复用实例。
