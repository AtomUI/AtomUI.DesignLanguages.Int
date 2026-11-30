# 模块设计：共用控件取值包（`AtomUI.Controls.Themes.Int`）

- **对应工程**：[AtomUI.Controls.Themes.Int.csproj](../../../src/AtomUI.Controls.Themes.Int/AtomUI.Controls.Themes.Int.csproj)
- **直接依赖**：`AtomUI.Controls`、`AtomUI.DesignLanguages.Int`、`AtomUI.Generator`（构建期）

---

## 1. 模块职责与目录结构

为跨端共用控件包 `AtomUI.Controls` 下的全部 **2 个终端控件 Token** 提供 Int 取值规则，并向上层端侧取值包（`AtomUI.Desktop.Controls.Themes.Int`）暴露跨包共享的抽象控件计算器。

```text
src/AtomUI.Controls.Themes.Int/
├── AtomUI.Controls.Themes.Int.csproj
├── IntCommonControlsExtensions.cs       # DesignLanguageBuilder<IntLanguage>.AddCommonControls()
├── Avatar/
│   └── AvatarTokenRule.cs               # internal sealed : IControlTokenRule<IntToken, AvatarToken>
├── Icon/
│   └── IconTokenRule.cs                 # internal sealed : IControlTokenRule<IntToken, IconToken>
└── Skeleton/
    └── SkeletonTokenCalculator.cs       # public static，供 Desktop SkeletonTokenRule 复用
```

---

## 2. 控件 Token 覆盖清册（2 项）与取值策略

| 控件 Token | 规则类 | 取值策略与来源 |
| --- | --- | --- |
| `AvatarToken` | `AvatarTokenRule` | 头像使用 Int 中性容器色、圆角和 Inter 字阶，文字颜色根据底面推导 |
| `IconToken` | `IconTokenRule` | 参考 Figma `955:20814` 与 `305:26005`，分别定义默认、悬停、激活和禁用前景 |

### 跨包共享计算器

- `SkeletonTokenCalculator`（`public`）：封装骨架屏微光底色（基于 Light/Dark `IntToken.Gray*` 低对比度阶梯）与圆角/高度计算，避免 Desktop 侧重复公式；命名遵守 AtomUI `value-package-naming.md` 规范。

---

## 3. 公开接入入口

```csharp
public static class IntCommonControlsExtensions
{
    public static DesignLanguageBuilder<IntLanguage> AddCommonControls(
        this DesignLanguageBuilder<IntLanguage> language);
}
```

仅调用 `GeneratedControlTokenRuleRegistration.Register(language.Theme)`，不调用任何控件包的 `Use*()`。
