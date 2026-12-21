# API Breaks v1 · 最小清单与校验样例

[返回主方案](2026-12-20-api-breaks-manifest-design.md)

以下样例只选取 `6.3.5 → 6.4.0-preview.1` 的两个真实迁移场景。它展示完整的文件结构，不代表该版本的全部变化。文件名示意为 `6.4.0-preview.1-api-breaks.json`。

## 1. 客户实际读取的数据

```json
{
  "schema": 1,
  "target": "6.4.0-preview.1",
  "baselines": {
    "6.3.5": {
      "input-clear": {
        "rename": {
          "P:AtomUI.Controls.AbstractTextInput.IsAllowClear": "IsClearButtonEnabled",
          "F:AtomUI.Controls.AbstractTextInput.IsAllowClearProperty": "IsClearButtonEnabledProperty"
        }
      },
      "upload-admission": {
        "review": {
          "T:AtomUI.Desktop.Controls.Upload": null,
          "E:AtomUI.Desktop.Controls.Upload.BatchCompleted": "E:AtomUI.Desktop.Controls.Upload.AdmissionCompleted",
          "T:AtomUI.Desktop.Controls.UploadBatchCompletedEventArgs": "T:AtomUI.Desktop.Controls.UploadAdmissionResult"
        },
        "verify": ["admission", "uploadFailed", "uploadSucceeded"]
      }
    }
  }
}
```

**输入框。** `P:` 表示属性，`F:` 表示字段。目标短名沿用原成员的声明类型和种类。将 `TextBox.IsAllowClearProperty` 解析到基类后才能改名，`Rate.IsAllowClear` 解析到另一个声明，必须保留。AXAML 只改属性名，保持原绑定与 Setter 优先级。涉及绑定时自动验证绑定，无需写入 `verify`。

**上传。** `E:` 表示事件，`T:` 表示类型。`Upload` 的值为 `null`，即使客户只调用方法、未订阅旧事件，也要检查该类型的使用。完整目标符号帮助追踪跨版迁移，不授权机械替换。假设订单要求附件上传成功，准入时和传输失败时都不能提交，上传成功后才能提交。仅展示文件列表的页面按实际职责判断，无法证明检查不适用时保留待验证状态。

| 规则 | 发布侧证据，客户清单不重复携带 |
| --- | --- |
| `input-clear` | [属性与字段](../../releases/6.4.0-preview.1-api/controls-api-abstract-spin.md)对应字段、getter、setter 三组诊断。[输入框](../../../src/AtomUI.Desktop.Controls/Input/TextBox.cs)与[评分控件](../../../src/AtomUI.Controls/Rate/AbstractRate.cs)说明同名例外。[迁移指南](../../releases/6.4.0-preview.1-api-changes.zh-CN.md#input) |
| `upload-admission` | [目标版声明](../../releases/6.4.0-preview.1-api/desktop-controls-api-upload.md)对应旧事件的添加与移除、旧参数类型、两个上传重载和一个加入文件方法，共六组诊断。[过渡事件](../../releases/6.3.5-api-changes.zh-CN.md#upload)与[上传行为](../../releases/6.4.0-preview.1-api-changes.zh-CN.md#upload)另由迁移指南说明 |

样例 ID 用于新契约。回放版的双语指南沿用 `input`、`upload` 原锚点，并补充规则 ID 作为对应锚点。

## 2. 结构校验

下面的 [JSON Schema 2020-12](https://json-schema.org/draft/2020-12) 由工具按版本共享，不嵌入每份清单。只校验结构。解析器必须在构造字典之前拒绝重复键。

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "type": "object", "additionalProperties": false,
  "required": ["schema", "target", "baselines"],
  "properties": {
    "schema": {"const": 1},
    "target": {"$ref": "#/$defs/version"},
    "baselines": {
      "type": "object", "minProperties": 1,
      "propertyNames": {"$ref": "#/$defs/version"},
      "additionalProperties": {
        "type": "object", "propertyNames": {"$ref": "#/$defs/id"},
        "additionalProperties": {"$ref": "#/$defs/rule"}
      }
    }
  },
  "$defs": {
    "version": {"type": "string", "pattern": "^[0-9]+\\.[0-9]+\\.[0-9]+(-[0-9A-Za-z.-]+)?$"},
    "id": {"type": "string", "pattern": "^[a-z][a-z0-9]*(-[a-z0-9]+)*$"},
    "symbol": {"type": "string", "pattern": "^[TPEFM]:\\S+$"},
    "list": {
      "type": "array", "minItems": 1, "uniqueItems": true,
      "items": {"type": "string", "minLength": 1}
    },
    "rule": {
      "type": "object", "additionalProperties": false,
      "oneOf": [{"required": ["rename"]}, {"required": ["review"]}, {"required": ["package"]}],
      "properties": {
        "rename": {
          "type": "object", "minProperties": 1,
          "propertyNames": {"type": "string", "pattern": "^[PF]:\\S+$"},
          "additionalProperties": {"type": "string", "pattern": "^[A-Za-z_][A-Za-z0-9_]*$"}
        },
        "review": {
          "type": "object", "minProperties": 1, "propertyNames": {"$ref": "#/$defs/symbol"},
          "additionalProperties": {"anyOf": [{"$ref": "#/$defs/symbol"}, {"type": "null"}]}
        },
        "package": {"type": "string", "pattern": "^[A-Za-z0-9][A-Za-z0-9_.-]*$"},
        "tfms": {"$ref": "#/$defs/list"},
        "verify": {"$ref": "#/$defs/list"}
      }
    }
  }
}
```

还需做四项语义检查。

1. 用 NuGet 版本规则检查合法性、规范形式与路径，拒绝等价重复基线、错误目标、断链和环路。存在某个基线的空对象表示已比较且无已知破坏，缺少这个键表示没有比较证据。
2. 结合新旧包实际元数据核对符号身份、重载与作用域，检查 `tfms` 是旧包适用资产的真子集。不同规则不能对相同命中给出冲突目标。
3. `rename` 只有在同类型、同种类、名称不同、签名与行为等价、无冲突时生效。旧用法存在歧义时转为待核实，禁止把 `review` 值当成自动替换表。
4. 对照受信验证能力检查 `verify`，拒绝把未知检查名解释为命令。只有应用到具体用法的验证证据齐全时才可标为通过。通用还原、构建、命中位置复查和已触发的绑定验证不能通过省略字段关闭。

## 3. 本次设计验证

| 检查 | 结果 |
| --- | --- |
| 相同两个条目的紧凑 JSON | 旧版对象数组 1,525 字节，新版规则字典 532 字节，减少 65.1%。新版包含整个文件头共 594 字节 |
| 语义回放 | 可还原 4 组旧新符号对应关系及 1 个仅检查用法的类型。对绑定和上传场景，展开通用检查后的验证要求与原样例一致 |
| 发布证据 | 在本地逐包日志中核对上述 9 组诊断，每组覆盖 3 个目标框架，共 27 条记录 |
| 结构负例 | 拒绝 18 种无效结构和 2 种重复键输入。空变更、部分框架、整包复核及多个基线的合法样例通过 |

体积以 UTF-8、无 BOM、去除排版空白的序列化结果计算。样本只代表这两个场景。完整实现见[使用说明](../../../scripts/verification/api-breaks/README.md)与[正式回放结果](2026-12-20-api-breaks-manifest-design.md#replay)。
