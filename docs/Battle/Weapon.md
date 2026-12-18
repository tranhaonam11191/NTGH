# Vũ khí = slot hỗ trợ có hồi chiêu (1.7.0)

## Luật
- Vũ khí không cầm trên tay nhân vật và **không cộng Công** (`WeaponBonusAttack` chỉ còn là dữ liệu cũ, không tính vào `GetPower`).
- Slot vũ khí tự nạp theo **giây** (chỉ chạy khi bàn không bị chặn: không special move, không hội thoại/popup, chưa hết trận). Đầy thì bắn một loạt kiếm bay từ slot sang đối thủ rồi nạp lại từ đầu.
- Mỗi kiếm gây `ApplyDefense(SpecialSwordDamage(Công, WeaponDamageMultiplier), Thủ đối thủ)`.
- Special move (mana) không còn bắn kiếm, xem `Mana.md`.

## Dữ liệu (`SelectableItemEntry` trong `ItemCatalogSO`)
| Field | Ý nghĩa | Mặc định (khi asset = 0) |
|---|---|---|
| `m_weaponSwordCount` | Số kiếm mỗi đợt | 3 (MaLoan 5) |
| `m_weaponDamageMultiplier` | Hệ số × Công mỗi kiếm | 0.6 (MaLoan 0.7) |
| `m_weaponCooldownSeconds` | Hồi chiêu (giây) | 8 (MaLoan 12) |

Katana: 3 kiếm ×0.6 / 8s. MaLoan: 5 kiếm ×0.7 / 12s. Fallback theo id chỉ dùng khi asset chưa có giá trị. Địch lấy qua `CharacterData.equippedWeaponId`. `BattleLoadout` có `WeaponSwordCount`, `WeaponDamageMultiplier`, `WeaponCooldownSeconds`.

## Nối scene
- Thêm `WeaponSlotView` (`NTGH.Battle`) cho mỗi bên: gán `m_icon`, `m_cooldownRing` (Image Filled Radial 360), tùy chọn `m_txtRemaining` (TMP, chỉ hiện số giây).
- Gán vào `GameController.m_playerWeaponSlot` / `m_enemyWeaponSlot`. Không gán = không có đợt kiếm vũ khí, game vẫn chạy.
- Kiếm bay xuất phát từ vị trí slot (RectTransform), dùng `m_effAttack`, `m_specialSwordSpread`, `m_specialSwordStagger`.
- Sự kiện cho animation nhân vật: `GameController.SpecialImpact(bool isPlayer)`, `NormalAttackImpact(bool isPlayer)`.
