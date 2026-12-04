# Task: cắt sprite UI Kit (đợt 2) từ concept UI final

Người giao: Claude Opus. Antigravity xuất **ảnh PNG sprite** cho Unity. Không sửa `.cs`, `.prefab`, `.unity`, `.asset`. **Không tạo file `.meta`**. Không commit. **Không ghi đè file đã có** trong thư mục đích (các sprite `ui_neon_*`, `icon_neon_*` cũ vẫn đang được dùng).

## Nguồn
Concept final: `docs/concepts/ui-redesign/` (`09_ui_kit.png`, `01_home_full.png`, `03_item_select_weapon.png`, `07_system_popups.png`, `concept.md` mục 2 và 5.3, `index.html`). Dựng lại bằng chính CSS trong `index.html` rồi chụp ra PNG nền trong suốt (giống cách đã làm sprite thẻ ở đợt 1, xem `docs/ANTIGRAVITY_CARD_SPRITES_TASK.md`), để sprite giống hệt concept.

Góc rồng **không cắt mới**: popup dùng lại `Assets/Project/Textures/UI/Battle/dragon_corner_{tl,tr,bl,br}.png`.

## Bảng màu
Sơn mài `#141A21` (sâu `#0B0F14`, sáng `#1C242E`) · đồng giả cổ `#D6A856` (sáng `#F7E4A6`, tối `#5C3F14`) · đỏ chu sa `#B81D24` (sáng `#E6323B`) · ngọc `#2EE6B8` (nút `#15A37E`) · hổ phách `#F5A623` · tím QC `#8A42F5` · xám đá `#3A4654` (viền `#8D7444`).

## Quy tắc chung
- PNG RGBA, alpha sạch, **không có chữ** (chữ do TextMeshPro dựng).
- Sprite 9-slice: 4 cạnh thẳng phải kéo giãn liền mạch (gradient vuông góc với cạnh), chi tiết góc nằm gọn trong vùng border.
- Nút có màu nướng sẵn (không tint từ trắng). Bản `pressed` tối hơn ~12%, bóng đáy mỏng hơn, mặt nút lún 2–3 px.

## Sprite cần xuất (thư mục `Assets/Project/Textures/UI/Common/`)
| File | Kích thước | Mô tả | 9-slice (L,R,T,B) |
|---|---|---|---|
| `ui_panel_lacquer_bronze.png` | 256×256 | Khung popup: lòng sơn mài tối + viền đồng vát cạnh + chỉ ngọc mờ bên trong | 44,44,44,44 |
| `ui_header_lightbox_jade.png`, `ui_header_lightbox_amber.png`, `ui_header_lightbox_red.png` | 560×104 | Biển tiêu đề hộp đèn kính tối viền neon (màu tương ứng) trên giá đồng | 64,64,28,28 |
| `btn_cta_red_normal.png`, `btn_cta_red_pressed.png` | 256×96 | Nút CTA đỏ chu sa viền đồng | 32,32,24,28 |
| `btn_confirm_jade_normal.png`, `btn_confirm_jade_pressed.png` | 256×96 | Nút xác nhận ngọc | 32,32,24,28 |
| `btn_buy_amber_normal.png`, `btn_buy_amber_pressed.png` | 256×96 | Nút mua hổ phách | 32,32,24,28 |
| `btn_ad_violet_normal.png`, `btn_ad_violet_pressed.png` | 256×96 | Nút xem QC tím | 32,32,24,28 |
| `btn_neutral_slate_normal.png`, `btn_neutral_slate_pressed.png` | 256×96 | Nút trung tính xám đá | 32,32,24,28 |
| `ui_feature_frame_bronze.png` | 128×128 | Khung vuông nút tính năng Home: lòng sơn mài, viền đồng dày, góc đồng | 28,28,28,28 |
| `ui_corner_mini.png` | 32×32 | Góc đồng nhỏ (góc trên trái; Unity xoay cho 3 góc kia) cho nút CHƠI | — |
| `ui_stage_ribbon.png` | 320×48 | Dải băng tên màn trên nút CHƠI | 24,24,12,12 |
| `ui_hud_pill.png` | 192×74 | Pill HUD (tim, tiền) | 38,38,20,20 |
| `btn_circle_close.png` | 96×96 | Nút tròn đỏ viền đồng có dấu X kem | — |
| `btn_circle_plus_jade.png`, `btn_circle_plus_amber.png` | 96×96 | Nút tròn + (ngọc / hổ phách) | — |
| `btn_circle_minus_red.png` | 96×96 | Nút tròn − đỏ (gỡ thẻ) | — |
| `icon_feat_settings.png` | 128×128 | Bánh răng `#F0CE78` | — |
| `icon_feat_event.png` | 128×128 | Lịch + ngọn lửa `#FF5B4D` | — |
| `icon_feat_collection.png` | 128×128 | 3 lá bài xòe quạt `#38BDF8` | — |
| `icon_feat_squad.png` | 128×128 | Nhóm 3 anh em `#2EE6B8` | — |
| `icon_feat_outfit.png` | 128×128 | Áo khoác `#E46BFF` | — |
| `icon_feat_weapon.png` | 128×128 | Song đao bắt chéo `#FF7A3D` | — |
| `icon_feat_house.png` | 128×128 | Mặt tiền cửa cuốn `#F5B942` + mũi tên lên `#2EE6B8` | — |
| `icon_cash_bill.png` | 128×128 | Tờ tiền giấy xanh-vàng (thay đồng xu) | — |
| `icon_heart_crystal.png` | 128×128 | Tim pha lê đỏ | — |
| `icon_badge_dot.png` | 64×64 | Chấm đỏ thông báo viền kem | — |
| `icon_close.png`, `icon_plus.png`, `icon_ad.png`, `icon_check.png`, `icon_lock.png` | 128×128 | Icon kem/trắng nét dày (X, +, máy quay video, dấu tích, ổ khoá) | — |
| `ui_slider_track.png`, `ui_slider_fill.png` | 160×28 | Rãnh slider tối viền đồng / phần đầy ngọc | 14,14,8,8 |
| `ui_slider_knob.png` | 64×64 | Núm kéo đồng | — |
| `ui_toggle_on.png`, `ui_toggle_off.png` | 128×56 | Công tắc: ngọc (bật) / xám đá (tắt), không có núm | — |
| `ui_toggle_knob.png` | 64×64 | Núm công tắc đồng tròn | — |

Các icon tính năng phải nhìn rõ ở 94×94 trên khung `ui_feature_frame_bronze` (nền tối), có viền tối mảnh để tách nền.

## Kiểm tra
Xuất ảnh đối chiếu `docs/concepts/ui-redesign/ui_kit_preview.png`: mọi sprite trên nền checkerboard, cộng bản ghép thử một popup 600×700 (panel kéo 9-slice + 4 góc rồng Battle + biển tiêu đề + 2 nút) và cột nút Home (khung + icon). Ảnh phải giống `09_ui_kit.png`.

## Báo lại
Liệt kê file đã tạo, kích thước, border 9-slice thực tế và chỗ nào khác concept.
