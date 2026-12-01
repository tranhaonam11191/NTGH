# -*- coding: utf-8 -*-
"""
Sinh dữ liệu KichBan.txt (Lv1-Lv6) theo đúng schema Google Sheet (Levels / Characters / Dialogues)
và JSON tương đương "NTGH Arc Tools -> Export Arc JSON" để import bằng
NTGH > Arc > Import Arc from JSON (ArcJsonImporterWindow).

Chạy:  python -I Tools/ArcSheet/KichBan_Lv1-6/build_kichban_data.py
Output:
  Tools/ArcSheet/KichBan_Lv1-6/Levels.tsv, Characters.tsv, Dialogues.tsv  (dán vào Google Sheet)
  Tools/ArcSheet/Arc_DauBu_KichBan_Lv1-6.json                              (import vào Unity)
"""
import json
import os

HERE = os.path.dirname(os.path.abspath(__file__))
OUT_JSON = os.path.join(HERE, "..", "Arc_DauBu_KichBan_Lv1-6.json")

ARC = {
    "schemaVersion": 1,
    "arcId": "DauBu",
    "arcName": "Đầu Bự — Cái giá của tình nghĩa",
    "outputFolder": "Assets/Project/Scenes/Data/DauBu",
    "arcsDataPath": "Assets/Project/Scenes/Data/ArcsData.asset",
    "defaultPlayerId": "DauBu",
}

# characterId, name, imageId, hp, atk, def, isPlayer, weapon, outfit, rewardCardId, equippedCardIds, note
CHARACTERS = [
    ("DauBu", "Đầu Bự", "dau_bu_l01_giao_bao", 100, 7, 5, True, "", "", "", [], "Nhân vật chính (Lv1, Lv3, Lv4, Lv6)"),
    ("TuongChay", "Tường Chảy", "tuong_chay_l01", 60, 6, 5, False, "Katana", "outfit_lv2_hongcon", "", [], "Hòa Hưng Hòa — Enemy Lv1, Lv2 (MỚI)"),
    ("ADung", "A Dũng", "a_dung_l02_dong_anh", 100, 12, 5, False, "Katana", "outfit_lv2_hongcon", "Card_ADung", [], "Player Lv2, Enemy Lv5"),
    ("TranHaoNam", "Trần Hạo Nam", "hao_nam_binh_tinh", 90, 9, 5, False, "", "", "Card_TranHaoNam", [], "Enemy Lv3 (đụng độ khi gặp lại), mở thẻ Lv3"),
    ("HanHan", "Hân Hân", "han_han_l03_bar", 80, 5, 5, False, "", "", "Card_HanHan", [], "Chỉ thoại — mở thẻ Lv3 (MỚI)"),
    ("ALac", "A Lạc", "a_lac_l02_canh_cua", 75, 8, 5, False, "Katana", "outfit_lv2_hongcon", "", [], "Enemy Lv4"),
    ("DaiThienNhi", "Đại Thiên Nhị", "dai_thien_nhi_cang_thang", 110, 11, 5, True, "", "", "Card_DaiThienNhi", [], "Player Lv5, mở thẻ Lv5 (MỚI)"),
    ("TieuDienHo", "Tiếu Diện Hổ", "tieu_dien_ho_dac_y", 120, 10, 5, False, "", "", "Card_TieuDienHo", [], "Thẻ support của Quạ Đen Lv6 (MỚI)"),
    ("QuaDen", "Quạ Đen", "qua_den_dac_y", 150, 13, 7, False, "Katana", "outfit_lv2_hongcon", "Card_QuaDen",
     ["Card_TieuDienHo", "Card_ADung"], "Enemy Lv6 (Hard) — support Tiếu Diện Hổ + A Dũng"),
    ("ThaiTu", "Thái Tử", "ThaiTu", 150, 15, 10, True, "Katana", "outfit_lv2_hongcon", "Card_ThaiTu", [], "Giữ nguyên (Lv7+)"),
]

# levelId, order, displayName, playerId, enemyId, finalStand, itemRewardId, videoClipName, textJsonName, notes
LEVELS = [
    ("Level01", 1, "Sạp báo nhỏ ven đường", "DauBu", "TuongChay", 0, "", "NTGH_Full_Intro_Clean_Lite", "NTGH_Full_Intro_Cues",
     "Tường Chảy ép nhượng sạp báo"),
    ("Level02", 2, "Công đạo của Quạ Đen", "ADung", "TuongChay", 0, "", "", "",
     "A Dũng tay đôi với Tường Chảy, Quạ Đen giữ silhouette tới khi xưng tên"),
    ("Level03", 3, "Người cũ dưới đèn đường", "DauBu", "TranHaoNam", 0, "", "", "",
     "Mở thẻ Hân Hân; Đầu Bự gặp lại Trần Hạo Nam, thắng thì mở thẻ THN"),
    ("Level04", 4, "Món nợ 80.000", "DauBu", "ALac", 0, "", "", "",
     "A Phúc nợ tiền cược đấu quyền chui"),
    ("Level05", 5, "Thập Nhị Đê Hồng Hưng", "DaiThienNhi", "ADung", 0, "", "", "",
     "Mở thẻ Đại Thiên Nhị; Đại Thiên Nhị đấu A Dũng"),
    ("Level06", 6, "Hắc Hổ Quyền Quán", "DauBu", "QuaDen", 0, "", "", "",
     "Level Hard. Đầu Bự theo Hạo Nam (Level Up => Hồng Côn). Quạ Đen có thẻ support Tiếu Diện Hổ + A Dũng"),
]

V_LV2 = "Cutscene_Lv2_Surround"
V_LV3 = "Cutscene_Lv3_MeetTHN"
V_LV6 = "Cutscene_Lv6_HacHoGym"

# Mỗi dòng: (speaker, imageId, isPlayer, text, rewardCards[], videoClipName, stageDirection)
# speaker "" = dẫn chuyện (không ảnh). Nội dung hiển thị = "speaker: text" (theo quy ước dữ liệu hiện có).
def L(speaker, image, is_player, text, cards=None, video="", stage=""):
    return dict(speaker=speaker, image=image, isPlayer=is_player, text=text,
                cards=cards or [], video=video, stage=stage)

DB = "dau_bu_l01_giao_bao"
DB3 = "dau_bu_l03_vong_loai"
DB2 = "dau_bu_l02_cuu_anh"
AD1 = "a_dung_l01_giao_bao"
AD2 = "a_dung_l02_dong_anh"
AD4 = "a_dung_l04_hop_bao"
TC = "tuong_chay_l01"
QD_S = "qua_den_silhouette"
QD = "qua_den_dac_y"
HH = "han_han_l03_bar"
THN = "hao_nam_binh_tinh"
AP = "a_phuc_l02_bi_thuong"
AL = "a_lac_l02_canh_cua"
DTN = "dai_thien_nhi_binh_thuong"
DTN_C = "dai_thien_nhi_cang_thang"
TDH = "tieu_dien_ho_dac_y"

# levelId -> list of groups (groupId, trigger, healthThreshold, lines)
DIALOGUES = {
    "Level01": [
        ("G1", "Start", 0, [
            L("", "", False, "Tại một sạp báo nhỏ ven đường...", stage="Bối cảnh: sạp báo của Đầu Bự"),
            L("A Dũng", AD1, False, "Hôm nay ngày đầu đi luyện quyền, mệt muốn xỉu. Đại sư huynh khen tao, nói sẽ chừa cơ hội cho tao lên võ đài."),
            L("A Dũng", AD1, False, "Hay mày cũng đi theo tao đi."),
            L("Đầu Bự", DB, True, "Thôi khỏi."),
            L("A Dũng", AD1, False, "Sao thế, tao biết mày cũng tập rất nghiêm túc."),
            L("A Dũng", AD1, False, "Chẳng phải chúng ta đều muốn được như thần tượng — Thái Tử ca hay sao?"),
            L("Đầu Bự", DB, True, "Chuyện trẻ con, nói chơi thôi."),
            L("Đầu Bự", DB, True, "Nói lại thì bây giờ quyền quán hay lôi kéo người vào xã hội đen lắm, mày phải cẩn thận là hơn."),
            L("A Dũng", AD1, False, "Mày không muốn thành người xấu thì ai làm gì được mày."),
            L("Đầu Bự", DB, True, "Thôi không xàm với mày nữa, có người đến mua báo."),
            L("Tường Chảy", TC, False, "Đầu Bự, mày làm ăn được quá nhỉ, bán đắt như tôm tươi."),
            L("Đầu Bự", DB, True, "Anh Tường, nhờ phúc anh cả."),
            L("Tường Chảy", TC, False, "Hay tao cho mày 10.000, nhượng lại sạp báo này cho tao."),
            L("Đầu Bự", DB, True, "Không được đâu đại ca, sạp này nuôi cả nhà tôi đấy."),
            L("Tường Chảy", TC, False, "XCMN, không nhường cho tao thì tao đốt sạp báo của mày!"),
        ]),
        ("G2", "EnemyHealth", 0.99, [
            L("Đầu Bự", DB, True, "X, mày tưởng tao là thằng vô dụng à!", stage="Enemy mất máu lần đầu"),
        ]),
        ("G3", "PlayerHealth", 0.99, [
            L("Tường Chảy", TC, False, "Anh em, tẩn nó!", stage="Player mất máu lần đầu"),
        ]),
        ("G4", "Victory", 0, [
            L("A Dũng", AD1, False, "Thằng đó dám tìm mày gây rắc rối, tao phải tìm đám anh em tính sổ với chúng nó."),
            L("Đầu Bự", DB, True, "Thôi, xem như tao xui xẻo."),
            L("A Dũng", AD1, False, "Để tao tìm Đại sư huynh của tao, để xem thằng nào dám láo với anh em tao."),
            L("Đầu Bự", DB, True, "..."),
        ]),
    ],
    "Level02": [
        ("G1", "Start", 0, [
            L("", "", False, "", video=V_LV2, stage="Cảnh phim: đám người từ từ bao vây Tường Chảy"),
            L("???", QD_S, True, "Mày có biết mình đã làm gì không?", stage="Quạ Đen chưa xưng tên -> silhouette"),
            L("???", QD_S, True, "Mày phá bạn của A Dũng, giờ tao chủ trì công đạo cho nó."),
            L("Tường Chảy", TC, False, "Bọn mày đông người, nói sao chẳng được."),
            L("???", QD_S, True, "Hê, ăn hiếp bọn mày là dĩ nhiên, nhưng tao là người có phong độ."),
            L("???", QD_S, True, "A Dũng sẽ tay đôi với mày."),
        ]),
        ("G2", "EnemyHealth", 0.99, [
            L("A Dũng", AD2, True, "Động đến anh em tao, mày đi chết đi!", stage="Enemy mất máu lần đầu"),
        ]),
        ("G3", "PlayerHealth", 0.99, [
            L("A Dũng", AD2, True, "Hổ báo, tao đập chết mày!", stage="Player mất máu lần đầu"),
        ]),
        ("G4", "Victory", 0, [
            L("Tường Chảy", TC, False, "Đại ca, bọn em có mắt không tròng, xin đại ca rộng lượng."),
            L("???", QD_S, True, "Xin tha à? Được, để xem bọn mày theo băng nào."),
            L("Tường Chảy", TC, False, "Em thuộc Hòa Hưng Hòa."),
            L("???", QD_S, True, "Đệch, đồ tép riu."),
            L("Quạ Đen", QD, True, "Sau này đi theo tao, làm đàn em của Quạ Đen Đông Anh.", stage="Quạ Đen xưng tên -> đổi sang ảnh qua_den_dac_y"),
        ]),
    ],
    "Level03": [
        ("G1", "Start", 0, [
            L("A Dũng", AD2, False, "Xử lý xong rồi, tao đã nói mà."),
            L("Đầu Bự", DB, True, "..."),
            L("A Dũng", AD2, False, "Thôi quên bọn nó đi, nhìn em gái kìa."),
            L("A Dũng", AD2, False, "Nhận ra anh không? Anh là người ở Hắc Hổ Quyền Quán.", cards=["HanHan"], stage="=> Mở thẻ Hân Hân"),
            L("Hân Hân", HH, False, "Hắc Hổ? Còn đây là ai? Bạn anh à?"),
            L("A Dũng", AD2, False, "Ừ, nó là Đầu Bự, anh em tốt của anh."),
            L("Đầu Bự", DB, True, "Hai người đi chơi đi, tao có cái hẹn."),
            L("", "", False, "", video=V_LV3, stage="Cảnh phim: Đầu Bự gặp Trần Hạo Nam"),
            L("Trần Hạo Nam", THN, False, "Mấy năm nay mày cực khổ rồi. Sao lại tránh mặt tao, mày còn trách tao à?"),
            L("Đầu Bự", DB3, True, "Em quên sạch rồi."),
            L("Trần Hạo Nam", THN, False, "Bất đắc dĩ tao phải làm vậy, tao biết tao nợ mày..."),
        ]),
        ("G2", "Victory", 0, [
            L("Đầu Bự", DB3, True, "Sai. Em nợ xã hội, nhưng bao năm trong nhà đá, em trả nợ sạch rồi. Giữa chúng ta không ai nợ ai."),
            L("Đầu Bự", DB3, True, "Đàn em của anh là Quỷ Tử Thiêm đã chết trong tù, giờ chỉ còn Đầu Bự.",
              cards=["TranHaoNam"], stage="=> Mở thẻ Trần Hạo Nam"),
        ]),
    ],
    "Level04": [
        ("G1", "Start", 0, [
            L("A Phúc", AP, False, "Em à, anh nợ người ta 80 ngàn, giờ chúng dọa đốt nhà nếu không trả đủ tiền."),
            L("Đầu Bự", DB2, True, "Bọn chó, thiếu tiền thôi, có cần đốt nhà không!"),
            L("A Lạc", AL, False, "Anh mày thua tiền cược đấu quyền chui đấy, tao phải cho nó một bài học."),
        ]),
        ("G2", "Victory", 0, [
            L("Hân Hân", HH, False, "Dũng ca, Đầu Bự cần tiền, anh cho anh ấy mượn 80.000 đi."),
            L("A Dũng", AD4, False, "Chỉ cần em tốt với anh, muốn gì cũng được."),
            L("Hân Hân", HH, False, "..."),
        ]),
    ],
    "Level05": [
        ("G1", "Start", 0, [
            L("Đại Thiên Nhị", DTN, True, "Quỷ Tử Thiêm!", cards=["DaiThienNhi"], stage="Mở thẻ: Đại Thiên Nhị"),
            L("Đầu Bự", DB, False, "Ế, Đại Thiên Nhị!"),
            L("Đầu Bự", DB, False, "Giờ không ai gọi tao là Quỷ Tử Thiêm nữa, gọi tao Đầu Bự đi."),
            L("Đại Thiên Nhị", DTN, True, "Bạn gái mày à?"),
            L("Hân Hân", HH, False, "..."),
            L("Đại Thiên Nhị", DTN, True, "Đã lâu không gặp, ngồi làm vài ly nhé."),
            L("A Dũng", AD4, False, "Đầu Bự, và cả Hân Hân."),
            L("A Dũng", AD4, False, "Trùng hợp thế, cũng ra đây chơi à?"),
            L("A Dũng", AD4, False, "Sao không tìm tao, không xem tao là bạn à?"),
            L("Đầu Bự", DB, False, "Đâu có."),
            L("A Dũng", AD4, False, "Nhưng tao bỏ qua, vì mày chăm sóc tốt con hàng của tao."),
            L("Hân Hân", HH, False, "Eh..."),
            L("A Dũng", AD4, False, "Hân Hân, mày có biết Đầu Bự nợ tiền của ai không? Nó nợ tiền đại ca tao, tao cũng có phần."),
            L("A Dũng", AD4, False, "Mày làm vậy là lấy tiền của tao trả cho tao."),
            L("A Dũng", AD4, False, "Mày có thấy mày ngu lắm không?"),
            L("Hân Hân", HH, False, "Anh là thằng khốn, cả anh em của mình cũng không giúp!"),
            L("Đại Thiên Nhị", DTN, True, "Nợ 80.000 có cần nặng lời thế không?"),
            L("A Dũng", AD4, False, "Ồ, có chuyện của mày à? Ngồi xuống."),
            L("Đại Thiên Nhị", DTN_C, True, "Bảo tao ngồi là ngồi? Mày xem tao là ai? Đại Thiên Nhị, Thập Nhị Đê Hồng Hưng là tao!"),
        ]),
        ("G2", "EnemyHealth", 0.99, [
            L("Đại Thiên Nhị", DTN_C, True, "X con mẹ mày!", stage="Enemy mất máu lần đầu"),
        ]),
        ("G3", "Victory", 0, [
            L("Quạ Đen", QD, False, "Mày đánh đã tay chưa?"),
            L("Quạ Đen", QD, False, "Có gan đánh với tao, để xem Tứ Nhị Lục của mày có phải dùng tiền mua về không."),
            L("A Dũng", AD4, False, "Con ph* thối, mày đừng hối hận."),
            L("A Dũng", AD4, False, "Còn Đầu Bự mày, tiền nợ tao không bỏ qua đâu."),
        ]),
    ],
    "Level06": [
        ("G1", "Start", 0, [
            L("Đầu Bự", DB, True, "Nam ca, anh hai em có nạn, nợ tiền bọn Đông Anh, bị chúng bắt đi rồi."),
            L("Đầu Bự", DB, True, "Em muốn đi theo anh."),
            L("Trần Hạo Nam", THN, False, "Mày không theo, tao cũng giúp mày."),
            L("Trần Hạo Nam", THN, False, "Quay đầu được lần đầu, chưa chắc được lần nữa."),
            L("Đầu Bự", DB3, True, "Em đã nghĩ kỹ, anh hãy cho em theo anh.", stage="Note: Level Up => Hồng Côn"),
            L("", "", False, "", video=V_LV6, stage="Cảnh phim: Hắc Hổ Quyền Quán"),
            L("Trần Hạo Nam", THN, True, "Bọn mày, thằng nào là đại ca, đứng lên nói chuyện với Trần Hạo Nam tao."),
            L("Trần Hạo Nam", THN, True, "Bọn mày bắt thằng Phúc, Hồng Hưng bọn tao đến đòi người. Tiền đây."),
            L("Tiếu Diện Hổ", TDH, False, "Tiền thì đã đủ số, nhưng mày đến quá thời hạn 2 tiếng. Muốn lấy người thì thêm 20.000 ra."),
            L("Trần Hạo Nam", THN, True, "Huynh đệ, đàng hoàng ra chơi, đừng nên giở trò."),
            L("Quạ Đen", QD, False, "Tao chơi mày không được à? Thằng Phúc trong tay tao, tao muốn chơi gì mà chẳng được!",
              stage="Quạ Đen có thẻ support Tiếu Diện Hổ và A Dũng"),
        ]),
    ],
}


def content_of(line):
    if not line["text"]:
        return ""
    return f'{line["speaker"]}: {line["text"]}' if line["speaker"] else line["text"]


def char_reward_card(cid):
    for c in CHARACTERS:
        if c[0] == cid and c[9]:
            return c[9]
    return cid


def build_json():
    data = dict(ARC)
    data["imageCatalog"] = []
    data["characters"] = [
        dict(characterId=c[0], name=c[1], imageId=c[2], health=c[3], attack=c[4], defence=c[5],
             isPlayer=c[6], equippedWeaponId=c[7], equippedOutfitId=c[8], rewardCardId=c[9],
             equippedCardIds=[char_reward_card(x) for x in c[10]])
        for c in CHARACTERS
    ]
    levels = []
    for lv in LEVELS:
        lid = lv[0]
        convs = []
        for gid, trig, thr, lines in DIALOGUES[lid]:
            convs.append(dict(
                groupId=gid, trigger=trig,
                healthThreshold=thr if trig in ("PlayerHealth", "EnemyHealth") else 0,
                delaySeconds=0,
                lines=[dict(lineOrder=i + 1, isPlayer=ln["isPlayer"], imageId=ln["image"], speaker=ln["speaker"],
                            content=content_of(ln), videoClipName=ln["video"],
                            rewardCardIds=[char_reward_card(x) for x in ln["cards"]])
                       for i, ln in enumerate(lines)]))
        levels.append(dict(levelId=lid, levelOrder=lv[1], displayName=lv[2], defaultPlayerId=lv[3], enemyId=lv[4],
                           finalStandEnemyHealth=lv[5], itemRewardId=lv[6], videoClipName=lv[7], textJsonName=lv[8],
                           conversations=convs))
    data["levels"] = levels
    return data


def tsv_escape(v):
    if isinstance(v, bool):
        return "TRUE" if v else "FALSE"
    s = "" if v is None else str(v)
    return s.replace("\t", " ").replace("\n", " ")


def write_tsv(name, header, rows):
    path = os.path.join(HERE, name)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write("\t".join(header) + "\n")
        for r in rows:
            f.write("\t".join(tsv_escape(x) for x in r) + "\n")
    return path


def main():
    data = build_json()
    with open(OUT_JSON, "w", encoding="utf-8", newline="\n") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)

    write_tsv("Levels.tsv",
              ["levelId", "levelOrder", "displayName", "defaultPlayerId", "enemyId", "finalStandEnemyHealth",
               "itemRewardId", "videoClipName", "textJsonName", "notes"],
              [list(lv) for lv in LEVELS])

    write_tsv("Characters.tsv",
              ["characterId", "name", "imageId", "imagePreview", "health", "attack", "defence", "isPlayer",
               "equippedWeaponId", "equippedOutfitId", "rewardCardId", "note", "equippedCardIds"],
              [[c[0], c[1], c[2], "", c[3], c[4], c[5], c[6], c[7], c[8], c[9], c[11], ", ".join(c[10])]
               for c in CHARACTERS])

    rows = []
    for lv in LEVELS:
        lid = lv[0]
        for gid, trig, thr, lines in DIALOGUES[lid]:
            for i, ln in enumerate(lines):
                cards = ln["cards"] + ["", "", ""]
                first = (gid == "G1" and i == 0)
                rows.append([lid, gid, trig, thr if trig in ("PlayerHealth", "EnemyHealth") else "", "",
                             i + 1, ln["isPlayer"], ln["image"], "", ln["speaker"], content_of(ln),
                             cards[0], cards[1], cards[2], ln["stage"],
                             lv[3] if first else "", lv[4] if first else "", ln["video"]])
    write_tsv("Dialogues.tsv",
              ["levelId", "groupId", "trigger", "healthThreshold", "delaySeconds", "lineOrder", "isPlayer", "imageId",
               "imagePreview", "speaker", "content", "rewardCard1", "rewardCard2", "rewardCard3", "stageDirection",
               "defaultPlayer", "enemy", "videoClipName"], rows)

    total = sum(len(g[3]) for v in DIALOGUES.values() for g in v)
    print(f"levels={len(LEVELS)} characters={len(CHARACTERS)} lines={total}")


if __name__ == "__main__":
    main()
