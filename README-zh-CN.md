# AtomUI.DesignLanguages.Int

[English](README.md)

<p align="center">
  <a href="resources/readme/tree-view.webp?raw=true"><img src="resources/readme/tree-view.webp" width="32%" alt="Int UI Gallery 的树视图"></a>
  <a href="resources/readme/progress-bar.webp?raw=true"><img src="resources/readme/progress-bar.webp" width="32%" alt="Int UI Gallery 的进度条"></a>
  <a href="resources/readme/notification.webp?raw=true"><img src="resources/readme/notification.webp" width="32%" alt="Int UI Gallery 的通知"></a>
</p>

本项目用于在 AtomUI 桌面应用中实现 Int UI 设计语言。首个目标版本采用 **AtomUI 6.3.0** 及 **Avalonia 12.1.6**。当前已建立工程规范、包工程结构与 Gallery 工程入口，语言与控件取值尚待实现。

| 产品包 | 职责 |
| --- | --- |
| `AtomUI.DesignLanguages.Int` | 语言注册、种子、色板与全局 Token 推导 |
| `AtomUI.Controls.Themes.Int` | 共用控件的 Int 取值 |
| `AtomUI.Desktop.Controls.Themes.Int` | 桌面控件的 Int 取值 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Int` | 可选的 ColorPicker 取值 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Int` | 可选的 DataGrid 取值 |
| `AtomUI.Icons.Int` | 对标 Figma `955:20814` 的 Int UI 矢量图标包 |
| `AtomUI.Fonts.Inter` | 嵌入式 Inter UI 静态字体包（SIL OFL 1.1） |
| `AtomUI.Fonts.JetBrainsMono` | 嵌入式 JetBrains Mono 代码字体包（SIL OFL 1.1） |

应用按启用的控件包引用对应取值包，并可独立选用 `AtomUI.Icons.Int`、`AtomUI.Fonts.Inter` 与 `AtomUI.Fonts.JetBrainsMono`。桌面取值包传递引入共用取值包和语言包。

## Gallery

在仓库根目录运行桌面 Gallery。

```sh
dotnet run --project gallery/ThemeIntGallery.Desktop
```

Gallery 提供概览、3 个设计基础页（色彩、排版与字体、间距与 Token）、12 个严格锚定 Figma Int UI Kit（`6222:73687`）的精炼组件 Showcase 页、完全对标 `MaterialIconsPackages` 的分类图标目录（`955:20814`）以及社区与合规声明。Int 语言与取值待实现期间，演示默认使用已发布的 AtomUI Ant Design 主题。

- [项目文档总索引](docs/overview.md)
- [架构与包边界](docs/architecture/overview.md)
- [逻辑模块设计文档与专项验收标准](docs/modules/overview.md)
- [跨模块发布总门禁与里程碑（Gate 1 ~ Gate 6）](docs/engineering/release-gates.md)
- [构建与发布](docs/engineering/build-and-release.md)
- [契约与视觉验收口径](docs/engineering/validation.md)

项目原创代码采用 [Apache 2.0](LICENSE)。[Int UI 来源和第三方声明](THIRD-PARTY-NOTICES.md)记录参考材料及实际复用时的分发条件。
