# Task: cập nhật Google Sheet Arc cho thẻ hỗ trợ của địch theo từng màn

Sheet: https://docs.google.com/spreadsheets/d/1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo/edit

Bối cảnh: thẻ hỗ trợ của địch không còn nằm trên nhân vật (`CharacterData.equippedTeammates`, cột `equippedCardIds` ở tab `Characters`) mà đặt theo từng màn ở `LevelData.enemyTeammates`. Sheet cần thêm cột `enemyCardIds` ở tab `Levels` và Apps Script mới để xuất ra JSON.

## 1. Tab `Levels`: thêm cột `enemyCardIds` và điền dữ liệu
- Ở ô trống đầu tiên bên phải dòng tiêu đề (dòng 1, sau `lockedCardIds` nếu có), ghi đúng `enemyCardIds`.
- Script tìm cột theo tên (không phân biệt hoa thường) nên vị trí không quan trọng, nhưng tên phải chính xác. Không chèn cột vào giữa các cột A–L có sẵn (script đọc chúng theo vị trí).
- Điền cột này theo `levelId` ở cột A (giá trị phân tách bằng dấu phẩy, đúng như dưới đây; ô "trống" thì để trống hẳn):

| levelId | enemyCardIds |
|---|---|
| Level01 | trống |
| Level02 | trống |
| Level03 | trống |
| Level04 | `tm_tieu_dien_ho` |
| Level05 | `tm_thai_tu, tm_tieu_dien_ho` |
| Level06 | `tm_tieu_dien_ho, tm_a_dung` |
| Level07 | `tm_thai_tu, tm_tieu_dien_ho` |
| Level08 | `tm_thai_tu, tm_tieu_dien_ho, tm_a_dung` |
| Level09 | `tm_thai_tu, tm_tieu_dien_ho, tm_han_han` |

- Nếu tab có levelId khác ngoài 9 dòng trên, để trống ô `enemyCardIds` của chúng và ghi lại trong báo cáo.

## 2. Tab `Characters`: không xóa gì
- Cột `equippedCardIds` (nếu có) giờ bị script bỏ qua. Không xóa, không sửa dữ liệu trong đó.

## 3. Cập nhật Apps Script
- Mở Extensions → Apps Script, file chứa `buildArcJsonFromSheet`.
- Thay TOÀN BỘ nội dung bằng file trong repo: `Tools/ArcSheet/ArcSheetExporter.gs` (bản mới nhất, đường dẫn đầy đủ `D:\Projects_UNITY\NTGH2\ntgh\Tools\ArcSheet\ArcSheetExporter.gs`). Lưu (Ctrl+S).
- Dán (paste) cả file, không gõ từng ký tự (trình soạn thảo tự thêm ngoặc/thụt lề). Sau khi dán, kiểm tra file có chuỗi `'enemycardids'` và `hasEnemyCardIds`, và KHÔNG còn chuỗi `'equippedcardids'`.

## 4. Kiểm tra
- Tải lại Sheet, chạy menu Validate (menu tùy chỉnh do `onOpen` tạo). Kỳ vọng không có lỗi mới.
- Chạy Export JSON, xác nhận mỗi phần tử `levels` có `hasEnemyCardIds: true` và `enemyCardIds` (mảng) đúng như bảng ở mục 1; các phần tử `characters` không còn `equippedCardIds`.
- Không cần tải file JSON về repo.

Không đổi tên tab, không xóa/sắp xếp lại cột, không sửa dữ liệu nhân vật/level/thoại nào khác ngoài cột `enemyCardIds`.

## Báo cáo
Trả về ngắn gọn: đã thêm cột ở ô nào, đã điền những dòng nào, Apps Script đã thay và lưu chưa, kết quả Validate và Export (có `hasEnemyCardIds`/`enemyCardIds` đúng không), và mọi điểm bất thường.
