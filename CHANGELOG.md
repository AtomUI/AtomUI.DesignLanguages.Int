# Changelog

[简体中文](CHANGELOG.zh-CN.md) · [Migration guides](docs/releases/overview.md)

## 6.3.2

`2026-12-04`

### Breaking Changes

- Inter and JetBrains Mono are now distributed by AtomUI.Fonts. Applications that registered the fonts in 6.3.1 must update their `AppBuilder` calls. [Font migration](docs/releases/6.3.2-api-changes.md#font-registration)
- Int 6.3.2 requires the matching AtomUI 6.3.2 packages. Update both package sets together and rebuild applications that use Int. [Dependency migration](docs/releases/6.3.2-api-changes.md#atomui-package-versions)

### Gallery and themes

- The Gallery now registers Int UI as its sole design language. The layout-direction menu can follow the language or set left-to-right or right-to-left explicitly.
- The Spacing showcase uses a white label on an Int blue ribbon in light mode.
- The four Int control value packages declare their association with `IntLanguage` for generated registration.

## 6.3.1

`2026-11-30`

First public release. [Release notes](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/releases/tag/v6.3.1)
