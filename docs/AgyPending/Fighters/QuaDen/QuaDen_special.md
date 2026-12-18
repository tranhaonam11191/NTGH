# QuaDen_special.png — Pending Image Prompt (Task A2)

- **Nhân vật:** Quạ Đen (`QuaDen`) — Màn 6, 7, 12
- **Tư thế:** `special`
- **Màu vệt khí đòn đặc biệt:** Tím đen ám khí (Dark Shadow Violet-Black)
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\QuaDen\QuaDen_special.png`

## Danh sách ảnh tham chiếu (đường dẫn tuyệt đối)
1. **[ƯU TIÊN SỐ 1 — dùng sau khi tạo xong `idle`]** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\QuaDen\QuaDen_idle.png` (khóa tuyệt đối mặt, tóc, trang phục, giày, nét vẽ và tỉ lệ của `QuaDen`)
2. **Ảnh tham chiếu nhận diện chính (đã copy vào thư mục này):** `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\Fighters\QuaDen\QuaDen.png` (gốc: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Characters\QuaDen.png`)
3. **Ảnh tham chiếu phụ:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\qua_den_dac_y.png`
4. **Ảnh tham chiếu phụ:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\UI\Avatars\QuaDenAvatar.png`
5. **Mẫu phong cách, nét vẽ & tư thế đã duyệt (`DauBu`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\db_special.png`
6. **Mẫu phong cách đối chiếu (`TranHaoNam`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\thn_special.png`

## Quy cách canvas (bắt buộc)
- **Kích thước:** `1024 x 1024` px, PNG **RGBA** (nền trong suốt thật, 4 góc `alpha = 0`, không checkerboard, không nền đen/trắng, không chữ, không khung, không bóng đổ dưới đất).
- **Hướng quay:** Quay mặt sang **PHẢI** màn hình (góc nghiêng 3/4, ngực hơi hướng ra người xem). Code sẽ lật ngang khi đặt bên phải sàn đấu.
- **Tỉ lệ & căn chân:** Toàn thân từ đầu tới đế giày. Đế giày thấp nhất chạm đúng **`y = 990` px**. Trọng tâm thân người ở khoảng **`x = 420–512`**. Ở tư thế `idle`, đỉnh đầu khoảng **`y = 120`** (riêng nhân vật nữ `ThapTamMuoi` có thể thanh thoát hơn nhẹ ở khoảng `y = 145–155`, vẫn giữ đế giày `y = 990`). Cả 4 tư thế của cùng một nhân vật phải giữ **cùng một tỉ lệ người** (không zoom to/nhỏ).
- **Biên an toàn:** Tay/chân và vệt khí ở `attack`/`special` được vươn sang nửa phải canvas nhưng **không chạm mép ảnh** (chừa lề >= 10 px).
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\QuaDen\QuaDen_special.png` (KHÔNG tạo file `.meta`).
- **Quy trình gợi ý:** Tạo `<Id>_idle.png` trước và kiểm tra căn chân `y = 990`, sau đó dùng chính `<Id>_idle.png` làm ảnh tham chiếu chính (image-to-image) khi tạo `attack`, `special`, `hurt` để khóa tuyệt đối khuôn mặt, tóc, trang phục, giày và tỉ lệ. Có thể dùng script hậu kỳ tách nền + căn trục `y = 990` sau khi sinh trên nền trắng phẳng `#FFFFFF`.

## Prompt đầy đủ (English)

```text
Create a 1024x1024 2D street-fighting game character sprite of QuaDen (Quạ Đen) — SPECIAL pose.

STRICT CONSISTENCY LOCK: Keep the EXACT same face, hairstyle, default outfit, colors, accessories, shoes, body proportions, line weight, and character scale as QuaDen_idle.png. Do NOT change outfit pieces or zoom in/out.

CHARACTER IDENTITY & DEFAULT OUTFIT:
Imposing, ruggedly muscular, sinister Dong Anh triad boss ('Qua Den' / Crow), exact likeness from QuaDen.png and qua_den_dac_y.png: black wavy long mullet-mohawk hair with shaved temples and a black skull tattoo on the shaved side temple, sharp menacing arched eyebrows, cruel sneering expression, and signature four small black dot tattoos in a diamond pattern under his eye (NO cigarette during combat). Default outfit: unzipped black leather bomber jacket with a thick fluffy light-grey/white fur collar over a fitted dark charcoal-grey t-shirt, thick gold chain necklace, chunky gold signet ring on hand, black belt with silver buckle, dark slate-charcoal jeans, and heavy black leather biker boots.

POSE & EXPRESSION (SPECIAL):
Full-body 2D fighting game special attack pose, facing RIGHT (3/4 view). Monstrous twisted dark-triad uppercut-smash / crushing right-hand strike lunging powerfully toward the RIGHT, long black mullet and fur-collar leather jacket whipping wildly, mouth open in a savage manic roar. Surging violently around his punching fist and arm: sinister dark shadow-violet and black-magenta feather-like energy wisps and jagged dark aura (#E040FB bright neon violet edges, #6A1B9A deep purple body, #140024 dark shadow core and crisp black-purple ink outline), cleanly inside canvas bounds.

ART STYLE & FRAMING:
- Match the approved Hong Kong street manhua / fighting manga style of db_special.png and thn_special.png EXACTLY: bold clean black ink outlines, flat cel-shaded colors with crisp hard shadows, vibrant clean coloring, gritty street-comic musculature and cloth folds.
- Full-body head-to-toe shot facing RIGHT (3/4 view toward right edge). Feet planted on a flat invisible horizontal ground line at y = 990 px on a 1024x1024 canvas; torso center of mass horizontally around x = 420–512 px; leave generous clean margin around all edges (no cropped hair, hands, shoes, or energy effects).
- Pure transparent background (RGBA, alpha = 0 at all corners) — or if generated on solid flat pure white (#FFFFFF) before cutout, include ZERO cast floor shadow, ZERO drop shadow, ZERO text, ZERO frame, ZERO background elements.
```
