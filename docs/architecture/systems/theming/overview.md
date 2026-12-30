# 主题系统

AtomUI 主题系统跨越 Core 运行时、Control 包、主题资产、Source Generator、配置文件和 Gallery 工具。

- [设计语言架构](design-languages.md)：词汇与取值的分离、四类包与依赖规则、语言契约与四个轴、控件取值规则、单遍管线与冻结语义、选择与启动校验，以及 [设计 Token 的用途与取值](design-languages.md#15-设计语言文档的取值边界)。
- [语言包 Token 求值设计](language-token-evaluation.md)定义三套语言包内部的求值规则、命名与迁移验收。
- [控件 Token 取值规则设计](control-token-rules.md)定义 `IControlTokenRule`、求值上下文、写入目标与生成注册。
- [主题系统架构](runtime.md)：配置、编译、Snapshot、资源、作用域、事务、缓存、生命周期和 AOT。
- [应用资源宿主设计](application-resource-host.md)：主题与语言共同挂载、外部主题优先级及单一所有权契约。
- [应用资源宿主验证](application-resource-host-verification.md)：源码实现证据、性能对照和验收边界。
- [惰性物化与资源查询](lazy-materialization.md)：独立惰性槽、资源 key 路由、稳定 provider、registry 复用边界与内存计费。
- [编译主题包](compiled-theme-packages/overview.md)：包内 XML 的类型化 C# 生成、统一运行期计算、生命周期和验证边界。
- [设计语言包指南](../../../guides/theming/design-language-packages.md)：包的角色、应用引用哪些包、具名主题。
- [Control Design Token 继承架构](control-design-token-inheritance.md)：抽象定义层、终端 `sealed` Token、生成期
  schema 扁平化、跨程序集复用和运行时隔离边界。
- [Semantic Part 系统](semantic-parts.md)：稳定视觉区域、Selector、descriptor、Popup 和兼容性。
- [实例配色与对比度](instance-surface-contrast.md)：控件实例在运行时提供颜色时的绘制用途、色阶、显式值、设计语言扩展和生命周期。
- [字体子系统](../typography/overview.md)：字体 Token 的定义、派生算法和字体资源注册边界。
- [主题定制指南](../../../guides/theming/customization.md)：应用主题、Token、ControlTheme 和 Semantic Part 的使用路径。
- [Control Token 规范](../../../engineering/development/control-token-guidelines.md)与[主题生效测试规范](../../../engineering/development/theme-effect-tests.md)：承诺面、三种 TokenResource 读法、控件消费规则与生效门禁。
- [与其他框架的主题集成](../../../guides/theming/framework-theme-integration.md)：面向应用开发者的主题共存、资源覆盖和 Fluent 接入说明。
- [第三方 AtomUI Control Package 指南](../../../guides/theming/third-party-control-packages.md)：包作者的项目配置、主题约定、注册入口和 AOT 验证。
- [主题定义 XML v2](../../../reference/theming/theme-definition-xml-v2.md)：版本化主题文件协议。
- [编写设计语言](../../../guides/theming/writing-design-languages.md)：语言包、取值包、覆盖校验与契约测试。
- [AtomUI.Core 模块](../../../modules/core/overview.md)：主题运行时在 Core 项目中的源码所有权。
- [AtomUI.Generator 模块](../../../modules/generator/overview.md)：主题和 Semantic Part 的构建期生成实现。
