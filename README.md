# Astra Launcher

Windows x64 桌面启动器，基于 [FufuLauncher](https://github.com/CodeCubist/FufuLauncher) 开发。当前源码对应 Astra Launcher 1.7.3.1。

主界面包含本地时间、分时问候和启动动画。顶部悬浮条显示时间、帧率及 Astra Launcher 标识。

## 工程说明

- 主工程位于 [FufuLauncher/FufuLauncher.csproj](FufuLauncher/FufuLauncher.csproj)，沿用上游工程名。
- 主程序使用 WinUI 3 和 .NET 8，SDK 选择见 [global.json](FufuLauncher/global.json)。
- [Astra.iss](Astra.iss) 是当前版本的 Inno Setup 安装脚本，需要事先准备完整的 Payload 目录。仅执行 dotnet publish 会漏掉部分界面资源。
- 原项目文档见 [上游说明](README-upstream.md) 和 [中文说明](README-CN.md)。其中的功能及下载地址对应上游版本。

## 作者与贡献者

- **[N0FillRanked](https://github.com/N0FillRanked)** 负责 Astra Launcher 的开发与维护。
- **ChatGPT（OpenAI Codex）** 作为 AI 编程助手，协助代码修改、构建验证和安装包制作。
- **[CodeCubist](https://github.com/CodeCubist) 与 FufuLauncher 开发团队** 开发了上游项目 FufuLauncher。

## 许可

保留上游 [MIT 许可证](LICENSE) 和原作者署名。第三方组件与素材的许可请分别核对。
