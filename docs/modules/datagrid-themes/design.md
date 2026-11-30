# 模块设计：DataGrid 可选取值包（`AtomUI.Desktop.Controls.DataGrid.Themes.Int`）

- **对应工程**：[AtomUI.Desktop.Controls.DataGrid.Themes.Int.csproj](../../../src/AtomUI.Desktop.Controls.DataGrid.Themes.Int/AtomUI.Desktop.Controls.DataGrid.Themes.Int.csproj)
- **直接依赖**：`AtomUI.Desktop.Controls.DataGrid`、`AtomUI.Desktop.Controls.Themes.Int`、`AtomUI.Generator`（构建期）
- **命名空间**：`AtomUI.Desktop.Controls.Themes.Int`
- **视觉基准**：Figma Table（`8022:79218`）与 IntelliJ Platform `Table.*` 运行时键

---

## 1. 模块职责与目录结构

为可选包 `AtomUI.Desktop.Controls.DataGrid` 的终端控件 Token **`DataGridToken`** 提供 Int 取值规则。

```text
src/AtomUI.Desktop.Controls.DataGrid.Themes.Int/
├── AtomUI.Desktop.Controls.DataGrid.Themes.Int.csproj
├── IntDesktopDataGridExtensions.cs      # AddDesktopDataGrid()（先调用 AddDesktopControls()）
└── DataGridTokenRule.cs                 # internal sealed : IControlTokenRule<IntToken, DataGridToken>
```

---

## 2. 表格取值

`DataGridTokenRule` 通过语言层的 `GetTableRecipe()` 获取表头和数据行的表面、密度、边框及选择配色，再映射到 DataGrid 的排序、筛选、展开和冻结列角色。

选中行通过 `SetSelectedRow()` 成组写入文字、常态底色和悬停底色。文字根据实际选中表面推导，显式配置按框架的优先级生效。 [取值规则](../../../src/AtomUI.Desktop.Controls.DataGrid.Themes.Int/DataGridTokenRule.cs)
