# 火絨網路封鎖規則產生器

[English](README.md) · [简体中文](README.zh-Hans.md) · [下載](https://github.com/2873tr6x/huorong-netblock-gen/releases)

在 Windows 上為火絨 6.0 的程式連網控制產生 JSON 規則。程式在本機產生檔案，匯入火絨後套用規則。

## 使用

1. 從 GitHub Releases 下載並完整解壓縮 `huorong-netblock-gen-win.zip`。將語言資料夾與 `HuorongNetBlock.exe` 放在一起。
2. 執行 `HuorongNetBlock.exe`，選擇或拖入一個以上的 `.exe` 檔案。
3. 按 **匯出 JSON**，再從火絨的程式連網控制設定中匯入。規則使用絕對路徑，匯入電腦上的程式路徑必須與規則一致。

程式使用 WPF，需要 .NET Framework 4.7.2 或相容的較新 4.x 執行階段。介面會依 Windows 顯示語言自動採用簡體中文、繁體中文或英文，其他語言會回退至英文。標準檔案對話框由 Windows 提供。

## 編譯

在 Windows 上安裝含 .NET 桌面建置工作負載的 Visual Studio 或 Visual Studio Build Tools，以及 .NET Framework 4.7.2 Developer Pack。從儲存庫根目錄的 Developer PowerShell 執行下列命令。

```powershell
msbuild HuorongNetBlock.csproj /t:Rebuild /p:Configuration=Release
```

執行檔與中文資源位於 `bin/Release/`。推送 `v*` 標籤會由 GitHub Actions 編譯並發布 ZIP 和 SHA-256 校驗檔。

這是獨立工具，採用 [MIT 授權](LICENSE)。
