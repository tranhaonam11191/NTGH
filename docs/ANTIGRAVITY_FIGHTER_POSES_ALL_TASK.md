# Task A2: 4 tư thế chiến đấu cho 9 nhân vật còn lại

Người giao: Claude Opus. Antigravity chỉ làm **ảnh**. Không sửa file `.cs`, `.unity`, `.prefab`, `.asset`. Không commit.

## Bối cảnh
Màn đánh 1.7.0 dùng ảnh nguyên con đổi tư thế. Quy cách, cách kiểm tra và chất lượng mong muốn **giống hệt** task đã làm: `docs/ANTIGRAVITY_FIGHTER_POSES_DEMO_TASK.md` (đọc kỹ). Mẫu đã duyệt: `Assets/Project/Demo/FighterDemo/Art/db_*.png`, `thn_*.png`. Chỉ vẽ **trang phục mặc định** của mỗi nhân vật.

## Nhân vật (thứ tự ưu tiên theo màn xuất hiện)
| Id (thư mục) | Nhân vật | Màn |
|---|---|---|
| `TuongChay` | Tượng Chạy | 1, 2 |
| `ADung` | A Dũng | 2 (người chơi), 5, 13, 15 |
| `ALac` | A Lạc | 4 |
| `DaiThienNhi` | Đại Thiên Nhi | 5 (người chơi) |
| `QuaDen` | Quạ Đen | 6, 7, 12 |
| `ThaiTu` | Thái Tử | 7 (người chơi), 14 |
| `KhungLong` | Khủng Long | 8, 9 |
| `ThapTamMuoi` | Thập Tam Muội | 10 |
| `HanTan` | Hàn Tân | 11 |

Tham khảo nhận diện: ảnh Home `Assets/Project/Textures/HomeHeroes/<Tên>/`, avatar `Assets/Project/Textures/UI/Avatars/`, `Assets/Project/Textures/Characters/`, ảnh thẻ, chân dung đã duyệt `D:\NTGH\Art_Vol05_DauBu-20261130T150732Z-1-001\Art_Vol05_DauBu\Portraits\`, trang truyện `D:\NTGH\Chap-*`, tóm tắt `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`, `D:\NTGH\TomTat_CacArc_NTGH_Chap0001_2335.txt`. Nhân vật nữ (Đại Thiên Nhi, Thập Tam Muội) giữ dáng đánh hợp vóc người. Màu vệt khí đòn đặc biệt: mỗi nhân vật một màu riêng, ghi vào báo cáo.

## Ảnh cần tạo
`D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\<Id>\<Id>_idle.png`, `<Id>_attack.png`, `<Id>_special.png`, `<Id>_hurt.png` (1024 x 1024 RGBA, quay sang PHẢI, đế giày y = 990, như task mẫu). Không tạo `.meta`.

Ngoài ra **copy** (không vẽ lại) ảnh mẫu đã có sang cùng quy ước:
- `Assets/Project/Demo/FighterDemo/Art/db_{idle,attack,special,hurt}.png` → `Assets/Project/Textures/Fighters/DauBu/DauBu_{...}.png`
- `thn_*.png` → `Assets/Project/Textures/Fighters/TranHaoNam/TranHaoNam_{...}.png`

## Nếu hết hạn mức tạo ảnh
Dừng tạo ảnh. Với mỗi ảnh chưa tạo: ghi vào `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\Fighters\<Id>\` file `<Id>_<pose>.md` gồm prompt đầy đủ (tiếng Anh), danh sách ảnh tham chiếu (đường dẫn tuyệt đối, ưu tiên ảnh idle đã tạo của chính nhân vật đó), quy cách canvas; copy ảnh tham chiếu chính vào thư mục đó. Thêm một dòng vào `docs/AgyPending/PENDING.md`: ngày, task A2, nhân vật/pose còn thiếu, thư mục.

## Báo lại
Bảng nhân vật × 4 pose (xong / chờ), màu vệt khí, chỗ nào lệch.
