# Task: concept màn mở thẻ — thẻ to hơn, thẻ vừa lật bay ra giữa màn hình

Người giao: Claude Opus. Antigravity làm phần **concept thiết kế** (ảnh mockup + prototype HTML + mô tả timeline). Không sửa file `.cs`, `.prefab`, `.unity`, `.asset`, `.meta`. Không commit.

## Hiện trạng (màn `TeammateCardRewardScreen`)
- Canvas tham chiếu **720 × 1600** (dọc, Screen Space Overlay, uGUI + DOTween).
- Panel giữa 660 × 760; tiêu đề "CHIÊU MỘ ĐỒNG ĐỘI MỚI!" / "ĐỒNG ĐỘI MỚI GIA NHẬP!", dòng phụ, hàng thẻ, dòng mô tả hiệu ứng dưới mỗi thẻ, nút dưới cùng (MỞ HẾT → sau khi lật hết đổi thành nút nhận / MỞ TIẾP (n)).
- Tối đa **3 thẻ/lượt**. Thẻ hiện 184 × 268, scale 1.18 (1 thẻ) / 1.0 (2 thẻ) / 0.88 (3 thẻ) → khi 3 thẻ mỗi thẻ chỉ ~162 px rộng: **quá nhỏ**.
- Luồng hiện tại: thẻ bay vào úp mặt (mặt sau neon) + chữ "CHẠM ĐỂ LẬT"; chạm 1 thẻ → thẻ đó tích lực, lật (scaleX), nổ hạt màu hệ, vệt sáng, badge NEW; nút MỞ HẾT lật lần lượt các thẻ còn úp (cách nhau 0.16s). Concept cũ: `docs/concepts/card-flip/concept.md` + `index.html` (giữ nhịp tích lực/lật/burst từ đó).
- Mặt trước thẻ giờ giống **ô thẻ trong Bộ sưu tập**: chỉ ảnh nhân vật trong viền neon màu hệ (đỏ Tấn công `#EB423D`, xanh Phòng thủ `#33B8F5`, xanh lá Hồi máu), không chữ. Chạm thẻ đã lật → mở thẻ lớn của Bộ sưu tập (ảnh + tên + nút i). Tham khảo: `docs/concepts/collection/02_card_view.png`, `docs/concepts/collection/play-test/01_grid.png`, `02_card_view.png`.
- Ảnh nhân vật thật để đặt vào mockup: `Assets/Project/Textures/Characters/` (ví dụ `TranHaoNam.png`, `QuaDen.png`, `ThaiTu.png`) và `Assets/Project/Textures/LevelTextures/hat_tieu.png`.

## Yêu cầu mới (từ người dùng)
1. **Thẻ hiển thị lớn hơn** ở cả 1, 2, 3 thẻ. Đề xuất kích thước cụ thể (px trên canvas 720 × 1600), bố cục hàng thẻ (3 thẻ có thể xếp so le / quạt / 2+1 nếu một hàng không đủ to), có thể nới panel hoặc bỏ panel cho thoáng.
2. **Khi 1 thẻ được mở: thẻ bay ra giữa màn hình**, phóng to (thẻ "focus"), **giữ vị trí 1–2 giây** cho người chơi ngắm (gợi ý hiển thị tên nhân vật + hệ + hiệu ứng ngắn khi focus), rồi **bay về đúng chỗ của nó** trong hàng.
3. **MỞ HẾT**: mở **tuần tự** — thẻ 1 bay ra giữa → lật → giữ → về chỗ, rồi mới tới thẻ 2, thẻ 3 (không lật đồng loạt nữa).
4. Thiết kế cách bỏ qua: chạm khi thẻ đang focus thì cho về chỗ sớm / sang thẻ tiếp; nút Back. Tổng thời gian 3 thẻ không quá dài (nêu con số).

## Cần làm rõ trong concept
- Thứ tự: thẻ bay ra giữa **rồi mới lật** ở giữa, hay lật tại chỗ rồi bay ra? Chọn 1 và giải thích (khuyến nghị: bay ra giữa khi còn úp → tích lực + lật ở giữa → giữ → về chỗ).
- Kích thước thẻ focus (px), lớp nền tối phía sau khi focus, các thẻ khác mờ/thu nhỏ thế nào.
- Timeline beat-by-beat có số giây và easing DOTween (như concept cũ), cho cả chạm 1 thẻ và MỞ HẾT 3 thẻ.
- Khi chưa lật hết mà người chơi chạm thẻ khác trong lúc thẻ đang focus thì xử lý ra sao.
- Ánh xạ uGUI: thẻ focus nên được re-parent sang 1 lớp overlay trên cùng của màn (để không bị layout group / mask cắt), dùng scaleX để lật như cũ.

## Sản phẩm cần giao (đặt trong `docs/concepts/card-reveal-focus/`)
1. `concept.md`: mục tiêu, kích thước/bố cục, timeline, xử lý skip, ánh xạ Unity (tiếng Việt, như `docs/concepts/card-flip/concept.md`).
2. `index.html`: prototype tương tác khung mobile tỉ lệ 720 × 1600 (thu nhỏ vừa màn), chuyển 1 / 2 / 3 thẻ, chạm thẻ để mở, nút MỞ HẾT, chế độ slow-mo. Dùng ảnh nhân vật thật (đường dẫn tương đối tới `Assets/...` hoặc copy vào thư mục concept).
3. 3–4 ảnh mockup PNG: `01_layout_3_cards.png` (3 thẻ úp, kích thước mới), `02_focus_center.png` (thẻ đang focus giữa màn), `03_all_revealed.png` (lật hết, nút nhận), tuỳ chọn `04_layout_1_2_cards.png`.

## Báo lại
Liệt kê file đã tạo, kích thước thẻ đề xuất, tổng thời gian MỞ HẾT 3 thẻ, và điểm nào cần người dùng chọn.
