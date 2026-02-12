# SBOMToPatchDecisionSuite

這個資料夾包含 10 個可立即放上 GitHub 的小作品（以 .NET 為主，搭配少量 Python）：
- 主題一：軟體供應鏈安全（SBOM/SLSA/簽章/政策閘門）
- 主題二：AI 驅動供應鏈風險評分（baseline → GNN/LLM-RAG）

## 專案清單

01. `sbom-lite-dotnet` - 讀取 .NET 的 packages.lock.json，輸出簡化版 SBOM（JSON）與 baseline 差異報告（Markdown）。適合放在 CI 產生供應鏈清單並做版本差異追蹤。
02. `trivy-policy-gate` - 把弱點掃描從「看報告」變成「可自動化決策」。依照門檻（Critical/High）與例外清單（含到期日/理由）判斷是否阻擋 pipeline。
03. `dependency-graph-exporter` - 把相依關係輸出成 DOT（Graphviz）或 JSON，供後續風險評分（AI）與視覺化使用。
04. `secure-config-linter` - 掃描 appsettings.json / .env / YAML 等，檢查常見弱設定：硬編碼金鑰、debug 開啟、缺少安全 header、允許任意 CORS 等，輸出修正建議。
05. `jwt-minimal-api` - 提供可直接移植的 API 範本：JWT 驗證、基本 Rate Limit、輸出安全 header、健康檢查與結構化 logging。
06. `audit-log-api` - 示範如何建立 audit log：每次關鍵操作都寫入不可變更的事件記錄（event），含使用者、時間、IP、request id、變更內容摘要。
07. `rag-patch-advisor` - 用本地文件庫（CVE/advisory/內規）做檢索，生成「引用式」修補建議草稿。預設用 TF‑IDF 檢索（免重依賴），可選接 OpenAI/本地模型。
08. `risk-score-baseline` - 把 CVSS、維護活躍度、更新頻率、相依深度等特徵轉成風險分數，輸出 Top‑N 修補優先清單。先做 baseline，後續可延伸到 GNN。
09. `cve-advisory-toolkit` - 將 CVE JSON、GitHub Security Advisory 或手動蒐集資料整理成統一格式，建立本地索引（SQLite），供 RAG/報表使用。
10. `security-results-dashboard` - 讀取掃描結果與 policy gate 的輸出，提供簡單的 dashboard（本地或部署）。用 Streamlit 讓展示更直覺。

> 使用方式：每個 repo 都有 README.md（本機執行與 Docker）。
