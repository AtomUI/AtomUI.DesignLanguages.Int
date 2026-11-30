# AtomUI.DesignLanguages.Int Agent Guide

本项目为 AtomUI 实现 JetBrains Int UI 设计语言。语言包和四个取值包由本仓维护，以已发布的 AtomUI **6.3.0** 和 Avalonia **12.1.6** 为首个基线。

## 工作入口

- 项目范围、包身份与依赖方向见 [架构](docs/architecture/overview.md)。
- 构建、包版本与发布见 [构建与发布规范](docs/engineering/build-and-release.md)。
- Token 契约、Figma 对标与真窗验收见 [验证规范](docs/engineering/validation.md)。
- 上游引用、许可证和分发声明见 [第三方声明](THIRD-PARTY-NOTICES.md)。

## 实现约束

- 用 AtomUI 公开 API 和官方生成器实现语言与取值。控件 Token 和共享 ControlTheme 由 AtomUI 控件包拥有，取值包只写取值规则。
- 新增或修改取值时记录官方 Figma 节点、平台实现键或 AtomUI 扩展依据。用一份权威记录保存验收数据，README 和任务记录链接到来源。
- 先验证相关模块和代表状态，再按实际影响执行打包、独立消费和 NativeAOT 检查。具体控件的验收驱动、日志和截图放在临时目录，验收后清理。研发方案、计划和进度的 Markdown 存在 `docs/developments/`。
- 6.x 系列版本开发与发布基线分支统一为 `release/6.0`。分支和 worktree 创建须先说明范围并获得用户回复「我同意」。提交、推送、打标签和发布按用户的明确授权执行。

跨仓取值维护是本项目批准的例外。上游控件包和本仓取值包仍保持同版本、精确依赖和 Token Schema 校验。 [AtomUI 6.3.0 设计语言规范](https://github.com/AtomUI/AtomUI/blob/582bc6004440bd6e8af3eef3c49c7c200a26b29c/docs/guides/theming/writing-design-languages.md)
