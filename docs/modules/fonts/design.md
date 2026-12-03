# Int 配套字体

Gallery 通过 NuGet 引用 AtomUI.Fonts 维护的两个字体包。两个包共用 `AtomUIFontsVersion`，Int 语言及其取值包使用 `IntVersion`。Gallery 的 NuGet 源须提供这两个字体包及其传递依赖 `AtomUI.Fonts.Shared`。 [版本配置](../../../build/Version.props) · [AtomUI.Fonts](https://github.com/AtomUI/AtomUI.Fonts)

| 包 | 用途 | 字族 URI | 官方字体 | 字体许可 |
| --- | --- | --- | --- | --- |
| `AtomUI.Fonts.Inter` | 界面字体 | `fonts:AtomUIInter#Inter` | Inter v4.1 | SIL OFL 1.1 |
| `AtomUI.Fonts.JetBrainsMono` | 代码字体 | `fonts:JetBrainsMono#JetBrains Mono` | JetBrains Mono v2.304 | SIL OFL 1.1 |

应用在 `AppBuilder` 链上先注册字体，再调用 `UseAtomUI`。注册方法的命名空间为各自的 NuGet 包名。

```csharp
using AtomUI;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;

appBuilder
    .WithFontInter()
    .WithFontJetBrainsMono()
    .UseAtomUI(ConfigureAtomUI);
```

`ConfigureAtomUI` 是应用的 AtomUI 配置回调。原先在回调内注册字体的应用可迁移到上述 `AppBuilder` 方法。使用早期 `AppBuilder` 扩展的应用也应更新为 `WithFontInter()` 和 `WithFontJetBrainsMono()`。Int 的字体 Token 沿用表中的 URI 和现有系统字体回退。 [Gallery 启动入口](../../../gallery/ThemeIntGallery.Desktop/Program.cs) · [第三方声明](../../../THIRD-PARTY-NOTICES.md)
