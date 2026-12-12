# ListView 集合项类型的 Browser 裁剪修复

## 基线与影响

以 NuGet 正式包 AtomUI 6.3.5、Avalonia.Browser 12.2.1、SDK 11.0.100 和非多线程 `net10.0-browser` Release 发布构造验证视图。开启 `TrimmerSingleWarn=false` 后，`AtomUI.Controls.Shared` 的 `IL2104` 展开为 `ListCollectionView.ItemType` 调用 `SourceCollection.GetType().GetInterfaces()` 的一条 `IL2075`。

Chromium 中使用生成式数据描述的 ListView 按 Rank 排序为 10、20、30，空 `ObservableCollection<ProbeRow>` 的 `CanAddNew` 为 true，新增、提交后源和实际 ListView 均显示首行。继承该集合的自定义类型也能新增。未提供生成工厂的空列表在该裁剪制品中 `CanAddNew` 为 false。已测基线表现说明告警来自项类型发现的元数据要求，这些受支持的样本在基线中已经可用。

旧版 `GetItemType` 已经枚举集合接口，并在该方法上局部抑制了 `IL2075`。提交 `ee66e18d4` 重写集合视图后，原来的反射要求重新出现在发布诊断中。

另用未注册的行模型做单变量对照。裁剪后的 IL 中，只有反射引用的无参构造和排序属性 getter 都已消失。只保留构造函数能让 `CanAddNew` 从 false 变为 true，接口枚举警告仍存在。按属性名排序时，缺少 getter 的样本保持了输入顺序 2、1，编译器也报告 `ATOMUIAOT001`。给同一个模型加上 `[GenerateDataMemberAccessors]` 后，首行提交成功，排序得到 1、2。集合项类型解析和行成员保留分属两个契约，裁剪应用应为需要的成员与工厂生成或注册描述器。

## 修复与回验

已知封闭集合从自身或基类的类型签名取得元素类型。其余引用类型集合从绑定后的枚举器方法签名取得 `IEnumerator<T>` 中的 `T`，读取签名时无需枚举数据源。注册描述器使用不变集合接口匹配，值类型也可直接匹配 `IEnumerable<T>`。缺少声明类型时，沿用当前记录的类型作为回退。项类型推断因此移除了对源集合反射枚举接口的依赖。

| 验证 | 结果 |
| --- | --- |
| 库分析器 | `dotnet build src/AtomUI.Controls.Shared/AtomUI.Controls.Shared.csproj -c Release -p:EnableTrimAnalyzer=true -p:EnableAotAnalyzer=true -p:EnableSingleFileAnalyzer=true` 覆盖 net8.0、net10.0 和 net11.0，0 警告，0 错误。 |
| 共享数据行为 | 复用同一批 16 项检查，单线程 Browser 和 macOS arm64 NativeAOT 各通过 16 项。覆盖空列表、取消和提交、路径和自定义比较器、首条为派生类型的列表、单次枚举源、接口数组、自定义引用类型与值类型集合。仅实现非泛型 `IList` 和 `IEnumerable<Row>` 的自定义空集合也能新增首行。 |
| Browser 裁剪发布 | 用最终源码生成的 Shared 程序集替换本地测试包后按相同配置发布。展开诊断未报告 IL 裁剪警告。 |
| Chromium | `Trimmed=True`。集合视图和实际 ListView 的排序均为 10、20、30。空 `ObservableCollection` 新增提交后，源与 ListView 各有一行且保留同一对象。继承集合、直接实现 `IEnumerable<T>` 的引用和值类型集合、`AvaloniaList` 均成功新增首行。未提供工厂的空列表仍报告不可新增。 |
| 清理后的定向单测 | `AtomUI.Controls.Shared.Tests` Release net10.0，仅执行 `ListCollectionViewEntryProjectionTests` 与 `GenerateDataMemberAccessorsTests`，25 项通过。 |

Browser 探针只用于本次验收。临时测试源码、包、发布目录和日志均已清理。复用现有内核测试，常驻测试集合无新增。
