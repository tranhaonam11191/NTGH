# ThaiTu_special.png — Pending Image Prompt (Task A2)

- **Nhân vật:** Thái Tử (`ThaiTu`) — Màn 7 (người chơi), 14
- **Tư thế:** `special`
- **Màu vệt khí đòn đặc biệt:** Vàng kim rực sáng (Radiant Imperial Gold-White)
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\ThaiTu\ThaiTu_special.png`

## Danh sách ảnh tham chiếu (đường dẫn tuyệt đối)
1. **[ƯU TIÊN SỐ 1 — dùng sau khi tạo xong `idle`]** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\ThaiTu\ThaiTu_idle.png` (khóa tuyệt đối mặt, tóc, trang phục, giày, nét vẽ và tỉ lệ của `ThaiTu`)
2. **Ảnh tham chiếu nhận diện chính (đã copy vào thư mục này):** `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\Fighters\ThaiTu\ThaiTu.png` (gốc: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Characters\ThaiTu.png`)
3. **Ảnh tham chiếu phụ:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\thai_tu_huan_luyen.png`
4. **Ảnh tham chiếu phụ:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\UI\Avatars\ThaiTu.png`
5. **Ảnh tham chiếu phụ:** `D:\NTGH\Image\ThaiTu.jpg`
6. **Mẫu phong cách, nét vẽ & tư thế đã duyệt (`DauBu`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\db_special.png`
7. **Mẫu phong cách đối chiếu (`TranHaoNam`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\thn_special.png`

## Quy cách canvas (bắt buộc)
- **Kích thước:** `1024 x 1024` px, PNG **RGBA** (nền trong suốt thật, 4 góc `alpha = 0`, không checkerboard, không nền đen/trắng, không chữ, không khung, không bóng đổ dưới đất).
- **Hướng quay:** Quay mặt sang **PHẢI** màn hình (góc nghiêng 3/4, ngực hơi hướng ra người xem). Code sẽ lật ngang khi đặt bên phải sàn đấu.
- **Tỉ lệ & căn chân:** Toàn thân từ đầu tới đế giày. Đế giày thấp nhất chạm đúng **`y = 990` px**. Trọng tâm thân người ở khoảng **`x = 420–512`**. Ở tư thế `idle`, đỉnh đầu khoảng **`y = 120`** (riêng nhân vật nữ `ThapTamMuoi` có thể thanh thoát hơn nhẹ ở khoảng `y = 145–155`, vẫn giữ đế giày `y = 990`). Cả 4 tư thế của cùng một nhân vật phải giữ **cùng một tỉ lệ người** (không zoom to/nhỏ).
- **Biên an toàn:** Tay/chân và vệt khí ở `attack`/`special` được vươn sang nửa phải canvas nhưng **không chạm mép ảnh** (chừa lề >= 10 px).
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\ThaiTu\ThaiTu_special.png` (KHÔNG tạo file `.meta`).
- **Quy trình gợi ý:** Tạo `<Id>_idle.png` trước và kiểm tra căn chân `y = 990`, sau đó dùng chính `<Id>_idle.png` làm ảnh tham chiếu chính (image-to-image) khi tạo `attack`, `special`, `hurt` để khóa tuyệt đối khuôn mặt, tóc, trang phục, giày và tỉ lệ. Có thể dùng script hậu kỳ tách nền + căn trục `y = 990` sau khi sinh trên nền trắng phẳng `#FFFFFF`.

## Prompt đầy đủ (English)

```text
Create a 1024x1024 2D street-fighting game character sprite of ThaiTu (Thái Tử) — SPECIAL pose.

STRICT CONSISTENCY LOCK: Keep the EXACT same face, hairstyle, default outfit, colors, accessories, shoes, body proportions, line weight, and character scale as ThaiTu_idle.png. Do NOT change outfit pieces or zoom in/out.

CHARACTER IDENTITY & DEFAULT OUTFIT:
Hong Hung's #1 martial arts master ('Thai Tu' / War God), lean-muscular disciplined fighter, exact likeness from ThaiTu.png: short spiky swept-back black hair, sharp thick eyebrows, intense stoic handsome face with a thin diagonal scar on his left cheek. Default outfit: unzipped maroon/dark reddish-brown bomber jacket with ribbed collar and cuffs pushed up slightly on forearms over a fitted black crew-neck t-shirt, thin gold chain necklace, white cloth Muay Thai/boxing hand wraps tightly wound around both fists, wrists, and lower forearms, black leather belt, dark charcoal-brown cargo pants with side pockets, and rugged black leather combat boots.

POSE & EXPRESSION (SPECIAL):
Full-body 2D fighting game special attack pose, facing RIGHT (3/4 view). Legendary full-power martial-arts lunging blazing right-fist strike surging explosively toward the RIGHT, maroon bomber jacket flaring open behind him, intense battle roar. Bursting dynamically around his white-wrapped fist and forearm: radiant imperial gold and blinding white-gold martial-arts ki shockwave vortex and blazing arcs (#FFF9C4 luminous white-gold core, #FFB300 rich imperial gold body, #7A4600 crisp dark bronze-gold ink outline), fully inside canvas margins.

ART STYLE & FRAMING:
- Match the approved Hong Kong street manhua / fighting manga style of db_special.png and thn_special.png EXACTLY: bold clean black ink outlines, flat cel-shaded colors with crisp hard shadows, vibrant clean coloring, gritty street-comic musculature and cloth folds.
- Full-body head-to-toe shot facing RIGHT (3/4 view toward right edge). Feet planted on a flat invisible horizontal ground line at y = 990 px on a 1024x1024 canvas; torso center of mass horizontally around x = 420–512 px; leave generous clean margin around all edges (no cropped hair, hands, shoes, or energy effects).
- Pure transparent background (RGBA, alpha = 0 at all corners) — or if generated on solid flat pure white (#FFFFFF) before cutout, include ZERO cast floor shadow, ZERO drop shadow, ZERO text, ZERO frame, ZERO background elements.
```
