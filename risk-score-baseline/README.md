# risk-score-baseline

把 CVSS、維護活躍度、更新頻率、相依深度等特徵轉成風險分數，輸出 Top‑N 修補優先清單。先做 baseline，後續可延伸到 GNN。

## Setup

```bash
python -m venv .venv
# Windows: .venv\Scripts\activate
# macOS/Linux: source .venv/bin/activate
pip install -r requirements.txt
```

## 執行方式

```bash
python main.py --說明
```
