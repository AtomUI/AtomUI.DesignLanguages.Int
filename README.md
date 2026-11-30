# AtomUI.DesignLanguages.Int

[简体中文](README-zh-CN.md)

<p align="center">
  <a href="resources/readme/tree-view.webp?raw=true"><img src="resources/readme/tree-view.webp" width="32%" alt="TreeView in the Int UI Gallery"></a>
  <a href="resources/readme/progress-bar.webp?raw=true"><img src="resources/readme/progress-bar.webp" width="32%" alt="Progress Bar in the Int UI Gallery"></a>
  <a href="resources/readme/notification.webp?raw=true"><img src="resources/readme/notification.webp" width="32%" alt="Notification in the Int UI Gallery"></a>
</p>

This project will bring the JetBrains Int UI design language to AtomUI desktop applications. Its initial baseline is **AtomUI 6.3.0** with **Avalonia 12.1.6**. The repository contains the engineering specification and project scaffolds.

| Package | Purpose |
| --- | --- |
| `AtomUI.DesignLanguages.Int` | Language registration, seeds, palette and global token derivation |
| `AtomUI.Controls.Themes.Int` | Values for shared controls |
| `AtomUI.Desktop.Controls.Themes.Int` | Values for desktop controls |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Int` | Optional ColorPicker values |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Int` | Optional DataGrid values |
| `AtomUI.Icons.Int` | JetBrains Int UI vector icons aligned with Figma `955:20814` |
| `AtomUI.Fonts.Inter` | Embedded Inter UI static fonts (SIL OFL 1.1) |
| `AtomUI.Fonts.JetBrainsMono` | Embedded JetBrains Mono code fonts (SIL OFL 1.1) |

Applications reference the value packages for the control packages they enable, and may independently opt into `AtomUI.Icons.Int`, `AtomUI.Fonts.Inter`, and `AtomUI.Fonts.JetBrainsMono`. The desktop value package brings in the shared values and the language package.

## Gallery

Run the desktop Gallery from the repository root.

```sh
dotnet run --project gallery/ThemeIntGallery.Desktop
```

The Gallery provides an overview, 3 Design Basics pages (Colors, Typography & Fonts, Spacing & Tokens), 12 focused component Showcase pages anchored to Figma Int UI Kit (`6222:73687`), a categorized Icons catalog following `MaterialIconsPackages` (`955:20814`), and community/attribution links. It uses the published AtomUI Ant Design theme while the Int language and control values are being implemented.

- [Documentation index](docs/overview.md)
- [Architecture and package boundaries](docs/architecture/overview.md)
- [Logical modules: design specs & acceptance criteria](docs/modules/overview.md)
- [Cross-module release gates & milestones](docs/engineering/release-gates.md)
- [Build and release](docs/engineering/build-and-release.md)
- [Contract and visual validation](docs/engineering/validation.md)

Original project code is licensed under [Apache 2.0](LICENSE). [Third-party notices](THIRD-PARTY-NOTICES.md) document the Int UI references and the terms for distributing borrowed material.
