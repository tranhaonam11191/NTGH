# Concept Màn Game 7×5 + Phóng To Tối Đa Thẻ Nhân Vật & Support (Reference 720×1600)

> **Prototype tương tác (dùng ảnh thật từ dự án):** Mở [index.html](./index.html) trên trình duyệt — mặc định bật **So sánh song song Trước (`7×7`) / Sau (`7×5 Full Max`)** và **Thước đo px**.

---

## 1. Chia khít 100% chiều dọc `1600 px` (không còn khoảng trống thừa)

Từ trên xuống dưới trên màn hình chuẩn `720 × 1600` (Phương án B — **Full Max**, `ItemSize = 1.00`):

| Vùng giao diện | Khoảng Y (từ đỉnh `0 → 1600`) | Chiều cao | Ghi chú |
| :--- | :---: | :---: | :--- |
| **Top Bar** (`Gold` / `Heart` / `Settings`) | `0 .. 92` | `92 px` | Giữ nguyên |
| *Gap* | `92 .. 102` | `10 px` | — |
| **`EnemyPanel`** | `102 .. 450` | **`348 px`** | **+158 px** so với `190 px` cũ |
| *Gap Enemy ↔ Board* | `450 .. 464` | **`14 px`** | Đối xứng hoàn hảo |
| **`BoardFrame` (`7×5`, `100 px/ô`)** | `464 .. 978` | **`514 px`** | `BoardGrid 700×500`, `m_boardCenterY = +0.79` |
| *Gap Board ↔ Player* | `978 .. 992` | **`14 px`** | Đối xứng hoàn hảo |
| **`PlayerPanel`** | `992 .. 1340` | **`348 px`** | **+158 px** so với `190 px` cũ |
| *Gap* | `1340 .. 1348` | `8 px` | — |
| **`Footer` (4 Boosters `104×104`)** | `1348 .. 1480` | `132 px` | Giữ nguyên công năng |
| **`AdBannerZone`** | `1480 .. 1600` | `120 px` | Giữ nguyên |
| **TỔNG** | `0 .. 1600` | **`1,600 px`** | **Khít 100%, không dư 1 pixel thừa!** |

---

## 2. So sánh chi tiết Trước (`7×7`) vs 2 phương án Sau (`7×5`)

| Thành phần (`720×1600`) | Hiện tại (`7×7`) | Phương án A: `7×5` Cân Bằng | Phương án B: `7×5` Full Max *(Khuyến nghị)* |
| :--- | :---: | :---: | :---: |
| **`CharacterPanel` (Enemy & Player)** | `688 × 190 px` | `696 × 324 px` (`+71%` cao) | **`704 × 348 px`** (`+83%` cao!) |
| **Thẻ Nhân Vật (`AvatarFrame`)** | `112 × 138 px` | `176 × 266 px` (**3.03×** DT) | **`186 × 292 px`** (**3.51×** DT!) |
| **4 Thẻ Support (`Teammate_1..4`)** | `84 × 108 px` | `112 × 204 px` (**2.52×** DT) | **`114 × 226 px`** (**2.84×** DT!) |
| **Ô Vũ khí / Trang phục** | `30 × 30 px` | `48 × 48 px` | **`54 × 54 px`** |
| **Thanh `HealthBar` / `ManaBar` / `Timer`** | `26 / 20 / 8 px` | `32 / 24 / 12 px` | **`34 / 26 / 14 px`** |
| **Lưới `7×5` / 1 Item** | `7×7` (`90 px`) | `7×5` (`96 px`) | **`7×5` (`100 px`, `ItemSize = 1.00`)** |
| **`BoardFrame.anchoredPos.y`** | `+54 px` | `+80 px` | **`+79 px`** (`m_boardCenterY = +0.79`) |
| **Khoảng hở Enemy ↔ Board ↔ Player** | `56 / 66 px` | `32 / 32 px` | **`14 / 14 px`** |

---

## 3. Checklist triển khai vào Unity khi duyệt concept

1. **`Assets/MathThreeGame/Scripts/Constants.cs`**: `Columns = 7; Rows = 5; ItemSize = new Vector2(1.00f, 1.00f);`
2. **`Assets/MathThreeGame/Scripts/ShapesManager.cs`**: `m_boardCenterY = 0.79f` (khớp `BoardFrame.anchoredPosition.y = 79`).
3. **`Assets/MathThreeGame/Prefabs/*.prefab`**: Scale 5 mảnh & 5 bonus lên `1.11×` + `BoxCollider2D` khớp `1.00`.
4. **`Assets/Project/Prefabs/UI/CharacterPanel.prefab` & `TeammateSlot.prefab` & `EquipmentSlot.prefab`**:
   - Nâng `CharacterPanel` lên `704 × 348 px`, `AvatarFrame` lên `186 × 292 px` (`x = 12`).
   - Tăng `EquipmentSlot` lên `54 × 54 px`, `TeammateSlot` lên `114 × 226 px`, `HealthBar` cao `34 px`, `ManaBar` cao `26 px`, `AttackTimerBar` cao `14 px`.
5. **`Assets/Project/Scenes/Game.unity`**: `BoardFrame` (`714×514`, `posY = 79`), `BoardGrid` (`700×500`), `EnemyPanel` (`posY = -102`), `PlayerPanel` (`posY = 260`), `Footer` (`h = 132`).

---

## 4. Trạng thái: ĐÃ TRIỂN KHAI phương án B (2026-12-03)

- `Constants.cs`: `Rows = 5`, `Columns = 7`, `ItemSize = (1, 1)`.
- `Game.unity`: `BoardFrame` `714×514` (`y = 79`), `BoardGrid` `700×500` (ô `100`, 35 cell), `ShapesManager.m_boardCenterY = 0.79`, `EnemyPanel` `704×348` (`y = -102`), `PlayerPanel` `704×348` (`y = 260`), `Knife_Enemy` `(-248, 543)`, `Knife_Player` `(-248, -314)`, `BtnDebug` dời lên hàng top bar `(-356, -39)` để không đè HP bar của Enemy.
- `CharacterPanel.prefab`: Avatar `186×292`, ô trang bị `54×54`, `AttackTimerBar` `186×14`, HP `248×34`, MP `426×26` (MP nằm hết chiều ngang cột phải), 4 thẻ `114×230` (spacing 7).
- 5 mảnh + 5 bonus (`Assets/MathThreeGame/Prefabs`): scale ×1.11 (`0.8 → 0.89`, `1 → 1.11`) để giữ tỉ lệ mảnh/ô.
- `GameUILayoutBuilder` đã bị xóa ở bản 1.7.0; HUD trận giờ dựng thẳng trong `Game.unity` (xem `docs/Battle/Layout_1.7.0.md`).
- Footer giữ `140 px` (đỉnh footer = đáy PlayerPanel `260`), không đổi kích thước booster.
