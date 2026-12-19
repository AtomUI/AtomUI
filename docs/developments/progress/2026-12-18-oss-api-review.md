# AtomUI OSS 补充 API 评审与实施

- 范围 = 2026-12-18 从 OSS 公开接口中筛出的 A01–A25，面向应用、控件扩展者和 Gallery。上轮 [251 项记录](2026-12-16-api-review-v6.3.5.md) 保持原结论。
- 材料 = `release/6.0` 的 `3ae09b5313623e79d756f58dcac2ad1a2009d711` 至本轮工作区。沿用 `v6.3.5` 作为上一轮的版本基线。
- 版本策略 = 大版本允许破坏性修改。用户授权逐项择优、依次汇报后实施。选择列记录本轮受托作出的决定。
- 清点状态 = 完整
- 覆盖限制 = 完整性限于上述 25 个问题。桌面行为以 macOS、.NET 10、Avalonia Headless 12.2.2 为准。未做全仓回归、NativeAOT 发布、真实服务上传和各操作系统原生窗口验收。

## 决策清单

| 编号 | 评审对象 | 选择 | 契约或未决问题 | 状态 |
| --- | --- | --- | --- | --- |
| A01 | ThemeSelection | B | 预览、首帧和切换统一捕获种子。静态解析器拒绝尚未捕获的委托 | 已实施、已验证，未提交 |
| A02 | EntityKey 零值 | B | `default` 与空文本相等，缺失用 `EntityKey?` 的 null | 已实施、已验证，未提交 |
| A03 | EntityKey 判等 | B | 对象只与同类型相等，保留双向字符串比较和赋值 | 已实施、已验证，未提交 |
| A04 | DataGridLength | B | 按单位、值、期望宽度和显示宽度精确判等，未测量 NaN 可自等 | 已实施、已验证，未提交 |
| A05 | Dimension 取值 | B | 拒绝非法单位和非有限值，按单位和值精确判等 | 已实施、已验证，未提交 |
| A06 | ITreeItemNode | B | `SetParentNode` 必须实现，内置数据节点显式实现 | 已实施、已验证，未提交 |
| A07 | TreeItemNode | B | 改为引用身份的 class，每个实例拥有独立子集合 | 已实施、已验证，未提交 |
| A08 | TreeView.CheckedItems | B | 默认双向的直接属性，null 重置，拒绝只读和固定大小的列表 | 已实施、已验证，未提交 |
| A09 | TreeSelect 默认展开 | B | `DefaultExpandedPaths` 支持晚到节点，再开弹层保留用户折叠 | 已实施、已验证，未提交 |
| A10 | TreeSelect 连线 | B | 统一 `IsShowLine`，补齐真实弹层的绘制部件 | 已实施、已验证，未提交 |
| A11 | Window 装饰层模板 | B | 三个 CLR 包装器都与注册类型 `IDataTemplate?` 一致 | 已实施、已验证，未提交 |
| A12 | 展开取消原因 | B | `CancelAll()` 返回 `Cancelled`，仅到期返回 `TimedOut` | 已实施、已验证，未提交 |
| A13 | 共享加载的等待者 | B | 同键加载一次，各自取消等待，最后一人离开才停止加载 | 已实施、已验证，未提交 |
| A14 | AsyncLoadOutcome | B | 私有构造和五种工厂，成功值和故障异常均有非空保证 | 已实施、已验证，未提交 |
| A15 | Upload.UploadAsync | B | 返回本次上传结果，批量按 Ready 快照顺序返回，区分未开始原因 | 已实施、已验证，未提交 |
| A16 | Upload.AddFilesAsync | B | 返回 `UploadAdmissionResult`，和 `AdmissionCompleted` 共享准入结果 | 已实施、已验证，未提交 |
| A17 | TreeView 子树操作 | B | `SetSubtreeChecked(item, bool)`，保留不回写列表的高级取消入口 | 已实施、已验证，未提交 |
| A18 | TreeNodePath | B | 按路径段的顺序及文本判等和哈希 | 已实施、已验证，未提交 |
| A19 | Transfer 选择事件 | B | 两侧均为非 null 的只读历史快照，与可写面板隔离 | 已实施、已验证，未提交 |
| A20 | Dimension 文本 | B | 增加 `TryParse`，支持指数、区域无关往返和明确的单位 | 已实施、已验证，未提交 |
| A21 | ResponsiveValueMap | B | 按标量或断点配置判等，忽略输入顺序，缺省与显式零分开 | 已实施、已验证，未提交 |
| A22 | MediaBreakGridLength | B | 增加 xxxl，未设时跟随 xxl，Form 同步支持 | 已实施、已验证，未提交 |
| A23 | ITransferView | B | 分页与移除各为可选接口，挂载及配置变化下发完整页设置 | 已实施、已验证，未提交 |
| A24 | Dimension 运算 | B | 百分比缩放，同单位相除得 double，禁止像素相乘及标量除以尺寸 | 已实施、已验证，未提交 |
| A25 | GridColFlex | B | 固定像素使用 `FromPixels(double)`，原数字构造仍表示权重 | 已实施、已验证，未提交 |

## 如何阅读

每项按相同的调用场景比较三案，B 统一放置采用的方案。其余方案中标注设计示例的接口只用于比较。
示例中的应用方法如 `Show`、`Record` 和 `ReadChildrenAsync` 由调用方提供。只对明确记录的行为报告实测结果。

本地源码引用以文件名和成员定位。Avalonia 取 `12.2.2`（`544998eebf`），AvaloniaDataGrid 取 `bb55929`，
Ant Design 取 `dfe2d557a8`。.NET API 对照本机 `Microsoft.NETCore.App.Ref` 的 `net10.0` 参考程序集与 XML。
对照实现仅用于解释取舍，最终行为由 AtomUI 自身的公开契约与验收确定。

## 评审详情

### A01 首帧、预览和切换使用同一套主题种子

应用选择 Ant Design，字号设为 23，跟随明暗。预览必须能读到字号，启动生成两个外观时不重复执行回调。基线中 `WithSeed(t => t.FontSize = 23)` 只在运行期 `ApplyAsync` 生效，初始选择与静态解析的调用计数均为 0。

**A · 值形式的选择**

```csharp
var choice = ThemeSelection.Of<AntDesignLanguage>()
    .WithSeed("FontSize", "23").FollowSystemAppearance();
var dark = ThemeSelectionResolver.Resolve(manager.Languages, manager.Themes, choice, ThemeAppearance.Dark);
builder.WithInitialTheme(choice);
```

适合将配置存在文件中。`ThemeSelectionResolver.Resolve` 直接读取键值，离线传入同一份语言和主题列表即可运行。名称和序列化格式交给应用维护，语言专属类型和应用默认主题还需要另行处理。实测在已捕获的值上静态解析可读到 23。

**B · 管理器按已注册语言捕获，已选**

```csharp
var choice = ThemeSelection.Of<AntDesignLanguage>()
    .WithSeed(t => t.FontSize = 23).FollowSystemAppearance();
builder.WithInitialTheme(choice);
// 在启动后的 UI 线程预览当前选择。
var dark = manager.ResolveSelection(manager.CurrentSelection!, ThemeAppearance.Dark);
```

`StartupConfiguration.ConfigureAndPrepareAfterPlatformSetup` 在后台准备前检查 UI 线程。`ThemeManagerBuilder.ResolveInitialSelection` 将委托改为值快照。`ThemeSelection.CaptureSeeds` 依据生成的描述符捕获全局与语言种子，既能检查类型也能复用两种外观。代价是预览原始选择需要已配置的管理器，预览与后续应用分别执行一次回调。适合应用预览与启动要一致的场景。静态入口拒绝带委托的选择，避免静默忽略。回调相对默认对象有变化的值覆盖同名字符串，显式默认值可用字符串重载。

**C · 独立冻结选择，设计示例**

```csharp
var choice = schema.Freeze(ThemeSelection.Of<AntDesignLanguage>()
    .WithSeed(t => t.FontSize = 23).FollowSystemAppearance());
builder.WithInitialTheme(choice);
var dark = ThemeSelectionResolver.Resolve(languages, themes, choice, ThemeAppearance.Dark);
```

类似 Avalonia 12.2.2 `src/Avalonia.Base/Media/BrushExtensions.cs` 的 `ToImmutable` 机制，把可变来源交给创建者冻结，便于相同值在不同管理器之间共享。`ThemeSelection.CaptureSeeds` 的语言回调必须由 `DesignLanguageDescriptor.CreateLanguageToken` 提供具体类型。公开冻结入口还需暴露或提供语言描述符，调用者必须处理注册时机与跨目录不一致。若出现离线、跨应用复用的编辑器再优先考虑 C。

**验收。** Ant Design 普通启动及跟随系统启动，首帧实际字号 23，应用新选择后 25。Shadcn 跟随系统启动时验证 `BaseColor` 进入语言种子快照及其回调次数，输入 `#445566` 的实际前景色资源为 `#ff070a0e`，主题规则仍将字号设为 14。三组均核对预览无提交副作用、静态入口拒绝未捕获委托和快照重用。自定义 `IThemeManager` 实现需补预览方法。

### A02 空文本键与缺失键

**选择 B，已实施。** 从缓存恢复选项时，零初始化的键必须可以参与字典查找，空文本键必须能区别于没有提供键的选项。以下 A02–A05、A18、A20–A22、A24、A25 的对照基线为 `v6.3.5`（`3d1a78e4d`），实施前为 `3ae09b531` 加当时的工作区改动。涉及的八个基础值类型源文件在这两个提交间无差异。`FormItem` 与 `Select` 的实际消费行为另按工作区验证。

**A · 由调用者规避结构体零值，旧实现**

```csharp
var ids = new EntityKey[1];
Array.Fill(ids, new EntityKey(""));
var known = new HashSet<EntityKey>(ids);
bool found = known.Contains(new EntityKey(""));
```

适合调用者能保证每个元素都显式初始化的私有数组。已有调用不必改类型，但漏填一个元素便有风险。旧 `EntityKey.cs` 的 `Value` 自动属性只经构造器初始化，探针把 `default(EntityKey)` 加入集合直接触发 `NullReferenceException`，它也不等于 `new EntityKey()`。

**B · 零值表示空文本，缺失使用可空键，正式接口**

```csharp
var known = new HashSet<EntityKey>(new EntityKey[1]);
EntityKey? supplied = "";
EntityKey? missing = null;
bool found = supplied is { } id && known.Contains(id);
bool omitted = !missing.HasValue;
```

`EntityKey.Value` 在零值时返回空字符串。调用者可直接使用零初始化数组、字典和现有 `IItemKey.ItemKey`。代价是旧代码中用空键标记缺失的逻辑必须迁移。实测零值、无参构造与空字符串构造可互换查找，显式传入空引用抛出 `ArgumentNullException`。`Select.Options.cs` 的换源映射也要区分是否有键，原先显式空键改名、删除空键与多选换源三项失败。现在有键按键匹配，仅双方均无键才按内容文本匹配，七项换源及标签检查通过。

**C · 用显式的存在标记包装每个值**

```csharp
var ids = new Optional<EntityKey>[1];
ids[0] = new Optional<EntityKey>(new EntityKey(""));
bool found = ids[0].HasValue && ids[0].Value == "";
```

[Avalonia 12.2.2 的 Optional<T>](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Optional.cs) 记录 `HasValue`。实测显式包装零值与未初始化包装可区分。对需要区分“没提交变更、清除键、写入键”的增量协议，`Optional<EntityKey?>` 多出的状态有用。普通选项只有两种存在状态，包装会引入一层解包和新的绑定类型。

**迁移与改选条件。** 将 `ItemKey ?? default` 改为 `ItemKey is { } key` 后再索引。以 `default(EntityKey?)` 表示缺失，以 `default(EntityKey)` 表示空键。只有出现三态增量更新需求才在协议层采用 C。

**穿梭框联验。** 同时提供一条缺失键记录和一条显式空键记录。原先树回放同时勾选两条，反向投影缺失键还会产生一条空键。修正树与列表的双向投影后，根控件仍因 `TrackKey` 过滤空文本而漏选。现在只选中第二条，移到目标侧后仍保留该键，缺失键回写计数为零。需要唯一非空键的路径段和其他控件仍保留各自的约束。

### A03 对象相等与字符串比较

**选择 B，已实施。** 混合类型集合应与插入顺序无关，页面代码仍应能直接比较键和字符串。场景为键 `"x"`、同文字符串以及可空文本。

**A · 对象层允许跨类型相等，旧实现**

```csharp
EntityKey id = "x";
bool forward = object.Equals(id, "x");
bool reverse = object.Equals("x", id);
```

对只从键侧调用一次 `Equals(object)` 的旧代码，直接命中很方便。旧 `EntityKey.Equals(object)` 接受字符串，`string.Equals(object)` 不接受键。实测两个方向结果不同，因此不能支撑集合查重。

**B · 对象仅比较键，强类型保留双向字符串比较，正式接口**

```csharp
EntityKey id = "x";
string? text = null;
EntityKey? optional = text;
bool direct = id == "x" && "x" == id && id != text && text != id;
bool missing = optional == text && text == optional;
int count = new HashSet<object> { "x", id }.Count;
```

`EntityKey.Equals(string?)` 和两组运算符采用区分大小写的序号比较。`Equals(object)` 只接受 `EntityKey`，两个插入方向都得到两个元素。可空键与可空字符串同时缺失时相等，有值键与 `null` 双向均不相等。直接字符串赋值以及编译型 AXAML 中 `ItemKey="item-a"` 均通过。代价是重载解析依赖静态类型，`id.Equals("x")` 与 `id.Equals((object)"x")` 有不同含义。

**C · 调用者显式投影文本**

```csharp
EntityKey id = new EntityKey("x");
string? text = null;
bool direct = string.Equals(id.Value, "x", StringComparison.Ordinal);
bool missing = string.Equals(id.Value, text, StringComparison.Ordinal);
int count = new HashSet<object> { id, "x" }.Count;
```

[Flutter ValueKey 的判等](https://github.com/flutter/flutter/blob/abaf9c523780a608bd46686fd5e53740a07077f8/packages/flutter/lib/src/foundation/key.dart#L137-L153) 先检查键类型再比较值。只提供显式文本访问适合要求所有跨类型比较都写出意图的模型。实测 `Value` 可对照字符串，但全面改成这种接口会要求每处调用都解包并处理可空键。

**迁移与改选条件。** 对象列表如需按文本去重，先统一投影到字符串。可空来源直接写 `EntityKey? key = text`。显式空键比较应写 `id == default(EntityKey)`，无类型 `default` 可选中字符串重载。条件表达式应写 `enabled ? id : default(EntityKey?)`，字面量 `null` 在同签名的独立编译探针中被推断成经字符串转换的非空键，触发 CS8625 和构造异常。若产品要求消除所有隐式转换的静态类型差异，再考虑 C。

### A04 列宽规格与测量值

**选择 B，已实施。** 两个独立创建的 `1*` 未测量列宽应命中同一缓存。测量后显示宽度变化时，缓存应能感知。

**A · 在值相等中使用布局容差，旧实现**

```csharp
var first = new DataGridLength(1, DataGridLengthUnitType.Star);
var second = new DataGridLength(1, DataGridLengthUnitType.Star);
bool hit = first == second;
```

对只关心屏幕抖动的布局判断，近似比较可忽略微小变化。旧 `DataGridLength.operator ==` 对三个数值调用 `MathUtils.AreClose`。实测两份未测量的星号宽度不相等，相邻的两个有限像素值反而相等。[Avalonia DataGrid 的四项比较](https://github.com/AvaloniaUI/Avalonia.Controls.DataGrid/blob/bb559296f4b662d61023d1b0d45f47123daad4e0/src/Avalonia.Controls.DataGrid/DataGridLength.cs#L294-L347) 使用普通浮点 `==`，同样无法让两个 `NaN` 相等。

**B · 精确比较四个字段，正式接口**

```csharp
var star = DataGridLengthUnitType.Star;
var widths = new HashSet<DataGridLength> { new DataGridLength(1, star) };
bool before = widths.Contains(new DataGridLength(1, star));
bool after = widths.Contains(new DataGridLength(1, star, 100, 120));
```

`UnitType`、`Value`、`DesiredValue`、`DisplayValue` 共同参与相等和哈希。数值使用 `double.Equals`，实测五种模式下不同载荷的 `NaN` 也可相互查找，已测零值可区分，正负零哈希一致。代价是即使只变动一个可表示的浮点步长也会重新匹配。布局层可独立应用容差，[Avalonia Size](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Size.cs#L210-L249) 也将值相等和近似比较分开。

**C · 只缓存用户指定的列宽规格**

```csharp
var star = DataGridLengthUnitType.Star;
var a = new DataGridLength(1, star);
var b = new DataGridLength(1, star, 100, 120);
bool hit = (a.UnitType, a.Value) == (b.UnitType, b.Value);
```

适合保存列设置。实测测量前后均命中，可避免布局结果使配置缓存失效，但无法区分实际显示宽度。将此规则用于所有列宽比较会忽略测量变化。

**迁移与改选条件。** 现有 `==`、`Equals`、字典调用无需改写。若缓存只存列定义，按 C 投影。需要判断视觉变化时应在布局计算处显式应用容差。

### A05 尺寸的允许范围与数值相等

**选择 B，已实施。** 以像素偏移量作缓存键，要求负值合法，校验错误单位及非有限值，并区分数值 `1` 和它的下一个可表示值。

**A · 宽松构造，近似比较，旧实现**

```csharp
var a = new Dimension(1);
var b = new Dimension(Math.BitIncrement(1d));
bool same = a == b;
var suspect = new Dimension(double.PositiveInfinity);
```

调用端可直接传入用无穷表示的约束，也可忽略极小差异。旧 `Dimension.cs` 对等值用容差、对哈希用精确值，探针得到 `same == true`，无穷和未知枚举均进入尺寸值。仅在临时测量变量中有意义，无法保证字典契约。

**B · 构造时验证，按单位和数值精确比较，正式接口**

```csharp
var offsets = new HashSet<Dimension> { new Dimension(-1), new Dimension(1) };
bool hit = offsets.Contains(new Dimension(Math.BitIncrement(1d)));
bool mixed = offsets.Contains(new Dimension(1, DimensionUnitType.Percentage));
```

两个查询均为假，负像素保留。构造器拒绝未声明的单位、非有限值和超出闭区间 `[0, 100]` 的百分比。实测正负零相等且哈希相同，运算溢出不能生成非法尺寸。[Avalonia GridLength](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/GridLength.cs#L58-L77) 也在构造时检查数值，列宽的非负约束不能直接套到偏移量。使用无穷表示未限定的旧代码需另存约束状态。

**C · 按业务精度量化尺寸**

```csharp
static Dimension Offset(double px) => new Dimension(Math.Round(px, 3));
var offsets = new HashSet<Dimension> { Offset(-1), Offset(1) };
bool hit = offsets.Contains(Offset(Math.BitIncrement(1d)));
```

实测保留三位小数后两个相邻数命中同一项。量化后使用精确比较能保证哈希一致，适合有明确精度标准的编辑器。通用布局库不知道调用方希望保留的位数，过早量化会损失合法差异。

**迁移与改选条件。** 输入校验可捕获 `ArgumentOutOfRangeException`，文本输入优先用 A20 的 `TryParse`。`default(Dimension)` 仍是零百分比，`new Dimension()` 仍是零像素。只有精度已成为领域协议时才在输入边界应用 C。

### A06 树节点的父级维护

**选择 B，已实施。** 把同一个子节点从“草稿”移到“归档”，未挂到界面的数据也要能沿父级向上查找。继续支持业务节点、绑定型节点和直接声明的行。

**A · 保留附带抛错默认实现的可选方法，旧接口**

```csharp
draft.Children.Remove(report);
archive.Children.Add(report);
var owner = report.ParentNode;
```

已有实现完整重写 `UpdateParentNode` 时，业务方无需修改。只适用于所有节点都由同一方实现和测试的树。旧 `ITreeItemNode.cs` 允许省略方法，子集合变动后才抛 `NotImplementedException`。实测连把内置 `TreeViewItem` 加入 `TreeItemNode.Children` 都会触发这个异常，调用者还要收拾已经变化的集合。

**B · 集合负责调整父子关系，接口要求实现写入，正式接口**

```csharp
// 自定义节点的实现片段
public ITreeNode<ITreeItemNode>? ParentNode { get; private set; }
void ITreeItemNode.SetParentNode(ITreeItemNode? parentNode)
{
    ParentNode = parentNode;
}
```

```csharp
draft.Children.Remove(report);
archive.Children.Add(report);
var owner = report.ParentNode;
```

与 `ICascaderOption.SetParentNode`、`INavNode.SetParentNode` 一致，内置类型只显式实现接口。父级集合处理增删、替换和清空，同一集合内移动不改父级。旧集合迟到的移除不能抹掉新父级。代价是每个自定义实现必须迁移，自己提供子集合的节点也要负责通知子项。[Avalonia 的逻辑父级](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/StyledElement.cs) 另有所有权规则，行节点保存数据关系，不改写 Avalonia 的 `Parent`。

**C · 把父级放到树外索引，备选设计**

```csharp
index.Move(report, draft, archive);
var owner = index.GetParent(report);
```

适合业务对象不可变，或同一对象要同时出现在不同树中的场景。节点可免除写入接口，代价是查找必须持有对应索引，所有结构修改也需同步到它。`TreeDataController.cs` 已有树内成员索引，但 `IsMovingNode` 和 `Contains` 仍沿 `ParentNode` 回溯。实测脱离控件的普通子集合也需要正确的父链接，仅用树内索引覆盖不了此用法。

**迁移与改选条件。** 把自定义 `UpdateParentNode` 改为 `SetParentNode`，业务移动优先修改拥有节点的集合。负向编译漏实现得到 `CS0535`。实测普通与绑定型集合的移动、替换、清空、跨父级移动通过，逻辑行挂载及脱离正确，数据父级变化不篡改逻辑树。如果后续允许同一节点同时有多个父级，应改选 C 并按路径区分位置。

### A07 可变树节点的身份

**选择 B，已实施。** 从已有部门创建第二个同名部门，随后给第二个部门增加员工。两个部门要能单独勾选、在字典中各自取回，并保留正确的员工归属。

**A · 用记录复制部门，旧接口**

```csharp
var other = department with { Header = department.Header };
other.Children.Add(new TreeItemNode { Header = "李明" });
other.IsChecked = true;
```

语法简短，适合所有字段都能安全共享的快照。旧 `TreeItemNode` 包含可变的 `_children` 和构造时注册的集合回调。实测 `ReferenceEquals(department.Children, other.Children)` 为真，新员工的 `ParentNode` 指向原部门，复制品无法独立维护结构。

**B · 每个实例持有独立集合，正式接口**

```csharp
var other = new TreeItemNode { Header = department.Header, ItemKey = "dept-2" };
other.Children.Add(new TreeItemNode { Header = "李明" });
var quotas = new Dictionary<TreeItemNode, int> { [department] = 8, [other] = 4 };
other.IsChecked = true;
var quota = quotas[other];
```

普通类沿用对象身份，和 `TreeDataController` 的引用比较规则一致。部门名相同也可以独立管理。实测同键的两个新节点相互独立，更改勾选、选择、展开、业务值和子项后仍各自命中字典。代价是调用者须显式选择要复制的内容，控件不会猜测图标、业务值和子树是否应深拷贝。

**C · 领域快照按键存放交互状态，备选设计**

```csharp
var other = department with { Id = "dept-2", Staff = department.Staff.Add("李明") };
checkedIds.Add(other.Id);
var quota = quotasById[other.Id];
```

这里的 `department` 为业务记录，`Staff` 为不可变列表。适合有稳定键、历史版本和撤销需求的应用，可以共享未变化的结构。需要另外维护快照到显示节点的映射，且键冲突会合并状态。[Ant Design Tree 的 checkedKeys](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/tree/index.en-US.md#L51) 采用键管理。当前 `TreeViewItem.ApplyNodeData` 把交互回写到节点，`ItemKey` 也允许缺失，无法直接沿用这种前提。

**迁移与改选条件。** `with` 负向编译得到 `CS8858`。改用初始化器，为新分支创建新子项。派生记录改为派生普通类，跨数据源保留状态用稳定路径。如果将来统一要求有键的不可变快照、状态全部由应用控制，再改选 C。

### A08 勾选集合的双向绑定和通知

**选择 B，已实施。** 权限页从视图模型加载一组勾选项，勾选上级时自动加入子权限，切换角色时整体换表，清空后通知保存逻辑。

**A · 普通 CLR 属性手动同步，旧接口**

```csharp
tree.CheckedItems = vm.Permissions;
tree.CheckedItemsChanged += SavePermissions;
tree.CheckedItems = nextRole.Permissions;
tree.CheckedItems.Clear();
```

适合只在代码中初始化一次、不会从控件换表的页面。原 `TreeView.cs` 没有注册 `CheckedItemsProperty`，调用方需管理两端的替换。旧版实测固定长度列表可以赋入，随后写入才可能失败，清空已勾选的三项没有收到移除事件。

**B · 可替换的直接属性，正式接口**

```xml
<atom:TreeView ToggleType="CheckBox" ItemsSource="{Binding Nodes}"
               CheckedItems="{Binding Permissions}" />
```

```csharp
tree.CheckedItemsChanged += SavePermissions;
vm.Permissions = new ObservableCollection<ITreeItemNode> { administrators };
tree.CheckedItems.Clear();
tree.CheckedItems = null;
```

`DirectProperty<TreeView, IList>` 默认双向。与 [Avalonia 12.2.2 的 SelectedItems](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TreeView.cs#L133-L159) 一样，赋值时拒绝固定长度和只读列表，保留旧表及其订阅。`null` 换成本树独有的空表。换引用发属性变更，成员增删和清空发成员差异，级联后成员相同的换表不重复报告。普通 `IList` 可以由树写入，外部原地修改需要可通知集合。

代价是外界发起的通知有重入约束。双订阅者 `ObservableCollection` 原地加入父项时，同步回写子项实测抛 `InvalidOperationException`。现在数据与行先变化，联动的二次写表推迟到后续 UI 调度。实测通知期间列表为 1 项，调度后为 3 项。相反操作相互抵消，清空、换表、换源均取消旧写入。直接调用 `SetSubtreeChecked` 同步完成 3 项增删。

**C · 按键提交只读快照，备选设计**

```csharp
tree.CheckedKeysChanged += (_, e) => vm.Permissions = e.Keys;
tree.CheckedKeys = nextRole.Permissions;
tree.CheckedKeys = Array.Empty<string>();
```

适合服务端已有唯一权限码、应用每次提交完整结果时使用。可以接纳只读快照并规避写表重入，但需要映射节点和键，整表替换也会改变增量观察者的工作方式。[Ant Design Tree 的受控 checkedKeys 与 checkStrictly](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/tree/index.en-US.md#L51-L52) 需要额外表达半选状态。AtomUI 目前也允许无键节点。

**迁移与改选条件。** 绑定可写列表，移除不再需要的双向转接，清空同一列表与赋 `null` 分别表示保留和替换引用。编译绑定、双向换表、旧表退订、保留父项、清空差异、换源回放与显式赋值优先均通过。只有当应用成为唯一写入方、统一要求稳定键并改用整表提交时，再改选 C。

### A09 TreeSelect 的默认展开路径

**选择 B，已实施。** 部门树第一次打开时展开 `company/team`，保留销售分支的折叠状态。数据或配置稍后才到也能生效，用户主动折叠后再次打开应保留操作。

**A · 在数据节点上逐级初始化**

```csharp
company.IsExpanded = true;
team.IsExpanded = true;
select.ItemsSource = new[] { company };
```

数据已在手上而且只有一个视图时，状态存放直接，不需要解析路径。`TreeViewItem.ApplyNodeData` 会读取 `IsExpanded`，普通节点在生成行后修改则缺少变更通知。调用者必须自行补齐祖先和异步追加的节点，而且共享数据的视图会共用展开状态。此前 `TreeDefaultExpandedPaths` 仅存值，实测弹层已打开且完成加载，内部路径仍为空，目标节点未展开。

**B · 与 TreeView 共用默认路径语义，正式接口**

```xml
<atom:TreeSelect ItemsSource="{Binding Roots}"
                 DefaultExpandedPaths="{Binding Paths}"
                 IsDefaultExpandAll="{Binding ExpandAll}" />
```

```csharp
vm.Paths = new ObservableCollection<TreeNodePath> { new("company/team") };
```

弹层树创建时接入 `DefaultExpandedPaths`。仅当路径前缀匹配时展开祖先，`IsDefaultExpandAll` 优先。默认值为 `null`。每棵弹层树用弱引用按节点记录已应用的默认值，配置和数据源更新时重新判断。代价是默认路径不会报告用户当前展开的完整集合，删除某条默认路径也不会强制折叠已打开的分支。

[Ant Design TreeSelect 区分默认路径键和受控展开键](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/tree-select/index.en-US.md#L87-L90)。实测仅转发属性时首次展开通过，重开会重置用户折叠，晚到的路径和根节点也未生效。加入 `TreeSelectTreeView.ApplyInitialExpansion`、配置变化处理与延迟行准备后，这些场景均通过。

**C · 由调用者双向控制整棵树的展开集，备选设计**

```xml
<atom:TreeSelect ItemsSource="{Binding Roots}"
                 ExpandedPaths="{Binding ActivePaths, Mode=TwoWay}" />
```

```csharp
vm.ActivePaths = [new TreeNodePath("company"), new TreeNodePath("company/team")];
```

适合要跨页面还原精确展开集、同步多个视图的应用。[Ant Design TreeSelect 的 treeExpandedKeys 与 onTreeExpand](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/tree-select/index.en-US.md) 分别负责输入与回报。调用者需要接收每次手动展开、折叠和过滤的变化，还要定义未载入后代是否保留、和全展开如何协调。只要求初始展开的调用方用不到这些决策。

**迁移与改选条件。** 将 `TreeDefaultExpandedPaths` 及对应属性标识符改为 `DefaultExpandedPaths` 和 `DefaultExpandedPathsProperty`。换源、迟到根和子项、可观察路径增量、旧集合退订、关闭期间更新、全展开优先及解除、重开、替换模板后新树接收配置均通过。若需求变为持久化用户每次展开与折叠的准确集合，再改选 C。

### A10 TreeSelect 的连接线

**选择 B，已实施。** 在下拉树中打开、关闭连接线，同时独立控制叶图标。再次打开弹层后应保留配置。

**A · 为弹层单设带 Tree 前缀的开关**

```xml
<atom:TreeSelect IsShowTreeLine="{Binding Lines}" IsShowLeafIcon="False" />
```

如果同一个控件有两套连接线，限定对象有助于区分。旧 `IsShowTreeLine` 只注册与存值，开关置真后实测内部 `TreeView.IsShowLine` 仍为假。要采用这条路径，必须将现有转发切到新属性，或引入两个输入的优先级。此处实际只有弹层树一处需要绘制。

**B · 沿用 TreeView 的同名属性，正式接口**

```xml
<atom:TreeSelect IsShowLine="{Binding Lines}" IsShowLeafIcon="False" />
```

`TreeSelect.IsShowLineProperty` 已通过 `TreeView.IsShowLineProperty.AddOwner` 共用定义，默认关闭。调用者只需切换一个布尔值，不影响独立的图标配置。代价是调用方不能把多项装饰策略一次作为值传入。

验证发现仅转发到行仍不足以显示连接线。切换后行标志正确但渲染差异为 0 像素。`TreeSelectTreeViewItemTheme.axaml` 补上不参与命中的 `TreeViewItemDecoration` 后，固定内容下 AntDesign、PrimeNG 和 Shadcn 的两帧分别有 122、140、140 像素变化，恢复原开关后的差异均为 0。

**C · 组合装饰选项，备选设计**

```csharp
select.LineOptions = new TreeLineOptions { IsVisible = vm.Lines, IsShowLeafIcon = false };
```

多项策略需要一起复用时，一个对象可把叶图标、线型等统一交付。[Ant Design Tree 的 showLine 对象形式](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/tree/index.en-US.md#L74) 已有按节点提供叶图标的先例。在现有 Avalonia 模型下，切换单项需要重建对象或让内部成员支持绑定，还必须确定与独立 `IsShowLeafIcon` 的优先级。

**迁移与改选条件。** 将 `IsShowTreeLine` 及其属性标识符改成 `IsShowLine` 和 `IsShowLineProperty`。旧的无效标识符已移除，绑定切换、关闭期间修改及换模板后重开均通过。出现需要按分支复用线型与图标的实际需求时，再改选 C。

### A11 Window 的三个装饰层模板

把标识为 `"title"` 的对象交给模板显示，同一约束适用于窗口、标题栏和内容层。基线允许把字符串赋给模板，运行时才由注册属性抛出 `ArgumentException`。

**A · 继续接收任意对象，在边界校验**

```csharp
object template = new FuncDataTemplate<string>((text, _) => new TextBlock { Text = text });
window.TitleBarFrameLayer = "title";
window.TitleBarFrameLayerTemplate = template;
```

旧 `Window.cs` 允许直接转交资源字典中的对象，动态适配器代码最少。底层 `StyledProperty<IDataTemplate?>` 仍无法接受错误类型，普通应用编译时看不出约束。仅在需要保持原有 CLR 签名时采用。

**B · 三个模板统一为 `IDataTemplate?`，已选**

```csharp
window.TitleBarFrameLayer = "title";
window.TitleBarFrameLayerTemplate =
    new FuncDataTemplate<string>((text, _) => new TextBlock { Text = text });
window.TitleBarFrameLayerTemplate = null;
```

Avalonia 12.2.2 `src/Avalonia.Controls/ContentControl.cs` 的 `Content` 和 `ContentTemplate` 分别负责对象与模板。`WindowTheme.axaml` 三处最终绑定的也是 `ContentTemplate`。包装器与注册类型一致，错误赋值可在编译时发现。原先存为 `object` 的资源须先做类型检查。适合保留数据和模板分别绑定的使用方式。

**C · 应用构造装饰控件**

```csharp
window.TitleBarFrameLayer = new TextBlock { Text = "title" };
window.TitleBarFrameLayerTemplate = null;
```

Avalonia `src/Avalonia.Controls/Presenters/ContentPresenter.cs` 的 `CreateChild` 可直接呈现控件。固定装饰无需单独模板，但多个窗口要各自创建实例，数据变化也要自行绑定。若窗口只有单个固定装饰，调用端可直接选 C。通用 API 保留 B 的数据模板能力。

**验收。** 三个 CLR 属性写入、读取、清空及对应注册字段已验证。独立 AXAML 编译后分别从三处属性取模板并创建 `TextBlock`，文本按顺序为 window、title、content。未覆盖各系统原生边框。

### A12 展开请求区分主动取消和超时

树卸载时取消所有加载。业务仅对时限到期发出超时提示，迟到的旧数据不能阻塞同键重试。基线在无限时限下执行 `CancelAll()` 仍可返回 `TimedOut`。

**A · 分离令牌来源，等加载器主动退出，设计示例**

```csharp
var pending = loads.LoadOrJoinAsync("root", ReadChildrenAsync);
loads.CancelAll();
var end = await pending;
if (end.IsTimedOut) { ShowTimeout(); }
```

`AsyncSearchLoadCoordinator.ClassifyCancellation` 会检查主动取消代次，.NET `CancellationTokenSource.CreateLinkedTokenSource` 允许合并信号。保留原等待方式且退出后资源已清理，适合保证及时观察令牌的加载器。若加载器忽略取消，仍需等它返回，单靠合并令牌无法说明是哪一路先到。

**B · 先决定终态，再独立等待底层退出，已选**

```csharp
var pending = loads.LoadOrJoinAsync("root", ReadChildrenAsync);
loads.CancelAll();
if ((await pending).IsCancelled)
{
    var retry = await loads.LoadOrJoinAsync("root", ReadChildrenAsync);
    if (retry.IsSuccess) { Show(retry.Result); }
}
```

.NET `TaskCompletionSource<T>` 用于独立发布终态，`CancellationTokenSource.CancelAsync` 允许应用的回调在锁外执行。`AsyncExpandLoadCoordinator.Stop` 在同一个临界区移除键、释放计时器并确定结果，只有计时器会发出 `TimedOut`。适合界面卸载、换源与立即重试。代价是旧加载器不合作时可能仍在后台执行，加载器应消费令牌且不能直接写入界面。

**C · 对调用者抛出取消和超时异常，设计示例**

```csharp
var pending = loads.ReadAsync("root", ReadChildrenAsync);
loads.CancelAll();
try { Show(await pending); }
catch (OperationCanceledException) { }
catch (TimeoutException) { ShowTimeout(); }
```

.NET `Task.WaitAsync(TimeSpan, CancellationToken)` 可按异常区分等待终止原因，适合已有统一异常管道的应用。仅取消等待不会终止底层工作，调用端仍要处理加载器本身抛出的超时，与搜索协调器的结构化终态也不一致。若两个协调器统一转向异常模型才考虑 C。

**验收。** 同时取消响应令牌和忽略令牌的两个加载器都得到 `Cancelled`。设置 25 ms 时限后让加载器延迟返回，结果保持 `TimedOut`。主动取消后复用同键能读到新值。

### A13 同键的多个等待者独立取消

两个面板先后展开同一节点，读数据只能发起一次。其中一个面板退出，另一个仍能得到数据。基线加入方即使预先取消也会收到共享成功结果。

**A · 首次调用拥有共享令牌，原有行为**

```csharp
var a = loads.LoadOrJoinAsync("root", ReadChildrenAsync, first.Token);
var b = loads.LoadOrJoinAsync("root", ReadChildrenAsync, second.Token);
second.Cancel();
var results = await Task.WhenAll(a, b);
```

基线 `AsyncExpandLoadCoordinator.LoadOrJoinAsync` 直接返回同一任务，只有建立任务时的令牌进入 `RunAsync`。所有调用都受一个宿主管理时开销低，独立消费者则会受到先后顺序影响。

**B · 共享加载，独立等待，已选**

```csharp
var a = loads.LoadOrJoinAsync("root", ReadChildrenAsync, first.Token);
var b = loads.LoadOrJoinAsync("root", ReadChildrenAsync, second.Token);
first.Cancel();
if ((await a).IsCancelled && (await b) is { IsSuccess: true } result)
{
    Show(result.Result);
}
```

`ImageRequestCoordinator.WaitAsync` 已用 .NET `Task.WaitAsync(token)` 和移除等待者处理共享图像。展开协调器也在最后一人退出时才停止加载。无需暴露租约，代价是可取消的等待者有独立任务，不能依赖任务引用相同。只关心各自结果的控件适用。

**C · 调用者独立包装等待**

```csharp
var shared = loads.LoadOrJoinAsync("root", ReadChildrenAsync);
var a = shared.WaitAsync(first.Token);
var b = shared.WaitAsync(second.Token);
first.Cancel();
try { await a; } catch (OperationCanceledException) { }
if ((await b) is { IsSuccess: true } result) { Show(result.Result); }
```

.NET `Task.WaitAsync(CancellationToken)` 能取消包装任务，适合即使两个面板都退出仍需主动预取的缓存。它不负责撤销原任务，两个面板还得共享任务引用并处理两套取消信号。若加载必须填充独立缓存可改用 C。

**验收。** 100 轮交替撤销首次调用者和加入者，含大小写比较器、预取消、全部离开及重试。每轮仅调用一个原始加载器，独立等待结果和加载器令牌均符合约定。

### A14 让异步加载结果与终态一致

实现一个加载适配器，把非空文本传给界面，失败时给出原始异常。基线 `new AsyncLoadOutcome<string>()` 报告成功，但 `Result` 为空。

**A · 调用者使用对象初始化器，原有接口**

```csharp
var end = new AsyncLoadOutcome<string> { Status = AsyncLoadStatus.Success, Result = "ok" };
if (end.IsSuccess && end.Result is { } text) { Show(text); }
```

基线 `AsyncLoadOutcome.cs` 的三个 `init` 可独立写入，适合通用映射工具，但 `AsyncLoadStatus` 首项为 Success，遗漏字段也能构造矛盾状态。所有消费者都要重复防御。

**B · 限定工厂，已选**

```csharp
var end = AsyncLoadOutcome<string>.Successful("ok");
if (end.IsSuccess) { Show(end.Result); }
if (end.IsFaulted) { Report(end.Error); }
```

沿用已有 `Successful`、`Fault`、`Cancel`、`Timeout`、`Skip` 五个工厂，私有构造器和只读属性阻止非法组合。与 .NET `Task.FromException<T>` 要求异常一致，`MemberNotNullWhen` 让编译器按成功或失败分支推断非空。适合已用状态处理五种结局的调用端。原来的对象初始化器要改用工厂，自定义反序列化需按状态映射。

**C · 每种终态用独立类型，设计示例**

```csharp
LoadEnd<string> end = new Loaded<string>("ok");
switch (end)
{
    case Loaded<string> ok: Show(ok.Value); break;
    case Failed<string> failure: Report(failure.Error); break;
}
```

不同类型各自拥有对应载荷。Avalonia 12.2.2 `Selection/SelectionModelSelectionChangedEventArgs.cs` 以具体类型暴露强类型数据，C# 类型模式可分支访问。额外类型和迁移成本较高，常规继承层次也不能自动保证穷尽所有分支。只有各终态需要独立行为或多种专用载荷时才改选 C。

**验收。** 两个必填工厂拒绝 null，其他三个工厂标志正确。展开加载器返回 null 时产生故障，抛出业务异常时保留原始异常。非空分支无需 `!` 即可读取错误消息。

### A15 Upload 上传尝试的结果归属

**选择 B，已实施。** 表单有两份 `Ready` 附件，成功后才可提交。失败处理器可能立刻重试，操作者也可单独移除文件。三案都需要区分没开始、成功、失败和已取消，并让取消调用者令牌的等待方收到 `OperationCanceledException`。示例中的 `return false` 表示停止提交，未捕获的异常向调用方传播。

**A · 等待后检查文件，原有接口**

```csharp
var pending = upload.Files.Where(file => file.Status == UploadFileStatus.Ready).ToArray();
await upload.UploadAsync(ct);
foreach (var file in pending)
{
    if (file.Status != UploadFileStatus.Succeeded)
    {
        Log(file.Name, file.Status, file.Result);
        return false;
    }
}
return pending.Length > 0;
```

界面只需展示最新状态时，文件已有通知、进度和结果，直接绑定最省事。[Ant Design Upload 的 onSuccess、onError、onInternalChange](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/upload/Upload.tsx) 也面向持续变化的文件列表。提交表单还需要调用者复制候选文件，并自己还原未开始原因。旧版实测中，缺少传输服务和服务器拒绝均得到 `RanToCompletion`。失败回调立即重试成功后，同一文件只保留后一次成功结果。仅用文件标识无法区分这两次。

**B · 逐次返回可直接检查的结果，正式接口**

```csharp
var attempts = await upload.UploadAsync(ct);
foreach (var attempt in attempts)
{
    if (attempt.Status != UploadAttemptStatus.Succeeded)
    {
        Log(attempt.File.Name, attempt.Status, attempt.NotStartedReason, attempt.Result);
        return false;
    }
}
return attempts.Count > 0;
```

单项重载返回 `Task<UploadAttemptResult>`，批量重载返回 `Task<IReadOnlyList<UploadAttemptResult>>`。批量按调用时的 `Ready` 清单顺序返回，未开始的项也有位置。调度器在通知文件前保留当次传输结果。`File` 提供身份和实时状态，`Status`、`NotStartedReason` 和 `Result` 描述这一次请求，业务载荷保持引用。单项重试可直接使用 `await upload.UploadAsync(attempt.File, ct)`。

[.NET 10 Task.WhenAll](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.whenall?view=net-10.0) 为逐项任务按输入顺序汇合提供基础。AtomUI 的 `UploadScheduler.Finish` 负责本次结果归属，`Upload.StartUploadAsync` 在取消时按调度任务核对身份。两项并发、四文件的实测按队列顺序返回取消、失败、成功、取消，即使第三个先于第一个退出，第四个已移出列表。缺点是每项多一份结果，调用者仍须主动检查状态，裸 `await` 不保证成功。

**C · 要求全部成功，按批抛异常，设计示例**

```csharp
try
{
    var attempts = await upload.UploadAsync(ct);
    return attempts.Count > 0;
}
catch (UploadBatchException error)
{
    foreach (var attempt in error.Attempts)
    {
        Log(attempt.File.Name, attempt.Status, attempt.NotStartedReason, attempt.Result);
    }
    return false;
}
```

严格的全成全败提交可以减少调用方漏判。[.NET 10 HttpResponseMessage.EnsureSuccessStatusCode](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage.ensuresuccessstatuscode?view=net-10.0) 提供显式把失败状态转成异常的先例。这里还要定义包含完整顺序结果的异常，并把单项取消与调用者取消分开。临时适配实验中，两项分别抛错并交给 `Task.WhenAll`，直接等待只能捕获其中一个错误，组合任务中有两个。改成收齐结果后统一抛错，能保留一成功一失败及缺少传输服务的原因。部分成功属于常态时，调用方需要频繁捕获业务异常。

**改选条件及迁移。** 只展示实时状态且无需归属的页面可以继续忽略返回值，监管每次尝试或选择性重试时用 B。若产品要求任一失败都必须打断调用链，可在 B 上提供 C 的业务封装。原来保存无结果任务的调用仍可等待，使用旧二进制需重新编译。界面取消、移除、清空导致的取消读 `Cancelled`，调用者令牌取消仍按异常处理。未开始时的原因覆盖 `NotInList`、`Detached`、`MissingTransport`、`AlreadyInProgress`、`InvalidStatus`、`MissingSource`。实测还覆盖迟到结果、自动重试、重入操作、调度槽延迟释放和旧调用令牌取消时新重试仍可成功。

### A16 Upload 输入准入结果的获取方式

**选择 B，已实施。** 同一个控件的两个入口都能并发提交文件。每次调用都要拿到自己的接受清单和拒绝原因，选择器与拖放也要能统一观察。以下示例只汇报本次准入，传输仍由 `IsAutoUploadEnabled` 和传输服务配置决定。取消、批次故障与事件处理器异常向等待方传播。

**A · 订阅批次完成事件，原有接口**

```csharp
void Handle(object? sender, UploadBatchCompletedEventArgs e)
{
    if (e.Source == UploadSource.Programmatic)
    {
        Report(e.AcceptedFiles, e.RejectedItems);
    }
}
upload.BatchCompleted += Handle;
try
{
    await upload.AddFilesAsync(files, ct);
}
finally
{
    upload.BatchCompleted -= Handle;
}
```

全局统计只需一份订阅。[Ant Design Upload 的 mergedBeforeUpload、onBatchStart](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/upload/Upload.tsx) 展示了按批次处理文件、另行回报传输变化的路径。AtomUI 的 `BatchId` 到事件发生时才交给普通调用者，两个程序化调用的来源相同。临时对照中，两位按来源过滤的观察者都收到了同两份结果。要准确关联只能自行串行化、额外标记，或约束入口只有一个。

**B · 返回本次准入结果，共用一次通知，正式接口**

```csharp
var admission = await upload.AddFilesAsync(files, ct);
Report(admission.AcceptedFiles, admission.RejectedItems);
```

`AddFilesAsync` 返回 `Task<UploadAdmissionResult>`。全局观察者使用 `AdmissionCompleted`，事件类型为 `EventHandler<UploadAdmissionResult>`。正常完成时两处拿到同一对象。批次编号、输入来源、状态、失败原因、接受文件和拒绝项全部保留。两份只读清单保留成员，文件仍会继续变化。

[Avalonia 12.2.2 IStorageProvider](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/IStorageProvider.cs) 的文件和目录选择方法按调用返回集合。这里还必须覆盖拖放以及业务拒绝。`UploadInputPipeline.ExecuteAsync` 在清理后生成一次结果，通知完成后交给等待方。两个并发批次分别拿到各自的文件，事件与返回值引用相同。全部拒绝也可正常完成。程序化调用与全局通知同时使用时，应避免对同一批次重复提示。

**C · 由调用方给事件附加关联标记，设计示例**

```csharp
var marker = new object();
void Handle(object? sender, UploadAdmissionCompletedEventArgs e)
{
    if (ReferenceEquals(e.UserState, marker))
    {
        Report(e.AcceptedFiles, e.RejectedItems);
    }
}
upload.AdmissionCompleted += Handle;
try
{
    await upload.AddFilesAsync(files, userState: marker, cancellationToken: ct);
}
finally
{
    upload.AdmissionCompleted -= Handle;
}
```

[.NET WebClient.UploadFileAsync 的 userToken 重载](https://learn.microsoft.com/dotnet/api/system.net.webclient.uploadfileasync?view=net-10.0) 曾使用调用方标记关联完成通知，这里仅借鉴关联机制。临时适配器把两份结果连同两个对象标记发给两个订阅者，双方均只处理自己的结果。调用方能在任务完成前分配关联标识，适合把多阶段事件汇集到独立服务。代价是增加标记参数、维护订阅生命周期并处理误用，与既有 `BatchId` 存在两种身份。

**改选条件及迁移。** 若只做全局通知可保留 A 的使用方式并更换事件名和参数类型。只有需要在准入完成之前关联跨阶段事件时才值得引入 C。B 下现有 `SelectFilesAsync` 和 `SelectDirectoriesAsync` 保留原返回类型。`AddFilesAsync` 正常完成并不承诺传输成功，先检查 `RejectedItems`。批次取消或故障时先发出带 `Cancelled` 或 `Failed` 的事件，再传播异常。实测包含编译 AXAML、策略拒绝、保留拒绝项、清空、离树、重入提交、异常处理器以及自动上传尚未结束时就取得准入结果。

**验收边界。** 旧行为和新契约使用 .NET 10、Avalonia Headless 12.2.2、真实控件、内存文件和可控传输验证。C 案只验证适配器行为，没有引入对应公开入口。未向外部服务器发送文件，也未调用系统选择器。共享层沿用现有 `UploadSchedulerTests` 补充断言，保证成功和失败响应归属、未入队原因及取消结果不会被文件状态变化遮蔽，常驻测试数量不变。

### A17 子树勾选与批处理取消

**选择 B，已实施。** 权限树要整支勾选一个部门，再移除一个末级权限。普通操作须更新列表、节点、半选祖先和行，高级调用方还需要先拿到应移除的对象集合，自行决定何时提交列表。

**A · 先查容器，再调用三个分立方法，旧接口**

```csharp
var departmentRow = (TreeViewItem)tree.TreeContainerFromItem(department)!;
var leafRow = (TreeViewItem)tree.TreeContainerFromItem(leaf)!;
tree.CheckedSubTree(departmentRow);
tree.UnCheckedSubTree(leafRow);
tree.CheckedSubTree(departmentRow);
var affected = tree.DoUnCheckedSubTree(leafRow);
```

适合直接持有所有行的静态树。优点是支持单独取得受影响对象。旧版实测一父两子勾选产生三条增量，最后一种调用会将子项设为未选、父项设为半选，返回这两项，原表仍为三项、事件为零。缺点是 `Do` 没有表达列表责任，且 [Avalonia TreeContainerFromItem](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TreeView.cs#L265-L282) 只能检索已生成的容器，实测第 500 个根节点的查询返回空。

**B · 普通操作统一设置，分离调用者自行更新列表的操作，正式接口**

```csharp
tree.SetSubtreeChecked(department, true);
tree.SetSubtreeChecked(leaf, false);
tree.SetSubtreeChecked(department, true);
ISet<object> affected = tree.UncheckSubtreeWithoutUpdatingCheckedItems(leaf);
var retained = tree.CheckedItems.Cast<object>().Where(item => !affected.Contains(item));
tree.CheckedItems = new ObservableCollection<object>(retained);
```

`SetSubtreeChecked(object item, bool isChecked)` 接收数据或容器。普通操作同步通知，重复设置相同状态不会重复报告。严格模式处理目标子树，跳过向上回算。保留派生类在已实现行上的递归筛选能力和 Transfer 的数据筛选。高级入口只投射状态，返回按引用区分的未选及半选项。调用者承担下一次投射前同步列表的责任。此处批处理示例以新列表替换旧表，以便一次性表达最终成员。

`TreeView.CheckedState.cs` 使用同一套计划。实测六项全选时用行取消叶子，高级调用返回叶子和两级半选祖先，列表仍为六项，零成员事件。再用普通方法同步可完整报告三项移除。声明式行、数据模型、普通业务数据、禁用和严格模式均已覆盖。代价是无模型且未生成行时，控件只能读取 [ITreeDataTemplate.BindChildren](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Templates/ITreeDataTemplate.cs) 同步提供的子项，无法从无父链接的任意对象回推祖先。

**C · 只提供勾选集合增删，由应用计算批处理结果**

```csharp
tree.CheckedItems.Add(department);
tree.CheckedItems.Remove(leaf);
tree.CheckedItems.Add(department);
var affected = permissions.CalculateUncheckedBranch(leaf);
permissions.CommitCheckedItems(tree, affected);
```

适合应用已有业务权限计算器，仅在普通复选联动模式中委托树同步列表的场景。无需再提供操作方法。`TreeView.ApplyExternalCheckedItems` 仅在复选并且未开启 `IsCheckStrictly` 时递归，直接删除一项也无法表达“暂不改变集合”。实测外部可观察集合的二次写入需要延后。调用者若要求完整结果，必须在业务层再实现禁用、半选祖先和引用身份规则。

**迁移与改选条件。** `CheckedSubTree(row)` 和 `UnCheckedSubTree(row)` 分别换为 `SetSubtreeChecked(row, true)` 和 `SetSubtreeChecked(row, false)`。`DoUnCheckedSubTree(row)` 换为 `UncheckSubtreeWithoutUpdatingCheckedItems(row)`。内置 Transfer 也使用统一写入口。500 个根节点下，未生成行的三层模型无需展开即可完整勾选、滚入后正确投射。普通业务数据配标准树模板时，修复前仅纳入根项且滚入后未勾选，修复后纳入三项且正确显示。专用模板勾选再取消共六次临时绑定，同时最多一个，结束时零残留。若应用全面接管树关系和状态计算、控件只展示已算好的集合，再改选 C。

### A18 树路径的字典查找

**选择 B，已实施。** 缓存通过数组建立，状态恢复时从带重复分隔符的字符串读取同一路径。只有段数、顺序和文本都一致时才应命中。

**A · 保留实例身份，旧行为**

```csharp
var saved = new TreeNodePath(new[] { "北", "C" });
var expanded = new HashSet<TreeNodePath> { saved };
bool hit = expanded.Contains(new TreeNodePath("/北//C/"));
```

同一实例可以快速命中，适用于状态随节点对象一起销毁的树。[Flutter ObjectKey](https://github.com/flutter/flutter/blob/abaf9c523780a608bd46686fd5e53740a07077f8/packages/flutter/lib/src/widgets/framework.dart#L89-L107) 明确选择对象身份。旧 `TreeNodePath` 的记录比较涉及数组和只读视图引用，独立构造相同段序列的探针未命中，无法跨对象恢复。

**B · 逐段按序号比较，正式接口**

```csharp
var expanded = new HashSet<TreeNodePath> { new TreeNodePath(new[] { "北", "C" }) };
bool hit = expanded.Contains(new TreeNodePath("/北//C/"));
bool different = expanded.Contains(new TreeNodePath("北/c"));
```

`TreeNodePath.Equals` 按顺序比较只读段，`GetHashCode` 按相同顺序和 `StringComparer.Ordinal` 计算。[Flutter listEquals](https://github.com/flutter/flutter/blob/abaf9c523780a608bd46686fd5e53740a07077f8/packages/flutter/lib/src/foundation/collections.dart#L58-L75) 也依次检查长度和元素。查找成本随路径深度增长，但无需临时拼接。实测数组、字符串、`Append`、`WithSegment`、`GetParent`、空路径均能命中，大小写与顺序差异仍可区分。修改传入数组不改变已存的路径。

**C · 以规范字符串为缓存键**

```csharp
var saved = new TreeNodePath(new[] { "北", "C" });
var expanded = new HashSet<string>(StringComparer.Ordinal) { saved.ToString() };
bool hit = expanded.Contains(new TreeNodePath("/北//C/").ToString());
```

`TreeNodePath.ToString` 用 `/` 拼接，构造器禁止段内出现 `/`，探针验证重复分隔符经解析后产生同一文本。适合已按路径字符串持久化的存储层。使用方必须先规范化文本，每次查询都需拼接或保存额外文本。

**迁移与改选条件。** 内存集合可直接使用路径对象。依赖实例身份的少数集合应指定 `ReferenceEqualityComparer.Instance`。仅跨进程或文本协议边界优先使用 C。

### A19 穿梭框事件的两侧选择快照

使用者记录一次勾选，在下一次移除和翻页后仍能读取当时两侧的最终选择。外部构造事件参数后修改原列表也不能改动记录。

**A · 调用方复制可空列表，原有接口**

```csharp
transfer.SelectionChanged += (_, e) =>
    Record(e.SourceSelectedKeys?.ToArray() ?? [], e.TargetSelectedKeys?.ToArray() ?? []);
```

基线事件签名是 `IList<EntityKey>?`，控件发布的列表却拒绝 `Clear()`，公开构造器直接保留原列表。只做同步读取的应用迁移量最小，但每个保存记录的订阅者都要再次复制，还要分辨缺失和空。

**B · 非空只读快照，已选**

```csharp
transfer.SelectionChanged += (_, e) => Record(e.SourceSelectedKeys, e.TargetSelectedKeys);
var source = new List<EntityKey> { "one" };
var saved = new TransferSelectionChangedEventArgs(source, null);
source.Clear();
Record(saved.SourceSelectedKeys, saved.TargetSelectedKeys);
```

Avalonia 12.2.2 `SelectionModelSelectionChangedEventArgs.SelectedItems` 以 `IReadOnlyList` 约束使用者，是否为历史快照还取决于数据所有权。`AbstractTransfer.State.cs` 按次替换数组，`FromSnapshot` 用只读包装复用内部数组，公开构造器复制外部序列。适合保存记录或多方观察。需编辑数据的消费者要改写 `transfer.SelectedKeys`，或自行复制后编辑。

**C · 分侧报告增删量，设计示例**

```csharp
var source = new HashSet<EntityKey>();
var target = new HashSet<EntityKey>();
transfer.SelectionDelta += (_, e) =>
{
    source.ExceptWith(e.SourceRemoved);
    source.UnionWith(e.SourceAdded);
    target.ExceptWith(e.TargetRemoved);
    target.UnionWith(e.TargetAdded);
    Record(source.ToArray(), target.ToArray());
};
```

Avalonia `SelectionModelSelectionChangedEventArgs.SelectedIndexes` 和 `DeselectedIndexes` 说明如何分开报告变化。适合初始为空且能完整订阅的增量消费者，若中途接入则要额外初始化并重建顺序。只有完整快照的复制成本已成为瓶颈，且消费者以增量为主时才考虑 C。

**验收。** 外部列表清空后旧记录仍有一项，空侧计数为零。显式转回 `IList` 尝试清空被拒绝。真实目标面板移除后，旧事件两侧快照仍可独立读取。

**自定义面板反例。** 向自定义树面板的 `SelectedKeys[0]` 写入另一值，原先会改写已发布事件。树面板现在接收独立副本，复测历史事件仍为原值。

### A20 尺寸文本的无损往返

**选择 B，已实施。** 需要在区域设置改变后仍读回 `1e-100px`，还要让文本框校验能处理错误输入。所有方案都以保存一个很小的正像素尺寸为例。

**A · 只允许普通小数，旧解析器**

```csharp
var width = new Dimension(1e-100);
string text = width.ToString();
Dimension replay = Dimension.Parse(text);
```

常见短小数易读，旧代码可以直接处理 `12px`、`12`、`12%`。旧 `Dimension.TryParse(ReadOnlySpan<char>, ...)` 只扫描符号、数字和小数点，探针中 `ToString` 生成的指数形式随后抛出 `FormatException`。旧 XML 还允许任意字母后缀并将其解释为像素，不能可靠发现未换算的单位。

**B · 共享支持指数的解析器，正式接口**

```csharp
var width = new Dimension(1e-100);
string text = width.ToString();
bool restored = Dimension.TryParse(text, out var replay) && replay == width;
bool rejected = !Dimension.TryParse("12em", out _);
```

`ToString` 使用固定文化的 `R` 格式，`Parse`、`TryParse` 和 `ParseWidths` 共用解析逻辑。保留裸数字、大小写不敏感的 `px` 和 `%`。[Avalonia RelativeScalar](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/RelativeScalar.cs#L96-L111) 也先区分单位，再交给固定文化的数值解析器。实测在 `fr-FR` 下 25,094 组有限值按位往返，包含最大有限数、次正规数、负零与百分比。非法输入、越界百分比及指数溢出返回 `false`。样本覆盖边界和固定种子的随机值，并非穷举。

**C · 写入时强制固定小数位**

```csharp
var width = new Dimension(1e-100);
string text = width.Value.ToString("F20", CultureInfo.InvariantCulture) + "px";
Dimension replay = Dimension.Parse(text);
```

旧解析器可读取这种格式，适用于已经约定小数精度的报表。代价是格式化处必须知道单位和精度。`F20` 将该输入写成零，额外用 `double.Epsilon` 实测也读回零。提高固定精度会让常见值产生冗长文本。

**迁移与改选条件。** 以前依赖忽略字母后缀的文本须显式换算为像素。`Parse` 的非法文本统一抛出 `FormatException`，校验场景使用 `TryParse`。只有与不接受指数、精度上限已商定的旧系统交换数据时才在导出边界使用 C。

### A21 响应式数值的配置相等

**选择 B，已实施。** 同一份栅格配置从两份不同顺序的文本读回应命中缓存，省略 `xs` 与设置 `xs:0` 必须能区分。

**A · 依赖映射实例，旧行为**

```csharp
var a = ResponsiveInt.Parse("xs:0, md:2");
var b = ResponsiveInt.Parse("md:2, xs:0");
bool hit = a == b;
```

复制同一值时可复用内部字典引用，无需遍历。旧 `ResponsiveValueMap<T>` 自动相等比较涉及只读字典对象。探针中 `ResponsiveInt`、`ResponsiveDouble` 各自独立解析后都未命中。只适合按实例区分配置来源的私有缓存。

**B · 比较显式键值对，正式接口**

```csharp
var cache = new HashSet<ResponsiveInt> { ResponsiveInt.Parse("xs:0, md:2") };
bool reordered = cache.Contains(ResponsiveInt.Parse("md:2, xs:0"));
bool missing = cache.Contains(ResponsiveInt.Parse("md:2"));
```

`ResponsiveValueMap<T>.Equals` 先区分标量和映射，再比对键数、查找键及值。哈希按统一断点顺序写入键和值。[Flutter mapEquals](https://github.com/flutter/flutter/blob/abaf9c523780a608bd46686fd5e53740a07077f8/packages/flutter/lib/src/foundation/collections.dart#L91-L109) 也检查键是否存在并比较值。成本是至多七个断点的查找。实测整数和浮点各 200 组重排配置均命中且哈希相同，未配置、零标量和显式零映射区分成功。

**C · 比较所有断点的渲染结果**

```csharp
var a = ResponsiveInt.Parse("xs:0, md:2");
var b = ResponsiveInt.Parse("md:2");
bool same = Enum.GetValues<MediaBreakPoint>()
    .All(bp => a.Resolve(bp, 0) == b.Resolve(bp, 0));
```

适合固定默认值的单个布局快照。实测补零后所有断点都相同，将回退值换成 `5` 后，`xs` 立即不同。控件默认值一旦变化，基于结果的公共等值判断就会失效。

**迁移与改选条件。** 原入口和解析顺序均保留。若业务只比较某个具体布局，在调用处使用 `Resolve` 和该布局的实际回退值，采用 C。配置对象本身采用 B。

### A22 表单超大断点与旧布局兼容

**选择 B，已实施。** 水平表单的标签列在 `xxl` 取 `4*`、`xxxl` 取 `8*`。只有 `xxl` 设置的旧表单应继续沿用原值，动态复制配置也要保持规则。

**A · 始终共用 xxl，旧行为**

```xml
<atom:Form LabelColInfo="xxl:4*" WrapperColInfo="xxl:20*" />
```

对于宽屏布局完全相同的表单只需一组配置。原 `FormItem.cs` 将两个断点映射到 `ExtraExtraLarge`，实测加入 `xxxl:8*` 时 `MediaBreakGridLength.Parse` 抛出 `FormatException`。这种设计无法单独调整最大断点，而 [Ant Design 的响应式观察器](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/_util/responsiveObserver.ts#L7-L25) 已有两个独立阈值。

**B · 显式值独立，缺省跟随 xxl，正式接口**

```xml
<atom:Form LabelColInfo="xxl:4*, xxxl:8*" WrapperColInfo="xxl:20*, xxxl:16*">
    <atom:FormItem LabelText="账户"><atom:CheckBox Content="启用" /></atom:FormItem>
    <atom:FormItem LabelText="备注" LabelColInfo="xxl:7*" WrapperColInfo="xxl:17*">
        <atom:CheckBox Content="显示" />
    </atom:FormItem>
</atom:Form>
```

增加 `ExtraExtraExtraLarge`、七参数构造器和对应解析、消费分支。保留原标量与六参数构造器。通过可空字段记录是否显式指定，代价是两个当前宽度相同的配置可能因未来跟随行为不同而不相等。实测宽 760 的真实模板切换时，第一行两列由 127/633 变为 253/507，第二行仍为 222/538。反向切换和重新挂载也通过，显式 `Auto` 和零值独立生效。

**C · 创建时补齐七项，后续各项独立**

```csharp
var legacy = MediaBreakGridLength.Parse("xxl:4*");
var frozen = legacy with { ExtraExtraExtraLarge = legacy.ExtraExtraLarge };
var adjusted = frozen with { ExtraExtraLarge = GridLength.Parse("8*") };
```

适合导出逐断点固定的布局快照。实测显式补齐后修改 `xxl`，`xxxl` 保留原值。若构造器一开始就复制宽度，旧代码后续用 `with` 更新 `xxl` 时会无声改变兼容行为。

**迁移与改选条件。** 旧配置无需修改。需要独立宽度时显式提供 `xxxl`。仅在要求配置创建后固定全部断点值的导出流程中采用 C。

### A23 让穿梭框面板声明实际能力

同一控件要容纳普通树、只分页的源面板、只允许移除的目标面板。挂载和换页时下发完整页设置，替换目标后旧面板不能再删除新面板中的数据。

**A · 单一接口和能力标志，基线**

```csharp
if (view.IsSupportPagination)
{
    view.SetPageSize(20);
    view.SetPaginationEnabled(true);
}
target.ItemsRemoved += OnRemoved;
try { RunPanel(); }
finally { target.ItemsRemoved -= OnRemoved; }
```

集成方只引用一个接口，适合所有面板能力相近的产品。基线 `TransferTreeView.cs` 对永不触发的事件禁用 CS0067，`ITransferView` 的两个分页调用还需与支持标志同步，遗漏其中一项就会得到不完整的页设置。

**B · 两个独立可选接口，已选**

```csharp
if (view is IPagedTransferView pages) { pages.SetPagination(true, 20); }
if (target is IRemovableTransferView items)
{
    items.ItemsRemoved += OnRemoved;
    try { RunPanel(); }
    finally { items.ItemsRemoved -= OnRemoved; }
}
else { RunPanel(); }
```

示例展示宿主职责，使用现有 `ListTransfer` 时只需设置 `SourceView` 和 `TargetView`。类似 Avalonia `ContentPresenter.CreateChild` 探测 `IRecyclingDataTemplate` 才调用重用能力。`TransferItemDecorator` 交付完整分页设置，`AbstractTransfer.State.cs` 管理目标订阅。自定义面板要将原来的分页方法合并，按需声明对应接口。适合能力可独立组合的视图。

**C · 独立适配器，设计示例**

```csharp
transfer.SourceView = source;
transfer.TargetView = target;
transfer.SourcePager = new PagerAdapter(source);
transfer.TargetRemover = new RemovalAdapter(target);
transfer.PageSize = 20;
```

`TransferItemDecorator` 已将视图与宿主协调分开，Ant Design `components/transfer/index.tsx` 也通过定制渲染参数传递选择动作。外部适配器可为无法修改的第三方视图增加行为，但必须同步视图替换、适配器绑定和销毁。若主流消费场景变为封闭的第三方视图，再优先考虑 C。

**验收。** 自定义基础、只分页、只移除面板均已挂载。页大小从 2 变为 3，移除一次生效，替换后旧订阅数归零且旧事件无效。内置列表支持两种能力，树无需空事件。

### A24 尺寸的比例、乘积与商

**选择 B，已实施。** 先给 60 像素的面板分配一半宽度，再在其中分出一半，得到总宽的 25%。面板与原宽的比值应为数值 0.5。

**A · 对原始数值运算并保留单位，旧实现**

```csharp
var half = new Dimension(50, DimensionUnitType.Percentage);
var width = new Dimension(60);
var ratio = new Dimension(30) / width;
var nested = half * half;
var panel = half * width;
```

相同单位的原始数值可直接运算，旧调用无需拆包。实测商被标为像素，`50% * 50%` 计算出 2500 后抛出范围异常，单独计算 `50% * 60px` 又因单位不同抛出异常。仅适合把单位当作标签并自行约定缩放的历史数据处理。

**B · 按单位组合和约分，正式接口**

```csharp
var half = new Dimension(50, DimensionUnitType.Percentage);
var width = new Dimension(60);
Dimension panel = half * width;
Dimension nested = half * half;
double ratio = panel / width;
```

三个结果分别是 `30px`、`25%` 和 `0.5`。百分比与像素两种顺序均支持。尺寸除以数值保留单位，同单位尺寸相除返回无量纲数值。[Avalonia Size 的两种除法](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Size.cs#L121-L147) 同样区分求比例与标量缩放。实测最大有限值乘一半、负像素、零除数及混合单位均按约定处理。代价是原先依赖商保留单位的源码需要重写，已编译的消费方需要重新构建。

**C · 由调用者明确换算与取值**

```csharp
var half = new Dimension(50, DimensionUnitType.Percentage);
var width = new Dimension(60);
var panel = new Dimension(half.Resolve(width.Value));
var nested = new Dimension(half.Resolve(half.Value), DimensionUnitType.Percentage);
double ratio = panel.Value / width.Value;
```

`Dimension.Resolve` 可在知道基准时计算像素，适合对接外部布局。探针得到与 B 相同的三个结果。调用者须自行检查单位、除零、百分比范围并重新附加单位，原始 `double` 除法也不会替调用者拒绝零除数。

**迁移与改选条件。** 原 `Dimension r = a / b` 改为 `double r = a / b`。旧 `120d / width` 若含义是两个像素长度的比值，改用 `new Dimension(120) / width`。若确实需要按原值求倒数后再附加特定单位，应先判断 `width.Value != 0`，再明确构造 `new Dimension(120d / width.Value, width.UnitType)`。像素与像素相乘产生面积，可用 `width.Value * height.Value` 存入面积字段。旧的标量除尺寸写法经反向编译确认报 CS0019。两种尺寸单位不同或基准各异时优先用 C 统一基准。两个像素长度直接相乘、异单位直接相除抛出 `InvalidOperationException`，除数为零抛出 `DivideByZeroException`。

### A25 固定像素列与弹性列

**选择 B，已实施。** 表单左列使用运行时传入的 120 像素，右列按权重 1 取得剩余空间。需要保留现有数字形式和 AXAML。

**A · 格式化后按字符串解析，旧接口**

```csharp
double pixels = 120;
var left = new Col { Flex = GridColFlex.Parse(FormattableString.Invariant($"{pixels}px")) };
var right = new Col { Flex = 1 };
```

[Ant Design Col.parseFlex](https://github.com/ant-design/ant-design/blob/dfe2d557a8ef41699d10ccd12316f4dead7e1fc0/components/grid/col.tsx#L40-L54) 也把裸数字映射为权重、单位文本映射为固定基础长度。`Flex="120px"` 在 AXAML 中足够直接。在 C# 中，已知数值还要指定区域、拼接单位并重新解析。探针证实 `new GridColFlex(120)` 与固定宽度并不相等。

**B · 在原值类型上提供具名工厂，正式接口**

```csharp
double pixels = 120;
var left = new Col { Flex = GridColFlex.FromPixels(pixels) };
var right = new Col { Flex = 1 };
```

`GridColFlex.Parse` 的像素分支和工厂均得到 `Grow=0`、`Shrink=0`、`Basis=pixels`。只新增一个入口，原词法与转换器均保留。实测 480 宽的行得到 120/360，运行时改为固定 90 并将行宽缩至 320 后得到 90/230。`0px` 可与 `None` 区分。工厂沿用原验证路径，负值和非有限数抛出 `FormatException`，调用者仍须留意数值构造器表达的是权重。

**C · 为固定宽度和权重提供不同类型，设计示例**

```csharp
double pixels = 120;
var left = new Col { Flex = new FixedColumnWidth(pixels) };
var right = new Col { Flex = new FlexColumnWidth(1) };
```

[Flutter 表格列策略](https://github.com/flutter/flutter/blob/abaf9c523780a608bd46686fd5e53740a07077f8/packages/flutter/lib/src/rendering/table.dart#L136-L220) 分别提供固定与弹性列类型，适合还需要可替换的测量算法时使用。AtomUI 的 `Col.Flex` 现为值类型，若采纳这组示例接口，还要引入共同抽象或多组转换，定义与 `Auto`、`None` 及原绑定的协作规则。这里仅核实设计先例，未实现该候选。

**迁移与改选条件。** C# 中的动态像素文本改为工厂调用。已有 AXAML 与权重构造保持不变。若将来引入调用方自定义列测量策略，再考虑 C。

**本组验收边界。** 在 .NET SDK 11.0.100、`net10.0` 与 Avalonia 12.2.2 下，Core、Controls.Shared、Controls、Desktop、DataGrid 和 Performance 定向构建通过。原始十七个失败检查和三个换源回归均通过。外部独立程序集探针合计 25,672 次断言，包含边界、随机样本与编译型 AXAML 的实际布局检查。删除临时工程和专属产物后，`ThemeTokenValueParserTests` 11 项、`ResponsiveValueTests` 11 项、`DataGridViewportPlannerTests` 15 项通过。清理后的 Select、DataGrid、Drawer、Form、Grid、Skeleton、Splitter、TreeView 八组状态验证全部通过。DataGrid 远端虚拟滚动 10,000 次，最多物化 6 行、缓存 16 块、过期提交 0 次。

## 验收与留存

### 从失败到通过

| 范围 | 原因与可观察结果 | 修复后证据 |
| --- | --- | --- |
| A01、A11 | 启动和预览丢失回调，三个模板接受不受约束的 CLR 值 | Ant Design 普通与跟随系统、Shadcn 跟随系统三种启动路径均通过。独立 AXAML 实例化三个对应模板全部通过 |
| A02–A05、A18、A20–A22、A24、A25 | 零值、相等、尺寸文本、单位运算、响应式断点共 17 个旧失败检查，另有 Select 换源 3 项失败 | 临时验证 25,672 项通过，包含 25,094 次随机及边界往返检查。多区域格式、运行时布局与编译 AXAML 详见各项 |
| A06–A10、A17 | 弱父级契约、浅复制、重入写表、迟到展开、连线开关无画面变化及虚拟节点漏选 | Ant Design、PrimeNG、Shadcn 每种各 110 项临时断言。连线开关的差异像素依次为 122、140、140，恢复后均为 0 |
| A12–A14 | 取消原因混淆、加入者令牌被忽略、成功无结果 | 独立验证每次 445 项异步断言，包含 100 轮交错取消、重试和迟到返回。三种启动配置分别复跑，重复执行不累计为新覆盖 |
| A15、A16 | 旧接口的三条复现包括重试覆盖结果和准入归属不明 | 158 项行为断言、11 项方案对照。用内存传输控制顺序，无外部网络和系统对话框 |
| A19、A23 及 A02 消费端 | 非空键过滤丢弃空键，自定义树面板可改写历史选择 | 源侧第二项正确选中并可迁到目标侧，修改面板列表后历史事件值不变。替换面板后旧订阅计数为零 |

### 常驻用例取舍

- `AtomUI.Core.Tests/Theme/ThemeFollowSystemTests` 新增 1 项。保护启动、预备与深浅外观之间共用值快照。旧用例传入的是已经构造的明暗请求，编译和 API 对比无法发现委托被跳过、执行两次或预览改写状态。启动流程每次改动都可能影响首帧。在现有无头应用中初始化一次并检查值及调用次数，无截图和新夹具。
- `AtomUI.Controls.Shared.Tests/AsyncLoad/AsyncExpandLoadCoordinatorTests` 新增 2 项。旧用例仅证明相同键调用一次加载器，另一个取消用例针对搜索。两个新用例分别保护等待者所有权和主动取消后同键立即重试。二者均可能在签名、打包和顺利加载测试全绿时失败，影响所有复用展开协调器的控件。用受控任务推进，正常路径无定时等待，超时只防止故障时挂起。
- `UploadSchedulerTests` 在原用例内补响应归属、取消和未开始原因断言，数量不变。上述三项新增契约随所属内核模块和全局测试执行。具体控件、窗口和各方案实验均在会话临时工程中完成，已清理对应源码、构建产物和视觉采样。

### 适用边界

- 外部集合通知引起的联动写表可能推迟一轮 UI 调度。无已实现行的普通业务对象只能读取模板同步给出的子项。完整祖先联动需要父链接。
- 取消等待允许重试，无法强制退出忽略令牌的业务代码。上传准入完成与文件传输完成是两个阶段。
- 变更包含源代码及二进制不兼容项。应用和扩展包需一起重新编译，特别留意树节点实现、面板接口、上传事件、尺寸运算和自定义主题管理器。

### 最终验证

在 `release/6.0` 原工作区执行，未创建新分支或提交。模块构建按依赖顺序进行，使用本地已构建的依赖。

- `net8.0` 和 `net11.0` 的 Release 各构建 Core、Controls.Shared、Controls、Desktop.Controls、Desktop.Controls.DataGrid 五个项目。10 次构建均为零警告、零错误。
- 清场后 `net10.0` Debug 复建这五个项目、AtomUIGallery 和四个相关测试项目，10 次构建均为零警告、零错误。
- 精确过滤的五组 `dotnet test` 共 504 项，失败 0，跳过 0。测试项目均用 `-f net10.0 --no-build --no-restore` 执行。下表按类或命名空间匹配，分组之间没有重复计数。

| 测试项目 | FullyQualifiedName 过滤范围 | 通过 |
| --- | --- | ---: |
| AtomUI.Core.Tests | ThemeFollowSystemTests、ThemeSelection、ThemeTokenValueParserTests、CompiledThemeCatalogResolverTests、ThemeStartupTests、StartupContractTests | 55 |
| AtomUI.Controls.Shared.Tests | AsyncLoad、Upload、MediaQuery | 48 |
| AtomUI.Desktop.Controls.DataGrid.Tests | DataGridViewportPlannerTests | 15 |
| AtomUIGallery.Tests | GalleryLocalizationTests、GalleryCatalogCoverageTests、GeneratedStartupQueryTests | 7 |
| AtomUI.Generator.Tests | ThemeAssets.MigratedFamilyAnalyzerGateTests | 379 |

`AtomUI.Performance` 定向状态验证覆盖 DataGrid、Drawer、Form、Grid、Select、Skeleton、Splitter、TreeView、Transfer。
清场后复验 TreeView 和 Transfer。重复运行不另计组数。`git diff --check`、注释检查和本地测试准入均通过。
新增文件通过临时 Git 索引一并检查，实际暂存区保留原状。
