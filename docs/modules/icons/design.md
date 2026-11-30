# 模块设计：Int 图标包与生成器（`AtomUI.Icons.Int` & `AtomUI.Icons.Int.Generator`）

- **对应工程**：[AtomUI.Icons.Int.csproj](../../../src/AtomUI.Icons.Int/AtomUI.Icons.Int.csproj) · [AtomUI.Icons.Int.Generator.csproj](../../../src/AtomUI.Icons.Int.Generator/AtomUI.Icons.Int.Generator.csproj)
- **权威来源**：JetBrains 官方图标目录 [IntelliJ Platform Icons (`intellij-icons.jetbrains.design`)](https://intellij-icons.jetbrains.design/) 全量 New UI（`expui` / `newui`）矢量 SVG（Apache 2.0），按 Figma [Int UI Icons (Community) · `955:20814`](https://www.figma.com/design/OtpHeWjslCo6t286doylQe/Int-UI-Icons--Community-?node-id=955-20814) 的 10 分区体系组织

---

## 1. 模块边界与目录结构

遵循 AtomUI `AtomUI.Icons.*` 规范，采用**单产品包 `AtomUI.Icons.Int` + 离线代码生成器 `AtomUI.Icons.Int.Generator`**（生成器不进入 NuGet 发布）。

```text
src/AtomUI.Icons.Int/
├── AtomUI.Icons.Int.csproj          # TargetFrameworks=$(IntTargetFrameworks), XMLNS https://atomui.net/icons/int
├── Properties/AssemblyInfo.cs       # [assembly: XmlnsDefinition("https://atomui.net/icons/int", "AtomUI.Icons.Int")]
├── IntIcon.cs                       # IntIcon : Icon（1:1 原始 ViewBox，无 zoom-to-fit 拉伸，自动随明暗主题切换）
├── IntIconTypes.cs                  # IntIconThemeMode、IntIconLayer、IntIconPaint（纯色/线性/径向渐变）、IntClipDef
├── IntIconProvider.cs               # IntIconProvider : IconProvider<IntIconKind>
├── IntIconProvider.Factory.g.cs     # 生成：分块静态无反射工厂映射（兼容 NativeAOT）
├── IntIconCatalog.g.cs              # 生成：2,272 枚图标元数据目录（含分类、HasDarkVariant）
├── GeneratedIcons/
│   ├── IntIconKind.g.cs             # 生成：2,272 枚主题无关图标枚举
│   └── {Category}Icons.g.cs         # 生成：10 个分区文件，共 2,272 个强类型 sealed Icon 子类
└── PACKAGE-LICENSE.txt              # Apache 2.0 + 素材归属 + 第三方商标非背书免责声明

src/AtomUI.Icons.Int.Generator/
├── AtomUI.Icons.Int.Generator.csproj
├── brand-denylist.json              # JetBrains 旗舰产品 Logo 硬性排除清单（15 项）
├── IntIconsPackageGenerator.cs      # 完整 W3C SVG DOM 解析器 + C# 代码与 Gallery 索引生成器
└── Assets/
    ├── catalog-manifest.json        # 全量 2,272 组（4,490 个 SVG）源清单与排除记录
    └── {Category}/{Id}[_dark].svg
```

---

## 2. 主题无关 `IntIconKind` 与高保真矢量渲染设计

1. **主题无关枚举**：明暗主题**不与 `IntIconKind` 绑定**。每组官方图标对应唯一的 `IntIconKind` 与 `IntIcon` 子类；组件内部保存 `LightLayers` 与 `DarkLayers`（及必要时的 `GeneratedDarkViewBox`）。
2. **自动明暗切换与显式覆写**：`IntIcon.ThemeMode` 默认为 `IntIconThemeMode.Auto`，监听 Avalonia `ActualThemeVariantChanged` 自动在官方 Light / Dark 调色板与几何间切换；亦支持显式指定 `IntIconThemeMode.Light` / `Dark`。对于单色中性图标（732 枚），当调用方显式指定 `StrokeBrush` 或 `FillBrush` 时按调用方画刷染色，否则严格还原 JetBrains 官方原色。
3. **1:1 网格与完整 SVG 语义**：
   - `CalculateGlobalGeometryMatrix()` 固定返回 `Matrix.Identity`，以标准 SVG `preserveAspectRatio="xMidYMid meet"` 和视口裁切渲染，彻底消除拉伸畸变与默认 `StrokeWidth = 4.0` 错套问题；
   - 支持 `fill` + `stroke` 叠加、`fill-rule="evenodd"`（`F0`/`F1`）、`stroke-width` / `linecap` / `linejoin` / `miterlimit`、线性/径向渐变（`userSpaceOnUse` / `objectBoundingBox` + `gradientTransform`）、`<clipPath>`、`<mask>` 内描边裁切、`<style>` 类样式、嵌套 `transform`（含外层 `<svg transform>` 居中旋转）及 `<text>`。

---

## 3. 图标分类

上游 `intellij-icons.jetbrains.design` 共收录 2,287 组 New UI（`expui` / `newui`）SVG，经 `brand-denylist.json` 硬排除 15 枚 JetBrains 产品/品牌 Logo 后，**实际收录 2,272 枚图标（2,218 枚带独立 Dark 变体，共 4,490 个源 SVG）**：

| 分区 | 图标数量 |
| --- | ---: |
| `Database` | 205 |
| `Editor` | 69 |
| `FilesAndNodes` | 207 |
| `General` | 334 |
| `Ides` | 478 |
| `Learn` | 17 |
| `Plugins` | 638 |
| `RunDebugTerminalBuild` | 206 |
| `SystemAndMisc` | 33 |
| `Vcs` | 85 |
| **合计** | **2,272** |

---

## 4. 商标与法律风险隔离设计

1. **构建期硬排除（[brand-denylist.json](../../../src/AtomUI.Icons.Int.Generator/brand-denylist.json)）**：构建与生成期双重校验，强制剔除 JetBrains 旗舰产品/公司 Logo（JetBrains、MPS、Space、AppCode、AI Assistant Rebranding Logo 等 15 项），仅保留功能性 UI/开发图标。
2. **随包商标免责声明（[PACKAGE-LICENSE.txt](../../../src/AtomUI.Icons.Int/PACKAGE-LICENSE.txt)）**：明确说明第三方语言/框架/数据库技术图标的商标归原权利人所有，仅作文件类型/连接器指示性展示，不暗示背书或合作。
