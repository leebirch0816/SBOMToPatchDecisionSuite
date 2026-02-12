# secure-config-linter

掃描 appsettings.json / .env / YAML 等，檢查常見弱設定：硬編碼金鑰、debug 開啟、缺少安全 header、允許任意 CORS 等，輸出修正建議。

## 快速開始

```bash
# 建置
 dotnet build

# 執行
 dotnet run -- --說明
```
