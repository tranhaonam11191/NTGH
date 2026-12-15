# Task: ảnh tung chiêu đặc biệt (Mana Special Move)

Người giao: Claude Opus. Logic do Claude làm. Antigravity chỉ làm **ảnh**. Không sửa file `.cs`, `.unity`, `.prefab`, `.asset`.

## Bối cảnh
Trận đấu có thêm thanh mana. Khi đầy mana, nhân vật tự tung chiêu đặc biệt: một dải banner ngang chạy qua giữa màn hình (khoảng 1 giây) gồm **nền speed line** và **ảnh nhân vật đang ra đòn** trượt vào từ cạnh màn hình, sau đó 3 thanh kiếm bay vào đối thủ. Nền và nhân vật là **hai ảnh riêng** để code tự ghép và animate.

Phong cách game: anime/manhwa đường phố, UI neon tối (xem `Assets/Project/Textures/UI/Common/`), chân dung nhân vật trong `Assets/Project/Textures/LevelTextures/dau_bu_*.png`.

## Tham khảo bắt buộc
- Chân dung Đầu Bự đã duyệt: `D:\NTGH\Art_Vol05_DauBu-20261130T150732Z-1-001\Art_Vol05_DauBu\Portraits\dau_bu_*.png` (nhất là `dau_bu_l03_luyen_quyen.png`, `dau_bu_l05_chung_ket.png`, `dau_bu_l09_mua_chien.png`).
- Trang truyện: các thư mục `D:\NTGH\Chap-*` (Vol05 khoảng chap 149-219) để lấy dáng đấm, tóc, áo.
- Tóm tắt: `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`, `D:\NTGH\TomTat_CacArc_NTGH_Chap0001_2335.txt`.
- Giữ đúng nhận diện Đầu Bự (đầu to, kiểu tóc, trang phục) như chân dung đã duyệt.

## Ảnh cần tạo
Lưu vào thư mục mới `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\SpecialMove\` (PNG, không tạo `.meta`, Unity tự sinh).

| File | Kích thước | Nội dung |
|---|---|---|
| `special_dau_bu.png` | 1024 x 1024 | Đầu Bự tung cú đấm thẳng về phía trước (nắm đấm hướng sang **phải** màn hình, hơi về phía người xem), **mặt tức giận** (nghiến răng, mắt trợn, gân), nửa người trên tới hông, tóc/áo bay theo lực đấm, có vệt khí quanh nắm đấm. **Nền trong suốt** (alpha thật, không checkerboard), viền sạch, không chữ, không khung. Nhân vật chiếm ~85% chiều cao. |
| `special_bg_player.png` | 1440 x 640 | Nền dải banner: speed line hướng tâm/ngang chạy từ phải sang trái, tông **cam-vàng-đỏ** rực, tâm sáng lệch phải, hai mép trên/dưới tối dần. Không nhân vật, không chữ. Có thể là ảnh đặc (không cần alpha). |
| `special_bg_enemy.png` | 1440 x 640 | Như trên nhưng tông **tím-đỏ thẫm**, hướng speed line ngược lại (tâm sáng lệch trái) vì địch đánh từ phía trên xuống. |

## Kiểm tra trước khi báo xong
- Mở lại từng PNG kiểm kích thước và kênh alpha (`special_dau_bu.png` phải RGBA, góc ảnh alpha = 0).
- Đầu Bự nhận ra được ngay khi so với chân dung đã duyệt.

## Báo lại
Liệt kê file đã tạo, kích thước, mô tả ngắn. Không commit.
