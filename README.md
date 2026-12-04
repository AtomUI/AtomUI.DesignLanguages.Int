# AtomUI.DesignLanguages.Int

[简体中文](README-zh-CN.md)

<p align="center">
  <a href="resources/readme/tree-view.webp?raw=true"><img src="resources/readme/tree-view.webp" width="32%" alt="TreeView in the Int UI Gallery"></a>
  <a href="resources/readme/progress-bar.webp?raw=true"><img src="resources/readme/progress-bar.webp" width="32%" alt="Progress Bar in the Int UI Gallery"></a>
  <a href="resources/readme/notification.webp?raw=true"><img src="resources/readme/notification.webp" width="32%" alt="Notification in the Int UI Gallery"></a>
</p>

**JetBrains Int UI for AtomUI on Avalonia.** Build cross-platform desktop applications with light and dark themes, default and compact densities, and customizable accent colors. The companion icon package provides 2,272 IntelliJ New UI icons. AtomUI.Fonts provides embedded Inter and JetBrains Mono.

## Enable Int UI

Reference `AtomUI.Desktop.Controls.Themes.Int` in your AtomUI desktop app and configure its `AppBuilder` at startup.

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

The desktop Gallery opens in Int UI and includes interactive control examples, side-by-side light and dark previews, and an icon catalog.

Use the .NET 11 SDK and .NET 10 runtime. Configure NuGet sources that provide the AtomUI and AtomUI.Fonts versions pinned in [build/Version.props](build/Version.props), then run from the repository root.

```sh
dotnet run --project gallery/ThemeIntGallery.Desktop
```

## Packages

| Package | Purpose |
| --- | --- |
| `AtomUI.DesignLanguages.Int` | Design language registration, palettes, typography and spacing |
| `AtomUI.Controls.Themes.Int` | Int UI token values for shared controls |
| `AtomUI.Desktop.Controls.Themes.Int` | Int UI token values for desktop controls |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Int` | Optional Int UI values for ColorPicker |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Int` | Optional Int UI values for DataGrid |
| `AtomUI.Icons.Int` | IntelliJ New UI vector icons |

The desktop theme package includes the shared control values and the design language. Add the other control themes and icons as needed. For embedded fonts, reference `AtomUI.Fonts.Inter` and `AtomUI.Fonts.JetBrainsMono`. [Font registration guide](docs/modules/fonts/design.md)

## Documentation

[Architecture](docs/architecture/overview.md) · [Module design](docs/modules/overview.md) · [Changelog](CHANGELOG.md)

## Acknowledgments

Thank you to the JetBrains design team for creating Int UI and sharing this thoughtfully crafted design language with the community.

[JetBrains New UI introduction](https://blog.jetbrains.com/blog/2024/07/08/the-new-ui-becomes-the-default-in-2024-2/) · [Int UI Kit on Figma](https://www.figma.com/community/file/1227732692272811382/int-ui-kit)

## License

[Apache 2.0](LICENSE) · [Third-party notices](THIRD-PARTY-NOTICES.md)
