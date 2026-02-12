import json, os
import streamlit as st

st.title("Security Results Dashboard")
scan = st.file_uploader("Upload scan/policy result JSON", type=["json"])

if scan:
    data = json.load(scan)
    st.write("Raw:", data)
    if "top" in data:
        st.subheader("Top Risks")
        st.table([{"package": x["package"], "risk": x["risk"]} for x in data["top"]])
else:
    st.info("Tip: You can use output from risk-score-baseline (risk-top.json).")
