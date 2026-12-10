# -*- coding: utf-8 -*-
"""
Sinh dữ liệu KichBan.txt (Lv7-Lv15) theo đúng schema Google Sheet live
(Levels A..Q / Characters A..N / Dialogues A..S) và tạo JSON cập nhật
cho Unity ArcJsonImporterWindow.

Chạy: python Tools/ArcSheet/KichBan_Lv7-15/build_kichban_lv7_15.py
"""
import json
import os

HERE = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))

# New characters to upsert into Characters tab (A..N):
# characterId, name, imageId, health, attack, defence, isPlayer,
# equippedWeaponId, equippedOutfitId, rewardCardId, note, equippedCardIds, linkedCardId
NEW_CHARACTERS = [
    ("LapHoa", "Lập Hoa Chánh Nhân", "lap_hoa_chanh_nhan", 145, 14, 8, True, "", "", "Card_LapHoa",
     "[THIẾU ẢNH] Song Hoa Hồng Côn Hòa Ký — Support Lv7, mở thẻ Lv7", "", "Card_LapHoa"),
    ("LacDa", "Lạc Đà", "lac_da_long_dau", 180, 16, 10, False, "", "", "Card_LacDa",
     "[THIẾU ẢNH] Long đầu Đông Anh — mở thẻ Lv7, xuất hiện Lv14", "", "Card_LacDa"),
    ("HanTan", "Hàn Tân", "han_tan_l09_chot_chan", 190, 20, 8, False, "Katana", "outfit_lv2_hongcon", "Card_HanTan",
     "Chưởng đà nhân Quỳ Dũng — mở thẻ Lv8, Enemy Lv11", "Card_ThapTamMuoi", "Card_HanTan"),
    ("DaiPhi", "Đại Phi", "dai_phi_binh_thuong", 150, 15, 8, True, "", "", "Card_DaiPhi",
     "Chưởng đà nhân Hồng Hưng — mở thẻ Lv8, Support Lv11", "", "Card_DaiPhi"),
    ("KhungLong", "Khủng Long", "khung_long", 175, 18, 6, False, "Katana", "outfit_lv2_hongcon", "Card_KhungLong",
     "[THIẾU ẢNH] Anh Hàn Tân — mở thẻ Lv8, Enemy Lv8 & Lv9", "", "Card_KhungLong"),
    ("ThapTamMuoi", "Thập Tam Muội", "thap_tam_muoi", 185, 19, 7, False, "Katana", "outfit_lv2_hongcon", "Card_ThapTamMuoi",
     "[THIẾU ẢNH] Chưởng đà nhân Bát Lan — mở thẻ Lv10, Enemy Lv10", "Card_KhungLong, Card_HanTan", "Card_ThapTamMuoi"),
    ("NghiemPhong", "Nghiêm Phong", "nghiem_phong_l05", 180, 22, 6, False, "Katana", "", "Card_NghiemPhong",
     "Sát thủ Đại Lục — mở thẻ Lv12, đốt nhà Đầu Bự Lv15", "", "Card_NghiemPhong"),
    ("TuongThienSinh", "Tưởng Thiên Sinh", "tuong_thien_sinh", 200, 18, 12, True, "", "", "Card_TuongThienSinh",
     "[THIẾU ẢNH] Long đầu Hồng Hưng — xuất hiện Lv13, Lv14", "", "Card_TuongThienSinh"),
    ("ADung_L13", "A Dũng", "a_dung_l05_quyen_vuong", 220, 22, 5, False, "Katana", "outfit_lv2_hongcon", "",
     "Enemy Variant Lv13 — Support Quạ Đen", "Card_QuaDen", "Card_ADung"),
    ("ThaiTu_L14", "Thái Tử", "ThaiTu", 240, 24, 10, False, "Katana", "outfit_lv2_hongcon", "",
     "Enemy Variant Lv14 — Đấu tập huấn luyện Đầu Bự", "", "Card_ThaiTu"),
    ("ADung_L15_Final", "A Dũng", "a_dung_l05_quyen_vuong", 320, 26, 8, False, "Katana", "outfit_lv2_hongcon", "",
     "Boss Chung Kết Võ Đài Lv15 — Kết Arc 1", "", "Card_ADung"),
]

# Levels 7..15 matching live Levels tab (A..Q):
# levelId, levelOrder, displayName, defaultPlayerId, enemyId, finalStandEnemyHealth,
# itemRewardId, videoClipName, textJsonName, notes, lockedCardIds,
# enemyAttackInterval, enemyAttackOnStart, overridePlayerTeammates, fixedCardIds, activeInArc, enemyCardIds
NEW_LEVELS = [
    ("Level07", 7, "Đông Anh vs Hồng Hưng", "ThaiTu", "QuaDen", 0, "", "", "",
     "Quán trà Tiêm Sa Chủy: Thái Tử + Lập Hoa vs Quạ Đen (support Tiếu Diện Hổ, A Dũng). Kết màn có cảnh họp Đông Anh (Lạc Đà).",
     "", 14, False, True, "Card_LapHoa", True, "Card_TieuDienHo, Card_ADung"),
    ("Level08", 8, "Lễ Thiên Hậu", "TranHaoNam", "KhungLong", 0, "", "", "",
     "Đồn Môn: Đấu giá cổ vật bị thích khách Đông Anh phá đám chém Đại Phi, gây hiểu lầm với Khủng Long & Hàn Tân.",
     "", 14, False, True, "", True, "Card_HanTan"),
    ("Level09", 9, "Đồn Môn báo thù", "DauBu", "KhungLong", 0, "", "", "",
     "Khủng Long dẫn người tới địa bàn Trần Hạo Nam gây chuyện; Đầu Bự ra mặt cản đường.",
     "", 13.5, False, False, "", True, ""),
    ("Level10", 10, "Hỏi tội Tân Thiếu", "DauBu", "ThapTamMuoi", 0, "", "", "",
     "Quán bar Hàn Tân: Thái Tử, Đầu Bự, Đại Thiên Nhị đụng độ Thập Tam Muội (support Khủng Long, Hàn Tân).",
     "", 13.5, False, True, "Card_ThaiTu, Card_DaiThienNhi", True, "Card_KhungLong, Card_HanTan"),
    ("Level11", 11, "Cái chết của Khủng Long", "DauBu", "HanTan", 0, "", "Cutscene_Lv11_KhungLongNight", "",
     "Khủng Long bị sát hại ở bến tàu; Hàn Tân nổi điên san bằng Đồng La Loan. Đầu Bự cùng Hạo Nam, Thái Tử, Đại Phi, Đại Thiên Nhị đón đánh.",
     "", 13, True, True, "Card_TranHaoNam, Card_ThaiTu, Card_DaiPhi, Card_DaiThienNhi", True, "Card_ThapTamMuoi"),
    ("Level12", 12, "Bẫy sát thủ Nghiêm Phong", "DauBu", "QuaDen", 0, "", "", "",
     "Đông Anh thuê sát thủ Nghiêm Phong, bắt Hạt Tiêu & Hân Hân dụ bẫy. Cuối trận Hàn Tân vạch mặt Quạ Đen đứng sau giết Khủng Long.",
     "", 12.5, True, True, "Card_TranHaoNam, Card_DaiThienNhi", True, "Card_TieuDienHo, Card_NghiemPhong, Card_ADung"),
    ("Level13", 13, "Hồng Hưng phản công", "DauBu", "ADung_L13", 0, "", "Cutscene_Lv13_HongHungCounter", "",
     "Tưởng Thiên Sinh ủng hộ tổng phản công quét địa bàn Đông Anh. Thái Tử chỉ dạy Đầu Bự đấu A Dũng (support Quạ Đen).",
     "", 12.5, False, True, "Card_ThaiTu", True, "Card_QuaDen"),
    ("Level14", 14, "Trước giờ thượng đài", "DauBu", "ThaiTu_L14", 0, "", "", "",
     "Lạc Đà & Tưởng Thiên Sinh đàm phán mở võ đài công khai. Thái Tử đích thân huấn luyện Đầu Bự làm đại diện Hồng Hưng.",
     "", 12, False, True, "", True, ""),
    ("Level15", 15, "Chung kết võ đài — Đầu Bự vs A Dũng", "DauBu", "ADung_L15_Final", 0, "", "Cutscene_Lv15_ArenaIntro", "",
     "Kết Arc 1: Võ đài 1v1 Đầu Bự vs A Dũng. Mốc 35% máu địch: Nghiêm Phong đốt nhà Đầu Bự khiến anh phân tâm, Hạo Nam ném khăn trắng cứu mạng; A Dũng gãy chân bị Quạ Đen đuổi khỏi quyền quán.",
     "", 11.5, True, True, "", True, ""),
]

def L(speaker, image, is_player, text, cards=None, video="", stage="", enlarge=False):
    return dict(speaker=speaker, image=image, isPlayer=is_player, text=text,
                cards=cards or [], video=video, stage=stage, enlarge=enlarge)

# Image ID shortcuts
DB = "dau_bu_l01_giao_bao"
DB3 = "dau_bu_l03_vong_loai"
DB5 = "dau_bu_l05_chung_ket"
DB5_BH = "dau_bu_l05_bang_hoang"
DB9 = "dau_bu_l09_mua_chien"
AD2 = "a_dung_l02_dong_anh"
AD4 = "a_dung_l04_hop_bao"
AD5 = "a_dung_l05_quyen_vuong"
AD5_V = "a_dung_l05_hong_vai"
AD6_TT = "a_dung_l06_tan_ta"
QD = "qua_den_dac_y"
TDH = "tieu_dien_ho_dac_y"
TT = "ThaiTu"
TT_HL = "thai_tu_huan_luyen"
THN = "hao_nam_binh_tinh"
HT = "han_tan_l09_chot_chan"
HT_BT = "han_tan_l09_bi_thuong"
DP = "dai_phi_binh_thuong"
DP_CT = "dai_phi_l08_cang_thang"
DTN = "dai_thien_nhi_cang_thang"
AL = "a_lac_l02_canh_cua"
NP = "nghiem_phong_l05"
HH = "han_han_l05_lo_lang"

# 5 Missing new character imageIds (referenced cleanly so once user adds PNGs, Unity picks them up automatically)
LH = "lap_hoa_chanh_nhan"     # [THIẾU ẢNH]
LD = "lac_da_long_dau"        # [THIẾU ẢNH]
KL = "khung_long"             # [THIẾU ẢNH]
TTM = "thap_tam_muoi"         # [THIẾU ẢNH]
TTS = "tuong_thien_sinh"      # [THIẾU ẢNH]

V_LV7 = "Cutscene_Lv7_DongAnhMeeting"
V_LV11 = "Cutscene_Lv11_KhungLongNight"
V_LV13 = "Cutscene_Lv13_HongHungCounter"
V_LV15A = "Cutscene_Lv15_ArenaIntro"
V_LV15B = "Cutscene_Lv15_HouseFire"
V_LV15C = "Cutscene_Lv15_Ending"

DIALOGUES = {
    "Level07": [
        ("G1", "Start", 0, [
            L("", "", False, "Tại một quán trà ở Tiêm Sa Chủy...", stage="Bối cảnh: quán trà"),
            L("A Dũng", AD2, False, "Bọn Hồng Hưng, nhất định em phải chơi chết chúng nó!"),
            L("Quạ Đen", QD, False, "Bình tĩnh, uống trà hạ hỏa đi."),
            L("A Dũng", AD4, False, "Xcmn, bọn đầu tôm Hồng Hưng chả ra thá gì, chả có thằng nào ra dáng đại ca!"),
            L("Thái Tử", TT, True, "Coi thường cả Hồng Hưng, mày cũng bản lĩnh đấy.", cards=["ThaiTu"], stage="=> Mở thẻ Thái Tử", enlarge=True),
            L("Quạ Đen", QD, False, "Đen thật, gặp ngay Thái Tử... còn có thằng nào kia?"),
            L("Lập Hoa Chánh Nhân", LH, True, "Thì ra là Quạ Đen Đông Anh, vẫn mồm thối như ngày nào.", cards=["LapHoa"], stage="=> Mở thẻ Lập Hoa Chánh Nhân [THIẾU ẢNH]", enlarge=True),
        ]),
        ("G2", "EnemyHealth", 0.99, [
            L("Thái Tử", TT, True, "Đối thủ của Thái Tử tao vẫn còn chưa xuất hiện.", stage="Thái Tử đánh trúng đòn đầu tiên"),
        ]),
        ("G3", "PlayerHealth", 0.99, [
            L("Quạ Đen", QD, False, "Xcmn, coi thường tao!", stage="Quạ Đen đánh trúng đòn đầu tiên"),
        ]),
        ("G4", "Victory", 0, [
            L("A Dũng", AD4, False, "Thái Tử mà ngon sao? Đại ca tao Quạ Đen không dễ chọc vào đâu!"),
            L("Thái Tử", TT, True, "Tên tuổi Quạ Đen cũng khét đấy, mà không biết dạy bọn đệ."),
            L("Quạ Đen", QD, False, "Trẻ con không hiểu chuyện, các vị đại ca đừng trách."),
            L("Lập Hoa Chánh Nhân", LH, True, "Có sai thì nhận sai."),
            L("Quạ Đen", QD, False, "Lập Hoa, không phải việc của mày!"),
            L("Thái Tử", TT, True, "Xcmn Quạ Đen, mày tưởng mày là ai? Đây là Tiêm Sa Chủy, tao có thể xúc mày bất cứ lúc nào đấy thằng chó!"),
            L("Quạ Đen", QD, False, "Vậy giờ mày muốn gì?"),
            L("Thái Tử", TT, True, "Tao rộng lượng, bảo đàn em mày rót trà nhận sai là được."),
            L("A Dũng", AD4, False, "..."),
            L("Quạ Đen", QD, False, "Gr... Hết thằng Nam đến thằng Thái Tử, bọn Hồng Hưng chúng mày sẽ biết tay tao!"),
            L("", "", False, "", video=V_LV7, stage="Đoạn phim: Cảnh trong phòng họp xã đoàn Đông Anh"),
            L("Tiếu Diện Hổ", TDH, False, "Lão đại cho gọi bọn em?"),
            L("Lạc Đà", LD, False, "\"Thời hạn\" đó sắp đến. Hắn đã gặp tao.", cards=["LacDa"], stage="=> Mở thẻ Long đầu Đông Anh: Lạc Đà [THIẾU ẢNH]", enlarge=True),
            L("Lạc Đà", LD, False, "Hắn muốn thống nhất hắc đạo Hong Kong trước năm 97. Gã đó không ưa bọn Hồng Hưng, vì thế đã quyết định hợp tác với chúng ta."),
            L("Tiếu Diện Hổ", TDH, False, "Ể, lần này chơi lớn thật!"),
            L("Tiếu Diện Hổ", TDH, False, "Quạ Đen, mày muốn ra tay từ đâu?"),
            L("Quạ Đen", QD, False, "Khà khà, tao đã có kế hoạch."),
        ]),
    ],
    "Level08": [
        ("G1", "Start", 0, [
            L("", "", False, "Đồn Môn — Hong Kong, ngày Lễ Thiên Hậu...", stage="Bối cảnh: Lễ Thiên Hậu Đồn Môn"),
            L("Hàn Tân", HT, False, "Nam ca, Đại Phi ca, các vị đại ca nể mặt ghé nơi quê mùa này.", cards=["HanTan"], stage="=> Mở thẻ Hàn Tân", enlarge=True),
            L("Trần Hạo Nam", THN, True, "Hẹn với Tân ca, ai dám tới trễ."),
            L("Hàn Tân", HT, False, "Hôm nay là Lễ Thiên Hậu, các vị đại ca chơi cho đã đi, haha!"),
            L("Đại Phi", DP, True, "Khà khà, có sàn đấu giá, Đại Phi ca tao thích nhất trò này!", cards=["DaiPhi"], stage="=> Mở thẻ Đại Phi", enlarge=True),
            L("MC", "", False, "Cổ vật may mắn năm nay, Đại Phi ca trả 18.000! Có ai trả hơn không?"),
            L("Đại Phi", DP, True, "Mọi người nể mặt rồi, khà khà."),
            L("Khủng Long", KL, False, "28.000! Xcmn, có chút tiền định khè ai?!", cards=["KhungLong"], stage="=> Mở thẻ Khủng Long: Anh Hàn Tân [THIẾU ẢNH]", enlarge=True),
            L("Trần Hạo Nam", THN, True, "Là Khủng Long, nó vẫn thù chúng ta chuyện cũ."),
            L("", "", False, "Chợt một lưỡi dao từ trong đám đông lao thẳng nhắm vào Đại Phi ca!"),
            L("Đầu Bự", DB3, True, "Đại Phi ca!!"),
            L("Trần Hạo Nam", THN, True, "Khủng Long, là mày giở trò phải không?!"),
            L("Hàn Tân", HT, False, "Mọi người bình tĩnh!"),
            L("", "", False, "Một đám người cầm dao từ đâu xông vào chém người bừa bãi!"),
            L("Trần Hạo Nam", THN, True, "Bình tĩnh cái mẹ gì nữa, người của mày chém trọng thương Đại Phi ca rồi!"),
        ]),
        ("G2", "EnemyHealth", 0.50, [
            L("Trần Hạo Nam", THN, True, "Anh em mày được lắm, chơi cả người nhà!", stage="Hạo Nam đánh đối thủ còn 50% máu"),
        ]),
        ("G3", "PlayerHealth", 0.30, [
            L("Hàn Tân", HT, False, "Gây chuyện trong địa bàn của tao, xem mặt mũi tao để đâu?!", stage="Hàn Tân đánh Hạo Nam còn 30% máu"),
        ]),
        ("G4", "Victory", 0, [
            L("", "", False, "Trong một góc tối gần hiện trường...", stage="Kết game: Trong góc tối"),
            L("A Lạc", AL, False, "Khà khà! Đúng như Quạ Đen ca dự tính, bọn nó nội đấu loạn lên rồi!"),
        ]),
    ],
    "Level09": [
        ("G1", "Start", 0, [
            L("", "", False, "Khủng Long dẫn người kéo tới địa bàn của Trần Hạo Nam...", stage="Bối cảnh: Địa bàn Hạo Nam"),
            L("Khủng Long", KL, False, "Thằng chó Trần Hạo Nam! Ra đây cho tao!!", stage="[THIẾU ẢNH] Khủng Long"),
            L("Đầu Bự", DB3, True, "Khủng Long ca, người một nhà, về đi đừng gây chuyện!"),
        ]),
    ],
    "Level10": [
        ("G1", "Start", 0, [
            L("", "", False, "Tại quán bar của Hàn Tân...", stage="Bối cảnh: Quán bar Hàn Tân"),
            L("Thái Tử", TT, True, "Đầu Bự, Đại Thiên Nhị, theo tao đi hỏi tội Tân Thiếu!"),
            L("Thập Tam Muội", TTM, False, "Đây không phải Tiêm Sa Chủy!", cards=["ThapTamMuoi"], stage="=> Mở thẻ Thập Tam Muội [THIẾU ẢNH]", enlarge=True),
        ]),
    ],
    "Level11": [
        ("G1", "Start", 0, [
            L("", "", False, "", video=V_LV11, stage="Đoạn phim: Trong phòng nhỏ & đêm bến tàu"),
            L("Hàn Tân", HT, False, "Khủng Long, tình hình không ổn, anh đi lánh nạn ít bữa, để em xử lý."),
            L("Khủng Long", KL, False, "Cũng là tại anh xung động, nhưng hôm đó chém Đại Phi không phải người của anh, em cũng biết mà.", stage="[THIẾU ẢNH] Khủng Long"),
            L("Hàn Tân", HT, False, "Đêm nay anh bắt tàu trốn đi Đại Lục, còn lại để em điều tra."),
            L("", "", False, "Sáng hôm sau... Chu San Báo đưa tin: Đại ca giang hồ Khủng Long bị sát hại ở bến tàu, nghi ngờ là nội chiến bang hội!"),
            L("Hàn Tân", HT_BT, False, "Anh...."),
            L("Hàn Tân", HT_BT, False, "Chẳng nhẽ do bọn Hạo Nam hại anh tao?!"),
            L("Hàn Tân", HT_BT, False, "Dù có phải san bằng Đồng La Loan, tao cũng phải trả thù cho đại ca!!"),
        ]),
    ],
    "Level12": [
        ("G1", "Start", 0, [
            L("Quạ Đen", QD, False, "Bọn Hồng Hưng nát như tương rồi, giờ là lúc tao ra tay."),
            L("Tiếu Diện Hổ", TDH, False, "Mày định làm gì?"),
            L("Quạ Đen", QD, False, "Tao đã gọi sát thủ Đại Lục số má lẫy lừng lo vụ này."),
            L("Tiếu Diện Hổ", TDH, False, "Lẽ nào... là thằng đó?"),
            L("Nghiêm Phong", NP, False, "Chưa có mục tiêu nào thoát khỏi tay tao.", cards=["NghiemPhong"], stage="=> Mở thẻ Nghiêm Phong", enlarge=True),
            L("Tiếu Diện Hổ", TDH, False, "Hay lắm. Nói mày nghe, đàn em tao bắt được Hạt Tiêu và Hân Hân."),
            L("Tiếu Diện Hổ", TDH, False, "Đêm nay dụ chúng nó vào bẫy, hốt một mẻ!"),
        ]),
        ("G2", "Victory", 0, [
            L("Hàn Tân", HT, False, "..."),
            L("Trần Hạo Nam", THN, True, "Hàn Tân, mày cũng ở đây?! Mày cùng bọn với chúng nó sao?"),
            L("Quạ Đen", QD, False, "Hàn Tân, là tao đang giúp mày báo thù! Khủng Long — nó cũng là bạn tao, bị người ta bắn chết oan uổng quá."),
            L("Hàn Tân", HT, True, "Xcmn! Báo chỉ nói anh tao bị sát hại, sao mày biết nó bị bắn?!"),
            L("Quạ Đen", QD, False, "..."),
            L("Hàn Tân", HT, True, "Tao tìm được mấy thằng chém Đại Phi hôm đó rồi. Tất cả do mày đứng sau!"),
        ]),
    ],
    "Level13": [
        ("G1", "Start", 0, [
            L("", "", False, "", video=V_LV13, stage="Đoạn phim: Bóng đen Long đầu Hồng Hưng — Tưởng Thiên Sinh"),
            L("Tưởng Thiên Sinh", TTS, True, "Phá chúng ta đến mức này... Lão Lạc Đà này, già còn hiếu chiến.", stage="[THIẾU ẢNH] Tưởng Thiên Sinh", enlarge=True),
            L("Tưởng Thiên Sinh", TTS, True, "A Nam, Hàn Tân, Thái Tử — Tưởng Thiên Sinh tao toàn lực ủng hộ bọn mày, quét địa bàn Đông Anh báo thù!"),
            L("Thái Tử", TT, True, "A Nam, để Đầu Bự đi cùng tao."),
            L("Thái Tử", TT_HL, True, "Đầu Bự, mày đi theo tao học mấy chiêu."),
            L("Đầu Bự", DB3, True, "Được Thái Tử ca chỉ bảo thì còn gì bằng!"),
        ]),
        ("G2", "Victory", 0, [
            L("A Dũng", AD5, False, "Đầu Bự, mày được lắm!"),
        ]),
    ],
    "Level14": [
        ("G1", "Start", 0, [
            L("Tưởng Thiên Sinh", TTS, True, "...", stage="Đoạn phim đàm phán giữa hai Long đầu [THIẾU ẢNH]"),
            L("Lạc Đà", LD, False, "Lão Tưởng, hai ngày trước bên O Ký gọi cho tao, nói rất lo lắng về hiểu nhầm giữa hai bang hội chúng ta.", stage="[THIẾU ẢNH] Lạc Đà"),
            L("Tưởng Thiên Sinh", TTS, True, "Vậy ý ông sao?"),
            L("Thái Tử", TT, False, "Ông Tưởng gọi cho tao, nói bên Đông Anh gọi điện đàm phán."),
            L("Thái Tử", TT, False, "Chúng muốn mở võ đài công khai, giải quyết ân oán hai bên một lần."),
            L("Đầu Bự", DB3, True, "Bên đó ai sẽ ra đánh?"),
            L("Thái Tử", TT, False, "Là thằng bạn mày — A Dũng đấy."),
            L("Đầu Bự", DB5, True, "Là nó..."),
            L("Thái Tử", TT_HL, False, "Đến quyền quán, tao huấn luyện cho mày. Mày sẽ đại diện cho Hồng Hưng chúng ta!"),
            L("Đầu Bự", DB5, True, "..."),
        ]),
    ],
    "Level15": [
        ("G1", "Start", 0, [
            L("", "", False, "", video=V_LV15A, stage="Đoạn phim mở màn: Võ đài công khai, Nghiêm Phong lặng lẽ rời khỏi nhà thi đấu"),
            L("MC", "", False, "Trận đấu giải quyết ân oán giữa hai đại xã đoàn chính thức bắt đầu! Đại diện Hồng Hưng — Đầu Bự! Đại diện Đông Anh — A Dũng!"),
            L("A Dũng", AD5, False, "Nhìn xem ai đang đứng đối diện tao kìa. Thằng bán báo quèn ngày nào, giờ cũng đòi đứng chung võ đài với tao à?"),
            L("Đầu Bự", DB5, True, "A Dũng, trước đây chúng ta từng là anh em. Tao từng khuyên mày đừng lún sâu vào Hắc Hổ quyền quán."),
            L("A Dũng", AD5, False, "Im mồm! Đừng có lên mặt dạy đời tao! Mày theo Hồng Hưng, cướp Hân Hân của tao, còn định giành luôn vinh quang của tao sao?"),
            L("Đầu Bự", DB5, True, "Hân Hân bỏ mày là vì mày tự biến mình thành thứ súc sinh."),
            L("A Dũng", AD5, False, "Xcmn! Hôm nay tao sẽ cho cả giang hồ thấy, thằng nào mới xứng làm đệ nhất quyền thủ!"),
            L("Thái Tử", TT, True, "Đầu Bự, giữ cái đầu lạnh! Đừng để nó kích động, cứ đánh đúng những gì tao dạy!"),
            L("Quạ Đen", QD, False, "A Dũng, đánh chết nó cho tao! Đừng làm mất mặt Đông Anh!"),
            L("Đầu Bự", DB5, True, "Lên đi, A Dũng. Hôm nay giữa tao và mày, ân oán đoạn tuyệt!"),
        ]),
        ("G2", "EnemyHealth", 0.99, [
            L("A Dũng", AD5, False, "Khá lắm, mấy chiêu này là Thái Tử dạy mày à?", stage="Enemy mất máu lần đầu"),
            L("Đầu Bự", DB5, True, "Còn nhiều thứ mày chưa nếm thử đâu!"),
        ]),
        ("G3", "PlayerHealth", 0.99, [
            L("A Dũng", AD5, False, "Haha! Đứng còn không vững mà đòi đại diện Hồng Hưng!", stage="Player mất máu lần đầu"),
            L("Đầu Bự", DB5, True, "Khụ... Mày đánh cũng có lực đấy, nhưng chừng này chưa hạ được tao đâu!"),
        ]),
        ("G4", "EnemyHealth", 0.70, [
            L("Đầu Bự", DB5, True, "Vai mày lệch rồi đấy! Bỏ cuộc đi A Dũng, đánh tiếp mày sẽ phế luôn cánh tay đấy!", stage="Enemy còn 70% máu"),
            L("A Dũng", AD5_V, False, "Bỏ cuộc? Mày biết nếu tao thua thì Quạ Đen sẽ làm gì tao không?! Tao thà chết trên đài chứ không thua mày!"),
            L("Quạ Đen", QD, False, "Đồ vô dụng! Đứng dậy đánh tiếp cho tao!"),
        ]),
        ("G5", "EnemyHealth", 0.35, [
            L("", "", False, "", video=V_LV15B, stage="Bước ngoặt 35% HP: Nghiêm Phong đốt nhà Đầu Bự tại Bắc Giác"),
            L("Tiếu Diện Hổ", TDH, False, "Đến giờ diễn rồi đấy, Quạ Đen ca."),
            L("Nghiêm Phong", NP, False, "Chưa có mục tiêu nào thoát khỏi tay tao. Cháy đi!"),
            L("", "", False, "Tin khẩn trên màn hình lớn: Hỏa hoạn dữ dội tại khu Bắc Giác, căn hộ nhà anh Dương Thiêm (Đầu Bự) bị khóa trái từ bên ngoài, nghi có người già mắc kẹt bên trong!"),
            L("Đầu Bự", DB5_BH, True, "Cái gì...?! Nhà tao?! Bà ngoại!!", enlarge=True),
            L("Hân Hân", HH, True, "Đầu Bự! Coi chừng!!"),
            L("A Dũng", AD5, False, "Cơ hội của tao đây rồi!! Đi chết đi Đầu Bự!!", stage="Đầu Bự phân tâm lãnh trọn loạt đòn"),
        ]),
        ("G6", "PlayerHealth", 0.25, [
            L("Đầu Bự", DB5_BH, True, "Bà ngoại... không thể nào... là bọn Đông Anh...", stage="Player còn 25% máu"),
            L("Trần Hạo Nam", THN, True, "Đầu Bự!! Tỉnh lại đi!! Mày phải sống bước xuống khỏi cái đài này, mới có thể trả thù cho bà ngoại mày được!!"),
            L("Đầu Bự", DB9, True, "Bọn chó Đông Anh... A Dũng!! Tao giết mày!!", stage="Đầu Bự tung cú đá quét làm gãy chân A Dũng"),
            L("A Dũng", AD5_V, False, "Á!! Chân tao...!!"),
        ]),
        ("G7", "Victory", 0, [
            L("Thái Tử", TT, True, "A Nam, mày định làm gì? Không được ném khăn! Danh dự Hồng Hưng...", stage="Trần Hạo Nam rút khăn trắng dưới đài"),
            L("Hân Hân", HH, True, "Nam ca! Xin anh cứu Đầu Bự đi! Đánh nữa anh ấy chết mất!"),
            L("Trần Hạo Nam", THN, True, "Cái cúp này không đáng giá bằng mạng anh em tao!"),
            L("", "", False, "Hạo Nam ném khăn trắng lên sàn. Tấm khăn bay ngang che tầm mắt khiến Đầu Bự lỡ nhịp, dính cú đấm cuối của A Dũng rồi gục xuống — A Dũng cũng khuỵu hẳn vì vết gãy ở chân!"),
            L("A Dũng", AD5_V, False, "Tao thắng rồi!! Cuối cùng tao cũng thắng mày rồi, Đầu Bự!!"),
            L("Quạ Đen", QD, False, "Khà khà! Hồng Hưng bọn mày cũng chỉ có thế thôi sao?"),
            L("Tiếu Diện Hổ", TDH, False, "Tội nghiệp thật, vừa thua trận lại vừa mất nhà."),
            L("", "", False, "", video=V_LV15C, stage="Đoạn phim kết Arc: A Dũng gãy chân bị Quạ Đen đuổi khỏi quyền quán; Đầu Bự & Hạo Nam thề báo thù"),
            L("Nghiêm Phong", NP, False, "Xong việc rồi, Quạ Đen ca."),
            L("A Dũng", AD6_TT, False, "Quạ Đen ca! Em đã liều mạng đánh thắng Hồng Hưng cho anh mà... Chân em chỉ gãy thôi, nghỉ ít tháng là đánh lại được..."),
            L("Quạ Đen", QD, False, "Cút! Bác sĩ nói chân mày phế hẳn rồi! Đông Anh tao chỉ nuôi sói săn mồi, không nuôi chó què! Cút khỏi Hắc Hổ quyền quán!"),
            L("Tiếu Diện Hổ", TDH, False, "Cầm lấy mấy đồng lẻ mà uống thuốc. Quyền vương một thời, hết giá trị lợi dụng rồi."),
            L("A Dũng", AD6_TT, False, "Đệch... Cuối cùng tao đánh đổi tất cả để được cái gì..."),
            L("Đầu Bự", DB9, True, "Bà ngoại ơi... con bất hiếu... là tại con..."),
            L("Trần Hạo Nam", THN, True, "Đầu Bự, lau nước mắt đi. Quạ Đen, Tiếu Diện Hổ, và cả thằng chó Nghiêm Phong... Món nợ máu này, Hồng Hưng chúng ta nhất định sẽ bắt Đông Anh trả gấp mười lần!"),
            L("Đầu Bự", DB9, True, "Nam ca... em sẽ không bỏ qua cho bất kỳ thằng nào trong bọn chúng!"),
        ]),
    ],
}


def content_of(line):
    if not line["text"]:
        return ""
    return f'{line["speaker"]}: {line["text"]}' if line["speaker"] else line["text"]


def build_batch_payload(char_start_row, dlg_start_row):
    """Build gsheets mutate batch JSON payload for Levels 7-15, New Characters, and Dialogues 7-15."""
    ops = []

    # 1. Add enemyCardIds header to Levels!Q1 + write Levels 7..15 to Levels!A8:Q16
    ops.append({"op": "write", "range": "Levels!Q1", "data": [["enemyCardIds"]]})
    lv_rows = []
    for lv in NEW_LEVELS:
        lv_rows.append([
            lv[0], lv[1], lv[2], lv[3], lv[4], lv[5],
            lv[6], lv[7], lv[8], lv[9], lv[10],
            lv[11], lv[12], lv[13], lv[14], lv[15], lv[16]
        ])
    ops.append({"op": "write", "range": f"Levels!A8:Q{7 + len(lv_rows)}", "data": lv_rows})

    # 2. Append new characters to Characters!A{char_start_row}:N...
    char_rows = []
    for i, c in enumerate(NEW_CHARACTERS):
        r = char_start_row + i
        formula = f'=IF(C{r}="","",IFERROR(VLOOKUP(C{r},Catalog_Images!$A$2:$B$500,2,FALSE),""))'
        char_rows.append([
            c[0], c[1], c[2], formula, c[3], c[4], c[5], c[6],
            c[7], c[8], c[9], c[10], c[11], c[12]
        ])
    ops.append({
        "op": "write",
        "range": f"Characters!A{char_start_row}:N{char_start_row + len(char_rows) - 1}",
        "data": char_rows
    })

    # 3. Write Dialogues for Level07..Level15 starting at dlg_start_row (replacing old Lv7..Lv9)
    dlg_rows = []
    r = dlg_start_row
    for lv in NEW_LEVELS:
        lid = lv[0]
        for gid, trig, thr, lines in DIALOGUES[lid]:
            for idx, ln in enumerate(lines):
                cards = ln["cards"] + ["", "", ""]
                first = (gid == "G1" and idx == 0)
                formula = f'=IF(H{r}="","",IFERROR(VLOOKUP(H{r},Catalog_Images!$A$2:$B$500,2,FALSE),""))'
                dlg_rows.append([
                    lid, gid, trig,
                    thr if trig in ("PlayerHealth", "EnemyHealth") else 0,
                    0, idx + 1, ln["isPlayer"], ln["image"], formula,
                    ln["speaker"], content_of(ln),
                    cards[0], cards[1], cards[2], ln["stage"],
                    lv[3] if first else "", lv[4] if first else "",
                    ln["video"], ln["enlarge"]
                ])
                r += 1
    ops.append({
        "op": "write",
        "range": f"Dialogues!A{dlg_start_row}:S{dlg_start_row + len(dlg_rows) - 1}",
        "data": dlg_rows
    })
    return ops, len(dlg_rows)


def main():
    os.makedirs(HERE, exist_ok=True)
    # Existing Characters has 21 rows (1 header + 20 chars) -> start at row 22
    # Existing Dialogues has Level01..Level06 in rows 2..90 -> start at row 91
    ops, dlg_count = build_batch_payload(char_start_row=22, dlg_start_row=91)
    batch_path = os.path.join(HERE, "gsheets_batch_lv7_15.json")
    with open(batch_path, "w", encoding="utf-8", newline="\n") as f:
        json.dump(ops, f, ensure_ascii=False, indent=2)
    print(f"Wrote {batch_path}: levels={len(NEW_LEVELS)}, new_chars={len(NEW_CHARACTERS)}, dialogue_rows={dlg_count}")


if __name__ == "__main__":
    main()
