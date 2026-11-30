# Gallery 设计

| 工程 | 职责 |
| --- | --- |
| [ThemeIntGallery](../../../gallery/ThemeIntGallery/ThemeIntGallery.csproj) | 组织导航、主题菜单、组件展示、图标目录和本地化 |
| [ThemeIntGallery.Desktop](../../../gallery/ThemeIntGallery.Desktop/ThemeIntGallery.Desktop.csproj) | 选择桌面后端、注册设计语言和控件取值包、创建工作区窗口 |

## 外壳与主题

`ThemeIntGalleryModule` 声明路由和导航结构，复用 AtomUI GalleryBase 的外壳和展示控件。`WorkspaceWindow` 承载标题栏和工作区，`CaseNavigation` 将本地化菜单与路由关联。

桌面宿主默认启用 Int UI，Ant Design 可在应用内切换。`DualThemeShowcase` 通过独立的主题作用域并列展示 Int Light 和 Dark。Gallery 提供英语和简体中文界面。

## 页面结构

| 分组 | 内容 |
| --- | --- |
| Overview | 项目介绍、包组合与安装示例 |
| Design Basics | 色彩、排版、间距与 Token |
| Icons | 从图标目录动态生成的十个分类，支持明暗预览与搜索 |
| Components | 通用、布局、导航、数据录入、数据展示和反馈组件 |
| Community | 项目链接和素材来源 |

`IconInfoRepository` 按分类和搜索条件筛选图标，并分批创建预览项。图标工厂与明暗资产由 `AtomUI.Icons.Int` 提供。
