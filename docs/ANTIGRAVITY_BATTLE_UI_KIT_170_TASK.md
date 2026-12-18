# Task A4: UI kit bổ sung cho màn đánh 1.7.0

Người giao: Claude Opus. Antigravity chỉ làm **ảnh**. Không sửa file `.cs`, `.unity`, `.prefab`, `.asset`. Không commit.

## Bối cảnh
Layout mới theo `Concept_ver_1.7.0.png` (gốc repo). UI kit đã có ở `Assets/Project/Textures/UI/Battle/` (thanh máu, khung bàn cờ 7x5, góc rồng, ô booster, nút pause/settings, banner tên màn) — **giữ đúng phong cách đó** (neon tối, viền cyan/đỏ, góc bo). Cần thêm các mảnh còn thiếu. Mỗi bên có **3 thẻ hỗ trợ + 1 ô vũ khí** (concept vẽ 2 thẻ, layout thật là 3 + vũ khí).

## Ảnh cần tạo
Lưu vào `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\UI\Battle\` (PNG RGBA nền trong suốt, viền sạch, **không chữ** — chữ do TextMeshPro vẽ). Khung dạng 9-slice: góc trang trí nằm trong 48 px mỗi góc, phần giữa đồng màu để kéo giãn.

| File | Kích thước | Nội dung |
|---|---|---|
| `vs_badge.png` | 256 x 256 | Huy hiệu tròn "VS" kiểu concept: viền đỏ neon, nền tối; chữ VS được vẽ sẵn (ngoại lệ duy nhất, là logo). |
| `header_panel_ally.png` | 640 x 200 | Khung tên + HP/MP phe ta, viền cyan neon (9-slice). |
| `header_panel_enemy.png` | 640 x 200 | Như trên, viền đỏ neon. |
| `support_panel_ally.png` | 720 x 360 | Khung hàng "Hỗ trợ phe ta", viền cyan, có dải tiêu đề phía trên (9-slice). |
| `support_panel_enemy.png` | 720 x 360 | Như trên, viền đỏ. |
| `card_slot_frame.png` | 256 x 340 | Khung ô thẻ hỗ trợ dọc, viền vàng mảnh (9-slice). |
| `card_slot_empty.png` | 256 x 340 | Ô thẻ trống: khung mờ, dấu "+" mảnh ở giữa. |
| `weapon_slot_frame.png` | 256 x 256 | Ô vũ khí: khung tròn/bát giác kim loại vàng, lòng tối để đặt icon vũ khí; vòng ngoài để code vẽ vòng hồi chiêu. |
| `cooldown_ring.png` | 256 x 256 | Vòng tròn trắng dày ~18 px, nền trong suốt (code tô màu + Image.fillAmount radial). |
| `ready_tag.png` | 200 x 64 | Nhãn nhỏ vàng góc thẻ (dạng concept "SẴN SÀNG"), không chữ. |
| `stage_frame.png` | 1080 x 640 | Khung viền mảnh quanh dải sân khấu, lòng trong suốt (9-slice). |
| `ground_shadow.png` | 512 x 128 | Bóng đổ elip mềm màu đen, tâm alpha ~0.6, mờ dần ra mép. |

## Nếu hết hạn mức tạo ảnh
Dừng tạo ảnh. Với mỗi ảnh chưa tạo: ghi vào `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\BattleUIKit\` file `<tên>.md` gồm prompt đầy đủ (tiếng Anh), ảnh tham chiếu (đường dẫn tuyệt đối, gồm concept và ảnh UI kit cũ), kích thước; copy ảnh tham chiếu chính vào thư mục đó. Thêm một dòng vào `docs/AgyPending/PENDING.md`: ngày, task A4, ảnh còn thiếu, thư mục. `ground_shadow.png` và `cooldown_ring.png` có thể vẽ bằng script (Python/PIL) thay cho tạo ảnh.

## Báo lại
Danh sách file, kích thước, viền 9-slice đề xuất (left/right/top/bottom px) cho từng khung.
