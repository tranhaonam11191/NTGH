# Task: thêm cột `enlargeImage` vào tab Dialogues và đồng bộ dữ liệu từ Unity lên Google Sheet

Sheet: https://docs.google.com/spreadsheets/d/1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo/edit

Bối cảnh: Unity vừa thêm trường `ConversationData.enlargeImage` (bool). Khi `TRUE`, ảnh của dòng thoại được phóng to gấp đôi và căn giữa khung thoại. Người dùng đã bật trường này cho 7 dòng thoại trong các `LevelData` SO. Sheet cần có cột mới và dữ liệu khớp với Unity, để lần export/import sau không làm mất các giá trị này. Script `ArcSheetExporter.gs` tìm cột theo tên `enlargeImage` (không phân biệt hoa thường).

KHÔNG chia sẻ công khai spreadsheet. KHÔNG đổi tên tab, KHÔNG xóa/sắp xếp lại cột. Chỉ sửa đúng cột `enlargeImage`; không sửa nội dung thoại hay cột khác.

## 1. Backup
Duplicate tab `Dialogues` thành `Dialogues_bak_20261203` (bỏ qua nếu đã có).

## 2. Thêm cột (tab `Dialogues`)
- Ở ô trống đầu tiên bên phải dòng tiêu đề (sau `videoClipName`, thường là cột S), ghi đúng `enlargeImage` ở dòng 1. Nếu đã có cột này thì dùng luôn.
- Không chèn cột vào giữa A–R (script đọc chúng theo vị trí).
- Thêm data validation dropdown chỉ nhận `TRUE` / `FALSE` cho vùng dữ liệu của cột đó (từ dòng 2 trở xuống), giống dropdown của cột G `isPlayer`.

## 3. Điền dữ liệu từ Unity
Đặt `TRUE` cho đúng 7 dòng dưới đây, mọi dòng khác đặt `FALSE` (hoặc để trống).

Cách tìm dòng trên sheet: lọc theo `levelId` (cột A), rồi so cột `content` (cột K; có thể là cột J nếu sheet theo layout cũ không có cột `imagePreview`) với nội dung bên dưới. Có thể khớp nguyên văn hoặc khớp phần sau dấu `Tên: ` đầu câu. Nếu không tìm được bằng nội dung thì dùng vị trí: "Nhóm #" là nhóm hội thoại thứ mấy của level (các `groupId` theo thứ tự xuất hiện đầu tiên trên sheet), "Dòng #" là dòng thứ mấy trong nhóm khi sắp theo `lineOrder` (cột F).

| levelId | Nhóm # | Dòng # | content |
|---|---|---|---|
| Level01 | 1 | 2 | A Dũng: Hôm nay ngày đầu đi luyện quyền, mệt muốn xỉu. Đại sư huynh khen tao, nói sẽ chừa cơ hội cho tao lên võ đài. |
| Level01 | 1 | 4 | Đầu Bự: Thôi khỏi. |
| Level01 | 1 | 11 | Tường Chảy: Đầu Bự, mày làm ăn được quá nhỉ, bán đắt như tôm tươi. |
| Level02 | 4 | 5 | Quạ Đen: Sau này đi theo tao, làm đàn em của Quạ Đen Đông Anh. |
| Level03 | 1 | 5 | Hân Hân: Hắc Hổ? Còn đây là ai? Bạn anh à? |
| Level03 | 1 | 9 | Trần Hạo Nam: Mấy năm nay mày cực khổ rồi. Sao lại tránh mặt tao, mày còn trách tao à? |
| Level05 | 1 | 1 | Đại Thiên Nhị: Quỷ Tử Thiêm! |

Nếu một dòng khớp nhiều hơn 1 dòng trên sheet, hoặc không khớp dòng nào, KHÔNG đoán: ghi vào `unmatched` trong báo cáo.

## 4. Cập nhật Apps Script
- Mở Extensions → Apps Script, file chứa `buildArcJsonFromSheet`.
- Thay TOÀN BỘ nội dung bằng file trong repo: `d:/Projects_UNITY/NTGH2/ntgh/Tools/ArcSheet/ArcSheetExporter.gs` (bản mới nhất). Lưu (Ctrl+S).
- Dán (paste), không gõ từng ký tự. Sau khi dán, kiểm tra file có chuỗi `'enlargeimage'` và `enlargeImage: enlargeImage`.

## 5. Kiểm tra
- Tải lại Sheet, chạy menu Validate (menu tùy chỉnh do `onOpen` tạo). Kỳ vọng không có lỗi mới.
- Chạy Export JSON, xác nhận mỗi phần tử trong `lines` có trường `enlargeImage`, và đúng 7 dòng có giá trị `true`.

## 6. Báo cáo
Trả về JSON:
`{"backupTab":"...","headerCell":"S1","validationRange":"S2:S...","rowsSetTrue":[{"levelId","row","content"}],"unmatched":[...],"scriptUpdated":true|false,"exportTrueCount":N,"notes":"..."}`.
Nếu bước nào không làm được (ví dụ không mở được Apps Script), nói rõ bước đó để người dùng làm tay.
