# NTGH — Tài liệu Google Sheet & Hệ thống ScriptableObject (Arc, Level, Character, Conversation, Card SO)

> Tài liệu tham khảo dành cho Game Designer, Writer và Developer khi chỉnh sửa kịch bản trên Google Sheet, quản lý ảnh trên Google Drive, và đồng bộ sang các ScriptableObject trong Unity.

---

## 1. Tài nguyên & Công cụ liên kết

| Thành phần | Đường dẫn / Link |
|---|---|
| **Google Sheet (Live)** | https://docs.google.com/spreadsheets/d/1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo/edit |
| **Google Drive Folder (`NTGH_Images`)** | https://drive.google.com/drive/folders/1_vYd9c7z3Yqw0ZfSNIKaV_rJC7g3t4-c |
| **Google Apps Script (Exporter + Uploader)** | [ArcSheetExporter.gs](file:///D:/Projects_UNITY/NTGH2/ntgh/Tools/ArcSheet/ArcSheetExporter.gs) |
| **Unity Editor Importer** | [ArcJsonImporterWindow.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Editor/ArcJsonImporterWindow.cs) |
| **JSON mẫu export từ Sheet Live** | [Arc_DauBu_LiveExport.json](file:///D:/Projects_UNITY/NTGH2/ntgh/Tools/ArcSheet/Arc_DauBu_LiveExport.json) |
| **Kịch bản gốc (Arc Đầu Bự - 9 Level)** | [Arc_DauBu_Vol05_KichBanThoai_9Level.txt](file:///D:/Projects_UNITY/NTGH2/ntgh/Arc_DauBu_Vol05_KichBanThoai_9Level.txt) |
| **Báo cáo kiểm toán SO hiện có** | [Arc_Character_Level_SO_Report.md](file:///D:/Projects_UNITY/NTGH2/ntgh/Docs/Arc_Character_Level_SO_Report.md) |

---

## 2. Sơ đồ luồng dữ liệu tổng thể

```mermaid
flowchart LR
    GD["Google Drive\n(Folder NTGH_Images)"] -->|"driveFileId + =IMAGE()"| GS["Google Sheet\n(7 Tabs)"]
    GS -->|"NTGH Arc Tools -> Export Arc JSON\n(kèm ảnh Base64)"| JSON["Arc_*.json"]
    JSON -->|"Unity: NTGH -> Arc -> Import Arc from JSON"| IMP["ArcJsonImporterWindow.cs"]

    IMP -->|"Auto tạo PNG -> Sprite"| TEX["Assets/Project/Textures/LevelTextures/"]
    IMP -->|"Tạo/Cập nhật"| LD["LevelData.asset\n(Levels + Conversations)"]
    IMP -->|"Gắn danh sách Level"| AD["ArcsData.asset"]

    LD -->|"defaultPlayer / enemy"| CD["CharacterData.asset"]
    LD -->|"lines[].imgCharacter"| TEX
    LD -->|"lines[].rewardTeammateCards"| CD
    LD -->|"enemyTeammates (thẻ hỗ trợ của địch, tối đa 4)"| CD
```

---

## 3. Chi tiết cấu trúc Google Sheet (7 Tabs)

> **Locale của Sheet**: `en_US` (`Asia/Ho_Chi_Minh`) — dùng dấu chấm `.` cho số thập phân (ví dụ `0.3`, `0.7`) và dấu phẩy `,` trong công thức.

### 3.1. Tab `ArcInfo` — Thông tin cấu hình Arc
| Key | Ý nghĩa | Ví dụ |
|---|---|---|
| `arcId` | Mã Arc (không dấu, không khoảng trắng) | `DauBu` |
| `arcName` | Tên hiển thị của Arc trong `ArcsData.asset` | `Đầu Bự — Cái giá của tình nghĩa` |
| `outputFolder` | Thư mục lưu các `LevelData.asset` trong Unity | `Assets/Project/Scenes/Data/DauBu` |
| `arcsDataPath` | Đường dẫn `ArcsData.asset` cần cập nhật | `Assets/Project/Scenes/Data/ArcsData.asset` |
| `defaultPlayerId` | `CharacterData` mặc định cho Player *(Dropdown từ `Characters`)* | `DauBu` |
| `schemaVersion` | Phiên bản schema JSON (giữ nguyên `1`) | `1` |

### 3.2. Tab `Levels` — Danh sách màn chơi trong Arc
| Cột | Tên cột | Kiểu / Dropdown | Mô tả |
|---|---|---|---|
| A | `levelId` | String (Unique) | Tên file `.asset` (vd: `Level01`..`Level09`) |
| B | `levelOrder` | Int | Thứ tự sắp xếp level trong Arc |
| C | `displayName` | String | Tên màn chơi hiển thị trong game |
| D | `defaultPlayerId` | Dropdown (`Characters!A2:A200`) | Nhân vật Player mặc định của màn |
| E | `enemyId` | Dropdown (`Characters!A2:A200`) | Đối thủ của màn |
| F | `finalStandEnemyHealth` | Float (`0.0` → `1.0`) | Mốc HP địch kích hoạt cơ chế trụ vững để thắng (`0` = tắt; Level 5 = `0.3`) |
| G | `itemRewardId` | Dropdown (`Catalog_Refs!J2:J500`) | Vật phẩm thưởng cũ (tùy chọn) |
| H | `videoClipName` | String | Tên file `VideoClip` intro/story nếu có |
| I | `textJsonName` | String | Tên file `TextAsset` cue phụ đề video nếu có |
| J | `notes` | String | Ghi chú mục tiêu/bối cảnh (chỉ tham khảo) |
| K | `lockedCardIds` | String (phân tách bằng dấu phẩy) | *(Tùy chọn, tìm theo tên cột)* Thẻ người chơi **không được mang vào màn này** vì nhân vật vắng mặt theo cốt truyện (nhận `Card_*`, `tm_*` hoặc `characterId` có `rewardCardId`). Importer ghi vào `LevelData.lockedPlayerTeammates` (ghi đè mỗi lần import). Thẻ đang ở phe địch tự động bị khóa, không cần ghi ở đây |
| L | `enemyCardIds` | String (phân tách bằng dấu phẩy) | *(Tùy chọn, tìm theo tên cột)* Thẻ hỗ trợ của **địch trong màn này**, tối đa 3 (nhận `Card_*`, `tm_*` hoặc `characterId` có `rewardCardId`). Importer ghi đè `LevelData.enemyTeammates` mỗi lần import; ô trống = địch không có support. Sheet chưa có cột này thì importer giữ nguyên thẻ đang có trên LevelData. Thẻ người chơi chưa có sẽ hiện hiệu ứng mở thẻ mới và được nhận **ngay đầu trận**. Không đặt thẻ Shop ở đây (importer cảnh báo) |
| M | `stageBackground` | String | *(Tùy chọn, tìm theo tên cột, 1.7.0)* Tên file nền sân khấu không có đuôi, vd `Stage_Level01`, nằm ở `Assets/Project/Textures/StageBackgrounds/`. Importer gán vào `LevelData.stageBackground` (cảnh báo nếu không thấy file; ô trống = giữ nền đang có). Góc máy chuẩn: `docs/Battle/Fighter.md` |
| N | `stageGroundY` | Float (`0.0` → `1.0`, mặc định `0.15`) | *(Tùy chọn, tìm theo tên cột, 1.7.0)* Đường chân nhân vật trên nền, tính từ đáy ảnh theo tỉ lệ chiều cao. Map vào `LevelData.stageGroundY` |

### 3.3. Tab `Characters` — Danh sách nhân vật & thẻ đồng đội
| Cột | Tên cột | Kiểu / Dropdown | Mô tả |
|---|---|---|---|
| A | `characterId` | String (Unique) | ID chuẩn dùng làm nguồn dropdown cho `Dialogues` & `Levels` |
| B | `name` | String | Tên hiển thị nhân vật |
| C | `imageId` | Dropdown (`Catalog_Images!A2:A500`) | ID ảnh chân dung nhân vật |
| D | `imagePreview` | Công thức tự động | Hiển thị ảnh theo `imageId` qua `VLOOKUP` + `=IMAGE(...)` |
| E–G | `health`, `attack`, `defence` | Int | Chỉ số cơ bản trong trận |
| H | `isPlayer` | Dropdown (`TRUE` / `FALSE`) | Phe mặc định của nhân vật |
| I–J | `equippedWeaponId`, `equippedOutfitId` | String | Trang bị preset (chủ yếu cho Enemy) |
| K | `rewardCardId` | String | Thẻ tương ứng: tên asset `CharacterData` có thẻ, `tm_*`, hoặc tên cũ `Card_*` (vd: `ThaiTu`, `tm_dieu_duong`, `Card_QuaDen`) |
| L | `note` | String | Ghi chú phân loại |
| M | ~~`equippedCardIds`~~ | — | **Bỏ (12/2026)**: thẻ hỗ trợ của địch giờ đặt theo từng màn ở cột `enemyCardIds` của tab `Levels`. Cột này còn trên Sheet thì exporter bỏ qua |
| N | `linkedCardId` | String | *(Tùy chọn, tìm theo tên cột)* Thẻ đại diện cho **chính nhân vật này**. Để trống thì dùng `rewardCardId`. Importer ghi vào `CharacterData.linkedCard` (kể cả nhân vật đã có sẵn; để trống không xóa liên kết cũ). Khi nhân vật này là `enemyId` của một màn, người chơi không được mang thẻ này vào trận — một nhân vật không thể ở cả hai phe trong cùng một màn |
| O | `attackInterval` | Float (`>= 0`) | Thời gian hồi chiêu (giây) giữa 2 đòn khi nhân vật này là địch (`0` = theo màn). Map vào `CharacterData.attackInterval` |
| P | `cardId` | String | Mã thẻ đồng đội (`m_id`, vd `tm_qua_den`). Để trống nếu nhân vật không có thẻ riêng |
| Q | `cardDisplayName` | String | Tên hiển thị trên thẻ (`m_displayName`) |
| R | `cardRole` | Dropdown (`Teammate` / `Enemy`) | Vai trò thẻ (`m_role`): `Teammate` đưa vào đội hình được, `Enemy` chỉ sưu tập |
| S | `cardType` | Dropdown (`Attack` / `Defender` / `HealOnMatch` / `HealOverTime`) | Loại hiệu ứng thẻ (`m_cardType`) |
| T–V | `cardEffectValue`, `cardEffectValueMax`, `cardHealIntervalSeconds` | Int / Int / Float | Giá trị hiệu ứng chính, cận trên hồi máu (`HealOnMatch`), và chu kỳ giây (`HealOverTime`) |
| W | `cardDefense` | Int (`>= 0`) | Thủ cộng thêm của thẻ (`m_cardDefense`), giảm thêm sát thương mỗi đòn nhận vào (cộng dồn với hiệu ứng `Defender`) |
| X–Y | `cardUnlockSource`, `cardUnlockMethod` | Dropdown (`Story`/`Shop`), (`Free`/`Gold`/`WatchAd`) | Nguồn mở khóa thẻ và hình thức mua/nhận nếu là thẻ `Shop` |
| Z–AA | `cardPriceGold`, `cardAdsRequired` | Int | Giá vàng (`m_priceGold`) và số lượt xem quảng cáo (`m_adsRequired`) cho thẻ `Shop` |
| AB–AC | `cardUnlockedByDefault`, `cardIsMainHero` | Dropdown (`TRUE` / `FALSE`) | Mở mặc định từ đầu (`m_unlockedByDefault`) và cờ nhân vật chính (`m_isMainHero`) |
| AD | `cardUnlockWithIds` | String (phân tách bằng dấu phẩy) | Danh sách `characterId` thẻ mở khóa cùng lúc (`m_unlockWithCards`, vd `HatTieu`) |
| AE–AI | `cardTitle`, `cardFaction`, `cardDescription`, `cardDetail`, `cardSkillDetail` | String | Danh hiệu, bang phái, mô tả ngắn, tiểu sử chi tiết và mô tả kỹ năng của thẻ |

### 3.4. Tab `Dialogues` — Kịch bản thoại chi tiết
| Cột | Tên cột | Kiểu / Dropdown | Mô tả |
|---|---|---|---|
| A | `levelId` | Dropdown (`Levels!A2:A200`) | Màn chơi chứa câu thoại |
| B | `groupId` | String | Mã nhóm hội thoại (vd `G1`, `G2`...). Các dòng cùng `levelId` + `groupId` gộp thành 1 `LevelConversation` |
| C | `trigger` | Dropdown (`Catalog_Refs!A2:A20`) | Thời điểm kích hoạt hội thoại (xem bảng Trigger ở mục 4.3) |
| D | `healthThreshold` | Float (`0.0` → `1.0`) | Ngưỡng máu (chỉ dùng cho `PlayerHealth` / `EnemyHealth`, vd `0.7`, `0.3`) |
| E | `delaySeconds` | Float (`>= 0`) | Số giây sau cú click đầu (chỉ dùng cho `TimeAfterFirstClick`) |
| F | `lineOrder` | Int | Thứ tự câu thoại trong nhóm (`1, 2, 3...`) |
| G | `isPlayer` | Dropdown (`TRUE` / `FALSE`) | `TRUE` = khung thoại bên Player/đồng minh; `FALSE` = khung bên Enemy/dẫn chuyện |
| H | `imageId` | Dropdown (`Catalog_Images!A2:A500`) | ID ảnh đại diện hiển thị cùng câu thoại (để trống nếu là dẫn chuyện không ảnh) |
| I | `imagePreview` | Công thức tự động | Tự hiển thị ảnh nhân vật tương ứng với cột `H` |
| J | `speaker` | String | Tên người nói (tham khảo/lọc) |
| K | `content` | String | Nội dung câu thoại hiển thị trong game |
| L–N | `rewardCard1..3` | Dropdown (`Characters!A2:A200`) | Tối đa **3 thẻ đồng đội** tặng miễn phí khi thoại chạy tới dòng này |
| O | `stageDirection` | String | Chỉ dẫn hình ảnh `[...]` / ghi chú Twist (tham khảo, không xuất vào lời thoại) |
| P | `defaultPlayer` | Dropdown (`Characters!A2:A200`) | Khai báo/ghi đè Player cho level ngay tại tab Dialogues |
| Q | `enemy` | Dropdown (`Characters!A2:A200`) | Khai báo/ghi đè Enemy cho level ngay tại tab Dialogues |
| R | `videoClipName` | String | *(Tùy chọn)* Tên `VideoClip` cắt cảnh (vd `Cutscene_Lv2_Surround`) phát full-screen trong screen Story trước câu thoại của dòng. Dòng chỉ có video (không `content`/`imageId`) sẽ phát xong rồi tự chuyển dòng. Map vào `ConversationData.videoClip` |
| S | `enlargeImage` | Dropdown (`TRUE` / `FALSE`) | *(Tùy chọn, tìm theo tên cột)* `TRUE` = ảnh của dòng thoại phóng to gấp đôi và căn giữa khung thoại (text bên dưới giữ nguyên). Để trống = `FALSE`. Map vào `ConversationData.enlargeImage` |

### 3.5. Tab `Catalog_Images` — Kho ID ảnh (đồng bộ Google Drive)
- Cấu trúc: `imageId | preview | driveFileId | characterName | note` (không cần `assetPath`).
- Thêm/xóa dòng tại đây sẽ **tự động cập nhật dropdown** cho cột `imageId` ở cả `Dialogues` và `Characters`.
- Cột `preview` dùng công thức:
  `=IF(C2="","",IMAGE("https://drive.google.com/thumbnail?id="&C2&"&sz=w256"))`

### 3.6. Tab `Catalog_Refs` & `HuongDan`
- `Catalog_Refs`: Lưu danh sách chuẩn cho `trigger`, `rewardId`, `boolValue` (`TRUE`/`FALSE`).
- `HuongDan`: Tóm tắt quy trình 6 bước trực tiếp trên Google Sheet.

---

## 4. Chi tiết kỹ thuật các ScriptableObject trong Unity

### 4.1. `ArcsData` — [ArcsData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/ArcsData.cs)
- **Menu tạo mới**: `Create → NTGH → Arcs Data`
- **Asset chính**: [ArcsData.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcsData.asset) (được gắn vào `SOManager.prefab`).
- **Cấu trúc**:
  - `m_Arcs` (`List<Arc>`): danh sách các Arc trong game.
  - Mỗi `Arc` gồm:
    - `string name`: tên Arc.
    - `List<LevelData> levels`: danh sách các màn chơi theo thứ tự.
- **Hàm chính**: `GetOrderedLevels()`, `GetTotalLevelCount()`, `TryGetLevelByArcAndIndex(...)`, `TryGetArcAndLevelIndex(...)`, `TryParseLevelInput(...)`.

---

### 4.2. `LevelData` — [LevelData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/LevelData.cs)
- **Menu tạo mới**: `Create → NTGH → Level Data`
- **Thư mục dữ liệu hiện tại**: `Assets/Project/Scenes/Data/DauBu/Level01.asset` → `Level09.asset`
- **Các trường dữ liệu**:

| Trường | Kiểu | Mô tả |
|---|---|---|
| `displayName` | `string` | Tên màn chơi |
| `defaultPlayer` | `CharacterData` | Nhân vật người chơi mặc định |
| `enemy` | `CharacterData` | Nhân vật đối thủ của màn |
| `finalStandEnemyHealth` | `float` (`0..1`) | Nếu `> 0`: khi HP địch tụt tới mốc này, địch không chết ngay; người chơi cần trụ qua đòn kế tiếp để thắng |
| `conversations` | `List<LevelConversation>` | Danh sách các nhóm hội thoại kích hoạt trước/trong/sau trận |
| `itemReward` | `CreateItemReward` | Thưởng vật phẩm legacy (tùy chọn) |
| `videoClip` | `VideoClip` | Video cốt truyện phát trước khi vào Home/Level (tùy chọn) |
| `textJson` | `TextAsset` | File JSON cue phụ đề cho `videoClip` (tùy chọn) |

---

### 4.3. `Conversation` (`LevelConversation` & `ConversationData`)
- **Định nghĩa tại**: [LevelData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/LevelData.cs) & [StoryConversation.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scripts/StoryConversation.cs)
- **Bộ điều khiển hiển thị**: [StoryController.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Story/StoryController.cs)

#### `LevelConversation` (Nhóm hội thoại)
| Trường | Kiểu | Mô tả |
|---|---|---|
| `trigger` | `ConversationTrigger` | Điều kiện kích hoạt nhóm thoại |
| `healthThreshold` | `float` (`0..1`) | Mốc tỉ lệ HP còn lại (chỉ dùng cho `PlayerHealth` / `EnemyHealth`) |
| `delaySeconds` | `float` (`>= 0`) | Số giây chiến đấu sau cú click đầu tiên (chỉ dùng cho `TimeAfterFirstClick`) |
| `lines` | `List<ConversationData>` | Danh sách từng câu thoại chạy tuần tự |

#### Bảng 6 giá trị `ConversationTrigger`
| Giá trị Enum | Ý nghĩa | Tham số đi kèm |
|---|---|---|
| `Start` (0) | Mở màn trước khi vào trận (chạy trong `StoryIntro`) | Không cần |
| `PlayerHealth` (1) | Khi HP Player giảm cắt qua mốc `<= healthThreshold` | `healthThreshold` (`0..1`) |
| `EnemyHealth` (2) | Khi HP Enemy giảm cắt qua mốc `<= healthThreshold` | `healthThreshold` (`0..1`) |
| `End` (3) | Khi trận đấu kết thúc (dù thắng hay thua) | Không cần |
| `TimeAfterFirstClick` (4) | Giữa trận sau `delaySeconds` giây kể từ cú click đầu | `delaySeconds` (`>= 0`) |
| `Victory` (5) | Khi người chơi giành chiến thắng | Không cần |

#### `ConversationData` (Từng dòng thoại)
| Trường | Kiểu | Mô tả |
|---|---|---|
| `content` | `string` | Nội dung câu thoại |
| `imgCharacter` | `Sprite` | Ảnh chân dung nhân vật hiển thị (có thể `null` với câu dẫn chuyện) |
| `isPlayer` | `bool` | `true` dùng prefab thoại phía Player, `false` dùng prefab thoại phía Enemy |
| `rewardTeammateCards` | `List<CharacterData>` | Tối đa `MaxRewardCardsPerLine = 3` thẻ đồng đội tặng miễn phí khi thoại chạy tới dòng này (tự bỏ qua thẻ người chơi đã sở hữu) |
| `videoClip` | `VideoClip` | Cắt cảnh phát trong overlay `StoryInlineVideoView` (RawImage + VideoPlayer + RenderTexture runtime) trước khi hiện thoại; chạm để bỏ qua |

*(Ngoài ra có `StoryConversations` SO trong [StoryConversation.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scripts/StoryConversation.cs) dùng làm container mảng `ConversationData[]` độc lập nếu cần.)*

---

### 4.4. `CharacterData` — [CharacterData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/CharacterData.cs)
- **Menu tạo mới**: `Create → ScriptableObjects → CharacterData`
- **Thư mục dữ liệu hiện tại**: `Assets/Project/Scenes/Data/Character/DauBu/` (8 asset) và `Player/ThaiTu.asset` (1 asset) — tổng **9 asset đang hoạt động**.
- **Các trường dữ liệu**:

| Nhóm | Trường | Kiểu | Mô tả |
|---|---|---|---|
| **Core (`Character`)** | `Name` | `string` | Tên nhân vật |
| | `avatar` | `Sprite` | Ảnh đại diện trong trận |
| | `attack`, `health`, `defence` | `int` | Chỉ số chiến đấu cơ bản |
| | `isPlayer` | `bool` | Cờ phe mặc định |
| **Battle Loadout** | `equippedWeaponId` / `weaponIcon` / `weaponBonusAttack` | `string` / `Sprite` / `int` | Vũ khí preset & sát thương cộng thêm (dùng cho Enemy) |
| | `equippedOutfitId` / `outfitIcon` / `outfitBonusHealth` | `string` / `Sprite` / `int` | Trang phục preset & máu cộng thêm |

Thẻ hỗ trợ của địch không còn nằm trên `CharacterData` mà ở `LevelData.enemyTeammates` (mỗi màn một danh sách).

---

### 4.5. Thẻ đồng đội (phần thẻ trên `CharacterData`) & `TeammateCardDatabaseSO`
- **Đã gộp**: `TeammateCardSO` cũ được gộp vào `CharacterData` (12/2026). Mỗi nhân vật chỉ còn một asset; nhân vật **có thẻ** khi `m_id` khác rỗng (`CharacterData.IsTeammateCard`).
- **Định nghĩa tại**: [CharacterData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/CharacterData.cs), [TeammateCardDatabaseSO.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/Teammates/TeammateCardDatabaseSO.cs)
- **Menu tạo mới**: `Create → ScriptableObjects → CharacterData` (điền `m_id` để thành thẻ, rồi kéo vào `m_cards` của `TeammateCardDatabase`) / `Create → NTGH → Teammates → Card Database`
- **Thư mục dữ liệu hiện tại**: `Assets/Project/Scenes/Data/Character/DauBu/` (`ADung`, `DaiThienNhi`, `DauBu`, `DieuDuong`, `HanHan`, `HatTieu`, `QuaDen`, `TieuDienHo`, `TranHaoNam`) và `Character/Player/ThaiTu`.
- **Bản biến thể** (vd `ADung_L5_Boss`, `ALac_L8`) không có `m_id`; dùng `linkedCard` trỏ tới nhân vật gốc có thẻ. `CharacterData.Card` trả về chính nó nếu có thẻ, nếu không thì `linkedCard`.

#### Các trường thẻ trên `CharacterData`
| Nhóm | Trường | Kiểu | Mô tả |
|---|---|---|---|
| **Identity** | `m_id` | `string` | Mã thẻ duy nhất (lưu trong save user & tra cứu qua `TeammateCardDatabaseSO.GetCardById`) |
| | `m_displayName` | `string` | Tên hiển thị trên thẻ |
| | `m_role` | `TeammateCardRole` | `Teammate`: nhận được thì đưa vào đội hình được. `Enemy`: thẻ địch, nhận vào bộ sưu tập nhưng **không** đưa vào đội hình được (ẩn khỏi ĐỘI HÌNH, không dùng cho phe ta ở Đấu tự do) |
| | `m_cardType` | `TeammateCardType` | `Attack` (cộng sát thương khi đánh) hoặc `Support` (giảm sát thương địch) |
| | `m_description` | `string` | Mô tả ngắn |
| **Detail Info** | `m_title`, `m_faction`, `m_detail`, `m_skillDetail` | `string` | Danh hiệu, phe phái, tiểu sử và chi tiết kỹ năng hiển thị trong popup xem chi tiết thẻ |
| **Visual** | `m_avatar` | `Sprite` | Ảnh chân dung nhân vật (tách riêng với khung thẻ trong `TeammateCardThemeSO`) |
| **Combat Effect** | `m_effectValue` | `int` (`>= 0`) | Giá trị hiệu ứng (`+X ST` với `Attack`, `-Y ST` với `Support`) |
| **Unlock** | `m_unlockSource` | `TeammateUnlockSource` | `Story`: chỉ nhận qua cốt truyện (thoại tặng thẻ, thẻ intro, thẻ hỗ trợ của địch gặp lần đầu đầu trận), không bán. `Shop`: mở trong ĐỘI HÌNH (sau khi thắng Màn 5) bằng vàng hoặc quảng cáo, **không bao giờ được đặt vào cốt truyện** (LevelData và importer cảnh báo, runtime không tặng) |
| | `m_unlockMethod` | `CustomizeUnlockMethod` | Thẻ Shop: `Gold`, `WatchAd` hoặc `Free` |
| | `m_priceGold` / `m_adsRequired` | `int` | Thẻ Shop: giá vàng (CurrencyConfig ghi đè theo `m_id`) / số lần xem QC (2+ lần mở popup tiến độ) |
| | `m_unlockedByDefault` | `bool` | Mở khóa sẵn sau phần onboarding đội hình |

#### `TeammateCardDatabaseSO`
- Quản lý danh sách toàn bộ `m_cards` (`List<CharacterData>`, chỉ các nhân vật có thẻ), `m_attackTheme`, `m_supportTheme` và giới hạn đội hình `MaxSquadSlots = 4`.

---

## 5. Quy trình làm việc hằng ngày (Workflow)

1. **Thêm ảnh mới**:
   - Trên Google Sheet chọn **NTGH Arc Tools → Upload Image (NTGH_Images)** → kéo thả file `.png`/`.jpg` (hoặc kéo trực tiếp vào folder Drive `NTGH_Images` rồi bấm **Sync Folder NTGH_Images**).
   - Ảnh tự được thêm vào `Catalog_Images` kèm `driveFileId` và ảnh xem trước; dropdown `imageId` ở `Dialogues` và `Characters` tự cập nhật ngay.
2. **Soạn / chỉnh sửa kịch bản**:
   - Nhập nhân vật mới (nếu có) tại tab `Characters`, cấu hình màn tại `Levels`, và nhập thoại tại `Dialogues` (chọn `trigger`, `healthThreshold`/`delaySeconds`, `imageId`, `rewardCard1..3`, `defaultPlayer`, `enemy`).
3. **Kiểm tra & xuất JSON**:
   - Chọn **NTGH Arc Tools → Validate Sheet** để soát lỗi.
   - Chọn **NTGH Arc Tools → Export Arc JSON (nhanh, không kèm ảnh)** khi mọi ảnh đã có trong Unity (thường dùng nhất: không tải gì từ Drive).
   - Chọn **NTGH Arc Tools → Export Arc JSON (kèm ảnh từ Drive)** khi vừa thêm ảnh mới: chỉ nhúng Base64 cho ảnh mà nhân vật/câu thoại của arc thực sự dùng.
   - File lớn (> ~200 KB) chỉ hiển thị phần đầu trong hộp thoại; bấm **Tải file** để lấy JSON đầy đủ.
4. **Import vào Unity**:
   - Mở **NTGH → Arc → Import Arc from JSON** → chọn file `.json` → bấm **Preview & Validate JSON** → bấm **Import & Build Arc SO**.
   - Tool tự động:
     - Tự tạo `CharacterData` còn thiếu từ tab `Characters` vào `Assets/Project/Scenes/Data/Character/<arcId>/` (thẻ hỗ trợ của địch lấy từ cột `enemyCardIds` của tab `Levels`).
     - Giải mã ảnh mới từ Base64 lưu vào `Assets/Project/Textures/LevelTextures/` và cấu hình `TextureImporterType.Sprite`.
     - Tạo/cập nhật toàn bộ `LevelData.asset` (giữ nguyên GUID & reference).
     - Cập nhật danh sách level vào `ArcsData.asset`.
   - Có thể kiểm tra đối chiếu nhanh bất cứ lúc nào bằng menu **NTGH → Arc → Verify Round-Trip Import (Live Export JSON)**.
