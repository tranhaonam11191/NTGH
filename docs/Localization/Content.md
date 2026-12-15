# Localization dữ liệu game

Phần này dịch **dữ liệu**: tên nhân vật, thẻ, hội thoại, phụ đề video, tên màn, vật phẩm, trang phục, đồ trong nhà và booster. Chữ giao diện dùng bảng `UI` bên dưới; một số key chung vẫn ở `LocalizedData.json` (xem `Localization.md`).

## Nguyên tắc

- Asset giữ chữ **tiếng Việt** và là bản gốc. Bản dịch nằm trong `Assets/Resources/MasterData/Content/<Bảng>.json`, cùng định dạng cột với `LocalizedData.json` (`id`, `vietnamese`, `english`, `chinese`, `thai`, `indonesian`).
- Cột `vietnamese` trong JSON là bản sao của câu gốc tại thời điểm dịch. **Validate** dựa vào cột này để báo câu gốc đã đổi mà bản dịch chưa cập nhật.
- Khi chọn tiếng Việt, game luôn hiện chữ trong asset. Ngôn ngữ khác thiếu bản dịch thì lấy English, nếu vẫn thiếu thì hiện tiếng Việt.
- Code tra bằng `LocalizedContent.Get(key, source)` (`Assets/Thirdparties/LocalizationTools/LocalizedContent.cs`). Các property hiển thị đã gọi sẵn hàm này, nên code giao diện chỉ cần dùng đúng property.

## Bảng và key

| Bảng (tab trong Sheet) | Key | Lấy từ |
|---|---|---|
| `Names` | `NAME_<tên không dấu>` | `CharacterData.m_displayName`, `Character.Name`, `ConversationData.speaker`, `speaker` của cue video. Một tên chỉ có một dòng, dùng chung cho mọi chỗ |
| `Characters` | `CHAR_<Id thẻ hoặc tên asset>_DESC/TITLE/FACTION/DETAIL/SKILL` | Các trường thẻ của `CharacterData` |
| `Story` | `STORY_<asset>_<số>`, lưu trong `ConversationData.key` | Thoại trong `LevelData` và `StoryConversations` |
| `VideoSubs` | `VIDEO_<file>_<số>`, lưu trong trường `id` của cue | `LevelData.textJson`, `*Cues*.json` |
| `Items` | `LEVEL_<asset>_NAME`, `ITEM_<id>_NAME/SUB/GROUP/TIER`, `CATALOG_<asset>_…`, `OUTFIT_<id>_NAME/RANK`, `BOOSTER_<id>_NAME/DESC/HINT`, `CARD_THEME_<asset>_LABEL` | Tên màn, `ItemCatalogSO`, `OutfitData`, `BoosterDatabaseSO`, `HomeHouseTheme`, nhãn loại thẻ của `TeammateCardThemeSO` |
| `Common` | Key đặt trong `ContentTexts.cs` | Mẫu câu tạo bằng code (chỉ số thẻ, kỹ năng, nguồn mở khóa) |
| `UI` | `UI_<TÊN>` trong `UITexts.cs`; `UI_<ASSET>_<ĐƯỜNG DẪN>` của `LocalizedContentTMP` | Chữ giao diện đặt bằng code và chữ tĩnh trên prefab, scene |

Property hiển thị và giá trị gốc tương ứng:

| Hiển thị (đã dịch) | Giá trị gốc (dùng để so khớp hoặc lưu) |
|---|---|
| `CharacterData.DisplayName` | `CharacterData.SourceDisplayName` |
| `Character.DisplayName` | `Character.Name` |
| `LevelData.DisplayName` | `LevelData.displayName` |
| `SelectableItemEntry.Subtitle` | `SelectableItemEntry.SourceSubtitle` (BattleLoadout đọc HP từ đây) |
| `BoosterConfig.DisplayName/Description/TargetingHint` | các trường viết thường cùng tên |
| `ConversationData.GetDisplayText()` | `speaker` + `content` |
| `TeammateCardThemeSO.TypeLabel` | `TeammateCardThemeSO.SourceTypeLabel` |

Không dùng giá trị đã dịch để tra cứu, so sánh hay lưu save.

## Hội thoại

- `ConversationData` có thêm `key` và `speaker`. Câu thoại không còn kèm tên người nói ở đầu. Game ghép lại thành `Tên: câu` khi hiển thị.
- Key được gán một lần và **không đổi** khi chèn hoặc xóa dòng. Không sửa key bằng tay và không dùng lại key của dòng đã xóa.
- **NTGH > Arc > Import Arc from JSON** giữ lại key của các dòng không đổi người nói và câu thoại. Dòng mới để trống key: chạy **Assign Keys** sau khi import.

## Video

- Phụ đề: mỗi cue trong JSON có `id`. Game dịch câu thoại theo `id` và dịch người nói qua bảng `Names`.
- Video có chữ in sẵn: gán bản video riêng cho từng ngôn ngữ vào `videoClipVariants` (`LevelData`, `ConversationData`) hoặc `m_localizedClips` (`MainController`), với `language` là `English`, `Chinese`, `Thai` hoặc `Indonesian`. Thiếu ngôn ngữ nào thì phát bản English, cuối cùng là clip gốc. Trạng thái "đã xem" vẫn tính theo clip gốc.
- Kết quả kiểm tra từng video: `VideoAudit.md`.

## Quy trình

1. **NTGH > Localization > Content > Assign Keys and Split Speakers**: gán key cho thoại và cue mới, tách tên người nói. Chạy lại an toàn.
2. **… > Export Source CSVs**: ghi `docs/Localization/Content/<Bảng>.csv` với các cột `id, context, status, vietnamese, english, chinese, thai, indonesian`. Bản dịch đã có được giữ nguyên. Cột `status` là `NEW` (chưa có dòng) hoặc `STALE` (câu gốc đã đổi).
3. Dịch trong Google Sheet [NTGH - Localization Content](https://docs.google.com/spreadsheets/d/1DwDp3O5OdjrP2Vyrs9_a5xQaWfc8PfmVYQci_hNFsVs/edit), mỗi bảng một tab cùng tên, rồi tải từng tab về dạng CSV, ghi đè file cùng tên trong `docs/Localization/Content/`. Quy tắc tên theo từng thị trường: `NameConventions.md`. Brief cho Antigravity: `docs/ANTIGRAVITY_LOCALIZATION_CONTENT_TASK.md` (dữ liệu) và `docs/ANTIGRAVITY_LOCALIZATION_UI_TASK.md` (bảng UI). Khi đưa CSV lên Sheet, ô bắt đầu bằng `+`, `-`, `=`, `@` (ví dụ `+{0} Công`) phải thêm `'` ở đầu, nếu không Sheets hiểu là công thức và báo `#ERROR!`.
4. **… > Import CSVs from docs folder**: ghi các file JSON và chạy Validate. Để nhập một tab lẻ, dùng **Import CSV...**; tên file phải kết thúc bằng tên bảng.
5. **… > Validate**: báo số câu chưa có dòng dịch, số câu cũ, key trùng và số câu thiếu ở từng ngôn ngữ.
6. Kiểm tra trong game: **NTGH > Localization > Simulate Country** hoặc **Switch Language**.

## Còn thiếu

- Màn đặt chữ dữ liệu bằng code chỉ đổi ngay khi màn đó nghe `Localizes.OnLanguageChanged` (Home, Game, hội thoại, booster HUD, thẻ đồng đội). Các popup khác mở lại là thấy chữ mới.
- Tên tiền tệ (`CurrencyConfig.displayName`) chưa dịch.
