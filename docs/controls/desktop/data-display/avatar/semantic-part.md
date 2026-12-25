# Avatar Semantic Part 契约

[控件概览](overview.md)说明内容与尺寸，[实现原理](implementation.md)说明模板和弹层的生命周期。
选择器规则见 [AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

### 1.1 `Avatar`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Avatar` |
| Part | `root` |
| Selector | `atom\|Avatar` |
| SelectorRoute | `隐式根` |
| ContractType | `Avatar` |
| Cardinality | `Single` |
| Customization | `Root` |
| StyleType | `普通控件样式` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 单个头像 |
| 职责 | 统一尺寸、形状和前景 |
| 相关 API | SizeType、Size、Shape |
| 相关 Token | ContainerSize |
| 稳定性 | stable since 6.3.5 |

#### `frame`

| 字段 | 值 |
| --- | --- |
| Owner | `Avatar` |
| Part | `frame` |
| Selector | `.semantic-frame` |
| SelectorRoute | `/template/ .semantic-frame` |
| ContractType | `PixelAlignedBorder` |
| Cardinality | `Single` |
| Customization | `Selector` |
| StyleType | `AvatarFrameStyle` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | Frame |
| 职责 | 绘制内容下方的底色和轮廓 |
| 相关 API | Background、BorderBrush、BorderThickness |
| 相关 Token | AvatarBg、GroupBorderColor |
| 稳定性 | stable since 6.3.5 |

#### `icon`

| 字段 | 值 |
| --- | --- |
| Owner | `Avatar` |
| Part | `icon` |
| Selector | `.semantic-icon` |
| SelectorRoute | `/template/ .semantic-icon` |
| ContractType | `IconPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| StyleType | `AvatarIconStyle` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | IconPresenter |
| 职责 | 显示占位图标 |
| 相关 API | Icon、Foreground |
| 相关 Token | AvatarIconSize、AvatarColor |
| 稳定性 | stable since 6.3.5 |

#### `image`

| 字段 | 值 |
| --- | --- |
| Owner | `Avatar` |
| Part | `image` |
| Selector | `.semantic-image` |
| SelectorRoute | `/template/ .semantic-image` |
| ContractType | `Image` |
| Cardinality | `Single` |
| Customization | `Selector` |
| StyleType | `AvatarImageStyle` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | ImagePresenter |
| 职责 | 展示主图片或成功加载的备用图片 |
| 相关 API | Source、FallbackSource、Stretch |
| 相关 Token | 无独立图片 Token |
| 稳定性 | stable since 6.3.5 |

#### `text`

| 字段 | 值 |
| --- | --- |
| Owner | `Avatar` |
| Part | `text` |
| Selector | `.semantic-text` |
| SelectorRoute | `/template/ .semantic-text` |
| ContractType | `Avalonia.Controls.TextBlock` |
| Cardinality | `Single` |
| Customization | `Selector` |
| StyleType | `AvatarTextStyle` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | PART_TextPresenter |
| 职责 | 按自然宽度排版，空间不足时等比缩小 |
| 相关 API | Text、Gap、FontSize |
| 相关 Token | AvatarColor |
| 稳定性 | stable since 6.3.5 |

### 1.2 `AvatarGroup`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `AvatarGroup` |
| Part | `root` |
| Selector | `atom\|AvatarGroup` |
| SelectorRoute | `隐式根` |
| ContractType | `AvatarGroup` |
| Cardinality | `Single` |
| Customization | `Root` |
| StyleType | `普通控件样式` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 头像组 |
| 职责 | 排列可见成员，控制折叠边界 |
| 相关 API | Children、MaxVisibleCount |
| 相关 Token | GroupOverlapping |
| 稳定性 | stable since 6.3.5 |

#### `item`

`AvatarGroupItemStyle` 通过 `>> .semantic-avatar-group-item` 选择本组的成员 `Avatar`。
成员在主行与弹层之间移动时保留标记，离组时移除。计数头像单独使用 `AvatarGroupOverflowStyle`。

```xml
<Style Selector="atom|AvatarGroup.example">
    <atom:AvatarGroupItemStyle x:SetterTargetType="atom:Avatar">
        <Setter Property="Opacity" Value="0.9" />
    </atom:AvatarGroupItemStyle>
</Style>
```

#### `overflow`

| 字段 | 值 |
| --- | --- |
| Owner | `AvatarGroup` |
| Part | `overflow` |
| Selector | `.semantic-overflow` |
| SelectorRoute | `>> .semantic-overflow` |
| ContractType | `Avatar` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| StyleType | `AvatarGroupOverflowStyle` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 计数头像 |
| 职责 | 显示隐藏成员数量并触发弹层 |
| 相关 API | OverflowBackground、OverflowForeground、OverflowTrigger |
| 相关 Token | AvatarBg、AvatarColor |
| 稳定性 | stable since 6.3.5 |

#### `popup.root`

| 字段 | 值 |
| --- | --- |
| Owner | `AvatarGroup` |
| Part | `popup.root` |
| Selector | `.semantic-popup-root` |
| SelectorRoute | `>> .semantic-popup-root` |
| ContractType | `FlyoutPresenter` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| StyleType | `AvatarGroupPopupRootStyle` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 弹层外框 |
| 职责 | 承载弹层背景、内边距和内容 |
| 相关 API | IsPopupPinnedOpen、OverflowTrigger |
| 相关 Token | FlyoutHost 的弹层资源 |
| 稳定性 | stable since 6.3.5 |

#### `popup.list`

| 字段 | 值 |
| --- | --- |
| Owner | `AvatarGroup` |
| Part | `popup.list` |
| Selector | `.semantic-popup-list` |
| SelectorRoute | `>> .semantic-popup-root > .semantic-popup-list` |
| ContractType | `StackPanel` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| StyleType | `AvatarGroupPopupListStyle` |
| CrossVisualRoot | `true` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 折叠面板 |
| 职责 | 按集合顺序展示其余成员 |
| 相关 API | Children、MaxVisibleCount |
| 相关 Token | GroupSpace |
| 稳定性 | stable since 6.3.5 |

## 2. 部件与状态

单头像的三个内容呈现器在模板中各有一个。已提交的图片优先于文字，文字非空引用时优先于图标。
可见性只改变呈现内容，不改变部件数量。边框位于内容下方，外框在图片可见时按内沿裁剪。需要同时改变外框与裁剪形状时设置根控件的 `Shape` 和 `CornerRadius`。

头像组有隐藏成员时才创建计数和面板。弹层打开后才能看到弹层根和成员列表。取消折叠或卸载组会释放这些对象。
折叠头像的样式只针对计数本身，弹层内容通过逻辑祖先关联到组。`popup.list` 是弹层根 presenter 的内容，路由从
`popup.root` 经一个 `>` 到达；只有 `popup.root` 用 `>>` 越过折叠头像与 Popup。

## 3. Selector 用法

在样式宿主的 Styles 中使用生成的专用样式。下面两条样式分别设置文字粗细与弹层间距。

```xml
<Style Selector="atom|Avatar">
    <atom:AvatarTextStyle x:SetterTargetType="TextBlock">
        <Setter Property="FontWeight" Value="Bold" />
    </atom:AvatarTextStyle>
</Style>
<Style Selector="atom|AvatarGroup">
    <atom:AvatarGroupPopupListStyle x:SetterTargetType="StackPanel">
        <Setter Property="Spacing" Value="10" />
    </atom:AvatarGroupPopupListStyle>
</Style>
```

## 4. 定制边界与验证

默认主题从当前设计语言获取颜色和尺寸。内容选择、图片租约、组内排列、弹层开闭由控件管理。
定制文字时保留自然测量和向下缩放。通过实际显示的头像检查边框、图标、图片和文字的 Setter。
组内用例还须打开、关闭、重开弹层，核对实例隔离、折叠边界变化及卸载清理。
公开路径、目标类型、专用样式与数量共同构成契约，所有内置设计语言均使用同一组部件。
