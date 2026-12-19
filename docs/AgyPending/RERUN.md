# Ảnh agy còn thiếu (1.7.0): chạy lại bằng tay

Cập nhật 2026-12-19. Lịch chạy tự động đã tắt; chạy lại khi hạn mức tạo ảnh của agy đã reset.

Lượt gần nhất: 19/12 khoảng 16:00, thêm 12 pose (đã import, gán vào game, commit `07999ab`), rồi hết hạn mức ảnh. Hạn mức reset khoảng 21:00 ngày 19/12.

Mỗi lượt hạn mức chỉ tạo được khoảng 9–12 ảnh rồi báo `RESOURCE_EXHAUSTED` (HTTP 429); khoảng 5 giờ sau mới reset. `agy usage` không cho biết hạn mức tạo ảnh, chỉ cho biết hạn mức Gemini.

## Còn thiếu: 29 ảnh

### Pose nhân vật: 22 ảnh

Lưu vào `Assets/Project/Textures/Fighters/<Id>/<Id>_<pose>.png`. Mỗi ảnh có prompt `docs/AgyPending/Fighters/<Id>/<Id>_<pose>.md` và ảnh tham chiếu trong cùng thư mục.

| Thứ tự | Id | Nhân vật | idle | attack | special | hurt |
|---|---|---|---|---|---|---|
| 1 | `TuongChay` | Tượng Chạy | Có | Có | Có | Có |
| 2 | `ADung` | A Dũng | Có | Có | Có | Có |
| 3 | `ALac` | A Lạc | Có | Có | Có | Có |
| 4 | `DaiThienNhi` | Đại Thiên Nhị (nam) | Có | **Thiếu** | **Thiếu** | Có |
| 5 | `QuaDen` | Quạ Đen | **Thiếu** | **Thiếu** | **Thiếu** | **Thiếu** |
| 6 | `ThaiTu` | Thái Tử | **Thiếu** | **Thiếu** | **Thiếu** | **Thiếu** |
| 7 | `KhungLong` | Khủng Long | **Thiếu** | **Thiếu** | **Thiếu** | **Thiếu** |
| 8 | `ThapTamMuoi` | Thập Tam Muội (nữ) | **Thiếu** | **Thiếu** | **Thiếu** | **Thiếu** |
| 9 | `HanTan` | Hàn Tân | **Thiếu** | **Thiếu** | **Thiếu** | **Thiếu** |

Đã có đủ 4 pose: `DauBu`, `TranHaoNam` (dùng làm mẫu tỉ lệ), `TuongChay`, `ADung`, `ALac`.

Quy cách (chi tiết trong `docs/ANTIGRAVITY_FIGHTER_POSES_ALL_TASK.md`): PNG 1024×1024 RGBA, nền trong suốt, quay mặt sang phải, chân chạm y=990, cùng chiều cao với mẫu `DauBu`. Làm đủ 4 pose của một nhân vật rồi mới sang nhân vật kế; pose sau lấy `<Id>_idle.png` làm tham chiếu khóa mặt và trang phục.

Màu khí (`m_fighterAuraColor` trong CharacterData, dùng cho hiệu ứng nổ khi ra chiêu) phải khớp vệt khí trong ảnh `special`. Menu gán pose không tự đổi màu này.

| Id | Màu vệt khí trong ảnh | Màu khí trong data |
|---|---|---|
| `DauBu` | Cam lửa | Đã khớp (1, 0.5, 0.1) |
| `TuongChay` | Vàng | Đã khớp (1, 0.78, 0.15) |
| `ADung` | Xanh lá | Đã khớp (0.2, 0.9, 0.4) |
| `ALac` | Đỏ | Đã khớp (1, 0.18, 0.15) |
| `TranHaoNam` | Xanh dương tím | **Chưa**, đang để cam |
| `DaiThienNhi` | Xanh dương `#1565FF` (theo prompt) | **Chưa**, chờ ảnh `special` |
| `QuaDen` | Tím `#6A1B9A` (theo prompt) | **Chưa**, chờ ảnh |
| `ThaiTu` | Vàng kim `#FFB300` (theo prompt) | **Chưa**, chờ ảnh |
| `KhungLong` | Xanh ngọc `#00BFA5` (theo prompt) | **Chưa**, chờ ảnh |
| `ThapTamMuoi` | Hồng `#F50057` (theo prompt) | **Chưa**, chờ ảnh |
| `HanTan` | Xanh băng `#90D5FF` (theo prompt) | **Chưa**, chờ ảnh |

Ảnh nổ `Fx/fx_special_burst.png` vốn màu cam và bị nhân với màu khí, nên các màu xanh dương, tím, xanh băng sẽ ra xỉn. Cần đổi ảnh nổ sang trắng xám trước khi đặt các màu này.

### Nền màn chơi: 7 ảnh

Lưu vào `Assets/Project/Textures/StageBackgrounds/Stage_LevelXX.png`. Prompt: `docs/AgyPending/StageBackgrounds/Stage_LevelXX.md`; tham chiếu góc máy: `Stage_Level01.png`.

| Nền | Bối cảnh |
|---|---|
| `Stage_Level07` | Đông Anh vs Hồng Hưng (xem prompt) |
| `Stage_Level10` | Quán bar / phòng VIP của Hàn Tân ban đêm |
| `Stage_Level11` | Bến tàu ven cảng đêm mưa bão |
| `Stage_Level12` | Quảng trường và hẻm cũ Macau đêm mưa |
| `Stage_Level13` | Khu phố Du Ma Địa đêm hỗn chiến |
| `Stage_Level14` | Thái Tử Quyền Quán lúc hoàng hôn |
| `Stage_Level15` | Nhà thi đấu, võ đài chung kết ban đêm |

Tùy chọn: `Stage_Level09` đang khá giống `Stage_Level01`, có thể tạo lại.

Quy cách (chi tiết trong `docs/ANTIGRAVITY_STAGE_BACKGROUNDS_TASK.md`): PNG 1440×800, ngang tầm mắt, ống kính 35 mm, một điểm tụ ở giữa (x=720), đường chân nhân vật y=680 phải nằm trên mặt sàn, khoảng 900 px ở giữa để trống. Phải khớp góc máy với `Stage_Level01.png`; các nền đã có đều có điểm tụ ở khoảng y≈490.

## Cách chạy

Từ Git Bash, ở thư mục gốc dự án. Kiểm tra hạn mức trước:

```bash
agy usage
```

Cách gọn nhất: giao cả file này cho agy (một task, làm pose trước rồi đến nền):

```bash
bash Tools/Agy/agy_guard.sh agy_rerun.log Rerun -- -p "Đọc và thực hiện docs/AgyPending/RERUN.md: tạo các ảnh đang ghi Thiếu trong hai bảng, pose nhân vật trước rồi đến nền, đúng quy cách và nơi lưu trong file. Kiểm tra từng ảnh trước khi lưu. Mỗi ảnh xong thì đổi ô tương ứng trong bảng thành Có và sửa số đếm ở đầu mục. Hết hạn mức ảnh (429) thì dừng, ghi lại ảnh còn thiếu trong bảng và PENDING.md." --add-dir "D:\NTGH" --add-dir "D:\Projects_UNITY\NTGH2\ntgh" --dangerously-skip-permissions
```

`agy_guard.sh` tự dừng khi hạn mức Gemini đạt 98% đã dùng (exit code 98) và ghi một dòng vào `PENDING.md`.

Hoặc tách thành hai task chạy song song (mỗi lệnh một cửa sổ).

Pose nhân vật:

```bash
bash Tools/Agy/agy_guard.sh agy_poses.log Poses -- -p "Tiếp tục task docs/ANTIGRAVITY_FIGHTER_POSES_ALL_TASK.md: tạo các pose còn thiếu theo bảng trong docs/AgyPending/RERUN.md, đúng thứ tự (TuongChay attack/special trước). Dùng prompt và ảnh tham chiếu sẵn ở docs/AgyPending/Fighters/<Id>/. Đại Thiên Nhị là NAM. Đúng quy cách 1024x1024 RGBA nền trong, quay phải, chân y=990, cùng tỉ lệ với DauBu. Lưu vào Assets/Project/Textures/Fighters/<Id>/. Hết hạn mức ảnh thì dừng, cập nhật bảng trong docs/AgyPending/RERUN.md và dòng A2 trong PENDING.md." --add-dir "D:\NTGH" --add-dir "D:\Projects_UNITY\NTGH2\ntgh" --dangerously-skip-permissions
```

Nền màn chơi:

```bash
bash Tools/Agy/agy_guard.sh agy_stages.log Stages -- -p "Tiếp tục task docs/ANTIGRAVITY_STAGE_BACKGROUNDS_TASK.md: tạo các nền còn thiếu theo bảng trong docs/AgyPending/RERUN.md. Dùng prompt ở docs/AgyPending/StageBackgrounds/ và Stage_Level01.png làm tham chiếu góc máy (chồng ảnh mới lên Level01 để so). PNG 1440x800, điểm tụ giữa, đường chân y=680 nằm trên mặt sàn, giữa để trống. Lưu vào Assets/Project/Textures/StageBackgrounds/. Không sửa Google Sheet. Hết hạn mức ảnh thì dừng, cập nhật bảng trong docs/AgyPending/RERUN.md và dòng A1 trong PENDING.md." --add-dir "D:\Projects_UNITY\NTGH2\ntgh" --dangerously-skip-permissions
```

Log nằm ở file đầu tiên truyền cho `agy_guard.sh` (`agy_poses.log`, `agy_stages.log`); đừng commit hai file này.

## Sau khi ảnh về

1. Xem nhanh ảnh: pose đứng đúng đường chân và cùng cỡ với `DauBu`; nền khớp góc máy với `Stage_Level01`.
2. Trong Unity: **NTGH > Battle > Assign Fighter Poses** và **NTGH > Battle > Assign Stage Backgrounds**. Console in bảng các nhân vật/màn đã gán.
3. Đặt màu khí của nhân vật vừa có ảnh `special` theo bảng màu khí ở trên.
4. Cập nhật các bảng trong file này, `PENDING.md`, và dòng 100 sheet Backlog.

Nhân vật chưa có pose vẫn chơi được: game dùng ảnh thẻ mờ chân; thiếu pose đánh/đặc biệt thì dùng pose idle. Màn chưa có nền dùng nền hẻm mặc định.
