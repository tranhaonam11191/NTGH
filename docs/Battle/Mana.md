# Mana và chiêu đặc biệt

## Luật
- Hai bên đều có mana từ 0 đến `BattleBalance.MaxMana` (100).
- Người chơi được `ManaPerMatch` (20) mỗi lần ăn ô (`GameController.AttackWithMatch`). Booster không cho mana.
- Địch được `ManaPerEnemyAttack` (20) mỗi đòn đánh (`GameController.EnemyAttack`).
- Thẻ **Tăng Mana** (`TeammateCardType.ManaBoost` = 4) cộng thêm `EffectValue` mỗi lần tích, tính cho cả hai bên. Hân Hân: +5 mỗi lần, nên đầy sau 4 lần thay vì 5.
- Khi đầy, chiêu tự kích hoạt lúc bàn cờ không bị chặn (thoại, popup). Người chơi được ưu tiên trước; nếu cả hai cùng đầy, bên kia chờ chiêu đầu chạy xong. Trong lúc cut-in chạy, `BlocksBoard` chặn bàn cờ và dừng đồng hồ đánh của địch.
- Khi cut-in chạm đỉnh, chiêu phóng `SpecialSwordCount` kiếm bay từ avatar người ra chiêu sang đối thủ (cách nhau `m_specialSwordSpread`, lệch giờ `m_specialSwordStagger`). Mỗi kiếm mang **hình vũ khí người ra chiêu đang cầm** (không có vũ khí thì kiếm mặc định) và gây `ApplyDefense(SpecialSwordDamage(Công, hệ số), Thủ đối thủ)` khi trúng; tổng = số kiếm × mức đó. `GameController.SpecialImpact(bool isPlayer)` được bắn lúc cut-in chạm đỉnh.

## Dữ liệu trên `CharacterData` (mục "Special Move (Mana)")
| Field | Ý nghĩa | 0 / trống |
|---|---|---|
| `m_specialSwordCount` | Số kiếm | Lấy theo `linkedCard`, nếu không có thì 3 |
| `m_specialDamageMultiplier` | Hệ số × Công mỗi kiếm | Lấy theo `linkedCard`, nếu không có thì 1 |
| `m_specialMoveArt` | Ảnh nhân vật tung chiêu (PNG nền trong suốt) | Lấy theo `linkedCard`, rồi avatar thẻ, cuối cùng là avatar đang hiện trong trận |

Đang đặt: Quạ Đen 5 kiếm ×1.2, Trần Hạo Nam 5 ×1.2, Thái Tử 5 ×1.3 (`ThaiTu_L14` kế thừa), Hàn Tân 4 ×1.2. Đầu Bự có ảnh `Assets/Project/Textures/SpecialMove/special_dau_bu.png`.

Thêm ảnh chiêu cho nhân vật khác: tạo PNG 1024x1024 cùng phong cách (brief mẫu `docs/ANTIGRAVITY_SPECIAL_MOVE_ART_TASK.md`), import dạng Sprite, kéo vào `m_specialMoveArt`.

## Scene `Game`
- Thanh mana: `ManaBarView` trên `Body/<Player|Enemy>Panel/RightColumn/ManaRow/ManaBar`, gán vào `CharacterOnGame.m_manaBar`.
- Cut-in: `Canvas/SpecialMoveCutIn` (`SpecialMoveCutInView`) có `Canvas` riêng, override sorting order 5, để nằm trên ngọc của bàn cờ. Nền: `special_bg_player.png` / `special_bg_enemy.png`. Gán vào `GameController.m_specialCutIn`.
- Renderer của hiệu ứng kiếm `m_effAttack` có sorting order 10, để kiếm bay hiện trên banner.
