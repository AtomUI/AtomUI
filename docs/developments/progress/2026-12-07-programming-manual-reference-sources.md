# AtomUI 编程手册参考源码记录

**核对日期　2026 年 12 月 7 日**

参考目录为 `/Users/chinboy/Projects/ReferenceProjects`。下表的检出目录均相对于此路径。提交为本次通过 Git 读取远端分支头并与本地取证提交对照的结果。源码链接固定到本次读取的提交，便于异机复查。

| 项目 | 检出目录 | 远端分支 | 本地提交 | 源文件 | 本次查证范围 |
| --- | --- | --- | --- | --- | --- |
| Ant Design | `ant-design` | `master` | `dfe2d557a8ef` | [components/button/index.en-US.md](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/button/index.en-US.md) | `components/overview/index.en-US.md` 按用途组织控件；Button 正文逐例引用 demo，并列出 API、语义部件及 Token。 |
| Arc UI | `arc-library` | `main` | `8302b52ed9dc` | [registry/components/button/button.tsx](https://github.com/kuratlielia/uiarc/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.tsx) | 公开导出库提供按钮实现、`public/r/button.json` 和 README。可核对加载、焦点与减少动效；仓库中未找到 Button 网站正文或整站页面源文件。 |
| Flutter | `flutter-website` | `main` | `ecd3550ddcce` | [sites/docs/src/content/cookbook/forms/validation.md](https://github.com/flutter/website/blob/ecd3550ddcceda1acf7e7f4dea6e72384d1bba86/sites/docs/src/content/cookbook/forms/validation.md) | 从建立表单、添加字段校验到提交，接着解释校验机制并给完整例子。首页位于 `sites/docs/src/content/index.md`。 |
| AG Grid | `ag-grid` | `latest` | `76d2dae3533e` | [documentation/ag-grid-docs/src/content/docs/getting-started/index.mdoc](https://github.com/ag-grid/ag-grid/blob/76d2dae3533e71871b5254e46b41d92e6437ec3f/documentation/ag-grid-docs/src/content/docs/getting-started/index.mdoc) | 同一入门页按框架给出配置，按安装、模块、行列、容器与完整示例推进。AtomUI DataGrid 的数据源类型另以 AtomUI 声明为准。 |
| Angular | `angular` | `main` | `37fba39d56fd` | [adev/src/content/introduction/what-is-angular.md](https://github.com/angular/angular/blob/37fba39d56fd05c71b39eaa5ebb3d1760863f1f9/adev/src/content/introduction/what-is-angular.md) | 概览区分 Essentials 和 Tutorials；`adev/src/content/tutorials/learn-angular/steps/1-components-in-angular/` 同时提供练习任务与完成后的代码。 |
| Avalonia 12 | `avalonia-docs` | `main` | `19489d057b15` | [docs/get-started/starter-tutorial/index.mdx](https://github.com/AvaloniaUI/avalonia-docs/blob/19489d057b159ec9c0e5264f6fb1eab27a460f2a/docs/get-started/starter-tutorial/index.mdx) | `docs/welcome.md` 按起点分流。入门教程在同一温度转换器项目中依次增加控件、布局、事件与转换计算，再进入 `exercises.mdx`。 |
| ABP | `abp` | `rel-10.7` | `708b6b3ece83` | [docs/en/index.md](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/index.md) | 官网 `latest` 的源码入口指向此发布分支。核对了首页、入门选型、连续教程、框架概念页与迁移指南。 |
| AtomUI 编程手册 | `AtomUIProgrammingBible` | `release/6.0` | `a4a894308ffb` | [src/zh-Hans/docs-nav.json](https://github.com/AtomUI/AtomUIProgrammingBible/blob/a4a894308ffb7b342df8a2c9a99cf452eeff2f06/src/zh-Hans/docs-nav.json) | 核对手册语言根与导航文件位置。首版书稿按读者任务重新编排。 |
| AtomUI 手册示例 | `AtomUI.ManualExamples` | `release/6.0` | `6f044fb9e2bb` | [catalog.json](https://github.com/AtomUI/AtomUI.ManualExamples/blob/6f044fb9e2bb3ec8c83e89506e5b9cfb62cdbeb6/catalog.json) | 采用 CMS 指向的发布分支，另已抓取默认分支 `origin/main`。该发布分支登记 `Button_Basic`。 |
| AtomUI 框架 | `AtomUI` | `release/6.0` | `b7edc0eecc67` | [build/Versions.props](https://github.com/AtomUI/AtomUI/blob/b7edc0eecc67ce30f4d773f147447d292e17b023/build/Versions.props) | 此次参考检出与同步时的远端分支一致。本轮 API 核对采用发行标签 `v6.3.2`，其标签提交为 `e92123f32502`。 |

AtomIdeaCMS 使用已有检出 `/Users/chinboy/Projects/dotnet/AtomIdeaCMS`，其 Gitee `origin/develop` 与本地提交 `a8de0bf85250` 一致。核对了 `modules/docskit/src/AtomIdea.DocsKit.ManualSyncEngine/Execution/ManualSyncExecutor.cs` 和 `modules/showcase/src/AtomIdea.Showcase.Public.Application/Preview/ShowcasePreviewPublicAppService.cs`。本次未查到可确认归属的 GitHub 同名仓库。

### 核对说明

- ABP 复用已有仓库。工作分支为 `dev`，官网文档内容以本地 `origin/rel-10.7` 的对象读取，可用 `git show 708b6b3ece83:docs/en/index.md` 复核。[入门选型](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/get-started/index.md)按应用结构分流；[Book Store 教程](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/tutorials/book-store/index.md)列出阶段成果和源码，[第三课](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/tutorials/book-store/part-03.md)衔接书单页和集成测试。[应用服务](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/framework/architecture/domain-driven-design/application-services.md)以同一实体讲接口与实现，再展开通用能力。[迁移索引](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/release-info/migration-guides/index.md)按起止版本组织入口，[10.6 指南](https://github.com/abpframework/abp/blob/708b6b3ece838f35d172c9d3b883908b522a55bc/docs/en/release-info/migration-guides/abp-10-6.md)逐项写受影响人群与变化。
- Angular、Flutter 文档、Avalonia 文档、AtomUI 编程手册和手册示例采用浅克隆，工作区含所选提交的完整文件。Flutter SDK 和 Avalonia 框架另有独立源码库。
- Ant Design、Arc UI 的参考检出沿用原有的分离 HEAD 状态。AtomUI 框架参考库的远端发布分支发生非快进变化，参考目录以分离 HEAD 指向远端新提交，原本地 `release/6.0` 保留在 `f409ff3713e9`。
- 手册与示例的比对取 `release/6.0`。本轮控件用法的发行取证点为 `v6.3.2`；后续 6.x 发布的核对结果分别记录。Arc UI 公开仓库说明其内容来自维护者定期导出，可由仓库中的 `CONTRIBUTING.md` 复核。
