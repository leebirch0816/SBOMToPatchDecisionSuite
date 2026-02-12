# sbom-lite-dotnet

讀取 .NET 的 packages.lock.json，輸出簡化版 SBOM（JSON）與 baseline 差異報告（Markdown）。適合放在 CI 產生供應鏈清單並做版本差異追蹤。

## 快速開始

```bash
# 建置
 dotnet build

# 執行
 dotnet run -- --說明
```
