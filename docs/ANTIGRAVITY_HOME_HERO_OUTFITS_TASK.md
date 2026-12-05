# Task: ảnh nhân vật nguyên con cho Home (Đầu Bự + trang phục thẻ đồng đội)

Người giao: Claude Opus (làm phần code). Antigravity chỉ làm **hình ảnh**. Không sửa file `.cs`, `.asset`, `.unity`, `.prefab`, không động vào thư mục `Assets/`.

## Bối cảnh
Home của NTGH bỏ rig cắt phần (bone) và chuyển sang **một ảnh nguyên con cho mỗi trang phục**. Nhân vật đứng ở Home có thể là Đầu Bự (nhân vật chính arc 1) hoặc một thẻ đồng đội người chơi chọn. Mỗi thẻ có ảnh mặc định và 0 hoặc nhiều trang phục. Ảnh được hiển thị với hiệu ứng thở/nhún bằng tween, neo ở chân.

## Nguồn tham chiếu (bắt buộc đọc)
- Phong cách chung: manhua giang hồ Hồng Kông thập niên 90 (lineart đậm, tô màu kiểu truyện tranh), xem các trang trong `D:\NTGH\Chap-*` và `D:\NTGH\Image\`.
- Cốt truyện: `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`.
- Chân dung đã duyệt: `D:\NTGH\Art_Vol05_DauBu-20261130T150732Z-1-001\Art_Vol05_DauBu\Portraits\` (`dau_bu_*`, `hao_nam_*`, `han_han_*`).
- Đầu Bự 5 trang phục (phải giữ đúng thiết kế, chỉ vẽ lại độ phân giải cao): `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\DauBuSkins\dau_bu_rank_lineup_concept.png` (thứ tự trái → phải = Lv1 → Lv5) và các bản cắt nhỏ trong `...\DauBuSkins\Previews\`.
- Avatar thẻ (khuôn mặt, kiểu tóc, màu da phải khớp):
  - Trần Hạo Nam: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Characters\TranHaoNam.png`
  - Hân Hân: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\han_han_l03_bar.png`
  - Hạt Tiêu: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\hat_tieu.png` và `D:\NTGH\HatTieu_Refs\`

## Quy cách ảnh (áp dụng cho mọi ảnh)
- PNG **nền trong suốt** (alpha thật, không nền đen/trắng, không bóng đổ dưới chân, không viền glow).
- Canvas **640 × 1536** px (dọc). Nhân vật **nguyên con từ đỉnh đầu tới gót chân**, căn giữa ngang, chân chạm cách mép dưới khoảng 16 px, đầu cách mép trên khoảng 30–60 px. Không cắt mất tay, chân, vật cầm.
- Một nhân vật mỗi ảnh, không chữ, không logo, không watermark.
- Cùng phong cách lineart và cách tô của avatar thẻ hiện có để đặt cạnh nhau không lệch.
- Tất cả nhân vật đều là **người trưởng thành** (từ 20 tuổi trở lên), giữ đúng khuôn mặt trong avatar.

## Danh sách ảnh (19 ảnh)
Lưu tất cả vào `D:\NTGH\HomeHeroArt\` theo đúng tên file dưới đây.

Chia việc (2026-12-05): mục A và B (11 ảnh nam) do Meshy làm qua `Tools/HomeHeroArt/meshy_generate.py`. Antigravity chỉ làm mục C và D (8 ảnh nữ).

### A. Đầu Bự – 5 trang phục (vẽ lại HD, giữ nguyên thiết kế lineup)
| File | Trang phục |
|---|---|
| `DauBu/dau_bu_lv1_tucuu.png` | Áo thun xám, quần jean, giày vải (Lv1) |
| `DauBu/dau_bu_lv2_hongcon.png` | Áo khoác thể thao đen sọc trắng, áo ba lỗ trắng, dây chuyền bạc (Lv2) |
| `DauBu/dau_bu_lv3_songhoa.png` | Áo da đỏ rượu, sơ mi đen, boots (Lv3) |
| `DauBu/dau_bu_lv4_nhilo.png` | Vest xanh navy hai hàng khuy vàng, ghim rồng vàng (Lv4) |
| `DauBu/dau_bu_lv5_longdau.png` | Măng tô đen lót đỏ, gile thêu rồng vàng, cà vạt đỏ (Lv5) |
Tư thế giống lineup (hai tay đút túi, đứng nghiêng nhẹ) để đổi đồ không bị giật.

### B. Trần Hạo Nam – ảnh mặc định + 5 trang phục
Đại ca Đồng La Loan: trầm tĩnh, trọng nghĩa, tóc đen dài ngang vai, hình xăm rồng trên vai trái.
| File | Trang phục / tư thế |
|---|---|
| `TranHaoNam/hao_nam_default.png` | Đúng bộ trong avatar: áo ba lỗ xám xanh, áo da đen vắt vai, dây chuyền vàng, quần jean đen. Đứng thẳng, một tay giữ áo trên vai. |
| `TranHaoNam/hao_nam_01_street.png` | Sơ mi hoa Hồng Kông mở cúc, quần tây đen, giày da. Hai tay đút túi, nhìn nghiêng. |
| `TranHaoNam/hao_nam_02_suit.png` | Vest đen, sơ mi trắng mở cổ, không cà vạt. Đứng khoanh tay. |
| `TranHaoNam/hao_nam_03_biker.png` | Áo da biker đen có khóa kéo, quần da, boots, găng tay cụt ngón. Tay cầm mũ bảo hiểm ngang hông. |
| `TranHaoNam/hao_nam_04_trenchcoat.png` | Măng tô dài màu xám than, áo len cổ lọ đen. Tư thế bước tới, vạt áo bay. |
| `TranHaoNam/hao_nam_05_fight.png` | Cởi trần để lộ hình xăm rồng, quần võ đen, băng quấn tay. Thủ thế chiến đấu. |

### C. Hân Hân – ảnh mặc định + 3 trang phục
"Đóa Hồng Hộp Đêm": tóc vàng buộc đuôi ngựa cao, son đỏ đậm, vòng cổ choker tim đỏ, khuyên tai vàng. Gợi cảm, sành điệu, hiện đại.
| File | Trang phục / tư thế |
|---|---|
| `HanHan/han_han_default.png` | Đúng bộ trong avatar: áo khoác da hồng lửng, áo croptop trắng, quần jean xanh nhạt, thêm boots cổ ngắn. Một tay chống hông. |
| `HanHan/han_han_01_nightclub.png` | Đầm satin đỏ ôm body ngắn trên gối, hai dây mảnh, giày cao gót đen. Tư thế dựa hông, một tay vuốt tóc đuôi ngựa. |
| `HanHan/han_han_02_streetwear.png` | Áo croptop đen ôm, quần cargo trắng cạp trễ, áo khoác bomber hồng tuột khỏi vai, sneaker. Tư thế nghiêng người, tay đút túi, nhìn qua vai. |
| `HanHan/han_han_03_leather.png` | Đầm da đen ngắn có khóa kéo trước, boots cao quá gối, kính râm cài tóc. Tư thế bước catwalk. |

### D. Hạt Tiêu – ảnh mặc định + 3 trang phục
Tô A Tế, bạn gái Trần Hạo Nam: tóc đen ngắn tém, nhanh trí, cá tính, quyến rũ kiểu tomboy. Gợi cảm, hiện đại.
| File | Trang phục / tư thế |
|---|---|
| `HatTieu/hat_tieu_default.png` | Đúng bộ trong avatar: áo khoác jean nâu cam lửng, áo hai dây trắng, quần jean xanh, thắt lưng đen khóa tròn, sneaker trắng. Một tay chống hông. |
| `HatTieu/hat_tieu_01_biker.png` | Áo da biker đen ngắn, áo bra-top thể thao đen, quần legging da, boots. Ngồi/tựa một chân lên giả định, hoặc đứng xoay hông, tay xoay chìa khóa xe. |
| `HatTieu/hat_tieu_02_party.png` | Đầm ánh kim bạc ôm body, hở vai một bên, giày cao gót quai mảnh. Tư thế một tay chống hông, một tay cầm ly cocktail. |
| `HatTieu/hat_tieu_03_sporty.png` | Áo croptop thể thao trắng, quần short jean cạp cao, áo sơ mi caro buộc ngang hông, mũ lưỡi trai đội ngược, sneaker cao cổ. Tư thế nhảy nhẹ/bước nhún, nháy mắt. |

### Giới hạn cho trang phục nữ
Gợi cảm theo kiểu thời trang đường phố / dạ tiệc hiện đại: dáng ôm, hở vai, eo, chân. **Không** khỏa thân, không đồ lót đơn thuần, không lộ nhũ hoa hay vùng kín, không tư thế khiêu dâm. Nhân vật trông rõ là phụ nữ trưởng thành.

## Kiểm tra trước khi báo lại
- Đủ 19 file, đúng tên, đúng thư mục con.
- Mỗi file 640 × 1536, có kênh alpha, nền trong suốt thật (4 góc alpha = 0).
- Đặt các ảnh cùng nhân vật cạnh nhau: khuôn mặt nhất quán, chiều cao nhân vật tương đương.

## Báo lại
Liệt kê file đã tạo, chỗ nào chưa đạt. Không commit.
