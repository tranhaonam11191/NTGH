# Màn đánh 1.7.0: nhân vật đối kháng và layout mới

Bản 1.7.0 đổi màn đánh theo concept `Concept_ver_1.7.0.png`: hai nhân vật đứng nguyên con quay vào nhau trên sân khấu, đổi tư thế khi đánh (phương án B, demo ở `Assets/Project/Demo/FighterDemo/`). Nhánh: `version/1.7.0`, tách từ `version/1.6.0`.

## Quyết định đã chốt

| Mục | Quyết định |
|---|---|
| Hình nhân vật | Mỗi nhân vật 4 pose của **trang phục mặc định**: đứng, đánh, đòn đặc biệt, bị thương. Đổi pose + tween + VFX, không rig xương |
| Trang phục | Chỉ còn làm đẹp ở Home, không hiện trong trận. Người chơi **luôn được +250 HP** (`BattleBalance.PlayerBonusHealth`), mức của trang phục cao nhất, dù mặc bộ nào |
| Vũ khí | *(Đã đổi: vũ khí không tự tấn công, chỉ cộng Công và làm địch đánh chậm hơn; xem `Weapon.md`.)* Không cầm trên tay. Là **slot vũ khí riêng** cạnh hàng thẻ, **hồi chiêu tính theo giây**: đầy thì phóng loạt kiếm bay (hiệu ứng kiếm hiện tại) vào đối thủ. Bỏ cộng Công cố định |
| Chiêu đặc biệt (mana) | Bỏ kiếm bay. Chỉ còn anim pose đặc biệt + cut-in + nổ, tổng sát thương giữ như cũ (số kiếm × sát thương mỗi kiếm) |
| Thẻ hỗ trợ | **3 thẻ mỗi bên** (trước là 4) + 1 slot vũ khí |
| Nền sân khấu | **Mỗi màn một nền**, cùng một góc máy chuẩn (bên dưới). Ghi vào tab `Levels` của sheet Arc (cột `stageBackground`, `stageGroundY`); importer gán vào `LevelData`. Chân nhân vật đặt đúng mặt đường, có bóng đổ |
| Bàn cờ | Giữ **7 cột × 5 hàng** (`Constants.Columns/Rows`) |

## Góc máy chuẩn cho nền sân khấu

Mọi nền dùng chung một khung để nhân vật luôn đứng đúng mặt đất:

- PNG 1440 x 800, không trong suốt.
- Máy quay ngang tầm mắt (~1,5 m), ống kính ~35 mm, phối cảnh một điểm tụ, điểm tụ ở giữa (x = 720).
- Đường chân trời y = 300 (tính từ trên). Mặt đất phẳng từ khoảng y = 430 trở xuống.
- **Đường chân nhân vật y = 680** (`stageGroundY` = 0.15, tính từ đáy). Dải giữa rộng ~900 px quanh đường này để trống, đồ vật đặt hai bên.
- Phong cách như `Assets/Project/Scenes/Sprites/Bgr/Bgr_HongKong_Battle_Alley.jpg` (manhwa, nét mực, ánh neon). Bối cảnh, giờ trong ngày theo kịch bản từng màn.
- Ảnh: `Assets/Project/Textures/StageBackgrounds/Stage_LevelXX.png`.

## Chia việc

| Việc | Ai | Chờ gì |
|---|---|---|
| S1. HP mặc định +250, trang phục chỉ làm đẹp, thẻ 4 → 3 + migrate save | Sonnet | Không |
| S2. Slot vũ khí có hồi chiêu, bỏ kiếm khỏi chiêu đặc biệt (giữ quyền sửa `GameController.cs` ở đợt 1) | Sonnet | Không |
| S3. Đưa Fighter vào game, dữ liệu pose trên `CharacterData`, nền theo màn trên `LevelData`, importer/exporter sheet, tool gán pose/nền theo tên file | Sonnet | Không |
| A1. Thêm cột `stageBackground`, `stageGroundY` vào tab `Levels` + vẽ 15 nền | agy | Không |
| A2. 4 pose cho 9 nhân vật còn lại | agy | Không |
| A3. Bỏ "+N HP" trong mô tả trang phục (asset + bản dịch) | agy | Không |
| A4. UI kit bổ sung: huy hiệu VS, khung hàng hỗ trợ ta/địch, ô vũ khí | agy | Không |
| S4. Gắn Fighter + nền vào `GameController`, dựng layout mới qua Unity MCP, bỏ `GameUILayoutBuilder` | Sonnet | S1–S3, A4 |

Nếu agy hết hạn mức tạo ảnh: nó gom ảnh tham chiếu + prompt vào `docs/AgyPending/<task>/` và ghi một dòng vào `docs/AgyPending/PENDING.md` để tạo bằng tay sau.

## Giai đoạn

### 0. Chuẩn bị
- [ ] Commit demo FighterDemo làm nền trên `version/1.7.0`.
- [x] `docs/ReleaseNotes/1.7.0.md`, dòng 1.7.0 trong sheet Phiên bản của backlog.

### 1. Trang phục chỉ làm đẹp
- [x] Máu người chơi = HP nhân vật + 250 cố định, không phụ thuộc trang phục đang mặc (`BattleLoadout.FromUserData`).
- [x] Bỏ ô trang phục `m_imgOutfitSlot` trên HUD trận.
- [x] Sửa subtitle `ItemCatalog_Outfit` (bỏ "+N HP") và bản dịch trên sheet Localization (5 ngôn ngữ). Màn Trang phục, Home không đổi.
- [x] `docs/FTUE/FTUE.md`: mở khóa trang phục Lv4 giờ chỉ là làm đẹp.

### 2. Slot vũ khí có hồi chiêu
- [x] Dữ liệu vũ khí (trong `ItemCatalog_Weapon` hoặc SO riêng): số kiếm mỗi loạt, sát thương mỗi kiếm, thời gian hồi (giây), ảnh kiếm bay.
  Gợi ý ban đầu: Kiếm Nhật 3 kiếm / 8 giây, Mã Loan 5 kiếm / 12 giây. Bỏ cộng Công cố định của vũ khí.
- [x] `WeaponSlotView`: ô vũ khí có vòng hồi chiêu; đầy thì phóng loạt kiếm (dùng lại `FlySword` / `m_effAttack`) rồi đếm lại. Dừng đếm khi `BlocksBoard`.
- [x] Địch có vũ khí khi `CharacterData` khai báo; không có thì ẩn ô.
- [x] Gỡ `LaunchSpecialSwords` khỏi chiêu đặc biệt; cập nhật `docs/Battle/Mana.md`.

### 3. Thẻ hỗ trợ 4 → 3
- [x] `TeammateCardDatabaseSO.MaxSquadSlots = 3`; rà 25 chỗ dùng (`MaxSquadSlots`, `MaxTeammateSlots`), `LevelData.enemyTeammates`, Đội hình, Đấu tự do.
- [x] Migrate save: thẻ ở slot thứ 4 bị gỡ khỏi đội hình, vẫn còn trong bộ sưu tập (`Ensure*Defaults` trong `UserData_Teammates`).
- [ ] Kiểm tra lại `BattleBalance.MaxAttackCards` (2) với 3 slot (đang giữ 2, cần chơi thử).

### 4. Nhân vật trên sân khấu
- [x] Đưa `FighterView`, `FighterFx`, shader `NTGH/UIFlash` từ demo vào `Assets/Project/Scenes/Scripts/Battle/`.
- [x] `CharacterData`: 4 sprite pose, tầm lao đánh/đặc biệt. Chưa có pose thì dùng ảnh Home (hoặc avatar) + tween.
- [x] Gắn vào hook: `PlayerHitEnemy` / `AttackWithMatch` (người chơi đánh), `EnemyAttack` (địch đánh), `PlayHitFeedback` (bị thương), `StartSpecialMove` (đặc biệt).
- [x] Nền sân khấu: `StageBackground` (sprite + `groundY` theo pixel), nhân vật co theo chiều cao dải (~85%), bóng elip dưới chân. Nền theo màn/arc trong `LevelData`.

### 5. Layout theo concept (dựng qua Unity MCP)
- [x] Header: tên, danh hiệu, thanh HP/MP hai bên, huy hiệu VS, nút tạm dừng/cài đặt.
- [x] Sân khấu.
- [x] Hai hàng hỗ trợ "Hỗ trợ phe ta" / "Hỗ trợ địch": 3 thẻ + ô vũ khí mỗi bên.
- [x] Bàn cờ 7×5 khung rồng, thanh booster.
- [x] Bỏ `GameUILayoutBuilder` sau khi layout mới dựng xong. Layout dựng thẳng trong `Game.unity`; `UIKitApplier.ApplyToGameHud` không dùng cho HUD mới.
- [ ] Chữ mới qua `Localizes` (key `UI_BATTLE_SUPPORT_ALLY/ENEMY` đã dịch 5 ngôn ngữ); chỉ màn hình dọc (đã khóa Portrait): kiểm tra 720×1600, 1080×1920, 1080×2400.

### 6. Art (Antigravity, song song từ giai đoạn 1)
- [ ] 4 pose mỗi nhân vật theo `docs/ANTIGRAVITY_FIGHTER_POSES_DEMO_TASK.md`, ưu tiên theo thứ tự xuất hiện trong arc. Đã có: Đầu Bự (Tứ Cửu), Trần Hạo Nam. Còn 9 nhân vật × 4 pose chờ hạn mức ảnh: prompt ở `docs/AgyPending/Fighters/`, hẹn chạy lại 3:21 sáng 19/12.
- [ ] Nền sân khấu theo từng màn (góc máy chuẩn ở trên). Đã có `Stage_Level01`; 14 nền còn lại chờ hạn mức ảnh: prompt ở `docs/AgyPending/StageBackgrounds/`.
- [ ] Ảnh kiếm bay cho từng vũ khí.

### 7. Test và phát hành
- [ ] FTUE Level 1–5, Đấu tự do, chiêu đặc biệt hai bên, hồi chiêu vũ khí, save cũ có 4 thẻ và trang phục cấp cao.
- [ ] Chơi thử độ khó với +250 HP cố định (người chơi mới giờ mạnh hơn trước ở các màn đầu).
- [ ] Ghi chú phát hành + mô tả Google Play, backlog.

