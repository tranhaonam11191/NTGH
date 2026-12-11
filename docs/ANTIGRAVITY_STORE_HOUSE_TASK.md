# Task: ảnh quảng cáo Google Play – nâng cấp nhà Lv1 → Lv3

Người giao: Claude Opus. Antigravity chỉ làm **hình ảnh**. Không sửa gì trong `Assets/`, không sửa code. Chỉ ghi file vào `D:\Projects_UNITY\NTGH2\ntgh\StoreAssets\GooglePlay\art\`.

## Nguồn tham chiếu (bắt buộc mở xem và dùng làm ảnh đầu vào khi tạo ảnh)
- Ba trạng thái nhà thật trong game (giữ đúng thiết kế, góc nhìn, màu):
  - Lv1 cũ nát: `D:\Projects_UNITY\NTGH2\ntgh\ArtReferences\HomeHouse\Dilapidated.png`
  - Lv2 chắp vá: `D:\Projects_UNITY\NTGH2\ntgh\ArtReferences\HomeHouse\Patched.png`
  - Lv3 khang trang: `D:\Projects_UNITY\NTGH2\ntgh\ArtReferences\HomeHouse\Renovated.png`
- Nhân vật Đầu Bự (đầu đinh, không phải nhân vật khác), trang phục tăng dần theo cấp nhà:
  `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\HomeHeroes\DauBu\dau_bu_lv1_tucuu.png`, `dau_bu_lv3_songhoa.png`, `dau_bu_lv5_longdau.png`
- Phong cách: manhua giang hồ Hồng Kông thập niên 90, xem `D:\NTGH\Image\` và vài trang `D:\NTGH\Chap-*`; cốt truyện `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`.

## Ảnh cần làm
1. `house_upgrade_a.png` – dọc 9:16. Chia 3 dải chéo theo tầng từ dưới lên: dưới cùng Lv1 (cũ nát, u tối, mưa), giữa Lv2 (chắp vá, ấm hơn), trên cùng Lv3 (khang trang, rực rỡ, ánh đèn vàng, **chiếm diện tích lớn nhất, khoảng 45%**). Ranh giới giữa các dải là đường chéo sáng neon vàng. Đầu Bự đứng trong mỗi dải với trang phục tương ứng. Kiểu quảng cáo game mobile: tương phản mạnh, tia sáng, hạt vàng, cảm giác "lên đời".
2. `house_upgrade_b.png` – dọc 9:16. Một cảnh liền: ngôi nhà góc phố chiếm cả khung, bị chia **theo chiều dọc** thành 3 phần từ trái sang phải: trái Lv1 nát, giữa Lv2, phải Lv3 mới tinh, chuyển tiếp bằng vệt sáng vàng phép thuật. Đầu Bự mặc đồ Lv5 (măng tô Long Đầu) đứng tiền cảnh, dáng đại ca, nhìn thẳng.
3. `feature_bg.png` – ngang 2:1. Key art: phố neon Hồng Kông ban đêm mưa, Đầu Bự bên trái nhìn thẳng, ngôi nhà Lv3 sáng đèn phía phải, chừa khoảng tối ở giữa để đặt logo.

## Ràng buộc
- **Không chữ, không số, không logo, không watermark, không UI** (chữ do Claude ghép sau). Chỉ được có bảng neon 麻雀館 có sẵn trong ảnh nhà.
- Ảnh 1 và 2: chừa 18% phía trên thoáng, ít chi tiết, để đặt tiêu đề.
- Không máu me, không vũ khí chĩa vào người xem, không khỏa thân (ảnh hiển thị cho mọi lứa tuổi trên cửa hàng).
- Đúng giải phẫu tay/mặt; nếu ảnh lỗi thì tạo lại. Độ phân giải cao nhất có thể (tối thiểu cạnh ngắn 768 px).
- Xong thì in ra đường dẫn từng file đã lưu.
