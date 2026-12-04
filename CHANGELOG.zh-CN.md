# 变更日志

[English](CHANGELOG.md) · [升级指南](docs/releases/overview.md)

## 6.3.2

`2026-12-04`

### 破坏性变更

- Inter 和 JetBrains Mono 改由 AtomUI.Fonts 分发。在 6.3.1 中注册过字体的应用需要更新 `AppBuilder` 调用。[字体迁移](docs/releases/6.3.2-api-changes.zh-CN.md#字体注册)
- Int 6.3.2 精确依赖 AtomUI 6.3.2。请同步更新两组包并重新编译使用 Int 的应用。[依赖迁移](docs/releases/6.3.2-api-changes.zh-CN.md#atomui-包版本)

### Gallery 与主题

- Gallery 仅注册 Int UI。布局方向菜单可以跟随语言，也可以显式选择从左到右或从右到左。
- Spacing 展示页的浅色徽带使用 Int 蓝底白字。
- 四个 Int 控件取值包声明与 `IntLanguage` 的关联，供生成的注册代码使用。

## 6.3.1

`2026-11-30`

首次公开发布。[发布说明](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/releases/tag/v6.3.1)
