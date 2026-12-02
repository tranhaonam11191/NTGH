# Chạy bên trong build_balance_sim.py (dùng chung wb, ref, style).
# Sheet thống kê Arc Đầu Bự: màn/boss, thẻ, đồ, nhân vật, damage.
from openpyxl.utils import get_column_letter

GRAY = Font(name=F, color="808080")


def header(ws, row, heads, widths=None):
    for i, h in enumerate(heads, 1):
        c = ws.cell(row, i, h)
        c.font = HDR
        c.fill = HDR_FILL
        c.alignment = CENTER
        c.border = BOX
    ws.row_dimensions[row].height = 42
    if widths:
        for i, w in enumerate(widths, 1):
            ws.column_dimensions[get_column_letter(i)].width = w


def put(ws, r, c, v, inp=False, fmt=None, center=True):
    cell = ws.cell(r, c, v)
    cell.font = BLUE if inp else BLACK
    if inp:
        cell.fill = IN_FILL
    cell.border = BOX
    cell.alignment = Alignment(horizontal="center" if center else "left", vertical="center")
    if fmt:
        cell.number_format = fmt
    return cell


def notes_block(ws, r, lines):
    for t in lines:
        ws.cell(r, 1, t).font = BOLD if t.endswith(":") else GRAY
        r += 1
    return r


# ------------------------------------------------------------- DB_The
wt = wb.create_sheet("DB_The")
wt["A1"] = "Thẻ đồng đội – chỉ số cũ / mới (Arc Đầu Bự)"
wt["A1"].font = TITLE
wt["A2"] = "Sửa cột 'Giá trị mới'. Công = +Công thường trực; Thủ = +Thủ (trừ thẳng vào mỗi đòn nhận)."
wt["A2"].font = Font(name=F, italic=True)
header(wt, 3, ["ID", "Tên thẻ", "Loại", "Kích hoạt", "Giá trị cũ (code hiện tại)", "Giá trị mới",
               "Nguồn nhận (người chơi)", "Giá vàng", "Số màn địch dùng"],
       [18, 16, 8, 12, 14, 11, 44, 10, 12])
cards = [
    ("tm_a_dung", "A Dũng", "Thủ", 8, 3, "Thẻ mặc định – phát sau khi mở Đội Hình (thắng màn 3)", 0),
    ("tm_han_han", "Hân Hân", "Thủ", 6, 3, "Cố định ở màn 3; thẻ giới thiệu nhận sau màn 3", 0),
    ("tm_tieu_dien_ho", "Tiếu Diện Hổ", "Thủ", 10, 4, "Story-only – arc này chỉ phe địch dùng", 0),
    ("tm_dieu_duong", "Diệu Dương", "Thủ", 12, 5, "Shop Đội Hình (mở sau màn 5)", 350),
    ("tm_tran_hao_nam", "Trần Hạo Nam", "Công", 18, 2, "Thưởng thoại màn 3 / thẻ giới thiệu, dùng từ màn 4", 0),
    ("tm_dai_thien_nhi", "Đại Thiên Nhị", "Công", 20, 2, "Thưởng thoại màn 5", 0),
    ("tm_thai_tu", "Thái Tử", "Công", 25, 3, "Story-only – arc này chỉ phe địch dùng", 0),
    ("tm_qua_den", "Quạ Đen", "Công", 35, 3, "Shop Đội Hình (mở sau màn 5)", 800),
]
CARD_FIRST = 4
CARD_LAST = CARD_FIRST + len(cards) - 1
for i, (cid, name, typ, old, new, src, price) in enumerate(cards):
    r = CARD_FIRST + i
    put(wt, r, 1, cid, center=False)
    put(wt, r, 2, name, center=False).font = BOLD
    put(wt, r, 3, typ)
    put(wt, r, 4, "Thường trực")
    put(wt, r, 5, old)
    put(wt, r, 6, new, inp=True)
    put(wt, r, 7, src, center=False)
    put(wt, r, 8, price, fmt="#,##0;-;-")
    # filled after DauBu_Man columns are known
CARD_NAMES = f"DB_The!$B${CARD_FIRST}:$B${CARD_LAST}"
CARD_VALS = f"DB_The!$F${CARD_FIRST}:$F${CARD_LAST}"
notes_block(wt, CARD_LAST + 2, [
    "Ghi chú:",
    "• Giá vàng lấy từ Resources/Data/CurrencyConfig.json. Thái Tử có giá 400 nhưng là thẻ storyOnly.",
    "• Giới hạn đề xuất: tối đa 2 thẻ Công, tổng 4 ô thẻ.",
    "• Thẻ địch đang dùng (và linkedCard của địch) bị khóa với người chơi ở màn đó (LevelData.GetPlayerTeammateLock).",
    "• Thẻ Thủ của địch trừ vào damage người chơi gây ra theo cùng công thức MAX(sàn, damage − Thủ).",
])

# ------------------------------------------------------------- DB_DoDung
wd = wb.create_sheet("DB_DoDung")
wd["A1"] = "Vũ khí & Outfit – chỉ số cũ / mới"
wd["A1"].font = TITLE
header(wd, 3, ["ID", "Tên", "Loại", "Chỉ số cũ (code hiện tại)", "Chỉ số mới", "Đơn vị", "Giá vàng"],
       [22, 22, 10, 16, 11, 10, 10])
gear = [
    ("Katana", "Kiếm Nhật", "Vũ khí", 15, 3, "+Công", 300),
    ("MaLoan", "Mã Loan", "Vũ khí", 30, 5, "+Công", 600),
    ("outfit_lv1_tucuu", "Đồ Bán Báo", "Outfit", 50, 20, "+HP", 0),
    ("outfit_lv2_hongcon", "Áo Khoác Đường Phố", "Outfit", 150, 50, "+HP", 500),
    ("outfit_lv3_songhoa", "Áo Khoác Da", "Outfit", 320, 90, "+HP", 1200),
    ("outfit_lv4_nhilo", "Vest Xanh Navy", "Outfit", 600, 150, "+HP", 2500),
    ("outfit_lv5_longdau", "Vest Long Đầu", "Outfit", 1200, 250, "+HP", 5000),
]
GEAR_FIRST = 4
GEAR_LAST = GEAR_FIRST + len(gear) - 1
for i, (gid, name, typ, old, new, unit, price) in enumerate(gear):
    r = GEAR_FIRST + i
    put(wd, r, 1, gid, center=False)
    put(wd, r, 2, name, center=False).font = BOLD
    put(wd, r, 3, typ)
    put(wd, r, 4, old)
    put(wd, r, 5, new, inp=True)
    put(wd, r, 6, unit)
    put(wd, r, 7, price, fmt="#,##0;-;-")
GEAR_NAMES = f"DB_DoDung!$B${GEAR_FIRST}:$B${GEAR_LAST}"
GEAR_VALS = f"DB_DoDung!$E${GEAR_FIRST}:$E${GEAR_LAST}"
notes_block(wd, GEAR_LAST + 2, [
    "Ghi chú:",
    "• Chỉ số cũ: BattleLoadout.ResolveWeaponBonusAttack (katana 15, maloan 30) và subtitle outfit (+50…+1200 HP).",
    "• Đề xuất bỏ suy luận từ id/subtitle, thêm field chỉ số vào SelectableItemEntry hoặc CurrencyConfig.",
    "• Người chơi bắt đầu không có vũ khí, mặc Đồ Bán Báo.",
])

# ------------------------------------------------------------- DB_NhanVat
wn = wb.create_sheet("DB_NhanVat")
wn["A1"] = "Nhân vật người chơi & cấu hình mặc định"
wn["A1"].font = TITLE
header(wn, 3, ["Asset", "Tên", "Vai trò trong arc", "Attack cũ", "HP cũ", "Defence cũ",
               "Attack mới", "HP mới", "Defence mới"],
       [22, 16, 44, 10, 8, 11, 11, 9, 12])
chars = [
    ("DauBu", "Đầu Bự", "Người chơi màn 1, 3, 4, 6–9", 7, 100, 5, 7, 100, 2),
    ("ADung", "A Dũng", "Người chơi màn 2 (địch màn 5 nên tách asset riêng)", 12, 100, 5, 8, 100, 2),
    ("DaiThienNhi", "Đại Thiên Nhị", "Người chơi màn 5", 11, 110, 5, 9, 110, 2),
]
CH_FIRST = 4
CH_LAST = CH_FIRST + len(chars) - 1
for i, row in enumerate(chars):
    r = CH_FIRST + i
    for c, v in enumerate(row, 1):
        put(wn, r, c, v, inp=c >= 7, center=c > 3)
    wn.cell(r, 2).font = BOLD
CH_NAMES = f"DB_NhanVat!$B${CH_FIRST}:$B${CH_LAST}"


def ch_col(col):
    return f"DB_NhanVat!${col}${CH_FIRST}:${col}${CH_LAST}"


r = CH_LAST + 2
wn.cell(r, 1, "Cấu hình mặc định & mốc mở khóa").font = BOLD
for c in range(1, 4):
    wn.cell(r, c).fill = SEC_FILL
defaults = [
    ("Thẻ Support mặc định", "A Dũng",
     f'="+"&INDEX({CARD_VALS},MATCH("A Dũng",{CARD_NAMES},0))&" Thủ – phát sau khi nhận thẻ giới thiệu (sau màn 3)"'),
    ("Thẻ giới thiệu (sau màn 3)", "Hân Hân, Trần Hạo Nam", "TeammateFeatureGate.IntroCardIds"),
    ("Màn 1–2", "Không thẻ", "LevelData.overridePlayerTeammates = true, danh sách rỗng"),
    ("Màn 3", "Cố định Hân Hân", "LevelData.fixedPlayerTeammates"),
    ("Mở Đội Hình", "Sau màn 3", "TeammateFeatureGate.SquadUnlockAfterLevelNumber"),
    ("Mở Shop thẻ", "Sau màn 5", "TeammateFeatureGate.ShopUnlockAfterLevelNumber"),
    ("Vũ khí mặc định", "(không có)", "Kiếm Nhật mua được sau màn 1 (300 vàng)"),
    ("Outfit mặc định", "Đồ Bán Báo",
     f'="+"&INDEX({GEAR_VALS},MATCH("Đồ Bán Báo",{GEAR_NAMES},0))&" HP"'),
    ("Vàng khởi đầu", 0, "CurrencyConfig: starting_gold"),
]
for i, (k, v, note) in enumerate(defaults):
    rr = r + 1 + i
    wn.cell(rr, 1, k).font = BLACK
    put(wn, rr, 2, v)
    wn.cell(rr, 3, note).font = GRAY

# ------------------------------------------------------------- DauBu_Man
wl = wb.create_sheet("DauBu_Man", 0)
wl["A1"] = "Arc Đầu Bự – thống kê màn, boss, thẻ, damage"
wl["A1"].font = TITLE
wl["A2"] = ("Kit người chơi = bộ đồ kỳ vọng theo vàng tích lũy (350/trận, không xem QC, chỉ mua đồ chiến đấu). "
            "Ô chữ xanh sửa được; tên vũ khí/outfit/thẻ phải khớp sheet DB_*. "
            "Cột 'Không Support' = cùng kit nhưng bỏ hết thẻ Thủ.")
wl["A2"].font = Font(name=F, italic=True)

# (key, header, width, is_input, group)
COLS = [
    ("lv", "Màn", 5, False, "Màn"),
    ("name", "Tên màn", 26, False, "Màn"),
    ("type", "Loại", 9, True, "Màn"),
    ("gold", "Vàng tích lũy trước màn", 10, False, "Màn"),
    ("squad", "Đội hình", 14, False, "Người chơi – kit kỳ vọng"),
    ("pchar", "Nhân vật", 13, True, "Người chơi – kit kỳ vọng"),
    ("pw", "Vũ khí", 11, True, "Người chơi – kit kỳ vọng"),
    ("po", "Outfit", 18, True, "Người chơi – kit kỳ vọng"),
    ("pa1", "Thẻ Công 1", 13, True, "Người chơi – kit kỳ vọng"),
    ("pa2", "Thẻ Công 2", 13, True, "Người chơi – kit kỳ vọng"),
    ("ps1", "Thẻ Thủ 1", 11, True, "Người chơi – kit kỳ vọng"),
    ("ps2", "Thẻ Thủ 2", 11, True, "Người chơi – kit kỳ vọng"),
    ("buy", "Mua trước màn", 24, True, "Người chơi – kit kỳ vọng"),
    ("newc", "Thẻ mới nhận", 20, True, "Người chơi – kit kỳ vọng"),
    ("C", "Công", 7, False, "Người chơi – chỉ số"),
    ("T", "Thủ", 6, False, "Người chơi – chỉ số"),
    ("HP", "HP", 6, False, "Người chơi – chỉ số"),
    ("ename", "Địch", 12, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("easset", "Asset đề xuất", 17, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("elink", "Thẻ đại diện (linkedCard)", 12, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("eatk", "Attack gốc", 8, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("ew", "Vũ khí", 11, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("edef", "Defence gốc", 8, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("ea1", "Thẻ Công 1", 11, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("ea2", "Thẻ Công 2", 11, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("es1", "Thẻ Thủ 1", 12, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("es2", "Thẻ Thủ 2", 12, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("ehp", "HP", 7, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("eiv", "Chu kỳ đánh (giây)", 9, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("est", "Đánh ngay khi vào trận (1/0)", 10, True, "Địch (đề xuất 1 asset riêng mỗi màn)"),
    ("eC", "Công địch", 8, False, "Địch – chỉ số"),
    ("eT", "Thủ địch", 7, False, "Địch – chỉ số"),
    ("kit", "Kit hợp lệ?", 12, False, "Địch – chỉ số"),
    ("dmg", "Damage / nước", 8, False, "Trận đấu (có Support)"),
    ("mv", "Số nước", 7, False, "Trận đấu (có Support)"),
    ("t", "Thời gian (giây)", 9, False, "Trận đấu (có Support)"),
    ("hits", "Số đòn địch", 8, False, "Trận đấu (có Support)"),
    ("tk", "Damage nhận / đòn", 9, False, "Trận đấu (có Support)"),
    ("left", "HP còn", 8, False, "Trận đấu (có Support)"),
    ("res", "Kết quả", 8, False, "Trận đấu (có Support)"),
    ("tk0", "Damage nhận / đòn", 9, False, "Không Support"),
    ("left0", "HP còn", 8, False, "Không Support"),
    ("res0", "Kết quả", 8, False, "Không Support"),
    ("sup", "Support", 10, False, "Không Support"),
]
CI = {k: i + 1 for i, (k, *_r) in enumerate(COLS)}
CL = {k: get_column_letter(v) for k, v in CI.items()}
header(wl, 4, [c[1] for c in COLS], [c[2] for c in COLS])
# group header row
start = 1
for i in range(1, len(COLS) + 1):
    g = COLS[i - 1][4]
    nxt = COLS[i][4] if i < len(COLS) else None
    if nxt != g:
        if i > start:
            wl.merge_cells(start_row=3, start_column=start, end_row=3, end_column=i)
        c = wl.cell(3, start, g)
        c.font = BOLD
        c.fill = SEC_FILL
        c.alignment = CENTER
        start = i + 1

LV = [
    dict(lv=1, name="Sạp báo nhỏ ven đường", type="Tutorial", squad="Cố định: không thẻ",
         pchar="Đầu Bự", pw="", po="Đồ Bán Báo", pa1="", pa2="", ps1="", ps2="", buy="—", newc="—",
         ename="Tường Chảy", easset="TuongChay_L1", elink="", eatk=6, ew="", edef=0,
         ea1="", ea2="", es1="", es2="", ehp=70, eiv=16.7, est=1),
    dict(lv=2, name="Công đạo của Quạ Đen", type="Thường", squad="Cố định: không thẻ",
         pchar="A Dũng", pw="Kiếm Nhật", po="Đồ Bán Báo", pa1="", pa2="", ps1="", ps2="",
         buy="Kiếm Nhật (300)", newc="—",
         ename="Tường Chảy", easset="TuongChay_L2", elink="", eatk=9, ew="Kiếm Nhật", edef=0,
         ea1="", ea2="", es1="", es2="", ehp=130, eiv=16.7, est=0),
    dict(lv=3, name="Người cũ dưới đèn đường", type="Thường", squad="Cố định: Hân Hân",
         pchar="Đầu Bự", pw="Kiếm Nhật", po="Đồ Bán Báo", pa1="", pa2="", ps1="Hân Hân", ps2="",
         buy="—", newc="Trần Hạo Nam (thưởng thoại)",
         ename="Trần Hạo Nam", easset="TranHaoNam_L3", elink="Trần Hạo Nam", eatk=12, ew="Kiếm Nhật", edef=0,
         ea1="", ea2="", es1="", es2="", ehp=140, eiv=15, est=0),
    dict(lv=4, name="Món nợ 80.000", type="Thường", squad="Đội hình",
         pchar="Đầu Bự", pw="Mã Loan", po="Đồ Bán Báo", pa1="Trần Hạo Nam", pa2="", ps1="Hân Hân", ps2="A Dũng",
         buy="Mã Loan (600)", newc="Hân Hân, Trần Hạo Nam, A Dũng (mở Đội Hình)",
         ename="A Lạc", easset="ALac_L4", elink="", eatk=17, ew="Kiếm Nhật", edef=0,
         ea1="", ea2="", es1="Tiếu Diện Hổ", es2="", ehp=150, eiv=15, est=0),
    dict(lv=5, name="Thập Nhị Đê Hồng Hưng", type="Boss", squad="Đội hình (khóa A Dũng)",
         pchar="Đại Thiên Nhị", pw="Mã Loan", po="Áo Khoác Đường Phố", pa1="Trần Hạo Nam", pa2="Đại Thiên Nhị",
         ps1="Hân Hân", ps2="", buy="Áo Khoác Đường Phố (500)", newc="Đại Thiên Nhị (thưởng thoại)",
         ename="A Dũng", easset="ADung_L5_Boss", elink="A Dũng", eatk=17, ew="Kiếm Nhật", edef=0,
         ea1="Thái Tử", ea2="", es1="Tiếu Diện Hổ", es2="", ehp=310, eiv=14, est=1),
    dict(lv=6, name="Hắc Hổ Quyền Quán", type="Thường", squad="Đội hình (khóa A Dũng)",
         pchar="Đầu Bự", pw="Mã Loan", po="Áo Khoác Đường Phố", pa1="Trần Hạo Nam", pa2="Đại Thiên Nhị",
         ps1="Diệu Dương", ps2="Hân Hân", buy="Diệu Dương (350) – shop mở", newc="—",
         ename="Quạ Đen", easset="QuaDen_L6", elink="Quạ Đen", eatk=25, ew="Kiếm Nhật", edef=0,
         ea1="", ea2="", es1="Tiếu Diện Hổ", es2="A Dũng", ehp=155, eiv=15, est=0),
    dict(lv=7, name="Giỏ hoa từ Đài Loan", type="Thường", squad="Đội hình",
         pchar="Đầu Bự", pw="Mã Loan", po="Áo Khoác Đường Phố", pa1="Trần Hạo Nam", pa2="Đại Thiên Nhị",
         ps1="Diệu Dương", ps2="Hân Hân", buy="Tích vàng", newc="—",
         ename="Cửu Ca", easset="CuuCa_L7", elink="", eatk=26, ew="Kiếm Nhật", edef=0,
         ea1="Thái Tử", ea2="", es1="Tiếu Diện Hổ", es2="", ehp=215, eiv=13, est=0),
    dict(lv=8, name="Trở lại Hắc Hổ", type="Thường", squad="Đội hình (khóa A Dũng)",
         pchar="Đầu Bự", pw="Mã Loan", po="Áo Khoác Đường Phố", pa1="Trần Hạo Nam", pa2="Đại Thiên Nhị",
         ps1="Diệu Dương", ps2="Hân Hân", buy="Tích vàng", newc="—",
         ename="A Lạc", easset="ALac_L8", elink="", eatk=23, ew="Kiếm Nhật", edef=0,
         ea1="Thái Tử", ea2="", es1="Tiếu Diện Hổ", es2="A Dũng", ehp=160, eiv=12, est=0),
    dict(lv=9, name="Người còn đứng lại", type="Boss", squad="Đội hình (khóa Hân Hân)",
         pchar="Đầu Bự", pw="Mã Loan", po="Áo Khoác Đường Phố", pa1="Quạ Đen", pa2="Đại Thiên Nhị",
         ps1="Diệu Dương", ps2="A Dũng", buy="Quạ Đen (800)", newc="—",
         ename="Sát Thủ", easset="SatThu_L9_Boss", elink="", eatk=20, ew="Kiếm Nhật", edef=0,
         ea1="Thái Tử", ea2="", es1="Tiếu Diện Hổ", es2="Hân Hân", ehp=300, eiv=20, est=1),
]
FIRST_L = 5
LAST_L = FIRST_L + len(LV) - 1
spm, flo, avg = ref["sec_per_move"], ref["floor_pct"], ref["avg_mult"]


def card(cell):
    return f"IFERROR(INDEX({CARD_VALS},MATCH({cell},{CARD_NAMES},0)),0)"


def gearv(cell):
    return f"IFERROR(INDEX({GEAR_VALS},MATCH({cell},{GEAR_NAMES},0)),0)"


def chv(cell, col):
    return f"INDEX({ch_col(col)},MATCH({cell},{CH_NAMES},0))"


for i, d in enumerate(LV):
    r = FIRST_L + i
    c = lambda k: f"{CL[k]}{r}"  # noqa: E731
    f = {
        "gold": f"=({c('lv')}-1)*{ref['gold_per_win']}",
        "C": f"={chv(c('pchar'), 'G')}+{gearv(c('pw'))}+{card(c('pa1'))}+{card(c('pa2'))}",
        "T": f"={chv(c('pchar'), 'I')}+{card(c('ps1'))}+{card(c('ps2'))}",
        "HP": f"={chv(c('pchar'), 'H')}+{gearv(c('po'))}",
        "eC": f"={c('eatk')}+{gearv(c('ew'))}+{card(c('ea1'))}+{card(c('ea2'))}",
        "eT": f"={c('edef')}+{card(c('es1'))}+{card(c('es2'))}",
        # player card must not be on the enemy side (enemy cards or linkedCard)
        "kit": "=IF(" + "+".join(
            f'IF({c(p)}="",0,COUNTIF({CL["elink"]}{r}:{CL["es2"]}{r},{c(p)}))' for p in ("pa1", "pa2", "ps1", "ps2")
        ) + '=0,"OK","Thẻ bị khóa")',
        "dmg": f"=MAX(ROUNDUP({c('C')}*{avg}*{flo},0),{c('C')}*{avg}-{c('eT')})",
        "mv": f"=ROUNDUP({c('ehp')}/{c('dmg')},0)",
        "t": f"={c('mv')}*{spm}",
        "hits": f"=INT({c('t')}/{c('eiv')})+{c('est')}",
        "tk": f"=MAX(ROUNDUP({c('eC')}*{flo},0),{c('eC')}-{c('T')})",
        "left": f"={c('HP')}-{c('hits')}*{c('tk')}",
        "res": f'=IF({c("left")}>0,"Thắng","Thua")',
        "tk0": f"=MAX(ROUNDUP({c('eC')}*{flo},0),{c('eC')}-{chv(c('pchar'), 'I')})",
        "left0": f"={c('HP')}-{c('hits')}*{c('tk0')}",
        "res0": f'=IF({c("left0")}>0,"Thắng","Thua")',
        "sup": f'=IF({c("res0")}="Thua","Bắt buộc",IF({c("left0")}<{c("HP")}*0.3,"Nên có","Không cần"))',
    }
    for key, _h, _w, is_in, _g in COLS:
        v = f.get(key, d.get(key))
        cell = put(wl, r, CI[key], v, inp=is_in,
                   center=key not in ("name", "buy", "newc", "squad", "ename", "easset"),
                   fmt="#,##0;-;-" if key == "gold" else ("0" if key == "dmg" else None))
    wl.cell(r, CI["name"]).font = BOLD
    wl.cell(r, CI["ename"]).font = Font(name=F, bold=True, color="0000FF")
    if d["type"] == "Boss":
        for k in ("lv", "name", "type", "ename"):
            wl.cell(r, CI[k]).fill = PatternFill("solid", fgColor="F8CBAD")

rng = lambda k: f"{CL[k]}{FIRST_L}:{CL[k]}{LAST_L}"  # noqa: E731
for k in ("res", "res0"):
    wl.conditional_formatting.add(rng(k), CellIsRule(operator="equal", formula=['"Thắng"'], fill=green))
    wl.conditional_formatting.add(rng(k), CellIsRule(operator="equal", formula=['"Thua"'], fill=red))
wl.conditional_formatting.add(rng("sup"), CellIsRule(operator="equal", formula=['"Bắt buộc"'], fill=red))
wl.conditional_formatting.add(rng("sup"), CellIsRule(operator="equal", formula=['"Nên có"'], fill=amber))
wl.conditional_formatting.add(rng("sup"), CellIsRule(operator="equal", formula=['"Không cần"'], fill=green))
wl.conditional_formatting.add(rng("kit"), CellIsRule(operator="notEqual", formula=['"OK"'], fill=red))

dv_card = DataValidation(type="list", formula1=f"={CARD_NAMES}", allow_blank=True)
dv_gear = DataValidation(type="list", formula1=f"={GEAR_NAMES}", allow_blank=True)
dv_char = DataValidation(type="list", formula1=f"={CH_NAMES}", allow_blank=False)
dv_kind = DataValidation(type="list", formula1='"Tutorial,Thường,Boss"', allow_blank=False)
for dv in (dv_card, dv_gear, dv_char, dv_kind):
    wl.add_data_validation(dv)
for k in ("pa1", "pa2", "ps1", "ps2", "elink", "ea1", "ea2", "es1", "es2"):
    dv_card.add(rng(k))
for k in ("pw", "po", "ew"):
    dv_gear.add(rng(k))
dv_char.add(rng("pchar"))
dv_kind.add(rng("type"))
wl.freeze_panes = f"{CL['type']}{FIRST_L}"

# enemy-usage count on DB_The
enemy_cards = f"DauBu_Man!${CL['ea1']}${FIRST_L}:${CL['es2']}${LAST_L}"
for i in range(len(cards)):
    r = CARD_FIRST + i
    put(wt, r, 9, f"=COUNTIF({enemy_cards},B{r})")

notes_block(wl, LAST_L + 2, [
    "Công thức:",
    "• Công = Attack nhân vật + Vũ khí + thẻ Công.   Thủ = Defence + thẻ Thủ.   HP = HP nhân vật + Outfit.",
    "• Damage người chơi mỗi nước = MAX(sàn 20%, Công × hệ số match − Thủ địch).   Damage nhận = MAX(sàn 20%, Công địch − Thủ).",
    "• Số đòn địch = INT(thời gian ÷ chu kỳ đánh) + 1 nếu 'Đánh ngay khi vào trận'.",
    "• Support: 'Bắt buộc' = bỏ thẻ Thủ thì thua; 'Nên có' = thắng nhưng còn < 30% HP.",
    "• Kit hợp lệ: thẻ người chơi không được trùng thẻ địch đang dùng hoặc linkedCard của địch (bị khóa EnemySide).",
    "Cần đổi trong code/data để áp dụng:",
    "• LevelData: thêm enemyAttackInterval (giây) và enemyAttackOnStart (bool). GameController đang cố định 0.06/giây và bắt đầu thanh đầy.",
    "• GameController.AttackWithMatch: damage = Công × hệ số match − Thủ địch (thay cho số ô); bỏ kiếm thẻ bắn riêng mỗi match.",
    "• Áp dụng Defence vào Thủ; đổi giá trị thẻ / vũ khí / outfit theo DB_The, DB_DoDung.",
    "• Tách asset địch theo màn (TuongChay_L1/L2, ALac_L4/L8, ADung_L5_Boss…) vì cùng 1 asset đang dùng ở nhiều màn.",
    "• Gán linkedCard cho TranHaoNam, ADung (boss), QuaDen; thay equippedTeammates của địch theo bảng (QuaDen giữ Tiếu Diện Hổ + A Dũng như kịch bản).",
    "• Giới hạn tối đa 2 thẻ Công khi lắp đội hình.",
])
