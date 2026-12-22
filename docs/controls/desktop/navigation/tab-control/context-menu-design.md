# TabControl / TabStrip 页签上下文菜单设计

[TabControl](overview.md) 和 [TabStrip](../tab-strip/overview.md) 的普通与卡片样式共用页签头菜单。
菜单操作的目标是发出请求的页签。显示中的内容页、焦点和菜单目标可以不同。

## 配置与组合

| 宿主配置 | 请求结果 |
| --- | --- |
| 默认配置 | 保留应用现有的上下文请求行为 |
| `IsTabContextMenuEnabled="True"` | 提供关闭当前、其他、全部、前方和后方页签五个操作 |
| 设置 `TabContextMenu` | 使用声明的顺序和内容。指定菜单本身即可启用，空声明不弹出。设回 null 后由开关控制 |
| 页签、标题子控件或宿主已有 `ContextMenu` / `ContextFlyout` | 应用菜单优先。页签菜单不覆盖已有声明或已处理的请求 |

需要默认菜单时，在宿主上启用 `IsTabContextMenuEnabled`。关闭权限由 `IsTabClosable` 和各页签的
`IsClosable` 决定，开启菜单不会授予关闭权限。

```xml
<atom:TabStrip IsTabContextMenuEnabled="True" IsTabClosable="True">
    <atom:TabStripItem Content="主页" IsClosable="False" />
    <atom:TabStripItem Content="文档" />
</atom:TabStrip>
```

`TabContextMenu` 保存本宿主的菜单声明。使用 `TabDefaultMenuItems` 在指定位置展开标准组，省略它即可完全
自定义。使用 `TabMenuItem.Action` 单独排列内置操作，默认标题来自语言资源，显式 Header 和图标由应用控制。
每个宿主独立声明控件实例。普通 `MenuItem` 沿用宿主 DataContext，未指定 CommandParameter 时接收目标原始项。
直接声明的页签以自身为原始项。重命名、固定和保存由业务命令处理，控件保留标题绑定。

```xml
<atom:CardTabControl IsTabClosable="True">
    <atom:CardTabControl.TabContextMenu>
        <atom:TabContextMenu>
            <atom:MenuItem Header="重命名…" Command="{Binding RenameCommand}" />
            <atom:MenuSeparator />
            <atom:TabDefaultMenuItems />
        </atom:TabContextMenu>
    </atom:CardTabControl.TabContextMenu>
    <atom:TabItem Header="主页" IsClosable="False" />
    <atom:TabItem Header="文档" />
</atom:CardTabControl>
```

上例的 `RenameCommand` 收到 `TabItem`。使用 `ItemsSource` 时，命令收到对应的数据对象，
可以在对话框确认后更新该对象的标题属性。为业务项显式设置 `CommandParameter` 可以覆盖默认参数。
只需要部分内置操作时，可把 `TabDefaultMenuItems` 换成下面两个条目。

```xml
<atom:TabMenuItem Action="Close" Header="关闭文档" />
<atom:TabMenuItem Action="CloseOthers" />
```

## 输入、选择和打开事件

宿主在 ContextRequested 冒泡时查找属于自己的容器，排除页签正文、附加区域、关闭按钮和禁用项。
指针菜单在请求点打开，键盘菜单在焦点页签下方打开。`IsSelectOnRightClick` 默认关闭，开启时在指针请求中
按容器当前索引选择页签并复核目标。左键触发时机、拖动排序和键盘导航保持独立。

`TabContextMenuOpening` 在默认组展开后、弹出前触发。`Context` 提供宿主、容器、数据项、索引、选中和
可关闭状态的打开时快照。`Item` 直接返回目标数据项。`Cancel` 取消弹出，`Remove(TabMenuAction.CloseAll)`
移除本次菜单中的指定内置操作。事件的 `Items` 允许插入、删除及重排顶层条目。结构修改仅当次有效，
直接修改复用的应用控件属性则会保留。忽略首尾及相邻的多余分隔符，空菜单不弹出。

例如，禁止关闭的页签可以保留业务操作，并隐藏关闭当前和关闭全部两个入口。

```csharp
tabs.TabContextMenuOpening += (_, e) =>
{
    if (!e.Context.IsClosable)
    {
        e.Remove(TabMenuAction.Close);
        e.Remove(TabMenuAction.CloseAll);
    }
};
```

## 关闭与方向

| 操作 | 范围 | 水平从左到右 / 从右到左 | 纵向 |
| --- | --- | --- | --- |
| Close | 目标本身 | 关闭当前 | 关闭当前 |
| CloseOthers | 目标以外 | 关闭其他 | 关闭其他 |
| CloseAll | 所有页签 | 关闭全部 | 关闭全部 |
| CloseBefore | 目标之前 | 关闭左侧 / 右侧 | 关闭上方 |
| CloseAfter | 目标之后 | 关闭右侧 / 左侧 | 关闭下方 |

范围取逻辑集合顺序，包含滚出视口的项。宿主公开 `CloseOtherTabs`、`CloseAllTabs`、`CloseTabsBefore`
和 `CloseTabsAfter`，均返回实际关闭数。菜单仅在可变列表中有符合条件的页签时启用对应操作。
只读、固定长度或无法定位的源不提交删除。单项容器的本地值优先于数据项，显式 `TabItemData.IsClosable`
优先于宿主默认值，省略该项时跟随宿主。其他 `ITabItemData` 实现的布尔值直接参与判定。
菜单打开后，更改页签的关闭权限或启用状态会刷新内置操作的可用性。禁用目标页签会关闭菜单。

批量关闭按原始顺序倒序记录候选及其逻辑项，逐个核实列表、容器、数据身份和有效权限，调用原有
`CloseTab`。禁用或不可关闭项跳过。取消 Closing 只保留该项，成功移除后才触发 Closed，选中项回退
遵循单项关闭规则。回调中新加的项不进入本批次，换源后终止剩余操作。

## 生命周期与验证

页签菜单与[溢出列表](overflow-popup-design.md)独立。两个宿主通过内部 `ITabMenuHost` 转发打开事件
和单项关闭操作。`TabCloseOperations` 统一计算菜单和公开方法的操作范围。`TabMenuSession` 只服务
一次请求，通过现有 ContextMenu、MenuItem 与语言目录提供主题、动效和标题。应用声明只在菜单
使用期间挂入逻辑树。关闭时解除会话命令、
默认参数和集合订阅，释放目标。换源、外部集合变化、重套模板、卸载及下一次请求都会使旧会话失效。
内置操作在执行前复核目标，提交批量关闭后由宿主接管快照。无需反射查找命令或数据路径。

验收覆盖四个宿主、四向布局、RTL、鼠标和键盘、原生菜单优先、混合关闭权限、只读集合、取消与回调重入。
在同一声明上交替打开不同目标，验证命令参数、显式覆盖、事件删项恢复、旧菜单失效与关闭后回收。
