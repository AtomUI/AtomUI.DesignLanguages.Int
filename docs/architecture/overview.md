# Int 设计语言架构

## 项目范围

本仓在 AtomUI 的桌面控件体系中实现 JetBrains Int UI，提供浅色与深色外观以及默认与紧凑密度。Figma Int UI Kit 提供组件与状态的设计基准，IntelliJ Platform 主题补充运行时颜色和交互角色。IDE 工作台、停靠和编辑器功能属于应用层。

## 包与依赖

| 包 | 内容 | 直接产品依赖 |
| --- | --- | --- |
| `AtomUI.DesignLanguages.Int` | `IntLanguage`、语言 Token、全局推导、`UseInt()` | `AtomUI.Core` |
| `AtomUI.Controls.Themes.Int` | 共用控件 Token 取值和静态注册 | `AtomUI.Controls`、Int 语言包 |
| `AtomUI.Desktop.Controls.Themes.Int` | 桌面控件 Token 取值和静态注册 | `AtomUI.Desktop.Controls`、共用取值包 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Int` | ColorPicker Token 取值和静态注册 | `AtomUI.Desktop.Controls.ColorPicker`、桌面取值包 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Int` | DataGrid Token 取值和静态注册 | `AtomUI.Desktop.Controls.DataGrid`、桌面取值包 |
| `AtomUI.Icons.Int` | Int UI 图标集（`IntIcon`、`IntIconKind`、`IntIconProvider`），由 `AtomUI.Icons.Int.Generator` 离线生成 | `AtomUI.Core` |
| `AtomUI.Fonts.Inter` | Int 界面配套嵌入式字体包（Inter，SIL OFL 1.1） | `AtomUI.Core` |
| `AtomUI.Fonts.JetBrainsMono` | Int 编辑器/代码配套嵌入式字体包（JetBrains Mono，SIL OFL 1.1） | `AtomUI.Core` |

语言和取值包位于 `src/`。应用可单独启用 ColorPicker、DataGrid、图标包和字体包。Extras 控件沿用 AtomUI 自身的资源契约。Gallery 位于 `gallery/`，通过同样的公开入口消费这些包。 [模块设计](../modules/overview.md)

```mermaid
flowchart TB
    Core["AtomUI.Core"]
    Ctrl["AtomUI.Controls"]
    Desk["AtomUI.Desktop.Controls"]
    CP["AtomUI.Desktop.Controls.ColorPicker"]
    DG["AtomUI.Desktop.Controls.DataGrid"]

    IntLang["AtomUI.DesignLanguages.Int"]
    CtrlInt["AtomUI.Controls.Themes.Int"]
    DeskInt["AtomUI.Desktop.Controls.Themes.Int"]
    CPInt["AtomUI.Desktop.Controls.ColorPicker.Themes.Int"]
    DGInt["AtomUI.Desktop.Controls.DataGrid.Themes.Int"]

    Icons["AtomUI.Icons.Int"]
    Inter["AtomUI.Fonts.Inter"]
    JBMono["AtomUI.Fonts.JetBrainsMono"]
    Gallery["ThemeIntGallery + ThemeIntGallery.Desktop"]

    IntLang --> Core
    CtrlInt --> Ctrl
    CtrlInt --> IntLang
    DeskInt --> Desk
    DeskInt --> CtrlInt
    CPInt --> CP
    CPInt --> DeskInt
    DGInt --> DG
    DGInt --> DeskInt
    Icons --> Core
    Inter --> Core
    JBMono --> Core
    Gallery --> DeskInt
    Gallery --> CPInt
    Gallery --> DGInt
    Gallery --> Icons
    Gallery --> Inter
    Gallery --> JBMono
```

Int 语言和四个取值包由本仓维护，AtomUI 仓库拥有控件定义。每个取值包精确依赖对应上游版本，框架按 Token Schema 摘要匹配控件与取值。 [AtomUI 设计语言架构](https://github.com/AtomUI/AtomUI/blob/582bc6004440bd6e8af3eef3c49c7c200a26b29c/docs/architecture/systems/theming/design-languages.md)

## Token 与注册契约

- 语言包通过 `DesignLanguage<TLanguageToken>` 声明风格、密度、形态以及默认种子。明暗由 AtomUI 的变体契约选择。全局可复用角色进入 Global Token，Int 独有的角色进入语言 Token。
- 各取值包为其覆盖的控件 Token 提供完整的 `IControlTokenRule<TLanguageToken, TControlToken>`。推导使用变体与已生效的 Token，保持确定性及无副作用。主题或作用域的显式覆盖沿用 AtomUI 的冻结语义。
- 语言和取值入口通过 AtomUI 生成的静态代码注册。应用启用控件和 Int 后，由生成的应用启动注册匹配已引用的取值包。显式 `Add<控件包>()` 按 AtomUI 公开契约提供。
- 控件包拥有控件、Token 声明和共享 ControlTheme。Int 取值包通过公开 Token 表达语言差异。页面和组件可通过作用域应用不同外观或覆盖对应角色。
- Int 取值以 JetBrains 的设计角色为基准。AtomUI 自有控件沿用 Int 的语义色、几何和交互状态。

[AtomUI 6.3.0 语言编写指南](https://github.com/AtomUI/AtomUI/blob/582bc6004440bd6e8af3eef3c49c7c200a26b29c/docs/guides/theming/writing-design-languages.md) · [第三方包接入](https://github.com/AtomUI/AtomUI/blob/582bc6004440bd6e8af3eef3c49c7c200a26b29c/docs/guides/theming/third-party-control-packages.md)
