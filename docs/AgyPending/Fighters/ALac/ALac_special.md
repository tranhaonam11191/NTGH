# ALac_special.png — Pending Image Prompt (Task A2)

- **Nhân vật:** A Lạc (`ALac`) — Màn 4
- **Tư thế:** `special`
- **Màu vệt khí đòn đặc biệt:** Đỏ thẫm / Đỏ máu (Deep Blood Crimson)
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\ALac\ALac_special.png`

## Danh sách ảnh tham chiếu (đường dẫn tuyệt đối)
1. **[ƯU TIÊN SỐ 1 — dùng sau khi tạo xong `idle`]** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\ALac\ALac_idle.png` (khóa tuyệt đối mặt, tóc, trang phục, giày, nét vẽ và tỉ lệ của `ALac`)
2. **Ảnh tham chiếu nhận diện chính (đã copy vào thư mục này):** `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\Fighters\ALac\a_lac_l02_canh_cua.png` (gốc: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\a_lac_l02_canh_cua.png`)
3. **Mẫu phong cách, nét vẽ & tư thế đã duyệt (`DauBu`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\db_special.png`
4. **Mẫu phong cách đối chiếu (`TranHaoNam`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\thn_special.png`

## Quy cách canvas (bắt buộc)
- **Kích thước:** `1024 x 1024` px, PNG **RGBA** (nền trong suốt thật, 4 góc `alpha = 0`, không checkerboard, không nền đen/trắng, không chữ, không khung, không bóng đổ dưới đất).
- **Hướng quay:** Quay mặt sang **PHẢI** màn hình (góc nghiêng 3/4, ngực hơi hướng ra người xem). Code sẽ lật ngang khi đặt bên phải sàn đấu.
- **Tỉ lệ & căn chân:** Toàn thân từ đầu tới đế giày. Đế giày thấp nhất chạm đúng **`y = 990` px**. Trọng tâm thân người ở khoảng **`x = 420–512`**. Ở tư thế `idle`, đỉnh đầu khoảng **`y = 120`** (riêng nhân vật nữ `ThapTamMuoi` có thể thanh thoát hơn nhẹ ở khoảng `y = 145–155`, vẫn giữ đế giày `y = 990`). Cả 4 tư thế của cùng một nhân vật phải giữ **cùng một tỉ lệ người** (không zoom to/nhỏ).
- **Biên an toàn:** Tay/chân và vệt khí ở `attack`/`special` được vươn sang nửa phải canvas nhưng **không chạm mép ảnh** (chừa lề >= 10 px).
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\ALac\ALac_special.png` (KHÔNG tạo file `.meta`).
- **Quy trình gợi ý:** Tạo `<Id>_idle.png` trước và kiểm tra căn chân `y = 990`, sau đó dùng chính `<Id>_idle.png` làm ảnh tham chiếu chính (image-to-image) khi tạo `attack`, `special`, `hurt` để khóa tuyệt đối khuôn mặt, tóc, trang phục, giày và tỉ lệ. Có thể dùng script hậu kỳ tách nền + căn trục `y = 990` sau khi sinh trên nền trắng phẳng `#FFFFFF`.

## Prompt đầy đủ (English)

```text
Create a 1024x1024 2D street-fighting game character sprite of ALac (A Lạc) — SPECIAL pose.

STRICT CONSISTENCY LOCK: Keep the EXACT same face, hairstyle, default outfit, colors, accessories, shoes, body proportions, line weight, and character scale as ALac_idle.png. Do NOT change outfit pieces or zoom in/out.

CHARACTER IDENTITY & DEFAULT OUTFIT:
Large, broad-shouldered, heavily muscled Dong Anh triad brute/enforcer ('A Lac'), exact face and build from a_lac_l02_canh_cua.png: short tight curly cropped black afro hair, heavy furrowed brow, square jaw, thick lips, angry intimidating scowl. Default outfit: plain white sleeveless ribbed tank top stretched tight over thick chest and shoulders, wide black leather belt with silver rectangular buckle, bright vibrant yellow casual trousers, and sturdy dark black leather street boots.

POSE & EXPRESSION (SPECIAL):
Full-body 2D fighting game special attack pose, facing RIGHT (3/4 view). Earth-shaking full-weight megaton right-hand brute punch / heavy overhead-to-forward smash surging toward the RIGHT, veins and muscles flexing intensely, roaring in rage. Exploding around his massive striking fist and forearm: heavy deep blood-crimson red brute shockwave arcs and jagged impact streaks (#FF5252 inner flare, #C62828 deep crimson body, #5A0000 dark ink outline), fully inside canvas margins.

ART STYLE & FRAMING:
- Match the approved Hong Kong street manhua / fighting manga style of db_special.png and thn_special.png EXACTLY: bold clean black ink outlines, flat cel-shaded colors with crisp hard shadows, vibrant clean coloring, gritty street-comic musculature and cloth folds.
- Full-body head-to-toe shot facing RIGHT (3/4 view toward right edge). Feet planted on a flat invisible horizontal ground line at y = 990 px on a 1024x1024 canvas; torso center of mass horizontally around x = 420–512 px; leave generous clean margin around all edges (no cropped hair, hands, shoes, or energy effects).
- Pure transparent background (RGBA, alpha = 0 at all corners) — or if generated on solid flat pure white (#FFFFFF) before cutout, include ZERO cast floor shadow, ZERO drop shadow, ZERO text, ZERO frame, ZERO background elements.
```
