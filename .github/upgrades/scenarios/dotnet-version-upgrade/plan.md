# .NET 版本升级计划

## Overview

**Target**: 将 Vision 解决方案从 .NET Framework 4.8 升级到 .NET 8 Windows（`net8.0-windows`）。
**Scope**: 1 个 ClassicWinForms 项目，约 43 个文件、11,077 行代码；包含 SDK-style 转换、NuGet 包更新、API 迁移、配置清理和完整验证。

### Selected Strategy
**All-At-Once** — 所有项目在单次整体操作中升级。
**Rationale**: 解决方案只有 1 个项目、无项目依赖，整体升级比分层迁移更直接。

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | 单项目且无项目依赖图，适合一次性升级。 |
| Project Approach | In-place | ClassicWinForms 应用无并行消费者或 System.Web 迁移需求。 |
| Unsupported Packages | Resolve Inline | 仅发现 1 个不兼容包，适合在本次升级中直接处理。 |
| Unsupported API Handling | Fix Inline | 直接修复已识别的 API 变化，不遗留桩代码。 |
| Assembly Binding Redirects | Remove Binding Redirects | SDK-style/.NET 8 使用新的程序集解析机制。 |

## Tasks

### 01-prerequisites: 验证 .NET 8 SDK 与升级前基线

验证目标 SDK 已安装、global.json（如存在）兼容 .NET 8，并记录当前项目文件、包管理方式和可用测试基线。该任务不改变项目目标框架，确保后续转换具备可验证的工具链和基线。

**Done when**: .NET 8 SDK 验证通过；global.json（如存在）兼容；升级前基线和可用测试项目已记录；PowerShell 验证结果写入任务进度。

---

### 02-sdk-style-conversion: 将 Vision 转换为 SDK-style

将 `Vision.csproj` 从旧式 .NET Framework WinForms 项目转换为 SDK-style，同时保留当前 `net48` 目标作为结构转换边界。迁移现有显式文件、资源、程序集引用、`packages.config`/NuGet 引用、生成事件和 WinForms 设计器设置，避免把结构变化与 TFM/API 变化混在同一验证边界中。

**Done when**: `Vision.csproj` 为 SDK-style；现有源文件、资源和项目功能引用均保留；NuGet 引用转换完成；项目仍能在结构转换边界恢复并构建，且无新增警告。

---

### 03-upgrade-vision: 将 Vision 升级到 .NET 8 并修复包与代码兼容性

将 `Vision` 的目标框架更新为 `net8.0-windows`，更新目标框架内置或建议的 NuGet 包，内联处理 SunnyUI 不兼容问题，并清理不再适用的程序集绑定重定向。根据评估中的 Windows Forms、System.Drawing、旧式控件和配置系统问题，保留必要的桌面功能并修复所有编译错误、警告及源代码/API 兼容性问题。

**Done when**: 项目目标为 `net8.0-windows`；包引用可还原且不存在不兼容包阻塞；旧式 binding redirect 已按确认选项清理；项目及其全部源代码无编译错误和警告；必要的 WinForms/GDI+ 功能引用保持可用。

---

### 04-final-validation: 执行完整解决方案构建与可用测试

对升级后的解决方案执行默认配置的完整构建，运行发现的全部可用测试项目或测试程序集，并检查生成物、NuGet 还原结果和剩余升级风险。对无法自动执行的桌面运行时验证记录清晰的人工验证事项。

**Done when**: `Vision.sln` 构建成功且无错误、无警告；所有可用测试通过或已记录明确失败原因；剩余风险、未自动验证事项和修改文件均写入最终任务进度。
