# Báo cáo Thống kê ScriptableObject: Arc, Level & Character

> **Phạm vi**: Chỉ thống kê các ScriptableObject (SO) liên quan đến **Arc** (`ArcsData`), **Level** (`LevelData`), và **Character** (`CharacterData`) trong `Assets/Project/`.

---

## 1. Tổng quan số lượng & mức độ sử dụng

| Loại ScriptableObject | Script định nghĩa | Tổng số `.asset` | Đang dùng (Active) | Chỉ dùng bởi Level cũ (Legacy) | Không dùng (Unused / Orphan) | Tỉ lệ thừa |
|---|---|---:|---:|---:|---:|---:|
| **`ArcsData`** | [ArcsData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/ArcsData.cs) | **1** | 1 | 0 | 0 | 0% |
| **`LevelData`** | [LevelData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/LevelData.cs) | **15** | 9 | 0 | 6 | **40.0%** |
| **`CharacterData`** | [CharacterData.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Scripts/CharacterData.cs) | **28** | 9 | 9 | 10 | **67.9%** |
| **Tổng cộng** | | **44** | **19** | **9** | **16** | **56.8%** |

---

## 2. Sơ đồ quan hệ giữa các ScriptableObject

```mermaid
flowchart LR
    SM["SOManager.prefab"] --> AD["ArcsData.asset (1)"]
    AD -->|"m_Arcs[0]: Đầu Bự — Cái giá của tình nghĩa"| L1["Level01..Level09 (9 LevelData)"]
    L1 -->|"defaultPlayer (cả 9/9 level)"| P1["DauBu.asset"]
    L1 -->|"enemy (8 CharacterData)"| E1["TenDauXoan, ALac (x2), LangKhanh,\nThaiTu, ADung, ADungBiThuong,\nCuuCa, SatThu"]
    L1 -->|"conversations[].lines[].imgCharacter"| SP["Sprites (LevelTextures) — Không qua CharacterData"]

    OL["6 LevelData cũ (ORPHAN)\nArcCamLong, ArcDieuDuong, ArcHoanhMi,\nArcKimMa, Final, QuaDenLv1"] -.->|"Không gắn vào ArcsData"| X1(("Không có tham chiếu vào"))
    OL -->|"defaultPlayer / enemy"| LC["9 CharacterData Legacy\nEnemy/* (5) + Player/* (4)"]

    UC["10 CharacterData NPC (UNUSED)\nAPhuc, BaNgoai, DaiThienNhi, HanHan,\nHanTan, HoaLieu, HocSinh,\nNghiemPhong, ThienThu, TieuDienHo"] -.->|"0 tham chiếu"| X2(("Tạo thừa — chỉ thoại dùng Sprite"))
```

### Quan hệ dữ liệu chi tiết theo cấp bậc
1. **`SOManager.prefab` → `ArcsData.asset` (1-1)**:
   - `SOManager.m_ArcsData` chỉ trỏ vào duy nhất [ArcsData.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcsData.asset).
2. **`ArcsData` → `LevelData` (1-N)**:
   - `ArcsData.m_Arcs` chứa danh sách `Arc` (mỗi `Arc` gồm `name` và `List<LevelData> levels`).
   - Hiện tại chỉ có **1 Arc**: `"Đầu Bự — Cái giá của tình nghĩa"` chứa **9 `LevelData`** (`DauBu/Level01` → `Level09`).
3. **`LevelData` → `CharacterData` (N-2)**:
   - Mỗi `LevelData` tham chiếu đúng 2 `CharacterData`: `defaultPlayer` và `enemy` (chỉ dùng cho nhân vật **trực tiếp vào trận đánh**).
   - Các nhân vật **chỉ nói thoại** trong `LevelData.conversations` **không hề tham chiếu `CharacterData`** — chúng chỉ dùng trực tiếp `Sprite` (`ConversationData.imgCharacter`).

---

## 3. Thống kê chi tiết `ArcsData` (1 asset)

| Asset | Tham chiếu từ | Số Arc | Danh sách Level |
|---|---|---|---|
| [ArcsData.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcsData.asset) | `SOManager.prefab` | 1 | `DauBu/Level01` → `DauBu/Level09` (9 levels) |

---

## 4. Thống kê chi tiết `LevelData` (15 assets)

### 4.1. Nhóm ĐANG DÙNG trong `ArcsData` (9 assets)

| Level | `displayName` | `defaultPlayer` | `enemy` | `finalStandEnemyHealth` | `itemReward` | Video / Cue | Nhóm thoại | Tổng câu thoại |
|---|---|---|---|---:|---|---|---:|---:|
| [Level01.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level01.asset) | Sạp báo trong lửa | `DauBu` | `TenDauXoan` | 0 | *(trống)* | Có (Intro) | 7 | 15 |
| [Level02.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level02.asset) | Người bạn đứng bên kia cửa | `DauBu` | `ALac` | 0 | *(trống)* | *(trống)* | 7 | 16 |
| [Level03.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level03.asset) | Đôi găng của Hồng Hưng | `DauBu` | `LangKhanh` | 0 | *(trống)* | *(trống)* | 7 | 17 |
| [Level04.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level04.asset) | Ân đoạn nghĩa tuyệt | `DauBu` | `ThaiTu` *(Player/)* | 0 | *(trống)* | *(trống)* | 8 | 19 |
| [Level05.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level05.asset) | Trận chung kết đã được định đoạt | `DauBu` | `ADung` | **0.3** | *(trống)* | *(trống)* | 7 | 20 |
| [Level06.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level06.asset) | Chiếc cúp vỡ | `DauBu` | `ADungBiThuong` | 0 | *(trống)* | *(trống)* | 8 | 22 |
| [Level07.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level07.asset) | Giỏ hoa từ Đài Loan | `DauBu` | `CuuCa` | 0 | *(trống)* | *(trống)* | 8 | 20 |
| [Level08.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level08.asset) | Trở lại Hắc Hổ | `DauBu` | `ALac` | 0 | *(trống)* | *(trống)* | 6 | 15 |
| [Level09.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/DauBu/Level09.asset) | Người còn đứng lại | `DauBu` | `SatThu` | 0 | *(trống)* | *(trống)* | 9 | 27 |

### 4.2. Nhóm MỒ CÔI — KHÔNG DÙNG (6 assets, 0 tham chiếu từ `ArcsData` / Scene / Prefab)

| Asset | `displayName` | `defaultPlayer` | `enemy` | Nhóm thoại | Câu thoại |
|---|---|---|---|---:|---:|
| [ArcCamLong.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcCamLong.asset) | Cầm Long | `Player/LapHoa` | `Enemy/CamLongHo` | 1 | 10 |
| [ArcDieuDuong.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcDieuDuong.asset) | Diệu Dương | `Player/TranHaoNam` | `Enemy/DieuDuong` | 1 | 3 |
| [ArcHoanhMi.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcHoanhMi.asset) | Hoành Mi | `Player/GaRung` | `Enemy/LanhDienHo` | 1 | 6 |
| [ArcKimMa.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/ArcKimMa.asset) | Kim Ma | `Player/DaiPhi` | `Enemy/KimMaoHo` | 1 | 5 |
| [Final.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/Final.asset) | Final | `Player/ThaiTu` | `Enemy/DieuDuong` | 1 | 16 |
| [QuaDenLv1.asset](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/Data/QuaDenLv1.asset) | Quạ Đen | `Player/TranHaoNam` | `Enemy/QuaDen` | 1 | 4 |

---

## 5. Thống kê chi tiết `CharacterData` (28 assets)

### 5.1. Nhóm ĐANG DÙNG trong Arc hiện tại (9 assets)

| Asset | Thư mục | Tên hiển thị | HP | ATK | DEF | `isPlayer` | Loadout Enemy (Weapon / Outfit / Cards) | Được dùng bởi |
|---|---|---|---:|---:|---:|---|---|---|
| `DauBu` | `DauBu/` | Đầu Bự | 100 | 7 | 5 | `true` | *(trống)* | `Level01`..`Level09` (`defaultPlayer`, **9 lần**) |
| `TenDauXoan` | `DauBu/` | Tên đầu xoăn | 55 | 6 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level01` (`enemy`) |
| `ALac` | `DauBu/` | A Lạc | 75 | 8 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level02`, `Level08` (`enemy`, **2 lần**) |
| `LangKhanh` | `DauBu/` | Lang Khánh | 90 | 10 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level03` (`enemy`) |
| `ThaiTu` | `Player/` | Thái Tử | 150 | 15 | 10 | `true` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level04` (`enemy`) + `Final` (legacy) |
| `ADung` | `DauBu/` | A Dũng | 100 | 12 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level05` (`enemy`) |
| `ADungBiThuong` | `DauBu/` | A Dũng | 48 | 5 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level06` (`enemy`) |
| `CuuCa` | `DauBu/` | Cửu Ca | 95 | 12 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level07` (`enemy`) |
| `SatThu` | `DauBu/` | Sát thủ | 110 | 14 | 5 | `false` | `Katana` / `outfit_lv2_hongcon` / 3 thẻ | `Level09` (`enemy`) |

### 5.2. Nhóm CHỈ DÙNG BỞI LEVEL CŨ (9 assets)

| Asset | Thư mục | Tên hiển thị | HP | ATK | DEF | `isPlayer` | Chỉ dùng ở Level cũ |
|---|---|---|---:|---:|---:|---|---|
| `CamLongHo` | `Enemy/` | Cầm Long Hổ | 120 | 10 | 5 | `false` | `ArcCamLong` |
| `DieuDuong` | `Enemy/` | Diệu Dương | 120 | 5 | 5 | `false` | `ArcDieuDuong`, `Final` |
| `KimMaoHo` | `Enemy/` | Kim Mao Hổ | 100 | 8 | 3 | `false` | `ArcKimMa` |
| `LanhDienHo` | `Enemy/` | Lãnh Diện Hổ | 100 | 6 | 4 | `false` | `ArcHoanhMi` |
| `QuaDen` | `Enemy/` | Quạ Đen | 100 | 3 | 5 | `false` | `QuaDenLv1` |
| `DaiPhi` | `Player/` | Đại Phi | 80 | 8 | 5 | `true` | `ArcKimMa` |
| `GaRung` | `Player/` | Gả Rừng | 110 | 5 | 4 | `true` | `ArcHoanhMi` |
| `LapHoa` | `Player/` | Lập Hoa | 100 | 10 | 5 | `true` | `ArcCamLong` |
| `TranHaoNam` | `Player/` | Trần Hạo Nam | 100 | 5 | 5 | `true` | `ArcDieuDuong`, `QuaDenLv1` |

### 5.3. Nhóm HOÀN TOÀN KHÔNG DÙNG — 0 THAM CHIẾU (10 assets trong `Character/DauBu/`)

Tất cả 10 asset này đều có chỉ số mặc định giống hệt nhau (`HP=100, ATK=5, DEF=5`) và **không có bất kỳ Level/Scene/Prefab nào trỏ tới** vì họ chỉ xuất hiện trong thoại (dùng `Sprite`):

| Asset | Tên hiển thị | `isPlayer` | Ghi chú |
|---|---|---|---|
| `APhuc` | A Phúc | `true` | Chỉ xuất hiện trong thoại Level 2 |
| `BaNgoai` | Bà ngoại | `true` | Chỉ xuất hiện trong thoại/cảnh Level 3, 5, 9 |
| `DaiThienNhi` | Đại Thiên Nhị | `true` | Chỉ xuất hiện trong thoại Level 6, 7, 8, 9 |
| `HanHan` | Hân Hân | `true` | Chỉ xuất hiện trong thoại Level 4, 5, 9 |
| `HanTan` | Hàn Tân | `true` | Chỉ xuất hiện trong thoại Level 9 |
| `HocSinh` | Học sinh | `true` | Chỉ xuất hiện trong thoại Level 6 |
| `HoaLieu` | Hoa Liễu | `false` | Chỉ xuất hiện trong thoại Level 6, 8 |
| `NghiemPhong` | Nghiêm Phong | `false` | Chỉ xuất hiện trong thoại Level 5 |
| `ThienThu` | Thiên Thu | `false` | Chỉ xuất hiện trong thoại Level 3, 4, 7, 9 |
| `TieuDienHo` | Tiếu Diện Hổ | `false` | Chỉ xuất hiện trong thoại Level 5, 9 |

---

## 6. Các điểm dư thừa & gợi ý tinh gọn

1. **Dọn 10 `CharacterData` không bao giờ ra trận** (`APhuc`, `BaNgoai`, `DaiThienNhi`, `HanHan`, `HanTan`, `HocSinh`, `HoaLieu`, `NghiemPhong`, `ThienThu`, `TieuDienHo`): nhân vật chỉ thoại không cần `CharacterData`, chỉ cần Sprite avatar.
2. **Tách hoặc dọn 6 `LevelData` cũ + 9 `CharacterData` cũ** (`ArcCamLong`, `ArcDieuDuong`, `ArcHoanhMi`, `ArcKimMa`, `Final`, `QuaDenLv1` và 9 nhân vật đi kèm) vào thư mục `Legacy/` hoặc xóa nếu không còn dùng nữa.
3. **Tinh gọn trường ít dùng trên `LevelData` / Google Sheet**:
   - `itemReward`: hiện 0/9 level active sử dụng.
   - `defaultPlayer`: cả 9/9 level đều dùng chung `DauBu` → có thể đặt ở cấp **Arc** làm mặc định thay vì lặp lại ở mọi level.
   - `CharacterData.isPlayer`: `Player/ThaiTu.asset` đang có `isPlayer = true` nhưng lại làm `enemy` ở `Level04` (thực tế vai trò Player/Enemy đã được quyết định bởi vị trí field `defaultPlayer` hay `enemy` trên `LevelData`, nên cờ `isPlayer` trên `CharacterData` bị thừa/dễ gây nhầm).
