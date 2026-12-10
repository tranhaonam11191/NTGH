# -*- coding: utf-8 -*-
import json
import subprocess

GSHEETS = r"C:\Users\letua\.gemini\antigravity\plugin_bin\gsheets\gsheets.exe"
SID = "1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo"

with open(r"D:\Projects_UNITY\NTGH2\ntgh\Tools\ArcSheet\KichBan_Lv7-15\uploaded_8_images.json", "r", encoding="utf-8") as f:
    uploaded = json.load(f)


def read_rng(rng):
    r = subprocess.run([GSHEETS, "readonly", "read", SID, rng, "--json"], capture_output=True, text=True, encoding="utf-8", check=True)
    return json.loads(r.stdout)


cat_rows = read_rng("Catalog_Images!A1:E100")
char_rows = read_rng("Characters!A1:N60")
dlg_rows = read_rng("Dialogues!A1:O250")

ops = []

# 1. Upsert 8 new images into Catalog_Images
existing_cat = {r[0].strip(): idx + 1 for idx, r in enumerate(cat_rows) if idx > 0 and r and r[0].strip()}
next_cat_row = len(cat_rows) + 1
for item in uploaded:
    iid = item["imageId"]
    row_num = existing_cat.get(iid)
    if not row_num:
        row_num = next_cat_row
        next_cat_row += 1
    formula = f'=IF(C{row_num}="","",IMAGE("https://drive.google.com/thumbnail?id="&C{row_num}&"&sz=w256"))'
    ops.append({
        "op": "write",
        "range": f"Catalog_Images!A{row_num}:E{row_num}",
        "data": [[iid, formula, item["driveFileId"], item["characterName"], item["note"]]]
    })

# 2. Update Characters: DauBu battle avatar -> dau_bu_tuc_gian_ao_trang, remove [THIẾU ẢNH] notes
for idx, r in enumerate(char_rows):
    if idx == 0 or not r:
        continue
    row_num = idx + 1
    cid = r[0].strip()
    if cid == "DauBu":
        ops.append({"op": "write", "range": f"Characters!C{row_num}", "data": [["dau_bu_tuc_gian_ao_trang"]]})
    if len(r) > 11 and "[THIẾU ẢNH]" in r[11]:
        clean_note = r[11].replace("[THIẾU ẢNH] ", "").replace("[THIẾU ẢNH]", "").strip()
        ops.append({"op": "write", "range": f"Characters!L{row_num}", "data": [[clean_note]]})

# 3. Update Dialogues: assign angry Dau Bu portraits to combat/tense scenes & clean [THIẾU ẢNH] stageDirection
updated_db = 0
for idx, r in enumerate(dlg_rows):
    if idx == 0 or len(r) < 11:
        continue
    row_num = idx + 1
    lv = r[0].strip()
    trig = r[2].strip()
    img_id = r[7].strip()
    speaker = r[9].strip()
    content = r[10].strip()
    stage = r[14].strip() if len(r) > 14 else ""

    new_img = None
    if speaker == "Đầu Bự":
        if lv == "Level01" and (trig == "EnemyHealth" or "Không được đâu đại ca" in content):
            new_img = "dau_bu_tuc_gian_ao_trang"
        elif lv == "Level04":
            new_img = "dau_bu_tuc_gian_ao_trang"
        elif lv == "Level06" and "Em đã nghĩ kỹ" in content:
            new_img = "dau_bu_tuc_gian_ao_jean"
        elif lv in ("Level08", "Level09", "Level13"):
            new_img = "dau_bu_tuc_gian_ao_jean"
        elif lv == "Level14" and ("Là nó" in content or content.endswith("...")):
            new_img = "dau_bu_tuc_gian_vo_dai"
        elif lv == "Level15":
            if img_id == "dau_bu_l05_chung_ket" or "Tao giết mày" in content:
                new_img = "dau_bu_tuc_gian_vo_dai"
            elif "em sẽ không bỏ qua" in content:
                new_img = "dau_bu_tuc_gian_ao_jean"

    if new_img and new_img != img_id:
        ops.append({"op": "write", "range": f"Dialogues!H{row_num}", "data": [[new_img]]})
        updated_db += 1

    if "[THIẾU ẢNH]" in stage:
        clean_stage = stage.replace(" [THIẾU ẢNH]", "").replace("[THIẾU ẢNH] ", "").replace("[THIẾU ẢNH]", "").strip()
        ops.append({"op": "write", "range": f"Dialogues!O{row_num}", "data": [[clean_stage]]})

batch_path = r"D:\Projects_UNITY\NTGH2\ntgh\Tools\ArcSheet\KichBan_Lv7-15\gsheets_batch_images_update.json"
with open(batch_path, "w", encoding="utf-8") as f:
    json.dump(ops, f, ensure_ascii=False, indent=2)

print(f"Prepared {len(ops)} batch ops (DauBu combat lines updated: {updated_db})")
res = subprocess.run([GSHEETS, "mutate", "batch", SID, "-f", batch_path], capture_output=True, text=True, encoding="utf-8")
print(res.stdout)
if res.returncode != 0:
    print("ERR:", res.stderr)
    raise SystemExit(res.returncode)
