import argparse, os, json
from fastapi import FastAPI
from pydantic import BaseModel
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.metrics.pairwise import cosine_similarity

DATA_PATH = os.environ.get("DOCS_JSON", "docs.json")

def load_docs():
    if not os.path.exists(DATA_PATH):
        sample = [
            {"id":"CVE-EXAMPLE-1","text":"Example advisory: upgrade package X to >= 1.2.3. Mitigation: disable feature Y."},
            {"id":"POLICY-1","text":"Internal policy: Critical vulnerabilities must be patched within 7 days unless exception approved."},
        ]
        with open(DATA_PATH,"w",encoding="utf-8") as f:
            json.dump(sample,f,ensure_ascii=False,indent=2)
    with open(DATA_PATH,"r",encoding="utf-8") as f:
        return json.load(f)

docs = load_docs()
corpus = [d["text"] for d in docs]
vec = TfidfVectorizer(stop_words=None)
X = vec.fit_transform(corpus)

app = FastAPI(title="rag-patch-advisor")

class Query(BaseModel):
    question: str
    top_k: int = 3

@app.post("/ask")
def ask(q: Query):
    qv = vec.transform([q.question])
    sims = cosine_similarity(qv, X).flatten()
    top = sims.argsort()[::-1][: q.top_k]
    ctx = [{"id": docs[i]["id"], "score": float(sims[i]), "text": docs[i]["text"]} for i in top]
    draft = "修補建議草稿（需人工確認）：\\n"
    draft += "- 先確認受影響的套件/版本範圍，優先升級到官方建議版本。\\n"
    draft += "- 若短期無法升級，採取暫時性 mitigation（關閉功能/降低曝露面）並申請例外（含到期日）。\\n"
    return {"draft": draft, "citations": ctx}

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--serve", action="store_true")
    args = ap.parse_args()
    if args.serve:
        import uvicorn
        uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=False)
    else:
        print("Run: python main.py --serve")

if __name__ == "__main__":
    main()
