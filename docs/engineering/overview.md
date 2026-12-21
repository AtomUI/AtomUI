# 工程规范

本目录维护贡献、开发、平台、工作流、案例和工具链规则。架构文档定义系统不变量；Engineering 文档定义开发者
如何实现、评审和验证这些不变量。

## Contributing

- [AI 协作规范](contributing/agent-guidelines.md)
- [BUG Issue 规范](contributing/bug-issue-guidelines.md)
- [新特性请求 Issue 规范](contributing/feature-request-issue-guidelines.md)
- [Control 文档规范](contributing/control-documentation-guidelines.md)
- [Mobile 文档规范](contributing/mobile-documentation-guidelines.md)
- [文档结构与命名规范](contributing/documentation-structure-guidelines.md)
- [参考项目源码查找规范](contributing/reference-project-source-guidelines.md)
- [分支与 Worktree 管理规范](contributing/branch-and-worktree-guidelines.md)
- [Changelog 规范](contributing/changelog-guidelines.md)

## Development

- [单元测试与验收规范](development/test-value-and-lifecycle.md)规定内核单测准入、控件临时验收、存量清理和交付要求。
- [资源生命周期与泄漏测试规范](development/resource-lifecycle-testing.md)规定常驻控件 Demo 的准入、泄漏检测、跨主题与 Gallery 验收及证据要求。
- [AOT 编程规范](development/aot-programming-guidelines.md)
- [编译期诊断规范](development/compiler-diagnostics-guidelines.md)
- [代码风格规范](development/code-style-guidelines.md)
- [代码注释书写规范](development/code-comment-guidelines.md)
- [Control 研发规范](development/control-development-guidelines.md)
- [多设计语言控件设计与实现规范](development/multi-language-control-contracts.md)
- [Control Token 规范](development/control-token-guidelines.md)
- [多设计语言控件配色与对比度规范](development/control-color-contrast-guidelines.md)
- [设计语言取值包命名实施标准](development/value-package-naming.md)
- [主题生效测试规范](development/theme-effect-tests.md)规定 Token 扰动对比、临时场景及家族验收。
- [Scoped Resource Host](development/scoped-resource-host.md)
- [Popup Anchor 作用域](development/popup-anchor-scope.md)

## Platforms

- [平台工程总览](platforms/overview.md)
- [Apple iOS 工程环境](platforms/apple-ios/overview.md)
- [Android 工程环境](platforms/android/overview.md)：预实现架构；Host、命令和平台证据尚未验证。
- [Linux Gallery NativeAOT 发布](platforms/linux-native-aot-publish.md)
- [Windows Gallery NativeAOT 发布](platforms/windows-native-aot-publish.md)

## Workflows

- [按改动影响选择验证](workflows/affected-verification.md)
- [版本发布准备规范](workflows/release-preparation.md)规定破坏性变更审计、迁移说明、授权、推送和重试流程。
- [NuGet 发布质量门禁规范](workflows/release-quality-gates.md)规定候选包的应检范围、独立消费者、部署矩阵、证据和放行条件。
- [Gallery NativeAOT Release Workflow](workflows/gallery-aot-release-workflow.md)

## Case Studies

- [macOS 窗口缩放时红绿灯跳位、标题拉伸与固定对边卡帧的排查和修复](case-studies/2026-12-18-macos-window-live-resize.md)
- [Avalonia DynamicResource 内存泄露案例](case-studies/avalonia-dynamic-resource-memory-leak-case-study.md)
- [Semantic Part Popup 首次打开生命周期竞态案例](case-studies/semantic-part-popup-first-open-lifecycle-case-study.md)
- [Avalonia XAML 编译增量完整性案例](case-studies/2026-12-09-avalonia-xaml-incremental-integrity.md)
