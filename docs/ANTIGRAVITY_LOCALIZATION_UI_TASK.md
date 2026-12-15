# Task: dịch chữ giao diện (bảng UI) sang 4 ngôn ngữ

Người giao: Claude Opus. Claude đã làm xong phần code (bảng `UI`, chọn ngôn ngữ trong Settings, đổi chữ ngay khi chọn).
Antigravity làm phần **dịch**. Không dùng terminal. Không sửa file nào trong `Assets/`. Chỉ ghi hai file ở mục *Đầu ra*.

Ngôn ngữ đích: **English**, **中文 giản thể**, **ภาษาไทย**, **Bahasa Indonesia**. Bản gốc là tiếng Việt (cột `vietnamese`).

## File cần dịch

1. `docs/Localization/Content/UI.csv`: 234 dòng, toàn bộ mới (`status` = `NEW`).
   - Dòng `UI_<TÊN>` không kèm tên màn hình là chữ do code đặt (nút, nhãn, thông báo, mẫu câu có `{0}`).
   - Dòng `UI_<MÀNHÌNH>_<ĐƯỜNG DẪN>` là chữ tĩnh trên prefab hoặc scene; cột `context` ghi màn hình và đường dẫn object.
2. `docs/Localization/Content/Items.csv`: chỉ 3 dòng `CARD_THEME_*_LABEL` có `status` = `NEW` (nhãn loại thẻ CÔNG / HỒI / THỦ). Không đụng các dòng khác.

Các cột: `id, context, status, vietnamese, english, chinese, thai, indonesian`.
- **Không sửa** `id`, `context`, `status`, `vietnamese`. Không thêm, xóa hoặc đổi thứ tự dòng. Giữ hàng tiêu đề, giữ UTF-8.
- Điền đủ 4 cột ngôn ngữ cho mọi dòng cần dịch.

## Quy tắc

- Đây là chữ trên **nút, nhãn, tab, huy hiệu**: phải ngắn. Không quá khoảng 1,3 lần độ dài bản tiếng Việt; nhãn 1–2 từ (TRỐNG, KHÓA, MỚI, ĐỔI, HỦY) giữ 1–2 từ.
- Bản Việt viết HOA thì English và Indonesia cũng viết HOA. Tiếng Trung và Thái không có chữ hoa: viết bình thường.
- Giữ nguyên `{0}`, `{1}`, `{0:N0}`, `{1:0.#}`, thẻ rich text (`<color=…>`, `<b>`, `<size=…>`) và chuỗi `\n` (hai ký tự, nghĩa là xuống dòng). Chữ đang có `\n` để chia hai dòng (ví dụ `BỘ SƯU\nTẬP`, `ĐỘI\nHÌNH`) thì giữ một `\n` ở chỗ hợp lý, hoặc bỏ nếu bản dịch đủ ngắn để nằm một dòng.
- Thuật ngữ phải khớp các bảng đã dịch và `docs/Localization/NameConventions.md`: Công = ATK, Máu = HP, Thủ / Giảm ST = DEF, Hồi máu = Heal; tên nhân vật và tên màn theo `Names.csv`, `Items.csv`.
- Chữ trong `UI.csv` đã có bản tương đương trong `Assets/Resources/MasterData/LocalizedData.json` (ví dụ ĐÓNG, CÓ / KHÔNG, Tap To Continue, PHẦN THƯỞNG) thì dùng đúng bản đó.
- Một số dòng có bản gốc tiếng Anh (`Settings`, `Sfx`, `Complete`, `Lock`, `will update`, `To Be Continue...`): vẫn dịch đủ 4 cột (sửa luôn lỗi tiếng Anh nếu có, ví dụ "To Be Continued...").
- Giọng: ngắn gọn, đúng kiểu game mobile. Tiếng Thái không thêm ครับ/ค่ะ.

## Đầu ra
- `docs/Localization/Content/UI.csv`
- `docs/Localization/Content/Items.csv` (chỉ 3 dòng `CARD_THEME_*_LABEL`)

Không ghi Google Sheet (Claude sẽ cập nhật tab `UI`). Không commit.

## Báo lại
- Số dòng đã dịch trong mỗi file, các dòng còn trống kèm lý do.
- Các thuật ngữ mới đã chốt (nếu có), và dòng nào phải rút gọn nhiều so với nghĩa gốc.
