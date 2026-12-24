# Upload 桌面版实现原理

本文档定义 Upload 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Upload 桌面版架构设计](overview.md)，公开主题区域见 [Upload Semantic Part 契约](semantic-part.md)，拖动输入的专项状态与平台边界见 [Upload 拖动上传设计](drag-drop-design.md)，控件视觉变量见 [Upload Token 设计](token.md)，变化记录见 [Upload Changelog](changelog.md)。

## 1. 实现定位

实现分为两层：

- 共享层 `AtomUI.Controls.Shared/Upload/`（命名空间 `AtomUI.Controls`）：文件模型、transport 契约、内置 HTTP transport、单线程调度器和内容源契约。它不依赖 `Dispatcher`，调度器可以在单线程同步上下文中独立测试。
- 控件层 `AtomUI.Desktop.Controls/Upload/`（命名空间 `AtomUI.Desktop.Controls`）：`Upload` 控件、输入管线、触发与拖放入口、列表视图和主题。

本文档只记录维护者必须遵守的结构、状态流和不变量。属性注册、AXAML selector 和条目视觉细节以源码为准。

## 2. 源码文件结构

共享层：

| 路径 | 职责 |
| --- | --- |
| `UploadFile.cs` | public 文件模型；状态只由 internal 成员写入；持有内容源、`Owner` 和“尝试进行中”标志；实现 `IUploadWorkItem`。 |
| `IUploadWorkItem.cs` | internal 状态接口：调度器只通过它读写文件，测试用普通对象实现它以避开 `AvaloniaObject` 的线程检查。 |
| `UploadFileStatus.cs`、`UploadErrorKind.cs` | public 状态与失败分类枚举。 |
| `UploadScheduler.cs` | internal 单线程调度器：队列、并发槽位、transport 调用、进度合并和结果回写。 |
| `IUploadTransport.cs`、`UploadRequest.cs`、`UploadProgress.cs`、`UploadResult.cs` | public transport 契约与值类型。 |
| `HttpUploadTransport.cs` | public 内置 multipart transport，含有界时间与结果分类。 |
| `ProgressStreamContent.cs` | internal `ProgressStreamContent` 与 `UploadFormContent`：分块发送、进度单调、重发串行、发送失败分类。 |
| `UploadFileInfo.cs`、`IUploadFileSource.cs` | public 输入描述与内容源契约。 |
| `IUploadFileSourceLease.cs` | internal 租约标记：只有实现它的内容源由 AtomUI 释放。 |

控件层：

| 路径 | 职责 |
| --- | --- |
| `Upload.cs` | public API、属性注册、文件列表与只读视图、方法、事件、命令、归属校验、替换与移除、离开视觉树、Form 适配、内置预览。 |
| `Upload.InputPipeline.cs` | 管线与控件之间的 UI 线程桥：取选项快照、提交候选文件、触发 `AdmissionCompleted`。 |
| `Upload.FileSelection.cs`、`IUploadStorageProviderAdapter.cs` | 文件与目录选择器；存储提供者适配层便于测试。 |
| `Upload.AutoRemove.cs` | 成功自动移除计时。 |
| `Upload.SemanticParts.cs` | `list` / `item` Semantic Part 声明。 |
| `UploadCommands.cs` | internal `UploadFileCommand`：参数为 `UploadFile` 的命令。 |
| `UploadEventArgs.cs` | `UploadFileEventArgs`、`UploadFileStatusChangedEventArgs`、`UploadFileRequestEventArgs`。 |
| `UploadInputContracts.cs` | 输入与准入的 public 契约：`UploadSource`、`UploadBatchStatus`、`UploadBatchFailureReason`、`UploadRejectionReason`、`IUploadAdmissionPolicy`、`UploadAdmissionDecision`、`UploadRejectedItem`、`UploadAdmissionResult` 等。 |
| `UploadInputPipeline.cs` | internal 输入管线：批次串行、取消代次、后台处理、提交。 |
| `UploadInputBatchOperation.cs` | 单个批次对存储项和内容源租约的所有权，以及批次结果。 |
| `UploadStorageItemEnumerator.cs`、`UploadInputCandidate.cs`、`UploadStorageFileSource.cs` | 顶层多选限制与目录展开、非 owning 候选、基于 `IStorageFile` 的租约内容源。 |
| `UploadFileAdmissionService.cs` | 内置规则与 `AdmissionPolicy` 的执行。 |
| `UploadList.cs`、`UploadListItem.cs`、`UploadListItemPseudoClass.cs` | internal 列表与唯一条目容器；列表把 `ItemActions`、`IsMotionEnabled`、`IsListVisible` 和“是否有预览处理器”作为普通值交给容器。 |
| `UploadPictureWrapPanel.cs` | internal 图片墙条目面板：从左到右换行排列可见子元素，并把尾随内容（触发入口）放在最后一个可见子元素之后的同一换行流中。 |
| `UploadThumbnailCornerRadiusConverter.cs` | internal 多值转换器，图片墙唯一的圆角计算点。 |
| `UploadPictureStackPanel.cs` | internal 图片墙文字布局面板：竖直居中排列可见子元素；`FitsCircle` 时把每个子元素收窄到可用尺寸内切圆在其上下边缘处的弦宽减去 `CircleMargin`（默认 2 DIP），多遍测量直到稳定。 |
| `UploadStatusTextBlock.cs` | internal 图片墙状态文字：只在词间换行（至多 `MaxLines` 行）；有单词宽于可用宽度或换行后仍被截断时改为单行省略。 |
| `UploadThumbnail.cs` | internal 缩略图。 |
| `UploadTrigger.cs`、`UploadDropZone.cs`、`UploadDropZonePseudoClass.cs`、`UploadDefaultDropArea.cs` | public 输入入口与默认拖放视觉。 |
| `UploadItemActions.cs`、`UploadListType.cs`、`UploadSourceKind.cs`、`UploadFileValueMode.cs` | public 枚举。 |
| `UploadToken.cs`、`Localization/` | Token 与本地化文案（`Ready`、`Queued`、`Uploading`、`Rejected`、`UploadFailed`、`SourceReleased`、动作名）。 |

主题：`Themes/UploadTheme.axaml`、`UploadListTheme.axaml`、`UploadListItemTheme.axaml`、`UploadThumbnailTheme.axaml`、`UploadTriggerTheme.axaml`、`UploadDropZoneTheme.axaml`、`UploadDefaultDropAreaTheme.axaml`，职责见 [Upload 桌面版架构设计](overview.md) 第 5 节。

## 3. 核心类职责

| 类型 | 稳定职责 | 禁止职责 |
| --- | --- | --- |
| `Upload` | 唯一的文件列表 owner；归属、替换、移除、离开视觉树、表单和命令。 | 不观察外部集合，不为文件保留任何镜像集合或旁表。 |
| `UploadFile` | 保存状态；校验状态转移；持有并恰好释放一次内容源；尝试进行中时推迟释放。 | 不引用视觉控件、调度器或 transport。 |
| `UploadScheduler` | 在单线程上排队、启动、取消文件；合并进度；回写结果。 | 不使用锁、并发集合或回调对象；不引用控件。 |
| `UploadInputPipeline` | 串行执行批次，管理取消代次与暂停，在线程池上处理、回 UI 线程提交。 | 不写文件状态，不执行网络传输。 |
| `UploadInputBatchOperation` | 持有批次的存储项与租约，记录接受与拒绝，结束时释放剩余资源。 | 不持有已移交给 `UploadFile` 的租约。 |
| `UploadList` | 创建条目容器、添加 `semantic-item`、把文件与显示参数交给容器；`IsListVisible=false` 时四种列表都只隐藏容器而不隐藏自身，隐藏后 Text/Picture 的触发入口之后不留间距。 | 不创建或删除文件，不把触发入口当作条目。 |
| `UploadPictureWrapPanel` | 换行排列条目容器并承载尾随内容。 | 尾随内容不进入 `Children`，容器生成器看不到它。 |
| `UploadListItem` | 订阅所准备文件的状态，设置伪类和动作可见性。 | 回收或离开视觉树后不保留对文件的订阅。 |
| `UploadTrigger` / `UploadDropZone` | 查找最近祖先 `Upload` 并委托选择或 Drop 快照。 | 不保存文件，不缓存脱离后的 owner。 |
| `HttpUploadTransport` | 单次 multipart 上传，有界时间，结果分类。 | 不释放 `HttpClient`，不接触 `UploadFile`。 |

## 4. 状态与数据流

```text
UploadTrigger / UploadDropZone / AddFilesAsync
  -> UploadInputPipeline（串行 gate、取消代次）
  -> 线程池：顶层限制 / 目录展开 / 元数据 / 内置规则 / AdmissionPolicy
  -> UI 线程：Upload.CommitAcceptedFiles（数量规则、创建 UploadFile、移交租约、写入列表）
  -> UploadScheduler.EnqueueAsync（IsAutoUploadEnabled 且有 transport）
  -> 线程池：IUploadTransport.UploadAsync
  -> UI 线程：IUploadWorkItem.ApplyProgress / EndAttempt / ApplyResult
  -> UploadFile 属性变化
  -> Upload（自动移除、离开期间释放、IsUploading、FileStatusChanged、表单通知）
  -> UploadListItem（伪类、动作可见性）
```

状态写入规则：

- `UploadFile` 的状态 setter 全部为 private；只有三条路径写状态：`IUploadWorkItem.ApplyStatus/ApplyResult/ApplyProgress/EndAttempt`（调度器）、`MarkRejected`（提交 `RejectInList` 文件，只接受 `Ready`）、`ReleaseForDetach`（离开视觉树时的 `Ready` 文件，只接受 `Ready`，其他状态抛出 `InvalidOperationException`）。`Restore` 只在创建时设定终态。
- `ApplyStatus` 只接受三种目标：`Queued`（来自 `Ready`/`Failed`/`Cancelled`，有内容源，没有进行中的尝试；清空进度、错误和结果）、`Uploading`（来自 `Queued`，开始一次尝试）、`Cancelled`（来自 `Queued`/`Uploading`）。`Succeeded`、`Failed` 只来自结果。非法转移抛出 `InvalidOperationException`，调度器把异常投递到同步上下文后继续运行。
- `SetStatus` 先更新派生值 `CanUpload`，再更新 `Status`，状态处理器看到的文件是一致的。成功结果先释放内容源再写状态，处理器抛异常也不会跳过释放。
- `Owner` 只由 `Upload` 写入。控件强持有文件（`Owner` 为控件本身并订阅 `PropertyChanged`）只发生在控件已加入视觉树（含离开后尚未确认的延迟检查期）期间，或文件仍在调度中（`Queued`、`Uploading`，或已取消但调用尚未退出）时；其余时候（从未加入视觉树、离开已确认）为松散持有：不订阅，`Restore` 文件的 `Owner` 为指向控件的弱引用，带源文件为 `null`。离开列表时一律解除订阅并置 `null`。带源文件由 `Upload` 中按弱引用保存的 `ConditionalWeakTable` 标记，离开后无法再次进入任何控件。

调度器状态：

- 每个被持有的文件对应一个 `Entry`：`Queued`（在队列中）、`Uploading`（调用进行中且结果交付给文件）、`Abandoned`（调用进行中但文件已取消，结果丢弃）、`Done`。
- `_entries` 持有排队文件和调用尚未退出的文件；`_running` 持有调用尚未退出的条目，每个占用一个槽位，`Abandoned` 条目也占用槽位直到调用退出。
- `CancelAsync` 把排队文件或上传中文件立即置为 `Cancelled`，向调用发出取消，返回调用退出的 Task。它是调度器唯一的取消入口：`Upload.CancelAsync` 与移除、清空、替换（`Retire`）都用它，后者在调用前先 `Disown`，所以离开列表的文件同样以 `Cancelled` 结束，但控件不为它触发 `FileStatusChanged`。
- `TrackedItemCount` 与 `CancellationSourceFactory` 只为常驻 `UploadSchedulerTests` 存在（断言放开全部条目、统计取消源释放次数）。
- `HasWork` 为“队列非空或存在 `Uploading` 条目”，变化时触发 `HasWorkChanged`，`Upload` 据此更新 `IsUploading`。

Form 状态：列表变化与“进入或离开 `Succeeded`”触发 `NotifyFormValueChanged`；写入和清空同步改变列表，取消与释放在之后完成，因为 `AbstractFormItem` 在 Background 优先级解除写入保护，列表必须在调用内改变。

## 5. 组合结构模型

### 控件角色图

```text
Upload (UploadTheme.axaml，Text / Picture 模板)
  -> StackPanel#RootLayout
     -> ContentPresenter#PART_TriggerContent (template-stable)
        -> UploadTrigger / UploadDropZone -> UploadDefaultDropArea (public, 用户组合)
     -> UploadList#PART_UploadList .semantic-list (internal-observable, UploadListTheme.axaml)
        -> Border#Frame
           -> atom:ScrollViewer (lite / auto-hide)
              -> ItemsPresenter#PART_ItemsPresenter (template-stable)
                 -> UploadListItem .semantic-item (internal-observable, UploadListItemTheme.axaml)
                    -> 默认条目内容（按 ListType 的容器主题）或 ItemTemplate
                       -> UploadThumbnail (internal, Picture 列表)
     -> ImagePreviewer#PART_ImagePreviewer (IsVisible=False, 内置预览对话框宿主)

Upload (UploadTheme.axaml，PictureCard / PictureCircle 图片墙模板)
  -> Panel#RootLayout
     -> UploadList#PART_UploadList .semantic-list (TrailingContent = TriggerContent)
        -> Border#Frame
           -> atom:ScrollViewer (lite / auto-hide)
              -> ItemsPresenter#PART_ItemsPresenter (template-stable)
                 -> UploadPictureWrapPanel (internal, ItemsPanel)
                    -> UploadListItem .semantic-item (UploadPictureCardListItemTheme / UploadPictureCircleListItemTheme)
                    -> ContentPresenter（面板自有的尾随 presenter，不在 Children 中）
                       -> UploadTrigger / UploadDropZone (public, 用户组合)
     -> ImagePreviewer#PART_ImagePreviewer (IsVisible=False)
```

图片墙模板没有 `PART_TriggerContent`：`TriggerContent` 经 `UploadList.TrailingContent` 绑定到 `UploadPictureWrapPanel.TrailingContent`。面板在构造时把尾随 presenter 加为最后一个视觉与逻辑子元素；`Panel` 按 `Children` 中的位置插入新子元素、按引用移除，presenter 因此始终在最后。尾随 presenter 只在面板位于视觉树中时持有内容，脱离时立即放开，使替换后的模板能马上承载同一个触发入口。面板测量与排列时依次放置可见子元素，再放置可见的尾随 presenter，行宽不足时换行（`ItemSpacing`/`LineSpacing` 取 `SpacingXS`）。触发入口不是条目容器，不来自 `Files`，也不获得 `semantic-item`；`Upload` 中不存在任何组合集合。

### 协作节点

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | Agent 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| `Upload` | 控件 | `Upload.cs` / `UploadTheme.axaml` | 应用 | 全部 | public | 用户 API 与实现入口。 |
| `PART_TriggerContent` | 模板节点 | `UploadTheme.axaml`（仅 Text/Picture 模板） | `Upload` 模板 | `TriggerContent` | template-stable | 模板替换时旧部件失去模板父级并放开内容，同一 `TriggerContent` 实例可被新模板或图片墙面板承载。 |
| `UploadList` | 控件 | `UploadList.cs` / `UploadListTheme.axaml` | `Upload` 模板 | `ListType`、`ItemTemplate`、`ItemActions`、`IsListVisible`、`ListMaxHeight`、`ListScrollBarVisibility` | internal-observable | 理解布局与滚动，不作为状态 owner。 |
| `UploadListItem` | 条目容器 | `UploadListItem.cs` / `UploadListItemTheme.axaml` | ItemsControl 容器生命周期 | `ItemTemplate`、`ItemActions`、条目伪类 | internal-observable | 回收与离开视觉树时解除对文件的订阅。 |
| `UploadPictureWrapPanel` | items panel | `UploadPictureWrapPanel.cs` / `UploadListTheme.axaml` | `UploadList` | `TriggerContent`（图片墙） | internal-observable | 理解尾随入口位置；不可直接依赖。 |
| `UploadThumbnail` | 控件 | `UploadThumbnail.cs` / `UploadThumbnailTheme.axaml` | 条目模板 | `PreviewUri`、`IsImage` | internal | 不可直接依赖。 |
| `PART_ImagePreviewer` | 模板节点 | `UploadTheme.axaml` | `Upload` 模板 | `PreviewRequested` | template-stable | 唯一预览宿主；控件在模板替换时退订旧宿主。 |
| `UploadInputPipeline` | internal service | `UploadInputPipeline.cs` | `Upload` | 输入方法、`AdmissionCompleted` | private | 统一批次、准入与租约生命周期。 |
| `UploadScheduler` | internal service | `UploadScheduler.cs` | `Upload` | 上传方法、`IsUploading` | private | 不引用视觉控件。 |

### Semantic Part 映射

| Part | 实现节点 | Marker ownership | 稳定路由 |
| --- | --- | --- | --- |
| `root` | `Upload` owner | 隐式，不添加 class | owner |
| `list` | `UploadList#PART_UploadList` | `UploadTheme.axaml` 静态 `Classes.semantic-list="True"` | `/template/ .semantic-list` |
| `item` | `UploadListItem` | `UploadList.CreateContainerForItemOverride` 使用生成常量 `UploadSemanticParts.ItemClass` 添加 | `/template/ .semantic-list > .semantic-item` |

文件状态只切换容器伪类和内容，marker 始终在容器上。完整公共契约见 [Upload Semantic Part 契约](semantic-part.md)。

## 6. 生命周期与模板接入

### 6.1 资源清单与释放点

| 资源 | 获取 | 释放 |
| --- | --- | --- |
| 存储项（选择器、Drop、目录枚举子项） | 批次 adopt | 拒绝、取消、失败时由批次释放；成功物化时转换为内容源租约。 |
| 内容源租约 | 批次物化存储文件 | 未移交时随批次结束释放；移交后由 `UploadFile.ReleaseSource()` 恰好释放一次：进入 `Succeeded` 或 `Rejected`、离开列表、离开视觉树（延迟检查确认仍离开后）。尝试进行中时推迟到 `EndAttempt`。 |
| 上传 `CancellationTokenSource` | 槽位启动调用 | transport 调用退出后由调度器释放；同步上下文拒绝投递（Dispatcher 已关闭）时在调用退出线程上释放。 |
| 进度接收器 | 调用启动 | 条目退役或被放开时关闭，关闭后不保存也不投递任何值；transport 保留它也不会让文件存活。 |
| 自动移除计时 `CancellationTokenSource` | 进入 `Succeeded` | 到期、离开 `Succeeded`、文件离开列表；谁把它移出字典谁释放。 |
| 文件状态订阅、`Owner` | 文件进入列表且控件已加入视觉树；控件首次加入视觉树时补订阅列表中的全部文件；从未加入视觉树的控件只在文件排队时订阅 | 文件离开列表；离开视觉树且延迟检查确认仍离开时，对已安定文件提前解除；从未加入视觉树的控件在文件安定（含已取消调用退出）时解除。 |
| 离开检查回调 | `OnDetachedFromVisualTree` 投递 | 下一次 Background 空闲时执行；版本已变化时直接返回。 |
| 批次 `CancellationTokenSource` | 批次开始 | 批次结束；取消代次的源在其全部批次结束后释放。 |
| 拖动会话状态 | DragEnter | Leave、Drop、禁用、离开视觉树。 |
| 条目容器对文件的订阅 | 容器准备且在视觉树中 | 容器清理、回收或离开视觉树。 |
| 内置预览项 | 打开预览 | 对话框关闭或打开失败；预览宿主离开视觉树时自行关闭对话框。 |
| 图片墙尾随内容 | 面板进入视觉树 | 面板离开视觉树。 |

已知边界：transport 调用退出后，调度器把结果投递回 UI 线程，在那里 `EndAttempt()` 执行被推迟的内容源释放。若 Dispatcher 已关闭、拒绝这次投递（应用退出），`OnCallExited` 只能在调用退出线程上释放取消源、关闭进度接收器并完成等待的 Task；`UploadFile` 只能在 UI 线程上访问，所以该文件推迟的租约释放不会执行，`RemoveAsync`/`ClearAsync` 返回的 Task 仍会完成。此时进程正在结束，租约随进程回收；Dispatcher 正常运行期间不存在这条路径。

### 6.2 离开与重新加入视觉树

`OnDetachedFromVisualTree` 不立即释放：它递增版本计数 `_attachVersion`，以 `DispatcherPriority.Background` 投递一次 `CompleteDetach(version)`；`OnAttachedToVisualTree` 同样递增版本计数。检查执行前控件按仍在视觉树中工作（`_isDetached` 仍为 `false`，输入、上传和命令照常）。`CompleteDetach` 在版本已变化（期间重新挂接或再次离开）或已处于离开状态时什么也不做，因此换父级（缩放浮层、停靠面板）不释放任何资源。投递的回调只在执行前持有控件，不持有其他资源。

版本未变且控件仍离开时，`CompleteDetach` 依次执行：

1. 置 `_isDetached` 与 `_holdsFilesLoosely`，管线 `Suspend()`：取消当前代次的全部批次，之后启动的批次一开始就处于取消状态，仍运行到结束以释放资源并报告 `Cancelled`。提交阶段看到 `_isDetached` 时抛出取消，不创建文件。
2. 遍历列表：`Queued`、`Uploading` 文件不动，继续上传；`Ready` 文件 `ReleaseForDetach`（释放并转为 `Cancelled`，消息为 `SourceReleased`）；其他文件 `ReleaseSource()`。处理后的文件解除订阅并调整 `Owner`（`LoosenOwnership`），已安定的文件不再引用控件。
3. 遍历期间产生的 `FileStatusChanged` 延迟到遍历结束后统一触发，处理器不会在遍历中途运行或启动上传。
4. 刷新上传命令，处理器异常投递到 Dispatcher。

内置预览宿主作为模板部件在离开视觉树时自行关闭对话框并释放预览项，不经过上面的延迟检查。

离开期间：继续上传的文件到达终态时，状态处理器看到 `_isDetached`，立即释放内容源并调整归属；`DefaultFiles` 与表单写入的替换结果同样立即释放；`UploadAsync` 与 `UploadCommand` 不启动上传。

`OnAttachedToVisualTree` 递增版本计数（使尚未执行的检查失效）、清除 `_isDetached` 与 `_holdsFilesLoosely`、对列表中尚未强持有的文件补订阅（`Hold`）、`Resume()` 管线并刷新命令，不恢复已经释放的内容源。

从未加入视觉树的控件（`_holdsFilesLoosely` 初始为 `true`）照常接受 `AddFilesAsync`、`DefaultFiles`、表单写入和上传，但不能被应用持有的文件反向持有：

- 进入列表的已安定文件以 `LoosenOwnership` 登记（不订阅；`Restore` 文件为弱 `Owner`，带源文件为 `null`），不释放内容源。
- `Enqueue` 在排队前强持有文件，控件因此收到 `Queued`、`Uploading` 和终态的状态变化；文件安定后（状态处理器），或已取消的调用退出后（`CanUpload` 变为 `true` 时），重新改为松散持有。调度中的文件同时被调度器和 transport 调用引用，控件在调用退出前本来就可达，这段强持有有界。
- 首次加入视觉树时补订阅全部文件，之后与一直在视觉树中的控件相同。

### 6.3 模板与容器接入

- `OnApplyTemplate` 只取得 `PART_ImagePreviewer`：旧预览宿主退订 `DialogClosed` 并清空预览项。触发入口无需额外处理，模板替换会清除旧模板部件的模板父级，旧 presenter 放开内容后新模板或图片墙面板再承载它。
- `UploadList.PrepareContainerForItemOverride` 把 `IsMotionEnabled`、`IsVisible`（取自 `IsListVisible`）、`ItemActions`、预览处理器标志和文件交给容器；`ClearContainerForItemOverride` 清空这些值、文件和 `DataContext`，回收池中的容器不引用文件。这些值变化时 `UploadList` 推送给全部已实现容器，不建立绑定。
- `UploadListItem` 只在“已准备文件且在视觉树中”时订阅 `UploadFile.PropertyChanged`，据此更新状态伪类、`HasErrorMessage` 与动作可见性。预览动作只对成功文件显示，且需要应用订阅了 `PreviewRequested`（`Upload` 在事件 add/remove 中维护 internal `HasPreviewRequestedHandler`，模板传给列表）或内置预览能打开该文件。
- 图片墙圆角：`PictureCircle` 的卡片外框、内容框和触发卡片都以 `Bounds` 调用 `UploadThumbnailCornerRadiusConverter` 取较短边的一半；PictureCard 的内容框以外框圆角、自身外边距和边框厚度计算内层圆角。图片只由内容框裁剪一次，缩略图自身不再圆角裁剪，与基线的单层裁剪一致。
- 图片墙模板：外框不设内边距，两个文字布局 `UploadPictureStackPanel`（文件名区、状态区）、内容框（缩略图，带裁剪）和遮罩框 `UploadItemMaskFrame`（遮罩与动作按钮，带裁剪）依次叠放，遮罩绘制在文字之上；卡片主题给四者同样的 `PaddingXS` 外边距与内层圆角，卡片外观与悬停遮罩与基线一致。`PictureCircle` 主题去掉文字布局的外边距并设置 `FitsCircle`：可用尺寸即边框内的圆，每段文字和进度条按其离圆心较远的上下边缘取弦宽；遮罩框也去掉外边距并取自身尺寸一半的圆角，悬停时遮罩覆盖边框内的整个圆（含文字、进度条和图标），动作按钮居中；圆框与图片不变。
- 图片墙状态文字使用 `UploadStatusTextBlock`：Avalonia 12.2.1 的 `TextWrapping.WrapWithOverflow` 在溢出的单词位于文本末尾时仍会在词内断开，因此该控件在有单词放不下或两行仍放不下时改为单行 `CharacterEllipsis`（如“Uploadin…”），否则按词间换行至多两行。
- Text 条目行高：`UploadListItem.EffectiveLineHeight` = `RelativeLineHeight`（主题取全局 `RelativeLineHeight` Token）× 字号，与基线 `UploadTextListItemHeader` 相同；行内容高度与动作按钮宽度都取该值。键盘焦点框以行外框 `UploadItemFrame` 为 `IsTemplateFocusTarget`，不含行上方的 `TextListItemMargin`，并沿用行的圆角。
- `UploadTrigger` 附着时以 C# 绑定跟随祖先 `Upload` 的 `ListType` 与 `IsMotionEnabled`（`UploadTriggerTheme.axaml` 的选择器依赖 `ListType`），脱离时解除；ControlTheme 无法表达这种跨 owner 生命周期。
- `UploadTrigger` 与 `UploadDropZone` 每次需要时按视觉祖先查找 `Upload`，不缓存脱离后的 owner。

## 7. 交互与事件处理

- 点击 `UploadTrigger`（`SourceKind=Files|Directories`）或 `UploadDropZone` 调用 `SelectFilesAsync` / `SelectDirectoriesAsync`；离开视觉树时这两个方法直接以取消批次结束。
- Drop：`UploadDropZone` 同步取得一次 StorageItem 快照，交给 `Upload.ProcessStorageItemsAsync`；快照失败时以 `Failed/DataSnapshotFailed` 批次报告。
- 条目动作：默认模板的按钮以 `$parent[atom:Upload]` 绑定 `RemoveCommand`、`UploadCommand`（重试）、`PreviewCommand`（Text 列表点击文件名，Picture 列表点击缩略图或文件名，图片墙为遮罩中的预览按钮）、`DownloadCommand`；命令执行时再次检查 `CanExecute`。
- 键盘：Text 条目行 `Focusable`，无障碍名称为文件名；可预览时文件名链接 `Focusable`；移除按钮在 `:pointerover` 或 `:focus-within` 时显示；图片墙的动作遮罩在 `:pointerover` 或 `:focus-within` 时显示。
- `PreviewCommand` 先触发 `PreviewRequested`；未处理时，若控件在视觉树中且有 TopLevel、文件仍在列表中且为图片、`PreviewUri` 能转换为图片源，则以单张图片打开内置预览；预览已打开时替换为新图片、重置当前索引并激活预览窗口；打开失败时立即释放预览项。
- 每次请求使用 `WaitAsync(ct)` 等待所属条目的完成任务。调用者令牌取消时，回到 UI 线程并用完成任务的引用核对调度条目。仅匹配时取消该次上传，随后向调用方传播 `OperationCanceledException`。更早的请求不能取消后续重试。

事件处理不通过 suppression flag、延时刷新或强制重算修正状态顺序。资源工作先于应用处理器执行：状态处理器先处理自动移除与离开期间释放，再触发 `FileStatusChanged`；移除路径先改列表并启动释放，再触发 `FileRemoved` 与表单通知。处理器异常的去向：

| 路径 | 异常去向 |
| --- | --- |
| `RemoveAsync`、`ClearAsync`、`DefaultFiles`、表单写入与清空、文件状态变化、批次提交、离开视觉树 | 全部步骤完成后逐个投递到 Dispatcher 重新抛出；返回的 Task 不因处理器失败。 |
| `Files` 的 `CollectionChanged` 订阅者 | 逐个订阅者调用，异常投递到 Dispatcher，不影响其他订阅者（如列表视图）。 |
| 调度器内部（状态转移、`HasWorkChanged`） | 投递到调度器同步上下文重新抛出，调度器继续运行。 |
| `AdmissionCompleted` 处理器 | 并入批次 Task 的异常。 |

## 8. 内部算法与关键流程

### 8.1 输入批次与提交

1. 入口在 UI 线程创建 `UploadInputBatchOperation`；存储项批次先归一化重复引用并 adopt 全部项（含 `null` 时释放全部并抛出 `ArgumentException`）。
2. 批次 `Task.Yield()` 后进入串行 gate，在 UI 线程取得不可变选项快照（文件类型规则、`MaxFileSize`、`AdmissionPolicy`、`CountOverflowBehavior`、`MaxCount`、`IsMultipleEnabled`）。
3. 在一次 `Task.Run` 内：存储项批次应用顶层多选限制、展开目录、读取元数据并物化为租约内容源；然后逐个文件执行准入。内容源为租约但不属于本批次、或已被本批次前一个文件认领时，以 `UnsupportedStorageItem` 拒绝，保证租约只由其 owner 释放。
4. 准入结果：接受 → 提交候选；`RejectInList` → 立即登记拒绝项并作为带消息的候选；其他拒绝 → 登记拒绝项并释放批次拥有的内容源。
5. `CommitAcceptedFiles` 在 UI 线程执行：读取当前非 `Rejected` 文件数，按数量规则选出提交项；先为全部提交项创建 `UploadFile`（`ImageFilePredicate` 抛异常时列表与批次都不变，批次释放全部内容源）；然后无异常地逐个移交租约、登记带源标记、对 `RejectInList` 文件 `MarkRejected`、对接受文件登记 `Accept`，并订阅；`ReplaceExisting` 且本批至少接受一个文件时先清空并退役旧文件；写入列表，触发 `FileRemoved` 与表单通知；`IsAutoUploadEnabled` 且有 transport 时把 `Ready` 文件交给调度器。数量规则拒绝的文件返回给管线，以 `CountLimitExceeded` 登记并释放。
6. 批次 `Dispose` 释放全部未移交资源并聚合清理异常；终态优先级为失败 → 取消 → 完成；用不再追加的接受列表与拒绝列表创建只读视图，构造一份 `UploadAdmissionResult`。在 UI 线程触发一次 `AdmissionCompleted` 后释放 gate。正常完成的 `AddFilesAsync` 返回同一对象。取消批次的 Task 以 `OperationCanceledException` 结束，失败批次传播原异常或聚合异常。

拖动协商、Drop 快照、目录遍历和平台矩阵见 [Upload 拖动上传设计](drag-drop-design.md)。

### 8.2 调度

- `UploadAsync(ct)` 先复制当前 `Ready` 文件序列，逐项开始并用 `Task.WhenAll` 按原顺序汇合。排队期间如果回调移动了列表或主动开始另一个候选文件，后续请求会重新核对归属、状态和传输条件。每个候选保留一个结果。
- `EnqueueAsync` 无法入队时立即返回原因。入队成功则先登记调度条目，再转为 `Queued`，然后调用 `Pump()`。每个条目拥有独立的完成任务。调度器只保存 `UploadAttemptOutcome`，控件将它与目标文件组合为公开的 `UploadAttemptResult`。
- `Pump()`：槽位空闲且队列非空时启动队首。启动时 transport 为空或文件没有内容源 → `Cancelled`；创建取消源失败 → `Cancelled`；文件拒绝进入 `Uploading` → 立即归还槽位；`CreateRequest` 失败 → `Failure(File)`；否则以 `Task.Run` 调用 transport。
- 调用退出（任意线程）后把 `Finish` 投递回同步上下文：退役条目、`EndAttempt()`（执行推迟的内容源释放）、仅对仍为 `Uploading` 的交付条目应用结果、完成 Task、再次 `Pump()`。应用结果前先将本次传输的返回值保存在局部变量中，状态通知即使同步触发重试并清空 `UploadFile.Result`，完成任务仍交付本次结果。`EndAttempt` 在应用结果之前调用，结果处理器看到的文件已经没有进行中的尝试。
- 结果判定：正常返回取其结果；`OperationCanceledException` 且内部异常为 `TimeoutException` 记为 `Network`；其他异常（含未被调度器取消的 `OperationCanceledException`、返回 `null`）记为 `Unknown`。被调度器取消的调用处于 `Abandoned`，结果不交付。
- 进度：进度接收器只保存最新值，并在没有待处理更新时向同步上下文投递一次；UI 线程取出每个 `Uploading` 条目的最新值写入文件。
- `MaxConcurrency` 修改立即 `Pump()`；transport 修改只影响之后启动的调用。

### 8.3 移除、清空与替换

- `RemoveFiles` 对每个在列表中的文件：从列表移除 → `Retire`（`Disown` 解除订阅并置空 `Owner`、取消自动移除、`scheduler.CancelAsync`、`ReleaseSource()`）。`Queued`、`Uploading` 文件因此转为 `Cancelled`（清除不定进度），应用持有的文件不会停在“上传中”；`Disown` 在前，控件不为已离开的文件触发 `FileStatusChanged`。所有文件处理完后触发 `FileRemoved`（处理器看到的已是 `Cancelled`）与表单通知，返回全部调用退出的 Task。尝试进行中的文件，`ReleaseSource()` 只登记，内容源在 `EndAttempt` 时恰好释放一次。
- `ClearCore`（`ClearAsync` 与表单清空共用）：`CancelAllAsync()` 取消全部批次，再 `RemoveFiles(全部文件)`，返回两者都完成的 Task。
- `ApplyReplacement`（`DefaultFiles` 与表单写入共用）：先完整校验（`ValidateReplacement`），再接收新文件、一次性替换列表内容、退役离开的文件；离开视觉树时立即释放新列表中已安定文件的内容源。`DefaultFiles` 在列表改变之后才触发属性变化通知。

### 8.4 HttpUploadTransport 的有界时间

- 打开内容源使用带 `StallTimeout` 的链接令牌；超时记为 `File` 失败。
- 尝试令牌在发送请求时开始计时，每写出一块数据后由 `ProgressStreamContent` 重置；尝试运行期间“令牌被取消但调用方未取消”即为停滞，记为 `Network`。
- 读取成功响应正文时每次读取前重置计时，超过 `MaxResponseBodySize` 或任何读取问题都返回空 `Payload`。
- `finally` 中的释放顺序：响应与请求消息 → 取消尝试令牌 → 释放表单与文件内容 → 等待所有发送结束 → 释放源流。处理器遗留的发送因此不会在源流释放后继续读取，也不会写出缺少文件部分的表单。

## 9. 资源、性能与 AOT 边界

资源：

- 调度器、输入管线和控件状态全部在 UI 线程读写，无锁；跨线程的只有进度接收器的最新值（`Interlocked`）与待处理标志。
- 调度器只在排队到调用退出期间持有文件，之后不再引用；transport 保留的进度接收器关闭后不引用调度器。
- 文件离开列表的每条路径都同步解除订阅并置空 `Owner`；从未加入视觉树或离开已确认的控件，对列表中已安定的文件也只松散持有。应用继续持有文件不会让控件存活。带源标记表按弱引用保存文件。
- 内置预览对话框位于控件视觉树之外，预览宿主离开视觉树时关闭它，避免对话框让控件保持可达。
- `Files` 视图逐个订阅者投递通知；订阅者在投递期间引起的再次变化合并为当前通知之后的一次 `Reset`，重读列表的订阅者不会看到与通知不一致的中间状态。
- 成员判断使用与列表同步维护的引用相等 `HashSet`，命令 `CanExecute` 为常数时间。
- 应用通过 `AddFilesAsync` 提供的内容源不实现 internal 租约接口，控件从不释放它们。

性能：

- 进度更新按“每次投递合并全部最新值”节流，不随 transport 上报频率增长。
- 列表依赖 ItemsControl 容器生命周期，进度变化只更新文件属性和绑定，不重建容器。
- 每个批次只有一次 worker dispatch，元数据和准入按候选顺序执行，不创建无界并发任务。

AOT：

- 不通过运行时反射扫描 public API、Token 或上传模型。
- 模板绑定使用编译绑定（`x:DataType="atom:UploadFile"`）。
- Semantic descriptor、`UploadListStyle`、`UploadItemStyle` 与 class 常量由生成器静态产生；生成文件不手工编辑。

## 10. 维护不变量

- `Files` 是唯一文件列表；不得重新引入外部可写集合、镜像集合、按 Guid 查找内容源的旁表或伪造的条目。
- `UploadFile` 的上传状态只能经由第 4 节列出的 internal 路径写入；不得为演示或测试开放写入。
- 内容源恰好释放一次，并且只在没有进行中的尝试时释放；尝试进行中的释放必须推迟到 `EndAttempt`。
- 移除与清空先改列表，再等待 transport 退出释放内容源；返回的 Task 只在释放之后完成。
- 离开视觉树的释放只在 Background 优先级的检查确认控件仍离开时执行；重新挂接（换父级）不释放任何资源，检查执行前控件按已挂接工作。确认离开后不取消 `Queued`/`Uploading` 文件，其他文件立即释放内容源，之后的新输入以取消结束。
- 资源工作先于应用处理器；处理器异常不得跳过任何释放步骤。
- 调度器不依赖 `Dispatcher`，不使用锁与回调对象；被取消的调用在退出前占用槽位。
- 控件只在加入视觉树期间、或文件仍在调度中时强持有文件；从未加入视觉树或离开已确认时，已安定文件不引用控件。
- `UploadTheme.axaml` 的 `Template` 由同一 ControlTheme 中按 `ListType` 的嵌套样式切换，因此该 ControlTheme 中不得出现选择器带有 `Upload` 自身激活条件的 `/template/` 样式（如 `^[IsListVisible=False] /template/ StackPanel#RootLayout`、`^:disabled /template/ ...`）。Avalonia 12.2.1 的 `TemplatedControl.ApplyTemplate` 替换模板时只把旧模板子元素逻辑脱离，`StyledElement.InvalidateStyles` 只移除 `FrameType.Style` 帧；来自模板父级 ControlTheme 的 `FrameType.TemplatedParentTheme` 帧只在 `OnControlThemeChanged` 时对当前视觉子元素移除。这类样式的激活器（`PropertyEqualsActivator`、`StyleClassActivator`）因此一直订阅着 `Upload`，经 `StyleInstance` → `ValueStore` 持有整棵旧模板，每切换一次多保留一份，直到 `Upload` 本身被回收；布局、样式失效、重设 `Theme` 和离开视觉树都不会释放。需要随 `Upload` 状态变化的模板内值，改由模板绑定传给部件（如 `IsListVisible` 隐藏时的间距由 `UploadList.LeadingSpacing` / `EffectiveLeadingMargin` 实现）。
- 带源文件离开列表后不能再进入任何控件；`Restore` 文件离开后可以再次加入。
- 触发入口不进入 `Files`，不获得 `semantic-item`；`semantic-item` 只由容器创建路径添加。
- `UploadDropZone` 是唯一 DragDrop owner，`UploadDefaultDropArea` 保持纯视觉。
- `AdmissionPolicy` 不在 UI 线程执行；策略异常与策略拒绝使用不同的拒绝原因。
- C# 绑定只用于 AXAML 无法表达的跨 owner 关系，并在 owner 生命周期结束时解除。

## 11. 测试与验证

| 变更范围 | 验证 |
| --- | --- |
| 调度器 | `tests/AtomUI.Controls.Shared.Tests/Upload/UploadSchedulerTests.cs`：并发上限、排队顺序、取消排队与进行中、修改并发数、更换 transport 只影响新上传、进度合并与终态后丢弃、取消源恰好释放一次。 |
| 模型与 transport | 按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)临时验收：`UploadResult` 工厂、`UploadFile.Restore` 约束、`HttpUploadTransport` 的结果分类、有界时间与重发。 |
| 控件行为 | 临时验收（Headless 宿主，只用公开 API）：添加→自动上传→成功、`IsAutoUploadEnabled=false` + `UploadAsync`、重试、上传中移除、`ClearAsync`、`DefaultFiles` 替换、成功时表单 `ValueChanged`、离开再加入视觉树后上传继续、`RejectInList`、图片墙触发入口位置与 `semantic-item` 数量。 |
| 资源 | 计数替身断言每条释放路径恰好释放一次；`WeakReference` 确认控件丢弃后可被回收，且应用持有的 `UploadFile` 不让控件存活。 |
| 输入与拖放 | fake StorageItem 覆盖目录模式、线程池准入、数量策略、租约认领与移交、取消、异常聚合和 `ReplaceExisting`；平台拖放验证见专项设计。 |
| 渲染 | 四种 `ListType` 在 Light/Dark 下与基线一致。 |
| 文档卫生 | `git diff --check`；检索已删除的旧名称只出现在 `changelog.md`。 |

## 目录元数据

枚举时逐段校验名称，拒绝目录跳转、绝对路径和不匹配的文件名。保留源的 DateModified，快照经 UploadFileInfo 传入 UploadFile 和每次重试时生成的 UploadRequest。队列绑定 DisplayName，无须解析本机 URI。
