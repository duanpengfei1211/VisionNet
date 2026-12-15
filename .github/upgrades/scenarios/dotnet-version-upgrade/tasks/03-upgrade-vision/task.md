# 03-upgrade-vision: 将 Vision 升级到 .NET 8 并修复包与代码兼容性

将 `Vision` 的目标框架更新为 `net8.0-windows`，更新目标框架内置或建议的 NuGet 包，内联处理 SunnyUI 不兼容问题，并清理不再适用的程序集绑定重定向。根据评估中的 Windows Forms、System.Drawing、旧式控件和配置系统问题，保留必要的桌面功能并修复所有编译错误、警告及源代码/API 兼容性问题。

**Done when**: 项目目标为 `net8.0-windows`；包引用可还原且不存在不兼容包阻塞；旧式 binding redirect 已按确认选项清理；项目及其全部源代码无编译错误和警告；必要的 WinForms/GDI+ 功能引用保持可用。
