# DaiThienNhi_special.png — Pending Image Prompt (Task A2)

- **Nhân vật:** Đại Thiên Nhị (Nam) (`DaiThienNhi`) — Màn 5 (người chơi)
- **Tư thế:** `special`
- **Màu vệt khí đòn đặc biệt:** Xanh dương coban (Cobalt Sapphire Blue)
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\DaiThienNhi\DaiThienNhi_special.png`

## Danh sách ảnh tham chiếu (đường dẫn tuyệt đối)
1. **[ƯU TIÊN SỐ 1 — dùng sau khi tạo xong `idle`]** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\DaiThienNhi\DaiThienNhi_idle.png` (khóa tuyệt đối mặt, tóc, trang phục, giày, nét vẽ và tỉ lệ của `DaiThienNhi`)
2. **Ảnh tham chiếu nhận diện chính (đã copy vào thư mục này):** `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\Fighters\DaiThienNhi\dai_thien_nhi_binh_thuong.png` (gốc: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\dai_thien_nhi_binh_thuong.png`)
3. **Ảnh tham chiếu phụ:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\LevelTextures\dai_thien_nhi_cang_thang.png`
4. **Mẫu phong cách, nét vẽ & tư thế đã duyệt (`DauBu`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\db_special.png`
5. **Mẫu phong cách đối chiếu (`TranHaoNam`):** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Demo\FighterDemo\Art\thn_special.png`

## Quy cách canvas (bắt buộc)
- **Kích thước:** `1024 x 1024` px, PNG **RGBA** (nền trong suốt thật, 4 góc `alpha = 0`, không checkerboard, không nền đen/trắng, không chữ, không khung, không bóng đổ dưới đất).
- **Hướng quay:** Quay mặt sang **PHẢI** màn hình (góc nghiêng 3/4, ngực hơi hướng ra người xem). Code sẽ lật ngang khi đặt bên phải sàn đấu.
- **Tỉ lệ & căn chân:** Toàn thân từ đầu tới đế giày. Đế giày thấp nhất chạm đúng **`y = 990` px**. Trọng tâm thân người ở khoảng **`x = 420–512`**. Ở tư thế `idle`, đỉnh đầu khoảng **`y = 120`** (riêng nhân vật nữ `ThapTamMuoi` có thể thanh thoát hơn nhẹ ở khoảng `y = 145–155`, vẫn giữ đế giày `y = 990`). Cả 4 tư thế của cùng một nhân vật phải giữ **cùng một tỉ lệ người** (không zoom to/nhỏ).
- **Biên an toàn:** Tay/chân và vệt khí ở `attack`/`special` được vươn sang nửa phải canvas nhưng **không chạm mép ảnh** (chừa lề >= 10 px).
- **Đích lưu ảnh cuối:** `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\Fighters\DaiThienNhi\DaiThienNhi_special.png` (KHÔNG tạo file `.meta`).
- **Quy trình gợi ý:** Tạo `<Id>_idle.png` trước và kiểm tra căn chân `y = 990`, sau đó dùng chính `<Id>_idle.png` làm ảnh tham chiếu chính (image-to-image) khi tạo `attack`, `special`, `hurt` để khóa tuyệt đối khuôn mặt, tóc, trang phục, giày và tỉ lệ. Có thể dùng script hậu kỳ tách nền + căn trục `y = 990` sau khi sinh trên nền trắng phẳng `#FFFFFF`.

## Prompt đầy đủ (English)

```text
Create a 1024x1024 2D street-fighting game character sprite of DaiThienNhi (Đại Thiên Nhị (Nam)) — SPECIAL pose.

STRICT CONSISTENCY LOCK: Keep the EXACT same face, hairstyle, default outfit, colors, accessories, shoes, body proportions, line weight, and character scale as DaiThienNhi_idle.png. Do NOT change outfit pieces or zoom in/out.

CHARACTER IDENTITY & DEFAULT OUTFIT:
IMPORTANT: MALE character ('Dai Thien Nhi' / Dai Tin Yee, Hong Hung triad Red Pole fighter — DO NOT draw as female). Exact face, hair, and outfit from dai_thien_nhi_binh_thuong.png: handsome athletic muscular young Hong Kong man, glossy black medium-length curtain hair parted in the middle with two loose bangs framing his cheeks and short layered back, thick sharp eyebrows, resolute fierce eyes. Default outfit: bright yellow short-sleeve V-neck t-shirt with distinctive black-and-white zigzag geometric trim along the V-collar and sleeve cuffs, round silver medallion pendant on a thin dark cord necklace, black leather wristwatch on left wrist, black leather belt with silver buckle, light-wash pale blue denim jeans, and clean black-and-white street sneakers.

POSE & EXPRESSION (SPECIAL):
Full-body 2D fighting game special attack pose, facing RIGHT (3/4 view). Explosive lunging martial-arts dragon-fist punch surging dynamically toward the RIGHT, glossy black curtain hair flying back, yellow zigzag shirt rippling with speed, shouting fiercely. Swirling around his punching fist and arm: sharp royal cobalt-sapphire blue swirling martial-arts ki wind arcs (#80C8FF bright core, #1565FF vibrant cobalt body, #08246B crisp dark navy ink outline), contained cleanly inside the canvas.

ART STYLE & FRAMING:
- Match the approved Hong Kong street manhua / fighting manga style of db_special.png and thn_special.png EXACTLY: bold clean black ink outlines, flat cel-shaded colors with crisp hard shadows, vibrant clean coloring, gritty street-comic musculature and cloth folds.
- Full-body head-to-toe shot facing RIGHT (3/4 view toward right edge). Feet planted on a flat invisible horizontal ground line at y = 990 px on a 1024x1024 canvas; torso center of mass horizontally around x = 420–512 px; leave generous clean margin around all edges (no cropped hair, hands, shoes, or energy effects).
- Pure transparent background (RGBA, alpha = 0 at all corners) — or if generated on solid flat pure white (#FFFFFF) before cutout, include ZERO cast floor shadow, ZERO drop shadow, ZERO text, ZERO frame, ZERO background elements.
```
