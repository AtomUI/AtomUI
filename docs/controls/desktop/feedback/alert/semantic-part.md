# Alert Semantic Part 契约

本文档定义 Alert 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。Alert 的整体设计见
[Alert 桌面版架构设计](overview.md)，真实模板节点、状态与关闭按钮生命周期见
[Alert 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

Alert 只有一个 public descriptor owner：`Alert`。

| Part | Selector | Style Type | ContractType | Cardinality | AtomUI 节点 | 稳定性 |
| --- | --- | --- | --- | --- | --- | --- |
| `root` | Alert 本身 | 不适用 | `Alert` | `Single` | owner | stable since 6.2.0 |
| `icon` | `.semantic-icon` | `AlertIconStyle` | `Icon` | `Multiple` | 四个 `AlertType` 图标 | stable since 6.2.0 |
| `section` | `.semantic-section` | `AlertSectionStyle` | `StackPanel` | `Single` | 消息与描述布局 | stable since 6.2.0 |
| `title` | `.semantic-title` | `AlertTitleStyle` | `MarqueeLabel` | `Single` | 标题 | 当前契约 |
| `description` | `.semantic-description` | `AlertDescriptionStyle` | `ContentPresenter` | `Single` | 描述 | 当前契约 |
| `actions` | `.semantic-actions` | `AlertActionsStyle` | `ContentPresenter` | `Single` | `ExtraActionPresenter` | stable since 6.2.0 |
| `close` | `.semantic-close` | `AlertCloseStyle` | `IconButton` | `Single` | `PART_CloseBtn` | stable since 6.2.0 |

六个 selector Part 的 `SelectorRoute` 均为 `/template/ .semantic-<name>`，`Customization` 为 `Selector`，
`CrossVisualRoot=false`，`RuntimeCreated=false`。root 的 `Customization` 为 `Root`，不生成 `.semantic-root` 或 Style Type。

## 2. Part 说明

### 2.1 `root`

root 是 Alert 控件实例本身，负责 `Type`、内容、关闭请求和其余 Part 的样式作用域。适合定制 `Background`、`BorderBrush`、
`BorderThickness`、`StrokeDashArray`、`CornerRadius`、`Padding`、Margin、对齐、透明度与整体可见性。默认模板通过
`PixelAlignedBorder` 投影标准表面属性；该内部 frame 不是独立 Part。

### 2.2 `icon`

icon 由 Success、Info、Warning、Error 四个静态 `Icon` target 实现。`Type` 只决定当前显示哪一个图标，`IsShowIcon=false`
隐藏其共同父容器；两种状态都不删除或重新标记 target，因此 cardinality 为 `Multiple`。

适合定制 Opacity、Width、Height、Margin、对齐和 Icon 支持的画刷属性。Semantic Style 必须同时适用于四个替代实现，不能通过
`#SuccessIcon` 等内部 Name 把一个状态提升为新的公共 Part。

### 2.3 `section`

section 是纵向组织 title 与 description 的唯一 `StackPanel`。它始终存在，适合定制 `Spacing`、Margin、对齐、Opacity 和
`ClipToBounds`。section 不包含左侧图标、右侧 actions 或 close，也不公开 `DockPanel#RootLayout` 的停靠顺序。

### 2.4 `title`

标题只有一个 `MarqueeLabel`。切换 `IsMessageMarqueeEnabled` 改变换行方式，保留样式目标、文本绑定和字重。
通过 `AlertTitleStyle` 设置字体、前景或内边距。换行方式由控件的标题模式决定。

### 2.5 `description`

描述使用 `ContentPresenter` 并接收原始字符串。默认主题提供显式换行文本模板，页面的通用字符串模板不会接管说明。使用 `AlertDescriptionStyle` 的 `ContentTemplate` 定制呈现。空白说明不占位。

### 2.6 `actions`

actions 是承载 `ExtraAction` 的唯一 `ContentPresenter`。`ExtraAction=null` 时 presenter 隐藏，重新赋值时复用同一 target。
适合定制 Background、Padding、Margin、CornerRadius、Opacity 和对齐。调用方负责操作内容的配色。若按钮依赖透明底色，
可像 Gallery 一样用 `AlertActionsStyle` 为操作区提供容器背景，避免在实色提示上直接叠加按钮文字。

```xml
<Style Selector="atom|Alert:has-extra-action">
    <atom:AlertActionsStyle x:SetterTargetType="ContentPresenter">
        <Setter Property="VerticalAlignment" Value="Center" />
        <Setter Property="Background" Value="{atom:SharedTokenResource ColorBgContainer}" />
        <Setter Property="CornerRadius" Value="{atom:SharedTokenResource BorderRadiusSM}" />
    </atom:AlertActionsStyle>
</Style>
```

### 2.7 `close`

close 是唯一 `IconButton` target。`IsClosable=false` 时按钮隐藏但仍存在。它适合定制 Background、Padding、Margin、
CornerRadius、Opacity、对齐以及 `IconButton` 的图标尺寸。点击只触发 `CloseRequest`；Alert 不自动从视觉树移除，也不拥有
关闭动画，因此不存在 closing motion 阶段的额外 marker。

## 3. Selector 用法

把生成的专用 Style 放在 Alert 的作用域内。下例定制一组提示的标题和描述。

```xml
<StackPanel>
    <StackPanel.Styles>
        <Style Selector="atom|Alert.summary">
            <atom:AlertTitleStyle x:SetterTargetType="atom:MarqueeLabel">
                <Setter Property="FontWeight" Value="SemiBold" />
            </atom:AlertTitleStyle>
            <atom:AlertDescriptionStyle x:SetterTargetType="ContentPresenter">
                <Setter Property="Margin" Value="0,4,0,0" />
            </atom:AlertDescriptionStyle>
        </Style>
    </StackPanel.Styles>
    <atom:Alert Classes="summary" Type="Info"
                Message="同步完成" Description="三个文件已更新。" />
</StackPanel>
```

[Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Alert/Views/AlertShowCase.axaml) 展示全部六种专用 Style。根节点使用普通 Alert 样式。应用应按语义区域定制，避免依赖模板节点名称或穿透操作区内调用方提供的子树。

## 4. 状态与数量语义

一份模板包含九个静态标记。四个图标共享 `icon`，其余五个区域各有一个标记。切换状态时标记身份保持不变。

| 状态变化 | 作用 |
| --- | --- |
| 显示图标、切换类型 | 图标区只展示与类型相符的图标。 |
| 开关跑马灯 | 同一标题切换换行方式。 |
| 设置或清空描述 | 切换描述的可见性，同时更新图标与文字布局。 |
| 替换操作内容 | 操作区复用原有内容呈现器，空值隐藏。 |
| 开关关闭按钮、切换自定义图标 | 保留按钮，按输入选择图标。 |
| 移除模板、套用新模板 | 释放旧部件的状态监听。新模板建立自己的样式目标。 |

## 5. 定制边界

以下区域不属于 Alert Semantic Part：

- `PixelAlignedBorder`、`DockPanel#RootLayout`、图标共同父 `Panel` 和内部 Dock 顺序。
- `SuccessIcon`、`InfoIcon`、`WarningIcon`、`ErrorIcon` 的 Name 与具体图标类型。
- title/description 文本内部 run、MarqueeLabel 的动画实现和 close button 的内部 Icon presenter。
- `ExtraAction` 提供的用户 Control 子树。
- `AlertToken`、`CloseIcon` 默认值回退、伪类同步和 `CloseRequest` 事件处理逻辑。

默认 ControlTheme 不得消费 `.semantic-*` 作为自身样式机制。Alert 不提供 Semantic Part Theme 替换，不跨 VisualRoot，也不在
运行时搜索或发现 target。

## 6. 兼容性与验证

删除或重命名 Part、修改 selector class、收窄 `ContractType`、改变 cardinality、移除静态 marker，或让默认主题依赖
`.semantic-*`，均属于公共主题契约变更。

验证至少覆盖：

- descriptor 中只有七个已批准 Part，字段值与本文一致。
- 六个生成 Style Type 可以在 AXAML 中编译并命中全部真实 target。
- 内置模板存在九个静态 marker target，不出现 `.semantic-root`。
- 四种 `Type`、icon/description/actions/close 显隐和跑马灯切换不改变 target 身份。
- 模板应用后增删 `ExtraAction` 会同步更新 actions 可见性和 `:has-extra-action`。
- 模板移除后旧按钮失效，重套时恢复全部标记。
- 默认主题不消费 `.semantic-*`，未声明用户 Style 时不增加反射、VisualTree 搜索或运行时 selector 组装。
- Gallery Semantic Preview 只在首次选择 Semantic Parts Tab 后创建，并展示七项 Part 描述。
- Gallery 样式示例只使用 owner-scoped 生成 Style，不依赖内部 Name、原始 route 或固定高度。
