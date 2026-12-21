# Vũ khí = vật phẩm chỉ số (1.7.0)

## Luật
- Vũ khí **không tự tấn công** và không cầm trên tay nhân vật.
- **Tăng damage:** `WeaponBonusAttack` (`m_statValue` của vũ khí, hoặc `CharacterData.weaponBonusAttack` của địch) được cộng vào Công (`BattleLoadout.GetPower`) cho cả player và địch.
- **Địch cầm vũ khí đánh chậm hơn:** khoảng cách giữa 2 đòn của địch = `LevelData.EnemyAttackInterval` + `WeaponAttackIntervalBonus` của vũ khí (`GameController.EnemyAttackInterval`). Không áp dụng cho player (player đánh bằng match 3).
- **Hiệu ứng player:** khi match 3 (và booster), kiếm bay từ các ô match lên địch mang **hình vũ khí đang dùng** (`PlayerHitEnemy` → `LaunchAttackEffect` với `WeaponIcon`, `WeaponTipAngle`). Không có vũ khí thì là kiếm mặc định.
- **Hiệu ứng địch:** kiếm bay từ avatar địch sang player cũng mang **hình vũ khí của địch** (`EnemyAttack`); địch không có vũ khí thì là kiếm mặc định.
- **Chiêu đặc biệt (mana):** loạt kiếm của chiêu cũng mang hình vũ khí người ra chiêu đang cầm, xem `Mana.md`.

## Dữ liệu (`SelectableItemEntry` trong `ItemCatalogSO`)
| Field | Ý nghĩa | Mặc định (khi asset = 0) |
|---|---|---|
| `m_statValue` | +Công | Katana 3, MaLoan 5, còn lại giá/120 |
| `m_weaponAttackIntervalBonus` | Giây cộng thêm vào nhịp đánh của địch cầm vũ khí này | Katana 1, MaLoan 2, còn lại 1 |
| `m_weaponTipAngle` | Hướng mũi vũ khí trong ảnh (độ: 0 = phải, 45 = chéo lên phải, 90 = lên) | 45 |

Địch lấy vũ khí qua `CharacterData.equippedWeaponId`. Các field cũ `m_weaponSwordCount`, `m_weaponDamageMultiplier`, `m_weaponCooldownSeconds` đã bỏ.

## Hiệu ứng tấn công
Dùng chung particle effect của đòn match 3 (`GameController.m_effAttack`, prefab `2D_BoostAttack_01`). Ở đòn thường của cả hai bên, hai lớp hình kiếm (gốc và `Sword`) được thay bằng ảnh vũ khí qua `GameController.SetSwordSprite` (Texture Sheet Animation, chế độ Sprites), xoay theo `m_weaponTipAngle`.

### Thêm vũ khí mới
1. Import ảnh vũ khí (Sprite, nền trong suốt) vào `Assets/Project/Textures/UI/Weapons/`.
2. Thêm một dòng vào `ItemCatalog_Weapon`: id, tên, ảnh (`m_previewSprite`), giá, `m_statValue`, `m_weaponAttackIntervalBonus` và `m_weaponTipAngle`.
3. Địch dùng vũ khí này: điền id vào `CharacterData.equippedWeaponId`.

Không cần sửa code.

## Nối scene
- Ô vũ khí là icon nhỏ ngay dưới cụm thanh máu (`TopHud/WeaponSlot`), chỉ hiện ảnh vũ khí, không còn vòng hồi chiêu. Gán vào `GameController.m_playerWeaponSlot` / `m_enemyWeaponSlot`; không có vũ khí thì ô ẩn.
- Sự kiện cho animation nhân vật: `GameController.SpecialImpact(bool isPlayer)`, `NormalAttackImpact(bool isPlayer)`.
