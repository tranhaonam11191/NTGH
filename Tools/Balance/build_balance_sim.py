"""Sinh lại NTGH_Balance_Sim.xlsx: python Tools/Balance/build_balance_sim.py (cần openpyxl)."""
import os
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.comments import Comment
from openpyxl.formatting.rule import CellIsRule, FormulaRule
from openpyxl.worksheet.datavalidation import DataValidation

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "NTGH_Balance_Sim.xlsx")

F = "Arial"
BLUE = Font(name=F, color="0000FF")
BLACK = Font(name=F)
BOLD = Font(name=F, bold=True)
TITLE = Font(name=F, bold=True, size=14)
HDR = Font(name=F, bold=True, color="FFFFFF")
HDR_FILL = PatternFill("solid", fgColor="305496")
IN_FILL = PatternFill("solid", fgColor="FFF2CC")
SEC_FILL = PatternFill("solid", fgColor="D9E1F2")
thin = Side(style="thin", color="BFBFBF")
BOX = Border(left=thin, right=thin, top=thin, bottom=thin)
CENTER = Alignment(horizontal="center", vertical="center", wrap_text=True)

wb = Workbook()

# ---------------------------------------------------------------- Thông số
ws = wb.active
ws.title = "ThongSo"
ws["A1"] = "NTGH – Thông số balance"
ws["A1"].font = TITLE
ws["A2"] = "Ô nền vàng chữ xanh = thông số được sửa. Mọi sheet khác tự tính lại."
ws["A2"].font = Font(name=F, italic=True)

rows = [
    ("Nhịp trận", None, None),
    ("sec_per_move", "Thời gian mỗi nước đi (giây)", 4, "Ước lượng; đo lại khi playtest"),
    ("enemy_interval", "Chu kỳ đánh của địch (giây)", 16.7, "Code hiện tại: thanh giảm 0.06/giây → 1/0.06 ≈ 16.7s"),
    ("target_min", "Thời lượng màn thường mục tiêu – tối thiểu (giây)", 60, "Theo benchmark phiên 5–6 phút, 3–4 màn/phiên"),
    ("target_max", "Thời lượng màn thường mục tiêu – tối đa (giây)", 90, ""),
    ("Kiểu match mỗi nước", None, None),
    ("p3", "Tỉ lệ nước ăn 3 ô", 1.0, "Mặc định 100% ăn 3 ô như bảng đã thống nhất"),
    ("p4", "Tỉ lệ nước ăn 4 ô", 0.0, ""),
    ("p5", "Tỉ lệ nước ăn 5+ ô", 0.0, "p3+p4+p5 nên = 100%"),
    ("m3", "Hệ số match 3", 1.0, ""),
    ("m4", "Hệ số match 4", 1.5, ""),
    ("m5", "Hệ số match 5+", 2.0, ""),
    ("cascade", "Số match cascade thêm trung bình mỗi nước", 0.0, "Mỗi cascade tính như 1 match 3 (×hệ số match 3). Thực tế ~0.1–0.2"),
    ("Đường cong sức mạnh", None, None),
    ("E1", "E Arc 1 (Công bộ đồ đầy đủ chuẩn)", 14, "Dùng để tính HP địch"),
    ("growth", "Tăng trưởng mỗi arc", 1.4, "×1.4 mỗi arc"),
    ("moves_normal", "Số nước mục tiêu – màn thường", 18, "HP địch = số nước × E"),
    ("moves_boss", "Số nước mục tiêu – boss", 35, ""),
    ("Người chơi (giá trị Arc 1, tự nhân theo arc)", None, None),
    ("char_atk", "Attack nhân vật", 7, "Đậu Bự"),
    ("weapon_atk", "Vũ khí (Công)", 4, "Kiếm gỗ bậc 1"),
    ("char_def", "Defence nhân vật (Thủ gốc)", 3, ""),
    ("player_hp", "HP người chơi", 100, ""),
    ("Thẻ (giá trị Arc 1)", None, None),
    ("card_passive", "Thẻ Thường trực: +Công", 2, ""),
    ("card_rhythm", "Thẻ Nhịp: damage mỗi lần kích", 4, ""),
    ("rhythm_every", "Thẻ Nhịp: kích mỗi N nước", 2, "Không nhân theo arc"),
    ("card_counter", "Thẻ Phản công: damage mỗi lần địch đánh", 8, ""),
    ("card_support", "Thẻ Support: +Thủ", 3, ""),
    ("max_attack_cards", "Số thẻ Attack tối đa", 2, ""),
    ("max_cards", "Tổng số ô thẻ", 4, ""),
    ("Địch", None, None),
    ("hits_to_die", "Số đòn địch để hạ người chơi đủ đồ (Thủ gốc)", 7.5, "Damage địch = HP người chơi / số đòn"),
    ("boss_atk_mult", "Hệ số Công boss", 1.2, ""),
    ("floor_pct", "Sàn damage nhận (% Công địch)", 0.2, "Damage nhận = MAX(sàn, Công địch − Thủ)"),
    ("Kinh tế", None, None),
    ("gold_per_win", "Vàng mỗi trận thắng (không xem QC)", 350, "CurrencyConfig.json: battle_win_base"),
]
ref = {}
r = 4
for item in rows:
    if item[1] is None:
        ws.cell(r, 1, item[0]).font = BOLD
        for c in range(1, 4):
            ws.cell(r, c).fill = SEC_FILL
        r += 1
        continue
    key, label, val, note = item
    ws.cell(r, 1, label).font = BLACK
    c = ws.cell(r, 2, val)
    c.font = BLUE
    c.fill = IN_FILL
    c.border = BOX
    if key in ("p3", "p4", "p5", "floor_pct"):
        c.number_format = "0%"
    ws.cell(r, 3, note).font = Font(name=F, color="808080")
    ref[key] = f"ThongSo!$B${r}"
    r += 1
ws.column_dimensions["A"].width = 52
ws.column_dimensions["B"].width = 12
ws.column_dimensions["C"].width = 70

# Derived: average multiplier
r += 1
ws.cell(r, 1, "Tính ra").font = BOLD
for c in range(1, 4):
    ws.cell(r, c).fill = SEC_FILL
r += 1
ws.cell(r, 1, "Hệ số damage trung bình mỗi nước").font = BLACK
ws.cell(r, 2, f"={ref['p3']}*{ref['m3']}+{ref['p4']}*{ref['m4']}+{ref['p5']}*{ref['m5']}+{ref['cascade']}*{ref['m3']}")
ws.cell(r, 2).number_format = "0.00"
ws.cell(r, 3, "Bằng Σ(tỉ lệ × hệ số) + cascade × hệ số match 3").font = Font(name=F, color="808080")
ref["avg_mult"] = f"ThongSo!$B${r}"
r += 1
ws.cell(r, 1, "Số đòn địch mỗi nước đi").font = BLACK
ws.cell(r, 2, f"={ref['sec_per_move']}/{ref['enemy_interval']}")
ws.cell(r, 2).number_format = "0.000"
ref["hits_per_move"] = f"ThongSo!$B${r}"

# ---------------------------------------------------------------- Arc
wa = wb.create_sheet("Arc")
wa["A1"] = "Bảng chỉ số theo arc (tự tính từ ThongSo)"
wa["A1"].font = TITLE
heads = ["Arc", "Hệ số arc", "E", "Attack NV", "Vũ khí", "Thủ gốc", "HP người chơi",
         "Thẻ Thường trực", "Thẻ Nhịp", "Thẻ Phản công", "Thẻ Support",
         "HP địch thường", "HP boss", "Damage địch / đòn", "Công địch thường", "Công boss",
         "Công đủ đồ (2 Thường trực)"]
for i, h in enumerate(heads, 1):
    c = wa.cell(3, i, h)
    c.font = HDR
    c.fill = HDR_FILL
    c.alignment = CENTER
    c.border = BOX
wa.row_dimensions[3].height = 45
ARC_FIRST = 4
N_ARC = 8
for k in range(N_ARC):
    rr = ARC_FIRST + k
    wa.cell(rr, 1, k + 1).font = BOLD
    wa.cell(rr, 2, f"={ref['growth']}^(A{rr}-1)").number_format = "0.00"
    wa.cell(rr, 3, f"=ROUND({ref['E1']}*B{rr},0)")
    wa.cell(rr, 4, f"=ROUND({ref['char_atk']}*B{rr},0)")
    wa.cell(rr, 5, f"=ROUND({ref['weapon_atk']}*B{rr},0)")
    wa.cell(rr, 6, f"=ROUND({ref['char_def']}*B{rr},0)")
    wa.cell(rr, 7, f"=ROUND({ref['player_hp']}*B{rr},0)")
    wa.cell(rr, 8, f"=MAX(1,ROUND({ref['card_passive']}*B{rr},0))")
    wa.cell(rr, 9, f"=MAX(1,ROUND({ref['card_rhythm']}*B{rr},0))")
    wa.cell(rr, 10, f"=MAX(1,ROUND({ref['card_counter']}*B{rr},0))")
    wa.cell(rr, 11, f"=MAX(1,ROUND({ref['card_support']}*B{rr},0))")
    wa.cell(rr, 12, f"=ROUND({ref['moves_normal']}*C{rr},0)")
    wa.cell(rr, 13, f"=ROUND({ref['moves_boss']}*C{rr},0)")
    wa.cell(rr, 14, f"=G{rr}/{ref['hits_to_die']}").number_format = "0.0"
    wa.cell(rr, 15, f"=ROUND(N{rr}+F{rr},0)")
    wa.cell(rr, 16, f"=ROUND(O{rr}*{ref['boss_atk_mult']},0)")
    wa.cell(rr, 17, f"=D{rr}+E{rr}+2*H{rr}")
    for c in range(1, len(heads) + 1):
        wa.cell(rr, c).border = BOX
        wa.cell(rr, c).alignment = Alignment(horizontal="center")
        if c > 1:
            wa.cell(rr, c).font = BLACK
for i, w in enumerate([6, 9, 7, 9, 8, 8, 10, 10, 9, 10, 9, 10, 9, 10, 10, 9, 12], 1):
    wa.column_dimensions[wa.cell(3, i).column_letter].width = w
wa.freeze_panes = "B4"
ARC_LAST = ARC_FIRST + N_ARC - 1

def arc_col(col):
    return f"Arc!${col}${ARC_FIRST}:${col}${ARC_LAST}"

# ---------------------------------------------------------------- Mô phỏng
wm = wb.create_sheet("MoPhong")
wm["A1"] = "Mô phỏng build – số nước, thời gian, thắng/thua"
wm["A1"].font = TITLE
wm["A2"] = ("Sửa các cột chữ xanh (Arc, Loại, Vũ khí, số thẻ). Số nước tính chính xác theo từng nước: "
            "damage(k) = k×Công×hệ số TB + Nhịp×INT(k/N) + Phản công×INT(k×giây/nước ÷ chu kỳ địch).")
wm["A2"].font = Font(name=F, italic=True)
mh = ["Build", "Arc", "Loại (Thường/Boss)", "Vũ khí (1/0)", "Số thẻ Thường trực", "Số thẻ Nhịp", "Số thẻ Phản công", "Số thẻ Support",
      "Hợp lệ?", "Công", "Thủ", "HP địch", "Công địch", "Damage/nước (match)", "Số nước", "Thời gian (giây)",
      "Số đòn địch", "Damage nhận / đòn", "HP người chơi", "HP còn lại", "Kết quả", "Trong khung giờ?"]
for i, h in enumerate(mh, 1):
    c = wm.cell(4, i, h)
    c.font = HDR
    c.fill = HDR_FILL
    c.alignment = CENTER
    c.border = BOX
wm.row_dimensions[4].height = 45

builds = [
    ("Không gì cả", 1, "Thường", 0, 0, 0, 0, 0),
    ("Không vũ khí + 2 Support", 1, "Thường", 0, 0, 0, 0, 2),
    ("Chỉ vũ khí", 1, "Thường", 1, 0, 0, 0, 0),
    ("Vũ khí + 1 Thường trực", 1, "Thường", 1, 1, 0, 0, 0),
    ("Vũ khí + 2 Thường trực", 1, "Thường", 1, 2, 0, 0, 0),
    ("Vũ khí + 2 Nhịp", 1, "Thường", 1, 0, 2, 0, 0),
    ("Vũ khí + 2 Phản công", 1, "Thường", 1, 0, 0, 2, 0),
    ("Vũ khí + 2 Thường trực + 2 Support", 1, "Thường", 1, 2, 0, 0, 2),
    ("Boss – chỉ vũ khí", 1, "Boss", 1, 0, 0, 0, 0),
    ("Boss – vũ khí + 2 Thường trực", 1, "Boss", 1, 2, 0, 0, 0),
    ("Boss – vũ khí + 2 Phản công", 1, "Boss", 1, 0, 0, 2, 0),
    ("Boss – vũ khí + 2 TT + 2 Support", 1, "Boss", 1, 2, 0, 0, 2),
    ("Arc 2 – đủ đồ", 2, "Thường", 1, 2, 0, 0, 2),
    ("Arc 3 – đủ đồ", 3, "Thường", 1, 2, 0, 0, 2),
    ("Arc 5 – đủ đồ", 5, "Thường", 1, 2, 0, 0, 2),
    ("Arc 5 – boss, 1 TT + 1 PC + 2 Support", 5, "Boss", 1, 1, 0, 1, 2),
]
N_EXTRA = 8  # blank rows for user builds
FIRST = 5
MAXK = 600
dv_type = DataValidation(type="list", formula1='"Thường,Boss"', allow_blank=False)
dv_bin = DataValidation(type="whole", operator="between", formula1="0", formula2="1")
wm.add_data_validation(dv_type)
wm.add_data_validation(dv_bin)

for idx in range(len(builds) + N_EXTRA):
    rr = FIRST + idx
    if idx < len(builds):
        vals = builds[idx]
    else:
        vals = (f"Build tự chọn {idx - len(builds) + 1}", 1, "Thường", 1, 0, 0, 0, 0)
    for ci, v in enumerate(vals, 1):
        c = wm.cell(rr, ci, v)
        c.font = BLUE
        c.fill = IN_FILL
    dv_type.add(f"C{rr}")
    dv_bin.add(f"D{rr}")

    def A(col):  # lookup arc table column by arc number
        return f"INDEX({arc_col(col)},$B{rr})"

    boss = f'($C{rr}="Boss")'
    # I Hợp lệ
    wm.cell(rr, 9, f'=IF(AND($E{rr}+$F{rr}+$G{rr}<={ref["max_attack_cards"]},$E{rr}+$F{rr}+$G{rr}+$H{rr}<={ref["max_cards"]}),"OK","Quá số thẻ")')
    # J Công
    wm.cell(rr, 10, f"={A('D')}+$D{rr}*{A('E')}+$E{rr}*{A('H')}")
    # K Thủ
    wm.cell(rr, 11, f"={A('F')}+$H{rr}*{A('K')}")
    # L HP địch
    wm.cell(rr, 12, f"=IF({boss},{A('M')},{A('L')})")
    # M Công địch
    wm.cell(rr, 13, f"=IF({boss},{A('P')},{A('O')})")
    # N damage per move from matches
    wm.cell(rr, 14, f"=$J{rr}*{ref['avg_mult']}")
    wm.cell(rr, 14).number_format = "0.0"
    # O moves: count k in 1..MAXK where cumulative dmg < HP, +1
    ks = f"ROW($1:${MAXK})"
    dmg_k = (f"{ks}*$N{rr}"
             f"+$F{rr}*{A('I')}*INT({ks}/{ref['rhythm_every']})"
             f"+$G{rr}*{A('J')}*INT({ks}*{ref['sec_per_move']}/{ref['enemy_interval']})")
    wm.cell(rr, 15, f"=MIN({MAXK},SUMPRODUCT(--(({dmg_k})<$L{rr}))+1)")
    # P time
    wm.cell(rr, 16, f"=$O{rr}*{ref['sec_per_move']}")
    wm.cell(rr, 16).number_format = "0"
    # Q enemy hits during fight
    wm.cell(rr, 17, f"=INT($P{rr}/{ref['enemy_interval']})")
    # R damage taken per hit
    wm.cell(rr, 18, f"=MAX(ROUNDUP($M{rr}*{ref['floor_pct']},0),$M{rr}-$K{rr})")
    # S player hp
    wm.cell(rr, 19, f"={A('G')}")
    # T hp left
    wm.cell(rr, 20, f"=$S{rr}-$Q{rr}*$R{rr}")
    # U result
    wm.cell(rr, 21, f'=IF($T{rr}>0,"Thắng","Thua")')
    # V within target window (normal only)
    wm.cell(rr, 22, f'=IF({boss},"–",IF(AND($P{rr}>={ref["target_min"]},$P{rr}<={ref["target_max"]}),"Đạt",IF($P{rr}<{ref["target_min"]},"Quá nhanh","Quá chậm")))')
    for c in range(1, len(mh) + 1):
        cell = wm.cell(rr, c)
        cell.border = BOX
        if c > 1:
            cell.alignment = Alignment(horizontal="center")
        if c > 8:
            cell.font = BLACK

LAST = FIRST + len(builds) + N_EXTRA - 1
green = PatternFill("solid", fgColor="C6EFCE")
red = PatternFill("solid", fgColor="FFC7CE")
amber = PatternFill("solid", fgColor="FFEB9C")
wm.conditional_formatting.add(f"U{FIRST}:U{LAST}", CellIsRule(operator="equal", formula=['"Thắng"'], fill=green))
wm.conditional_formatting.add(f"U{FIRST}:U{LAST}", CellIsRule(operator="equal", formula=['"Thua"'], fill=red))
wm.conditional_formatting.add(f"V{FIRST}:V{LAST}", CellIsRule(operator="equal", formula=['"Đạt"'], fill=green))
wm.conditional_formatting.add(f"V{FIRST}:V{LAST}", CellIsRule(operator="equal", formula=['"Quá nhanh"'], fill=amber))
wm.conditional_formatting.add(f"V{FIRST}:V{LAST}", CellIsRule(operator="equal", formula=['"Quá chậm"'], fill=amber))
wm.conditional_formatting.add(f"I{FIRST}:I{LAST}", CellIsRule(operator="notEqual", formula=['"OK"'], fill=red))

widths = [34, 6, 11, 9, 10, 8, 10, 9, 10, 7, 6, 8, 8, 10, 8, 9, 8, 10, 9, 9, 8, 11]
for i, w in enumerate(widths, 1):
    wm.column_dimensions[wm.cell(4, i).column_letter].width = w
wm.freeze_panes = "B5"

note_r = LAST + 2
notes = [
    "Ghi chú:",
    "• Số nước là số nước tối thiểu để HP địch về 0; tính lũy kế cả thẻ Nhịp và Phản công theo thời gian.",
    "• Thẻ Phản công kích khi địch đánh: số lần = INT(k × giây/nước ÷ chu kỳ địch).",
    "• Kết quả giả định người chơi không thua giữa chừng: so HP còn lại sau toàn bộ số đòn địch trong trận.",
    "• Hệ số match 4 trong code nên làm tròn xuống (Công × 1.5); sheet dùng hệ số trung bình nên không làm tròn từng nước.",
    "• Chỉ số mọi arc = giá trị Arc 1 × tăng trưởng^(arc−1), làm tròn.",
]
for i, t in enumerate(notes):
    c = wm.cell(note_r + i, 1, t)
    c.font = BOLD if i == 0 else Font(name=F, color="595959")

exec(open(os.path.join(HERE, "daubu_sheets.py"), encoding="utf-8").read())

wb.active = wb.sheetnames.index("DauBu_Man")
wb.save(OUT)
print(OUT, FIRST, LAST)
