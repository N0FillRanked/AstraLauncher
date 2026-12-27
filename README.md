# Astra Launcher

Windows x64 桌面启动器，基于 [FufuLauncher](https://github.com/CodeCubist/FufuLauncher) 开发。当前源码对应 Astra Launcher alpha-v0.0.2。


## 工程说明

- 主工程位于 [FufuLauncher/FufuLauncher.csproj](FufuLauncher/FufuLauncher.csproj)，沿用上游工程名。
- 主程序使用 WinUI 3 和 .NET 8，SDK 选择见 [global.json](FufuLauncher/global.json)。
- [Astra.iss](Astra.iss) 是当前版本的 Inno Setup 安装脚本，需要事先准备完整的 Payload 目录。仅执行 dotnet publish 会漏掉部分界面资源。
- 原项目文档见 [上游说明](README-upstream.md) 和 [中文说明](README-CN.md)。其中的功能及下载地址对应上游版本。
- 本版加入周一至周日的本地游玩统计、时钟彩蛋、元旦和春节问候。移除了社区页面、云同步和独立更新器。插件由各自的代码控制联网行为。

## 作者与贡献者

- **[N0FillRanked](https://github.com/N0FillRanked)** 基于 FufuLauncher 开源代码开发并维护 Astra Launcher，Codex 协助修改代码、验证构建和制作安装包。
- **[CodeCubist](https://github.com/CodeCubist) 与 FufuLauncher 开发团队** 开发了上游项目 FufuLauncher。

## 许可

保留上游 [MIT 许可证](LICENSE) 和原作者署名。第三方组件与素材的许可请分别核对。
