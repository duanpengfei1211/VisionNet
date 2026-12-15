# 01-prerequisites: 验证 .NET 8 SDK 与升级前基线

验证目标 SDK 已安装、global.json（如存在）兼容 .NET 8，并记录当前项目文件、包管理方式和可用测试基线。该任务不改动项目目标框架，确保后续转换具备可验证的工具链和基线。

## Research Findings
- 解决方案包含 1 个项目：`Vision.csproj`，路径位于仓库根目录，无项目到项目引用。
- 当前项目为旧式非 SDK-style WinForms 项目，目标框架为 `v4.8`，使用 `packages.config` 管理 14 个 NuGet 包。
- 已发现 `App.config`、多个 WinForms Designer `.resx`/设计器相关源文件，以及 x64 平台配置；后续构建应优先使用 Visual Studio MSBuild。
- 未发现 `global.json`，.NET 8 SDK 验证通过。
- 未发现独立测试项目（`*test*.csproj`/`*tests*.csproj`）。
- 基线项目路径：`Vision.csproj`；后续 SDK 转换前应使用 MSBuild 记录当前构建结果。

## Done when
- .NET 8 SDK 验证通过；global.json（如存在）兼容；升级前基线和可用测试项目已记录；PowerShell 验证结果写入任务进度。
