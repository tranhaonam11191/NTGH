# Task A3: mô tả trang phục bỏ "+N HP" (trang phục chỉ còn làm đẹp)

Người giao: Claude Opus. Antigravity chỉ cập nhật **dữ liệu chữ**. Không sửa file `.cs`, `.unity`, `.prefab`. Không commit.

## Bối cảnh
Từ bản 1.7.0, trang phục chỉ còn làm đẹp ở Home. Trong trận người chơi luôn được +250 HP cố định, không phụ thuộc trang phục. Mô tả trang phục trong cửa hàng hiện ghi kiểu `"Tứ Cửu • +20 HP"` phải bỏ phần HP.

## Việc cần làm
1. `Assets/Project/Data/ItemCatalogs/ItemCatalog_Outfit.asset`: với mỗi mục, sửa **chỉ giá trị** `m_subtitle`, bỏ phần ` • +N HP` (vd `"Tứ Cửu • +20 HP"` → `"Tứ Cửu"`). Giữ nguyên kiểu mã hoá YAML của Unity (chuỗi có dấu đang viết dạng `"\u1EE9..."` trong ngoặc kép), không đổi dòng nào khác, không đổi thụt lề, không đụng `m_statValue`. Kiểm tra các catalog trang phục khác (`Assets/Project/Data/Outfits/**`, `ItemCatalog_*`) xem còn "HP" trong subtitle/mô tả trang phục không; có thì sửa tương tự.
2. Bản dịch nội dung game: đọc `docs/Localization/Content.md`. Tìm các dòng bản dịch của các subtitle trên trong `docs/Localization/Content/*.csv` và Google Sheet **"NTGH - Localization Content"** (id `1DwDp3O5OdjrP2Vyrs9_a5xQaWfc8PfmVYQci_hNFsVs`, công cụ `C:/Users/letua/.gemini/antigravity-cli/plugin_bin/gsheets/gsheets.exe`) và bỏ phần "+N HP" tương ứng ở **cả 5 ngôn ngữ** (vi, en, zh, th, id). Giữ sheet và CSV khớp nhau; nếu dữ liệu runtime trong `Assets/` được sinh từ CSV (xem tài liệu), cập nhật cả file đó. Trước khi ghi sheet, export bản sao tab sẽ sửa vào `docs/AgyPending/backup_<tab>_before_outfit.csv`.
3. Tìm thêm chuỗi UI nói trang phục tăng máu (vd "Trang phục tăng máu", "+HP") trong `Assets/Resources/MasterData/LocalizedData.json`; **không sửa file này**, chỉ liệt kê key + câu trong báo cáo (bảng chữ UI sửa qua Claude Sheet riêng).

## Báo lại
Danh sách thay đổi (file / tab, dòng, trước → sau), các key UI cần sửa ở bảng UI.
