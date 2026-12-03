# 模块设计

[项目架构](../architecture/overview.md) 说明各包的依赖方向以及 Int 与 AtomUI 的职责边界。

| 模块 | 职责 |
| --- | --- |
| [Int 设计语言](design-language/design.md) | 声明主题变体并推导全局和语言 Token |
| [共用控件取值](controls-themes/design.md) | 为 Avatar 和 Icon 提供 Int 取值，并封装共享计算 |
| [桌面控件取值](desktop-controls-themes/design.md) | 为桌面控件家族提供 Int 取值和状态配色 |
| [ColorPicker 取值](colorpicker-themes/design.md) | 提供纯色与渐变拾色器的触发器和面板取值 |
| [DataGrid 取值](datagrid-themes/design.md) | 将 Int 表格的表面、密度和选中态映射到 DataGrid |
| [图标包与生成器](icons/design.md) | 将 IntelliJ New UI SVG 转为强类型图标与静态工厂 |
| [配套字体](fonts/design.md) | 引用并注册 AtomUI.Fonts 提供的 Inter 和 JetBrains Mono |
| [Gallery](gallery-and-tests/design.md) | 组织桌面宿主、主题切换和交互式组件展示 |
