# Task: dịch chữ cho tính năng Mana / thẻ Tăng Mana

Người giao: Claude Opus. Chỉ sửa 3 file JSON dưới đây. Không sửa `.cs`, `.asset`, scene, prefab.

## Bối cảnh
Trận đấu có thêm thanh mana. Ăn ô (người chơi) hoặc đánh (địch) sẽ tích mana, đầy thì tự tung chiêu đặc biệt (3 thanh kiếm). Có loại thẻ hỗ trợ mới **Tăng Mana**; thẻ Hân Hân đổi từ hồi máu sang loại này (+5 mana mỗi lần ăn ô).
Quy tắc tên theo thị trường: `docs/Localization/Content/NameConventions.md` (nếu có) và các bản dịch sẵn có trong cùng file JSON (Hân Hân = "Yan Yan", Đầu Bự = "Big Head", ...). Giữ nguyên placeholder `{0}`. Văn phong ngắn như các dòng `CARD_*` khác.

Định dạng dòng: `{"id":"...","vietnamese":"...","english":"...","chinese":"...","thai":"...","indonesian":"..."}` (chinese = tiếng Trung giản thể). Giữ nguyên thứ tự, định dạng mỗi dòng một object như file đang có, UTF-8 không BOM nếu file gốc không có BOM.

## 1. `Assets/Resources/MasterData/Content/Common.json` — thêm 4 dòng (đặt cạnh nhóm `CARD_STAT_*`, `CARD_EFFECT_*`, `CARD_TYPE_*`, `CARD_SKILL_*` tương ứng)
| id | vietnamese |
|---|---|
| `CARD_STAT_MANA` | `+{0} Mana/lượt` |
| `CARD_EFFECT_MANA` | `Tăng thêm {0} mana mỗi lần ăn ô` |
| `CARD_TYPE_MANA` | `MANA` |
| `CARD_SKILL_MANA` | `Khi ra trận, mỗi lần bạn ăn ô được cộng thêm {0} mana. Đầy mana sẽ tự tung chiêu đặc biệt.` |

## 2. `Assets/Resources/MasterData/Content/Characters.json` — sửa 2 dòng có sẵn (thay cả 5 cột)
| id | vietnamese mới |
|---|---|
| `CHAR_TM_HAN_HAN_DESC` | `Cô gái hộp đêm tinh ý, tiếp sức để anh em sớm tung đòn quyết định.` |
| `CHAR_TM_HAN_HAN_SKILL` | `Khi xuất trận, mỗi lần bạn ăn ô Hân Hân tiếp thêm 5 mana, giúp bạn sớm tung chiêu đặc biệt.` |

## 3. `Assets/Resources/MasterData/Content/Items.json` — thêm 1 dòng cạnh các `CARD_THEME_*`
| id | vietnamese |
|---|---|
| `CARD_THEME_CARDTHEME_MANA_LABEL` | `MANA` (nhãn ngắn trên thẻ, giống `ATK`/`DEF`/`HEAL`) |

## 4. CSV nguồn
Cập nhật các dòng tương ứng trong `docs/Localization/Content/Common.csv`, `Characters.csv`, `Items.csv` (cột `id, context, status, vietnamese, english, chinese, thai, indonesian`; `status` để trống) cho khớp JSON.

## Kiểm tra
Mỗi file JSON phải parse được (chạy `python -c "import json;json.load(open(r'<path>',encoding='utf-8-sig'))"`). Không có key trùng.

## Báo lại
Liệt kê dòng đã thêm/sửa với bản dịch English. Không commit.
