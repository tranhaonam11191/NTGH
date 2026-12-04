# Task: concept UI mới cho Home + popup + thẻ, bám đúng logic và theme game NTGH

Người giao: Claude Opus. Antigravity làm phần **concept thiết kế** (ảnh mockup + UI kit + mô tả). Không sửa file `.cs`, `.prefab`, `.unity`, `.asset`, `.meta`. Không commit.

## Bối cảnh
Vòng trước bạn đã làm `C:\Users\letua\.gemini\antigravity\brain\4090cdcb-1189-4703-8b32-0a762050dc52\ui_redesign_concept.md` (Phương án A "Triad Tactile" / B "Neon Street" / C "Lightbox"). Người dùng chọn **A làm nền**, nhưng bản đó có những lỗi sau và phải sửa trong vòng này:

1. **Home bỏ mất căn nhà nâng cấp.** Nền Home thật là **mặt tiền căn nhà của Đầu Bự** (tường, cửa cuốn, mái hiên) và được nâng cấp qua 3 cấp: `Dilapidated` (tồi tàn) → `Patched` (vá víu) → `Renovated` (sửa sang). Concept phải vẽ trên đúng căn nhà này, không vẽ một con phố chung chung.
2. **Nhân vật sai.** Đầu Bự: **đầu cạo trọc/húi cua sát, mặt vuông, cơ bắp, áo thun xám, quần jean, giày vải**, nét manhua Hồng Kông tả thực (xem ảnh chụp Home hiện tại). Không vẽ nhân vật tóc dài hay áo da đỏ.
3. **Vẽ tính năng game không có.** Bỏ hết những thứ sau:
   - Tab phân loại `CẬN CHIẾN / ĐẶC BIỆT` (catalog vật phẩm không có trường phân loại).
   - Thanh EXP, cấp bậc/rank `TỨ CỬU` và khung avatar người chơi.
   - Nút `VÀO TRẬN` trong popup Đội hình (popup mở từ Home, không có luồng chuẩn bị trận).
   - Nút `CHƠI LẠI` trong Cài đặt.
   - 3 sao trên popup Chiến thắng.
   - Điều kiện "Mở ở Màn 8" trên vật phẩm.
4. Tiền tệ trong game là **tiền giấy/đô (icon tờ tiền)**, không phải đồng xu. Vũ khí chỉ là **vũ khí cận chiến/đường phố** (mã tấu, dao, gậy, ống tuýp, tay đấm thép...), không có súng.

## Hướng thiết kế: "A tinh chỉnh"
- Chất liệu của A: nền sơn mài tối `#141A21`, viền đồng giả cổ `#D6A856`, đỏ chu sa `#B81D24` cho CTA, neon ngọc `#2EE6B8` làm điểm nhấn, hổ phách `#F5A623` cho tiền/mua. Đồng bộ với UI Battle đang có: `Assets/Project/Textures/UI/Battle/board_frame_7x5.png`, `dragon_corner_*.png`, `title_stage_banner.png`, `bar_frame.png`.
- Lấy từ B: **mỗi tính năng có một màu nhấn riêng chỉ trên icon** (khung nút vẫn chung một kiểu đồng). Tiêu đề popup có thể là **biển hiệu hộp đèn neon gắn trên khung đồng** để giữ chất phố đêm Vượng Giác.
- Tông: phố đêm Hồng Kông thập niên 90, bang hội Hồng Hưng, manhua gai góc. Không làm kiểu sticker casual sáng màu như C.
- Chữ tiếng Việt có dấu đầy đủ, in hoa, đậm. **Font: dùng họ Noto Sans** (đã có trong dự án tại `Assets/Project/Font/NotoSans/`, cùng bản JP/KR/Arabic) vì game sẽ hỗ trợ đa ngôn ngữ. Tiêu đề/nút dùng Noto Sans đậm (Bold/Black, có thể là bản Condensed của Noto); không dùng font chỉ hỗ trợ tiếng Latin và tiếng Việt.

## Logic thật cần thể hiện

### Home (`Home.unity`), canvas dọc 720 × 1600
Ảnh chụp hiện tại: `docs/concepts/collection/play-test/04_home_button.png`. Các thành phần **thật** (không thêm, không bớt):
- **HUD trên:** Tim `5/5` + chữ `FULL` khi đầy, nút `+` mở popup mua tim (tối đa 5 tim, hồi theo thời gian). Tiền `2,100` + nút `+`. Không có avatar/EXP.
- **Nút tính năng:** Cài đặt, Sự kiện (có chấm đỏ), Vũ khí, Trang phục, Đội hình, Bộ sưu tập. Nút `NHÀ CỬA` vào chế độ nâng cấp nhà. Nút `CHƠI` to (có thể đặt dải tên màn, ví dụ `MÀN 5 · <tên màn>`).
- **Ẩn/hiện theo FTUE:** nút chưa mở thì **ẩn hẳn** (không hiện khóa). Đội hình mở sau Lv2, Nhà cửa sau Lv3, Trang phục sau Lv4, Vũ khí sau Lv5. Bố cục phải vẫn đẹp khi **chỉ có nút CHƠI** (người mới) và khi đủ hết nút. Vẽ cả hai trạng thái.
- Có **chấm đỏ thông báo** trên nút (thẻ mới, sự kiện).
- **Nút tính năng (Cài đặt, Sự kiện, Vũ khí, Trang phục, Đội hình, Bộ sưu tập, Nhà cửa): chỉ có icon, không có nhãn chữ.** Icon to, chiếm khoảng 75–80% ô nút (ô khoảng 120–128 px trên canvas 720), khung đồng chung, màu nhấn riêng của icon. Bố cục 2 cột 3+3 ở nửa trên. Icon phải đủ rõ nghĩa khi không có chữ.
- **Nút `CHƠI` cố định ở chính giữa theo chiều ngang** (neo giữa đáy màn), dù có hay không có nút `NHÀ CỬA`. `NHÀ CỬA` là nút phụ nhỏ hơn đặt bên cạnh (ví dụ nút vuông bên trái, có nút cân bằng hoặc khoảng trống tương ứng bên phải), không được đẩy `CHƠI` lệch khỏi tâm.
- Giữa màn hình chừa chỗ cho Đầu Bự (nhân vật thay trang phục được) đứng trước căn nhà.

### Popup chọn vật phẩm (`ItemSelectPopup`), dùng chung cho Vũ khí / Trang phục / Nhà cửa
Mỗi vật phẩm có: ảnh, tên, dòng phụ (subtitle), chỉ số (vũ khí `+X CÔNG`, trang phục `+X HP`), cách mở khóa là một trong **Miễn phí / Vàng (giá) / Xem quảng cáo (số lần)**. Trạng thái: **Đang dùng**, **Đã mở (bấm Chọn)**, **Mua bằng vàng**, **Mở bằng xem QC**. Trên đầu popup hiện số tiền đang có. Không có tab lọc.

### Thẻ đồng đội (dùng ở Đội hình, Bộ sưu tập, màn mở thẻ)
Mỗi thẻ có: ảnh nhân vật nửa người (tỉ lệ 3:4), tên, danh hiệu (`title`), phe (`faction`, ví dụ Hồng Hưng / Đông Anh), **hệ** và chỉ số:
- **Tấn công** (đỏ `#EB423D`): `+X Công`.
- **Phòng thủ** (xanh `#33B8F5`): giảm X sát thương mỗi đòn địch.
- **Hồi máu** (xanh lá): hồi X–Y máu mỗi lần ăn ô, hoặc hồi theo thời gian.

Thẻ có thể mua bằng vàng hoặc nhận từ màn mở thẻ. Trạng thái trong Bộ sưu tập: **đã có** và **chưa có** (bóng đen + dấu `?`). Không có độ hiếm (rarity).

Ảnh thật để đặt vào mockup: `Assets/Project/Textures/Characters/` (`TranHaoNam.png`, `QuaDen.png`, `ThaiTu.png`, `DieuDuong.png`, `KimMaoHo.png`, `LapHoa.png`...) và `Assets/Project/Textures/LevelTextures/hat_tieu.png`. Thẻ hiện tại: `docs/concepts/collection/02_card_view.png`, `docs/concepts/collection/play-test/01_grid.png`.

### Popup Đội hình (`TeammateSquadPopup`)
- **Khay 4 ô đang ra trận** (`MaxSquadSlots = 4`): ô có thẻ có nút gỡ, ô trống có dấu `+`.
- Bên dưới là danh sách thẻ, mỗi thẻ ở một trong ba trạng thái: **Đã chọn**, **Thêm**, hoặc **giá vàng** (chưa sở hữu).
- Được thêm tab lọc theo hệ `TẤT CẢ / TẤN CÔNG / PHÒNG THỦ / HỒI MÁU` (đây là dữ liệu có thật).
- Không có nút `VÀO TRẬN`; popup đóng bằng nút `X`.

### Popup hệ thống
- **Cài đặt:** Nhạc, Âm thanh, Rung.
- **Mua tim:** tim hiện tại / tối đa, đồng hồ hồi; mua bằng vàng hoặc xem QC.
- **Không đủ vàng.**
- **Thắng:** phần thưởng vàng, có thể có thẻ.
- **Thua.**

## Yêu cầu chính: thẻ đồng đội phải bắt mắt hơn
Thiết kế lại khung thẻ cho đẹp kiểu thẻ sưu tầm/gacha nhưng vẫn hợp chất giang hồ:
- Khung kim loại đồng có **màu hệ** (viền và dải tên đổi màu theo hệ), icon hệ ở góc (kiếm / khiên / chữ thập), dải tên nhân vật, dòng danh hiệu hoặc phe, ô chỉ số rõ.
- Nền sau nhân vật mang không khí phố Hồng Kông (neon mờ, halftone nhẹ) theo màu hệ, và có rim light làm nhân vật nổi lên.
- Đề xuất **3 biến thể kích thước**:
  - **Ô nhỏ** trong lưới Bộ sưu tập/Đội hình: khoảng 184 × 268 px, chỉ ảnh, viền và icon hệ, có thể thêm tên ngắn.
  - **Thẻ vừa** ở khay ra trận.
  - **Thẻ lớn** ở màn chi tiết/màn mở thẻ: đầy đủ tên, danh hiệu, phe, mô tả kỹ năng.
- Mặt sau thẻ (lúc chưa lật ở màn mở thẻ): logo/hoa văn bang hội, không dùng chữ có bản quyền.
- Trạng thái **chưa có** (bóng đen) và **đang ra trận** (huy hiệu/viền sáng).
- Khung thẻ phải dựng được trong Unity: khung là ảnh **9-slice hoặc ảnh cố định tách lớp** (khung / nền màu hệ / ảnh nhân vật / chữ TMP / icon). Màu hệ phải đổi được bằng bộ sprite theo hệ hoặc bằng tint (nêu rõ chọn cách nào). Chữ là TMP, không vẽ chết vào ảnh.

## Ràng buộc kỹ thuật (để dựng được trong Unity uGUI)
- Mọi khung đều phải dựng được bằng **9-slice**. Góc trang trí (rồng, đồng) là **ảnh tách riêng** đặt ở 4 góc; biển tiêu đề cũng là ảnh riêng. Ghi lại vùng border 9-slice (px) cho từng sprite.
- Nút có 4 preset: **Đỏ CTA / Ngọc xác nhận / Hổ phách mua / Xám khóa-hủy**, mỗi preset có trạng thái thường và nhấn. Ánh bóng và vát cạnh nằm sẵn trong sprite nên mỗi preset là một bộ sprite riêng (không tint từ sprite trắng).
- Tiêu đề popup rộng tối đa khoảng 620 px trên canvas 720; vùng bấm tối thiểu 88 px.

## Sản phẩm cần giao (đặt trong `docs/concepts/ui-redesign/`)
1. `concept.md` (tiếng Việt): định hướng, bảng màu, font, quy tắc cho từng màn và thẻ, bảng ánh xạ sang Unity (sprite nào thay `ui_neon_panel_fill`, `ui_neon_border_*`, `icon_neon_*` trong `Assets/Project/Textures/UI/Common/`; kích thước và border 9-slice), và danh sách điểm cần người dùng chọn.
2. Mockup PNG tỉ lệ **720 × 1600** (hoặc 1440 × 3200):
   - `01_home_full.png`: Home đủ nút, nhà cấp `Patched`, Đầu Bự đúng tạo hình.
   - `02_home_new_player.png`: Home chỉ có nút CHƠI, HUD và Cài đặt; nhà cấp `Dilapidated`.
   - `03_item_select_weapon.png`: popup Vũ khí đủ 4 trạng thái (đang dùng / chọn / vàng / xem QC).
   - `04_squad_popup.png`: popup Đội hình (khay 4 ô + lưới thẻ mới + tab hệ).
   - `05_collection.png`: lưới Bộ sưu tập với thẻ mới, có cả ô chưa có.
   - `06_card_detail.png`: thẻ lớn ở màn chi tiết.
   - `07_system_popups.png` (có thể ngang): Cài đặt, Mua tim, Không đủ vàng, Thắng, Thua.
3. `08_card_sheet.png`: bảng thẻ, gồm 3 hệ × 3 kích thước, mặt sau, trạng thái chưa có và đang ra trận. Dùng ảnh nhân vật thật.
4. `09_ui_kit.png`: bảng UI kit gồm khung popup tách lớp, biển tiêu đề, 4 preset nút × 2 trạng thái, nút tròn (đóng / cài đặt / +), icon tính năng mới, pill tiền và tim, chấm đỏ, thanh trượt, công tắc.
5. Tùy chọn: `index.html`, prototype bấm thử Home → các popup (khung 720 × 1600 thu nhỏ vừa màn).

## Báo lại
Liệt kê các file đã tạo, font đề xuất, cách đổi màu theo hệ cho thẻ (bộ sprite riêng hay tint), những chỗ đã cố ý khác bản A cũ, và các điểm cần người dùng chọn.

## Quyết định đã chốt (người dùng, 2026-12-04), áp dụng cho bản FINAL
1. **Font:** họ Noto Sans (đã có trong dự án). Tiêu đề và nút dùng Noto Sans Black/ExtraBold, có thể bản Condensed; nội dung dùng Noto Sans Bold. Bỏ Barlow Condensed và Be Vietnam Pro. Lý do: game sẽ hỗ trợ đa ngôn ngữ (Noto có bản JP/KR/Arabic dùng làm fallback).
2. **Home:** nút tính năng xếp 2 cột 3+3 ở nửa trên, **chỉ có icon, không chữ**, icon lớn. `CHƠI` cố định chính giữa đáy màn; `NHÀ CỬA` là nút icon vuông bên trái.
3. **Dải tên màn** trên nút `CHƠI`: giữ.
4. **Góc trang trí popup:** dùng lại `Assets/Project/Textures/UI/Battle/dragon_corner_*.png` của màn Battle.
5. **Biển tiêu đề:** giữ 3 màu theo ngữ cảnh (Ngọc mặc định / Hổ phách cho Thắng và Không đủ tiền / Đỏ cho Mua tim và Thua).
6. **Thứ tự triển khai:** đợt 1 làm Thẻ đồng đội + Bộ sưu tập + Đội hình; đợt 2 làm UI kit + Home + popup hệ thống.
