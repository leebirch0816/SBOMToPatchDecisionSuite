import argparse, json, math, os
from datetime import datetime, timezone

def score(item):
    # very simple baseline scoring
    cvss = float(item.get("cvss", 0))
    depth = int(item.get("transitive_depth", 0))
    maint = float(item.get("maintainer_activity", 0.5))  # 0..1 (higher is better)
    # higher CVSS + deeper dependency + lower maint activity => higher risk
    return cvss * 10 + depth * 2 + (1 - maint) * 10

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--in", dest="inp", default="features.json", help="input json list")
    ap.add_argument("--top", type=int, default=10)
    args = ap.parse_args()

    if not os.path.exists(args.inp):
        sample = [
            {"package":"A", "cvss":9.8, "transitive_depth":3, "maintainer_activity":0.2},
            {"package":"B", "cvss":7.5, "transitive_depth":1, "maintainer_activity":0.8},
        ]
        with open(args.inp,"w",encoding="utf-8") as f:
            json.dump(sample,f,ensure_ascii=False,indent=2)

    data = json.load(open(args.inp,"r",encoding="utf-8"))
    ranked = sorted(data, key=score, reverse=True)[:args.top]
    out = {"generatedAt": datetime.now(timezone.utc).isoformat().replace("+00:00", "Z"), "top": [
        {"package": x["package"], "risk": round(score(x),2), "features": x} for x in ranked
    ]}
    json.dump(out, open("risk-top.json","w",encoding="utf-8"), ensure_ascii=False, indent=2)
    print("Wrote risk-top.json")

if __name__ == "__main__":
    main()
