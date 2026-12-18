# Stage_Level06 — Hắc Hổ Quyền Quán

- **Màn chơi**: `Level06` (`Hắc Hổ Quyền Quán`)
- **Trận đấu**: Đầu Bự vs Quạ Đen
- **Bối cảnh (kịch bản & truyện gốc)**: Bên trong Hắc Hổ Quyền Quán ở Dầu Ma Địa ban đêm (Tab Levels & Chap 164: Trần Hạo Nam và Đầu Bự xông vào Hắc Hổ Quyền Quán giải cứu A Phúc, đối đầu Quạ Đen).
- **Đường dẫn lưu ảnh kết quả**: `D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Textures\StageBackgrounds\Stage_Level06.png`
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

SCENE SPECIFICS — LEVEL 06 (Black Tiger Boxing Gym — Hắc Hổ Quyền Quán Interior at Night):
- Setting: Inside the gritty, intimidating underground martial arts and boxing gym of Crow (Quạ Đen) in Yau Ma Tei (油麻地) at night.
- Far Left & Far Right edges: heavy worn black leather punching bags hanging on iron chains, iron dumbbell racks, wooden martial arts weapon stands, rusted metal gym lockers, a fierce painted black tiger mural and bold Traditional Chinese calligraphy banners (黑虎拳館, 東英) on the side concrete walls, and stacked wooden chairs tucked strictly at the outer edges.
- Background receding symmetrically to the central vanishing point: deep cavernous industrial gym hall with exposed concrete pillars, caged overhead hanging lamps casting pools of moody amber-tungsten light through dusty air, and a dark red wooden martial arts shrine/plaque (黑虎堂) centered at the far wall vanishing point.
- Center Ground: wide, flat, scuffed dark wooden and rubber-matted training hall floor with subtle dust and overhead lamp reflection, completely empty and clear across the central 900px fighting zone around y = 600–760.
```
