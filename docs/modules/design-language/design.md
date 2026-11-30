# Int 设计语言核心

`AtomUI.DesignLanguages.Int` 声明主题变体、设计 Token 和共享取值规则。它以 AtomUI Core 为运行时依赖，各控件取值包在此基础上按控件角色取值。Figma Int UI Kit 与 IntelliJ Platform 的 `expui` 主题提供配色、字阶、间距和控件状态的设计依据。 [项目文件](../../../src/AtomUI.DesignLanguages.Int/AtomUI.DesignLanguages.Int.csproj)

## 变体与注册

`IntLanguage` 由 `UseInt()` 注册，主题身份为 `Int`。设计语言声明以下四轴。

| 轴 | 取值 |
| --- | --- |
| 风格 | Default，标准 IntelliJ New UI |
| 外观 | Light、Dark |
| 密度 | Default、Compact |
| 形态 | Desktop |

默认品牌色为 `#3574F0`。主题或用户指定的 `ColorPrimary` 作为推导输入，可影响实底、强调色、链接、选中态和焦点等角色。 [语言声明](../../../src/AtomUI.DesignLanguages.Int/IntLanguage.cs)

## Token 与求值

| 层级 | 内容 |
| --- | --- |
| 种子 | 品牌与状态主色、字体栈、基础几何和动效选择 |
| 全局 Token | AtomUI 共有的颜色、字阶、间距、尺寸和动效角色 |
| 语言 Token | Int 专用的中性灰阶、焦点环、活跃与失焦选中态、编辑器色板、工具栏和标签页角色 |
| 控件 Token | 由各取值包映射到具体控件的视觉状态 |

`LanguageTokenRules` 提供默认种子并推导 `IntToken`。`GlobalTokenRules` 先调用 `MapTokenRules` 生成颜色和几何阶梯，再调用 `AliasTokenRules` 赋予控件可共用的语义角色。控件规则读取生效的全局和语言值，将它们写入对应控件 Token。主题和作用域的显式配置沿用 AtomUI 的覆盖契约。

`IntRecipes` 提供输入框、选择状态、弹层和表格的共享值，让下游控件取值复用同一组设计角色。 [共享取值](../../../src/AtomUI.DesignLanguages.Int/IntRecipes.cs)

## 配色、排版与密度

- Light 与 Dark 使用各自的中性色和语义色。品牌实底与前景、强调色分别推导，编辑器配色通过独立 Token 提供。 [色板](../../../src/AtomUI.DesignLanguages.Int/Palettes/IntColorPalette.cs)
- 界面字体采用 Inter，代码采用 JetBrains Mono，字阶、行高和平台系统字体回退在语言层定义。 [字体与语言角色](../../../src/AtomUI.DesignLanguages.Int/TokenEvaluation/LanguageTokenRules.cs)
- Default 与 Compact 共享控件状态语义，使用各自的高度和间距阶梯。 [全局取值](../../../src/AtomUI.DesignLanguages.Int/TokenEvaluation/MapTokenRules.cs)
