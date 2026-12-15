# 定向生命周期与视觉检查

分析时先检查目标控件、所属模板、相关 owner 和共享路径。写代码前列出获取点、真实持有者、
释放或失效事件、重挂行为和验证方法。改后检查对应差异，包含新增文件。发现共享根因时才扩大到同类实现。

## 检查获取与释放两端

下例从 Button 目录找线索，实际使用时替换为本次路径，按需加入关联模板与共享代码。
查看完整调用链，特别是提前返回、重复调用、异步中断和未附加就被替换的情况。

```sh
git diff HEAD -- src/AtomUI.Desktop.Controls/Buttons
rg -n -g '*.cs' -g '*.axaml' \
  'Ensure[A-Z]|Clear[A-Z]|\+=|-=|Subscribe\(|Bind\(|Dispose\(|SetTemplatedParent\(|Children\.(Add|Insert|Remove|Clear)|Capture\(|DispatcherTimer|DynamicResource|Transitions' \
  src/AtomUI.Desktop.Controls/Buttons
```

| 获取或持有 | 验证释放和再次进入 |
| --- | --- |
| `OnApplyTemplate` 获取的 PART、事件和绑定 | 重套前解除旧关系，卸载时解除跨寿命关系。重挂可能复用模板，确认恢复一次且没有重复订阅 |
| 可替换对象、手工创建的绑定或订阅 | 替换前释放旧对象的关联。复用已有生命周期容器，验证旧源不再影响新目标 |
| 延迟创建的子项 | `Ensure` 与相应清理成对。手工建立的 `SetTemplatedParent(this)` 配对 `SetTemplatedParent(null)`，从对应父集合移除 |
| 窗口、全局事件、计时器、异步任务 | 停止、取消、退订并释放持有的引用。验证卸载后回调不能写入旧控件 |
| 指针捕获、Popup、覆盖层 | 在完成、取消、捕获丢失、关闭和宿主卸载等适用路径验证状态复位，不能抢回已转移的捕获 |
| 容器、缓存和非 Visual 资源宿主 | 回收、换 owner、主题切换或失效时验证旧引用和资源解绑。缓存应有容量或明确失效条件 |
| 动效和过渡抑制作用域 | 初始状态提交后恢复，替换、卸载和容器清理时重置。保留用户最新绑定和过渡集合 |

涉及非 Visual 的 DynamicResource、Token 绑定、容器和跨 owner 订阅时，按
[资源生命周期技能](../../atomui-resource-lifecycle/SKILL.md) 检查资源宿主与对象存活。
搜索结果只是线索。只报告异常、配对位置和验证结果，不粘贴全仓输出。

## 验收

- 复用已有 `Regression.md`、状态检查和真实多步操作。缺少覆盖时按
  [临时测试规则](../../../../docs/engineering/development/test-value-and-lifecycle.md) 补最小场景，验收后清理。
  不强制为每个控件新建矩阵、`StateVerification.cs` 或工程。
- 针对改动重复执行挂载、卸载、重挂，相关时验证开关再开、重套模板、替换源和容器复用。
  检查旧源不再通知、新源只通知一次。必要时用弱引用在去掉测试自身强引用后确认可回收。
  复现资源绑定时保留真实 XAML 锚点。RSS 和搜索命中数不能证明无泄漏。
- 可复用 [控件存活检查](../../../../tools/performances/AtomUI.ControlBaseline/Program.cs) 的
  `--mode atomui --filter Button --count 20 --leak`。用 `--json` 指定本次临时输出路径，逐项检查
  `error`、`alive` 和实际类型。进程退出成功仍可能有测量错误或存活对象。
  页面用 [页面探针](../../../../tools/performances/AtomUI.GalleryPerformance/GalleryAuditProbe.cs)
  的 `--audit --audit-showcases button --leak-check 5`。替换示例键，核对两侧覆盖和回收后的存活数。
  无新泄漏才可保留。基线已有存活须说明持有者或单列未决问题。怀疑探针失效时用 `--leak-selftest` 验证控件探针。
- 按 [视觉与泄漏守卫](../../../../tools/performances/README.md#性能改动的视觉与泄漏守卫) 选择相关状态做同环境前后对照。
  验证稳定状态、交互中间态、样式命中和受影响主题。单独解释绘制差异、平台边界与未验项。
  禁用动效的快照只能验证静态结果，不能代替原始动画或命中测试。
