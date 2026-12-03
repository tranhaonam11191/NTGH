# Task: vẽ lại tạo hình 5 thẻ đồng đội (Trần Hạo Nam, Quạ Đen, Diệu Dương, Thái Tử, Hạt Tiêu)

Người giao: Claude Opus. Antigravity làm phần **thiết kế ảnh**. Không sửa file `.cs`, `.asset`, `.meta`.

## Mục tiêu
Ảnh thẻ hiện tại nhìn chung chung, chưa giống nhân vật trong truyện *Người Trong Giang Hồ* và chưa đủ hấp dẫn để làm thẻ sưu tầm. Vẽ lại 5 ảnh để:
- Giống đặc điểm nhận diện trong truyện (kiểu tóc, khuôn mặt, vóc dáng, trang phục, vết sẹo/hình xăm).
- Hấp dẫn kiểu thẻ gacha: dáng đứng có thần thái, góc 3/4, ánh sáng rim light mạnh, nét mực manga dày, tô màu cel-shade đậm chất truyện tranh Hồng Kông.
- Đồng bộ phong cách giữa 5 thẻ và với các thẻ khác trong `Assets/Project/Textures/Characters/`.

## Nguồn tham chiếu (bắt buộc đọc trước khi vẽ)
- Tóm tắt cốt truyện: `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`.
- Trang truyện từng chap: `D:\NTGH\Chap-*` (ảnh). Gợi ý chap: Quạ Đen 149–152, 212–219; Hạt Tiêu 171–176, 181–182; Thái Tử 183–187, 212–219; Diệu Dương 219 trở đi (tìm thêm ở các chap sau 219); Trần Hạo Nam xuất hiện xuyên suốt.
- Ảnh bìa/tranh màu: `D:\NTGH\Image\` (`TranHaoNam*.jpg`, `ThaiTu*.jpg`, ...).
- Chân dung AI đã duyệt (giữ khuôn mặt nhất quán): `D:\NTGH\Art_Vol05_DauBu-20261130T150732Z-1-001\Art_Vol05_DauBu\Portraits\` — `hao_nam_binh_tinh.png`, `qua_den_dac_y.png`, `qua_den_l09_that_the.png`, `thai_tu_huan_luyen.png`.
- Ảnh cũ cần thay (xem để biết bố cục, không bắt chước): đường dẫn ở bảng dưới.

## Định hướng từng nhân vật
| Nhân vật | File đích | Gợi ý tạo hình (kiểm chứng lại bằng trang truyện) |
|---|---|---|
| Trần Hạo Nam | `Assets/Project/Textures/Characters/TranHaoNam.png` | Đại ca Hồng Hưng, tóc dài ngang vai rẽ ngôi, ánh mắt sắc lạnh, cơ thể săn chắc; có hình xăm rồng sau lưng. Dáng đứng thủ thế hoặc khoác áo trên vai, khí chất thủ lĩnh. |
| Quạ Đen | `Assets/Project/Textures/Characters/QuaDen.png` | Trần Thiên Hùng, Đông Anh Ngũ Hổ. Đầu cạo hai bên, tóc dài buộc sau gáy, mặt dữ, nốt/vết trên má, áo da đen cổ lông. Nụ cười tàn nhẫn, phản diện đáng sợ nhưng ngầu. |
| Diệu Dương | `Assets/Project/Textures/Characters/DieuDuong.png` | Con hổ thứ ba Đông Anh, mưu sĩ lạnh lùng, sành điệu. Kiểm tra tạo hình đúng trong các chap sau 219 (tóc, kính, vest). Dáng thanh lịch, hiểm. |
| Thái Tử | `Assets/Project/Textures/Characters/ThaiTu.png` | Võ sĩ quyền anh Hồng Hưng, cơ bắp, tóc ngắn, vết sẹo (ân oán Lưu Triển Hoa), băng quấn tay, có thể đeo đai vô địch. Dáng tung đấm mạnh mẽ. |
| Hạt Tiêu | `Assets/Project/Textures/LevelTextures/hat_tieu.png` | Bạn gái Trần Hạo Nam. Ảnh cũ đã khá giống truyện (tóc ngắn đen, áo khoác cam): **giữ nhận diện**, chỉ làm hấp dẫn hơn — gương mặt xinh, biểu cảm cá tính tự tin, dáng duyên dáng, ánh sáng đẹp hơn. |

## Quy cách file
- PNG RGBA, **nền trong suốt** (alpha sạch, không viền trắng/halo), tỉ lệ **3:4**, kích thước **768 × 1024**.
- Nhân vật nửa người tới ngang đùi, đầu cách mép trên khoảng 4–6%, không cắt tay/đầu. Không chữ, không logo, không khung.
- Ghi đè đúng đường dẫn đích. **Không xóa hoặc sửa `.meta`** (giữ GUID để các thẻ không mất tham chiếu).
- Trước khi ghi đè, sao lưu ảnh cũ vào `D:\NTGH\CardArtBackup\` (tạo nếu chưa có).

## Kiểm tra
- Mở từng ảnh kiểm tra: đúng kích thước, alpha trong suốt, nhân vật giống tham chiếu.
- Tạo ảnh so sánh trước/sau `D:\NTGH\CardArtBackup\compare.png`.

## Báo lại
Liệt kê file đã ghi đè, các trang truyện đã dùng làm tham chiếu cho từng nhân vật, và điểm nào chưa chắc chắn. Không commit.
