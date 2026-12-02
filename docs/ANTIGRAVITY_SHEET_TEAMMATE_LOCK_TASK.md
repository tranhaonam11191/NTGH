# Task: cập nhật Google Sheet Arc cho tính năng khóa thẻ đồng đội theo phe

Sheet: https://docs.google.com/spreadsheets/d/1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo/edit

Bối cảnh: một nhân vật không được xuất hiện ở cả hai phe trong cùng một màn. Unity đã có `CharacterData.linkedCard` và `LevelData.lockedPlayerTeammates`; Sheet cần thêm 2 cột để xuất ra JSON.

## 1. Thêm tiêu đề cột (chỉ dòng 1, không sửa dữ liệu khác)
- Tab `Characters`: ở ô trống đầu tiên bên phải dòng tiêu đề (sau `equippedCardIds` nếu có), ghi đúng `linkedCardId`.
- Tab `Levels`: ở ô trống đầu tiên bên phải dòng tiêu đề (sau `notes`), ghi đúng `lockedCardIds`.
- Script tìm cột theo tên (không phân biệt hoa thường), nên vị trí không quan trọng, nhưng tên phải chính xác. Không chèn cột vào giữa các cột A–L có sẵn (script đọc chúng theo vị trí).
- Để trống dữ liệu các cột mới. `linkedCardId` trống = dùng `rewardCardId`.

## 2. Cập nhật Apps Script
- Mở Extensions → Apps Script, file chứa `buildArcJsonFromSheet`.
- Thay TOÀN BỘ nội dung bằng file trong repo: `Tools/ArcSheet/ArcSheetExporter.gs` (bản mới nhất). Lưu (Ctrl+S).
- Lưu ý: trình soạn thảo có thể tự thêm ngoặc/thụt lề khi gõ — hãy dán (paste), không gõ từng ký tự. Sau khi dán, kiểm tra file có hàm `mapCharacterToCardId` và chuỗi `'linkedcardid'`, `'lockedcardids'`.

## 3. Kiểm tra
- Tải lại Sheet, chạy menu Validate (menu tùy chỉnh do `onOpen` tạo). Kỳ vọng không có lỗi mới.
- Chạy Export JSON, xác nhận mỗi phần tử `characters` có `linkedCardId` và mỗi `levels` có `lockedCardIds` (mảng).

Không đổi tên tab, không xóa/sắp xếp lại cột, không sửa dữ liệu nhân vật/level.
