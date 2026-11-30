# 模块设计：桌面控件取值包（`AtomUI.Desktop.Controls.Themes.Int`）

- **对应工程**：[AtomUI.Desktop.Controls.Themes.Int.csproj](../../../src/AtomUI.Desktop.Controls.Themes.Int/AtomUI.Desktop.Controls.Themes.Int.csproj)
- **直接依赖**：`AtomUI.Desktop.Controls`、`AtomUI.Controls.Themes.Int`（传递带入 `AtomUI.DesignLanguages.Int`）、`AtomUI.Generator`（构建期）
- **视觉基准**：Figma [Int UI Kit (Community) · `6222:73687`](https://www.figma.com/design/YoomwBGFM2Nxzl4OPXhwcb/Int-UI-Kit--Community-?node-id=6222-73687) 全部桌面组件页 + IntelliJ Platform `idea/263.7307.200`（`c91871ae`）

---

## 1. 模块职责、目录组织与命名规范

为 `AtomUI.Desktop.Controls` 全部 **112 个终端控件 Token** 提供 `IControlTokenRule<IntToken, TToken>`，并按控件家族拆分共享计算器，确保同类控件（如按钮家族、输入家族、下拉弹层家族、标签页家族、树/列表家族）共用几何和状态定义。

- **规则类命名**：`<Control>TokenRule`（`internal sealed`，无语言前缀），源文件名与类型名一致。
- **共享计算器命名**：`<ControlOrFamily>TokenCalculator`（如 `StandardButtonTokenCalculator`、`SelectInputTokenCalculator`、`MenuPopupTokenCalculator`、`TreePresentationTokenCalculator`、`TreePresentationLayerTokenCalculator`）。
- **公开注册入口**：`IntDesktopControlsExtensions.AddDesktopControls(this DesignLanguageBuilder<IntLanguage> language)`，内部先调用 `language.AddCommonControls()`，再调用本包 `GeneratedControlTokenRuleRegistration.Register(language.Theme)`。

```text
src/AtomUI.Desktop.Controls.Themes.Int/
├── AtomUI.Desktop.Controls.Themes.Int.csproj
├── IntDesktopControlsExtensions.cs
├── Buttons/           Input/             Select/            ComboBox/
├── CheckBox/          RadioButton/       ToggleSwitch/      Segmented/
├── TabControl/        Menu/              NavMenu/           Breadcrumb/
├── TreeView/          ListBox/           ListView/          Transfer/
├── Popup/             Dialog/            Drawer/            ToolTip/
├── Alert/             Message/           Notification/      Form/
├── ProgressBar/       Spin/              Skeleton/          ScrollViewer/
├── Window/            Splitter/          SplitView/         DatePicker/
├── TimePicker/        Calendar/          Tag/               Badge/
└── ...（其余扩展家族目录，严格与 AtomUI.Desktop.Controls 对应）
```

---

## 2. 控件家族与设计来源

桌面取值按十四类控件家族组织。

| 控件家族 | 数量 | 终端控件 Token 清册 | 官方参照 |
| --- | --- | --- | --- |
| **1. 按钮与操作** | 8 | `ButtonToken`、`SplitButtonToken`、`DropdownButtonToken`、`OptionButtonToken`、`HyperLinkButtonToken`、`SubmitButtonToken`、`ResetButtonToken`、`FloatButtonToken` | Button (`733:46953`)、Link (`1041:55439`) |
| **2. 文本、搜索与自动补全** | 10 | `LineEditToken`、`SearchEditToken`、`TextAreaToken`、`TextBoxToken`、`NumericUpDownToken`、`OtpLineEditToken`、`MentionsToken`、`AutoCompleteToken`、`AutoCompleteSearchEditToken`、`AutoCompleteTextAreaToken` | Input field (`3622:84458`)、Search (`1114:53694`) |
| **3. 下拉与级联选择** | 5 | `ComboBoxToken`、`SelectToken`、`CascaderToken`、`TreeSelectToken`、`ButtonSpinnerToken` | Combo box (`3595:81748`)、Dropdown (`3595:82599`) |
| **4. 二值与多值选择** | 5 | `CheckBoxToken`、`RadioButtonToken`、`ToggleSwitchToken`、`SegmentedToken`、`SliderToken` | Checkbox (`3590:81582`)、Radio (`3894:82006`)、Toggle (`6222:74504`)、Segmented (`7879:68072`) |
| **5. 标签页与分组容器** | 8 | `TabControlToken`、`TabStripToken`、`CardTabControlToken`、`CardTabStripToken`、`GroupBoxToken`、`SeparatorToken`、`ExpanderToken`、`CollapseToken` | Tab (`1114:53696`)、Toolbar (`1146:54150`)、Group header (`7985:87624`) |
| **6. 菜单与导航** | 6 | `MenuToken`、`ContextMenuToken`、`MenuFlyoutPresenterToken`、`MenuItemGroupToken`、`NavMenuToken`、`BreadcrumbToken` | Context menu (`7884:49935`) |
| **7. 树、列表与穿梭框** | 8 | `TreeViewToken`、`TreeViewFlyoutPresenterToken`、`ListBoxToken`、`ListViewToken`、`ListTransferToken`、`TreeTransferToken`、`TransferListViewToken`、`TransferTreeViewToken` | Tree (`1113:52835`) |
| **8. 弹层、对话框与提示** | 8 | `PopupToken`、`FlyoutHostToken`、`ArrowDecoratedBoxToken`、`DialogToken`、`MessageBoxToken`、`DrawerToken`、`ToolTipToken`、`PopupConfirmToken` | Popup (`58:8661`)、Dialog (`1041:54281`)、Tooltip (`459:39930` / `5410:77761` / `5389:83606`) |
| **9. 警告、通知与表单** | 7 | `AlertToken`、`MessageCardToken`、`NotificationCardToken`、`EmptyToken`、`ResultToken`、`TourToken`、`FormToken` | Alert (`3342:79586`)、Banner (`3346:81444`)、Notification (`51:7113`) |
| **10. 进度、加载与滚动条** | 7 | `ProgressBarToken`、`CircleProgressToken`、`DashboardProgressToken`、`StepsProgressBarToken`、`SpinToken`、`SkeletonToken`、`ScrollViewerToken` | Progress bar (`8075:77809`)、Loader (`1569:59168`)、Scrollbar (`2498:66606`) |
| **11. 窗口、标题栏与分隔条** | 6 | `WindowToken`、`WindowTitleBarToken`、`WindowTitleBarButtonToken`、`WindowTitleBarToggleButtonToken`、`SplitterToken`、`SplitViewToken` | Main window (`217:51116`)、Tool window (`1145:53999`) |
| **12. 日期与时间选择器** | 8 | `DatePickerToken`、`RangeDatePickerToken`、`DateViewerToken`、`RangeDateViewerToken`、`CalendarToken`、`LunarCalendarToken`、`TimePickerToken`、`RangeTimePickerToken` | 复用 Int Input 高度/焦点环与 Popup 表面 |
| **13. 标签、徽章与展示扩展** | 15 | `TagToken`、`CheckableTagToken`、`CountBadgeToken`、`DotBadgeToken`、`RibbonBadgeToken`、`CardToken`、`DescriptionsToken`、`PaginationToken`、`SimplePaginationToken`、`StatisticToken`、`StatisticCountUpToken`、`TimerStatisticToken`、`StepsToken`、`TimelineToken`、`RateToken` | 遵循 Int 语义色阶、圆角与 12/13px 字阶 |
| **14. 媒体与布局辅助扩展** | 11 | `AdornerLayerToken`、`AvatarGroupToken`、`BorderBeamToken`、`CarouselToken`、`CompactSpaceAddOnToken`、`ImagePreviewerToken`、`ImageGroupPreviewerToken`、`MarqueeLabelToken`、`QRCodeToken`、`SpaceToken`、`UploadToken` | 遵循 Int 中性表面与间距阶梯 |

---

## 3. 共享取值与控件角色

规则将控件专用值写入 `target.Own`。控件需要调整共有角色时，通过 `target.Global` 写入当前控件的 Map 或 Alias 值。按钮和选择控件在已生效的表面上推导前景，保留主题和作用域中显式配置的状态值。

- 按钮族共用品牌色、次要动作边框与尺寸阶梯。输入和下拉族复用语言层的输入框与弹层取值。
- 菜单、树和列表区分活跃与失焦选中态。标签页使用专用的活跃和失焦指示色。
- 窗口外框读取全局 `WindowFrameShadows`，窗口级 `FrameShadows` 可单独覆盖。Popup 和全屏标题栏浮层各有独立的阴影角色。 [窗口取值](../../../src/AtomUI.Desktop.Controls.Themes.Int/Window/WindowTokenRule.cs)
