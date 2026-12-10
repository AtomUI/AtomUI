# Upload 重做实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 按设计方案重做 `Upload`：文件状态归控件所有、外部只读，补齐手动上传和按文件操作，调度单线程化，列表项可定制，修复两处缺陷，并删除全部冗余代码。

**Architecture:** 非视觉部分（`UploadFile`、transport 契约、`HttpUploadTransport`、`UploadScheduler`、内容源）放在 `AtomUI.Controls.Shared/Upload/`。调度器只在创建它的同步上下文上读写状态，通过 internal 接口 `IUploadWorkItem` 驱动文件状态，不碰 `AvaloniaObject`。控件 `Upload` 拥有一个 `AvaloniaList<UploadFile>`，所有改动都经它自己的方法；输入管线保持现有拖动与目录遍历行为，只在提交处改为创建 `UploadFile`。视图层只有一种容器 `UploadListItem`，内容来自 `ItemTemplate` 或按 `ListType` 选择的主题默认模板。

**Tech Stack:** .NET 10、Avalonia 12.2.1、AtomUI 设计令牌与主题生成器、xunit.v3、Avalonia.Headless.XUnit、Shouldly。

**Spec:** [Upload 控件重做设计](../specs/2026-12-09-upload-redesign-design.md)。执行者需要同时阅读本计划和该方案；两者冲突时以方案为准，并停下报告。

## Global Constraints

- 在 worktree `.claude/worktrees/feature-upload-redesign` 的分支 `feature/upload-redesign` 上开发，基于 `release/6.0` 的 `6f0aa1dc9`。用户于 2026 年 12 月 9 日在对话中许可创建这一个分支和 worktree。不创建其他分支或 worktree，不切换分支，不在主工作区改动任何文件。
- 每个任务完成后停在“待审查”，用户审查通过并明确同意后本地提交一次，只暂存该任务的源码与文档；提交前核对暂存内容的注释（`docs/engineering/development/code-comment-guidelines.md` 第 8 节），并通过 `python3 scripts/verification/test.py audit --staged`。不跳过 hook，不推送，不 amend，不 rebase。
- 提交信息沿用仓库现有风格（`<类型>(<范围>): <英文祈使句>`），只有主题和可选正文，不带任何署名、归属或工具尾注。
- 方案与本计划随任务 1 的提交一起入库。
- 全部任务完成后停在“待审查”。合并回 `release/6.0`、主线验证和清理 worktree 按 `docs/engineering/contributing/branch-and-worktree-guidelines.md` 执行，需要用户另行明确指示。
- 不保留旧 API 的任何转发、别名或 `[Obsolete]`。冗余代码在其所属任务中删除，不推迟到收尾。
- 测试遵循 `docs/engineering/development/test-value-and-lifecycle.md`：
  - 常驻内核测试只有一份：`tests/AtomUI.Controls.Shared.Tests/Upload/UploadSchedulerTests.cs`，替换旧的 `Net/UploadSchedulerTests.cs`。
  - 其他测试都是临时验收测试，文件头注明“临时验证，功能完成后删除”，不暂存、不提交，在任务 11 删除。共享层的放 `tests/AtomUI.Controls.Shared.Tests/Temporary/upload-redesign/`，控件的放 `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/`（唯一已加载桌面控件主题的 Headless 宿主；只用公开 API）。
  - 测试宿主窗口必须是 `AtomUI.Desktop.Controls.Window`。
- 红绿迭代：
  - 共享层：`dotnet test tests/AtomUI.Controls.Shared.Tests/AtomUI.Controls.Shared.Tests.csproj --filter "FullyQualifiedName~Upload"`
  - 控件：`dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~UploadRedesign"`
- 每个任务收尾：`python3 scripts/verification/test.py run --scope iterate --path <本任务修改的模块路径>` 和 `git diff --check`。不运行全量回归。
- 控件 C#、AXAML、令牌、语义部件遵循 `docs/engineering/development/control-development-guidelines.md` 与 `control-token-guidelines.md`。对外可见声明写英文 XML 注释，注释中不出现中文。
- `GeneratedFiles/` 下的文件由生成器产出，不手改。
- 需要查 Avalonia 源码时，读项目锁定版本（`Directory.Packages.props` 中 `$(AvaloniaVersion)` 的实际值）对应的 tag，不读本地过期副本。
- 拖动协商、目录遍历、平台矩阵的行为不改（`docs/controls/desktop/data-entry/upload/drag-drop-design.md`）。
- 硬约束：不得有逻辑错误和资源泄露（用户 2026-12-09 追加）。每个任务完成后、交用户审查前，派一个不带本任务结论的独立审查代理，只给它方案、本任务改动和“逻辑错误、竞态、资源与引用泄露”这一审查范围；审查发现的问题修完再交审。方案第 8 节“资源清单与释放点”中的每一行，在其所属任务里都要有计数替身断言“恰好释放一次”的测试。

## Review Focus

以下六种情况方案没有逐条写明，但使用者很可能遇到。每条都在所属任务中有对应测试。

1. **transport 不理会取消。** 移除正在上传的文件，文件立即离开 `Files`、立即触发 `FileRemoved`；`RemoveAsync` 返回的 Task 直到 transport 调用退出才完成，内容源在那之后才释放。（任务 2、4）
2. **表单两次重置传入同一个数组。** 第二次仍然替换列表并触发 `ValueChanged`。（任务 4）
3. **放在 `TabControl` 里切走再切回（方案 B）。** 切走期间进行中的上传继续并成功；待上传文件转为 `Cancelled` 并提示重新选择；失败文件失去重试；所有非成功文件的内容源在切走时（或在其到达终态时）恰好释放一次；切走期间发起的输入以取消批次结束。（任务 4）
4. **同一个 `Restore` 文件给两个控件。** 第二个控件抛 `ArgumentException`，第一个控件不受影响。（任务 4）
5. **`await UploadAsync()` 期间用户移除了其中一个文件。** 返回的 Task 仍会完成，不会挂起。（任务 2、4）
6. **transport 每秒上报上万次进度。** 同一时刻最多只有一个待处理的 UI 更新；文件进入终态后到达的进度被丢弃。（任务 2）

---

## 文件结构

新增与保留的源文件：

| 目录 | 文件 | 职责 |
| --- | --- | --- |
| `src/AtomUI.Controls.Shared/Upload/` | `UploadFileInfo.cs`、`IUploadFileSource.cs`、`IUploadFileSourceLease.cs` | 由 `Net/` 迁入，命名空间不变（`AtomUI.Controls`） |
| 同上 | `UploadFileStatus.cs`、`UploadErrorKind.cs`、`UploadResult.cs`、`UploadProgress.cs`、`UploadRequest.cs`、`IUploadTransport.cs` | transport 契约 |
| 同上 | `UploadFile.cs` | 公共文件模型，实现 internal 的 `IUploadWorkItem` |
| 同上 | `IUploadWorkItem.cs`、`UploadScheduler.cs` | 单线程调度器 |
| 同上 | `HttpUploadTransport.cs`、`ProgressStreamContent.cs` | 内置 HTTP multipart transport |
| `src/AtomUI.Desktop.Controls/Upload/` | `Upload.cs` | 属性、方法、事件、命令、表单、生命周期（重写） |
| 同上 | `Upload.FileSelection.cs`、`Upload.InputPipeline.cs`、`Upload.AutoRemove.cs`、`Upload.SemanticParts.cs` | 保留并改写 |
| 同上 | `UploadEventArgs.cs` | 新事件参数（重写） |
| 同上 | `UploadItemActions.cs`、`UploadCommands.cs` | 动作标志与四个命令 |
| 同上 | `UploadInputPipeline.cs`、`UploadInputBatchOperation.cs`、`UploadFileAdmissionService.cs`、`UploadStorageItemEnumerator.cs`、`UploadInputCandidate.cs`、`UploadStorageFileSource.cs`、`IUploadStorageProviderAdapter.cs` | 输入管线，保留并改写 |
| 同上 | `UploadInputContracts.cs` | 去掉 `Input` 的批次类型、准入契约 |
| 同上 | `UploadList.cs`、`UploadListItem.cs`、`UploadListItemPseudoClass.cs`、`UploadThumbnail.cs`、`UploadPictureWrapPanel.cs`（或备选方案的 `UploadListItemsView.cs`） | 视图 |
| 同上 | `UploadThumbnailCornerRadiusConverter.cs` | 由 `PictureShapeList/` 移出 |
| 同上 | `UploadTrigger.cs`、`UploadDropZone.cs`、`UploadDefaultDropArea.cs`、`UploadToken.cs`、`UploadListType.cs`、`UploadSourceKind.cs`、`UploadFileValueMode.cs`、`UploadDropZonePseudoClass.cs` | 保留 |
| 同上 `Themes/` | `UploadTheme.axaml`、`UploadListTheme.axaml`、`UploadListItemTheme.axaml`、`UploadThumbnailTheme.axaml`、`UploadTriggerTheme.axaml`、`UploadDropZoneTheme.axaml`、`UploadDefaultDropAreaTheme.axaml` | 主题 |

删除的文件在所属任务中逐一列出。

## 任务依赖

```text
1 共享模型 ──▶ 2 调度器 ──▶ 4 控件核心 ──▶ 5 准入 ──▶ 6 Text/Picture 视图 ──▶ 7 图片墙
3 HTTP transport（依赖 1，可与 2 并行）                                         │
                                                         8 Token ◀──────────────┘
                                                         9 Gallery（依赖 5、7）
                                                         10 文档（依赖 9）
                                                         11 清理与最终验证
```

任务 4 结束后整个解决方案必须能编译；任务 4 到 7 之间，图片类列表暂时用 Text 默认模板呈现，属预期中间状态。

---

### Task 1: 共享模型与 transport 契约

**Files:**
- Move: `src/AtomUI.Controls.Shared/Net/UploadFileInfo.cs`、`IUploadFileSource.cs`、`IUploadFileSourceLease.cs` → `src/AtomUI.Controls.Shared/Upload/`（`git mv`，命名空间不变）
- Create: `src/AtomUI.Controls.Shared/Upload/UploadFileStatus.cs`、`UploadErrorKind.cs`、`UploadResult.cs`、`UploadProgress.cs`、`UploadRequest.cs`、`IUploadTransport.cs`、`IUploadWorkItem.cs`、`UploadFile.cs`
- Modify: `UploadFileInfo.cs` 的 XML 注释，去掉旧名称（spec 第 11 节）
- Test: `tests/AtomUI.Controls.Shared.Tests/Temporary/upload-redesign/UploadFileTests.cs`

旧的 `FileUploadStatus`、`FileUploadResult`、`IFileUploadTransport` 等本任务不动，任务 4 删除。新类型名称与旧的不冲突。

**Interfaces:**
- Produces（public）：spec 5.1、5.2、第 6 节列出的 `UploadFile`、`UploadFileStatus`、`IUploadTransport`、`UploadRequest`、`UploadProgress`、`UploadResult`、`UploadErrorKind`，成员与方案一致。
- Produces（internal）：

```csharp
internal interface IUploadWorkItem
{
    UploadFileStatus Status { get; }
    IUploadFileSource? Source { get; }
    UploadRequest CreateRequest();                          // 只在调度器上下文调用
    void ApplyStatus(UploadFileStatus status);              // Queued / Uploading / Cancelled / Ready
    void ApplyProgress(long bytesSent, long? totalBytes);   // 设置 Progress 与 IsProgressIndeterminate
    void ApplyResult(UploadResult result);                  // Succeeded 或 Failed，并写 Result、ErrorMessage、RemoteUrl
}

public sealed partial class UploadFile : AvaloniaObject, IUploadWorkItem
{
    internal UploadFile(UploadFileInfo info, bool isImage);  // 控件创建
    internal object? Owner { get; set; }
    internal IUploadFileSource? Source { get; }
    internal void MarkRejected(string message);              // 置为 Rejected 并释放内容源
    internal void ReleaseSource();                           // 幂等：source 为 IUploadFileSourceLease 时 Dispose，然后置空
    internal static bool IsImageByName(string? nameOrPath);  // 默认扩展名规则，从 Upload.cs 的正则迁来
}
```

- `ApplyResult` 成功时调用 `ReleaseSource()`（spec 第 8 节）。`CanUpload` 在 `Status` 或 `Source` 变化时重算。
- `PreviewUri` 为 `RemoteUrl ?? LocalPath`，在两者变化时重算。
- 全部状态属性注册为只读 `DirectProperty`，setter 为 private，经 `Apply*` 写入。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
public class UploadFileTests
{
    [Fact]
    public void RestoreRejectsNonTerminalStatus()
    {
        Should.Throw<ArgumentOutOfRangeException>(
            () => UploadFile.Restore("a.png", status: UploadFileStatus.Uploading));
        Should.Throw<ArgumentOutOfRangeException>(
            () => UploadFile.Restore("a.png", status: UploadFileStatus.Ready));
    }

    [Fact]
    public void RestoredFileHasNoSourceAndCannotUpload()
    {
        var file = UploadFile.Restore("a.png", new Uri("https://x/a.png"));
        file.Status.ShouldBe(UploadFileStatus.Succeeded);
        file.CanUpload.ShouldBeFalse();
        file.IsImage.ShouldBeTrue();
        file.PreviewUri.ShouldBe(new Uri("https://x/a.png"));
    }

    [Fact]
    public void SuccessReleasesLeaseAndFailureKeepsIt()
    {
        var ok = new CountingLeaseSource();
        var okFile = new UploadFile(new UploadFileInfo("a.txt", ok), isImage: false);
        ((IUploadWorkItem)okFile).ApplyResult(UploadResult.Success(new Uri("https://x/a")));
        ok.DisposeCount.ShouldBe(1);
        okFile.CanUpload.ShouldBeFalse();
        okFile.RemoteUrl.ShouldBe(new Uri("https://x/a"));

        var bad = new CountingLeaseSource();
        var badFile = new UploadFile(new UploadFileInfo("b.txt", bad), isImage: false);
        ((IUploadWorkItem)badFile).ApplyResult(UploadResult.Failure(UploadErrorKind.Server, "500"));
        bad.DisposeCount.ShouldBe(0);
        badFile.Status.ShouldBe(UploadFileStatus.Failed);
        badFile.ErrorMessage.ShouldBe("500");
        badFile.CanUpload.ShouldBeTrue();
    }

    [Fact]
    public void ProgressWithoutTotalIsIndeterminate()
    {
        var file = new UploadFile(new UploadFileInfo("a.txt", new CountingLeaseSource()), false);
        var item = (IUploadWorkItem)file;
        item.ApplyStatus(UploadFileStatus.Uploading);
        item.ApplyProgress(10, null);
        file.IsProgressIndeterminate.ShouldBeTrue();
        item.ApplyProgress(50, 100);
        file.IsProgressIndeterminate.ShouldBeFalse();
        file.Progress.ShouldBe(50);
    }

    [Fact]
    public void ResultFactoriesAreConsistent()
    {
        UploadResult.Success().IsSuccess.ShouldBeTrue();
        UploadResult.Success().ErrorKind.ShouldBe(UploadErrorKind.None);
        var f = UploadResult.Failure(UploadErrorKind.Network);
        f.IsSuccess.ShouldBeFalse();
        Should.Throw<ArgumentOutOfRangeException>(() => UploadResult.Failure(UploadErrorKind.None));
    }

    private sealed class CountingLeaseSource : IUploadFileSource, IUploadFileSourceLease
    {
        public int DisposeCount { get; private set; }
        public ValueTask<Stream> OpenReadAsync(CancellationToken ct = default) => new(new MemoryStream([1, 2, 3]));
        public void Dispose() => DisposeCount++;
    }
}
```

`IUploadFileSourceLease` 现为 internal 且继承 `IDisposable`；若其形态与上面不符，按实际接口调整测试替身，不改接口。

- [ ] **Step 2: 运行，确认因类型不存在而编译失败**

Run: 共享层红绿命令。Expected: 编译错误，指向 `UploadFile`、`UploadResult` 等。

- [ ] **Step 3: 实现**

按 Interfaces 实现。`IsImageByName` 用从 `Upload.cs` 迁来的扩展名正则（`webp|svg|png|gif|jpg|jpeg|jfif|bmp|dpg|ico|heic|heif`）；`Restore` 用它判断 `name`，`name` 无扩展名时判断 `remoteUrl.AbsolutePath`。`UploadResult.Failure` 拒绝 `UploadErrorKind.None`。

- [ ] **Step 4: 运行，确认通过**

- [ ] **Step 5: 收尾验证**

`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls.Shared` 与 `git diff --check`。

---

### Task 2: 单线程调度器

**Files:**
- Create: `src/AtomUI.Controls.Shared/Upload/UploadScheduler.cs`
- Test: `tests/AtomUI.Controls.Shared.Tests/Upload/UploadSchedulerTests.cs`（常驻内核测试，命名空间 `AtomUI.Controls.Shared.Tests.Upload`，与旧文件不冲突；旧文件在任务 4 删除）

**Interfaces:**
- Consumes: 任务 1 的 `IUploadWorkItem`、`IUploadTransport`、`UploadResult`。
- Produces:

```csharp
internal sealed class UploadScheduler
{
    // context 用于把进度和结果投递回调度线程；checkAccess 判断当前是否在该线程（控件传 Dispatcher.UIThread.CheckAccess）
    internal UploadScheduler(SynchronizationContext context, Func<bool> checkAccess, int maxConcurrency = 3);
    internal IUploadTransport? Transport { get; set; }          // 只影响之后开始的上传
    internal int MaxConcurrency { get; set; }                   // >= 1；调大立即补位，调小不打断
    internal bool HasWork { get; }                              // 有 Queued 或 Uploading
    internal event Action? HasWorkChanged;

    // 把条目置为 Queued 并排队；返回的 Task 在条目进入终态（Succeeded/Failed/Cancelled）
    // 或被 Detach 时完成。Transport 为 null 或条目不可上传时返回已完成的 Task 且不改状态。
    internal Task EnqueueAsync(IUploadWorkItem item);

    // Queued：立即置为 Cancelled 并完成。Uploading：发出取消，置为 Cancelled，
    // 返回的 Task 在 transport 调用真正退出后完成。其他状态：立即完成。
    internal Task CancelAsync(IUploadWorkItem item);

    // 同 CancelAsync，但不改条目状态（条目已离开列表），之后到达的结果和进度一律丢弃。
    internal Task DetachAsync(IUploadWorkItem item);

    internal Task DetachAllAsync();
}
```

**实现要点：**
- 所有 `internal` 方法开头 `Debug.Assert(_checkAccess())`。不比较 `SynchronizationContext.Current` 实例，Avalonia 的同步上下文实例不保证唯一。
- 运行一个条目：在上下文中取 `CreateRequest()` 并 `ApplyStatus(Uploading)`，`Task.Run(() => transport.UploadAsync(request, progress, cts.Token))`，`await` 回到上下文（不用 `ConfigureAwait(false)`）。
- 每次尝试：排队时 `ApplyStatus(Queued)`；开始时 `ApplyStatus(Uploading)` 再 `CreateRequest()`；transport 调用退出后先 `EndAttempt()`（恰好一次），再处理结果。
- 结果分支（任务 1 审查后修订）：只有本调度器传入的令牌已取消时，`OperationCanceledException` 才算取消 → `ApplyStatus(Cancelled)`；其他 `OperationCanceledException`（如 `HttpClient` 超时）→ `ApplyResult(Failure(...))`；其他异常 → `ApplyResult(Failure(Unknown, null, ex))`；正常 → `ApplyResult(result)`。条目已被 Detach 或已由 `CancelAsync` 置为 `Cancelled` 时只调用 `EndAttempt()`，丢弃结果。
- 进度：`IProgress<UploadProgress>` 的实现把最新值写入每个运行条目的字段（`Interlocked`），在 `_pending` 由 0 变 1 时 `_context.Post` 一次；回调里清 `_pending`，若条目仍为 `Uploading` 才 `ApplyProgress`。
- 不使用 `lock`、`ConcurrentQueue`、`SemaphoreSlim`。

- [ ] **Step 1: 写失败的测试**

测试在单线程上下文中运行。先在测试文件内写一个最小的 `SingleThreadContext`（专用线程 + `BlockingCollection` 消息泵，`Run(Func<Task>)` 驱动到完成），以及替身：

```csharp
sealed class FakeItem : IUploadWorkItem
{
    public UploadFileStatus Status { get; private set; } = UploadFileStatus.Ready;
    public IUploadFileSource? Source { get; set; } = new MemorySource();
    public List<UploadFileStatus> History { get; } = new();
    public int ProgressApplied { get; private set; }
    public UploadResult? Result { get; private set; }
    public UploadRequest CreateRequest() => new(Guid.NewGuid(), "f", 3, null, null, Source!);
    public void ApplyStatus(UploadFileStatus s) { Status = s; History.Add(s); }
    public void ApplyProgress(long sent, long? total) => ProgressApplied++;
    public void ApplyResult(UploadResult r) { Result = r; ApplyStatus(r.IsSuccess ? UploadFileStatus.Succeeded : UploadFileStatus.Failed); }
}

// 每次调用产生一个可由测试控制的闸门；ignoreCancellation 为真时不理会取消
sealed class GatedTransport(bool ignoreCancellation = false) : IUploadTransport
{
    public ConcurrentQueue<Gate> Gates { get; } = new();
    public async Task<UploadResult> UploadAsync(UploadRequest r, IProgress<UploadProgress> p, CancellationToken ct)
    {
        var gate = new Gate(p);
        Gates.Enqueue(gate);
        gate.Started.TrySetResult();
        return ignoreCancellation ? await gate.Result.Task : await gate.Result.Task.WaitAsync(ct);
    }
}
```

用例（每条一个 `[Fact]`）：

| 用例 | 断言 |
| --- | --- |
| `RespectsMaxConcurrency` | 并发 2、排 3 个：2 个 `Uploading`、1 个 `Queued`；完成一个后第 3 个变 `Uploading`。 |
| `StartsInQueueOrder` | 并发 1，A、B、C 依次开始。 |
| `RaisingConcurrencyStartsWaitingItems` | 并发 1 排 3 个，改成 3，三个都 `Uploading`。 |
| `LoweringConcurrencyDoesNotInterrupt` | 并发 3 有 3 个在传，改成 1：三个都不被取消；全部完成前不再开始新的。 |
| `CancelQueuedCompletesImmediately` | 状态 `Cancelled`，transport 从未被调用。 |
| `CancelRunningWaitsForTransportExit`（Review Focus 1） | `ignoreCancellation: true`：`CancelAsync` 返回的 Task 在放行闸门前未完成，放行后完成；状态为 `Cancelled`，结果被丢弃。 |
| `DetachedItemIgnoresLateResult` | Detach 后放行成功结果：`Result` 仍为 null，`History` 不含 `Succeeded`。 |
| `EnqueueTaskCompletesWhenDetached`（Review Focus 5） | `EnqueueAsync` 的 Task 在 Detach 后完成。 |
| `TransportChangeAffectsOnlyNewUploads` | A 用 T1 在传时换成 T2，A 的结果仍来自 T1，之后的 B 用 T2。 |
| `NoTransportLeavesItemReady` | `Transport = null` 时 `EnqueueAsync` 立即完成，状态保持 `Ready`。 |
| `TransportExceptionBecomesFailure` | transport 抛 `InvalidOperationException`：状态 `Failed`，`Result.ErrorKind == Unknown`，`Result.Exception` 为该异常。 |
| `ProgressIsCoalesced`（Review Focus 6） | 在 transport 线程上连续 `Report` 10000 次，再放行：`ProgressApplied` 远小于 10000（断言 `< 100`），且最后一次应用的是最终值。 |
| `ProgressAfterTerminalIsDropped` | 完成后再从 transport 线程 `Report`：`ProgressApplied` 不再增加。 |
| `HasWorkTracksQueuedAndUploading` | 排队后为真，全部进入终态后为假，`HasWorkChanged` 各触发一次。 |

- [ ] **Step 2: 运行，确认失败**（`UploadScheduler` 不存在）

- [ ] **Step 3: 实现** 按 Interfaces 与实现要点。

- [ ] **Step 4: 运行，确认通过；连续运行 5 次无偶发失败**

- [ ] **Step 5: 收尾验证**（同任务 1）。交付说明写明该测试的保留理由：共享调度机制、并发与取消时序人工难查、替换旧测试后净新增为零或为负。

---

### Task 3: `HttpUploadTransport`

**Files:**
- Create: `src/AtomUI.Controls.Shared/Upload/HttpUploadTransport.cs`、`ProgressStreamContent.cs`
- Test: `tests/AtomUI.Controls.Shared.Tests/Temporary/upload-redesign/HttpUploadTransportTests.cs`

**Interfaces:**

```csharp
public class HttpUploadTransport : IUploadTransport
{
    public HttpUploadTransport(HttpClient httpClient, Uri endpoint, string fieldName = "file");
    public Task<UploadResult> UploadAsync(UploadRequest request, IProgress<UploadProgress> progress, CancellationToken ct);
    protected virtual ValueTask ConfigureRequestAsync(HttpRequestMessage message, MultipartFormDataContent content, UploadRequest request, CancellationToken ct);
    protected virtual ValueTask<UploadResult> ParseResponseAsync(HttpResponseMessage response, UploadRequest request, CancellationToken ct);
}
```

默认行为见 spec 第 6 节。`ProgressStreamContent` 包装 `OpenReadAsync` 得到的流，按读取字节报告进度，`TotalBytes` 取 `request.Size`。`HttpRequestException` → `Failure(Network, ex.Message, ex)`；`OperationCanceledException` 原样抛出。

- [ ] **Step 1: 写失败的测试**（用假 `HttpMessageHandler` 记录请求并返回预设响应）

| 用例 | 断言 |
| --- | --- |
| `SendsMultipartWithFieldName` | 请求为 POST、`multipart/form-data`，含名为 `file`、文件名为 `request.Name` 的部分，正文字节与源一致。 |
| `SuccessReadsLocationAndBody` | 201 + `Location: https://x/1` + 正文 `{"id":1}`：`IsSuccess`、`RemoteUrl`、`Payload == "{\"id\":1}"`。 |
| `MapsStatusToErrorKind` | 400→`Client`、503→`Server`；`ErrorMessage` 非空。 |
| `NetworkFailure` | handler 抛 `HttpRequestException` → `Network`。 |
| `ReportsProgressUpToTotal` | 1 MB 源：最后一次报告 `BytesSent == TotalBytes == 1048576`。 |
| `CancellationPropagates` | handler 等待取消：`UploadAsync` 抛 `OperationCanceledException`。 |
| `HooksAreCalled` | 子类覆盖 `ConfigureRequestAsync` 加请求头，handler 收到该头；覆盖 `ParseResponseAsync` 的返回值原样传出。 |

- [ ] **Step 2–4: 红、实现、绿**

- [ ] **Step 5: 收尾验证**（同任务 1）

---

### Task 4: 控件核心

本任务把 `Upload` 切换到新模型并删除旧的非视觉实现。为保证编译，视图层同时换成单一容器和 Text 默认模板；Picture 与图片墙的完整视觉在任务 6、7 完成。

**Files:**
- Rewrite: `src/AtomUI.Desktop.Controls/Upload/Upload.cs`、`UploadEventArgs.cs`、`Upload.AutoRemove.cs`、`Upload.InputPipeline.cs`（提交部分）、`UploadList.cs`、`Themes/UploadTheme.axaml`、`Themes/UploadListTheme.axaml`
- Create: `UploadItemActions.cs`、`UploadCommands.cs`、`UploadListItem.cs`、`UploadListItemPseudoClass.cs`、`Themes/UploadListItemTheme.axaml`（本任务只含 Text 模板）
- Modify: `UploadTrigger.cs`（`IsTaskRunning` 相关绑定若有）、`Upload.FileSelection.cs`（`AcceptedFiles` 之外不动）、`Localization/UploadLangResourceKind.cs` 与 `Localization/{en-US,zh-CN,zh-TW}.xlf`、`src/LanguagePacks/pt-BR/AtomUI.Desktop.Controls.I18n.PtBR/Localization/Upload/pt-BR.xlf`、`controlgallery/.../Upload/**`、`controlgallery/.../Form/Views/FormShowCase.axaml`（只做到能编译，完整示例在任务 9）
- Delete:
  - `src/AtomUI.Controls/Upload/UploadFileItem.cs`，以及 `src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewTypeForwards.cs` 中 `UploadFileItem` 那一行
  - `src/AtomUI.Controls.Shared/Net/FileUploadScheduler.cs`、`FileUploadTask.cs`、`IFileUploadScheduler.cs`、`IFileUploadTransport.cs`、`FileUploadResult.cs`
  - `tests/AtomUI.Controls.Shared.Tests/Net/UploadSchedulerTests.cs`
  - `src/AtomUI.Desktop.Controls/Upload/UploadQueue.cs`、`UploadPredicateResult.cs`、`AbstractUploadListItem.cs`、`AbstractUploadPictureContent.cs`、`UploadImagePreviewer.cs`
  - `DefaultList/` 整个目录、`PictureList/` 整个目录、`PictureShapeList/` 下除 `UploadPictureShapeList.cs`、`UploadThumbnailCornerRadiusConverter.cs` 之外的文件（这两个在任务 7 处理）
  - `Themes/AbstractUploadPictureContentTheme.axaml`、`.cs`，`Themes/DefaultList/`、`Themes/PictureList/` 整个目录，`Themes/PictureShapeList/` 下除 `UploadPictureShapeListTheme.axaml` 之外的文件
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/UploadRedesignHost.cs`、`UploadRedesignCoreTests.cs`

**Interfaces:**
- Consumes: 任务 1、2 的全部类型。
- Produces（public，均见 spec 第 7 节）：
  - 属性：`Files`、`DefaultFiles`、`UploadTransport`、`AutoUpload`、`MaxConcurrentUploads`、`ItemTemplate`、`ItemActions`、`IsListVisible`、`IsUploading`、`ImageFilePredicate`；保留属性原样。
  - 方法：`AddFilesAsync`、`UploadAsync()`、`UploadAsync(UploadFile)`、`CancelAsync`、`RemoveAsync`、`ClearAsync`；`SelectFilesAsync`、`SelectDirectoriesAsync` 保留。
  - 命令：`UploadCommand`、`RemoveCommand`、`PreviewCommand`、`DownloadCommand`（`ICommand`，参数 `UploadFile`）。
  - 事件：`FileStatusChanged`、`FileRemoved`、`PreviewRequested`、`DownloadRequested`；本任务把 `InputBatchCompleted` 暂时保留旧名，任务 5 改名。
  - `UploadItemActions` 标志枚举（成员见 spec 7.1）。
- Produces（internal）：
  - `UploadListItem : ContentControl`，`DataContext` 为 `UploadFile`；伪类 `:ready :queued :uploading :succeeded :failed :cancelled :rejected :image`。
  - `Upload` 中：`AvaloniaList<UploadFile> _files`；`UploadScheduler _scheduler`（传入 UI 线程的同步上下文与 `Dispatcher.UIThread.CheckAccess`）；`ReplaceFiles(IEnumerable<UploadFile>)`（`DefaultFiles` 与表单共用）；`CommitAcceptedFiles(...)`（输入管线提交入口，返回创建的 `UploadFile`）。

**实现要点：**
- 线程归属（任务 1 审查）：`UploadFile` 绑定创建它的线程。控件只在 UI 线程创建文件；`DefaultFiles` 与表单写入对每个传入文件检查 `CheckAccess()`，不在 UI 线程创建的抛 `ArgumentException`。
- 离开视觉树的释放用任务 1 已实现的 `UploadFile.ReleaseForDetach(message)`；它对进行中的尝试安全（`ReleaseSource` 在尝试进行中自动推迟到 `EndAttempt`）。
- 归属（spec 5.1）：`ReplaceFiles` 先整体校验再改动；对已在本控件的文件原样保留；对未归属的 `Restore` 文件设置 `Owner`；其他情况抛 `ArgumentException` 且列表不变。
- 移除路径统一为 `RemoveCore(file)`：从 `_files` 移除 → 取消该文件的自动移除计时 → `FileRemoved` → `_scheduler.DetachAsync(file)` → 完成后 `file.ReleaseSource()`。`RemoveAsync` 返回最后这一段的 Task；`ReplaceFiles`、`ClearAsync`、表单清空、自动移除都走它。
- 每个归属本控件的文件只订阅一次 `StatusProperty`：触发 `FileStatusChanged`；进入或离开 `Succeeded` 时触发表单 `ValueChanged`；进入 `Succeeded` 时排自动移除；`IsUploading` 取 `_scheduler.HasWork`。
- 新文件：`AutoUpload` 且有 transport 时 `_scheduler.EnqueueAsync`，否则停在 `Ready`。设置 transport 或打开 `AutoUpload` 不排队已有文件（spec 7.2）。
- `UploadAsync()` 收集 `CanUpload && Status == Ready` 的文件，`Task.WhenAll` 各自的 `EnqueueAsync`；`ct` 注册为对这些文件调用 `CancelAsync`。`UploadAsync(file)` 对 `Ready/Failed/Cancelled` 且 `CanUpload` 的本控件文件生效，重试前把 `Progress`、`ErrorMessage`、`Result` 清空。
- 表单：`SetFormValue` 调 `ReplaceFiles`（不赋 `DefaultFiles` 属性）；`ClearFormValue` 同步清空并立即触发 `ValueChanged`，资源释放在后台完成；`GetFormValue` 按 `FileValueMode`。
- 生命周期（方案 B，spec 第 8 节）：`OnDetachedFromVisualTree` 置 `_isDetached = true`，取消全部输入批次；`Ready` 文件 `ReleaseSource()` 后转 `Cancelled` 并写入 `SourceReleased` 文案；`Failed`、`Cancelled` 文件 `ReleaseSource()`；`Queued`、`Uploading` 不动。文件状态回调中，若 `_isDetached` 且新状态为 `Failed` 或 `Cancelled`，立即 `ReleaseSource()`。`_isDetached` 期间的 `AddFilesAsync`、`SelectFilesAsync`、`SelectDirectoriesAsync` 与拖放以 `Cancelled` 批次结束。`OnAttachedToVisualTree` 清除 `_isDetached`。
- 输入管线：`CommitInputFilesAsync` / `ReplaceInputFilesAsync` 改为在 UI 线程调用 `CommitAcceptedFiles`，为每个接受的 `UploadFileInfo` 创建 `UploadFile`，内容源所有权从批次直接移给 `UploadFile`（批次随后不再释放它）。删除 `ValidateInputFileOwnership`、`TransferFileSourceToUpload` 的旧语义和所有外部集合同步代码；保留“批次未移交的内容源在批次结束时释放”。
- `UploadList` 只负责容器创建与 `semantic-item`；`ItemTemplate` 为空时容器的 `ContentTemplate` 用主题中的 Text 模板。删除 `PrepareContainerForItemOverride` 中的逐属性绑定。
- 本地化：`Pending` 改为 `Ready`、`Queued`；新增 `Rejected`、`UploadFailed`、`Preview`、`Download`、`Remove`；四个 xlf 同步。
- Gallery 与 FormShowCase 本任务只改到能编译（`IsTaskRunning` → `IsUploading`、事件与类型改名、mock transport 改实现新接口），示例内容在任务 9 完善。

- [ ] **Step 1: 写测试宿主**

`UploadRedesignHost`（临时）：创建 `AtomUI.Desktop.Controls.Window` 并显示一个 `Upload`；`MemorySource`；与任务 2 同形的 `GatedTransport`（此处只用公开 `IUploadTransport`）；`Flush()` 调 `Dispatcher.UIThread.RunJobs()`；`Info(name, size)` 构造 `UploadFileInfo`。

- [ ] **Step 2: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
public class UploadRedesignCoreTests
{
    [AvaloniaFact]
    public async Task AddedFileUploadsAndSucceeds()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown();
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        var file = upload.Files.ShouldHaveSingleItem();
        file.Status.ShouldBe(UploadFileStatus.Uploading);
        upload.IsUploading.ShouldBeTrue();

        transport.Next().Succeed(new Uri("https://x/a"));
        UploadRedesignHost.Flush();

        file.Status.ShouldBe(UploadFileStatus.Succeeded);
        file.RemoteUrl.ShouldBe(new Uri("https://x/a"));
        upload.IsUploading.ShouldBeFalse();
    }

    [AvaloniaFact]
    public async Task ManualUploadWaitsForTerminalStatus()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown(u => u.AutoUpload = false);
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt"), UploadRedesignHost.Info("b.txt")]);
        upload.Files.ShouldAllBe(f => f.Status == UploadFileStatus.Ready);

        var all = upload.UploadAsync();
        all.IsCompleted.ShouldBeFalse();
        transport.Next().Succeed();
        transport.Next().Fail(UploadErrorKind.Server, "500");
        await all;

        upload.Files.Select(f => f.Status).ShouldBe([UploadFileStatus.Succeeded, UploadFileStatus.Failed]);
    }

    [AvaloniaFact]
    public async Task RetryReusesTheSameFile()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown();
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        var file = upload.Files[0];
        transport.Next().Fail(UploadErrorKind.Network, "offline");
        UploadRedesignHost.Flush();

        upload.UploadCommand.CanExecute(file).ShouldBeTrue();
        var retry = upload.UploadAsync(file);
        file.ErrorMessage.ShouldBeNull();
        transport.Next().Succeed();
        await retry;
        upload.Files.ShouldHaveSingleItem().ShouldBeSameAs(file);
        file.Status.ShouldBe(UploadFileStatus.Succeeded);
    }

    [AvaloniaFact]
    public async Task NoTransportKeepsFilesReady()
    {
        var (upload, _, _) = UploadRedesignHost.Shown(u => u.UploadTransport = null);
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        upload.Files[0].Status.ShouldBe(UploadFileStatus.Ready);
        await upload.UploadAsync();   // 立即完成
        upload.Files[0].Status.ShouldBe(UploadFileStatus.Ready);
    }

    // Review Focus 1
    [AvaloniaFact]
    public async Task RemoveLeavesListAtOnceButWaitsForTransportExit()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown(ignoreCancellation: true);
        var removed = new List<UploadFile>();
        upload.FileRemoved += (_, e) => removed.Add(e.File);
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt", out var source)]);
        var file = upload.Files[0];

        var removal = upload.RemoveAsync(file);
        upload.Files.ShouldBeEmpty();
        removed.ShouldBe([file]);
        removal.IsCompleted.ShouldBeFalse();
        source.IsDisposed.ShouldBeFalse();

        transport.Next().Succeed();
        await removal;
        source.IsDisposed.ShouldBeTrue();
        file.Status.ShouldNotBe(UploadFileStatus.Succeeded);
    }

    [AvaloniaFact]
    public void RemovedRestoredFileCannotReturn()
    {
        var (upload, _, _) = UploadRedesignHost.Shown();
        var form = (IFormItemAware)upload;
        var changes = 0;
        form.ValueChanged += (_, _) => changes++;
        UploadFile[] value = [UploadFile.Restore("a.png")];

        form.SetFormValue(value);
        form.ClearFormValue();
        upload.Files.ShouldBeEmpty();

        Should.Throw<ArgumentException>(() => form.SetFormValue(value)); // a.png 已离开列表，不能回来
        changes.ShouldBe(2);
    }

    // Review Focus 2
    [AvaloniaFact]
    public void FormResetWithSameArrayTwice()
    {
        var (upload, _, _) = UploadRedesignHost.Shown();
        var form = (IFormItemAware)upload;
        var changes = 0;
        form.ValueChanged += (_, _) => changes++;
        var a = UploadFile.Restore("a.png");
        UploadFile[] value = [a];

        form.SetFormValue(value);
        form.SetFormValue(value);   // 已在列表中的文件原样保留，仍算一次写入
        upload.Files.ShouldBe([a]);
        changes.ShouldBe(2);
    }

    [AvaloniaFact]
    public async Task SuccessNotifiesForm()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown();
        var form = (IFormItemAware)upload;
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        var changes = 0;
        form.ValueChanged += (_, _) => changes++;

        transport.Next().Succeed();
        UploadRedesignHost.Flush();

        changes.ShouldBe(1);
        ((UploadFile[])form.GetFormValue()!).ShouldHaveSingleItem();
    }

    // Review Focus 3（方案 B）
    [AvaloniaFact]
    public async Task DetachFinishesInFlightAndReleasesTheRest()
    {
        var (upload, transport, window) = UploadRedesignHost.Shown(u => u.MaxConcurrentUploads = 1);
        await upload.AddFilesAsync([
            UploadRedesignHost.Info("running.txt", out var running),
            UploadRedesignHost.Info("queued.txt", out var queued)]);
        upload.AutoUpload = false;
        await upload.AddFilesAsync([UploadRedesignHost.Info("ready.txt", out var ready)]);
        var (runningFile, queuedFile, readyFile) = (upload.Files[0], upload.Files[1], upload.Files[2]);

        UploadRedesignHost.Detach(window, upload);
        ready.DisposeCount.ShouldBe(1);
        readyFile.Status.ShouldBe(UploadFileStatus.Cancelled);
        readyFile.ErrorMessage.ShouldNotBeNullOrEmpty();
        readyFile.CanUpload.ShouldBeFalse();
        running.DisposeCount.ShouldBe(0);
        queued.DisposeCount.ShouldBe(0);

        transport.Next().Succeed();                        // running
        UploadRedesignHost.Flush();
        runningFile.Status.ShouldBe(UploadFileStatus.Succeeded);
        running.DisposeCount.ShouldBe(1);

        transport.Next().Fail(UploadErrorKind.Server, "500");   // queued 继续上传，失败
        UploadRedesignHost.Flush();
        queuedFile.Status.ShouldBe(UploadFileStatus.Failed);
        queued.DisposeCount.ShouldBe(1);                   // 离开期间到达失败，立即释放
        queuedFile.CanUpload.ShouldBeFalse();

        var batch = new TaskCompletionSource<UploadBatchStatus>();
        upload.BatchCompleted += (_, e) => batch.TrySetResult(e.Status);
        await Should.ThrowAsync<OperationCanceledException>(
            () => upload.AddFilesAsync([UploadRedesignHost.Info("late.txt", out var late)]));
        (await batch.Task).ShouldBe(UploadBatchStatus.Cancelled);
        upload.Files.Count.ShouldBe(3);

        UploadRedesignHost.Reattach(window, upload);
        await upload.AddFilesAsync([UploadRedesignHost.Info("after.txt")]);
        upload.Files[^1].CanUpload.ShouldBeTrue();
    }

    // Review Focus 4
    [AvaloniaFact]
    public void RestoredFileCannotJoinTwoControls()
    {
        var (first, _, _) = UploadRedesignHost.Shown();
        var (second, _, _) = UploadRedesignHost.Shown();
        var a = UploadFile.Restore("a.png");
        first.DefaultFiles = [a];
        Should.Throw<ArgumentException>(() => second.DefaultFiles = [a]);
        first.Files.ShouldBe([a]);
        second.Files.ShouldBeEmpty();
    }

    // Review Focus 5
    [AvaloniaFact]
    public async Task UploadAllCompletesWhenOneFileIsRemoved()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown(u => u.AutoUpload = false);
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt"), UploadRedesignHost.Info("b.txt")]);
        var all = upload.UploadAsync();
        var removal = upload.RemoveAsync(upload.Files[0]);
        transport.Next().Cancelled();   // a 的调用响应取消
        transport.Next().Succeed();     // b
        await removal;
        await all.WaitAsync(TimeSpan.FromSeconds(3));
    }

    [AvaloniaFact]
    public async Task CancelThenRetry()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown();
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        var file = upload.Files[0];
        var cancel = upload.CancelAsync(file);
        transport.Next().Cancelled();
        await cancel;
        file.Status.ShouldBe(UploadFileStatus.Cancelled);
        upload.Files.ShouldHaveSingleItem();   // 取消不移除

        var retry = upload.UploadAsync(file);
        transport.Next().Succeed();
        await retry;
        file.Status.ShouldBe(UploadFileStatus.Succeeded);
    }

    [AvaloniaFact]
    public async Task ClearRaisesRemovedForEveryFile()
    {
        var (upload, _, _) = UploadRedesignHost.Shown(u => u.AutoUpload = false);
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt"), UploadRedesignHost.Info("b.txt")]);
        var removed = 0;
        upload.FileRemoved += (_, _) => removed++;
        await upload.ClearAsync();
        upload.Files.ShouldBeEmpty();
        removed.ShouldBe(2);
    }

    [AvaloniaFact]
    public async Task StatusChangedAndRemovedEventsCarryTheFile()
    {
        var (upload, transport, _) = UploadRedesignHost.Shown();
        var log = new List<string>();
        upload.FileStatusChanged += (_, e) => log.Add($"{e.File.Name}:{e.OldStatus}->{e.NewStatus}");
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        transport.Next().Succeed();
        UploadRedesignHost.Flush();
        log.ShouldBe(["a.txt:Ready->Queued", "a.txt:Queued->Uploading", "a.txt:Uploading->Succeeded"]);
    }

    [AvaloniaFact]
    public async Task TextItemsCarrySemanticClassAndStatusPseudoClass()
    {
        var (upload, transport, window) = UploadRedesignHost.Shown();
        await upload.AddFilesAsync([UploadRedesignHost.Info("a.txt")]);
        UploadRedesignHost.Flush();
        var item = UploadRedesignHost.Items(upload).ShouldHaveSingleItem();
        item.Classes.Contains("semantic-item").ShouldBeTrue();
        item.Classes.Contains(":uploading").ShouldBeTrue();
        transport.Next().Fail(UploadErrorKind.Server, "500");
        UploadRedesignHost.Flush();
        item.Classes.Contains(":failed").ShouldBeTrue();
    }
}
```

（`ShouldBe` 断言 `Files` 序列时用 `ToArray()`，按实际 Shouldly 重载调整写法即可，不改断言含义。）

- [ ] **Step 3: 运行，确认失败**（编译失败或断言失败均可，记录失败原因）

- [ ] **Step 4: 实现** 按实现要点。删除文件后整个解决方案必须编译通过：`dotnet build AtomUI.slnx`。

- [ ] **Step 5: 运行，确认通过**

- [ ] **Step 6: 收尾验证**

`run --scope iterate --path src/AtomUI.Desktop.Controls/Upload --path src/AtomUI.Controls.Shared --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload`，`OfficialPtBrLanguagePackTests` 所在项目一并运行，`git diff --check`。

---

### Task 5: 准入与批次事件

**Files:**
- Modify: `UploadInputContracts.cs`、`UploadFileAdmissionService.cs`、`UploadInputPipeline.cs`、`UploadInputBatchOperation.cs`、`Upload.InputPipeline.cs`、`Upload.cs`、`Upload.FileSelection.cs`、`UploadDropZone.cs`
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/UploadRedesignAdmissionTests.cs`

**Interfaces:**
- Produces（public）：
  - `Upload.MaxFileSize`（`long?`）；`UploadRejectionReason.FileTooLarge`。
  - `UploadAdmissionDecision`：`IsAccepted`、`IsKeptInList`、`RejectionCode`、`Message`；工厂 `Accept()`、`Reject(code, message)`、`RejectInList(message, code)`。
  - 改名：`InputBatchCompleted` → `BatchCompleted`；`UploadInputBatchCompletedEventArgs` → `UploadBatchCompletedEventArgs`；`UploadInputSource` → `UploadSource`；`UploadInputBatchStatus` → `UploadBatchStatus`；`UploadInputFailureReason` → `UploadBatchFailureReason`。
  - `UploadBatchCompletedEventArgs.AcceptedFiles` 为 `IReadOnlyList<UploadFile>`。
- 内部 `UploadInputPipeline`、`UploadInputBatchOperation` 等 internal 类型名可保留，不强制改名。

**实现要点：**
- 内置规则顺序：`AllowedFileTypes` → `MaxFileSize`（`Size` 为 null 时不拦）→ `AdmissionPolicy` → 数量规则。
- `RejectInList`：在 UI 线程创建 `UploadFile` 并 `MarkRejected(message)`，加入列表；同时记入 `RejectedItems`（`Reason = AdmissionRejected`）。不占 `MaxCount`，不参与数量规则。
- `ReplaceExisting`：替换时移除全部现有文件（含 `Rejected`）。
- 批次内容源：接受的文件移交给 `UploadFile`；被拒、数量超限、取消的由批次释放。“恰好释放一次”的现有约束保持。

- [ ] **Step 1: 写失败的测试**

| 用例 | 断言 |
| --- | --- |
| `MaxFileSizeRejectsLargeFiles` | 上限 10，添加 size 20：不进列表，`BatchCompleted.RejectedItems[0].Reason == FileTooLarge`，其内容源已释放。 |
| `PolicyRejectInListKeepsFileWithMessage` | 策略返回 `RejectInList("only png")`：文件在列表中，状态 `Rejected`，`ErrorMessage == "only png"`，`CanUpload` 为假，内容源已释放；同时出现在 `RejectedItems`。 |
| `RejectedFilesDoNotUseCountSlots` | `MaxCount = 1`，先得到一个 `Rejected`，再添加一个合格文件：被接受。 |
| `ReplaceExistingAlsoRemovesRejected` | `ReplaceExisting` + `MaxCount = 1`：列表中原有一个 `Rejected` 和一个成功文件，添加新文件后只剩新文件。 |
| `AcceptedFilesAreTheListEntries` | `AutoUpload = false`：`BatchCompleted.AcceptedFiles[0]` 与 `Files[0]` 是同一实例，可直接 `UploadAsync`。 |
| `PolicyRunsOffUiThread` | 策略内 `Dispatcher.UIThread.CheckAccess()` 为假（沿用现有约束）。 |

- [ ] **Step 2–5: 红、实现、绿、收尾验证**（`--path src/AtomUI.Desktop.Controls/Upload`；`controlgallery` 中改名引用同步修改）

---

### Task 6: Text 与 Picture 列表的默认视图

**Files:**
- Create: `UploadThumbnail.cs`、`Themes/UploadThumbnailTheme.axaml`
- Modify: `Themes/UploadListItemTheme.axaml`（补全 Text 模板，新增 Picture 模板）、`UploadListItem.cs`、`Upload.cs`（预览宿主）、`Themes/UploadTheme.axaml`
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/UploadRedesignViewTests.cs`

**实现要点：**
- 默认模板按 `ListType` 在主题中选择，内容用编译绑定读 `UploadFile`；动作按钮的 `Command` 绑 `$parent[atom:Upload]` 上的命令，`CommandParameter="{Binding}"`。
- 动作可见性：`UploadListItem` 增加 internal 只读属性 `ShowPreview`、`ShowDownload`、`ShowRemove`、`ShowRetry`，由所属 `Upload.ItemActions` 与文件状态计算（重试只在 `Failed/Cancelled` 且 `CanUpload` 时显示，预览只在 `IsImage` 且有 `PreviewUri` 时显示）。模板绑定这些属性。
- Text 模板的视觉与现有 `UploadTextListItemHeaderTheme`、`UploadTextListItemTheme`（任务 4 删除前用 `git show HEAD:<路径>` 对照）一致：图标、文件名、悬停删除、失败重试与提示、进度条。进度条在 `IsProgressIndeterminate` 时为不定进度。
- Picture 模板与现有 `UploadPictureListItemTheme` 及四个内容主题一致：缩略图（`UploadThumbnail`）、文件名链接、进度、失败态。
- `Ready` 与 `Queued` 分别显示本地化的“待上传”“排队中”；`Rejected` 显示错误色和提示。
- 内置预览：`Upload` 模板加一个隐藏的 `ImagePreviewer`（`Name="PART_ImagePreviewer"`）；`PreviewCommand` 先触发 `PreviewRequested`，未处理且 `IsImage` 时设置其图片源为 `PreviewUri` 并调用 `OpenDialog()`。
- `ItemTemplate` 非空时完全替换默认内容，动作命令仍可在自定义模板中绑定。

- [ ] **Step 1: 写失败的测试**

| 用例 | 断言 |
| --- | --- |
| `ItemTemplateReplacesDefaultContent` | 设置一个输出 `TextBlock Text="{Binding Name}"` 的模板：容器内容为该 `TextBlock`，文本为文件名；容器仍有 `semantic-item`。 |
| `ItemActionsControlButtons` | `ItemActions = Remove`：失败文件上不显示重试按钮；`Default` 时显示。 |
| `PreviewRequestedCanBeHandled` | 处理器设 `Handled = true`：内置预览不打开。 |
| `DownloadRequestedRaised` | `ItemActions = Default \| Download`，执行 `DownloadCommand`：事件带对应文件。 |
| `PictureItemShowsThumbnailForImages` | Picture 列表、`a.png` 成功：容器内存在可见的 `UploadThumbnail`，其源为 `PreviewUri`。 |
| `ReadyAndQueuedShowDifferentText` | 并发 1、`AutoUpload = false` 添加两个后 `UploadAsync`：一个显示“上传中”，另一个显示本地化的“排队中”。 |

- [ ] **Step 2–4: 红、实现、绿**

- [ ] **Step 5: 视觉对照**

在 Gallery 中用同一组文件（成功、上传中、失败、图片与非图片）分别截取改动前（`git stash` 或基线导出到会话临时目录运行）与改动后的 Text、Picture 列表，Light/Dark 各一组，记录差异结论。截图放会话临时目录，验收后删除。

- [ ] **Step 6: 收尾验证**（`--path src/AtomUI.Desktop.Controls/Upload`）

---

### Task 7: 图片墙与尾随触发入口

**Files:**
- Create: `UploadPictureWrapPanel.cs`（首选）或 `UploadListItemsView.cs`（备选）
- Move: `PictureShapeList/UploadThumbnailCornerRadiusConverter.cs` → `Upload/UploadThumbnailCornerRadiusConverter.cs`
- Modify: `UploadList.cs`、`Themes/UploadListTheme.axaml`、`Themes/UploadListItemTheme.axaml`（PictureCard / PictureCircle 模板）、`Themes/UploadTheme.axaml`、`UploadTrigger.cs`、`Upload.cs`
- Delete: `PictureShapeList/UploadPictureShapeList.cs`、`Themes/PictureShapeList/UploadPictureShapeListTheme.axaml`、`PictureShapeList/` 目录；`UploadAppendContentItem.cs`（首选方案时）
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/UploadRedesignPictureWallTests.cs`

**实现要点：**
- 先读锁定版本 Avalonia 的 `Panel`、`ItemsPresenter`、`ItemsControl` 源码，确认 items host 面板能否承载一个非条目的可视子元素并参与排列（关注 `IsItemsHost` 下 `Children` 的修改限制与容器生成器对 `Children` 的假设）。
  - 能：`UploadPictureWrapPanel : WrapPanel` 增加 `TrailingElement` 属性，作为额外的可视与逻辑子元素加入，并在 `MeasureOverride` / `ArrangeOverride` 中排在所有条目之后、同一换行流内。
  - 不能：`UploadList` 内部维护只读组合集合“`Files` + 一个尾随占位”，按索引转发 `Files` 的集合变化；`NeedsContainerOverride` 对占位返回假。占位类型为 internal，只存在于 `UploadList` 内。
  - 在交付说明中写明选了哪种以及依据（源码文件与行号）。
- 两种方案都删除 `Upload` 中的 `EffectivePictureItems`、`_effectivePictureItems`、`_appendContentItem` 与全部同步方法（任务 4 若尚有残留，此处清零）。
- `IsListVisible = false` 时隐藏全部文件项，尾随入口仍可见（四种列表一致）。
- 圆形圆角：`PictureCircle` 下缩略图与触发入口的圆角都由 `UploadThumbnailCornerRadiusConverter` 计算；删除 `UploadTrigger` 中的 `ConfigureEffectiveCornerRadius`、`OnSizeChanged`、`OnPropertyChanged` 圆角分支。`UploadTrigger` 的 `ListType` 中继保留（`UploadTriggerTheme.axaml` 的选择器依赖它）。

- [ ] **Step 1: 写失败的测试**

| 用例 | 断言 |
| --- | --- |
| `TriggerFollowsLastItemInSameFlow` | PictureCard、3 个文件、宽度只容 2 个：触发入口的 `Bounds` 位于第 2 行、第 3 个条目右侧。 |
| `TriggerIsNotASemanticItem` | `semantic-item` 的容器数量等于 `Files.Count`。 |
| `TriggerMovesAfterRemoval` | 删除最后一个文件：触发入口移到新的末尾位置。 |
| `ListHiddenKeepsTrigger` | `IsListVisible = false`：没有可见文件项，触发入口可见。 |
| `CircleCornerRadiusIsHalfSize` | PictureCircle：缩略图和触发入口的 `CornerRadius` 等于各自尺寸的一半。 |

- [ ] **Step 2–4: 红、实现、绿**

- [ ] **Step 5: 视觉对照**（同任务 6 Step 5，对象为 PictureCard 与 PictureCircle）

- [ ] **Step 6: 收尾验证**

---

### Task 8: Token 清理

**Files:**
- Modify: `src/AtomUI.Desktop.Controls/Upload/UploadToken.cs`、`src/DesignLanguages/{AntDesign,Shadcn,PrimeNG}/AtomUI.Desktop.Controls.Themes.*/Upload/UploadTokenRule.cs`、`docs/controls/desktop/data-entry/upload/token.md`（任务 10 一并重写也可）

**步骤：**

- [ ] **Step 1:** 对 `UploadToken` 的每个属性，在 `src/AtomUI.Desktop.Controls/Upload/Themes/` 中检索 `UploadTokenResource <名称>`。
- [ ] **Step 2:** 没有任何引用的属性：从 `UploadToken` 和三个 `UploadTokenRule` 中删除。新模板引入的新尺寸或间距需求，先复用现有 Token，确需新增时按 `control-token-guidelines.md` 新增并在三套规则中赋值。
- [ ] **Step 3:** 构建，确认生成器产出的 `UploadToken.TokenProperties.g.cs` 与资源键同步；运行 `tests/AtomUI.DesignLanguages.Parity.Tests`（三套设计语言一致性）。
- [ ] **Step 4:** 收尾验证（`--path src/AtomUI.Desktop.Controls/Upload --path src/DesignLanguages`）。

---

### Task 9: Gallery

**Files:**
- Modify: `controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload/**`、`controlgallery/AtomUIGallery/ShowCases/DataEntry/Form/Views/FormShowCase.axaml(.cs)` 及其本地化资源

**步骤：**

- [ ] **Step 1:** `UploadMockTransport` 实现 `IUploadTransport`，按字节报告进度，随机失败率与现在相同；可配置单次延迟，便于“上传中”状态停留。
- [ ] **Step 2:** 头像示例：去掉 `UploadTaskAboutToScheduling`，改为 `AllowedFileTypes`（jpg/png）+ `MaxFileSize = 2 MB`，或实现 `IUploadAdmissionPolicy` 返回 `RejectInList`（选后者以保留“拒绝原因显示在列表里”的演示）。
- [ ] **Step 3:** 回填示例（DefaultFiles、图片墙、圆形、图片列表、可滚动列表）用 `UploadFile.Restore`；需要展示“上传中”的示例改为加载页面时用 mock transport 实际上传一个内存文件。
- [ ] **Step 4:** 新增“手动上传”示例：`AutoUpload = false`，按钮调用 `UploadAsync()`，上传期间按钮禁用（绑定 `IsUploading`）。
- [ ] **Step 5:** 新增“自定义条目模板”示例：`ItemTemplate` 显示文件名、大小和自定义动作，演示绑定 `RemoveCommand`。
- [ ] **Step 6:** FormShowCase：`IsTaskRunning` → `IsUploading`，确认必填校验在上传成功后自动通过。
- [ ] **Step 7:** 中英文及 pt-BR 示例文案同步；Semantic Part 预览页使用新 API。
- [ ] **Step 8:** 运行 Gallery，逐个示例人工走查：选择、拖放、目录、失败重试、移除、手动上传、自定义模板、表单校验；切换 Light/Dark 与三套设计语言各看一遍。记录结论。
- [ ] **Step 9:** 收尾验证（`--path controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Form`）。

---

### Task 10: 文档

**Files:**
- Rewrite: `docs/controls/desktop/data-entry/upload/overview.md`、`implementation.md`、`semantic-part.md`、`token.md`
- Modify: `drag-drop-design.md`（只改名称与接口）、`changelog.md`（破坏性变更，版本号按发布流程确定，遵循 `docs/engineering/contributing/changelog-guidelines.md`）

**步骤：**

- [ ] **Step 1:** 按 `docs/engineering/contributing/control-documentation-guidelines.md` 的结构重写；契约以 spec 第 5–10 节和最终源码为准，写明 `ClearAsync` 的释放责任与离开视觉树不取消上传。
- [ ] **Step 2:** changelog 列出删除与改名的公共成员，给出新旧对照表（文档中的对照不构成兼容层）。
- [ ] **Step 3:** 检查文档内链接与代码示例能对上源码；`git diff --check`。

---

### Task 11: 清理与最终验证

- [ ] **Step 1: 旧名称检索**（spec 第 11 节完成标准）

```bash
rg -n -w "UploadFileItem|FileUploadTask|FileUploadScheduler|IFileUploadTransport|FileUploadResult|FileUploadStatus|UploadPredicateResult|ExtraContext|IsShowUploadList|IsTaskRunning|EffectivePictureItems|EnqueueFilesAsync|ResetAsync|InputBatchCompleted|UploadInputSource|UploadInputFailureReason|MaxConcurrentTasks|UploadPictureShapeList|UploadImagePreviewer" src controlgallery tests docs -g '!docs/releases/**' -g '!docs/developments/**' -g '!**/upload/changelog.md' -g '!**/GeneratedFiles/**'
rg -n "UploadTask[A-Z]|UploadInputBatch" src controlgallery tests docs -g '!docs/releases/**' -g '!docs/developments/**' -g '!**/upload/changelog.md' -g '!**/GeneratedFiles/**'
```

Expected: 两条都无输出。`ResetAsync` 若命中其他控件的同名成员，逐条确认与 Upload 无关后记录。

- [ ] **Step 2:** 重新构建后，对 `GeneratedFiles/` 执行同样检索，确认无残留。
- [ ] **Step 3:** 删除 `tests/AtomUI.Controls.Shared.Tests/Temporary/upload-redesign/`、`tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/upload-redesign/` 及仅为它们存在的辅助代码；确认 `git status` 中无临时文件。
- [ ] **Step 4:** 最终模块验证：

```bash
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls.Shared --path src/AtomUI.Desktop.Controls/Upload --path src/DesignLanguages --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Upload --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Form
python3 scripts/verification/test.py audit
git diff --check
```

验证工具对 `src/AtomUI.Controls.Shared` 的改动要求两项专项：NativeAOT 发布与启动（`docs/engineering/development/aot-programming-guidelines.md`），以及包资产布局（`scripts/verification/verify-package-layout.ps1`、`verify-build-task-isolation.ps1`）。两项在此执行并记录结果；任务 1–3 的 iterate 结果因此为 pending，属预期。

- [ ] **Step 4a: 泄露验证** 在 Headless 宿主中创建窗口与 `Upload`，添加文件（含上传中、失败、待上传），按选定的离开视觉树方案操作后关闭窗口并丢弃控件；应用侧继续持有其中一个 `UploadFile`。强制 GC 后：控件的 `WeakReference` 已失效，所有计数 lease 的释放次数恰好为 1。

- [ ] **Step 5:** 按 `test-value-and-lifecycle.md` 第 8 节写交付记录：各任务的实现前失败证据与实现后结果、临时测试已删除、常驻 `UploadSchedulerTests` 的保留理由、视觉对照结论、图片墙方案的选择依据，以及工作位置（分支、worktree）与合并状态。

## 方案中未进入本计划的内容

- 断点续传、分片、秒传（方案非目标）。
- 移动端 Upload 控件（方案非目标）。
- 拖动协商与目录遍历的行为改动（方案边界）。
