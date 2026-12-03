# Task: ảnh Tường Chảy mặt sợ hãi cho Cutscene Lv2

Người giao: Claude Opus. Antigravity chỉ làm phần **ảnh**. Không sửa file nào khác (`.cs`, `.blend`, `.asset`, `.py`, video). Không commit.

## Bối cảnh
- Cutscene Lv2 (`BlenderIntro/KichBan_Cutscenes/Cutscene_Lv2_Surround.blend`): Tường Chảy đứng giữa con hẻm đêm, bị băng Đồng Anh, Quạ Đen và A Dũng vây kín từ hai bên, anh ta đang lùi lại.
- Ảnh đang dùng: `Assets/Project/Textures/LevelTextures/tuong_chay_l01.png` (896×1200, nền trong suốt). Mặt đang cười nhếch, tự tin, ngậm thuốc: sai cảm xúc cho cảnh bị vây.

## Yêu cầu ảnh
Dùng `Assets/Project/Textures/LevelTextures/tuong_chay_l01.png` làm ảnh tham chiếu và **chỉnh sửa** (image edit), không vẽ nhân vật khác:
- Giữ nguyên: nhân vật, kiểu tóc, áo sơ mi hoạ tiết, dây chuyền vàng, quần, tư thế, khung hình, phong cách manga mực + màu như bản gốc.
- Đổi khuôn mặt sang **sợ hãi rõ rệt**: mắt mở to, con ngươi nhỏ lại, lông mày nhướn và chụm vào giữa, miệng hé/méo (không cười), mồ hôi lạnh trên trán và thái dương, mặt hơi tái.
- Điếu thuốc: rơi khỏi môi hoặc bỏ hẳn (không ngậm thuốc nữa).
- Có thể cho vai hơi rụt lại nếu giữ được tư thế tổng thể; không bắt buộc.

## Đầu ra
- Lưu PNG vào `ArtReferences/KichBan_Vol05_ArtPack/Characters/tuong_chay_l02_so_hai.png`.
- Kích thước 896×1200, nhân vật nằm cùng vị trí và tỉ lệ như bản gốc (để thay thế trực tiếp trong cutscene).
- Nền: **trong suốt** nếu công cụ làm được. Nếu không, dùng nền một màu phẳng `#00FF00` (xanh lá thuần), không bóng đổ, không gradient; Claude sẽ tự tách nền.
- **Không** ghi đè `tuong_chay_l01.png` (cả bản trong `Assets` lẫn `ArtReferences`): bản đó vẫn dùng cho chân dung Level 1.

## Báo lại
Đường dẫn file đã lưu, kích thước, nền trong suốt hay nền xanh, và mô tả ngắn biểu cảm đã làm.
