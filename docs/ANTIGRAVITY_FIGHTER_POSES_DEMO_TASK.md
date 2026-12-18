# Task: 4 tư thế chiến đấu cho Đầu Bự và Trần Hạo Nam (demo phương án B)

Người giao: Claude Opus. Logic do Claude làm. Antigravity chỉ làm **ảnh**. Không sửa file `.cs`, `.unity`, `.prefab`, `.asset`. Không commit.

## Bối cảnh
Bản 1.7.0 đổi màn đánh: hai nhân vật đứng nguyên con, **quay vào nhau như game đối kháng 2D**. Anim làm theo kiểu *đổi tư thế*: code đổi ảnh giữa 4 tư thế (đứng thủ, đánh, đòn đặc biệt, bị thương) rồi thêm tween (lao tới, giật lùi, rung, chớp). Vì vậy **4 ảnh của một nhân vật phải khớp nhau tuyệt đối** về mặt, tóc, trang phục, màu, nét vẽ, tỉ lệ và vị trí chân. Nếu lệch, nhân vật sẽ "biến hình" khi đổi tư thế.

Phong cách: manhwa/manga đường phố, nét đen đậm, tô màu phẳng có đổ bóng, giống hệt ảnh tham chiếu bên dưới.

## Tham khảo bắt buộc
- Đầu Bự (trang phục áo phông xám + quần jeans + giày vải): `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\HomeHeroes\DauBu\dau_bu_lv1_tucuu.png`
- Trần Hạo Nam (áo ba lỗ xám xanh, dây chuyền vàng, áo khoác da đen, quần đen, giày đen, tóc đen dài rối): `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\HomeHeroes\TranHaoNam\hao_nam_default.png`
- Chân dung đã duyệt: `D:\NTGH\Art_Vol05_DauBu-20261130T150732Z-1-001\Art_Vol05_DauBu\Portraits\dau_bu_*.png`
- Trang truyện `D:\NTGH\Chap-*` để lấy dáng đấm, đá, thế thủ. Tóm tắt: `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`.

## Quy cách chung (bắt buộc cho cả 8 ảnh)
- PNG **RGBA, nền trong suốt thật** (góc ảnh alpha = 0, không checkerboard, không nền đen). Viền sạch, không chữ, không khung, không bóng đổ dưới đất.
- Canvas **1024 x 1024**.
- **Cả hai nhân vật đều quay mặt sang PHẢI** màn hình (góc nghiêng 3/4, ngực hơi hướng ra người xem). Code sẽ lật ngang Trần Hạo Nam để hai người đối mặt.
- Toàn thân, **đế giày chạm đúng y = 990 px** (đường chân cố định), trọng tâm thân người ở khoảng **x = 420–512**. Ở tư thế đứng thủ, đầu ở khoảng y = 120. Cùng một tỉ lệ người cho cả 4 tư thế (không zoom).
- Tay/chân vươn ra phía phải (đấm, đá) được phép vượt sang nửa phải canvas, nhưng không chạm mép.

## Ảnh cần tạo
Lưu vào `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\` (không tạo `.meta`).

| File | Nội dung |
|---|---|
| `db_idle.png` | Đầu Bự thế thủ đường phố: hai nắm đấm giơ trước mặt, chân trước chân sau, gối hơi chùng, mặt lạnh lùng. |
| `db_attack.png` | Đầu Bự tung cú đấm thẳng tay phải sang phải, thân lao theo, chân sau đạp, mặt quyết liệt. |
| `db_special.png` | Đầu Bự tung đòn đặc biệt: cú đấm móc/đấm bùng nổ cực mạnh sang phải, thân xoắn hết cỡ, tóc áo bay, **vệt khí năng lượng màu cam-đỏ** quanh nắm đấm và cánh tay (vệt khí nằm trong ảnh, vẫn nền trong suốt). Mặt gầm lên. |
| `db_hurt.png` | Đầu Bự trúng đòn: đầu bật ngửa về phía **trái** (phía sau), thân gập, một tay ôm bụng/che mặt, mắt nhắm, nhăn mặt đau, chân lảo đảo lùi. |
| `thn_idle.png` | Trần Hạo Nam thế thủ, như trên (vẫn mặc áo khoác da, có thể khoác trên người thay vì vắt vai). |
| `thn_attack.png` | Trần Hạo Nam đá ngang hoặc đấm thẳng sang phải. |
| `thn_special.png` | Trần Hạo Nam đòn đặc biệt: cú đá xoay/đấm bùng nổ sang phải, áo khoác tung bay, **vệt khí năng lượng màu xanh lam-tím** quanh đòn. |
| `thn_hurt.png` | Trần Hạo Nam trúng đòn, như `db_hurt` (đầu bật về trái, gập người, đau). |

Thêm 2 ảnh hiệu ứng (nền trong suốt, 512 x 512, vật thể ở giữa):

| File | Nội dung |
|---|---|
| `fx_hit_spark.png` | Tia lửa va chạm kiểu manga: hình sao nổ nhiều cánh nhọn trắng-vàng, viền cam. |
| `fx_special_burst.png` | Vụ nổ năng lượng lớn kiểu manga: vòng xoáy/tia toả tròn, lõi trắng, viền cam-đỏ, dùng chung cho đòn đặc biệt (code sẽ đổi màu). |

## Kiểm tra trước khi báo xong
- Mở lại từng PNG: đúng kích thước, RGBA, góc alpha = 0.
- Ghép chồng 4 ảnh của mỗi nhân vật: đế giày cùng y ≈ 990, chiều cao người tương đương, mặt và trang phục giống nhau. Ảnh nào lệch thì làm lại.
- Nhân vật nhận ra ngay khi so với ảnh tham chiếu.

## Báo lại
Liệt kê file đã tạo, kích thước, mô tả ngắn, và chỗ nào chưa khớp.
