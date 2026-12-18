# TextBlock 链接设计

[控件契约](overview.md)与[实现原理](implementation.md)规定链接是由应用命令驱动的行内操作。

## 1. 命令与事件

HyperLinkTextBlock 使用 Avalonia Button 的命令源。只有自身、父级和当前命令都允许，链接才可激活。
CommandParameter 改变时重新计算。逻辑挂载接入当前 Command，更换命令解除旧订阅，卸载解除当前订阅。
同一命令只应有一份来自该链接的订阅。Click 冒泡且可拦截，未处理才执行有效命令。

## 2. 输入策略

默认 ClickMode 为 Release。左键在有效范围释放时激活，Press 模式在按下时激活。
捕获丢失取消按压。Tab 可定位，Enter 激活，Space 遵循 ClickMode。没有对应按下的释放不激活。
禁用优先于悬停和按下。键盘焦点使用可见提示。

## 3. 模板及集成

通过 `Content` 提供链接内容。内联文本 `<atom:HyperLinkTextBlock>打开详情</atom:HyperLinkTextBlock>` 与设置
`Content="打开详情"` 等效。字符串默认由 `PART_Text` 呈现，支持换行、对齐和省略，也提供默认无障碍名称。
设置 `ContentTemplate` 后，模板直接接收原始内容。自定义控件和模板内容由 `PART_ContentPresenter` 显示。
[语义样式](semantic-part.md)定制正文。颜色和动效按 [Token 设计](token.md)投影。
DataGrid 操作列只处理来自指定编辑或保存部件的 Click。Upload 文件名遵循预览权限。
框架拥有命令和输入状态。模板不增加命令订阅。

## 4. 验证

覆盖挂载前后设置、换命令、清空、参数切换、CanExecuteChanged、父级禁用、
触发中换源、拖出释放、键盘、重套模板及重挂。外部长持旧命令时，用弱引用检查旧控件回收。
