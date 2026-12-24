# 6.4.0-preview.2 紧凑控件修复日志

2026-12-22 · 修复前基线 `1cc9b5c2f` · Ubuntu GNOME 原生 Wayland · Avalonia 12.2.2 · .NET 10

## 实际修改

| 问题 | 根因与修复 | 原条件复验 |
| --- | --- | --- |
| 可编辑 ComboBox 的竖滚动条盖住文字 | 在 22 DIP 高度时，单行编辑器继承竖向滚动条的 Auto 默认值。正文高 20.4 DIP，视口高 19.8 DIP，滚动条滑块覆盖第三个字符。专用编辑器主题禁用竖滚动，保留长文字的水平滚动和 [#574](https://github.com/AtomUI/AtomUI/issues/574) 要求的空文本光标宽度。 | 修复后正文与视口均为 19.8 DIP，竖滚动条不可见。原来宽 38–39 px 的 `HHH` 恢复到 48 px。长文本移到末尾有水平位移，清空后光标仍有可用宽度。 |
| ComboBox 替换模板后点击主体无法展开 | 主体命中限定于内置装饰框。只声明 `PART_Popup` 的替换模板没有该框。内置主题继续使用其装饰框，替换模板回退到 ComboBox 自身的视觉范围，并作为弹层遮罩的输入直通区域。 | 同一个替换模板从点击无效恢复为打开与关闭。指针移出后释放保持打开。弹层内容与模板内独立按钮保留各自点击行为。 |
| 24 DIP FormItem 中 22 DIP 输入框偏上 | 没有可见标签时，内容仍在按期望高度排列的行顶部。无标签的内容行改用剩余高度。内容区分配主输入、帮助/校验与 Extra 三行，主输入在自身区域内居中。可见标签仍沿用自动行高。 | 输入框从内容区 y=0 移到 y=1.2 DIP，内容框从 22.2 扩到 24 DIP。PrimeNG RTL 和 Shadcn 浅色的字形与同字体居中参考一致。另验证横排和竖排标签、帮助文本及 Extra 顺序。 |
| Select 多选标签在受限高度下偏下 | 标签高度原先只考虑 Height，忽略 MaxHeight。Select、TreeSelect、Cascader 统一按 Height 与 MaxHeight 的有效上限计算。标签文字的默认行高按标签内容高度和有效内边距约束。 | MaxHeight=22 时，标签由 22.2 降到 20.4 DIP；非对称 Padding 的 24 DIP 场景标签布局槽保持 16.2 DIP，文字行高按条件约束为 16 DIP。两组相对同字体参考的纵向差分别为 1 px 和 0 px。TreeSelect、Cascader 的已选标签通过同一 MaxHeight 状态检查。 |

## 复核此前的像素告警

- PrimeNG 亮色 RTL 的 LineEdit 附加项和 AutoCompleteTextArea 与同字体同字号的参考比对，纵向差分别为 0 和 1 px。以整控件或背景跨度作为字形取样区域会混入其它部件，复验采用文字部件的有效区域。
- 六组 Segmented 字形相对参考的纵向差在 1 px 内，使用选中项自身背景重新取样后字形完整。
- OTP 细竖笔画的通道覆盖不同。核对原生帧中的连续笔画，六组数字与各自参考的顶部和底部物理像素行相同。
- 复验使用同一窗口原生帧，0 px 同态差、移动标记 1 DIP 产生 288 px 差异、复位 0 px。三种设计的明暗场景采集 6 帧，共 48 组字形与参考。除单独复核细笔画的 OTP 外，其他场景的纵向差最多为 1.5 px。修复完成后以最终源码重跑 37 项实窗状态断言，全部通过。最终 FormItem、Select 的目标场景布局几何与已采集的关键帧一致。
- 独立 Demo、驱动、截图及专用日志均在验收后清理。本轮验证范围为原生 Wayland 实窗与相关控件的生成及模板检查。

## 清理后验证

- `dotnet test tests/AtomUI.Generator.Tests/AtomUI.Generator.Tests.csproj --framework net10.0 -p:AtomUITargetFrameworks=net10.0 --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests|FullyQualifiedName~ThemeAssetConsumptionAnalyzerTests|FullyQualifiedName~ThemeResourceDictionaryTests'` 编译受影响的桌面控件包，466 项通过，0 项失败或跳过。
- `python3 scripts/verification/custom_sizing.py` 扫描 378 个 AXAML 文件和 391 个主题，报告 0 项检查线索。`git diff --check` 通过。
