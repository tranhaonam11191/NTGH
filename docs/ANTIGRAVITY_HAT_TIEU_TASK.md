# Task: thêm thẻ đồng đội Hạt Tiêu (bạn gái Trần Hạo Nam)

Người giao: Claude Opus (đã làm xong phần logic). Antigravity làm phần **thiết kế + data + Google Sheet**. Không sửa file `.cs` trừ khi ghi rõ bên dưới.

## Bối cảnh
- Hạt Tiêu là bạn gái của Trần Hạo Nam. Thẻ của cô được **mở cùng lúc** với thẻ Trần Hạo Nam (thưởng trong thoại Level03, dòng "Đàn em của anh là Quỷ Tử Thiêm đã chết trong tù...").
- Logic "mở thẻ cùng" đã có: field mới `m_unlockWithCards` trên `TeammateCardSO` (`Assets/Project/Scenes/Scripts/Teammates/TeammateCardSO.cs`), xử lý trong `TeammateCompanionUnlock.cs`. Chỉ cần nối data, **không** cần thêm Hạt Tiêu vào `rewardTeammateCards` của Level03 (thêm vào sẽ không sai, nhưng thừa).
  - Thoại cốt truyện: màn nhận thưởng hiện cả 2 thẻ.
  - Save cũ đã có Trần Hạo Nam: tự được Hạt Tiêu (đánh dấu NEW) khi vào game.
- Tạm thời Hạt Tiêu là **support hồi máu** (`HealOnMatch`). Sau này sẽ đổi sang thẻ buff tiền (tính năng ăn coin mỗi lượt, đang ở backlog), nên mô tả đừng khóa cứng vào "y tá/thầy thuốc".

## 1. Đọc dữ liệu truyện, chốt thiết kế nhân vật
- Nguồn: `Tools/ArcSheet/Arc_DauBu.json` (Level04 có câu "Hân Hân: Chị Hạt Tiêu tới kịp..."), `docs/CLAUDE_OPUS5_KICHBAN_HANDOFF.md`, `docs/du-lieu-man-choi.md`, các thẻ khác trong `Assets/Project/Data/Teammates/Cards/` để giữ giọng văn.
- Chốt: `m_title`, `m_faction`, `m_description` (1 câu), `m_detail` (2-3 câu, khớp cốt truyện), `m_skillDetail`.

## 2. Hình ảnh
- Vẽ/cung cấp chân dung Hạt Tiêu cùng phong cách với các avatar thẻ hiện có (xem `m_avatar` của `Card_HanHan.asset`, `Card_TranHaoNam.asset` để biết thư mục và kích thước).
- Lưu PNG vào cùng thư mục avatar đó, tên `hat_tieu.png` (hoặc theo quy ước tên trong thư mục). Import là Sprite (Single), giữ `.meta`.
- Nếu Hạt Tiêu có thoại trong truyện, thêm ảnh nhân vật cho thoại theo quy ước `imageId` của sheet (vd `hat_tieu_binh_tinh`).

## 3. Tạo thẻ trong Unity
Tạo `Assets/Project/Data/Teammates/Cards/Card_HatTieu.asset` (Create > NTGH > Teammates > Teammate Card, hoặc nhân bản `Card_HanHan.asset` rồi đổi GUID — tốt nhất làm trong Editor để Unity sinh `.meta`):

| Field | Giá trị |
|---|---|
| `m_id` | `tm_hat_tieu` (không đổi sau này, save dùng id này) |
| `m_displayName` | `Hạt Tiêu` |
| `m_cardType` | `HealOnMatch` (2) |
| `m_effectValue` / `m_effectValueMax` | `1` / `3` (tạm, giống Hân Hân; cân bằng sau) |
| `m_priceGold` | `0` |
| `m_unlockedByDefault` | false |
| `m_storyOnly` | true |
| `m_avatar` | sprite ở bước 2 |
| title/faction/description/detail/skillDetail | theo bước 1 (skillDetail phải khớp số hồi máu) |

Sau đó:
- Thêm `Card_HatTieu` vào `m_cards` của `Assets/Project/Data/Teammates/TeammateCardDatabase.asset`.
- Mở `Card_TranHaoNam.asset`, kéo `Card_HatTieu` vào list **Unlock With Cards** (`m_unlockWithCards`).
- (Tùy chọn) thêm entry Hạt Tiêu vào `Assets/Project/Editor/TeammateSystemBuilder.cs` (danh sách `CreateOrUpdateCard`) để builder không thiếu thẻ khi chạy lại. Đây là file `.cs` duy nhất được sửa.
- Nếu Hạt Tiêu là nhân vật xuất hiện trong truyện: tạo `CharacterData` `Assets/Project/Scenes/Data/Character/DauBu/HatTieu.asset` với `linkedCard` = `Card_HatTieu`.

## 4. Google Sheet Arc
Sheet: https://docs.google.com/spreadsheets/d/1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo/edit
- Tab `Characters`: thêm dòng Hạt Tiêu (nếu có thoại/xuất hiện), `rewardCardId` để trống, `linkedCardId` = `Card_HatTieu`, `imageId` theo bước 2.
- **Không** thêm Hạt Tiêu vào `rewardCardIds` của Level03 (logic mở thẻ cùng lo việc đó).
- Chạy menu Validate rồi Export JSON. Lưu kết quả vào `Tools/ArcSheet/Arc_DauBu_LiveExport.json`. Không đổi tên tab, không xóa/sắp xếp cột.

## 5. Kiểm tra
- Unity Console không có lỗi. **AllTool > ClearPlayerPrefs**, chơi từ `Intro` qua Level03 thắng: màn nhận thưởng hiện cả Trần Hạo Nam và Hạt Tiêu.
- Save có sẵn Trần Hạo Nam (không clear): vào Home, mở Đội Hình, Hạt Tiêu có badge NEW.
- Trang bị Hạt Tiêu vào trận: mỗi lần ăn ô hồi 1-3 máu.

## 6. Báo lại
Liệt kê file đã tạo/sửa, ảnh đã thêm, thay đổi trên Sheet. Không commit; để người dùng review.
