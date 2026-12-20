# `AtomUI.Build.Tasks.dll` · API

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · MSBuild

## `AtomUI.Dimension`

```diff
+ public static bool TryParse(string? s, out AtomUI.Dimension dimension)
- public static AtomUI.Dimension operator /(AtomUI.Dimension a, AtomUI.Dimension b)
+ public static double operator /(AtomUI.Dimension a, AtomUI.Dimension b)
- public static AtomUI.Dimension operator /(double a, AtomUI.Dimension b)
```

## `AtomUI.OutlineEdges`

```diff
+ public enum AtomUI.OutlineEdges : int
+ All = 0
+ Bottom = 1
+ public OutlineEdges()
```

## `AtomUI.OutlineVisibility`

```diff
+ public enum AtomUI.OutlineVisibility : int
+ Always = 0
+ WhenActive = 1
+ WhenHoveredOrActive = 2
+ public OutlineVisibility()
```
