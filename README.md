# Huorong Network Block Rule Generator

[简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md) · [Downloads](https://github.com/2873tr6x/huorong-netblock-gen/releases)

A Windows desktop utility for generating Huorong 6.0 application network-control JSON. The app generates the file locally. You import it into Huorong to apply the rules.

## Use

1. Download `huorong-netblock-gen-win.zip` from Releases and extract the entire ZIP. Keep the language folders beside `HuorongNetBlock.exe`.
2. Run `HuorongNetBlock.exe`. Select or drag in one or more `.exe` files.
3. Select **Export JSON**, then import the file from Huorong's application network-control settings. The rules contain absolute paths, so those paths must match on the computer that imports them.

The app uses WPF and requires .NET Framework 4.7.2 or a compatible newer 4.x runtime. It uses your Windows display language for Simplified Chinese, Traditional Chinese, or English and falls back to English for other languages. Windows supplies the standard file dialogs.

## Build

On Windows, install Visual Studio or Visual Studio Build Tools with the .NET desktop build workload and the .NET Framework 4.7.2 Developer Pack. Run this from a Developer PowerShell at the repository root.

```powershell
msbuild HuorongNetBlock.csproj /t:Rebuild /p:Configuration=Release
```

The executable and Chinese language resources are under `bin/Release/`. GitHub Actions builds pull requests and pushes to `main`. Pushing a `v*` tag builds the release ZIP and publishes it with a SHA-256 checksum.

## Project

This is an independent utility for Huorong. See [Contributing](CONTRIBUTING.md), [Security](SECURITY.md), [Changelog](CHANGELOG.md), and the [MIT license](LICENSE).
