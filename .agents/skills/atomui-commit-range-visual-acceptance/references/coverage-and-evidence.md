# 变动覆盖、问题统计与根因方案

## 从文件清单到可执行场景

先看两个提交的树差异，再按行为分组。`collect_changes.py` 保留新旧路径、Git 状态和二进制标志，输出 `change-N` 标识。标识只属于本次清单。沿修改点查模板、Token、选项源、平台宿主及公开消费者；共享控制逻辑的直接消费者各有可追踪的证据。

导出源码时，可用 `git archive --format=tar --output=ARCHIVE.tar COMMIT_SHA`，再将这个文件解包到该版本的临时目录。采用文件过渡便于在 PowerShell 中保留原始归档字节。清单的二进制标志来自 Git 的差异统计；支持 `GIT_ATTR_SOURCE` 的 Git 使用目标提交中的属性规则。遇到重命名、属性或资源加载方式变动时，同时检查新旧文件和引用关系。

| 变动 | 验收方式 |
| --- | --- |
| 控件布局、模板、资源和绘制 | 临时实窗 Demo。按改动涉及的尺寸、内容、明暗、设计语言、RTL、缩放与运行时切换选择场景。 |
| 焦点、键盘、指针、滚动、弹层 | 用框架输入到达真实命中路径，同时记录显示位置、内容、控件状态和取消或关闭后的行为。 |
| 本地化、图标、二进制资产、示例 | 检查加载路径、资源完整性，并实测受影响的文本、主题及状态。生成文件可在核对生成源和内容后合并取证。 |
| 生成 API、MSBuild、裁剪、NativeAOT、原生窗口 | 用实际编译、生成或发布产物验证契约。输入、构件和运行时均绑定提交。标题栏、DPI、实时缩放等平台契约按适用系统取证。 |
| 纯文档和流程 | 核对内容、链接和机器可读取的契约。只影响一个平台的实现应逐平台说明适用范围。 |

对关键用例保留触发数据和预期，比如 `Height=22`、`FontSize=12`、`HHH`、已有的水平滚动能力和开合方式。先证明 Demo 挂载且加载了有效数据，再对画面下结论。以真实 `IsDropDownOpen`、命中节点、焦点、可见性、Extent/Viewport、滚动偏移、有效命令可用性及当前主题等状态佐证。测试定位到目标控件的子部件和实测物理像素范围，保留校准后才产生的截图。

## 易误判的样本

- **ComboBox 遮挡**：同字体参照的字形宽度为 48 px，控件内为 38–39 px。结合视口、内容高度和灰色部件的实际位置，定位到专用单行编辑器继承竖向 Auto 滚动条。修复所属的滚动策略，保留输入的尺寸、内容、光标和水平滚动。增加无溢出及恰好溢出的相邻场景。
- **RTL 区域**：取完整局部矩形的变换包围盒，校验镜像方向与裁剪。在正确文字区域配合同字体参考重算，把取样工具的错误与控件偏移分别记录。客户区与原生帧的比例经过标记校准后才用于边界计算。
- **OTP 细笔画和有色背景**：用同字体、字号与字重的独立字形参考，按实际子部件背景合成颜色，核对真实笔画完整性。先保留原始告警，再记录复算与关键帧。固定产品判据，原始阈值和最终结论均可追溯。

## 结果清单

在同一份清单里记录每个场景的基线和目标操作、预期、实际结果、状态证据、截图区域或非视觉检查命令。建议按下列 JSON 字段记录。`details` 是可读的 A/B 结论或排除理由，`evidence` 是可复查的文件、命令输出或原生取证说明。跨平台共用的纯静态事实用 `shared`；涉及运行时的记录注明实际平台。同一 `change` 可以由多个场景共同覆盖。

```json
{
  "base": "清单里的完整基线 SHA",
  "target": "清单里的完整目标 SHA",
  "platforms": ["linux", "macos", "windows"],
  "cases": [
    {
      "id": "combobox-compact-linux",
      "platform": "linux",
      "method": "visual",
      "changes": ["change-1"],
      "status": "failed",
      "details": "22 DIP 编辑框现出竖向滚动条，末尾文字被覆盖",
      "evidence": "Wayland 校准、两端 PNG 的字形边界、Extent 和 Viewport",
      "issue": "combobox-vertical-scroll-policy"
    }
  ],
  "issues": [
    {
      "id": "combobox-vertical-scroll-policy",
      "title": "紧凑可编辑 ComboBox 出现遮挡文字的竖向滚动条",
      "classification": "regression",
      "cause_status": "confirmed",
      "owner": "单行 ComboBox 编辑器主题",
      "root_cause": "紧凑视口继承竖向 Auto 滚动条策略",
      "fix": "按单行编辑契约设置竖向滚动策略，保留水平滚动与空文本光标",
      "retest": "22/24 DIP、长文本光标可见，以及亮暗状态下尾字符完整"
    }
  ]
}
```

- `platform` 为 `linux`、`macos`、`windows` 或 `shared`。记录 Linux 下的 Wayland、X11 或 XWayland 等实际后端，以及每个平台的版本、主题和缩放。一个平台的场景在不同后端重复时使用不同 `id`。
- `method` 为 `visual`、`behavior`、`build`、`package`、`static` 或 `platform`。`shared` 用于与平台无关的 `static` 证据和通用范围说明。每个纳入范围的平台与变动组合都需要能对应到场景或适用性说明。即使共享静态检查通过，也要保留该变动需要的原生运行时场景。
- `status` 为 `pass`、`failed`、`blocked`、`uncertain`、`not-run`、`not-applicable` 或 `out-of-scope`。`pass`、`failed` 需要实测证据；`failed` 关联问题 ID。环境故障、无效取样和无法访问的证据用 `blocked` 或 `uncertain`。用户排除的范围注明授权，不适用时给出平台或契约理由。
- 问题按根因聚合，保留有问题的每条场景。`classification` 为 `regression`、`preexisting` 或 `unknown`。根因确认后填写 `owner`、`root_cause`、`fix` 和 `retest`。原因仍未确定时用 `cause_status: pending` 与 `investigation` 记录下一项能分辨假设的验证。这个状态保留确认失败，也保留根因待验证的事实。

```text
python .agents/skills/atomui-commit-range-visual-acceptance/scripts/summarize_evidence.py inventory.json assessment.json
```

该脚本核对提交身份、场景引用和平台与文件的覆盖，统计问题与场景，并输出结论。有共同根因的多条失败场景引用同一问题 ID，汇总列出这些场景和平台。`result` 为 `passed`、`passed_in_scope`、`failed`、`incomplete` 或 `no_changes`；确认失败返回 1，验收未完成或记录无效返回 2。报告注明来源、运行次数和原始断言数量。脚本汇总的是场景，证据本身、适用性与行为覆盖由执行者判断，最终提供人可读的表格。

## 根因方案的交付

每个确认问题按「触发条件 → A/B 证据 → 责任代码和契约 → 状态或几何来源 → 修复方案 → 复验」组织。分别检查输入命中的树、内容尺寸的计算链、绑定优先级和模板或合成器的生命周期，找出最早产生错误的数据或状态。若多个控件走共享入口，用能验证同源路径的用例证明修复范围。

修复方案要保留用户原来的操作、尺寸和行为。把只改变当前示例、屏蔽异常、延后刷新、强制重排或放宽像素阈值的结果保留为定位实验；源头方案应修正产生错误值的绑定、模板、算法或状态模型。只有任务同时授权修复时才修改产品代码，并用同一有效断言证明前后变化。最终表格保留原始版本结论和修复后的独立复验结论。
