# AtomUI.DesignLanguages.Int

JetBrains Int UI for AtomUI on Avalonia. The design language provides light and dark themes, default and compact densities, and customizable accent colors for desktop controls. The companion icon package contains 2,272 IntelliJ New UI icons. AtomUI.Fonts provides optional embedded Inter and JetBrains Mono fonts.

## Enable Int UI

Use AtomUI 6.3.2 and Avalonia 12.2.0.

Reference `AtomUI.Desktop.Controls.Themes.Int` in your AtomUI desktop application and register the theme in the application's `AppBuilder`.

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

The desktop theme package includes the shared control values and the design language. Optional theme packages add ColorPicker and DataGrid support. The icon and font packages can be used independently.

[Project and Gallery](https://github.com/AtomUI/AtomUI.DesignLanguages.Int) · [6.3.2 migration guide](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/release/6.0/docs/releases/6.3.2-api-changes.md) · [Third-party notices](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/release/6.0/THIRD-PARTY-NOTICES.md)
