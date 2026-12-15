# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v8.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [Vision.csproj](#visioncsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 14 | 5 need upgrade |
| Total Code Files | 34 |  |
| Total Code Files with Incidents | 19 |  |
| Total Lines of Code | 11077 |  |
| Total Number of Issues | 5083 |  |
| Estimated LOC to modify | 5057+ | at least 45.7% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [Vision.csproj](#visioncsproj) | net48 | 🟡 Medium | 10 | 5057 | 14 | 5057+ | ClassicWinForms, Sdk Style = False |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 9 | 64.3% |
| ⚠️ Incompatible | 1 | 7.1% |
| 🔄 Upgrade Recommended | 4 | 28.6% |
| ***Total NuGet Packages*** | ***14*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 3475 | High - Require code changes |
| 🟡 Source Incompatible | 1582 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 15029 |  |
| ***Total APIs Analyzed*** | ***20086*** |  |

### Binding Redirect Configuration

| Severity | Count | Description |
| :--- | :---: | :--- |
| 🟡Potential | 14 | May cause issues in certain scenarios |
| ***Total Binding Issues*** | ***14*** | ***Across 1 project(s)*** |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| DocumentFormat.OpenXml | 3.5.1 |  | [Vision.csproj](#visioncsproj) | ✅Compatible |
| DocumentFormat.OpenXml.Framework | 3.5.1 |  | [Vision.csproj](#visioncsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 10.0.10 | 8.0.0 | [Vision.csproj](#visioncsproj) | 建议升级 NuGet 包 |
| SunnyUI | 3.9.9 | 3.0.8 | [Vision.csproj](#visioncsproj) | ⚠️NuGet 包不兼容 |
| SunnyUI.Common | 3.9.9 |  | [Vision.csproj](#visioncsproj) | ✅Compatible |
| System.Buffers | 4.6.1 |  | [Vision.csproj](#visioncsproj) | 框架引用中包含 NuGet 包功能 |
| System.IO.Pipelines | 10.0.10 | 8.0.0 | [Vision.csproj](#visioncsproj) | 建议升级 NuGet 包 |
| System.Memory | 4.6.3 |  | [Vision.csproj](#visioncsproj) | 框架引用中包含 NuGet 包功能 |
| System.Numerics.Vectors | 4.6.1 |  | [Vision.csproj](#visioncsproj) | 框架引用中包含 NuGet 包功能 |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 |  | [Vision.csproj](#visioncsproj) | ✅Compatible |
| System.Text.Encodings.Web | 10.0.10 | 8.0.0 | [Vision.csproj](#visioncsproj) | 建议升级 NuGet 包 |
| System.Text.Json | 10.0.10 | 8.0.6 | [Vision.csproj](#visioncsproj) | 建议升级 NuGet 包 |
| System.Threading.Tasks.Extensions | 4.6.3 |  | [Vision.csproj](#visioncsproj) | 框架引用中包含 NuGet 包功能 |
| System.ValueTuple | 4.6.2 |  | [Vision.csproj](#visioncsproj) | 框架引用中包含 NuGet 包功能 |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 3475 | 68.7% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |
| GDI+ / System.Drawing | 1578 | 31.2% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms Legacy Controls | 164 | 3.2% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| Legacy Configuration System | 2 | 0.0% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Drawing.GraphicsUnit | 290 | 5.7% | Source Incompatible |
| T:System.Drawing.FontStyle | 290 | 5.7% | Source Incompatible |
| T:System.Drawing.Font | 290 | 5.7% | Source Incompatible |
| T:System.Windows.Forms.DockStyle | 219 | 4.3% | Binary Incompatible |
| T:System.Drawing.ContentAlignment | 204 | 4.0% | Source Incompatible |
| F:System.Drawing.GraphicsUnit.Point | 145 | 2.9% | Source Incompatible |
| M:System.Drawing.Font.#ctor(System.String,System.Single,System.Drawing.FontStyle,System.Drawing.GraphicsUnit,System.Byte) | 145 | 2.9% | Source Incompatible |
| P:System.Windows.Forms.Control.Name | 137 | 2.7% | Binary Incompatible |
| T:System.Windows.Forms.SizeType | 136 | 2.7% | Binary Incompatible |
| F:System.Drawing.FontStyle.Regular | 132 | 2.6% | Source Incompatible |
| P:System.Windows.Forms.Control.Size | 127 | 2.5% | Binary Incompatible |
| P:System.Windows.Forms.Control.TabIndex | 124 | 2.5% | Binary Incompatible |
| P:System.Windows.Forms.Control.Location | 124 | 2.5% | Binary Incompatible |
| T:System.Windows.Forms.Cursor | 110 | 2.2% | Binary Incompatible |
| P:System.Windows.Forms.Control.Font | 107 | 2.1% | Binary Incompatible |
| T:System.Windows.Forms.Padding | 100 | 2.0% | Binary Incompatible |
| T:System.Windows.Forms.Control.ControlCollection | 73 | 1.4% | Binary Incompatible |
| P:System.Windows.Forms.Control.Controls | 73 | 1.4% | Binary Incompatible |
| P:System.Windows.Forms.Control.Dock | 73 | 1.4% | Binary Incompatible |
| M:System.Windows.Forms.Control.ControlCollection.Add(System.Windows.Forms.Control) | 72 | 1.4% | Binary Incompatible |
| T:System.Windows.Forms.AnchorStyles | 72 | 1.4% | Binary Incompatible |
| P:System.Windows.Forms.Control.MinimumSize | 71 | 1.4% | Binary Incompatible |
| F:System.Windows.Forms.DockStyle.Fill | 70 | 1.4% | Binary Incompatible |
| T:System.Windows.Forms.Cursors | 55 | 1.1% | Binary Incompatible |
| P:System.Windows.Forms.Control.Cursor | 55 | 1.1% | Binary Incompatible |
| T:System.Windows.Forms.TableLayoutControlCollection | 55 | 1.1% | Binary Incompatible |
| P:System.Windows.Forms.TableLayoutPanel.Controls | 55 | 1.1% | Binary Incompatible |
| M:System.Windows.Forms.TableLayoutControlCollection.Add(System.Windows.Forms.Control,System.Int32,System.Int32) | 55 | 1.1% | Binary Incompatible |
| F:System.Drawing.ContentAlignment.MiddleLeft | 51 | 1.0% | Source Incompatible |
| P:System.Windows.Forms.Label.Text | 48 | 0.9% | Binary Incompatible |
| F:System.Windows.Forms.SizeType.Percent | 47 | 0.9% | Binary Incompatible |
| T:System.Windows.Forms.TabPage | 44 | 0.9% | Binary Incompatible |
| P:System.Windows.Forms.Cursors.Hand | 41 | 0.8% | Binary Incompatible |
| P:System.Windows.Forms.Control.ForeColor | 41 | 0.8% | Binary Incompatible |
| T:System.Windows.Forms.RowStyle | 41 | 0.8% | Binary Incompatible |
| M:System.Windows.Forms.RowStyle.#ctor(System.Windows.Forms.SizeType,System.Single) | 41 | 0.8% | Binary Incompatible |
| T:System.Windows.Forms.TableLayoutRowStyleCollection | 41 | 0.8% | Binary Incompatible |
| P:System.Windows.Forms.TableLayoutPanel.RowStyles | 41 | 0.8% | Binary Incompatible |
| M:System.Windows.Forms.TableLayoutRowStyleCollection.Add(System.Windows.Forms.RowStyle) | 41 | 0.8% | Binary Incompatible |
| M:System.Windows.Forms.Padding.#ctor(System.Int32,System.Int32,System.Int32,System.Int32) | 39 | 0.8% | Binary Incompatible |
| P:System.Windows.Forms.Label.TextAlign | 35 | 0.7% | Binary Incompatible |
| T:System.Windows.Forms.DataGridViewTextBoxColumn | 35 | 0.7% | Binary Incompatible |
| T:System.Windows.Forms.Panel | 34 | 0.7% | Binary Incompatible |
| M:System.Windows.Forms.Control.ResumeLayout(System.Boolean) | 32 | 0.6% | Binary Incompatible |
| M:System.Windows.Forms.Control.SuspendLayout | 32 | 0.6% | Binary Incompatible |
| P:System.Windows.Forms.Control.Margin | 31 | 0.6% | Binary Incompatible |
| T:System.Windows.Forms.ColumnStyle | 27 | 0.5% | Binary Incompatible |
| M:System.Windows.Forms.ColumnStyle.#ctor(System.Windows.Forms.SizeType,System.Single) | 27 | 0.5% | Binary Incompatible |
| T:System.Windows.Forms.TableLayoutColumnStyleCollection | 27 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.TableLayoutPanel.ColumnStyles | 27 | 0.5% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;Vision.csproj</b><br/><small>net48</small>"]
    click P1 "#visioncsproj"

```

## Project Details

<a id="visioncsproj"></a>
### Vision.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net8.0-windows
- **SDK-style**: False
- **Project Kind:** ClassicWinForms
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 43
- **Number of Files with Incidents**: 19
- **Lines of Code**: 11077
- **Estimated LOC to modify**: 5057+ (at least 45.7% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Vision.csproj"]
        MAIN["<b>⚙️&nbsp;Vision.csproj</b><br/><small>net48</small>"]
        click MAIN "#visioncsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 3475 | High - Require code changes |
| 🟡 Source Incompatible | 1582 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 15029 |  |
| ***Total APIs Analyzed*** | ***20086*** |  |

#### Binding Redirect Configuration

| Rule | Severity | Details | Recommendation |
| :--- | :---: | :--- | :--- |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers DocumentFormat.OpenXml (referenced v3.5.1.0, package v3.5.1) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers DocumentFormat.OpenXml.Framework (referenced v3.5.1.0, package v3.5.1) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers Microsoft.Bcl.AsyncInterfaces (referenced v10.0.0.10, package v10.0.10) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers SunnyUI (referenced v3.9.9.0, package v3.9.9) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers SunnyUI.Common (referenced v3.9.9.0, package v3.9.9) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Buffers (referenced v4.0.5.0, package v4.6.1) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.IO.Pipelines (referenced v10.0.0.10, package v10.0.10) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Memory (referenced v4.0.5.0, package v4.6.3) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Numerics.Vectors (referenced v4.1.6.0, package v4.6.1) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Runtime.CompilerServices.Unsafe (referenced v6.0.3.0, package v6.1.2) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Text.Encodings.Web (referenced v10.0.0.10, package v10.0.10) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Text.Json (referenced v10.0.0.10, package v10.0.10) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.Threading.Tasks.Extensions (referenced v4.2.4.0, package v4.6.3) | Add a binding redirect for the missing assembly. |
| Missing binding redirect for referenced assembly | 🟡Potential | Manual redirects exist but none covers System.ValueTuple (referenced v4.0.5.0, package v4.6.2) | Add a binding redirect for the missing assembly. |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Configuration System | 2 | 0.0% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| Windows Forms Legacy Controls | 164 | 3.2% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| GDI+ / System.Drawing | 1578 | 31.2% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms | 3475 | 68.7% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

