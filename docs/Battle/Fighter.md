# Fighter 2D và nền sân khấu (1.7.0)

Code: `Assets/Project/Scenes/Scripts/Battle/` (`FighterView`, `FighterFx`, `FighterPoseSet`, `StageView`), shader `NTGH/BattleUIFlash`.

## Pose nhân vật
- 4 ảnh PNG mỗi nhân vật: `idle`, `attack`, `special`, `hurt`. Thêm `attack2` (không bắt buộc) cho đòn riêng.
- 1024 x 1024, nền trong suốt, nhân vật **quay sang phải**, **chân ở y = 990** (tính từ trên). Bên trái trong game được lật gương tự động.
- Thư mục: `Assets/Project/Textures/Fighters/<baseId>/<baseId>_{idle,attack,special,hurt,attack2}.png`.
- `baseId` = tên asset `CharacterData` bỏ hậu tố biến thể `_L\d+.*` (`ADung_L5_Boss` → `ADung`, `TuongChay_L2` → `TuongChay`).

## Dữ liệu trên `CharacterData` (header "Fighter (1.7.0)")
`m_fighterIdle`, `m_fighterAttack`, `m_fighterSpecial`, `m_fighterHurt`, `m_fighterAuraColor`, `m_fighterAttackDash`, `m_fighterSpecialDash` (px ở thang 1024, 0 = mặc định).
Property: `FighterPoses` (null nếu không có idle), `HasFighterArt`, `FighterAuraColor`, `FighterAttackDash`, `FighterSpecialDash`.
Đòn riêng: `m_fighterAttack2`, `m_fighterAttack2Move`, `m_fighterAttack2Dash` (0 = 220).

## Đòn riêng (attack2)
Mỗi lần đánh thường, `BattleStageController.PlayAttack` chọn ngẫu nhiên giữa đòn mặc định và đòn riêng (`m_signatureChance`, mặc định 0.5), cho cả hai bên. Không có ảnh `attack2` thì luôn dùng đòn mặc định. Chỉ là hình ảnh: sát thương vẫn tính một lần trong `GameController`, kể cả đòn nhiều nhịp.

| Nhân vật | Đòn riêng | `FighterMove` |
|---|---|---|
| Đầu Bự | Đấm liên hoàn (3 nhịp, xen kẽ ảnh `attack2` và `attack`) | `Combo` |
| Quạ Đen | Bay người đấm | `Leap` |
| Trần Hạo Nam | Đá bay | `Leap` |
| Hàn Tân | Đá vòng cầu | `Lunge` |
| Đại Phi | Đấm móc hất | `Rise` |
| Thập Tam Muội | Xoay người đá | `Spin` |
| Thái Tử | Lên gối bay | `Leap` |

Thêm đòn cho nhân vật khác: đặt ảnh `<baseId>_attack2.png`, chạy **NTGH > Battle > Assign Fighter Poses**, rồi chọn `m_fighterAttack2Move` bằng tay. Với đòn trên không, vẫn vẽ điểm thấp nhất ở y = 990; code tự nâng nhân vật lên.

## Fallback
1. Sprite của chính asset → 2. của `linkedCard` → 3. null (trận dùng ảnh thẻ/avatar).
- Chỉ có idle: attack/special/hurt giữ ảnh idle, hiệu ứng dựa vào tween + chớp trắng/hào quang (hurt có thêm nghiêng người).
- Dash = 0: `StageView` dùng 16% (đánh thường) và 24% (đặc biệt) bề ngang dải sân khấu.

## Menu công cụ (Editor)
- **NTGH > Battle > Assign Fighter Poses**: import sprite đúng chuẩn (Single, FullRect, không mipmap, alpha transparency, max 1024), gán vào `CharacterData` (không ghi đè bằng null), tự tính dash.
  Công thức: `dash = 600 − (idleFront − 512) − (strikeFront − 512) − 40`, kẹp [0, 500]. `front` = x điểm ảnh đục (alpha > 40) ngoài cùng bên phải; 600 = khoảng cách tâm hai võ sĩ ở bố cục mặc định (thang 1024), 40 = nắm đấm dừng cách mặt đối thủ 40 px.
  Đòn riêng: `dash = 600 − 60 − (strikeFront − 512)`, kẹp [160, 500], để đòn chạm tới ngực đối thủ.
- **NTGH > Battle > Assign Stage Backgrounds**: với mỗi `LevelXX` có `Assets/Project/Textures/StageBackgrounds/Stage_LevelXX.png`, import Sprite và gán `stageBackground` (`stageGroundY` = 0.15 nếu đang 0).
- Cả hai chạy lại an toàn, có Undo, in bảng tóm tắt ở Console.

## Nền sân khấu
`LevelData.stageBackground` + `stageGroundY` (0..1 từ đáy). Cột sheet `Levels`: `stageBackground`, `stageGroundY` (xem `NTGH_GoogleSheet_And_SO_Guide.md` mục 3.2).
`StageView.Setup(bg, groundY, left, right)` cắt nền kiểu "envelope" (căn đáy để luôn thấy đường chân), đặt chân hai võ sĩ lên đường chân, cao ~85% dải, kèm bóng elip dưới chân.

### Góc máy chuẩn
Mọi nền dùng chung một khung để nhân vật luôn đứng đúng mặt đất:

- PNG 1440 x 800, không trong suốt.
- Máy quay ngang tầm mắt (~1,5 m), ống kính ~35 mm, phối cảnh một điểm tụ, điểm tụ ở giữa (x = 720).
- Đường chân trời y = 300 (tính từ trên). Mặt đất phẳng từ khoảng y = 430 trở xuống.
- **Đường chân nhân vật y = 680** (`stageGroundY` = 0.15, tính từ đáy). Dải giữa rộng ~900 px quanh đường này để trống, đồ vật đặt hai bên.
- Phong cách như `Assets/Project/Scenes/Sprites/Bgr/Bgr_HongKong_Battle_Alley.jpg` (manhwa, nét mực, ánh neon). Bối cảnh, giờ trong ngày theo kịch bản từng màn.
- Ảnh: `Assets/Project/Textures/StageBackgrounds/Stage_LevelXX.png`.
