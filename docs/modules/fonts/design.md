# 模块设计：Int 配套字体包（`AtomUI.Fonts.Inter` & `AtomUI.Fonts.JetBrainsMono`）

- **对应工程**：[AtomUI.Fonts.Inter.csproj](../../../src/AtomUI.Fonts.Inter/AtomUI.Fonts.Inter.csproj) · [AtomUI.Fonts.JetBrainsMono.csproj](../../../src/AtomUI.Fonts.JetBrainsMono/AtomUI.Fonts.JetBrainsMono.csproj)
- **设计依据**：Figma Typography（`733:46971`）与 `AtomUI.Fonts` 字体集合约定

---

## 1. 配套字体选型与许可边界

| 产品包 | 官方字体与版本 | 嵌入字重 | 独立字体 URI | 许可 |
| --- | --- | --- | --- | --- |
| `AtomUI.Fonts.Inter` | Inter `v4.1`（静态 TTF） | Regular / Medium / SemiBold / Bold（4 个） | `fonts:AtomUIInter#Inter` | 包装 Apache 2.0 + 字体 SIL OFL 1.1 |
| `AtomUI.Fonts.JetBrainsMono` | JetBrains Mono `v2.304`（静态 TTF） | Regular / Medium / SemiBold / Bold / Italic / BoldItalic（6 个） | `fonts:JetBrainsMono#JetBrains Mono` | 包装 Apache 2.0 + 字体 SIL OFL 1.1 |

- **URI 冲突隔离**：`AtomUI.Fonts.Inter` 刻意采用 `fonts:AtomUIInter` 而非 `fonts:Inter`，避免与 Avalonia 官方 `Avalonia.Fonts.Inter` 注册的 `fonts:Inter` 产生集合覆盖或释放冲突。
- **专有字体禁令**：Figma 图标绘制规范提及的专有字体 JetBrains Sans 严禁打包分发。
- **中文回退**：两套字体均不含 CJK 字形；界面与代码字体栈保留平台系统 CJK 回退（macOS PingFang SC / Windows Microsoft YaHei UI / Linux Noto Sans CJK SC）。

---

## 2. 工程结构与公开 API 幂等注册设计

两个字体包采用相同的结构。

```text
src/AtomUI.Fonts.<Name>/
├── AtomUI.Fonts.<Name>.csproj       # TargetFrameworks=$(IntTargetFrameworks), AtomUIRegistrationPackageId=$(AssemblyName)
├── <Name>FontCollection.cs          # EmbeddedFontCollection("fonts:<Scheme>", "avares://AtomUI.Fonts.<Name>/Assets")
├── <Name>FontConstants.cs           # FamilyName、FontFamily、SchemeUri
├── <Name>FontRegistration.cs        # ConditionalWeakTable<FontManager, HashSet<Uri>> 公开 API 幂等守卫
├── AppBuilderExtension.cs           # appBuilder.WithAtomUIInterFont() / WithJetBrainsMonoFont()
├── ThemeManagerBuilderExtensions.cs # builder.UseAtomUIInterFont() / UseJetBrainsMonoFont()
├── Properties/AssemblyInfo.cs
├── Assets/*.ttf                     # 官方原版未修改静态 TTF
├── font-manifest.json               # packageId / familyUri / sourceVersion / license / 逐文件 SHA-256
├── FONT-LICENSE.txt                 # 原版 SIL OFL 1.1 全文
└── PACKAGE-LICENSE.txt              # Apache 2.0 + SIL OFL 1.1 组合许可声明
```

### 公开 API 幂等守卫机制

字体注册以 `FontManager` 实例和集合 URI 去重。`ConditionalWeakTable<FontManager, HashSet<Uri>>` 记录已注册的 URI，使应用启动与主题注册可以复用同一字体集合。
