# 02-sdk-style-conversion: 将 Vision 转换为 SDK-style

将 `Vision.csproj` 从旧式 .NET Framework WinForms 项目转换为 SDK-style，同时保留当前 `net48` 目标作为结构转换边界。迁移现有显式文件、资源、程序集引用、`packages.config`/NuGet 引用、生成事件和 WinForms 设计器设置，避免把结构变化与 TFM/API 变化混在同一验证边界中。

## Research Findings
- 拓扑工具返回单一项目 `Vision.csproj`，无项目引用，因此按单项目顺序转换。
- 评估确认：`SDK-style=False`、`ClassicWinForms`、当前 `net48`；项目有 43 个文件、5083 个评估事件，其中 3475 个二进制不兼容、1582 个源代码不兼容。
- 项目使用根目录 `packages.config`，包含 14 个包；转换工具应将其迁移为 PackageReference，转换阶段保持版本不变。
- 评估涉及 WinForms、GDI+/System.Drawing、旧式 WinForms 控件和 `ApplicationSettingsBase`；这些问题属于后续 TFM/API 任务，不在本结构转换任务中提前修复。
- 项目包含 App.config、WinForms Designer 文件和 x64 Debug/Release 配置；转换后必须保留资源、启动项、平台目标和程序集行为。
- 包定义位置由 `get_project_dependencies` 确认为 `packages.config`，未发现中央包管理文件。

## Conversion Constraints
- 只进行项目格式转换，不修改 TargetFramework/TargetFrameworkVersion。
- 不升级或替换包版本；包迁移保持当前版本，后续任务再按确认选项处理。
- 使用专用 SDK-style 转换工具，不手工重写项目 XML。

**Done when**: `Vision.csproj` 为 SDK-style；现有源文件、资源和项目功能引用均保留；NuGet 引用转换完成；项目仍能在结构转换边界恢复并构建，且无新增警告。
