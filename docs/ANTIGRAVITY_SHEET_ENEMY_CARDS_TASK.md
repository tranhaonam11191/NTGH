# Task: thêm cột `enemyCardIds` vào Google Sheet Arc và chạy lại Apps Script

**Sheet:** https://docs.google.com/spreadsheets/d/1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo/edit
(Spreadsheet ID: `1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo`)

**Script mới:** `D:\Projects_UNITY\NTGH2\ntgh\Tools\ArcSheet\ArcSheetExporter.gs` (698 dòng, commit `c0d177f` trên `master`)

## Bối cảnh

Trước đây thẻ hỗ trợ của địch nằm trên nhân vật (`CharacterData.equippedTeammates`, lấy từ cột `equippedCardIds` của tab `Characters`). Giờ thẻ này được đặt riêng cho từng màn (`LevelData.enemyTeammates`). Vì vậy Sheet cần:

1. Thêm cột `enemyCardIds` ở tab `Levels`, rồi điền dữ liệu.
2. Thay Apps Script bằng bản mới, để Export JSON có thêm `hasEnemyCardIds` và `enemyCardIds` cho từng level.
3. Chạy Validate và Export để xác nhận kết quả.

Khi Sheet chưa có cột này, Export trả về `hasEnemyCardIds: false` và importer trong Unity giữ nguyên thẻ đang có. Vì vậy thêm cột không làm hỏng dữ liệu cũ.

## Cách làm

Lần chạy trước thất bại vì phiên headless (`agy -p`) không có trình duyệt, không có công cụ Google Sheets, và lệnh shell bị chặn. Hãy chọn cách theo thứ tự sau:

| Bước | Ưu tiên 1: trình duyệt | Ưu tiên 2: dòng lệnh |
|---|---|---|
| Đọc và ghi tab `Levels` (mục 1) | Mở Sheet và gõ trực tiếp | `gsheets readonly read` / `gsheets mutate write` (xem `gsheets --help` để biết đúng cú pháp) |
| Thay Apps Script (mục 2) | Extensions → Apps Script, dán đè | `clasp pull` / `clasp push` (cần đã đăng nhập `clasp login` và có Script ID) |
| Validate và Export (mục 3) | Menu **NTGH Arc Tools** | Không làm được bằng dòng lệnh. Báo lại để người dùng tự bấm |

Nếu không có cả trình duyệt lẫn lệnh `gsheets`, **dừng ngay và báo lại**. Không tự cài công cụ, không xin token, không tạo Sheet mới.

## 1. Tab `Levels`: thêm cột `enemyCardIds`

1. Đọc dòng tiêu đề (dòng 1) và cột A (`levelId`) của tab `Levels`. Ví dụ: `gsheets readonly read 1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo "Levels!A1:Z50"`.
2. Nếu đã có cột tên `enemyCardIds` (không phân biệt hoa thường) thì dùng luôn cột đó. Nếu chưa có, ghi `enemyCardIds` vào **ô trống đầu tiên bên phải** dòng tiêu đề, tức là sau cột cuối cùng đang có tiêu đề, chẳng hạn sau `lockedCardIds`.
   - Script tìm cột này theo tên nên vị trí không quan trọng, nhưng tên phải đúng chính tả.
   - **Không chèn cột vào giữa** các cột A–I. Script đọc các cột đó theo vị trí, nên chèn vào giữa sẽ làm lệch toàn bộ dữ liệu.
3. Điền giá trị theo `levelId` ở cột A. Các id cách nhau bằng dấu phẩy. Ô ghi "trống" thì để trống hẳn, không ghi chữ "trống", không ghi `-`.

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

- Ghi theo **giá trị `levelId`**, không theo số dòng: trên Sheet, các level có thể không xếp theo thứ tự.
- Nếu có `levelId` không nằm trong bảng trên, để trống ô `enemyCardIds` của nó và ghi vào báo cáo.
- Mỗi dòng tối đa 4 thẻ. Các id trên đều có trong game (`tm_a_dung`, `tm_han_han`, `tm_thai_tu`, `tm_tieu_dien_ho`).
- **Không** dùng `tm_qua_den` hay `tm_dieu_duong`: đây là thẻ Shop (mở bằng vàng hoặc quảng cáo), không được nằm trong cốt truyện.

## 2. Thay Apps Script

**Qua trình duyệt:**
1. Trên Sheet, mở Extensions → Apps Script. Mở file chứa hàm `buildArcJsonFromSheet` (thường là `Code.gs` hoặc `ArcSheetExporter.gs`).
2. Chọn tất cả (Ctrl+A), rồi **dán** toàn bộ nội dung file `D:\Projects_UNITY\NTGH2\ntgh\Tools\ArcSheet\ArcSheetExporter.gs`. Phải dán, không gõ tay, vì trình soạn thảo tự thêm ngoặc và thụt lề.
3. Lưu (Ctrl+S). Thanh trên không được báo lỗi cú pháp.

**Qua clasp:** `clasp pull` về một thư mục tạm **ngoài repo**, ghi đè file chứa `buildArcJsonFromSheet` bằng file trên, rồi `clasp push`. Không thêm file mới vào project Apps Script.

**Kiểm tra sau khi thay**, bằng Ctrl+F trong trình soạn thảo:
- Có chuỗi `'enemycardids'` và `hasEnemyCardIds`.
- Có hàm `embedReferencedImages` và `showExportJsonFastDialog`.
- Không còn chuỗi `'equippedcardids'`.
- Tổng cộng khoảng 698 dòng.

## 3. Chạy script: Validate và Export

1. **Tải lại trang Sheet** (F5) để `onOpen` tạo lại menu **NTGH Arc Tools**.
   - Lần đầu chạy, Google có thể yêu cầu cấp quyền (Sheets, Drive). Nếu màn hình xin quyền hiện ra, dừng lại và báo người dùng. Không tự bấm cấp quyền.
2. Chạy **NTGH Arc Tools → Validate Sheet**.
   - Kỳ vọng: không có LỖI mới. Cảnh báo cũ (ảnh thiếu, trùng id…) được phép, nhưng hãy chép lại.
   - Nếu thấy cảnh báo "enemyCardIds có N thẻ", nghĩa là một dòng có hơn 4 thẻ. Sửa lại theo bảng ở mục 1.
3. Chạy **NTGH Arc Tools → Export Arc JSON (nhanh, không kèm ảnh)**. Không dùng bản "kèm ảnh": bản đó chậm, mà ở đây không cần ảnh.
4. Trong ô JSON của hộp thoại, xác nhận:
   - Mỗi phần tử trong `levels` có `"hasEnemyCardIds": true`.
   - `enemyCardIds` của từng level khớp bảng ở mục 1. Ví dụ Level05 là `["tm_thai_tu", "tm_tieu_dien_ho"]`, còn Level01 là `[]`.
   - Các phần tử trong `characters` không có trường `equippedCardIds`.
5. Không cần tải file JSON về, cũng không ghi gì vào repo. Người dùng sẽ tự import trong Unity (**NTGH > Arc > Import Arc from JSON**).

## Không được làm

- Không đổi tên tab, không xóa hay sắp xếp lại cột, không xóa dòng.
- Không sửa dữ liệu nào khác ngoài cột `enemyCardIds` của tab `Levels`.
- Tab `Characters`: giữ nguyên cột `equippedCardIds` nếu có. Script mới tự bỏ qua cột này.
- Không sửa file nào trong `D:\Projects_UNITY\NTGH2\ntgh` (chỉ đọc file `.gs`).
- Không chia sẻ Sheet, không đổi quyền truy cập.

## Báo cáo

Trả về ngắn gọn:
1. Cách đã dùng (trình duyệt, `gsheets` hay `clasp`).
2. Cột `enemyCardIds` nằm ở ô tiêu đề nào (ví dụ `M1`), và đã điền những `levelId` nào.
3. Apps Script đã được thay và lưu chưa, và kết quả các bước kiểm tra ở mục 2.
4. Kết quả Validate: số lỗi, số cảnh báo, và chép lại các cảnh báo.
5. Kết quả Export: `hasEnemyCardIds` và `enemyCardIds` có đúng không, với từng level.
6. Bước nào chưa làm được, và lý do.
