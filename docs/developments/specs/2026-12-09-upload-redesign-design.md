# Upload 控件重做设计

日期：2026-12-09。状态：用户已选定方案 A（全量重做），本文待用户确认。

边界：

- 不保留任何兼容层。旧的公共类型、属性、事件、方法和内部实现一律删除，不留转发、`[Obsolete]` 或别名。
- 冗余代码全部删除：只为旧设计存在的镜像集合、中继属性、重复逻辑和无人使用的契约字段，在本次重做中必须移除，不得以“以后再清理”保留。
- 只使用 AtomUI 与项目当前锁定版本 Avalonia 的公开 API；需要查阅 Avalonia 源码时，按项目锁定的版本 tag 阅读，不读本地过期副本。
- 拖动协商、目录遍历和平台矩阵沿用 [Upload 拖动上传设计](../../controls/desktop/data-entry/upload/drag-drop-design.md) 已验证的行为，本次只改它与控件之间的接口。

## 1. 为什么重做

现状（`release/6.0`，v6.3.4）的主要问题：

1. `Files` 是外部可写的双向绑定列表，`Upload.cs` 的 1717 行里大部分在防御外部增删、整体替换和不带通知的普通列表，并为此维护 `_acceptedFileInfos`、`_observedFileItems`、`_effectivePictureItems` 三份镜像。
2. `UploadFileItem` 的 `Id`、`Status`、`Progress`、`Result` 全部对外可写；文件内容源不在条目上，只能按 Guid 去旁表查。
3. `AutoUpload=false` 之后没有公开方法启动上传，手动提交场景做不了；重试只是内部命令。
4. 前置拦截有三套：`AllowedFileTypes`、`AdmissionPolicy`、`UploadTaskAboutToScheduling`。事件里 `Cancel` 和 `CancelWithInTaskList` 行为相同，被拦截的文件显示为“失败”。
5. 调度器用锁、回调对象和维护闸门；回到 UI 线程时在工作线程上同步阻塞等待（`RunOnUiThread`），每次进度上报都走一遍，没有节流。
6. 视图层把条目的 7 个属性用 C# 逐个绑到容器，容器再转给内容控件；图片类列表有 2 族 × 4 种状态共 8 个内部内容控件；圆形圆角逻辑在 `UploadTrigger` 和 `AbstractUploadPictureContent` 各写一遍。使用者没有条目模板、下载动作和动作开关。
7. `FileUploadResult` 的 `ResumableSessionId`、`BytesUploaded`、`FileHash`、`InternalErrorMessage`、`AverageSpeed` 在仓库中无人使用；进度被压成百分比；没有内置 transport。
8. 两处缺陷：离开视觉树（例如切换 Tab）即取消全部上传并释放内容源，之后无法重试；上传成功不通知表单，必填校验不会重新触发。

## 2. 目标、非目标、反目标

目标：

- 文件状态只归控件所有，外部只读；控件内部不再需要任何镜像集合。
- 补齐手动上传、按文件上传/取消/移除，并能 `await` 到上传结束。
- 一个前置准入入口，覆盖“拒绝且不入列表”和“拒绝但留在列表里显示原因”两种需求。
- 调度单线程化，无锁，进度按帧节流。
- 列表项可定制模板和动作；视图层不再逐属性中继。
- 修复第 1 节第 8 条的两处缺陷。
- 删除全部冗余代码（见第 11 节清单）。

非目标：

- 断点续传、分片上传、秒传。相关字段一并删除，未来需要时再按真实需求设计。
- 移动端 Upload。模型放在共享程序集，但本次不做移动端控件。
- 改变拖动协商、目录遍历规则和默认拖动区视觉。

反目标（做到了也算失败）：

- 重做后仍存在任何形式的“外部集合同步”代码路径。
- 为了让 Gallery 演示状态而让 `UploadFile` 状态重新对外可写。
- 留下旧类型、旧事件或旧属性的转发或别名。
- 默认四种列表的视觉与现状出现非预期差异。

## 3. 方案对比

| 方案 | 内容 | 取舍 |
| --- | --- | --- |
| A 全量重做（选定） | 模型、API、调度、生命周期、视图全部重做 | 改动最大，Gallery、文档、三套设计语言的 Token 规则和 pt-BR 语言包都要跟着改；换来的是视图层的中继和假条目一起消失。 |
| B 只改模型和流程 | 视图只做必要适配 | 视图层冗余和定制能力留到下一轮，模型改了视图不跟，会留下一半旧结构。 |
| C 保留可写 `Files` | 修缺陷、补手动上传、合并拦截 | 防御代码和三份镜像都留着，复杂度基本不降。 |

用户选择 A。视图层的属性中继和图片墙假条目都源于“模型不归控件所有”，只改模型会留下为旧模型服务的视图结构。

## 4. 程序集与命名

- 非视觉部分（模型、transport 契约、内置 HTTP transport、调度器、内容源）放在 `AtomUI.Controls.Shared/Upload/`，命名空间 `AtomUI.Controls`。该程序集已引用 Avalonia，并对 `AtomUI.Desktop.Controls` 和测试程序集开放 internal。
- 控件与视图放在 `AtomUI.Desktop.Controls/Upload/`，命名空间 `AtomUI.Desktop.Controls`。
- 删除 `AtomUI.Controls/Upload/UploadFileItem.cs` 及 `ImagePreviewTypeForwards.cs` 中对它的 `TypeForwardedTo`。
- 名称中去掉 `Task` 一词：对外只有“文件”和“上传”，没有“任务”。

## 5. 模型

### 5.1 `UploadFile`

```csharp
public sealed class UploadFile : AvaloniaObject
{
    // 身份与元数据：创建后不变
    public Guid Id { get; }
    public string Name { get; }
    public long? Size { get; }
    public string? ContentType { get; }
    public Uri? LocalPath { get; }
    public bool IsImage { get; }

    // 上传状态：只由控件写入（internal setter），全部可绑定
    public UploadFileStatus Status { get; }
    public double Progress { get; }          // 0–100
    public bool IsProgressIndeterminate { get; } // 上传中且 transport 未给出总字节数
    public string? ErrorMessage { get; }
    public UploadResult? Result { get; }
    public Uri? RemoteUrl { get; }            // 成功结果或回填值
    public Uri? PreviewUri { get; }           // RemoteUrl ?? LocalPath
    public bool CanUpload { get; }            // 有内容源且状态为 Ready/Failed/Cancelled

    // 应用唯一可写字段
    public object? UserData { get; set; }

    // 回填：从持久化或服务端恢复的展示项，没有内容源，不能上传或重试
    public static UploadFile Restore(
        string name,
        Uri? remoteUrl = null,
        long? size = null,
        UploadFileStatus status = UploadFileStatus.Succeeded,
        string? errorMessage = null,
        object? userData = null);
}
```

- 构造函数为 internal；控件为每个通过准入的 `UploadFileInfo` 创建一个 `UploadFile`，内容源直接挂在实例上（internal），不再有按 Guid 查找的旁表。
- `Restore` 只接受 `Succeeded`、`Failed`、`Cancelled` 三种状态；传入其他状态抛 `ArgumentOutOfRangeException`。Gallery 中“上传中”的演示改由 mock transport 真实驱动，不提供能伪造“上传中”的入口（见反目标）。
- `Restore` 的 `IsImage` 用默认扩展名规则判断 `name`（为空时用 `remoteUrl`）；`ImageFilePredicate` 只作用于添加进来的文件。
- 内容源的生命周期由 `UploadFile` 持有，规则见第 8 节。
- 归属：`UploadFile` 有一个 internal 的 `Owner`。控件创建的文件属于该控件；`Restore` 创建的文件在首次进入某个控件时归属该控件。一个文件只能同时属于一个控件。带内容源的文件离开列表后不能再回到任何控件（内容源可能已释放）；`Restore` 创建的无内容源文件离开后 `Owner` 为空，可以再次加入（表单重置会把初始值原样写回，任务 4 审查后修订）。`DefaultFiles` 与表单写入只接受“未归属的 `Restore` 文件”或“当前已在本控件列表中的文件”（后者原样保留，不重启上传），其他情况抛 `ArgumentException`。

### 5.2 状态

```csharp
public enum UploadFileStatus
{
    Ready,      // 已接受，未排队（AutoUpload=false，或尚未上传）
    Queued,     // 已排队，等待并发槽位
    Uploading,
    Succeeded,
    Failed,
    Cancelled,
    Rejected    // 准入拒绝但保留在列表中显示原因；无内容源，不能上传
}
```

```text
           AddFiles（准入通过）
                 │
      AutoUpload=true ─────────────┐
                 │                 ▼
               Ready ──UploadAsync──▶ Queued ──槽位──▶ Uploading ──▶ Succeeded
                 ▲                    │                  │  └────────▶ Failed
                 │                    └──CancelAsync──┐  └─CancelAsync▶ Cancelled
                 │                                    ▼
   Failed / Cancelled ──UploadAsync（重试）──▶ Queued   Cancelled

           AddFiles（准入拒绝且 KeepInList）──▶ Rejected（终态）
```

旧的 `Pending` 拆成 `Ready` 与 `Queued`，两者在界面上文案不同。旧的 `FileUploadStatus` 删除。

## 6. Transport

```csharp
public interface IUploadTransport
{
    Task<UploadResult> UploadAsync(
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken);
}

public sealed class UploadRequest(   // 任务 1 审查后改为按引用比较的 sealed class，构造参数相同

    Guid FileId,
    string Name,
    long? Size,
    string? ContentType,
    object? UserData,
    IUploadFileSource Source);

public readonly record struct UploadProgress(long BytesSent, long? TotalBytes);

public sealed class UploadResult   // 任务 1 审查后改为按引用比较的 sealed class
{
    public bool IsSuccess { get; }
    public Uri? RemoteUrl { get; }
    public object? Payload { get; }
    public UploadErrorKind ErrorKind { get; }
    public string? ErrorMessage { get; }
    public Exception? Exception { get; }

    public static UploadResult Success(Uri? remoteUrl = null, object? payload = null);
    public static UploadResult Failure(UploadErrorKind kind, string? message = null, Exception? exception = null);
}

public enum UploadErrorKind { None, Network, Server, Client, File, Unknown }
```

- `UploadRequest` 是每次开始上传（含重试）时在 UI 线程取的值快照，因此能拿到最新的 `UserData`；transport 在任意线程读取都安全，不接触 `UploadFile`。
- 取消：只有调度器传入的令牌已取消时，transport 抛出的 `OperationCanceledException` 才算取消，状态进入 `Cancelled`；其他 `OperationCanceledException`（如超时）记为失败，内部异常为 `TimeoutException` 时为 `Network`，否则为 `Unknown`（任务 1、2 审查后修订）。
- transport 抛出其他异常：记为 `Failure(Unknown, null, ex)`。界面显示 `ErrorMessage`，为空时显示本地化的通用失败文案。
- 进度以字节上报；`TotalBytes` 为空时 `Progress` 保持不变，界面显示不定进度。
- 旧 `Upload.ExtraContext`（复制到每个条目再作为 context 传给 transport）删除：上下文属于 transport 实例自身的配置，逐文件数据用 `UserData`。

内置 `HttpUploadTransport`（`AtomUI.Controls.Shared`）：

- 构造参数：`HttpClient`、上传地址、表单字段名（默认 `file`）。
- 以 `multipart/form-data` 上传，请求体包装为可报告进度的流。
- 提供 `protected virtual` 钩子：发送前定制 `HttpRequestMessage`（加头、加字段），以及把响应解析为 `UploadResult`。
- 默认解析：2xx 为成功，`RemoteUrl` 取 `Location` 头（只接受 http/https，相对地址按最终请求地址解析），`Payload` 为响应正文字符串；非 2xx 按 4xx→`Client`、5xx→`Server`；`HttpRequestException` 为 `Network`。服务器已存储文件后，读取正文的任何问题都不把成功变成失败（`Payload` 为空），避免重复上传。
- 有界时间（任务 3 审查后补充）：`StallTimeout`（默认 60 秒）在每写出一块数据后重置，并约束等待响应头和读取正文；`MaxResponseBodySize`（默认 1 MiB）限制读取的响应正文。`HttpClient.Timeout` 仍然叠加生效，大文件建议设为无限，依靠 `StallTimeout`。
- 文件名按浏览器方式编码：`filename="<原始 UTF-8>"`，`"`、CR、LF 转义为 `%22`、`%0D`、`%0A`，不发送 `filename*`。
- 同一请求的重发（重定向、认证质询、重试处理器）串行读取源文件，进度不回退。

## 7. `Upload` 控件公共面

### 7.1 属性

| 属性 | 类型 / 默认值 | 说明 |
| --- | --- | --- |
| `Files` | `IReadOnlyList<UploadFile>`，只读 Direct 属性 | 控件拥有的可观察集合，实现 `INotifyCollectionChanged`。外部不能增删。 |
| `DefaultFiles` | `IEnumerable<UploadFile>?` | 赋值时用其内容替换 `Files`（复制，不观察源集合）；被替换掉的文件按移除处理。可接受的文件见 5.1 归属规则。 |
| `UploadTransport` | `IUploadTransport?` | 只影响之后开始的上传；正在进行的上传继续用开始时的 transport。 |
| `AutoUpload` | `bool` / `true` | 为 `false` 时新文件停在 `Ready`。 |
| `MaxConcurrentUploads` | `int` / `3` | 修改立即生效：调大立刻补位，调小不打断正在进行的上传。 |
| `AllowedFileTypes` | 沿用 | |
| `MaxFileSize` | `long?` / `null` | 内置大小规则，超出即拒绝（新增，覆盖最常见的自定义准入）。 |
| `MaxCount`、`CountOverflowBehavior` | 沿用 | |
| `AdmissionPolicy` | `IUploadAdmissionPolicy?` | 唯一自定义准入入口，见 7.4。 |
| `IsMultipleEnabled` | 沿用 | |
| `ListType` | 沿用 | |
| `IsListVisible` | `bool` / `true` | 替代 `IsShowUploadList`；四种列表语义一致：隐藏文件项，不隐藏触发入口。 |
| `ListMaxHeight`、`ListScrollBarVisibility` | 沿用 | |
| `ItemTemplate` | `IDataTemplate?` | 替换列表项内容，数据上下文为 `UploadFile`；为空用主题默认模板。 |
| `ItemActions` | `UploadItemActions` 标志 / `Default` | 控制默认模板显示哪些动作。成员：`None = 0`、`Preview = 1`、`Download = 2`、`Remove = 4`、`Retry = 8`、`Default = Preview \| Remove \| Retry`。 |
| `SuccessAutoRemoveDelay` | 沿用 | |
| `FileValueMode` | 沿用 | |
| `TriggerContent`、`TriggerContentTemplate` | 沿用 | |
| `IsUploading` | `bool`，只读 | 替代 `IsTaskRunning`；任一文件处于 `Queued` 或 `Uploading` 时为 `true`。 |
| `IsMotionEnabled` | 沿用 | |
| `ImageFilePredicate` | `Func<UploadFileInfo, bool>?` | 替代 `IsImageFilePredicate`；默认按 `ContentType` 以 `image/` 开头或扩展名判断。 |

删除：`Files` 的双向可写语义、`ExtraContext`、`PendingText`（及 `UploadFileItem.PendingText`）、`IsShowUploadList`、`IsTaskRunning`、`MaxConcurrentTasks`、`IsImageFilePredicate`。

### 7.2 方法

```csharp
Task SelectFilesAsync(CancellationToken ct = default);
Task SelectDirectoriesAsync(CancellationToken ct = default);
Task AddFilesAsync(IEnumerable<UploadFileInfo> files, CancellationToken ct = default);   // 原 EnqueueFilesAsync

Task UploadAsync(CancellationToken ct = default);                    // 所有 CanUpload 且为 Ready 的文件
Task UploadAsync(UploadFile file, CancellationToken ct = default);   // Ready / Failed / Cancelled；后两者即重试
Task CancelAsync(UploadFile file);
Task RemoveAsync(UploadFile file);
Task ClearAsync();                                                   // 原 ResetAsync
```

- `UploadAsync` 在本次调用排队的文件全部进入终态后完成，便于“先上传再提交表单”。`ct` 取消时，取消本次调用排队的上传。
- 对不属于本控件、或当前状态不允许该操作的文件，方法什么也不做并立即完成，不抛异常。
- 没有 `UploadTransport` 时，文件停在 `Ready`（`AutoUpload=true` 也一样），`UploadAsync` 什么也不做并立即完成。之后设置 transport 或把 `AutoUpload` 由 `false` 改为 `true`，都不会自动排队已有文件；需调用 `UploadAsync()`。
- `RemoveAsync` 与 `ClearAsync` 立即把文件移出 `Files` 并触发 `FileRemoved`，然后取消上传；返回的 Task 在 transport 调用真正退出、内容源释放后完成。不理会取消的 transport 只会推迟内容源释放，不会卡住界面。
- 删除：同步的 `Reset()`、按 Guid 的 `RemoveFileAsync(Guid)`、`EnqueueFilesAsync`、`ResetAsync`。

### 7.3 命令

`UploadCommand`、`RemoveCommand`、`PreviewCommand`、`DownloadCommand`，参数为 `UploadFile`。默认模板的重试按钮绑定 `UploadCommand`。`CanExecute` 跟随文件状态和 transport 是否存在。删除内部 `RetryCommand` 和路由事件 `TaskRemoveRequest`。

### 7.4 准入

```csharp
public interface IUploadAdmissionPolicy
{
    ValueTask<UploadAdmissionDecision> EvaluateAsync(UploadAdmissionContext context, CancellationToken ct);
}

public sealed class UploadAdmissionDecision
{
    public bool IsAccepted { get; }
    public bool IsKeptInList { get; }
    public string? RejectionCode { get; }
    public string? Message { get; }

    public static UploadAdmissionDecision Accept();
    public static UploadAdmissionDecision Reject(string? code = null, string? message = null);
    public static UploadAdmissionDecision RejectInList(string message, string? code = null);
}
```

- 顺序：内置规则（`AllowedFileTypes`、`MaxFileSize`）→ `AdmissionPolicy` → 数量规则。策略在非 UI 线程执行，沿用现有约束。
- `Reject`：不进入列表，在 `BatchCompleted` 的拒绝项中报告。
- `RejectInList`：以 `Rejected` 状态加入列表并显示 `message`，立即释放内容源；可被移除，不能上传。替代旧的 `CancelWithInTaskList`。
- `Rejected` 文件不占 `MaxCount` 名额，也不参与数量规则；`ReplaceExisting` 替换时一并移除已有的 `Rejected` 文件。
- 内置规则的拒绝一律为 `Reject`。`MaxFileSize` 拒绝使用新增的 `UploadRejectionReason.FileTooLarge`。
- 删除 `UploadTaskAboutToScheduling` 事件、`UploadTaskAboutToSchedulingEventArgs`、`UploadPredicateResult`。

### 7.5 事件

| 事件 | 参数 | 时机 |
| --- | --- | --- |
| `BatchCompleted` | `UploadBatchCompletedEventArgs` | 一个输入批次处理完毕。 |
| `FileStatusChanged` | `UploadFileStatusChangedEventArgs`（`File`、`OldStatus`、`NewStatus`） | 任一文件状态变化，UI 线程。 |
| `FileRemoved` | `UploadFileEventArgs`（`File`） | 文件离开列表（移除、清空、`DefaultFiles` 或表单替换、自动移除），UI 线程。 |
| `PreviewRequested` | `UploadFileRequestEventArgs`（`File`、`Handled`） | 预览动作；未处理且为图片时，控件打开内置图片预览。 |
| `DownloadRequested` | `UploadFileRequestEventArgs` | 下载动作；控件无默认行为。 |

`UploadBatchCompletedEventArgs` 由原 `UploadInputBatchCompletedEventArgs` 改来：

- `AcceptedFiles` 改为 `IReadOnlyList<UploadFile>`，应用可直接拿去调用 `UploadAsync(file)`。
- `RejectInList` 的文件同时出现在 `Files` 与 `RejectedItems` 中。
- 相关类型去掉 `Input`：`UploadSource`、`UploadBatchStatus`、`UploadBatchFailureReason`。

进度没有事件，绑定 `UploadFile.Progress`。删除旧的 7 个 `UploadTask*` 事件及其参数类型。

## 8. 调度与生命周期

调度器（`AtomUI.Controls.Shared/Upload/UploadScheduler.cs`，internal）：

- 单线程契约：所有状态读写发生在创建它的同步上下文（控件中即 UI 线程）。不使用锁、`ConcurrentQueue`、维护闸门或回调对象。
- 槽位空出时在 UI 线程把下一个 `Queued` 文件置为 `Uploading`，以 `Task.Run` 调用 transport，`await` 回到 UI 线程写结果。
- 进度：`IProgress` 回调可能来自任意线程，只写入最新字节数并在没有待处理更新时投递一次 UI 更新；文件进入终态后到达的进度丢弃。
- 不依赖 `Dispatcher` 类型本身，以便在 `AtomUI.Controls.Shared.Tests` 中用单线程同步上下文测试。
- 调度器不直接写 `UploadFile`，而是驱动一个 internal 状态接口，由 `UploadFile` 实现；测试用普通对象实现该接口，避开 `AvaloniaObject` 的线程检查。

内容源（lease）规则：

| 文件状态 / 事件 | 内容源 |
| --- | --- |
| `Ready`、`Queued`、`Uploading`、`Failed`、`Cancelled` | 保留（供上传与重试） |
| 进入 `Succeeded` | 立即释放 |
| 进入 `Rejected` | 立即释放 |
| 移除、清空、被 `DefaultFiles` 替换 | 先取消上传并等待 transport 调用真正退出，再释放 |

控件生命周期：

- 硬约束（用户 2026-12-09 追加）：不得有逻辑错误和资源泄露。每一项获取的资源都必须有不依赖应用配合的确定释放点。
- 离开视觉树（用户 2026-12-09 选定方案 B：进行中的完成，其余立即释放）：
  - 已在 `Queued` 或 `Uploading` 的文件继续上传直到终态；`Succeeded` 照常释放内容源。
  - `Ready` 文件立即释放内容源并转为 `Cancelled`，`ErrorMessage` 为本地化文案“需要重新选择文件”（键 `SourceReleased`），避免之后的 `UploadAsync()` 静默跳过它们。
  - `Failed`、`Cancelled` 文件立即释放内容源，保留原状态和原错误信息；`CanUpload` 因此为假，重试按钮不再显示。
  - 离开期间到达终态 `Failed` 或 `Cancelled` 的文件，在到达终态的同时释放内容源。
  - 进行中的输入批次（选择器、拖放、`AddFilesAsync`）被取消，批次持有的内容源由批次释放；离开期间发起的新输入一律以 `Cancelled` 批次结束，不创建文件。
  - 自动移除计时继续运行，到期照常移除（计时有界，不构成泄露）。
  - 重新加入视觉树后不恢复任何已释放的内容源；新添加的文件照常工作。
  - 重新挂接不算离开（Gallery 审查后补充）：离开视觉树时只登记一次检查，在 UI 线程下一次空闲（`DispatcherPriority.Background`）时执行；若此时控件已重新加入视觉树（例如被移入缩放浮层、停靠面板），什么都不做。仍然离开时才执行上面的释放。登记的检查不持有控件以外的资源，控件重新加入或再次离开时以最新状态为准。
  - 已撤销的旧决定：“离开视觉树不释放、由应用调用 `ClearAsync()`”违反上面的硬约束。
- transport 约束：`IUploadTransport.UploadAsync` 必须在有限时间内结束，否则其内容源要等它结束才释放。内置 `HttpUploadTransport` 由 `StallTimeout` 保证（见第 6 节）；文档写明自定义 transport 的这一义务。
- `ClearAsync()` 取消所有输入批次和上传，等待退出，释放内容源，清空列表，并为每个文件触发 `FileRemoved`。

引用与订阅（防止控件被文件反向持有）：

- 移出列表的文件若处于 `Queued` 或 `Uploading`，先取消上传再移出，状态变为 `Cancelled`，持有该文件的应用不会看到停滞的“上传中”（最终审查后补充）。
- 从未加入视觉树的控件同样不得被文件反向持有：控件只在加入视觉树期间对文件持有强 `Owner` 与状态订阅；未加入时以弱归属登记，加入时再订阅（最终审查后补充）。
- `UploadFile` 通过 `Owner` 指向控件，控件对每个文件持有一次状态订阅。文件离开列表的每一条路径（移除、清空、替换、表单写入、自动移除、离开视觉树时的释放）都必须同步解除订阅并把 `Owner` 置空，之后应用继续持有该文件也不会让控件存活。
- 自动移除计时的 `CancellationTokenSource` 在计时结束、取消或文件离开列表时释放，不留在字典中。
- 调度器只在上传进行期间持有条目；条目进入终态或被 Detach 后，调度器内不再有对它的引用。

资源清单与释放点：

| 资源 | 获取 | 释放 |
| --- | --- | --- |
| 内容源 lease | 输入批次创建 | 批次未移交时随批次结束释放；移交后由 `UploadFile.ReleaseSource()` 释放，时机见上表 |
| 上传 `CancellationTokenSource` | 开始上传 | transport 调用退出后立即释放 |
| 自动移除计时 | 进入 `Succeeded` | 到期、离开 `Succeeded`、文件离开列表 |
| 文件状态订阅、`Owner` | 文件进入列表 | 文件离开列表 |
| 拖动会话状态 | DragEnter | Leave、Drop、禁用、离开视觉树 |
| 列表项容器对文件的订阅 | 容器准备 | 容器回收 |

验证：每条释放路径都有用计数替身断言“恰好释放一次”的测试；另有一条测试在控件丢弃后通过 `WeakReference` 确认控件可被回收，且应用仍持有的 `UploadFile` 不会让控件存活。

## 9. 视图与主题

列表：

- 保留 internal 的 `UploadList`，四种列表类型共用；`UploadPictureShapeList` 删除，它承担的文件项可见性和尾随入口职责并入 `UploadList`。
- 只有一种容器 `UploadListItem : ContentControl`（`item` Semantic Part 的契约类型是 `TemplatedControl`），携带 `semantic-item`，`DataContext` 为 `UploadFile`。
- 容器订阅一次 `UploadFile.Status`，设置伪类 `:ready :queued :uploading :succeeded :failed :cancelled :rejected`，另有 `:image`；容器回收时解除订阅。
- 内容由 `ItemTemplate` 提供，为空时用主题中按 `ListType` 选择的默认模板；模板内用编译绑定直接读 `UploadFile`，动作按钮绑定 `$parent[atom:Upload]` 上的命令。
- 删除：`AbstractUploadListItem`、`AbstractUploadPictureContent` 及其主题类、`UploadTextListItem`、`UploadTextListItemHeader`、`UploadPictureListItem`、`UploadPictureShapeListItem` 以及 8 个 `*Pending/Uploading/Preview/DefaultContent` 控件和对应 axaml、`UploadImagePreviewer`、`UploadListActions`、`PrepareContainerForItemOverride` 中的逐属性中继。
- 缩略图由一个 internal 控件 `UploadThumbnail` 负责：图片且有 `PreviewUri` 时显示图片，否则显示文件图标。
- 内置图片预览：`Upload` 模板中放一个隐藏的 `ImagePreviewer` 作为唯一的对话框宿主；`PreviewRequested` 未处理时设置其图片源并调用 `OpenDialog()`。现有缩略图本身是 `ImagePreviewer` 实例，换成 `UploadThumbnail` 后需对照截图确认视觉一致。

图片墙触发入口：

- 要求：`PictureCard` / `PictureCircle` 的触发入口与图片项处于同一换行流，不进入 `Files`，不获得 `semantic-item`，同步逻辑不在 `Upload` 内。
- 首选：自定义换行面板，触发入口作为面板的尾随元素参与排列。若锁定版本的 Avalonia 不允许在 items host 面板上放置非条目子元素，则退到次选：由 `UploadList` 内部构造“`Files` + 尾随项”的只读组合视图，转发 `Files` 的集合变化。两种方式都删除 `Upload` 中的 `EffectivePictureItems`、`_effectivePictureItems` 及其同步代码。

其他：

- 圆形圆角逻辑只保留一处：把 `UploadThumbnailCornerRadiusConverter` 移出 `PictureShapeList/` 后复用，删除 `UploadTrigger` 与内容控件里的两份 `ConfigureEffectiveCornerRadius`。`UploadTrigger` 对 `ListType` 的中继保留，因为 `UploadTriggerTheme.axaml` 的选择器依赖它。
- Token：现有 13 个 Token 在主题中均有使用，保留；重做后任何不再被引用的 Token 从 `UploadToken` 和三套设计语言的 `UploadTokenRule` 中一并删除。
- 默认四种列表在 Light/Dark 下的视觉与现状一致（反目标）。
- Semantic Part 仍为 `root`、`list`、`item`，路由不变。

## 10. 表单

- `GetFormValue` 按 `FileValueMode` 投影，语义不变。
- 列表变化、以及任一文件进入或离开 `Succeeded` 时触发 `ValueChanged`（修复缺陷）。
- 表单写入是同步的：`AbstractFormItem` 在 Background 优先级解除写入保护，所以列表必须在调用内同步改变并立即触发 `ValueChanged`；取消上传和释放内容源在之后完成。
- `SetFormValue(IEnumerable<UploadFile>)` 调用与 `DefaultFiles` 相同的 internal 替换方法，而不是给属性赋值（同一个数组重复传入时属性不会变化）；其他值清空列表。
- `ClearFormValue` 同步清空列表，再在后台完成 `ClearAsync()` 的取消与释放。
- 错误状态仍以 `DataValidationErrors` 为准。

## 11. 删除清单

| 位置 | 删除 |
| --- | --- |
| `AtomUI.Controls/Upload/` | `UploadFileItem.cs` |
| `AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewTypeForwards.cs` | `UploadFileItem` 的转发行 |
| `AtomUI.Controls.Shared/Net/` | `FileUploadScheduler.cs`、`FileUploadTask.cs`、`IFileUploadScheduler.cs`、`IFileUploadTransport.cs`（含 `FileUploadProgress`）、`FileUploadResult.cs`（含 `FileUploadStatus`、`FileUploadErrorCode`）。`UploadFileInfo`、`IUploadFileSource`、`IUploadFileSourceLease` 移入 `Upload/`。`RpcStatusCode` 有其他使用方，保留原位。 |
| `AtomUI.Desktop.Controls/Upload/` | `UploadQueue.cs`、`UploadEventArgs.cs` 中的旧参数类型（文件保留，改放新事件参数）、`UploadPredicateResult.cs`、`UploadAppendContentItem.cs`（若采用面板方案）、`UploadImagePreviewer.cs`、`AbstractUploadListItem.cs`、`AbstractUploadPictureContent.cs`、`PictureShapeList/UploadPictureShapeList.cs` 及 `UploadPictureShapeListTheme.axaml`、`DefaultList/`、`PictureList/`、`PictureShapeList/` 下的条目与内容控件、对应 `Themes/` 下的 axaml 与 `AbstractUploadPictureContentTheme.*`。`UploadThumbnailCornerRadiusConverter.cs` 移出后保留。 |
| Gallery | `FormShowCase.axaml` 中对 `IsTaskRunning` 的绑定改为 `IsUploading` |
| `Upload.cs` | `_acceptedFileInfos`、`_observedFileItems`、`_effectivePictureItems`、`_attachedFileCollection`、`HandleFilesCollectionChanged` 及全部外部集合同步、所有权校验和 `DisplayOnlyUploadFileSource`、`RunOnUiThread` |
| 输入管线 | 为外部集合与 `ReplaceExisting` 移交而存在的所有权转移校验，简化为“批次持有到创建 `UploadFile` 为止，之后由 `UploadFile` 持有” |
| 本地化 | `Pending` 键改为 `Ready`、`Queued`；新增 `Rejected`、通用失败文案、预览/下载/移除动作名；`Upload/Localization/` 下 en-US、zh-CN、zh-TW 与 `src/LanguagePacks/pt-BR/.../Localization/Upload/pt-BR.xlf` 同步 |
| 测试 | `UploadSchedulerTests` 按新调度器重写 |

完成标准：在 `src`、`controlgallery`、`tests`、`docs` 中检索以下旧名称无结果。排除 `docs/releases/`、`docs/developments/`（历史记录与本文）、`upload/changelog.md` 和不入库的 `GeneratedFiles/`（重新构建后应同样无结果）；`UploadFileInfo.cs` 注释中的旧名称要改掉，不在排除之列。检索 `UploadFileItem`、`FileUploadTask`、`FileUploadScheduler`、`IFileUploadTransport`、`FileUploadResult`、`FileUploadStatus`、`UploadTask`、`UploadPredicateResult`、`ExtraContext`、`IsShowUploadList`、`IsTaskRunning`、`EffectivePictureItems`、`EnqueueFilesAsync`、`ResetAsync`、`InputBatchCompleted`、`UploadInputSource`、`UploadInputBatch`、`UploadInputFailureReason`、`MaxConcurrentTasks`、`UploadPictureShapeList`、`UploadImagePreviewer` 无结果。

## 12. 文档、Gallery、测试

文档：重写 `docs/controls/desktop/data-entry/upload/` 下的 `overview.md`、`implementation.md`、`semantic-part.md`、`token.md`，`drag-drop-design.md` 只更新名称和接口；`changelog.md` 记录破坏性变更。

Gallery：

- 全部示例改用新 API，包括 Form 展示页中的上传示例；“头像”示例的格式与大小检查改为 `AllowedFileTypes` + `MaxFileSize`，或实现 `IUploadAdmissionPolicy` 返回 `RejectInList`。
- 新增“手动上传”示例（`AutoUpload=false` + 按钮调用 `UploadAsync()`）和“自定义条目模板”示例。
- 回填示例用 `UploadFile.Restore`；“上传中”状态由 mock transport 驱动。

测试（遵循 `docs/engineering/development/test-value-and-lifecycle.md`：具体控件行为只做临时验收，不新增常驻测试项目）：

- 常驻内核测试：调度器是共享机制，用新的 `tests/AtomUI.Controls.Shared.Tests/Upload/UploadSchedulerTests.cs` 替换现有 `Net/UploadSchedulerTests.cs`，覆盖并发上限、排队顺序、取消排队与进行中、修改并发数、更换 transport 只影响新上传、进度合并与终态后丢弃。净新增为零或为负，交付时按该规范第 2 节写保留理由。
- 临时验收（验收后删除，不提交）：`UploadResult` 工厂、`UploadFile.Restore` 约束、`HttpUploadTransport` 放 `tests/AtomUI.Controls.Shared.Tests/Temporary/upload-redesign/`；控件行为放 `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/`（唯一已加载桌面控件主题的 Headless 宿主，只用公开 API）。控件行为覆盖：添加→自动上传→成功；`AutoUpload=false` + `UploadAsync`；重试；上传中移除；`ClearAsync`；`DefaultFiles` 替换；成功时表单 `ValueChanged`；离开再加入视觉树后上传继续；`RejectInList`；图片墙触发入口位置及 `semantic-item` 数量不含触发入口。
- 第 11 节的旧名称检索作为一项验证步骤。

## 13. 建议实施顺序

1. 共享层：模型、transport、HTTP transport、调度器及其测试。
2. 控件核心：状态、方法、事件、准入、表单，适配输入管线。
3. 视图与主题：列表容器、默认模板、缩略图、图片墙尾随入口、Token 清理。
4. Gallery 与本地化（含 pt-BR）。
5. 文档与旧名称检索。

## 14. 我做的决定（待用户核对）

- （已撤销）离开视觉树不再取消上传、由应用调用 `ClearAsync()` 释放：违反“不得有资源泄露”的硬约束。用户选定方案 B，见第 8 节。
- 删除 `ExtraContext` 与 `PendingText`，前者由 transport 自身配置和 `UserData` 替代，后者由本地化文案和 `ItemTemplate` 替代。
- 新增 `MaxFileSize` 和内置 `HttpUploadTransport`。
- 准入拒绝分为 `Reject`（不入列表）与 `RejectInList`（以 `Rejected` 状态留在列表）。
- `UploadFile.Restore` 不允许“上传中”等非终态，Gallery 用 mock transport 驱动该状态。
- 成功后立即释放内容源，成功文件不能再次上传。
- 规格放在 `docs/developments/specs/`，沿用本仓库已有约定。

以下由实施前审阅提出，我按建议定下：

- 移除与清空立即生效于列表，只把内容源释放推迟到 transport 退出之后（7.2）。
- 表单写入同步改列表，并绕开 `DefaultFiles` 属性（第 10 节）。
- `UploadFile` 归属规则，防止一个文件进入两个控件，或带着已释放的内容源回到列表（5.1）。
- 没有 transport 时文件停在 `Ready`；之后设置 transport 或打开 `AutoUpload` 都不自动排队（7.2）。
- `IsUploading` 覆盖 `Queued` 与 `Uploading`（7.1）。
- 批次事件的 `AcceptedFiles` 改为 `UploadFile`，相关类型去掉 `Input`（7.5）。
- `Rejected` 文件不占数量名额（7.4）。
- 新增 `IsProgressIndeterminate` 与 `UploadRejectionReason.FileTooLarge`。
- 内置预览改用模板中一个隐藏的 `ImagePreviewer`（第 9 节）。
- 控件行为测试按仓库测试规范做临时验收，放在现有 Headless 宿主中；只有调度器测试作为常驻内核测试替换旧文件（第 12 节）。审阅建议的新测试项目违反该规范，未采纳。

## 15. 留给实施者

- 图片墙尾随入口在两种方式间的最终选择（按锁定版本 Avalonia 源码验证）。
- `ItemActions` 在默认模板中的可见性绑定方式。
- 输入管线内部简化的具体形态，以第 8 节的内容源规则和现有拖动设计为约束。
- changelog 的版本号，按发布流程确定。
