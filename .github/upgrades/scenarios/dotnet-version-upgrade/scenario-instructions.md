# .NET 版本升级

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net8.0
- **Scope**: Vision.sln 中的全部项目及项目依赖
- **Shell**: PowerShell
- **Commit Strategy**: Manual（工作区不是 Git 仓库）

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place

### Compatibility
- Unsupported Packages: Resolve Inline (1 个不兼容包)
- Unsupported API Handling: Fix Inline

### Modernization
- Assembly Binding Redirects: Remove Binding Redirects

## Strategy
**Selected**: All-at-Once
**Rationale**: 解决方案只有 1 个 ClassicWinForms 项目，依赖图为空，适合一次性升级。

### Execution Constraints
- 按单次整体升级执行，不引入依赖层级或分阶段迁移。
- SDK-style 转换与目标框架升级保持独立的验证边界。
- 在整体升级任务中更新项目文件、NuGet 包并直接修复 API 兼容性问题。
- 升级完成后必须执行完整解决方案构建，并修复所有错误和警告。
- 构建成功后运行所有可用测试，并记录无法自动验证的运行时风险。

## Decisions
- 使用 .NET 8 LTS 作为目标框架，保留必要功能并完成项目文件、NuGet 包和代码迁移。
- 严格执行评估、计划、研究门、任务验证、构建和可用测试流程。
