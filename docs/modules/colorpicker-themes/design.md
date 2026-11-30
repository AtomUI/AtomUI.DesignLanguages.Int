# 模块设计：ColorPicker 可选取值包（`AtomUI.Desktop.Controls.ColorPicker.Themes.Int`）

- **对应工程**：[AtomUI.Desktop.Controls.ColorPicker.Themes.Int.csproj](../../../src/AtomUI.Desktop.Controls.ColorPicker.Themes.Int/AtomUI.Desktop.Controls.ColorPicker.Themes.Int.csproj)
- **直接依赖**：`AtomUI.Desktop.Controls.ColorPicker`、`AtomUI.Desktop.Controls.Themes.Int`、`AtomUI.Generator`（构建期）
- **命名空间**：`AtomUI.Desktop.Controls.Themes.Int`（与 `.csproj` `RootNamespace` 一致）

---

## 1. 模块职责与目录结构

为可选包 `AtomUI.Desktop.Controls.ColorPicker` 提供四个取值规则，分别覆盖纯色和渐变拾色器的触发器与面板。

```text
src/AtomUI.Desktop.Controls.ColorPicker.Themes.Int/
├── AtomUI.Desktop.Controls.ColorPicker.Themes.Int.csproj
├── IntDesktopColorPickerExtensions.cs   # AddDesktopColorPicker()（先调用 AddDesktopControls()）
├── ColorPickerTokenCalculator.cs
├── ColorPickerViewTokenCalculator.cs
├── ColorPickerTokenRule.cs              # IControlTokenRule<IntToken, ColorPickerToken>
├── ColorPickerViewTokenRule.cs          # IControlTokenRule<IntToken, ColorPickerViewToken>
├── GradientColorPickerTokenRule.cs      # IControlTokenRule<IntToken, GradientColorPickerToken>
└── GradientColorPickerViewTokenRule.cs  # IControlTokenRule<IntToken, GradientColorPickerViewToken>
```

---

## 2. 触发器与面板取值

纯色与渐变拾色器沿用 Int 的输入、弹层和滑块设计角色。

| 控件 Token | 规则类 | 协调依据 |
| --- | --- | --- |
| `ColorPickerToken` | `ColorPickerTokenRule` | 复用 `ColorPickerTokenCalculator` 推导触发器的色块、内边距和禁用状态 |
| `ColorPickerViewToken` | `ColorPickerViewTokenRule` | 复用 `ColorPickerViewTokenCalculator` 组织弹层圆角、投影、拾色手柄和编辑区尺寸 |
| `GradientColorPickerToken` | `GradientColorPickerTokenRule` | 共享 `ColorPickerTokenCalculator` 触发器几何与焦点态 |
| `GradientColorPickerViewToken` | `GradientColorPickerViewTokenRule` | 共享 `ColorPickerViewTokenCalculator` 面板表面与滑块/停止点高亮语义 |
