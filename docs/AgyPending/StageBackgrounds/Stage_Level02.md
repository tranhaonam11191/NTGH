# Stage_Level02 — Công đạo của Quạ Đen

- **Màn chơi**: `Level02` (`Công đạo của Quạ Đen`)
- **Trận đấu**: A Dũng vs Tường Chảy
- **Bối cảnh (kịch bản & truyện gốc)**: Công viên khu Bắc Giác lúc chạng vạng/đêm tối (Chap 150: Quạ Đen dẫn đàn em Đông Anh bao vây nhóm Tường Chảy ở công viên Bắc Giác).
- **Đường dẫn lưu ảnh kết quả**: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\StageBackgrounds\Stage_Level02.png`
- **Kích thước & định dạng**: `1440 x 800` px, **PNG không trong suốt (RGB, opaque)**, không tạo `.meta`.
- **Chuẩn căn góc máy**:
  - Phối cảnh 1 điểm tụ chính giữa (`x = 720`).
  - Đường chân trời `y = 300` (căn khớp với ảnh chuẩn `Stage_Level01.png`).
  - Mặt đất phẳng từ khoảng `y = 430` trở xuống tới đáy (`y = 800`).
  - Đường chân nhân vật `y = 680` (`stageGroundY = 0.15`), vùng giữa `y = 600–760` rộng `~900 px` (`x = 270..1170`) hoàn toàn trống và phẳng.
  - Sau khi tạo xong, chồng thử (blend 50/50) lên `Stage_Level01.png` để kiểm tra trùng chân trời và mặt đất.

## Danh sách ảnh tham chiếu (đường dẫn tuyệt đối)
1. **Ảnh chuẩn góc máy (Anchor Camera & Perspective Ref)**:
   - `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\StageBackgrounds\Stage_Level01.png`
   - (Bản sao trong thư mục này): `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\StageBackgrounds\Stage_Level01.png`
2. **Ảnh tham chiếu phong cách nét vẽ & ánh sáng (Style Refs)**:
   - `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Scenes\Sprites\Bgr\Bgr_HongKong_Battle_Alley.jpg`
   - `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Scenes\Sprites\Bgr\Bgr_HongKong_Battle_Stage.jpg`
   - (Bản sao trong thư mục này):
     - `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\StageBackgrounds\Bgr_HongKong_Battle_Alley.jpg`
     - `D:\Projects_UNITY\NTGH2\ntgh\docs\AgyPending\StageBackgrounds\Bgr_HongKong_Battle_Stage.jpg`

## Prompt đầy đủ (English)

```text
Generate a 16:9 / 9:5 widescreen (1440x800) 2D fighting game stage background illustration in 1990s Hong Kong street manhwa/manga comic style.

Use Stage_Level01.png as the strict camera angle, horizon, and ground-plane reference, and match the bold ink linework, flat cel-shaded coloring, gritty texture, and moody contrast of Bgr_HongKong_Battle_Alley.jpg and Bgr_HongKong_Battle_Stage.jpg.

CRITICAL CAMERA & COMPOSITION GEOMETRY (MUST MATCH REFERENCE Stage_Level01.png):
- Exact dimensions: 1440 x 800 pixels (9:5 / 16:9 widescreen landscape), opaque PNG (no transparency, no black borders or vignette frames).
- Eye-level camera (~1.5m height), ~35mm lens, strict symmetrical ONE-POINT PERSPECTIVE with the vanishing point centered horizontally (x = 720, center) and horizon line around y = 300 from the top edge (aligned with the Stage_Level01.png camera plane so standing fighters share identical ground height).
- Flat, level ground/floor surface extending cleanly from around y = 430 down to the bottom edge (y = 800).
- Character foot line is at y = 680 (15% from bottom). The central fighting zone (y = 600 to 760, centered ~900 px wide from x = 270 to 1170) MUST be completely EMPTY, FLAT, and UNOBSTRUCTED — zero people, zero vehicles, zero tables, zero debris or obstacles in this central lane. Place all props, furniture, parked vehicles, and silhouetted bystanders strictly along the far left and far right outer edges.
- NO main characters in the foreground, NO Latin/English letters anywhere, NO watermarks or logos. Traditional Chinese characters on signs and banners are allowed and encouraged.
- Art style: 1990s Hong Kong street manhwa/manga background illustration matching Bgr_HongKong_Battle_Alley.jpg, Bgr_HongKong_Battle_Stage.jpg, and Stage_Level01.png — bold clean black ink outlines, cel/flat shading with atmospheric grime and moody shadows, slightly darkened medium-contrast palette so brightly lit foreground fighting characters stand out crisply.

SCENE SPECIFICS — LEVEL 02 (North Point Public Park at Dusk/Night — Hong Kong Triad Ambush):
- Setting: A gritty 1990s Hong Kong neighborhood concrete park in North Point (北角) at late dusk transitioning into dark night, where East Star (東英) gang members surround a rival crew.
- Far Left & Far Right edges: weathered concrete park benches, green-painted iron railings, chain-link sports court fencing, sprawling banyan and urban street trees, concrete planters, and faint dark-silhouetted gang onlookers standing back along the outer railings (strictly kept to the far left/right edges, out of the fighting lane).
- Background receding symmetrically to the central vanishing point: dim warm-amber globe park streetlamps lining both sides of the wide paved park walkway, dense towering Hong Kong public housing apartment blocks (屋邨) with tiny lit windows rising behind dark tree canopies against a deep moody indigo-charcoal night sky, plus a faint Chinese park plaque (北角公園) near the far archway.
- Center Ground: wide, flat, slightly cracked grey concrete park plaza pavement stretching seamlessly from y = 430 to y = 800, softly lit by overhead lamp pools and cool moonlight shadows, completely open and empty across the central 900px fighting zone around y = 600–760.
```
