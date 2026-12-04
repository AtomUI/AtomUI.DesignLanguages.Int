# AtomUI.DesignLanguages.Int

[English](README.md)

<p align="center">
  <a href="resources/readme/tree-view.webp?raw=true"><img src="resources/readme/tree-view.webp" width="32%" alt="Int UI Gallery 的树视图"></a>
  <a href="resources/readme/progress-bar.webp?raw=true"><img src="resources/readme/progress-bar.webp" width="32%" alt="Int UI Gallery 的进度条"></a>
  <a href="resources/readme/notification.webp?raw=true"><img src="resources/readme/notification.webp" width="32%" alt="Int UI Gallery 的通知"></a>
</p>

**基于 AtomUI 和 Avalonia 的 JetBrains Int UI 设计语言。** 为跨平台桌面应用提供浅色与深色主题、默认与紧凑密度，以及可自定义的品牌色。配套图标包包含 2,272 枚 IntelliJ New UI 图标，嵌入式 Inter 和 JetBrains Mono 由 AtomUI.Fonts 提供。

## 启用 Int UI

在 AtomUI 桌面应用中引用 `AtomUI.Desktop.Controls.Themes.Int`，并在启动时配置 `AppBuilder`。

```csharp
using AtomUI;
using AtomUI.DesignLanguages.Int;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Int;

appBuilder.UseAtomUI(builder =>
{
    builder.UseDesktopControls();
    builder.UseInt(language => language.AddDesktopControls());
    builder.WithInitialDesignLanguage<IntLanguage>();
});
```

## Gallery

Gallery 默认使用 Int UI，提供可交互的控件示例、明暗主题对照和图标目录。

安装 .NET 11 SDK 和 .NET 10 运行时，配置包含 [build/Version.props](build/Version.props) 所指定 AtomUI 和 AtomUI.Fonts 版本的 NuGet 源，再从仓库根目录运行。

```sh
dotnet run --project gallery/ThemeIntGallery.Desktop
```

## 产品包

| 产品包 | 职责 |
| --- | --- |
| `AtomUI.DesignLanguages.Int` | 语言注册、色板、字阶与间距 |
| `AtomUI.Controls.Themes.Int` | 共用控件的 Int UI Token 取值 |
| `AtomUI.Desktop.Controls.Themes.Int` | 桌面控件的 Int UI Token 取值 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Int` | 可选的 ColorPicker 取值 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Int` | 可选的 DataGrid 取值 |
| `AtomUI.Icons.Int` | IntelliJ New UI 矢量图标 |

桌面取值包会引入共用取值包和语言包。应用可按需引用可选控件取值包、图标及 `AtomUI.Fonts.Inter` 和 `AtomUI.Fonts.JetBrainsMono`。 [字体注册说明](docs/modules/fonts/design.md)

## 文档

[项目架构](docs/architecture/overview.md) · [模块设计](docs/modules/overview.md) · [变更日志](CHANGELOG.zh-CN.md)

## 致谢

感谢 JetBrains 设计团队打造 Int UI，并将这套出色的设计语言及配套资源分享给社区。

[JetBrains 官方 New UI 介绍](https://blog.jetbrains.com/blog/2024/07/08/the-new-ui-becomes-the-default-in-2024-2/) · [Figma 上的 Int UI Kit](https://www.figma.com/community/file/1227732692272811382/int-ui-kit)

## 许可

[Apache 2.0](LICENSE) · [第三方声明](THIRD-PARTY-NOTICES.md)
