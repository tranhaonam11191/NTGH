# Vũ khí = slot hỗ trợ có hồi chiêu (1.7.0)

## Luật
- Vũ khí không cầm trên tay nhân vật và **không cộng Công** (`WeaponBonusAttack` chỉ còn là dữ liệu cũ, không tính vào `GetPower`).
- Slot vũ khí tự nạp theo **giây** (chỉ chạy khi bàn không bị chặn: không special move, không hội thoại/popup, chưa hết trận). Đầy thì phóng một loạt hình của chính vũ khí đó từ slot sang đối thủ, rồi nạp lại từ đầu.
- Mỗi kiếm gây `ApplyDefense(SpecialSwordDamage(Công, WeaponDamageMultiplier), Thủ đối thủ)`.
- Special move (mana) không còn bắn kiếm, xem `Mana.md`.

## Dữ liệu (`SelectableItemEntry` trong `ItemCatalogSO`)
| Field | Ý nghĩa | Mặc định (khi asset = 0) |
|---|---|---|
| `m_weaponSwordCount` | Số kiếm mỗi đợt | 3 (MaLoan 5) |
| `m_weaponDamageMultiplier` | Hệ số × Công mỗi kiếm | 0.6 (MaLoan 0.7) |
| `m_weaponCooldownSeconds` | Hồi chiêu (giây) | 8 (MaLoan 12) |
| `m_weaponTipAngle` | Hướng mũi vũ khí trong ảnh (độ: 0 = phải, 45 = chéo lên phải, 90 = lên) | 45 |

Katana: 3 kiếm ×0.6 / 8s. MaLoan: 5 kiếm ×0.7 / 12s. Fallback theo id chỉ dùng khi asset chưa có giá trị. Địch lấy qua `CharacterData.equippedWeaponId`. `BattleLoadout` có `WeaponSwordCount`, `WeaponDamageMultiplier`, `WeaponCooldownSeconds`.

## Hiệu ứng tấn công
Dùng chung particle effect của đòn match 3 (`GameController.m_effAttack`, prefab `2D_BoostAttack_01`): cùng sao, quầng sáng, đường bay. Chỉ hai lớp hình kiếm (gốc và `Sword`) được thay bằng ảnh vũ khí qua `GameController.SetSwordSprite` (Texture Sheet Animation, chế độ Sprites).

### Thêm vũ khí mới
1. Import ảnh vũ khí (Sprite, nền trong suốt) vào `Assets/Project/Textures/UI/Weapons/`.
2. Thêm một dòng vào `ItemCatalog_Weapon`: id, tên, ảnh (`m_previewSprite`), giá, số lượng, hệ số, hồi chiêu và `m_weaponTipAngle`.
3. Địch dùng vũ khí này: điền id vào `CharacterData.equippedWeaponId`.

Không cần sửa code.

## Nối scene
- Ô vũ khí là icon nhỏ 64 px ngay dưới cụm thanh máu: `TopHud/WeaponSlot`, bên ta góc trái, địch góc phải. Phải nằm sau `Stage` trong `TopHud` để không bị nền che.
- Thêm `WeaponSlotView` (`NTGH.Battle`) cho mỗi bên: gán `m_icon`, `m_cooldownRing` (Image Filled Radial 360), tùy chọn `m_txtRemaining` (TMP, chỉ hiện số giây).
- Gán vào `GameController.m_playerWeaponSlot` / `m_enemyWeaponSlot`. Không gán = không có đợt kiếm vũ khí, game vẫn chạy.
- Vũ khí bay xuất phát từ vị trí slot, dùng `m_effAttack`, `m_specialSwordSpread`, `m_specialSwordStagger`.
- Sự kiện cho animation nhân vật: `GameController.SpecialImpact(bool isPlayer)`, `NormalAttackImpact(bool isPlayer)`.
