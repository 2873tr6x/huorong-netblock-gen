# 火绒联网阻止规则生成器

[English](README.md) · [繁體中文](README.zh-Hant.md) · [下载](https://github.com/2873tr6x/huorong-netblock-gen/releases)

在 Windows 上为火绒 6.0 的程序联网控制生成 JSON 规则。程序在本机生成文件，导入火绒后应用规则。

## 使用

1. 从 GitHub Releases 下载并完整解压 `huorong-netblock-gen-win.zip`。将语言文件夹与 `HuorongNetBlock.exe` 放在一起。
2. 运行 `HuorongNetBlock.exe`，选择或拖入一个或多个 `.exe` 文件。
3. 点击 **导出 JSON**，然后在火绒的程序联网控制设置中导入。规则使用绝对路径，导入电脑上的程序路径必须与规则一致。

程序使用 WPF，需要 .NET Framework 4.7.2 或兼容的较新 4.x 运行时。界面根据 Windows 显示语言自动使用简体中文、繁体中文或英文，其他语言回退到英文。标准文件对话框由 Windows 提供。

## 编译

在 Windows 上安装含 .NET 桌面生成工作负载的 Visual Studio 或 Visual Studio Build Tools，以及 .NET Framework 4.7.2 Developer Pack。在仓库根目录的 Developer PowerShell 中运行以下命令。

```powershell
msbuild HuorongNetBlock.csproj /t:Rebuild /p:Configuration=Release
```

可执行文件与中文资源位于 `bin/Release/`。推送 `v*` 标签会由 GitHub Actions 编译并发布 ZIP 和 SHA-256 校验文件。

这是一个独立工具，采用 [MIT 授权](LICENSE)。
