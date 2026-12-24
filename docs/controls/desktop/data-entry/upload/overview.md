# Upload 桌面版架构设计

本文档定义 `Upload` 桌面版的设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，公开主题区域见 [Upload Semantic Part 契约](semantic-part.md)，内部实现原理见 [Upload 桌面版实现原理](implementation.md)，拖动输入专项契约见 [Upload 拖动上传设计](drag-drop-design.md)，Upload Token 的专项设计见 [Upload Token 设计](token.md)，设计和契约变化记录见 [Upload Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls`（控件与视图）、`AtomUI.Controls.Shared`（模型、transport、调度器） |
| .NET 命名空间 | `AtomUI.Desktop.Controls`（控件）、`AtomUI.Controls`（`UploadFile`、`UploadFileInfo`、transport 契约） |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload` |
| 控件状态 | Stable |

Upload 是上传协调控件：它通过触发入口收集文件，对每个输入批次执行准入，把通过准入的文件放进自己拥有的列表，经由 `IUploadTransport` 上传，并把文件列表作为 Form 值提供给表单。

Upload 不负责网络协议、远端存储和业务附件模型。上传协议由应用提供的 `IUploadTransport` 或内置的 `HttpUploadTransport` 承担；逐文件的业务数据由 `UploadFile.UserData` 携带。

主要源码入口：

- `src/AtomUI.Desktop.Controls/Upload`
- `src/AtomUI.Controls.Shared/Upload`
- `controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload`

## 2. 设计语言

Upload 的设计语言围绕“控件拥有文件状态 + 可组合输入入口 + 可定制列表项”组织。

| 维度 | 含义 | Upload 中的表达 |
| --- | --- | --- |
| 产品语义 | 控件在界面中承担的稳定职责。 | 收集文件、显示上传进度和结果、允许移除与重试，并把结果交给表单。 |
| 内容承载 | 用户数据、展示内容和操作入口如何进入控件。 | 文件只经由选择器、拖放和 `AddFilesAsync` 进入；回填数据经由 `DefaultFiles` 或表单写入；触发入口由 `TriggerContent` 组合。 |
| 状态反馈 | public API、内部状态和伪类如何形成用户可感知反馈。 | `UploadFile.Status`、`Progress`、`IsProgressIndeterminate`、`ErrorMessage` 是唯一状态来源；列表项把状态映射为伪类；Form 错误走 `DataValidationErrors`。 |
| 主题语义 | ControlTheme、SharedToken、控件 Token 和模板绑定如何表达视觉。 | 每种 `ListType` 有一套默认列表项主题；Upload Token 只表达尺寸、间距和动作图标颜色。 |

## 3. API 与契约模型

### 3.1 文件所有权

文件状态只归控件所有：

- `Upload.Files` 是控件拥有的只读列表（`IReadOnlyList<UploadFile>`，实现 `INotifyCollectionChanged`）。通过 `IList` 接口增删会抛出 `NotSupportedException`。列表只经由控件的方法、命令、`DefaultFiles` 和表单写入改变。变化通知逐个订阅者投递：一个订阅者抛出异常不影响其他订阅者（异常投递到 Dispatcher）；订阅者在通知期间引起的再次变化不逐条投递，而在当前通知送达全部订阅者后合并为一次 `Reset`。
- `UploadFile` 的上传状态只由控件写入。应用唯一可写的成员是 `UserData`；每次上传尝试开始时，`UserData` 的当前值随 `UploadRequest` 交给 transport。
- 控件为每个通过准入的 `UploadFileInfo` 创建一个 `UploadFile`，构造函数为 internal。`UploadFile.Restore(...)` 创建没有内容源的展示项，用于回填已上传的文件；它只接受 `Succeeded`、`Failed`、`Cancelled` 三种状态，其他状态抛出 `ArgumentOutOfRangeException`，成功项附带错误信息抛出 `ArgumentException`。

归属规则：

| 文件 | 可以进入的控件 | 离开列表后 |
| --- | --- | --- |
| 控件创建的文件（带内容源，含以 `RejectInList` 进入的文件） | 只属于创建它的控件 | 永远不能再进入任何控件，因为它的内容源可能已经释放。 |
| `Restore` 创建的文件 | 首次进入的控件 | 不再属于任何控件，可以再次加入（例如表单重置把初始值原样写回）。 |

`DefaultFiles` 和表单写入只接受“未归属的 `Restore` 文件”和“已在本控件列表中的文件”；后者原样保留，不重启上传。序列含 `null`、同一文件出现两次、文件由其他线程创建、文件属于其他控件或是已离开列表的带源文件时，抛出 `ArgumentException`，列表保持不变。

线程亲和：`Upload` 与 `UploadFile` 都是 Avalonia 对象，属于创建它们的 UI 线程。所有方法、属性写入和 `UploadFile.Restore` 都在控件所在的 UI 线程调用；transport 只接触 `UploadRequest` 值快照，不接触 `UploadFile`。

### 3.2 核心 public surface

| 契约组 | 代表成员 | 维护含义 |
| --- | --- | --- |
| 文件模型 | `UploadFile`、`UploadFileStatus`、`UploadFile.Restore` | 可绑定的只读状态；`UserData` 是唯一可写字段。 |
| 文件列表 | `Files`、`DefaultFiles`、`IsUploading` | `Files` 只读；`DefaultFiles` 复制替换；`IsUploading` 在任一文件处于 `Queued` 或 `Uploading` 时为 `true`，已取消、仅等待 transport 退出的调用不计入。 |
| 上传 | `UploadTransport`、`IsAutoUploadEnabled`、`MaxConcurrentUploads`、`UploadAsync`、`CancelAsync` | transport 只影响之后开始的上传；并发数修改立即生效。 |
| 列表维护 | `RemoveAsync`、`ClearAsync`、`SuccessAutoRemoveDelay` | 列表立即改变；返回的 Task 在 transport 调用退出、内容源释放后完成。 |
| 输入 | `SelectFilesAsync`、`SelectDirectoriesAsync`、`AddFilesAsync`、`UploadTrigger`、`UploadDropZone` | 所有入口进入同一条输入管线，每个批次触发一次 `AdmissionCompleted`。 |
| 准入 | `AllowedFileTypes`、`MaxFileSize`、`AdmissionPolicy`、`MaxCount`、`CountOverflowBehavior`、`IsMultipleEnabled` | 内置规则 → 自定义策略 → 数量规则，见 3.6。 |
| 列表展示 | `ListType`、`IsListVisible`、`ListMaxHeight`、`ListScrollBarVisibility`、`ItemTemplate`、`ItemActions` | 列表内部滚动；条目内容可整体替换；动作可按位开关。 |
| 触发入口 | `TriggerContent`、`TriggerContentTemplate` | 用户组合 `UploadTrigger` 或 `UploadDropZone`。 |
| 文件动作 | `UploadCommand`、`RemoveCommand`、`PreviewCommand`、`DownloadCommand`、`PreviewRequested`、`DownloadRequested` | 命令参数为 `UploadFile`；默认模板与自定义模板绑定同一组命令。 |
| 观察 | `FileStatusChanged`、`FileRemoved`、`AdmissionCompleted` | 均在 UI 线程触发；进度没有事件，绑定 `UploadFile.Progress`。 |
| Transport | `IUploadTransport`、`UploadRequest`、`UploadProgress`、`UploadResult`、`UploadErrorKind`、`HttpUploadTransport` | 见 3.7。 |
| 内容源 | `UploadFileInfo`、`IUploadFileSource` | transport 通过内容源读取文件，不假定本地路径可访问。 |
| 表单 | `FileValueMode`、`IFormItemAware` | 见 8.5。 |
| 视觉与动效 | `IsMotionEnabled`、`ImageFilePredicate`、Upload Token | 只表达视觉，不保存上传状态。 |

### 3.3 属性默认值

| 成员 | 默认值 | 语义 |
| --- | --- | --- |
| `DefaultFiles` | `null` | 赋值时复制序列替换 `Files`，不观察源集合；被替换掉的文件按 `RemoveAsync` 处理；`null` 清空列表；再次赋同一引用不做任何事。 |
| `UploadTransport` | `null` | 为 `null` 时文件停在 `Ready`。 |
| `IsAutoUploadEnabled` | `true` | 为 `false` 时新文件停在 `Ready`。之后改为 `true` 或设置 transport 都不会自动排队已有文件，需调用 `UploadAsync()`。 |
| `MaxConcurrentUploads` | `3` | 必须 ≥ 1。调大立刻补位；调小不打断正在进行的上传。被取消或移除但 transport 尚未退出的调用继续占用槽位。 |
| `AllowedFileTypes` | `null` | 不按类型拒绝；空集合含义相同。文件选择器使用同一组类型作为过滤器。 |
| `MaxFileSize` | `null` | 不限制大小；负值被拒绝。大小未知的文件不受限制。 |
| `MaxCount` | `int.MaxValue` | `Rejected` 文件不占名额；≤ 0 不接受任何文件。 |
| `CountOverflowBehavior` | `RejectExcess` | 见 3.6。 |
| `AdmissionPolicy` | `null` | 不执行自定义准入。 |
| `IsMultipleEnabled` | `false` | 选择器单选，Drop 只处理第一个顶层项目；不限制目录展开结果和 `AddFilesAsync`。 |
| `ListType` | `Text` | `Text`、`Picture`、`PictureCard`、`PictureCircle`。 |
| `IsListVisible` | `true` | 为 `false` 时四种列表都隐藏全部条目容器，不隐藏触发入口；Text/Picture 中触发入口之后不留列表间距。 |
| `ListMaxHeight` | `double.PositiveInfinity` | 列表区域的最大高度。 |
| `ListScrollBarVisibility` | `Disabled` | 默认不滚动，超高部分被裁剪。 |
| `ItemTemplate` | `null` | 使用主题按 `ListType` 选择的默认条目内容；数据上下文为 `UploadFile`。 |
| `ItemActions` | `Default` | `Preview \| Remove \| Retry`；成员为 `None=0`、`Preview=1`、`Download=2`、`Remove=4`、`Retry=8`。只作用于默认模板。 |
| `SuccessAutoRemoveDelay` | `null` | 不自动移除；取值必须在 0 到 `int.MaxValue` 毫秒之间。 |
| `FileValueMode` | `SuccessfulFiles` | 表单读取成功文件。 |
| `ImageFilePredicate` | `null` | CLR 属性。为空时按 `ContentType` 以 `image/` 开头或文件扩展名判断；只作用于添加进来的文件。 |

### 3.4 方法

选择、添加和上传方法接受可选的 `CancellationToken`。`CancelAsync`、`RemoveAsync` 和 `ClearAsync` 不接受。

| 方法 | 契约 |
| --- | --- |
| `SelectFilesAsync` / `SelectDirectoriesAsync` | 打开系统选择器并把结果送入输入管线；目录选择只取所选目录直接包含的文件，最多枚举 10,000 项。平台没有存储提供者时什么也不做。Task 在批次处理完毕后完成，不等待上传。 |
| `AddFilesAsync(files, ct)` | 返回 `Task<UploadAdmissionResult>`。序列只读取一次，按 `Programmatic` 批次执行准入和数量检查。结果与 `AdmissionCompleted` 传递的对象相同，完成时可能仍在上传。内容源归应用管理。 |
| `UploadAsync(ct)` | 返回 `Task<IReadOnlyList<UploadAttemptResult>>`。按调用时列表顺序为所有 `Ready` 文件各返回一项，其他状态的文件不参与。没有候选时返回空列表。 |
| `UploadAsync(file, ct)` | 返回 `Task<UploadAttemptResult>`。上传指定的 `Ready` 文件，或重试 `Failed`、`Cancelled` 文件。成功排队才重置上次进度、错误和结果。 |
| `CancelAsync(file)` | `Queued`、`Uploading` 文件立即变为 `Cancelled` 并留在列表中；Task 在 transport 调用退出后完成，不会失败。 |
| `RemoveAsync(file)` | 文件立即离开 `Files` 并触发 `FileRemoved`；`Queued`、`Uploading` 文件同时转为 `Cancelled`（控件不再为它触发 `FileStatusChanged`）。Task 在 transport 调用退出、内容源释放后完成。不理会取消的 transport 只推迟内容源释放，不卡住列表。 |
| `ClearAsync()` | 取消全部输入批次，移除全部文件。方法返回前列表已空，并已为每个文件触发 `FileRemoved`；Task 在被取消的批次结束、所有 transport 调用退出、所有内容源释放后完成。它是应用一次性释放控件全部资源的入口。 |

对不在本控件列表中的文件、或当前状态不允许该操作的文件，上传、取消和移除方法什么也不做并立即完成。`file` 为 `null` 时抛出 `ArgumentNullException`。应用处理器（`FileRemoved`、`FileStatusChanged`、表单通知、`Files` 订阅者）抛出的异常在控件完成自身步骤之后投递到 Dispatcher 重新抛出，不会让 `RemoveAsync`、`ClearAsync`、`DefaultFiles` 或表单写入失败；`DefaultFiles` 与表单写入只在序列违反归属规则时同步抛出 `ArgumentException`。

每个 `UploadAttemptResult` 只描述这一次请求。`File` 指向列表中的实际文件，它的实时状态可能已经改变。读取本次响应、错误或异常时使用 `attempt.Result`。事件处理器立即重试、文件被移除或其他文件先完成，都不会改写先前的结果。传输返回的 `Payload` 仍引用应用提供的对象。

| `Status` | 可读取的结果 |
| --- | --- |
| `NotStarted` | `NotStartedReason` 区分不在列表、控件已离树、缺少传输服务、仍有尝试在进行、文件状态不允许和内容源已释放。 |
| `Succeeded` | `Result` 保留此次上传的 `RemoteUrl` 和 `Payload`。 |
| `Failed` | `Result` 保留 `ErrorKind`、`ErrorMessage` 和 `Exception`。传输失败仍可正常取得尝试结果。 |
| `Cancelled` | 已排队或正在传输的文件因单项取消、移除或清空等原因终止。`Result` 和 `NotStartedReason` 均为空。 |

调用者取消 `ct` 时，等待方收到 `OperationCanceledException`，只取消本次调用中仍未结束的尝试。同一文件后续的重试不受影响。上传任务可以在取消时完成，释放内容源仍须等待传输实际退出。

### 3.5 事件与命令

| 事件 | 参数 | 时机 |
| --- | --- | --- |
| `AdmissionCompleted` | `UploadAdmissionResult` | 每个输入批次恰好一次，批次资源释放之后；从不在启动批次的调用内同步触发。 |
| `FileStatusChanged` | `UploadFileStatusChangedEventArgs`（`File`、`OldStatus`、`NewStatus`） | 列表中任一文件状态变化之后；文件已带有新状态及其关联值。 |
| `FileRemoved` | `UploadFileEventArgs`（`File`） | 文件离开列表之后：移除、清空、`DefaultFiles` 或表单替换、`ReplaceExisting`、成功自动移除。 |
| `PreviewRequested` | `UploadFileRequestEventArgs`（`File`、`Handled`） | `PreviewCommand` 执行时；未处理、文件仍在列表中、为图片且 `PreviewUri` 能作为图片源时，控件打开内置图片预览（需要控件在视觉树中）。预览已打开时改为显示新图片并把预览窗口置前。 |
| `DownloadRequested` | `UploadFileRequestEventArgs` | `DownloadCommand` 执行时；控件没有默认下载行为。 |

`UploadAdmissionResult` 报告 `BatchId`、`Source`（`UploadSource`）、`Status`（`UploadBatchStatus`）、仅在 `Failed` 时出现的 `FailureReason`（`UploadBatchFailureReason`）、`AcceptedFiles`（`IReadOnlyList<UploadFile>`，即 `Files` 中的条目，可直接传给 `UploadAsync(file)`）和 `RejectedItems`。以 `RejectInList` 进入列表的文件只出现在 `RejectedItems` 中，同时是 `Files` 的条目。两份列表均只读，记录该批次的成员。移除文件后仍可查到它曾被接受。

单项拒绝并不导致整个批次失败。即使全被拒绝，批次也可能 `Completed`。批次取消或处理失败时先触发 `AdmissionCompleted`，再由等待方收到取消异常或处理异常。事件处理器抛出的异常也会传播给调用者。选择器和拖放入口继续通过该事件报告准入结果。

| 命令 | 参数 | `CanExecute` |
| --- | --- | --- |
| `UploadCommand` | `UploadFile` | 文件在列表中、`CanUpload` 为真、状态为 `Ready`/`Failed`/`Cancelled`、已设置 transport、控件从未挂载或当前仍在视觉树中。默认模板的重试按钮绑定它。 |
| `RemoveCommand` | `UploadFile` | 文件在列表中。 |
| `PreviewCommand` | `UploadFile` | 文件在列表中。 |
| `DownloadCommand` | `UploadFile` | 文件在列表中。 |

### 3.6 准入

准入顺序固定：内置规则（`AllowedFileTypes` → `MaxFileSize`）→ `AdmissionPolicy` → 数量规则。

```csharp
public interface IUploadAdmissionPolicy
{
    ValueTask<UploadAdmissionDecision> EvaluateAsync(
        UploadAdmissionContext context,
        CancellationToken cancellationToken = default);
}

public sealed class UploadAdmissionDecision
{
    public static UploadAdmissionDecision Accept();
    public static UploadAdmissionDecision Reject(string? rejectionCode = null, string? message = null);
    public static UploadAdmissionDecision RejectInList(string message, string? rejectionCode = null);
}
```

- 策略在线程池线程上执行，每个文件调用一次，不能访问 Avalonia 控件。策略抛出与批次取消令牌匹配的 `OperationCanceledException` 时整个批次取消；其他异常只以 `AdmissionPolicyFailed` 拒绝当前文件。
- `Reject`：文件不进入列表，在 `AdmissionCompleted.RejectedItems` 中以 `AdmissionRejected` 报告。
- `RejectInList`：文件以 `Rejected` 状态进入列表并以 `message` 作为 `ErrorMessage`，内容源立即释放；可以移除，不能上传。它同时在 `RejectedItems` 中报告。
- 内置规则的拒绝一律不入列表：`FileTypeNotAllowed`、`FileTooLarge`。
- 数量规则只计算非 `Rejected` 文件。`RejectExcess` 按候选顺序接受剩余容量内的文件；`RejectBatch` 在接受文件数超过容量时拒绝整批（`RejectInList` 文件不计入判断）；`ReplaceExisting` 在本批至少接受一个文件时移除列表中的全部文件（含 `Rejected` 文件），本批超过 `MaxCount` 的部分被拒绝。数量拒绝的原因为 `CountLimitExceeded`。

### 3.7 Transport

```csharp
public interface IUploadTransport
{
    Task<UploadResult> UploadAsync(
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken);
}
```

- `UploadRequest`（`FileId`、`Name`、`Size`、`ContentType`、`UserData`、`Source`）是每次上传尝试开始时在 UI 线程取的值快照，任意线程读取都安全；`Source` 在尝试结束前保持有效。
- `UploadAsync` 可以同时为多个文件调用，在线程池上运行；进度可以从任意线程上报，以字节计（`UploadProgress(BytesSent, TotalBytes)`）。`TotalBytes` 为空时 `Progress` 保持不变，`IsProgressIndeterminate` 为真。
- 结果：`UploadResult.Success(remoteUrl, payload)` 或 `UploadResult.Failure(kind, message, exception)`；`Failure` 不接受 `UploadErrorKind.None`。成功结果的 `RemoteUrl` 写入 `UploadFile.RemoteUrl`。
- 取消：控件取消一次调用（`CancelAsync`、移除、清空、替换）后，文件立即进入 `Cancelled`，调用随后返回的任何结果都被丢弃。调用在控件未取消时抛出 `OperationCanceledException`，记为失败：内部异常为 `TimeoutException` 时为 `Network`，否则为 `Unknown`。其他异常记为 `Failure(Unknown, null, exception)`；返回 `null` 也记为 `Unknown` 失败。
- 失败界面显示 `ErrorMessage`；它为空时默认模板显示本地化的通用失败文案 `UploadFailed`，文件本身不变。

**有界时间义务**：`IUploadTransport.UploadAsync` 必须在有限时间内结束。内容源要等调用真正退出才释放，被取消的调用在退出前继续占用并发槽位，`RemoveAsync`、`ClearAsync` 返回的 Task 也要等它退出才完成。自定义 transport 必须响应取消令牌并为每一段等待设置上限。

内置 `HttpUploadTransport`（`AtomUI.Controls.Shared`）：

| 方面 | 契约 |
| --- | --- |
| 构造 | `HttpUploadTransport(HttpClient httpClient, Uri endpoint, string fieldName = "file")`；`endpoint` 必须是绝对 `http`/`https` 地址；不释放 `HttpClient`，可同时服务多个上传。 |
| 请求 | `multipart/form-data` POST，文件内容从内容源流式发送并按写出字节报告进度。`filename` 按浏览器方式写原始 UTF-8，`"`、CR、LF 转义为 `%22`、`%0D`、`%0A`，不发送 `filename*`。同一请求的重发串行读取源文件，进度不回退。 |
| 有界时间 | `StallTimeout`（init，默认 60 秒，≥ 1 毫秒且有限）约束打开文件、每写出一块数据、最后一块之后等待响应头和每次读取响应正文；`MaxResponseBodySize`（init，默认 1 MiB，> 0）限制读入 `Payload` 的正文。`HttpClient.Timeout` 叠加生效并限制到响应头为止的时间，大文件应设为 `Timeout.InfiniteTimeSpan` 并依靠 `StallTimeout`。 |
| 结果分类 | 2xx 成功：`RemoteUrl` 取 `Location` 头（只接受 http/https，相对地址按最终请求地址解析），`Payload` 为正文字符串；正文过大或读取出错时 `Payload` 为空，成功不变为失败。4xx 为 `Client`，5xx 为 `Server`，其他状态码为 `Unknown`；文件无法打开、读取或与 `Size` 不符为 `File`；连接失败、超时、停滞为 `Network`；不可回绕的源需要重发时为 `Unknown`。调用方令牌取消时抛出 `OperationCanceledException`。 |
| 扩展点 | `protected virtual ValueTask ConfigureRequestAsync(...)` 在发送前定制请求（加头、加字段）；`protected virtual ValueTask<UploadResult> ParseResponseAsync(...)` 把响应解析为结果。覆写读取正文时自行负责有界时间。 |

### 3.8 公共类型摘要

```csharp
public sealed class UploadFile : AvaloniaObject
{
    public Guid Id { get; }
    public string Name { get; }
    public long? Size { get; }
    public string? ContentType { get; }
    public Uri? LocalPath { get; }
    public bool IsImage { get; }

    public UploadFileStatus Status { get; }
    public double Progress { get; }               // 0–100
    public bool IsProgressIndeterminate { get; }
    public string? ErrorMessage { get; }
    public UploadResult? Result { get; }
    public Uri? RemoteUrl { get; }
    public Uri? PreviewUri { get; }               // RemoteUrl ?? LocalPath
    public bool CanUpload { get; }                // 有内容源、没有进行中的尝试、状态为 Ready/Failed/Cancelled

    public object? UserData { get; set; }

    public static UploadFile Restore(string name, Uri? remoteUrl = null, long? size = null,
        UploadFileStatus status = UploadFileStatus.Succeeded, string? errorMessage = null, object? userData = null);
}

public sealed class UploadAttemptResult
{
    public UploadFile File { get; }
    public UploadAttemptStatus Status { get; }
    public UploadNotStartedReason? NotStartedReason { get; }
    public UploadResult? Result { get; }
}

public enum UploadAttemptStatus { NotStarted, Succeeded, Failed, Cancelled }
public enum UploadNotStartedReason
{
    NotInList, Detached, MissingTransport, AlreadyInProgress, InvalidStatus, MissingSource
}
public enum UploadFileStatus { Ready, Queued, Uploading, Succeeded, Failed, Cancelled, Rejected }
public enum UploadErrorKind { None, Network, Server, Client, File, Unknown }
public enum UploadFileValueMode { AllFiles, SuccessfulFiles, Results }
public enum UploadSourceKind { Files, Directories }
```

`UploadFile` 的状态属性均为可绑定的 Direct 属性。`Restore` 的 `IsImage` 按 `name` 的扩展名判断，`name` 没有扩展名时按 `remoteUrl` 的路径判断。`UploadRequest` 与 `UploadResult` 是按引用比较的 sealed class。

### 3.9 推荐用法

```xml
<atom:Upload x:Name="AttachmentUpload"
             UploadTransport="{Binding UploadTransport}"
             IsAutoUploadEnabled="False"
             MaxFileSize="10485760"
             ListMaxHeight="180"
             ListScrollBarVisibility="Auto">
    <atom:Upload.TriggerContent>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <atom:UploadTrigger SourceKind="Files">
                <atom:Button Content="选择文件" />
            </atom:UploadTrigger>
            <atom:UploadTrigger SourceKind="Directories">
                <atom:Button Content="选择文件夹" />
            </atom:UploadTrigger>
        </StackPanel>
    </atom:Upload.TriggerContent>
</atom:Upload>
```

```csharp
// 仅上传本次添加的文件，避免把之前的 Ready 文件一起提交。
AttachmentUpload.IsAutoUploadEnabled = false;
var admission = await AttachmentUpload.AddFilesAsync(files, cancellationToken);
if (admission.RejectedItems.Count > 0 || admission.AcceptedFiles.Count == 0)
{
    return;
}

var attempts = await Task.WhenAll(admission.AcceptedFiles.Select(
    file => AttachmentUpload.UploadAsync(file, cancellationToken)));
if (attempts.Any(attempt => attempt.Status != UploadAttemptStatus.Succeeded))
{
    return;
}
var stored = attempts.Select(attempt => attempt.Result!.RemoteUrl).ToArray();

// 回填：Restore 文件在 UI 线程创建。
AttachmentUpload.DefaultFiles = saved.Select(item => UploadFile.Restore(item.Name, item.Url)).ToArray();
```

## 4. 行为与状态模型

### 4.1 文件状态

```text
           输入批次（准入通过）
                 │
      IsAutoUploadEnabled=true 且有 transport ──┐
                 │                     ▼
               Ready ──UploadAsync──▶ Queued ──槽位──▶ Uploading ──▶ Succeeded
                                      │                  │  └────────▶ Failed
                                      └──CancelAsync──┐  └─CancelAsync▶ Cancelled
                                                      ▼
   Failed / Cancelled ──UploadAsync（重试）──▶ Queued   Cancelled

           输入批次（RejectInList）──▶ Rejected（终态）
           离开视觉树时的 Ready ──▶ Cancelled（ErrorMessage = 需要重新选择文件）
```

- `Ready` 与 `Queued` 在界面上使用不同的本地化文案（`Ready`、`Queued`）。
- 排队文件到达槽位时若 transport 已被置空，文件进入 `Cancelled`。
- `Succeeded` 与 `Rejected` 没有出边；成功文件不能再次上传。
- 进度只在 `Uploading` 时写入；文件进入终态后到达的进度被丢弃。

### 4.2 内容源规则

| 文件状态 / 事件 | 内容源 |
| --- | --- |
| `Ready`、`Queued`、`Uploading`、`Failed`、`Cancelled` | 保留（供上传与重试） |
| 进入 `Succeeded` | 立即释放 |
| 进入 `Rejected` | 立即释放 |
| 移除、清空、被 `DefaultFiles` 或表单替换、`ReplaceExisting` | `Queued`、`Uploading` 文件转为 `Cancelled` 并取消进行中的调用，transport 调用退出后恰好释放一次 |
| 离开视觉树 | 见 4.3 |

内容源释放后 `CanUpload` 为假，默认模板不再显示重试按钮。控件只释放自己创建的内容源（选择器与拖放产生的存储项租约）；`AddFilesAsync` 传入的内容源由应用管理，安全释放点是文件成功，或 `RemoveAsync`/`ClearAsync` 返回的 Task 完成。

### 4.3 离开视觉树

重新挂接不算离开。控件离开视觉树时只登记一次检查，在 UI 线程下一次空闲（`DispatcherPriority.Background`）时执行；检查执行前控件按仍在视觉树中工作。若此时控件已重新加入视觉树（例如被移入缩放浮层或停靠面板），什么都不释放；多次离开与重新加入以最新一次为准。

检查时仍未重新加入视觉树（例如切换 Tab、关闭窗口），控件不取消进行中的上传，但释放其他全部资源：

- `Queued`、`Uploading` 文件继续上传直到终态；进入 `Succeeded` 时照常释放内容源，进入 `Failed` 或 `Cancelled` 时同时释放内容源。
- `Ready` 文件立即释放内容源并转为 `Cancelled`，`ErrorMessage` 为本地化文案“需要重新选择文件”（`SourceReleased`），之后的 `UploadAsync()` 不会静默跳过它们。
- `Failed`、`Cancelled` 文件立即释放内容源，保留原状态和原错误信息。
- 进行中的输入批次被取消，批次持有的资源由批次释放；离开期间发起的新输入一律以 `Cancelled` 批次结束，不创建文件。
- 离开期间 `UploadAsync` 与 `UploadCommand` 不启动上传，也不打开内置预览；作为模板部件的预览宿主随控件离开视觉树而关闭自己的对话框。
- 成功自动移除的计时继续运行，到期照常移除。
- 释放之后再重新加入视觉树，不恢复任何已释放的内容源；新添加的文件照常工作。

从未加入视觉树的控件同样不会被文件反向持有。它照常接受 `AddFilesAsync`、`DefaultFiles`、表单写入和上传，也不释放任何内容源，但只在文件排队到安定（含已取消调用的退出）期间订阅文件并作为其强 `Owner`；其余时候文件只弱引用控件。因此应用持有 `Files` 中的文件、丢弃从未显示的控件后，控件可以被回收。控件首次加入视觉树时订阅全部文件，之后行为与一直在视觉树中的控件相同。

## 5. 视觉与主题模型

| 主题文件 | 职责 |
| --- | --- |
| `UploadTheme.axaml` | 根模板。Text/Picture：触发区 `PART_TriggerContent` 在上、带 `semantic-list` 的 `PART_UploadList` 在下；PictureCard/PictureCircle：独立的图片墙模板，只有 `PART_UploadList`，`TriggerContent` 交给列表作为尾随内容。两种模板都含不参与布局的内置预览宿主 `PART_ImagePreviewer`。 |
| `UploadListTheme.axaml` | 列表 shell：内部自动隐藏的 `atom:ScrollViewer`；按 `ListType` 选择条目容器主题；图片墙使用 `UploadPictureWrapPanel` 作为条目面板。 |
| `UploadListItemTheme.axaml` | 唯一条目容器 `UploadListItem` 的基础主题，以及四个带 key 的默认条目主题：`UploadTextListItemTheme`、`UploadPictureListItemTheme`、`UploadPictureCardListItemTheme`、`UploadPictureCircleListItemTheme`。 |
| `UploadThumbnailTheme.axaml` | 缩略图：图片且有源时显示图片，否则显示文件图标；加载失败显示图片图标。 |
| `UploadTriggerTheme.axaml` | 触发器 shell；`PictureCard`/`PictureCircle` 下为 `PictureCardSize` 的虚线卡片，`PictureCircle` 的圆角由 `UploadThumbnailCornerRadiusConverter` 按尺寸计算。 |
| `UploadDropZoneTheme.axaml` | 拖放行为 shell，只承载用户内容。 |
| `UploadDefaultDropAreaTheme.axaml` | 默认拖放视觉，不处理拖动数据。 |

主题规则：

- 条目容器根据文件状态设置伪类 `:ready`、`:queued`、`:uploading`、`:succeeded`、`:failed`、`:cancelled`、`:rejected`，图片文件另有 `:image`，显示 `ItemTemplate` 时设置 `:custom-content`。默认条目内容只由这些伪类驱动状态视觉。
- `ItemTemplate` 替换条目内容，数据上下文为 `UploadFile`；模板内用编译绑定读取文件，并以 `$parent[atom:Upload]` 绑定控件命令。`ItemActions` 只控制默认模板显示哪些动作：预览只对成功文件显示，并且要么应用订阅了 `PreviewRequested`，要么内置预览能打开该文件（图片且 `PreviewUri` 可作为图片源）；下载只对成功文件显示；重试只对 `CanUpload` 的失败或取消文件显示。四种列表使用同一规则。
- 默认模板对失败、拒绝和取消的文件以提示显示 `ErrorMessage`；失败文件没有自己的消息时显示通用文案 `UploadFailed`；被拒绝的文件以 `Rejected` 文案标识。
- 键盘访问：Text 条目行可获得焦点（无障碍名称为文件名），焦点框贴合灰色行框及其圆角，可预览时文件名链接也可获得焦点；悬停才出现的移除按钮在 `:focus-within` 时同样显示；图片墙卡片的动作遮罩在悬停或 `:focus-within` 时显示。
- 内置图片预览：模板中唯一隐藏的 `ImagePreviewer` 作为对话框宿主，`PreviewRequested` 未处理时显示该图片；预览已打开时替换为新图片；对话框关闭或打开失败后释放预览项。
- 触发入口不作为文件项渲染。Text/Picture 的触发入口位于列表之外；PictureCard/PictureCircle 的触发入口由 `UploadPictureWrapPanel` 作为尾随元素放在最后一张可见卡片之后、同一换行流中，它由面板自己的 presenter 承载，不在面板 `Children` 中，不进入 `Files`，不获得 `semantic-item`。
- 圆形圆角只在 `UploadThumbnailCornerRadiusConverter` 中计算：一个 `Bounds` 输入时返回较短边的一半（`PictureCircle` 的卡片、内容框和触发入口）；外圆角加内缩（内容框外边距）与边框三个输入时返回内层圆角（卡片内容贴合外框）。图片由内容框裁剪。`PictureCircle` 的文字与进度条按各自所在高度取边框内圆的弦宽（两侧各留 2 DIP），不受内容框裁剪。
- 滚动区域只包裹列表，不包裹触发入口。
- Token 只表达视觉变量，不承载上传状态或 Form 错误，见 [Upload Token 设计](token.md)。

公开 Semantic Part 为 `root`、`list` 与 `item`。`list` 在四种 `ListType` 下都是唯一文件列表；`item` 只表示真实文件的条目容器。完整 Selector、ContractType、状态矩阵和定制边界见 [Upload Semantic Part 契约](semantic-part.md)。

## 6. 控件家族或集成关系

| 类型 | 关系 |
| --- | --- |
| `Upload` | 协调器：拥有 `Files`、调度器、输入管线、Form 适配和生命周期释放。 |
| `UploadFile` | 共享程序集中的文件模型，不持有视觉控件；`Owner` 为 internal。 |
| `UploadTrigger` | public 点击入口，按 `SourceKind` 调用最近祖先 `Upload` 的选择方法；附着期间跟随该 `Upload` 的 `ListType` 与 `IsMotionEnabled`。 |
| `UploadDropZone` | public 拖放入口，唯一的 DragDrop owner，把 Drop 快照交给最近祖先 `Upload` 的输入管线。 |
| `UploadDefaultDropArea` | public 默认拖放视觉，只渲染内容。 |
| `UploadList`、`UploadListItem`、`UploadThumbnail` | internal 视图类型，用户可观察但不可依赖其类型。 |
| `ImagePreviewer` | 内置图片预览的对话框宿主。 |
| `HttpUploadTransport` | 内置 transport；应用也可实现 `IUploadTransport`。 |

Form 集成：Upload 实现 `IFormItemAware`，读取、写入、清空语义见 8.5；错误状态以 Avalonia `DataValidationErrors` 为准，Upload 不另建错误机制。

## 7. 兼容性不变量

- 外部不能增删 `Files`，`UploadFile` 的上传状态不能由外部写入；不存在任何“外部集合同步”路径。
- 不提供能伪造 `Queued` 或 `Uploading` 的公共入口。
- 一个文件同时只属于一个控件；带内容源的文件离开列表后不能再进入任何控件。
- 每一项获取的资源都有不依赖应用配合的确定释放点；离开视觉树在下一次空闲时仍未重新挂接，才不取消进行中的上传而释放其他资源；重新挂接（换父级）不释放任何资源。
- 移除与清空立即作用于列表，内容源释放推迟到 transport 调用退出之后。
- 没有 transport 时文件停在 `Ready`；设置 transport 或打开 `IsAutoUploadEnabled` 不会自动排队已有文件。
- 触发入口不进入 `Files`，不获得 `semantic-item`。
- `root`、`list`、`item` 的 selector class、route、ContractType 和 cardinality 属于公共主题 API；所有内置模板变体实现相同契约。
- `UploadDropZone` 与 `UploadDefaultDropArea` 的 ControlTheme、模板视觉树、Token 映射、布局和默认渲染保持稳定；默认四种列表在 Light/Dark 下的视觉保持稳定。
- 不通过运行时反射扫描 public API、Token 或 Gallery 示例数据。

## 8. 专项模型

### 8.1 文件选择模型

`UploadTrigger.SourceKind` 与 `UploadDropZone.SourceKind` 决定点击后的选择动作：

- `Files`：打开文件选择器，以 `AllowedFileTypes` 为过滤器。
- `Directories`：打开目录选择器，取所选目录直接包含的文件。

文件与目录触发器可以并存于同一个 `TriggerContent`。两种选择器的 `AllowMultiple` 都取自 `IsMultipleEnabled`。

### 8.2 拖动输入模型

`UploadDropZone` 只在 `Drop` 阶段取得一次 StorageItem 快照；`DragEnter` 和 `DragOver` 只检查数据格式并明确返回 `Copy` 或 `None`。顶层多选限制、目录展开、准入、数量和资源释放全部收敛到 `Upload` 的统一输入管线。默认契约为 `IsOpenFileDialogOnClick=true`、`SourceKind=Files`、`IsFileDropEnabled=true`、`DirectoryDropMode=Reject`、`MaxDirectoryDepth=32`、`MaxEnumeratedItems=10000`；`DragState` 与 `IsDropProcessing` 只表达运行状态。完整契约见 [Upload 拖动上传设计](drag-drop-design.md)。

### 8.3 列表滚动模型

- `ListMaxHeight` 控制列表最大高度，`ListScrollBarVisibility` 控制垂直滚动条。
- 内部滚动容器使用 AtomUI `ScrollViewer` 的 lite/auto-hide 模式。
- Text/Picture 的触发入口位于滚动区域外；PictureCard/PictureCircle 的尾随入口随卡片在列表的换行流中排列。

### 8.4 成功自动移除模型

`SuccessAutoRemoveDelay` 不为空时，文件进入 `Succeeded` 后开始计时，到期按 `RemoveAsync` 的语义移除并触发 `FileRemoved`。文件离开 `Succeeded` 或提前离开列表时计时取消；离开视觉树不取消计时。

### 8.5 Form 与验证模型

| 操作 | 语义 |
| --- | --- |
| 读取 | 按 `FileValueMode` 返回新数组：`AllFiles` 为全部 `UploadFile`，`SuccessfulFiles` 为成功文件，`Results` 为成功文件的 `UploadResult`。 |
| 写入 | `IEnumerable<UploadFile>` 按 `DefaultFiles` 的规则替换列表（同一序列重复写入也生效）；其他值（含 `null`）清空列表。列表在调用内同步改变并立即触发 `ValueChanged`，取消上传和释放内容源在之后完成。 |
| 清空 | 同步清空列表并通知，再在后台完成与 `ClearAsync()` 相同的取消与释放。 |
| 变化通知 | 列表变化（在每个 `FileRemoved` 之后），以及任一文件进入或离开 `Succeeded`；必填校验因此在上传成功后重新执行。 |
| 校验状态 | `NotifyValidateStatus` 默认不处理；错误呈现以 `DataValidationErrors` 为准。 |

## 9. 文档导航与验证策略

关联文档：

- [Upload 桌面版实现原理](implementation.md)
- [Upload Semantic Part 契约](semantic-part.md)
- [Upload 拖动上传设计](drag-drop-design.md)
- [Upload Token 设计](token.md)
- [Upload Changelog](changelog.md)

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在，检索已删除的旧名称只出现在 `changelog.md`。 |
| Public API | 覆盖属性默认值、方法返回时机、事件顺序、命令 `CanExecute` 和归属校验。 |
| 状态模型 | 覆盖添加→自动上传→成功、手动上传、重试、上传中移除、`ClearAsync`、`DefaultFiles` 替换、`RejectInList`、离开再加入视觉树后上传继续。 |
| 资源 | 每条释放路径恰好释放一次；控件丢弃后可被回收，应用持有的 `UploadFile` 不让控件存活。 |
| Transport | 调度器并发、排队、取消、进度合并、终态后丢弃；`HttpUploadTransport` 的结果分类与有界时间。 |
| AXAML/Theme | 四种 `ListType` 的默认条目、伪类、触发入口位置、列表内部滚动和 Light/Dark 主题。 |
| Token | 检查 Token 类型、三套设计语言的 `UploadTokenRule`、AXAML 引用和 `token.md` 同步。 |
| Semantic Part | 验证 descriptor、四种 `ListType` 的 marker、生成 Style route，以及 `semantic-item` 数量等于 `Files.Count`。 |

## 上传目录里的同名文件

拖入文件夹时，`UploadFile.RelativePath` 从所选文件夹名开始，以 `/` 分隔。队列显示 `DisplayName`，例如 `project/a/note.txt`，`Name` 仍为 `note.txt`。程序添加时可初始化 `UploadFileInfo.RelativePath`。单文件和缺失修改时间分别返回空路径和空时间。

每段名称都必须有非空白内容。目录上传拒绝 `.`、`..` 以及含 `/`、`\`、`:` 或空字符的名称。即使本地文件系统允许冒号或反斜杠，也会以 `InvalidRelativePath` 拒绝该文件或目录分支，其余同级项继续处理。读取源数据失败时才报告 `StorageReadFailed`。单独选择的文件没有目录相对路径，不受这项路径规则限制。程序赋予非法相对路径、或末段与文件名不一致时抛出 `ArgumentException`。

自定义传输可读取 `UploadRequest.RelativePath` 和 `DateModified`。默认 HTTP 上传沿用单独的文件名，服务端接收路径时仍应独立校验。
