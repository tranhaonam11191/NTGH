# Task: cắt sprite thẻ đồng đội (đợt 1) từ concept UI final

Người giao: Claude Opus. Antigravity xuất **ảnh PNG sprite** cho Unity. Không sửa `.cs`, `.prefab`, `.unity`, `.asset`. **Không tạo file `.meta`** (Unity tự tạo). Không commit.

## Nguồn
Concept final: `docs/concepts/ui-redesign/` (`08_card_sheet.png`, `04_squad_popup.png`, `05_collection.png`, `06_card_detail.png`, `concept.md`, `index.html`). Dựng lại các lớp thẻ bằng chính CSS trong `index.html` rồi chụp ra PNG nền trong suốt (như cách đã xuất mockup), để sprite giống hệt concept.

## Ba hệ và mã màu
- `atk` = Tấn công, đỏ `#EB423D`
- `def` = Phòng thủ, xanh `#33B8F5`
- `heal` = Hồi máu, xanh lá `#2EE68A`

Viền kim loại đồng `#D6A856`.

## Sprite cần xuất (thư mục `Assets/Project/Textures/UI/Cards/`)
Tất cả là PNG RGBA, alpha sạch, không có chữ (chữ do TextMeshPro dựng). Mọi sprite dùng chung ở 3 cỡ thẻ: ô nhỏ 184×268, thẻ vừa 142×204, thẻ lớn 454×664 trên canvas 720.

| File | Kích thước | Mô tả | 9-slice border (L,R,T,B) |
|---|---|---|---|
| `card_frame_atk.png`, `card_frame_def.png`, `card_frame_heal.png` | 256×372 | Khung viền đồng dày, vát và ánh kim, có đường viền trong màu hệ, 4 góc đồng nhỏ. **Lòng khung trong suốt** để lộ ảnh nhân vật. | 36,36,36,36 |
| `card_bg_atk.png`, `card_bg_def.png`, `card_bg_heal.png` | 256×372 | Nền sau nhân vật: phố đêm HK mờ (bokeh) + halftone nhẹ theo màu hệ, tối dần về mép. Ảnh thường, không 9-slice. | — |
| `card_nameplate_atk.png`, `card_nameplate_def.png`, `card_nameplate_heal.png` | 256×72 | Dải tên ở đáy thẻ: gradient màu hệ, viền đồng mảnh trên cùng. | 24,24,0,0 |
| `card_badge_atk.png`, `card_badge_def.png`, `card_badge_heal.png` | 64×64 | Huy hiệu hệ: khung đồng bo góc, nền màu hệ, icon trắng (kiếm / khiên / chữ thập). | — |
| `card_foil_sheen.png` | 256×372 | Vệt sáng foil chéo nhẹ, trắng trong suốt (alpha thấp khoảng 15–25%), đặt trên ảnh nhân vật. | — |
| `card_stat_pill.png` | 128×40 | Pill chỉ số: nền tối viền trắng (để tint theo màu hệ trong Unity). | 20,20,0,0 |
| `card_back.png` | 256×372 | Mặt sau thẻ: ấn triện bang hội trên nền tối, viền đồng, không chữ. | — |
| `card_deployed_tag.png` | 112×36 | Nhãn "RA TRẬN" **không chữ**: nền ngọc `#2EE6B8` viền tối (chữ dựng bằng TMP). | 16,16,0,0 |
| `card_unowned_frame.png` | 256×372 | Khung xám cho thẻ chưa có (không màu hệ). | 36,36,36,36 |

## Kiểm tra
- Ghép thử một thẻ mỗi hệ từ các lớp (bg → ảnh nhân vật thật trong `Assets/Project/Textures/Characters/` → foil → frame → nameplate → badge) và xuất ảnh đối chiếu `docs/concepts/ui-redesign/sprites_preview.png`. Ảnh này phải giống thẻ trong `08_card_sheet.png`.
- Kiểm tra 9-slice: kéo khung ra 184×268 và 454×664 trong ảnh preview mà góc không méo.

## Báo lại
Liệt kê file đã tạo, kích thước, border 9-slice thực tế và chỗ nào khác concept.
