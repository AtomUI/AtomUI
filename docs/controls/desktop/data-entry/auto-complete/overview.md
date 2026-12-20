# AutoComplete 桌面版

## 概述

AutoComplete 允许自由输入，在候选弹层中提供建议。用户可以保留未匹配的文本，也可以确认候选。
`Value` 保存文本，`SelectedOption` 表示与当前文本关联的选项。需要限定用户只能选择既有项时，使用 Select。

## 包与命名空间

NuGet 包和 C# 命名空间均为 `AtomUI.Desktop.Controls`。AXAML 使用 `xmlns:atom="https://atomui.net"`。

## 何时使用

| 类型 | 用途 | 专属行为 |
| --- | --- | --- |
| `AutoComplete` | 单行输入，如邮箱补全 | 使用 LineEdit，可放在 CompactSpace 中 |
| `AutoCompleteSearchEdit` | 在选择建议和提交搜索之间切换 | 搜索按钮和 `SearchRequested`，支持 CompactSpace |
| `AutoCompleteTextArea` | 多行文本 | 弹层跟随光标行，支持 `PreferredLines`、`IsAutoSize`、`IsResizable`、`IsShowCount` |

## 公共 API

| 入口 | 使用约定 |
| --- | --- |
| `Value`、`SelectedOption` | 均支持原生校验，默认双向绑定。设置选项会写入文本，清空选项保留自由输入。初始文本直接设置 Value |
| `Options`、`OptionsSource`、`OptionsView` | 本地候选可用 AXAML 子项或外部源提供，两种方式互斥。设置外部源后 Options 只读。OptionsView 是未过滤视图 |
| `OptionTemplate` | 替换候选行的展示。默认显示 Header。确认时依次取 Content、Header、ItemKey 的字符串 |
| `Filter`、`FilterValueSelector` | 本地默认忽略大小写按前缀匹配。显式设置 Filter 为 null 关闭过滤。默认按 Header、Content、ItemKey 依次取值，选择器可替代取值规则 |
| `MinQueryLength` | 默认 1，0 允许空文本查询，负数非法。对本地和远程都生效 |
| `IsQueryEnabled` | 默认开启。关闭时停止防抖和等待，关闭弹层并保留编辑与双向绑定。重新打开时按当前文本查询 |
| `FilterValue`、`IsCompletionEnabled` | 前者是查询原文。后者默认关闭，开启后可在末尾输入时补全首个可用的前缀匹配项并选中后缀 |
| `OptionsAsyncLoader` | 由加载器决定候选和排序。本地源与绑定保持独立，清除加载器后恢复本地查询 |
| `QueryDelay`、`QueryTimeout` | 防抖默认零，作用于本地和远程查询。远程请求默认超时 10 秒，零和 Timeout.InfiniteTimeSpan 禁用超时 |
| `IsLoading` | 只读，覆盖防抖及查询过程。搜索按钮的忙碌状态由 IsOperating 独立控制 |
| `IsClearButtonEnabled` | 默认关闭。三种编辑器均按此开关创建或移除清除按钮，空文本和只读状态下隐藏按钮。 |
| `MaxLength`、`IsAutoFocus` | 长度限制交给内部编辑器，默认零表示不限。自动聚焦默认关闭，加载时仅对可编辑且可见的控件生效 |
| `MaxVisibleOptions`、`MaxDropDownHeight` | 默认按 10 行计算，行数必须为正。额外高度上限包含内边距，默认无限制 |
| `PopupWidth`、`Placement` | 默认 `MatchInput` 跟随输入框，`Auto` 按内容在主题范围内测量，固定数值按 DIP 指定。默认向下展开，支持向上展开 |
| `IsDropDownOpen`、`IsPopupPinnedOpen` | 控制展开和预览钉住。普通展开需要满足查询条件并有候选。卸载或失去可交互条件时强制收起 |
| `PopupHostMode`、`OpenMotion`、`CloseMotion` | 默认使用窗口覆盖层。动效由主题提供，可按实例指定，受 IsMotionEnabled 控制 |

## 事件与命令

未配置加载器时，先触发 `Populating`。在此事件中调用 `e.SetOptions(options)` 或
`e.SetOptions(task)` 直接提供候选，无需设置 `Cancel`。只采用首次提交，保留顺序，
跳过本地过滤。未提交时，设置 `Cancel` 会终止查询，否则按 `Filter` 筛选本地源。

`OptionsAsyncLoader` 跳过 `Populating`。加载器和事件提交的异步任务均通过
`OptionsLoaded` 报告当前请求的结果、取消、超时或异常。`Populated.Options` 是成功后显示的只读列表，
没有匹配项时为空。新查询、关闭、停用和卸载使旧请求失效。外部结果不会写回 `OptionsSource`。

`ValueChanged` 和 `SelectionChanged` 分别报告文本和选项变化。上下键移动活动项，跳过禁用项。
Enter 确认当前活动项，Escape 取消补全，F4 切换弹层。搜索变体的 Enter 在展开时用于候选，
收起时由 `IsSearchOnEnterEnabled` 控制搜索。多行变体收起时保留换行和行间导航。

`DropDownOpening`、`DropDownClosing` 可以取消控件发起的普通开合请求。完成通知
`DropDownOpened`、`DropDownClosed` 以实际弹层事件为准。生命周期关闭不等待业务确认。

## 使用示例

输入邮箱前半段时直接提供建议，输入已包含域名时清空候选。对于返回
`Task<IReadOnlyList<IAutoCompleteOption>>` 的检索方法，可直接把返回的任务交给 `SetOptions`。

```csharp
email.Populating += (_, e) =>
{
    var name = e.Predicate;
    if (string.IsNullOrWhiteSpace(name) || name.Contains('@'))
    {
        e.SetOptions(Array.Empty<IAutoCompleteOption>());
        return;
    }
    e.SetOptions([new AutoCompleteOption { Header = $"{name}@example.org" }]);
};
```

```xml
<atom:AutoComplete Width="280"
                   Value="{Binding Query}"
                   OptionsSource="{Binding Suggestions}"
                   IsClearButtonEnabled="True"
                   MaxVisibleOptions="5"
                   MaxDropDownHeight="200" />
```

```xml
<atom:AutoCompleteSearchEdit Width="320"
                             OptionsAsyncLoader="{Binding SearchLoader}"
                             QueryDelay="0:0:0.15"
                             MinQueryLength="2"
                             SearchButtonStyle="Primary" />
```

## 状态模型

表单读取和写入 Value。内部输入框负责选区、光标、撤销和预编辑。候选列表负责当前高亮项，
指针悬停或方向键导航不提交文本。选中候选后，通过它的实际值更新文本并保留绑定。
原生校验错误优先于手动状态。只读或禁用期间不应提交候选。

## 主题与 Design Token

三种变体各自拥有 [Token 作用域](token.md)，共用输入框和候选弹层的状态规则。四种输入外观分别为
Outlined、Filled、Borderless、Underlined。支持 Small、Middle、Large 和 Custom 尺寸。
[Semantic Part](semantic-part.md) 覆盖根节点、五个输入区域及三个弹层区域。使用与具体宿主同名的专用 Style。

## AOT 与裁剪注意事项

优先给候选模板声明 `x:DataType`，使用强类型委托提取查询文本，避免依赖运行时属性路径。

## 源码索引

- [公共契约和生命周期](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.cs)
- [默认模板](../../../../../src/AtomUI.Desktop.Controls/AutoComplete/Themes/)
- [Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/AutoComplete/Views/AutoCompleteShowCase.axaml)

## 相关文档

[实现原理](implementation.md) · [变更与迁移](changelog.md) · [候选列表交互](../select/candidate-interaction-design.md) · [输入控件共享架构](../input-control-architecture-design.md)
