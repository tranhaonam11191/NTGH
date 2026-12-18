# Task: ảnh vũ khí gắn vào tay nhân vật (demo phương án B)

Người giao: Claude Opus. Logic do Claude làm. Antigravity chỉ làm **ảnh**. Không sửa file `.cs`, `.unity`, `.prefab`, `.asset`. Không commit.

## Bối cảnh
Trong trận, nhân vật là ảnh nguyên con đổi theo 4 tư thế (xem `docs/ANTIGRAVITY_FIGHTER_POSES_DEMO_TASK.md`, ảnh ở `Assets/Project/Demo/FighterDemo/Art/db_*.png`). Vũ khí người chơi mua **không vẽ vào nhân vật**: code đặt một ảnh vũ khí rời vào nắm tay theo từng tư thế (vị trí + góc xoay), vũ khí nằm **sau** lớp nhân vật để nắm tay che đúng chuôi. Vì vậy ảnh vũ khí phải theo quy cách cố định dưới đây.

## Tham khảo bắt buộc
- Kiếm Nhật (Katana): `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\UI\Weapons\Katana.png` — chuôi quấn đen-trắng, chắn tay vàng, lưỡi bạc.
- Mã Loan (đao lớn): `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\UI\Weapons\MaLoan.png` — chuôi vàng chạm hình rồng/chim có gai, lưỡi bạc cong to bản, mũi nhọn vểnh.
- Phong cách nét: giống ảnh nhân vật `Assets/Project/Demo/FighterDemo/Art/db_idle.png` (manhwa, nét đen đậm, tô phẳng có đổ bóng) để vũ khí không lạc tông khi ghép.
- Giữ đúng nhận diện vũ khí như icon (màu, hình chuôi, hình lưỡi).

## Quy cách (bắt buộc)
- PNG **RGBA, nền trong suốt thật**, góc alpha = 0, viền sạch, không bóng, không chữ.
- Canvas **1024 x 256**.
- Vũ khí **nằm ngang**, **chuôi bên trái, mũi/lưỡi chỉ sang PHẢI**, lưỡi (cạnh sắc) hướng **lên trên**.
- **Điểm cầm** (giữa đoạn chuôi, chỗ nắm tay ôm vào) nằm đúng **(x = 150, y = 128)**. Đường trục chuôi chạy ngang qua y = 128.
- Đầu chuôi (pommel) ở khoảng x = 60–90. Phần chuôi từ đầu chuôi tới chắn tay dài khoảng 160–200 px (vừa một nắm tay ~110 px che giữa chuôi).
- Katana: tổng chiều dài tới mũi khoảng x = 960. Mã Loan: lưỡi to bản, mũi tới khoảng x = 900, chiều cao lưỡi tối đa ~150 px, vẫn nằm gọn trong canvas.

## Ảnh cần tạo
Lưu vào `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\` (không tạo `.meta`).

| File | Nội dung |
|---|---|
| `weapon_katana.png` | Kiếm Nhật theo quy cách trên. |
| `weapon_maloan.png` | Đao Mã Loan theo quy cách trên. |
| `fx_slash.png` | 1024 x 512, nền trong suốt: một vệt chém hình lưỡi liềm kiểu manga (cung cong từ trái-trên vòng xuống phải-dưới), lõi trắng, viền mờ dần, màu trắng-xám trung tính để code tô màu. |

## Kiểm tra trước khi báo xong
- Mở lại từng PNG: kích thước, RGBA, góc alpha = 0.
- Đánh dấu thử điểm (150,128) trên một bản sao ở thư mục scratch: điểm này phải nằm giữa chuôi.

## Báo lại
Liệt kê file, kích thước, toạ độ đầu chuôi / chắn tay / mũi đo được.
