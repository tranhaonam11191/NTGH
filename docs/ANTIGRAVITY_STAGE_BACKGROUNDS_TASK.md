# Task A1: nền sân khấu theo từng màn + dữ liệu trên sheet Levels

Người giao: Claude Opus. Antigravity làm **ảnh và dữ liệu sheet**. Không sửa file `.cs`, `.unity`, `.prefab`, `.asset`. Không commit.

## Bối cảnh
Bản 1.7.0 (kế hoạch `docs/Battle/Layout_1.7.0.md`): màn đánh có một dải sân khấu, hai nhân vật đứng nguyên con quay vào nhau trên mặt đường (xem `Concept_ver_1.7.0.png` ở gốc repo và video `Recordings/FighterDemo_PhuongAnB.mp4`). Mỗi màn (Level01..Level15 của arc Đầu Bự) có **một nền riêng**, nhưng **tất cả dùng chung một góc máy**, để chân nhân vật luôn chạm đúng mặt đất.

## Góc máy chuẩn (bắt buộc giống hệt nhau ở cả 15 ảnh)
- PNG **1440 x 800**, không trong suốt.
- Máy quay ngang tầm mắt (~1,5 m), ống kính ~35 mm, **phối cảnh một điểm tụ**, điểm tụ ở giữa (x = 720).
- **Đường chân trời y = 300** (tính từ trên). Mặt đất phẳng (đường, sàn, sân) từ khoảng y = 430 trở xuống tới đáy.
- **Đường chân nhân vật y = 680.** Vùng mặt đất quanh y = 600–760, rộng ~900 px ở giữa, phải **trống và phẳng** (không xe, không người, không vật cản); đồ vật, người đứng xem, xe cộ đặt hai bên mép.
- Không nhân vật chính ở tiền cảnh, không chữ Latin, không logo. Biển hiệu chữ Hán được.
- Phong cách: manhwa/manga đường phố Hồng Kông thập niên 90, nét mực đậm, tô phẳng có đổ bóng, như `Assets/Project/Scenes/Sprites/Bgr/Bgr_HongKong_Battle_Alley.jpg` và `Bgr_HongKong_Battle_Stage.jpg`. Hơi tối, độ tương phản vừa để nhân vật nổi lên.
- Làm **Level01 trước làm ảnh chuẩn**, rồi đưa ảnh đó làm tham chiếu góc máy cho 14 ảnh còn lại. Mỗi ảnh xong, chồng thử lên ảnh chuẩn để kiểm chân trời và mặt đất trùng nhau.

## Bối cảnh từng màn
Đọc kịch bản để chọn nơi và giờ: `Tools/ArcSheet/KichBan_Lv1-6`, `Tools/ArcSheet/KichBan_Lv7-15`, `Arc_DauBu_Vol05_KichBanThoai_9Level.txt`, tab `Levels` (cột `notes`) và tab `Dialogues` (cột `stageDirection`) của sheet bên dưới, tóm tắt `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`, trang truyện `D:\NTGH\Chap-*` (Vol05 khoảng chap 149–219). Màn đánh ở đâu trong truyện (hẻm, sân thượng, bến cảng, võ đài, quán bar, chợ đêm…) thì vẽ nơi đó.

## Ảnh cần tạo
`D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\StageBackgrounds\Stage_Level01.png` … `Stage_Level15.png` (tạo thư mục; không tạo `.meta`).

## Dữ liệu sheet
Google Sheet **"NTGH - Arc Đầu Bự"**, id `1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo`, tab **`Levels`** (đọc trước `docs/NTGH_GoogleSheet_And_SO_Guide.md` mục 3.2). Công cụ: `C:/Users/letua/.gemini/antigravity-cli/plugin_bin/gsheets/gsheets.exe` (`readonly export ID out.csv --sheet Levels`, `mutate import-csv ID file --sheet Levels`). **Chỉ thêm 2 cột mới** vào bên phải các cột đang có, không đổi, không xoá, không sắp lại cột/dòng nào khác:
- `stageBackground`: tên file không đuôi, vd `Stage_Level01`.
- `stageGroundY`: `0.15` (vị trí đường chân tính từ đáy ảnh, 120/800) cho mọi màn.
Trước khi ghi, export bản sao tab `Levels` ra `docs/AgyPending/backup_Levels_before_stage.csv`. Sau khi ghi, export lại và so: chỉ 2 cột mới thay đổi. Ô bắt đầu bằng `+ - = @` thì thêm `'` phía trước. **Không ghi vào sheet nào khác.**

## Nếu hết hạn mức tạo ảnh
Dừng tạo ảnh, vẫn làm phần dữ liệu sheet. Với mỗi ảnh chưa tạo: ghi vào `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\StageBackgrounds\` một file `Stage_LevelXX.md` gồm prompt đầy đủ (tiếng Anh), danh sách ảnh tham chiếu (đường dẫn tuyệt đối) và kích thước; copy ảnh tham chiếu chính vào cùng thư mục. Thêm một dòng vào `docs/AgyPending/PENDING.md`: ngày, task A1, số ảnh còn thiếu, thư mục.

## Báo lại
Danh sách ảnh đã tạo (bối cảnh mỗi màn một dòng), ảnh nào còn chờ, kết quả so sheet trước/sau.
