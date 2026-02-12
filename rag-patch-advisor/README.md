# rag-patch-advisor

用本地文件庫（CVE/advisory/內規）做檢索，生成「引用式」修補建議草稿。預設用 TF‑IDF 檢索（免重依賴），可選接 OpenAI/本地模型。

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
